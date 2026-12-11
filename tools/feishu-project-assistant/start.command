#!/bin/zsh
set -eu
label=local.blockease.feishu-assistant
job="gui/$(id -u)/$label"
service=BlockEase.Feishu.ProjectAssistant
account=cli_ab84fcb7b1381c00
echo '一次性后台设置：请将当前飞书 App Secret 粘贴到下方钥匙串密码提示，按回车。如提示确认，请再次输入。'
/usr/bin/security add-generic-password -U -a "$account" -s "$service" -w
/bin/launchctl kickstart -k "$job"
runtime="$HOME/Library/Application Support/BlockEaseFeishuAssistant"
for attempt in {1..40}; do
  pid=$(/bin/launchctl print "$job" | /usr/bin/awk '/^[[:space:]]*pid = / {print $3; exit}')
  if [[ -n "$pid" ]] && /usr/bin/grep -Fxq "飞书长连接在线 $pid" "$runtime/service.log"; then
    echo '后台长连接已在线。现在可以关闭所有终端窗口。'
    exit 0
  fi
  sleep 1
done
echo "暂未确认上线，可查看 $runtime/errors.log 。请先保留旧接收窗口。"
exit 1
