namespace TimeTrackerApp
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.panel3 = new System.Windows.Forms.Panel();
            this.lbTitle = new System.Windows.Forms.Label();
            this.guna2ControlBox3 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.guna2ControlBox1 = new Guna.UI2.WinForms.Guna2ControlBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnConfiguration = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel8 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnIgnoredProcess = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel7 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnAppsAndCategories = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel6 = new Guna.UI2.WinForms.Guna2Panel();
            this.btnDashBoard = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel5 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.guna2Panel9 = new Guna.UI2.WinForms.Guna2Panel();
            this.panCenter = new Guna.UI2.WinForms.Guna2Panel();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "Time Tracker";
            this.notifyIcon1.Visible = true;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.lbTitle);
            this.panel3.Controls.Add(this.guna2ControlBox3);
            this.panel3.Controls.Add(this.guna2ControlBox1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(84, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(966, 58);
            this.panel3.TabIndex = 3;
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.Font = new System.Drawing.Font("Cairo SemiBold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitle.Location = new System.Drawing.Point(6, 9);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(116, 40);
            this.lbTitle.TabIndex = 3;
            this.lbTitle.Text = "DashBoard";
            // 
            // guna2ControlBox3
            // 
            this.guna2ControlBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox3.BackColor = System.Drawing.Color.Transparent;
            this.guna2ControlBox3.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
            this.guna2ControlBox3.FillColor = System.Drawing.Color.Transparent;
            this.guna2ControlBox3.HoverState.Parent = this.guna2ControlBox3;
            this.guna2ControlBox3.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(104)))), ((int)(((byte)(86)))));
            this.guna2ControlBox3.Location = new System.Drawing.Point(884, 15);
            this.guna2ControlBox3.Name = "guna2ControlBox3";
            this.guna2ControlBox3.ShadowDecoration.Parent = this.guna2ControlBox3;
            this.guna2ControlBox3.Size = new System.Drawing.Size(32, 28);
            this.guna2ControlBox3.TabIndex = 2;
            // 
            // guna2ControlBox1
            // 
            this.guna2ControlBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2ControlBox1.BackColor = System.Drawing.Color.Transparent;
            this.guna2ControlBox1.FillColor = System.Drawing.Color.Transparent;
            this.guna2ControlBox1.HoverState.Parent = this.guna2ControlBox1;
            this.guna2ControlBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(104)))), ((int)(((byte)(86)))));
            this.guna2ControlBox1.Location = new System.Drawing.Point(922, 15);
            this.guna2ControlBox1.Name = "guna2ControlBox1";
            this.guna2ControlBox1.ShadowDecoration.Parent = this.guna2ControlBox1;
            this.guna2ControlBox1.Size = new System.Drawing.Size(32, 28);
            this.guna2ControlBox1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.guna2Panel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(84, 740);
            this.panel2.TabIndex = 2;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BorderRadius = 40;
            this.guna2Panel1.Controls.Add(this.btnConfiguration);
            this.guna2Panel1.Controls.Add(this.guna2Panel8);
            this.guna2Panel1.Controls.Add(this.btnIgnoredProcess);
            this.guna2Panel1.Controls.Add(this.guna2Panel7);
            this.guna2Panel1.Controls.Add(this.btnAppsAndCategories);
            this.guna2Panel1.Controls.Add(this.guna2Panel6);
            this.guna2Panel1.Controls.Add(this.btnDashBoard);
            this.guna2Panel1.Controls.Add(this.guna2Panel5);
            this.guna2Panel1.Controls.Add(this.guna2Panel4);
            this.guna2Panel1.Controls.Add(this.guna2Panel3);
            this.guna2Panel1.Controls.Add(this.guna2Panel2);
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(104)))), ((int)(((byte)(86)))));
            this.guna2Panel1.Location = new System.Drawing.Point(-31, 256);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.ShadowDecoration.Parent = this.guna2Panel1;
            this.guna2Panel1.Size = new System.Drawing.Size(84, 226);
            this.guna2Panel1.TabIndex = 0;
            // 
            // btnConfiguration
            // 
            this.btnConfiguration.Animated = true;
            this.btnConfiguration.BackColor = System.Drawing.Color.Transparent;
            this.btnConfiguration.BorderRadius = 10;
            this.btnConfiguration.CheckedState.Parent = this.btnConfiguration;
            this.btnConfiguration.CustomImages.Parent = this.btnConfiguration;
            this.btnConfiguration.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnConfiguration.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(104)))), ((int)(((byte)(86)))));
            this.btnConfiguration.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConfiguration.ForeColor = System.Drawing.Color.White;
            this.btnConfiguration.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(238)))));
            this.btnConfiguration.HoverState.Image = ((System.Drawing.Image)(resources.GetObject("btnConfiguration.HoverState.Image")));
            this.btnConfiguration.HoverState.Parent = this.btnConfiguration;
            this.btnConfiguration.Image = ((System.Drawing.Image)(resources.GetObject("btnConfiguration.Image")));
            this.btnConfiguration.Location = new System.Drawing.Point(38, 158);
            this.btnConfiguration.Name = "btnConfiguration";
            this.btnConfiguration.ShadowDecoration.Parent = this.btnConfiguration;
            this.btnConfiguration.Size = new System.Drawing.Size(39, 35);
            this.btnConfiguration.TabIndex = 11;
            this.btnConfiguration.Click += new System.EventHandler(this.btnConfiguration_Click);
            // 
            // guna2Panel8
            // 
            this.guna2Panel8.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel8.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel8.Location = new System.Drawing.Point(38, 150);
            this.guna2Panel8.Name = "guna2Panel8";
            this.guna2Panel8.ShadowDecoration.Parent = this.guna2Panel8;
            this.guna2Panel8.Size = new System.Drawing.Size(39, 8);
            this.guna2Panel8.TabIndex = 9;
            // 
            // btnIgnoredProcess
            // 
            this.btnIgnoredProcess.Animated = true;
            this.btnIgnoredProcess.BackColor = System.Drawing.Color.Transparent;
            this.btnIgnoredProcess.BorderRadius = 10;
            this.btnIgnoredProcess.CheckedState.Parent = this.btnIgnoredProcess;
            this.btnIgnoredProcess.CustomImages.Parent = this.btnIgnoredProcess;
            this.btnIgnoredProcess.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnIgnoredProcess.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(104)))), ((int)(((byte)(86)))));
            this.btnIgnoredProcess.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnIgnoredProcess.ForeColor = System.Drawing.Color.White;
            this.btnIgnoredProcess.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(238)))));
            this.btnIgnoredProcess.HoverState.Image = ((System.Drawing.Image)(resources.GetObject("btnIgnoredProcess.HoverState.Image")));
            this.btnIgnoredProcess.HoverState.Parent = this.btnIgnoredProcess;
            this.btnIgnoredProcess.Image = ((System.Drawing.Image)(resources.GetObject("btnIgnoredProcess.Image")));
            this.btnIgnoredProcess.Location = new System.Drawing.Point(38, 115);
            this.btnIgnoredProcess.Name = "btnIgnoredProcess";
            this.btnIgnoredProcess.ShadowDecoration.Parent = this.btnIgnoredProcess;
            this.btnIgnoredProcess.Size = new System.Drawing.Size(39, 35);
            this.btnIgnoredProcess.TabIndex = 8;
            this.btnIgnoredProcess.Click += new System.EventHandler(this.btnIgnoredProcess_Click);
            // 
            // guna2Panel7
            // 
            this.guna2Panel7.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel7.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel7.Location = new System.Drawing.Point(38, 107);
            this.guna2Panel7.Name = "guna2Panel7";
            this.guna2Panel7.ShadowDecoration.Parent = this.guna2Panel7;
            this.guna2Panel7.Size = new System.Drawing.Size(39, 8);
            this.guna2Panel7.TabIndex = 7;
            // 
            // btnAppsAndCategories
            // 
            this.btnAppsAndCategories.Animated = true;
            this.btnAppsAndCategories.BackColor = System.Drawing.Color.Transparent;
            this.btnAppsAndCategories.BorderRadius = 10;
            this.btnAppsAndCategories.CheckedState.Parent = this.btnAppsAndCategories;
            this.btnAppsAndCategories.CustomImages.Parent = this.btnAppsAndCategories;
            this.btnAppsAndCategories.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAppsAndCategories.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(104)))), ((int)(((byte)(86)))));
            this.btnAppsAndCategories.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAppsAndCategories.ForeColor = System.Drawing.Color.White;
            this.btnAppsAndCategories.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(238)))));
            this.btnAppsAndCategories.HoverState.Image = ((System.Drawing.Image)(resources.GetObject("btnAppsAndCategories.HoverState.Image")));
            this.btnAppsAndCategories.HoverState.Parent = this.btnAppsAndCategories;
            this.btnAppsAndCategories.Image = ((System.Drawing.Image)(resources.GetObject("btnAppsAndCategories.Image")));
            this.btnAppsAndCategories.Location = new System.Drawing.Point(38, 72);
            this.btnAppsAndCategories.Name = "btnAppsAndCategories";
            this.btnAppsAndCategories.ShadowDecoration.Parent = this.btnAppsAndCategories;
            this.btnAppsAndCategories.Size = new System.Drawing.Size(39, 35);
            this.btnAppsAndCategories.TabIndex = 6;
            this.btnAppsAndCategories.Click += new System.EventHandler(this.btnAppsAndCategories_Click);
            // 
            // guna2Panel6
            // 
            this.guna2Panel6.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel6.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel6.Location = new System.Drawing.Point(38, 64);
            this.guna2Panel6.Name = "guna2Panel6";
            this.guna2Panel6.ShadowDecoration.Parent = this.guna2Panel6;
            this.guna2Panel6.Size = new System.Drawing.Size(39, 8);
            this.guna2Panel6.TabIndex = 5;
            // 
            // btnDashBoard
            // 
            this.btnDashBoard.Animated = true;
            this.btnDashBoard.BackColor = System.Drawing.Color.Transparent;
            this.btnDashBoard.BorderRadius = 10;
            this.btnDashBoard.CheckedState.Parent = this.btnDashBoard;
            this.btnDashBoard.CustomImages.Parent = this.btnDashBoard;
            this.btnDashBoard.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDashBoard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(104)))), ((int)(((byte)(86)))));
            this.btnDashBoard.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDashBoard.ForeColor = System.Drawing.Color.White;
            this.btnDashBoard.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(238)))));
            this.btnDashBoard.HoverState.Image = ((System.Drawing.Image)(resources.GetObject("btnDashBoard.HoverState.Image")));
            this.btnDashBoard.HoverState.Parent = this.btnDashBoard;
            this.btnDashBoard.Image = ((System.Drawing.Image)(resources.GetObject("btnDashBoard.Image")));
            this.btnDashBoard.Location = new System.Drawing.Point(38, 29);
            this.btnDashBoard.Name = "btnDashBoard";
            this.btnDashBoard.ShadowDecoration.Parent = this.btnDashBoard;
            this.btnDashBoard.Size = new System.Drawing.Size(39, 35);
            this.btnDashBoard.TabIndex = 4;
            this.btnDashBoard.Click += new System.EventHandler(this.btnDashBoard_Click);
            // 
            // guna2Panel5
            // 
            this.guna2Panel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel5.Dock = System.Windows.Forms.DockStyle.Right;
            this.guna2Panel5.Location = new System.Drawing.Point(77, 29);
            this.guna2Panel5.Name = "guna2Panel5";
            this.guna2Panel5.ShadowDecoration.Parent = this.guna2Panel5;
            this.guna2Panel5.Size = new System.Drawing.Size(7, 168);
            this.guna2Panel5.TabIndex = 3;
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel4.Dock = System.Windows.Forms.DockStyle.Left;
            this.guna2Panel4.Location = new System.Drawing.Point(0, 29);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.ShadowDecoration.Parent = this.guna2Panel4;
            this.guna2Panel4.Size = new System.Drawing.Size(38, 168);
            this.guna2Panel4.TabIndex = 2;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 197);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.ShadowDecoration.Parent = this.guna2Panel3;
            this.guna2Panel3.Size = new System.Drawing.Size(84, 29);
            this.guna2Panel3.TabIndex = 1;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.ShadowDecoration.Parent = this.guna2Panel2;
            this.guna2Panel2.Size = new System.Drawing.Size(84, 29);
            this.guna2Panel2.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(84, 696);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(966, 44);
            this.panel1.TabIndex = 0;
            // 
            // guna2Panel9
            // 
            this.guna2Panel9.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel9.Dock = System.Windows.Forms.DockStyle.Right;
            this.guna2Panel9.Location = new System.Drawing.Point(1036, 58);
            this.guna2Panel9.Name = "guna2Panel9";
            this.guna2Panel9.ShadowDecoration.Parent = this.guna2Panel9;
            this.guna2Panel9.Size = new System.Drawing.Size(14, 638);
            this.guna2Panel9.TabIndex = 4;
            // 
            // panCenter
            // 
            this.panCenter.BackColor = System.Drawing.Color.Transparent;
            this.panCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panCenter.Location = new System.Drawing.Point(84, 58);
            this.panCenter.Name = "panCenter";
            this.panCenter.ShadowDecoration.Parent = this.panCenter;
            this.panCenter.Size = new System.Drawing.Size(952, 638);
            this.panCenter.TabIndex = 5;
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(241)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(1050, 740);
            this.Controls.Add(this.panCenter);
            this.Controls.Add(this.guna2Panel9);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.guna2Panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Button btnDashBoard;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel8;
        private Guna.UI2.WinForms.Guna2Button btnIgnoredProcess;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel7;
        private Guna.UI2.WinForms.Guna2Button btnAppsAndCategories;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel6;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel5;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private System.Windows.Forms.Label lbTitle;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox3;
        private Guna.UI2.WinForms.Guna2ControlBox guna2ControlBox1;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel9;
        private Guna.UI2.WinForms.Guna2Panel panCenter;
        private Guna.UI2.WinForms.Guna2Button btnConfiguration;
    }
}

