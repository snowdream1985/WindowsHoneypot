using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Windows.Forms;
using WindowsHoneypot.Models;
using WindowsHoneypot.Services;

namespace WindowsHoneypot
{
    public partial class MainForm : Form
    {
        private const int EnabledColumn = 0;
        private const int NameColumn = 1;
        private const int PortColumn = 2;
        private const int DescriptionColumn = 3;
        private const int StatusColumn = 4;
        private const int ConnectionsColumn = 5;
        private const int LastSeenColumn = 6;
        private readonly HoneypotEngine _engine;
        private NotifyIcon _trayIcon;
        private ContextMenuStrip _trayMenu;
        private Icon _trayIconImage;
        private bool _realFirewallConfirmed;
        private bool _hasStartedListening;
        private bool _allowExit;
        private bool _trayHintShown;

        public MainForm()
        {
            InitializeComponent();
            ApplyApplicationIcon();
            InitializeTrayIcon();
            _engine = new HoneypotEngine(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "WindowsHoneypot"));
            _engine.PortStatusChanged += OnPortStatusChanged;
            _engine.LogReceived += OnLogReceived;
            _engine.BlockedChanged += RefreshBlockedAddresses;
            LoadConfiguration(_engine.Configuration);
            RefreshPortStatuses();
            UpdateActionButtons();
            RefreshBlockedAddresses();
            RefreshLogs();
            UpdateSecurityStatus();
            dataPathStatusLabel.Text = "数据目录：" + _engine.DataDirectory;
        }

        private void ApplyApplicationIcon()
        {
            Icon = LoadApplicationIcon();
        }

        private static Icon LoadApplicationIcon()
        {
            using (var stream = typeof(MainForm).Assembly.GetManifestResourceStream("WindowsHoneypot.Assets.app.ico"))
            {
                return stream == null ? (Icon)SystemIcons.Application.Clone() : new Icon(stream);
            }
        }

        private void InitializeTrayIcon()
        {
            var showItem = new ToolStripMenuItem("显示主界面");
            showItem.Click += ShowMainWindow_Click;
            var exitItem = new ToolStripMenuItem("退出");
            exitItem.ForeColor = Color.FromArgb(180, 60, 55);
            exitItem.Click += ExitApplication_Click;
            _trayMenu = new ContextMenuStrip();
            _trayMenu.Items.Add(showItem);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(exitItem);

            _trayIconImage = LoadApplicationIcon();
            _trayIcon = new NotifyIcon
            {
                Icon = _trayIconImage,
                Text = "Windows Honeypot",
                ContextMenuStrip = _trayMenu,
                Visible = false
            };
            _trayIcon.MouseClick += TrayIcon_MouseClick;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_engine.Configuration.AutoStart && _engine.Configuration.Ports.Any(port => port.Enabled))
            {
                try
                {
                    _engine.StartEnabledPorts();
                }
                catch (Exception exception)
                {
                    ShowError("自动启动监听失败", exception);
                }
            }

            UpdateActionButtons();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_allowExit && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                base.OnFormClosing(e);
                HideToTray();
                return;
            }

            base.OnFormClosing(e);
        }

        private void HideToTray()
        {
            Hide();
            _trayIcon.Visible = true;
            if (!_trayHintShown)
            {
                _trayHintShown = true;
                _trayIcon.ShowBalloonTip(3000, "Windows Honeypot",
                    "程序已最小化到系统托盘，监听继续运行。左键单击查看界面，右键可退出。", ToolTipIcon.Info);
            }
        }

        private void TrayIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                RestoreMainWindow();
            }
        }

        private void ShowMainWindow_Click(object sender, EventArgs e)
        {
            RestoreMainWindow();
        }

        private void RestoreMainWindow()
        {
            _trayIcon.Visible = false;
            Show();
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }

            Activate();
            BringToFront();
        }

        private void ExitApplication_Click(object sender, EventArgs e)
        {
            _allowExit = true;
            _trayIcon.Visible = false;
            Close();
        }

        private void ApplyButton_Click(object sender, EventArgs e)
        {
            try
            {
                var configuration = ReadConfiguration();
                if (!_realFirewallConfirmed && configuration.AutoBlock && !configuration.SimulateFirewall && configuration.Ports.Any(port => port.Enabled))
                {
                    var confirmation = MessageBox.Show(this,
                        "自动封禁将对来源 IP 创建入站和出站的全局防火墙规则。请确认管理机 IP、网关和 DNS 已加入保护范围，避免远程管理中断。\r\n\r\n是否继续？",
                        "确认启用真实防火墙封禁", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                    if (confirmation != DialogResult.Yes)
                    {
                        return;
                    }

                    _realFirewallConfirmed = true;
                }

                _engine.ApplyConfiguration(configuration, true);
                LoadRuntimeConfiguration(_engine.Configuration);
                UpdateSecurityStatus();
                UpdateActionButtons();
            }
            catch (Exception exception) when (exception is IOException || exception is InvalidDataException || exception is ArgumentException || exception is InvalidOperationException || exception is UnauthorizedAccessException)
            {
                ShowError("无法保存或应用配置", exception);
            }
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            try
            {
                _engine.StopAll();
                RefreshPortStatuses();
                UpdateActionButtons();
            }
            catch (Exception exception)
            {
                ShowError("停止监听失败", exception);
            }
        }

        private void PortsGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (portsGrid.CurrentCell != null && portsGrid.IsCurrentCellDirty)
            {
                portsGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void PortsGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == EnabledColumn)
            {
                UpdateActionButtons();
            }
        }

        private void AddPortButton_Click(object sender, EventArgs e)
        {
            var index = portsGrid.Rows.Add(false, "自定义 TCP", 9000, "自定义 TCP 连接诱捕", "未启动", 0, "-");
            portsGrid.Rows[index].Tag = Guid.NewGuid().ToString("N");
            portsGrid.CurrentCell = portsGrid.Rows[index].Cells[PortColumn];
            portsGrid.BeginEdit(true);
        }

        private void RemovePortButton_Click(object sender, EventArgs e)
        {
            if (portsGrid.SelectedRows.Count == 0)
            {
                return;
            }

            var row = portsGrid.SelectedRows[0];
            if (MessageBox.Show(this, "确定从配置中移除 TCP " + row.Cells[PortColumn].Value + " 吗？保存应用后生效。",
                "移除端口", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                portsGrid.Rows.Remove(row);
                UpdateActionButtons();
            }
        }

        private void ProbePortButton_Click(object sender, EventArgs e)
        {
            if (portsGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show(this, "请先选择要检测的端口。", "端口检测", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var row = portsGrid.SelectedRows[0];
            int port;
            if (!int.TryParse(Convert.ToString(row.Cells[PortColumn].Value), out port))
            {
                MessageBox.Show(this, "请输入有效的端口号。", "端口检测", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var portId = Convert.ToString(row.Tag);
            var ownStatus = _engine.GetPortStatuses().FirstOrDefault(status => status.PortId == portId && status.State == PortRuntimeState.Listening);
            var result = ownStatus != null
                ? new PortProbeResult { Available = false, Message = "端口 " + port + " 正由本蜜罐监听。" }
                : _engine.ProbePort(port);
            MessageBox.Show(this, result.Message, "端口检测结果", MessageBoxButtons.OK,
                result.Available ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private async void UnblockButton_Click(object sender, EventArgs e)
        {
            if (blockedGrid.SelectedRows.Count == 0)
            {
                return;
            }

            var address = Convert.ToString(blockedGrid.SelectedRows[0].Cells[0].Value);
            if (MessageBox.Show(this, "确定删除 " + address + " 的入站和出站拦截规则吗？", "解除封禁",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            unblockButton.Enabled = false;
            try
            {
                if (!await _engine.UnblockAsync(address))
                {
                    MessageBox.Show(this, "规则删除失败，请以管理员身份运行并查看日志。", "解除封禁",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception exception)
            {
                ShowError("解除封禁失败", exception);
            }
            finally
            {
                unblockButton.Enabled = true;
                RefreshBlockedAddresses();
            }
        }

        private void RefreshBlockedButton_Click(object sender, EventArgs e)
        {
            RefreshBlockedAddresses();
        }

        private void RefreshLogsButton_Click(object sender, EventArgs e)
        {
            RefreshLogs();
        }

        private void LogCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshLogs();
        }

        private void OpenLogsButton_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo("explorer.exe", "\"" + _engine.LogDirectory + "\"") { UseShellExecute = true });
            }
            catch (Exception exception)
            {
                ShowError("无法打开日志目录", exception);
            }
        }

        private void SecuritySettingChanged(object sender, EventArgs e)
        {
            UpdateSecurityStatus();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _engine.Dispose();
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.MouseClick -= TrayIcon_MouseClick;
                _trayIcon.Dispose();
            }

            if (_trayMenu != null)
            {
                _trayMenu.Dispose();
            }

            if (_trayIconImage != null)
            {
                _trayIconImage.Dispose();
            }
        }

        private HoneypotConfiguration ReadConfiguration()
        {
            portsGrid.EndEdit();
            var configuration = _engine.Configuration.Copy();
            configuration.AutoStart = autoStartCheckBox.Checked;
            configuration.AutoBlock = autoBlockCheckBox.Checked;
            configuration.SimulateFirewall = simulateFirewallCheckBox.Checked;
            configuration.ProtectedAddresses = protectedAddressesTextBox.Lines
                .Select(line => line.Trim()).Where(line => line.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            configuration.Ports.Clear();

            foreach (DataGridViewRow row in portsGrid.Rows)
            {
                int port;
                if (!int.TryParse(Convert.ToString(row.Cells[PortColumn].Value), out port))
                {
                    throw new InvalidDataException("服务 \"" + row.Cells[NameColumn].Value + "\" 的端口号无效。");
                }

                configuration.Ports.Add(new PortConfiguration
                {
                    Id = Convert.ToString(row.Tag),
                    Name = Convert.ToString(row.Cells[NameColumn].Value).Trim(),
                    Port = port,
                    Enabled = Convert.ToBoolean(row.Cells[EnabledColumn].Value ?? false),
                    Description = Convert.ToString(row.Cells[DescriptionColumn].Value ?? string.Empty).Trim()
                });
            }

            ConfigurationService.Validate(configuration);
            return configuration;
        }

        private void LoadConfiguration(HoneypotConfiguration configuration)
        {
            portsGrid.Rows.Clear();
            foreach (var port in configuration.Ports)
            {
                var index = portsGrid.Rows.Add(port.Enabled, port.Name, port.Port, port.Description, "未启动", 0, "-");
                portsGrid.Rows[index].Tag = port.Id;
            }

            LoadRuntimeConfiguration(configuration);
            logCategoryFilter.SelectedIndex = 0;
        }

        private void LoadRuntimeConfiguration(HoneypotConfiguration configuration)
        {
            autoStartCheckBox.Checked = configuration.AutoStart;
            autoBlockCheckBox.Checked = configuration.AutoBlock;
            simulateFirewallCheckBox.Checked = configuration.SimulateFirewall;
            protectedAddressesTextBox.Lines = configuration.ProtectedAddresses.ToArray();
        }

        private void RefreshPortStatuses()
        {
            foreach (var status in _engine.GetPortStatuses())
            {
                UpdatePortRow(status);
            }

            UpdateActionButtons();
        }

        private void OnPortStatusChanged(PortRuntimeInfo status)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<PortRuntimeInfo>(OnPortStatusChanged), status); }
                catch (InvalidOperationException) { }
                return;
            }

            UpdatePortRow(status);
            UpdateActionButtons();
        }

        private void UpdatePortRow(PortRuntimeInfo status)
        {
            var row = portsGrid.Rows.Cast<DataGridViewRow>().FirstOrDefault(item => Convert.ToString(item.Tag) == status.PortId);
            if (row == null)
            {
                return;
            }

            var stateCell = row.Cells[StatusColumn];
            stateCell.Value = GetStateText(status.State) + " · " + status.Message;
            row.Cells[ConnectionsColumn].Value = status.ConnectionCount;
            row.Cells[LastSeenColumn].Value = status.LastConnectionUtc.HasValue
                ? status.LastConnectionUtc.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "-";
            stateCell.Style.ForeColor = status.State == PortRuntimeState.Listening ? Color.SeaGreen :
                status.State == PortRuntimeState.Occupied || status.State == PortRuntimeState.Error ? Color.Firebrick : Color.DimGray;
            stateCell.Style.BackColor = status.State == PortRuntimeState.Listening ? Color.FromArgb(229, 248, 240) :
                status.State == PortRuntimeState.Occupied || status.State == PortRuntimeState.Error ? Color.FromArgb(252, 235, 231) :
                Color.FromArgb(246, 248, 250);
        }

        private void RefreshBlockedAddresses()
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(RefreshBlockedAddresses)); }
                catch (InvalidOperationException) { }
                return;
            }

            blockedGrid.Rows.Clear();
            foreach (var address in _engine.GetBlockedAddresses())
            {
                blockedGrid.Rows.Add(address.Address, address.FirstSeenUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                    address.LastSeenUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"), address.LastPort,
                    address.Simulated ? "模拟" : "真实规则");
            }
        }

        private void RefreshLogs()
        {
            if (logCategoryFilter.SelectedIndex < 0)
            {
                return;
            }

            logsGrid.Rows.Clear();
            foreach (var entry in _engine.GetRecentLogs(500).Reverse())
            {
                AddLogRow(entry);
            }
        }

        private void OnLogReceived(LogEntry entry)
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<LogEntry>(OnLogReceived), entry); }
                catch (InvalidOperationException) { }
                return;
            }

            AddLogRow(entry);
        }

        private void AddLogRow(LogEntry entry)
        {
            var filter = Convert.ToString(logCategoryFilter.SelectedItem);
            if (filter != "全部" && filter != entry.Category)
            {
                return;
            }

            logsGrid.Rows.Insert(0, entry.TimestampUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"), entry.Category,
                entry.Action, entry.SourceAddress, entry.Port.HasValue ? entry.Port.Value.ToString() : string.Empty, entry.Message);
            while (logsGrid.Rows.Count > 1000)
            {
                logsGrid.Rows.RemoveAt(logsGrid.Rows.Count - 1);
            }
        }

        private void UpdateActionButtons()
        {
            var statuses = _engine.GetPortStatuses().ToList();
            var listeningCount = statuses.Count(status => status.State == PortRuntimeState.Listening);
            var hasIssue = statuses.Any(status => status.State == PortRuntimeState.Occupied || status.State == PortRuntimeState.Error);
            var hasEnabledPort = HasEnabledPortRow();
            if (listeningCount > 0)
            {
                _hasStartedListening = true;
            }

            if (listeningCount > 0)
            {
                applyButton.Text = "⟳ 保存并重启";
                applyButton.BackColor = Color.FromArgb(37, 141, 113);
                SetServiceStatus(hasIssue ? "● 部分异常（" + listeningCount + "/" + statuses.Count + "）" :
                    "● 运行中（" + listeningCount + "/" + statuses.Count + "）",
                    hasIssue ? Color.FromArgb(201, 126, 40) : Color.FromArgb(39, 137, 88));
            }
            else if (hasIssue)
            {
                applyButton.Text = "重新启动监听";
                applyButton.BackColor = Color.FromArgb(201, 126, 40);
                SetServiceStatus("● 端口占用/异常", Color.FromArgb(196, 72, 67));
            }
            else if (hasEnabledPort)
            {
                applyButton.Text = "▶ 启动监听";
                applyButton.BackColor = Color.FromArgb(39, 137, 88);
                SetServiceStatus(_hasStartedListening ? "● 已停止" : "● 待启动",
                    _hasStartedListening ? Color.FromArgb(62, 116, 184) : Color.FromArgb(201, 126, 40));
            }
            else
            {
                applyButton.Text = "保存配置";
                applyButton.BackColor = Color.FromArgb(62, 116, 184);
                SetServiceStatus("● 未启用", Color.FromArgb(90, 105, 120));
            }

            stopButton.Enabled = listeningCount > 0;
            stopButton.Text = listeningCount > 0 ? "■ 停止监听" : "停止监听";
            stopButton.BackColor = listeningCount > 0 ? Color.FromArgb(196, 72, 67) : Color.FromArgb(90, 105, 120);
        }

        private bool HasEnabledPortRow()
        {
            foreach (DataGridViewRow row in portsGrid.Rows)
            {
                if (Convert.ToBoolean(row.Cells[EnabledColumn].Value ?? false))
                {
                    return true;
                }
            }

            return false;
        }

        private void SetServiceStatus(string text, Color color)
        {
            serviceStatusLabel.Text = text;
            serviceStatusLabel.BackColor = color;
            if (_trayIcon != null)
            {
                var trayText = "Windows Honeypot · " + text.Replace("● ", string.Empty).Trim();
                _trayIcon.Text = trayText.Length > 63 ? trayText.Substring(0, 63) : trayText;
            }
        }

        private void UpdateSecurityStatus()
        {
            var administrator = IsAdministrator();
            privilegeStatusLabel.Text = administrator ? "管理员权限：已提升" : "管理员权限：未提升（真实封禁将失败）";
            privilegeStatusLabel.ForeColor = administrator ? Color.SeaGreen : Color.Firebrick;
            firewallModeLabel.Text = simulateFirewallCheckBox.Checked ? "防火墙：模拟模式（不修改系统）" :
                autoBlockCheckBox.Checked ? "防火墙：真实全局封禁" : "防火墙：自动封禁已停用";
            firewallModeLabel.ForeColor = simulateFirewallCheckBox.Checked || !autoBlockCheckBox.Checked ? Color.DarkOrange : Color.Firebrick;
        }

        private static bool IsAdministrator()
        {
            try
            {
                using (var identity = WindowsIdentity.GetCurrent())
                {
                    return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
                }
            }
            catch (System.Security.SecurityException)
            {
                return false;
            }
        }

        private static string GetStateText(PortRuntimeState state)
        {
            switch (state)
            {
                case PortRuntimeState.Listening: return "监听中";
                case PortRuntimeState.Stopped: return "已停止";
                case PortRuntimeState.Occupied: return "端口被占用";
                case PortRuntimeState.Error: return "错误";
                default: return "未启动";
            }
        }

        private void ShowError(string title, Exception exception)
        {
            MessageBox.Show(this, exception.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
