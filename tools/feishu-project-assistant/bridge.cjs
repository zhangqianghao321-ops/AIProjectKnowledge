const { DatabaseSync } = require('node:sqlite');
const { randomBytes, randomUUID } = require('node:crypto');
const { mkdirSync } = require('node:fs');
const { tmpdir } = require('node:os');
const path = require('node:path');
const { spawnSync } = require('node:child_process');
const codex = process.env.CODEX_APP_RUNTIME_CLI_PATH || '/Applications/ChatGPT.app/Contents/Resources/codex-cli/CodexCLI.app/Contents/MacOS/codex';

process.umask(0o077);
const dir = path.join(tmpdir(), 'blockease-project-assistant');
mkdirSync(dir, { recursive: true, mode: 0o700 });
const db = new DatabaseSync(path.join(dir, 'pilot.sqlite'));
db.exec(`PRAGMA busy_timeout=5000;
CREATE TABLE IF NOT EXISTS owner (id INTEGER PRIMARY KEY CHECK(id=1), code TEXT, open_id TEXT);
CREATE TABLE IF NOT EXISTS questions (id TEXT PRIMARY KEY, task TEXT NOT NULL, body TEXT NOT NULL,
  message_id TEXT UNIQUE, answer TEXT, answer_id TEXT UNIQUE);
CREATE TABLE IF NOT EXISTS wakeups (question TEXT PRIMARY KEY, state TEXT NOT NULL, detail TEXT);`);
db.prepare('INSERT OR IGNORE INTO owner VALUES (1, ?, NULL)').run(randomBytes(12).toString('hex'));
const owner = () => db.prepare('SELECT * FROM owner WHERE id=1').get();
function receive(event) {
  const {message, sender} = event;
  if (message?.chat_type !== 'p2p' || sender?.sender_type !== 'user') return;
  const who = sender.sender_id?.open_id;
  if (!['text', 'post'].includes(message.message_type)) return;
  const payload = JSON.parse(message.content);
  let body;
  if (message.message_type === 'text') {
    body = payload.text;
  } else {
    const post = payload.content ? payload : Object.values(payload).find(item => Array.isArray(item?.content));
    if (!Array.isArray(post?.content)) return;
    body = post.content.map(line => line.map(part => part.text || '').join('')).join('\n');
  }
  body = body?.trim();
  if (!who || !body || !message.message_id) return;
  const contact = owner();
  if (!contact.open_id && body === '绑定 ' + contact.code) {
    db.prepare('UPDATE owner SET open_id=?, code=NULL WHERE id=1 AND open_id IS NULL').run(who);
    return;
  }
  if (contact.open_id !== who || !message.parent_id) return;
  db.prepare('UPDATE questions SET answer=?, answer_id=? WHERE message_id=? AND answer IS NULL')
    .run(body, message.message_id, message.parent_id);
}
async function listen(background = false) {
  const sdk = require('@larksuiteoapi/node-sdk');
  const appSecret = background
    ? spawnSync('/usr/bin/security', ['find-generic-password', '-s', 'BlockEase.Feishu.ProjectAssistant',
        '-a', 'cli_ab84fcb7b1381c00', '-w'], {encoding:'utf8'}).stdout?.trim()
    : process.env.FEISHU_APP_SECRET;
  if (!appSecret) throw new Error('缺少本机应用凭证');
  delete process.env.FEISHU_APP_SECRET;
  const config = {appId:'cli_ab84fcb7b1381c00', appSecret, loggerLevel:sdk.LoggerLevel.error,
    logger:{error:()=>console.error('飞书 SDK 请求异常'),warn:()=>{},info:()=>{},debug:()=>{},trace:()=>{}}};
  const api = new sdk.Client(config);
  const ws = new sdk.WSClient({...config, onReady:()=>console.log('飞书长连接在线',process.pid)});
  let sending = false;
  async function flush() {
    const recipient = owner().open_id;
    if (!recipient || sending) return;
    sending = true;
    try {
      for (const row of db.prepare('SELECT * FROM questions WHERE message_id IS NULL ORDER BY rowid').all()) {
        const result = await api.im.message.create({params:{receive_id_type:'open_id'},data:{
          receive_id:recipient, msg_type:'text', uuid:row.id, content:JSON.stringify({text:row.body})}});
        if (!result.data?.message_id) throw new Error('发送未确认');
        db.prepare('UPDATE questions SET message_id=? WHERE id=?').run(result.data.message_id,row.id);
      }
    } catch { console.error('私聊发送失败，稍后重试'); }
    finally { sending = false; }
  }
  await ws.start({eventDispatcher:new sdk.EventDispatcher({}).register({'im.message.receive_v1':receive})});
  setInterval(flush,3000);
  if (background) setInterval(dispatch,2000);
}
// Earlier, manually verified questions have no wakeup row.
function dispatch() {
  const rows = db.prepare(`SELECT q.id,q.task,q.answer_id FROM questions q JOIN wakeups w ON w.question=q.id
    WHERE q.answer_id IS NOT NULL AND w.state='waiting' ORDER BY q.rowid`).all();
  for (const row of rows) {
    const ready = spawnSync(codex, ['app-server','daemon','version'], {encoding:'utf8',timeout:10000});
    if (ready.status !== 0) return;
    const claim = db.prepare("UPDATE wakeups SET state='sending' WHERE question=? AND state='waiting'").run(row.id);
    if (!claim.changes) continue;
    // A fixed local prompt keeps the product's reply in the original task's scoped data.
    const message = `BlockEase 的飞书产品答复已到达，问题编号 ${row.id}。请用 node "${process.env.BLOCKEASE_BRIDGE_ENTRY || __filename}" status 读取本任务该问题及答复，只在原任务已授权的需求范围内继续工作。若为自动唤醒测试，请在原任务展示回复原文并记录验收结果。`;
    const result = spawnSync(codex, ['queue','--thread',row.task,'--resume','--message',message],
      {encoding:'utf8',timeout:45000});
    const output = [result.stdout,result.stderr,result.error?.message].filter(Boolean).join(' ').slice(-2000);
    const state = result.status !== 0 ? 'error' : /warn|failed to resume/i.test(output) ? 'check' : 'queued';
    db.prepare('UPDATE wakeups SET state=?,detail=? WHERE question=?').run(state,output,row.id);
    console.log(JSON.stringify({question:row.id,state}));
  }
}
const cmd = process.argv[2];
const task = process.env.CODEX_THREAD_ID;
if (cmd === 'listen' || cmd === 'background') listen(cmd === 'background').catch(()=>{console.error('监听启动失败，请检查钥匙串凭证及网络'); process.exitCode=1;});
else if (cmd === 'wake') { dispatch(); setInterval(dispatch,2000); }
else if (cmd === 'pair') console.log(owner().open_id ? '已绑定' : '绑定 '+owner().code);
else if (cmd === 'ask' && /^[a-f0-9-]{36}$/i.test(task || '') && process.argv[3]) {
  const id = randomUUID();
  db.exec('BEGIN IMMEDIATE');
  db.prepare('INSERT INTO questions(id,task,body) VALUES(?,?,?)').run(id, task, process.argv[3]);
  db.prepare("INSERT INTO wakeups(question,state) VALUES(?,'waiting')").run(id);
  db.exec('COMMIT');
  console.log(id);
} else if (cmd === 'status' && task) {
  console.log(JSON.stringify(db.prepare('SELECT q.id,q.body,q.message_id,q.answer_id,q.answer,w.state AS wake FROM questions q LEFT JOIN wakeups w ON w.question=q.id WHERE q.task=?').all(task)));
} else { throw new Error('用法：pair / listen / ask <私聊问题> / status；ask 和 status 需要当前 Codex 任务'); }
