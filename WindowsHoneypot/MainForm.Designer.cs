namespace WindowsHoneypot
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label serviceStatusLabel;
        private System.Windows.Forms.Button applyButton;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.TabControl mainTabControl;
        private System.Windows.Forms.TabPage portsTabPage;
        private System.Windows.Forms.TabPage blockedTabPage;
        private System.Windows.Forms.TabPage logsTabPage;
        private System.Windows.Forms.TabPage settingsTabPage;
        private System.Windows.Forms.Panel portsToolbar;
        private System.Windows.Forms.Button addPortButton;
        private System.Windows.Forms.Button removePortButton;
        private System.Windows.Forms.Button probePortButton;
        private System.Windows.Forms.Label portsHintLabel;
        private System.Windows.Forms.DataGridView portsGrid;
        private System.Windows.Forms.Panel blockedToolbar;
        private System.Windows.Forms.Button unblockButton;
        private System.Windows.Forms.Button refreshBlockedButton;
        private System.Windows.Forms.DataGridView blockedGrid;
        private System.Windows.Forms.Panel logsToolbar;
        private System.Windows.Forms.ComboBox logCategoryFilter;
        private System.Windows.Forms.Button refreshLogsButton;
        private System.Windows.Forms.Button openLogsButton;
        private System.Windows.Forms.DataGridView logsGrid;
        private System.Windows.Forms.Panel settingsPanel;
        private System.Windows.Forms.GroupBox securityGroupBox;
        private System.Windows.Forms.CheckBox autoBlockCheckBox;
        private System.Windows.Forms.CheckBox simulateFirewallCheckBox;
        private System.Windows.Forms.CheckBox autoStartCheckBox;
        private System.Windows.Forms.Label protectedAddressesLabel;
        private System.Windows.Forms.TextBox protectedAddressesTextBox;
        private System.Windows.Forms.Label protectionHelpLabel;
        private System.Windows.Forms.Label securityWarningLabel;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel privilegeStatusLabel;
        private System.Windows.Forms.ToolStripStatusLabel firewallModeLabel;
        private System.Windows.Forms.ToolStripStatusLabel dataPathStatusLabel;
        private System.Windows.Forms.DataGridViewCheckBoxColumn enabledGridColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn serviceNameGridColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn portGridColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionGridColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusGridColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn connectionsGridColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastSeenGridColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn blockedAddressColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn blockedFirstSeenColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn blockedLastSeenColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn blockedLastPortColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn blockedModeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn logTimeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn logCategoryColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn logActionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn logSourceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn logPortColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn logMessageColumn;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.serviceStatusLabel = new System.Windows.Forms.Label();
            this.applyButton = new System.Windows.Forms.Button();
            this.stopButton = new System.Windows.Forms.Button();
            this.mainTabControl = new System.Windows.Forms.TabControl();
            this.portsTabPage = new System.Windows.Forms.TabPage();
            this.portsGrid = new System.Windows.Forms.DataGridView();
            this.portsToolbar = new System.Windows.Forms.Panel();
            this.addPortButton = new System.Windows.Forms.Button();
            this.removePortButton = new System.Windows.Forms.Button();
            this.probePortButton = new System.Windows.Forms.Button();
            this.portsHintLabel = new System.Windows.Forms.Label();
            this.blockedTabPage = new System.Windows.Forms.TabPage();
            this.blockedGrid = new System.Windows.Forms.DataGridView();
            this.blockedToolbar = new System.Windows.Forms.Panel();
            this.unblockButton = new System.Windows.Forms.Button();
            this.refreshBlockedButton = new System.Windows.Forms.Button();
            this.logsTabPage = new System.Windows.Forms.TabPage();
            this.logsGrid = new System.Windows.Forms.DataGridView();
            this.logsToolbar = new System.Windows.Forms.Panel();
            this.logCategoryFilter = new System.Windows.Forms.ComboBox();
            this.refreshLogsButton = new System.Windows.Forms.Button();
            this.openLogsButton = new System.Windows.Forms.Button();
            this.settingsTabPage = new System.Windows.Forms.TabPage();
            this.settingsPanel = new System.Windows.Forms.Panel();
            this.securityGroupBox = new System.Windows.Forms.GroupBox();
            this.autoBlockCheckBox = new System.Windows.Forms.CheckBox();
            this.simulateFirewallCheckBox = new System.Windows.Forms.CheckBox();
            this.autoStartCheckBox = new System.Windows.Forms.CheckBox();
            this.protectedAddressesLabel = new System.Windows.Forms.Label();
            this.protectedAddressesTextBox = new System.Windows.Forms.TextBox();
            this.protectionHelpLabel = new System.Windows.Forms.Label();
            this.securityWarningLabel = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.privilegeStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.firewallModeLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.dataPathStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.enabledGridColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.serviceNameGridColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.portGridColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionGridColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusGridColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.connectionsGridColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastSeenGridColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.blockedAddressColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.blockedFirstSeenColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.blockedLastSeenColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.blockedLastPortColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.blockedModeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.logTimeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.logCategoryColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.logActionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.logSourceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.logPortColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.logMessageColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.headerPanel.SuspendLayout();
            this.mainTabControl.SuspendLayout();
            this.portsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.portsGrid)).BeginInit();
            this.portsToolbar.SuspendLayout();
            this.blockedTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.blockedGrid)).BeginInit();
            this.blockedToolbar.SuspendLayout();
            this.logsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logsGrid)).BeginInit();
            this.logsToolbar.SuspendLayout();
            this.settingsTabPage.SuspendLayout();
            this.settingsPanel.SuspendLayout();
            this.securityGroupBox.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // headerPanel
            //
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(24, 39, 58);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Controls.Add(this.subtitleLabel);
            this.headerPanel.Controls.Add(this.serviceStatusLabel);
            this.headerPanel.Controls.Add(this.applyButton);
            this.headerPanel.Controls.Add(this.stopButton);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1100, 78);
            this.headerPanel.TabIndex = 0;
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 17F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(18, 10);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(228, 31);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Windows Honeypot";
            //
            // subtitleLabel
            //
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(195, 210, 225);
            this.subtitleLabel.Location = new System.Drawing.Point(21, 47);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(320, 17);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "TCP 连接诱捕 · 来源追踪 · Windows 防火墙联动";
            //
            // serviceStatusLabel
            //
            this.serviceStatusLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.serviceStatusLabel.BackColor = System.Drawing.Color.FromArgb(90, 105, 120);
            this.serviceStatusLabel.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.serviceStatusLabel.ForeColor = System.Drawing.Color.White;
            this.serviceStatusLabel.Location = new System.Drawing.Point(620, 24);
            this.serviceStatusLabel.Name = "serviceStatusLabel";
            this.serviceStatusLabel.Size = new System.Drawing.Size(170, 32);
            this.serviceStatusLabel.TabIndex = 2;
            this.serviceStatusLabel.Text = "● 状态检测中";
            this.serviceStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // applyButton
            //
            this.applyButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.applyButton.BackColor = System.Drawing.Color.FromArgb(39, 137, 88);
            this.applyButton.FlatAppearance.BorderSize = 0;
            this.applyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.applyButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.applyButton.ForeColor = System.Drawing.Color.White;
            this.applyButton.Location = new System.Drawing.Point(800, 22);
            this.applyButton.Name = "applyButton";
            this.applyButton.Size = new System.Drawing.Size(160, 36);
            this.applyButton.TabIndex = 3;
            this.applyButton.Text = "启动监听";
            this.applyButton.UseVisualStyleBackColor = false;
            this.applyButton.Click += new System.EventHandler(this.ApplyButton_Click);
            //
            // stopButton
            //
            this.stopButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.stopButton.BackColor = System.Drawing.Color.FromArgb(196, 72, 67);
            this.stopButton.Enabled = false;
            this.stopButton.FlatAppearance.BorderSize = 0;
            this.stopButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.stopButton.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.stopButton.ForeColor = System.Drawing.Color.White;
            this.stopButton.Location = new System.Drawing.Point(970, 22);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(110, 36);
            this.stopButton.TabIndex = 4;
            this.stopButton.Text = "停止监听";
            this.stopButton.UseVisualStyleBackColor = false;
            this.stopButton.Click += new System.EventHandler(this.StopButton_Click);
            //
            // mainTabControl
            //
            this.mainTabControl.Controls.Add(this.portsTabPage);
            this.mainTabControl.Controls.Add(this.blockedTabPage);
            this.mainTabControl.Controls.Add(this.logsTabPage);
            this.mainTabControl.Controls.Add(this.settingsTabPage);
            this.mainTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTabControl.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.mainTabControl.Location = new System.Drawing.Point(0, 78);
            this.mainTabControl.Name = "mainTabControl";
            this.mainTabControl.Padding = new System.Drawing.Point(16, 7);
            this.mainTabControl.SelectedIndex = 0;
            this.mainTabControl.Size = new System.Drawing.Size(1100, 618);
            this.mainTabControl.TabIndex = 1;
            //
            // portsTabPage
            //
            this.portsTabPage.Controls.Add(this.portsGrid);
            this.portsTabPage.Controls.Add(this.portsToolbar);
            this.portsTabPage.Location = new System.Drawing.Point(4, 32);
            this.portsTabPage.Name = "portsTabPage";
            this.portsTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.portsTabPage.Size = new System.Drawing.Size(1092, 582);
            this.portsTabPage.TabIndex = 0;
            this.portsTabPage.Text = "端口管理";
            this.portsTabPage.UseVisualStyleBackColor = true;
            //
            // portsGrid
            //
            this.portsGrid.AllowUserToAddRows = false;
            this.portsGrid.AllowUserToDeleteRows = false;
            this.portsGrid.AllowUserToResizeRows = false;
            this.portsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.portsGrid.BackgroundColor = System.Drawing.Color.White;
            this.portsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.portsGrid.ColumnHeadersHeight = 36;
            this.portsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.enabledGridColumn,
                this.serviceNameGridColumn,
                this.portGridColumn,
                this.descriptionGridColumn,
                this.statusGridColumn,
                this.connectionsGridColumn,
                this.lastSeenGridColumn
            });
            this.portsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.portsGrid.EnableHeadersVisualStyles = false;
            this.portsGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 243, 247);
            this.portsGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(40, 55, 70);
            this.portsGrid.Location = new System.Drawing.Point(12, 60);
            this.portsGrid.MultiSelect = false;
            this.portsGrid.Name = "portsGrid";
            this.portsGrid.RowHeadersVisible = false;
            this.portsGrid.RowTemplate.Height = 32;
            this.portsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.portsGrid.Size = new System.Drawing.Size(1068, 510);
            this.portsGrid.TabIndex = 1;
            this.portsGrid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.PortsGrid_CellValueChanged);
            this.portsGrid.CurrentCellDirtyStateChanged += new System.EventHandler(this.PortsGrid_CurrentCellDirtyStateChanged);
            this.enabledGridColumn.FillWeight = 40F;
            this.enabledGridColumn.HeaderText = "启用";
            this.enabledGridColumn.Name = "Enabled";
            this.serviceNameGridColumn.FillWeight = 75F;
            this.serviceNameGridColumn.HeaderText = "服务名称";
            this.serviceNameGridColumn.Name = "ServiceName";
            this.portGridColumn.FillWeight = 55F;
            this.portGridColumn.HeaderText = "TCP 端口";
            this.portGridColumn.Name = "Port";
            this.descriptionGridColumn.FillWeight = 115F;
            this.descriptionGridColumn.HeaderText = "说明";
            this.descriptionGridColumn.Name = "Description";
            this.statusGridColumn.FillWeight = 180F;
            this.statusGridColumn.HeaderText = "运行状态";
            this.statusGridColumn.Name = "Status";
            this.statusGridColumn.ReadOnly = true;
            this.connectionsGridColumn.FillWeight = 55F;
            this.connectionsGridColumn.HeaderText = "连接数";
            this.connectionsGridColumn.Name = "Connections";
            this.connectionsGridColumn.ReadOnly = true;
            this.lastSeenGridColumn.FillWeight = 100F;
            this.lastSeenGridColumn.HeaderText = "最近访问";
            this.lastSeenGridColumn.Name = "LastSeen";
            this.lastSeenGridColumn.ReadOnly = true;
            //
            // portsToolbar
            //
            this.portsToolbar.Controls.Add(this.addPortButton);
            this.portsToolbar.Controls.Add(this.removePortButton);
            this.portsToolbar.Controls.Add(this.probePortButton);
            this.portsToolbar.Controls.Add(this.portsHintLabel);
            this.portsToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.portsToolbar.Location = new System.Drawing.Point(12, 12);
            this.portsToolbar.Name = "portsToolbar";
            this.portsToolbar.Size = new System.Drawing.Size(1068, 48);
            this.portsToolbar.TabIndex = 0;
            //
            // addPortButton
            //
            this.addPortButton.Location = new System.Drawing.Point(0, 7);
            this.addPortButton.Name = "addPortButton";
            this.addPortButton.Size = new System.Drawing.Size(96, 32);
            this.addPortButton.TabIndex = 0;
            this.addPortButton.Text = "添加端口";
            this.addPortButton.UseVisualStyleBackColor = true;
            this.addPortButton.Click += new System.EventHandler(this.AddPortButton_Click);
            //
            // removePortButton
            //
            this.removePortButton.Location = new System.Drawing.Point(104, 7);
            this.removePortButton.Name = "removePortButton";
            this.removePortButton.Size = new System.Drawing.Size(96, 32);
            this.removePortButton.TabIndex = 1;
            this.removePortButton.Text = "移除端口";
            this.removePortButton.UseVisualStyleBackColor = true;
            this.removePortButton.Click += new System.EventHandler(this.RemovePortButton_Click);
            //
            // probePortButton
            //
            this.probePortButton.Location = new System.Drawing.Point(208, 7);
            this.probePortButton.Name = "probePortButton";
            this.probePortButton.Size = new System.Drawing.Size(112, 32);
            this.probePortButton.TabIndex = 2;
            this.probePortButton.Text = "检测端口占用";
            this.probePortButton.UseVisualStyleBackColor = true;
            this.probePortButton.Click += new System.EventHandler(this.ProbePortButton_Click);
            //
            // portsHintLabel
            //
            this.portsHintLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.portsHintLabel.AutoSize = true;
            this.portsHintLabel.ForeColor = System.Drawing.Color.DimGray;
            this.portsHintLabel.Location = new System.Drawing.Point(541, 15);
            this.portsHintLabel.Name = "portsHintLabel";
            this.portsHintLabel.Size = new System.Drawing.Size(524, 17);
            this.portsHintLabel.TabIndex = 3;
            this.portsHintLabel.Text = "修改后点击“保存并启动”；当前为连接级诱捕，不承载真实业务或完整协议仿真";
            //
            // blockedTabPage
            //
            this.blockedTabPage.Controls.Add(this.blockedGrid);
            this.blockedTabPage.Controls.Add(this.blockedToolbar);
            this.blockedTabPage.Location = new System.Drawing.Point(4, 32);
            this.blockedTabPage.Name = "blockedTabPage";
            this.blockedTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.blockedTabPage.Size = new System.Drawing.Size(1092, 582);
            this.blockedTabPage.TabIndex = 1;
            this.blockedTabPage.Text = "封禁地址";
            this.blockedTabPage.UseVisualStyleBackColor = true;
            //
            // blockedGrid
            //
            this.blockedGrid.AllowUserToAddRows = false;
            this.blockedGrid.AllowUserToDeleteRows = false;
            this.blockedGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.blockedGrid.BackgroundColor = System.Drawing.Color.White;
            this.blockedGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.blockedGrid.ColumnHeadersHeight = 36;
            this.blockedGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.blockedAddressColumn,
                this.blockedFirstSeenColumn,
                this.blockedLastSeenColumn,
                this.blockedLastPortColumn,
                this.blockedModeColumn
            });
            this.blockedGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.blockedGrid.EnableHeadersVisualStyles = false;
            this.blockedGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 243, 247);
            this.blockedGrid.Location = new System.Drawing.Point(12, 60);
            this.blockedGrid.MultiSelect = false;
            this.blockedGrid.Name = "blockedGrid";
            this.blockedGrid.ReadOnly = true;
            this.blockedGrid.RowHeadersVisible = false;
            this.blockedGrid.RowTemplate.Height = 32;
            this.blockedGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.blockedGrid.Size = new System.Drawing.Size(1068, 510);
            this.blockedGrid.TabIndex = 1;
            this.blockedAddressColumn.FillWeight = 110F;
            this.blockedAddressColumn.HeaderText = "来源 IP";
            this.blockedAddressColumn.Name = "Address";
            this.blockedFirstSeenColumn.FillWeight = 110F;
            this.blockedFirstSeenColumn.HeaderText = "首次封禁";
            this.blockedFirstSeenColumn.Name = "FirstSeen";
            this.blockedLastSeenColumn.FillWeight = 110F;
            this.blockedLastSeenColumn.HeaderText = "最近访问";
            this.blockedLastSeenColumn.Name = "BlockedLastSeen";
            this.blockedLastPortColumn.FillWeight = 65F;
            this.blockedLastPortColumn.HeaderText = "最近端口";
            this.blockedLastPortColumn.Name = "LastPort";
            this.blockedModeColumn.FillWeight = 70F;
            this.blockedModeColumn.HeaderText = "规则模式";
            this.blockedModeColumn.Name = "Mode";
            //
            // blockedToolbar
            //
            this.blockedToolbar.Controls.Add(this.unblockButton);
            this.blockedToolbar.Controls.Add(this.refreshBlockedButton);
            this.blockedToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.blockedToolbar.Location = new System.Drawing.Point(12, 12);
            this.blockedToolbar.Name = "blockedToolbar";
            this.blockedToolbar.Size = new System.Drawing.Size(1068, 48);
            this.blockedToolbar.TabIndex = 0;
            //
            // unblockButton
            //
            this.unblockButton.Location = new System.Drawing.Point(0, 7);
            this.unblockButton.Name = "unblockButton";
            this.unblockButton.Size = new System.Drawing.Size(120, 32);
            this.unblockButton.TabIndex = 0;
            this.unblockButton.Text = "解除选中封禁";
            this.unblockButton.UseVisualStyleBackColor = true;
            this.unblockButton.Click += new System.EventHandler(this.UnblockButton_Click);
            //
            // refreshBlockedButton
            //
            this.refreshBlockedButton.Location = new System.Drawing.Point(128, 7);
            this.refreshBlockedButton.Name = "refreshBlockedButton";
            this.refreshBlockedButton.Size = new System.Drawing.Size(88, 32);
            this.refreshBlockedButton.TabIndex = 1;
            this.refreshBlockedButton.Text = "刷新";
            this.refreshBlockedButton.UseVisualStyleBackColor = true;
            this.refreshBlockedButton.Click += new System.EventHandler(this.RefreshBlockedButton_Click);
            //
            // logsTabPage
            //
            this.logsTabPage.Controls.Add(this.logsGrid);
            this.logsTabPage.Controls.Add(this.logsToolbar);
            this.logsTabPage.Location = new System.Drawing.Point(4, 32);
            this.logsTabPage.Name = "logsTabPage";
            this.logsTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.logsTabPage.Size = new System.Drawing.Size(1092, 582);
            this.logsTabPage.TabIndex = 2;
            this.logsTabPage.Text = "事件日志";
            this.logsTabPage.UseVisualStyleBackColor = true;
            //
            // logsGrid
            //
            this.logsGrid.AllowUserToAddRows = false;
            this.logsGrid.AllowUserToDeleteRows = false;
            this.logsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.logsGrid.BackgroundColor = System.Drawing.Color.White;
            this.logsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.logsGrid.ColumnHeadersHeight = 36;
            this.logsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.logTimeColumn,
                this.logCategoryColumn,
                this.logActionColumn,
                this.logSourceColumn,
                this.logPortColumn,
                this.logMessageColumn
            });
            this.logsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logsGrid.EnableHeadersVisualStyles = false;
            this.logsGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(239, 243, 247);
            this.logsGrid.Location = new System.Drawing.Point(12, 60);
            this.logsGrid.Name = "logsGrid";
            this.logsGrid.ReadOnly = true;
            this.logsGrid.RowHeadersVisible = false;
            this.logsGrid.RowTemplate.Height = 30;
            this.logsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.logsGrid.Size = new System.Drawing.Size(1068, 510);
            this.logsGrid.TabIndex = 1;
            this.logTimeColumn.FillWeight = 105F;
            this.logTimeColumn.HeaderText = "时间";
            this.logTimeColumn.Name = "Time";
            this.logCategoryColumn.FillWeight = 50F;
            this.logCategoryColumn.HeaderText = "类别";
            this.logCategoryColumn.Name = "Category";
            this.logActionColumn.FillWeight = 80F;
            this.logActionColumn.HeaderText = "动作";
            this.logActionColumn.Name = "Action";
            this.logSourceColumn.FillWeight = 85F;
            this.logSourceColumn.HeaderText = "来源 IP";
            this.logSourceColumn.Name = "Source";
            this.logPortColumn.FillWeight = 45F;
            this.logPortColumn.HeaderText = "端口";
            this.logPortColumn.Name = "SourcePort";
            this.logMessageColumn.FillWeight = 190F;
            this.logMessageColumn.HeaderText = "详细信息";
            this.logMessageColumn.Name = "Message";
            //
            // logsToolbar
            //
            this.logsToolbar.Controls.Add(this.logCategoryFilter);
            this.logsToolbar.Controls.Add(this.refreshLogsButton);
            this.logsToolbar.Controls.Add(this.openLogsButton);
            this.logsToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.logsToolbar.Location = new System.Drawing.Point(12, 12);
            this.logsToolbar.Name = "logsToolbar";
            this.logsToolbar.Size = new System.Drawing.Size(1068, 48);
            this.logsToolbar.TabIndex = 0;
            //
            // logCategoryFilter
            //
            this.logCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.logCategoryFilter.FormattingEnabled = true;
            this.logCategoryFilter.Items.AddRange(new object[] { "全部", "访问", "封禁", "配置", "系统" });
            this.logCategoryFilter.Location = new System.Drawing.Point(0, 9);
            this.logCategoryFilter.Name = "logCategoryFilter";
            this.logCategoryFilter.Size = new System.Drawing.Size(130, 25);
            this.logCategoryFilter.TabIndex = 0;
            this.logCategoryFilter.SelectedIndexChanged += new System.EventHandler(this.LogCategoryFilter_SelectedIndexChanged);
            //
            // refreshLogsButton
            //
            this.refreshLogsButton.Location = new System.Drawing.Point(142, 7);
            this.refreshLogsButton.Name = "refreshLogsButton";
            this.refreshLogsButton.Size = new System.Drawing.Size(88, 32);
            this.refreshLogsButton.TabIndex = 1;
            this.refreshLogsButton.Text = "刷新";
            this.refreshLogsButton.UseVisualStyleBackColor = true;
            this.refreshLogsButton.Click += new System.EventHandler(this.RefreshLogsButton_Click);
            //
            // openLogsButton
            //
            this.openLogsButton.Location = new System.Drawing.Point(238, 7);
            this.openLogsButton.Name = "openLogsButton";
            this.openLogsButton.Size = new System.Drawing.Size(120, 32);
            this.openLogsButton.TabIndex = 2;
            this.openLogsButton.Text = "打开日志目录";
            this.openLogsButton.UseVisualStyleBackColor = true;
            this.openLogsButton.Click += new System.EventHandler(this.OpenLogsButton_Click);
            //
            // settingsTabPage
            //
            this.settingsTabPage.Controls.Add(this.settingsPanel);
            this.settingsTabPage.Location = new System.Drawing.Point(4, 32);
            this.settingsTabPage.Name = "settingsTabPage";
            this.settingsTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.settingsTabPage.Size = new System.Drawing.Size(1092, 582);
            this.settingsTabPage.TabIndex = 3;
            this.settingsTabPage.Text = "安全设置";
            this.settingsTabPage.UseVisualStyleBackColor = true;
            //
            // settingsPanel
            //
            this.settingsPanel.AutoScroll = true;
            this.settingsPanel.Controls.Add(this.securityGroupBox);
            this.settingsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.settingsPanel.Location = new System.Drawing.Point(12, 12);
            this.settingsPanel.Name = "settingsPanel";
            this.settingsPanel.Size = new System.Drawing.Size(1068, 558);
            this.settingsPanel.TabIndex = 0;
            //
            // securityGroupBox
            //
            this.securityGroupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.securityGroupBox.Controls.Add(this.autoBlockCheckBox);
            this.securityGroupBox.Controls.Add(this.simulateFirewallCheckBox);
            this.securityGroupBox.Controls.Add(this.autoStartCheckBox);
            this.securityGroupBox.Controls.Add(this.protectedAddressesLabel);
            this.securityGroupBox.Controls.Add(this.protectedAddressesTextBox);
            this.securityGroupBox.Controls.Add(this.protectionHelpLabel);
            this.securityGroupBox.Controls.Add(this.securityWarningLabel);
            this.securityGroupBox.Location = new System.Drawing.Point(8, 8);
            this.securityGroupBox.Name = "securityGroupBox";
            this.securityGroupBox.Size = new System.Drawing.Size(1036, 442);
            this.securityGroupBox.TabIndex = 0;
            this.securityGroupBox.TabStop = false;
            this.securityGroupBox.Text = "监听与封禁策略（点击顶部“保存并启动”后生效）";
            //
            // autoBlockCheckBox
            //
            this.autoBlockCheckBox.AutoSize = true;
            this.autoBlockCheckBox.Location = new System.Drawing.Point(22, 35);
            this.autoBlockCheckBox.Name = "autoBlockCheckBox";
            this.autoBlockCheckBox.Size = new System.Drawing.Size(243, 21);
            this.autoBlockCheckBox.TabIndex = 0;
            this.autoBlockCheckBox.Text = "捕获来源 IP 后自动创建全局封禁规则";
            this.autoBlockCheckBox.UseVisualStyleBackColor = true;
            this.autoBlockCheckBox.CheckedChanged += new System.EventHandler(this.SecuritySettingChanged);
            //
            // simulateFirewallCheckBox
            //
            this.simulateFirewallCheckBox.AutoSize = true;
            this.simulateFirewallCheckBox.Location = new System.Drawing.Point(22, 72);
            this.simulateFirewallCheckBox.Name = "simulateFirewallCheckBox";
            this.simulateFirewallCheckBox.Size = new System.Drawing.Size(279, 21);
            this.simulateFirewallCheckBox.TabIndex = 1;
            this.simulateFirewallCheckBox.Text = "模拟防火墙操作（仅记录，不修改系统规则）";
            this.simulateFirewallCheckBox.UseVisualStyleBackColor = true;
            this.simulateFirewallCheckBox.CheckedChanged += new System.EventHandler(this.SecuritySettingChanged);
            //
            // autoStartCheckBox
            //
            this.autoStartCheckBox.AutoSize = true;
            this.autoStartCheckBox.Location = new System.Drawing.Point(22, 109);
            this.autoStartCheckBox.Name = "autoStartCheckBox";
            this.autoStartCheckBox.Size = new System.Drawing.Size(219, 21);
            this.autoStartCheckBox.TabIndex = 2;
            this.autoStartCheckBox.Text = "打开管理界面时自动启动启用端口";
            this.autoStartCheckBox.UseVisualStyleBackColor = true;
            //
            // protectedAddressesLabel
            //
            this.protectedAddressesLabel.AutoSize = true;
            this.protectedAddressesLabel.Location = new System.Drawing.Point(20, 153);
            this.protectedAddressesLabel.Name = "protectedAddressesLabel";
            this.protectedAddressesLabel.Size = new System.Drawing.Size(224, 17);
            this.protectedAddressesLabel.TabIndex = 3;
            this.protectedAddressesLabel.Text = "永不封禁的 IP / CIDR（每行一项）";
            //
            // protectedAddressesTextBox
            //
            this.protectedAddressesTextBox.AcceptsReturn = true;
            this.protectedAddressesTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.protectedAddressesTextBox.Font = new System.Drawing.Font("Consolas", 10F);
            this.protectedAddressesTextBox.Location = new System.Drawing.Point(24, 181);
            this.protectedAddressesTextBox.Multiline = true;
            this.protectedAddressesTextBox.Name = "protectedAddressesTextBox";
            this.protectedAddressesTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.protectedAddressesTextBox.Size = new System.Drawing.Size(984, 112);
            this.protectedAddressesTextBox.TabIndex = 4;
            //
            // protectionHelpLabel
            //
            this.protectionHelpLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.protectionHelpLabel.ForeColor = System.Drawing.Color.DimGray;
            this.protectionHelpLabel.Location = new System.Drawing.Point(21, 307);
            this.protectionHelpLabel.Name = "protectionHelpLabel";
            this.protectionHelpLabel.Size = new System.Drawing.Size(987, 53);
            this.protectionHelpLabel.TabIndex = 5;
            this.protectionHelpLabel.Text = "示例：192.168.10.20 或 192.168.10.0/24。系统始终保护回环、本机网卡、默认网关和 DNS 地址。\r\n远程部署前，请显式加入当前管理机及备用运维出口的 IP 或网段；普通内网地址不会默认全部豁免。";
            //
            // securityWarningLabel
            //
            this.securityWarningLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.securityWarningLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.securityWarningLabel.Location = new System.Drawing.Point(21, 376);
            this.securityWarningLabel.Name = "securityWarningLabel";
            this.securityWarningLabel.Size = new System.Drawing.Size(987, 45);
            this.securityWarningLabel.TabIndex = 6;
            this.securityWarningLabel.Text = "注意：真实封禁覆盖入站、出站、所有防火墙配置文件及全部本地端口，且关闭界面不会移除规则。\r\n建议先在隔离测试服务器启用模拟模式，验证保护和日志策略后再切换真实封禁。";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.privilegeStatusLabel,
                this.firewallModeLabel,
                this.dataPathStatusLabel
            });
            this.statusStrip.Location = new System.Drawing.Point(0, 696);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1100, 24);
            this.statusStrip.TabIndex = 2;
            //
            // privilegeStatusLabel
            //
            this.privilegeStatusLabel.Name = "privilegeStatusLabel";
            this.privilegeStatusLabel.Size = new System.Drawing.Size(128, 19);
            this.privilegeStatusLabel.Text = "管理员权限：检测中";
            //
            // firewallModeLabel
            //
            this.firewallModeLabel.Name = "firewallModeLabel";
            this.firewallModeLabel.Size = new System.Drawing.Size(104, 19);
            this.firewallModeLabel.Text = "防火墙：检测中";
            //
            // dataPathStatusLabel
            //
            this.dataPathStatusLabel.Name = "dataPathStatusLabel";
            this.dataPathStatusLabel.Size = new System.Drawing.Size(961, 19);
            this.dataPathStatusLabel.Spring = true;
            this.dataPathStatusLabel.Text = "数据目录";
            this.dataPathStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 720);
            this.Controls.Add(this.mainTabControl);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 680);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Windows 蜜罐管理控制台";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mainTabControl.ResumeLayout(false);
            this.portsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.portsGrid)).EndInit();
            this.portsToolbar.ResumeLayout(false);
            this.portsToolbar.PerformLayout();
            this.blockedTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.blockedGrid)).EndInit();
            this.blockedToolbar.ResumeLayout(false);
            this.logsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logsGrid)).EndInit();
            this.logsToolbar.ResumeLayout(false);
            this.settingsTabPage.ResumeLayout(false);
            this.settingsPanel.ResumeLayout(false);
            this.securityGroupBox.ResumeLayout(false);
            this.securityGroupBox.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
