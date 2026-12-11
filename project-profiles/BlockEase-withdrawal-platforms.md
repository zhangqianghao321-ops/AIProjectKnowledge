# BlockEase 各国提现平台

按线上接口约定，**各国可用的提现平台和所选平台的注册表单内容均以 Android 实际回包为准**。表单内容包括字段、必填项和表单文案。

## 本地适配快照

2026-11-12 客户端适配快照，来源为 BlockEase 的 `BloclEase/4b2463d` 提交中 `Assets/Config/withdrawal-formats.json`（格式版本 1）。共 18 个国家、32 个国家与渠道组合。括号内为配置匹配的机构标识 `targetOrg`，斜杠两侧是同一渠道的别名。

| 国家 | 国家代码 | 提现平台及机构标识 |
| --- | --- | --- |
| 韩国 | `KR` | [Kakao Pay](assets/blockease-withdrawal-platforms/kakaopay.png)（`KAKAOPAY` / `KAKAO_PAY`）、[Toss](assets/blockease-withdrawal-platforms/toss.png)（`TOSS`） |
| 西班牙 | `ES` | [Bizum](assets/blockease-withdrawal-platforms/bizum.png)（`BIZUM`）、[PayPal](assets/blockease-withdrawal-platforms/paypal.png)（`PAYPAL`） |
| 日本 | `JP` | [PayPay](assets/blockease-withdrawal-platforms/paypay.png)（`PAYPAY`） |
| 俄罗斯 | `RU` | [SBP](assets/blockease-withdrawal-platforms/sbp.png)（`SBP`）、[QIWI](assets/blockease-withdrawal-platforms/qiwi.png)（`QIWI`，`pageOnly`）、[YooMoney](assets/blockease-withdrawal-platforms/yoomoney.png)（`YOOMONEY`） |
| 墨西哥 | `MX` | [PayPal](assets/blockease-withdrawal-platforms/paypal.png)（`PAYPAL`）、[Mercado Pago](assets/blockease-withdrawal-platforms/mercadopago.png)（`MERCADOPAGO` / `MERCADO_PAGO`）、SPEI（`SPEI`） |
| 美国 | `US` | [PayPal](assets/blockease-withdrawal-platforms/paypal.png)（`PAYPAL`） |
| 印度尼西亚 | `ID` | [DANA](assets/blockease-withdrawal-platforms/dana.png)（`DANA`）、[OVO](assets/blockease-withdrawal-platforms/ovo.png)（`OVO`）、[ShopeePay](assets/blockease-withdrawal-platforms/shopeepay.png)（`SHOPEEPAY`）、[GoPay](assets/blockease-withdrawal-platforms/gopay.png)（`GOPAY`，`pageOnly`） |
| 巴西 | `BR` | [PagBank](assets/blockease-withdrawal-platforms/pagbank.png)（`PAGBANK`）、[PIX](assets/blockease-withdrawal-platforms/pix.png)（`PIX`） |
| 巴基斯坦 | `PK` | Easypaisa（`EASYPAISA`）、JazzCash（`JAZZCASH`） |
| 菲律宾 | `PH` | GCash（`GCASH`）、GrabPay（`GRABPAY`）、Lazada（`LAZADAPH`）、Maya（`PAYMAYA`） |
| 越南 | `VN` | [ZaloPay](assets/blockease-withdrawal-platforms/zalopay.png)（`ZALOPAY`） |
| 泰国 | `TH` | [TrueMoney](assets/blockease-withdrawal-platforms/truemoney.png)（`TRUEMONEY`） |
| 土耳其 | `TR` | Papara（`PAPARA`） |
| 马来西亚 | `MY` | Touch 'n Go（`TNG`） |
| 埃及 | `EG` | Meeza（`MEEZA_NETWORK`） |
| 孟加拉国 | `BD` | bKash（`BKASH`） |
| 阿联酋 | `AE` | PayBy（`PAYBY`） |
| 沙特阿拉伯 | `SA` | stc pay（`STCPAY`） |

## 渠道图标

表中带链接的平台名称可打开 PNG。图标按 Android 回包的机构标识匹配。17 张图标覆盖快照中的 19 个国家与渠道组合，PayPal 在西班牙、墨西哥和美国共用一张图。当前实现对缺图渠道显示名称。

图标按 BlockEase `BloclEase/d41155d` 中已绑定的 PNG 原样保存，保留尺寸和透明度。机构标识、适用国家、文件尺寸及 SHA-256 见[资源清单](assets/blockease-withdrawal-platforms/manifest.json)。

## 当前源码接入

- Android 桥接通过 `getCoinWithdrawInfo` 返回提现额度和渠道。Unity 读取 `platforms` 或 `payPlatforms`，提交时原样透传同一所选渠道的 `paymentMethod` 和 `targetOrg`。
- 已核对的 Android `bebquest_v2/0157b19` 回调转发渠道列表和额度。当前 Unity 的注册字段及校验仍来自本地 `withdrawal-formats.json`，字段标题和提示来自 `language.json`。Android 表单定义的回包结构和接入待联调。
- 标注 `pageOnly` 的俄罗斯 QIWI 和印度尼西亚 GoPay 仅随线上回包出现。离线演示采用其余 30 个组合。
- 当前 Unity 优先采用 Android 返回的默认提现额度 `country` 作为注册国家。无默认档时采用唯一档位国家，再回退到登录国家。`USA` 归一为 `US`。
