# Windows Honeypot

面向 Windows Server 的 TCP 连接级蜜罐管理工具。监听管理员配置的端口，记录来源 IP，并可通过 Windows 防火墙创建该 IP 的全局入站、出站拦截规则。

## 需求边界与当前实现

- 基于 WinForms / .NET Framework 4.7.2，使用管理员权限运行。
- 默认内置 34 个常见 TCP 端口：FTP `21`、SSH `22`、Telnet `23`、SMTP `25`、DNS `53`、HTTP `80`/`8080`、POP3 `110`、MS RPC `135`、NetBIOS `139`、IMAP `143`、LDAP `389`、HTTPS `443`、SMB `445`、SMTPS `465`、LDAPS `636`、IMAPS `993`、POP3S `995`、MSSQL `1433`、Oracle `1521`、NFS `2049`、ZooKeeper `2181`、Docker API `2375`、MySQL `3306`、RDP `3389`、PostgreSQL `5432`、AMQP `5672`、VNC `5900`、Redis `6379`、Kubernetes API `6443`、Elasticsearch `9200`、Memcached `11211`、RabbitMQ 管理 `15672`、MongoDB `27017`，均可启停；支持最多 100 个自定义 TCP 端口。
- 首次运行不会自动监听。检查配置后点击“保存并启动”；可启用打开界面时自动监听。
- 启动前检查活动 TCP 监听端点，实际绑定时再次处理占用竞争；被占用时在端口行和日志中明确显示。
- 接受连接后立即记录来源 IP、来源端口相关信息、目标端口和时间，然后关闭连接。当前不是完整协议仿真，也不采集账号、口令或请求负载。
- 自动封禁按 IP 去重，真实模式使用系统 `netsh.exe` 创建入站和出站规则，覆盖所有防火墙配置文件及全部本地端口。规则名称以 `WindowsHoneypot` 开头。
- 回环、本机网卡、默认网关、DNS、链路本地及组播地址始终受保护；可追加管理机 IP 或 CIDR。
- 封禁状态持久化，界面可解除选中 IP 的入站、出站规则。点击窗口关闭按钮会最小化到系统托盘并继续监听；左键单击托盘图标恢复界面，右键菜单可选择“显示主界面”或“退出”。真正退出后停止监听，不删除已有防火墙规则。
- 访问、封禁、跳过/失败、解除封禁、端口变更和监听状态写入每日 JSON Lines 日志；界面显示当天最近 500 条，可分类筛选。
- 模拟模式完整执行监听、日志和状态流程，但不执行防火墙命令，适合首次验证。

## 构建与测试

在 Visual Studio 2022 中打开 `WindowsHoneypot.sln`，或使用当前环境的兼容参数：

```powershell
dotnet build WindowsHoneypot.sln -p:GenerateResourceMSBuildRuntime=CurrentRuntime -p:GenerateResourceMSBuildArchitecture=x64
dotnet test WindowsHoneypot.sln -p:GenerateResourceMSBuildRuntime=CurrentRuntime -p:GenerateResourceMSBuildArchitecture=x64
```

测试使用临时数据目录和伪防火墙，不会修改系统防火墙。普通旧式 .NET Framework 项目可省略上述两个资源任务参数；当前 `dotnet` 运行时处理旧式 RESX 时需要它们。

## 首次部署

1. 在专用、可重建的隔离虚拟机中部署，不要与真实 SSH、数据库、Web 或域服务混部，也不要放置真实凭据和业务数据。
2. 保持“自动封禁”开启并勾选“模拟防火墙操作”，将远程管理机、备用运维出口、域控及其他关键基础设施的固定 IP/CIDR 加入保护范围。
3. 点击“保存并启动”，确认各端口状态。从测试机连接一个高端口，检查访问日志、模拟封禁和解除流程。
4. 确认有带外控制台或云平台串口恢复手段后，再关闭模拟模式。真实封禁首次应用时界面会再次要求确认。
5. 通过安全组/边界防火墙只暴露诱捕端口，RDP 和管理工作面仅允许受信管理网访问。生产长期运行应把监听核心迁移为 Windows 服务，避免注销后停止。

配置和状态位于 `%ProgramData%\WindowsHoneypot\Config`，日志位于 `%ProgramData%\WindowsHoneypot\Logs`。这些目录包含安全事件数据，应仅授予管理员和审计角色访问权限。

## 功能、安全性与易用性建议

优先补齐生产安全控制：Windows 服务与管理界面分离；服务崩溃恢复和开机自启；管理操作二次确认与角色分权；管理机/关键基础设施保护范围校验；封禁 TTL、自动解封和人工复核；规则与实际防火墙状态定期对账；带外恢复方案。

随后增强检测能力：按来源限速、连接数与日志速率限制；短期重复事件聚合；协议级 SSH/FTP/MySQL/HTTP 仿真与安全隔离；端口占用进程名/PID 提示；SQLite 或集中日志存储、索引、导出、保留周期和容量告警；邮件/Webhook/SIEM 告警。

需要特别注意：封禁的是出口 IP，NAT 后可能有大量合法用户；全网段扫描器会造成大量永久规则；攻击者可能诱导封禁关键服务地址。因此生产环境建议采用“阈值触发 + 临时封禁 + 白名单 + 审计复核”，而不是无限期永久封禁。IP 日志也应按组织合规要求设置保留期限。
