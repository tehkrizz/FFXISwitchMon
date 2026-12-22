// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
// Added switch slot numbers and ordering controls on 2026-12-21.
namespace FFXISwitchMon {
   partial class fOptions {
      /// <summary>
      /// Required designer variable.
      /// </summary>
      private System.ComponentModel.IContainer components = null;

      /// <summary>
      /// Clean up any resources being used.
      /// </summary>
      /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
      protected override void Dispose(bool disposing) {
         if (disposing && (components != null)) {
            components.Dispose();
         }
         base.Dispose(disposing);
      }

      #region Windows Form Designer generated code

      /// <summary>
      /// Required method for Designer support - do not modify
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent() {
         this.components = new System.ComponentModel.Container();
         System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fOptions));
         this.gWindowList = new System.Windows.Forms.GroupBox();
         this.lvWindowList = new System.Windows.Forms.ListView();
         this.lvcHwnd = new System.Windows.Forms.ColumnHeader();
         this.lvcClassName = new System.Windows.Forms.ColumnHeader();
         this.lvcFlags = new System.Windows.Forms.ColumnHeader();
         this.lvcCurrent = new System.Windows.Forms.ColumnHeader();
         this.lvcWindowTitle = new System.Windows.Forms.ColumnHeader();
         this.lvcSlot = new System.Windows.Forms.ColumnHeader();
         this.mnuWindowActions = new System.Windows.Forms.ContextMenuStrip(this.components);
         this.miRefreshWindowList = new System.Windows.Forms.ToolStripMenuItem();
         this.miToggleAllowState = new System.Windows.Forms.ToolStripMenuItem();
         this.miMoveWindowUp = new System.Windows.Forms.ToolStripMenuItem();
         this.miMoveWindowDown = new System.Windows.Forms.ToolStripMenuItem();
         this.groupBox2 = new System.Windows.Forms.GroupBox();
         this.rDetectOnSwitch = new System.Windows.Forms.RadioButton();
         this.label2 = new System.Windows.Forms.Label();
         this.txtPollInterval = new System.Windows.Forms.TextBox();
         this.label1 = new System.Windows.Forms.Label();
         this.rDetectPoll = new System.Windows.Forms.RadioButton();
         this.rDetectManually = new System.Windows.Forms.RadioButton();
         this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
         this.label3 = new System.Windows.Forms.Label();
         this.label4 = new System.Windows.Forms.Label();
         this.lstJoysticks = new System.Windows.Forms.ComboBox();
         this.lblCurrentJoystick = new System.Windows.Forms.Label();
         this.groupBox3 = new System.Windows.Forms.GroupBox();
         this.lvGamepadBindList = new System.Windows.Forms.ListView();
         this.chBindAction = new System.Windows.Forms.ColumnHeader();
         this.chBindButton = new System.Windows.Forms.ColumnHeader();
         this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
         this.cmdGamepadAssign = new System.Windows.Forms.Button();
         this.cmdGamepadUnassign = new System.Windows.Forms.Button();
         this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
         this.cmdOK = new System.Windows.Forms.Button();
         this.cmdCancel = new System.Windows.Forms.Button();
         this.lblVersionText = new System.Windows.Forms.Label();
         this.gMagnifierOptions = new System.Windows.Forms.GroupBox();
         this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
         this.txtMagInterval = new System.Windows.Forms.TextBox();
         this.label9 = new System.Windows.Forms.Label();
         this.tabOptions = new System.Windows.Forms.TabControl();
         this.tpGeneral = new System.Windows.Forms.TabPage();
         this.tpGamepad = new System.Windows.Forms.TabPage();
         this.grpGamePad = new System.Windows.Forms.GroupBox();
         this.tpMenu = new System.Windows.Forms.TabPage();
         this.groupBox1 = new System.Windows.Forms.GroupBox();
         this.lvMenuLayout = new System.Windows.Forms.ListView();
         this.chAction = new System.Windows.Forms.ColumnHeader();
         this.chTitle = new System.Windows.Forms.ColumnHeader();
         this.tbMenuLayout = new System.Windows.Forms.ToolStrip();
         this.tbbMenuLayoutUp = new System.Windows.Forms.ToolStripButton();
         this.tbbMenuLayoutDown = new System.Windows.Forms.ToolStripButton();
         this.label13 = new System.Windows.Forms.Label();
         this.groupBox4 = new System.Windows.Forms.GroupBox();
         this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
         this.cmdMenuBackgroundColor = new System.Windows.Forms.Button();
         this.label14 = new System.Windows.Forms.Label();
         this.label15 = new System.Windows.Forms.Label();
         this.label16 = new System.Windows.Forms.Label();
         this.label17 = new System.Windows.Forms.Label();
         this.cmdMenuBaseColor = new System.Windows.Forms.Button();
         this.cmdMenuSelectorColor = new System.Windows.Forms.Button();
         this.cmdMenuTextColor = new System.Windows.Forms.Button();
         this.label18 = new System.Windows.Forms.Label();
         this.udMenuOpacity = new System.Windows.Forms.NumericUpDown();
         this.groupBox5 = new System.Windows.Forms.GroupBox();
         this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
         this.chkMenuPlayAudio = new System.Windows.Forms.CheckBox();
         this.label19 = new System.Windows.Forms.Label();
         this.udMenuSensitivity = new System.Windows.Forms.NumericUpDown();
         this.label20 = new System.Windows.Forms.Label();
         this.udMenuDrawRate = new System.Windows.Forms.NumericUpDown();
         this.ccColor = new System.Windows.Forms.ColorDialog();
         this.gWindowList.SuspendLayout();
         this.mnuWindowActions.SuspendLayout();
         this.groupBox2.SuspendLayout();
         this.tableLayoutPanel2.SuspendLayout();
         this.groupBox3.SuspendLayout();
         this.flowLayoutPanel2.SuspendLayout();
         this.flowLayoutPanel1.SuspendLayout();
         this.gMagnifierOptions.SuspendLayout();
         this.tableLayoutPanel3.SuspendLayout();
         this.tabOptions.SuspendLayout();
         this.tpGeneral.SuspendLayout();
         this.tpGamepad.SuspendLayout();
         this.grpGamePad.SuspendLayout();
         this.tpMenu.SuspendLayout();
         this.groupBox1.SuspendLayout();
         this.tbMenuLayout.SuspendLayout();
         this.groupBox4.SuspendLayout();
         this.tableLayoutPanel4.SuspendLayout();
         ((System.ComponentModel.ISupportInitialize)(this.udMenuOpacity)).BeginInit();
         this.groupBox5.SuspendLayout();
         this.tableLayoutPanel5.SuspendLayout();
         ((System.ComponentModel.ISupportInitialize)(this.udMenuSensitivity)).BeginInit();
         ((System.ComponentModel.ISupportInitialize)(this.udMenuDrawRate)).BeginInit();
         this.SuspendLayout();
         // 
         // gWindowList
         // 
         this.gWindowList.AutoSize = true;
         this.gWindowList.Controls.Add(this.lvWindowList);
         this.gWindowList.Controls.Add(this.groupBox2);
         this.gWindowList.Dock = System.Windows.Forms.DockStyle.Fill;
         this.gWindowList.Location = new System.Drawing.Point(3, 3);
         this.gWindowList.Name = "gWindowList";
         this.gWindowList.Padding = new System.Windows.Forms.Padding(5);
         this.gWindowList.Size = new System.Drawing.Size(386, 344);
         this.gWindowList.TabIndex = 0;
         this.gWindowList.TabStop = false;
         this.gWindowList.Text = "FFXI Window List";
         // 
         // lvWindowList
         // 
         this.lvWindowList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.lvcHwnd,
            this.lvcClassName,
            this.lvcFlags,
            this.lvcCurrent,
            this.lvcWindowTitle,
            this.lvcSlot});
         this.lvWindowList.AllowDrop = true;
         this.lvWindowList.ContextMenuStrip = this.mnuWindowActions;
         this.lvWindowList.Dock = System.Windows.Forms.DockStyle.Fill;
         this.lvWindowList.FullRowSelect = true;
         this.lvWindowList.GridLines = true;
         this.lvWindowList.HideSelection = false;
         this.lvWindowList.Location = new System.Drawing.Point(5, 18);
         this.lvWindowList.Name = "lvWindowList";
         this.lvWindowList.ShowItemToolTips = true;
         this.lvWindowList.Size = new System.Drawing.Size(376, 203);
         this.lvWindowList.TabIndex = 0;
         this.lvWindowList.UseCompatibleStateImageBehavior = false;
         this.lvWindowList.View = System.Windows.Forms.View.Details;
         this.lvWindowList.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.lvWindowList_ItemDrag);
         this.lvWindowList.DragEnter += new System.Windows.Forms.DragEventHandler(this.lvWindowList_DragOver);
         this.lvWindowList.DragOver += new System.Windows.Forms.DragEventHandler(this.lvWindowList_DragOver);
         this.lvWindowList.DragDrop += new System.Windows.Forms.DragEventHandler(this.lvWindowList_DragDrop);
         // 
         // lvcHwnd
         // 
         this.lvcHwnd.DisplayIndex = 2;
         this.lvcHwnd.Text = "hWnd";
         this.lvcHwnd.Width = 66;
         // 
         // lvcClassName
         // 
         this.lvcClassName.DisplayIndex = 3;
         this.lvcClassName.Text = "Class Name";
         this.lvcClassName.Width = 0; // Retain the column data for diagnostics.
         // 
         // lvcFlags
         // 
         this.lvcFlags.DisplayIndex = 4;
         this.lvcFlags.Text = "Flags";
         this.lvcFlags.Width = 43;
         // 
         // lvcCurrent
         // 
         this.lvcCurrent.DisplayIndex = 0;
         this.lvcCurrent.Text = "*";
         this.lvcCurrent.Width = 23;
         // 
         // lvcWindowTitle
         // 
         this.lvcWindowTitle.DisplayIndex = 1;
         this.lvcWindowTitle.Text = "Window Title";
         this.lvcWindowTitle.Width = 188;
         //
         // lvcSlot
         //
         this.lvcSlot.DisplayIndex = 0;
         this.lvcSlot.Text = "Slot";
         this.lvcSlot.Width = 37;
         // 
         // mnuWindowActions
         // 
         this.mnuWindowActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miRefreshWindowList,
            this.miMoveWindowUp,
            this.miMoveWindowDown,
            this.miToggleAllowState});
         this.mnuWindowActions.Name = "mnuWindowActions";
         this.mnuWindowActions.Size = new System.Drawing.Size(215, 92);
         this.mnuWindowActions.Opening += new System.ComponentModel.CancelEventHandler(this.mnuWindowActions_Opening);
         // 
         // miRefreshWindowList
         // 
         this.miRefreshWindowList.Name = "miRefreshWindowList";
         this.miRefreshWindowList.Size = new System.Drawing.Size(214, 22);
         this.miRefreshWindowList.Text = "&Refresh Window List";
         this.miRefreshWindowList.Click += new System.EventHandler(this.miRefreshWindowList_Click);
         // 
         // miToggleAllowState
         // 
         this.miToggleAllowState.Name = "miToggleAllowState";
         this.miToggleAllowState.Size = new System.Drawing.Size(214, 22);
         this.miToggleAllowState.Text = "Allow/Deny Window Switch";
         this.miToggleAllowState.Click += new System.EventHandler(this.miToggleAllowState_Click);
         //
         // miMoveWindowUp
         //
         this.miMoveWindowUp.Name = "miMoveWindowUp";
         this.miMoveWindowUp.Size = new System.Drawing.Size(214, 22);
         this.miMoveWindowUp.Text = "Move Up";
         this.miMoveWindowUp.Click += new System.EventHandler(this.miMoveWindowUp_Click);
         //
         // miMoveWindowDown
         //
         this.miMoveWindowDown.Name = "miMoveWindowDown";
         this.miMoveWindowDown.Size = new System.Drawing.Size(214, 22);
         this.miMoveWindowDown.Text = "Move Down";
         this.miMoveWindowDown.Click += new System.EventHandler(this.miMoveWindowDown_Click);
         // 
         // groupBox2
         // 
         this.groupBox2.Controls.Add(this.rDetectOnSwitch);
         this.groupBox2.Controls.Add(this.label2);
         this.groupBox2.Controls.Add(this.txtPollInterval);
         this.groupBox2.Controls.Add(this.label1);
         this.groupBox2.Controls.Add(this.rDetectPoll);
         this.groupBox2.Controls.Add(this.rDetectManually);
         this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
         this.groupBox2.Location = new System.Drawing.Point(5, 221);
         this.groupBox2.Name = "groupBox2";
         this.groupBox2.Size = new System.Drawing.Size(376, 118);
         this.groupBox2.TabIndex = 1;
         this.groupBox2.TabStop = false;
         this.groupBox2.Text = "Detection Control";
         // 
         // rDetectOnSwitch
         // 
         this.rDetectOnSwitch.AutoSize = true;
         this.rDetectOnSwitch.Location = new System.Drawing.Point(6, 91);
         this.rDetectOnSwitch.Name = "rDetectOnSwitch";
         this.rDetectOnSwitch.Size = new System.Drawing.Size(166, 17);
         this.rDetectOnSwitch.TabIndex = 6;
         this.rDetectOnSwitch.TabStop = true;
         this.rDetectOnSwitch.Text = "When I switch game windows";
         this.rDetectOnSwitch.UseVisualStyleBackColor = true;
         this.rDetectOnSwitch.CheckedChanged += new System.EventHandler(this.GatherModeChanged);
         // 
         // label2
         // 
         this.label2.AutoSize = true;
         this.label2.Location = new System.Drawing.Point(149, 45);
         this.label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
         this.label2.Name = "label2";
         this.label2.Size = new System.Drawing.Size(69, 13);
         this.label2.TabIndex = 5;
         this.label2.Text = "(milliseconds)";
         // 
         // txtPollInterval
         // 
         this.txtPollInterval.Location = new System.Drawing.Point(87, 42);
         this.txtPollInterval.Name = "txtPollInterval";
         this.txtPollInterval.Size = new System.Drawing.Size(58, 20);
         this.txtPollInterval.TabIndex = 3;
         // 
         // label1
         // 
         this.label1.AutoSize = true;
         this.label1.Location = new System.Drawing.Point(22, 45);
         this.label1.Margin = new System.Windows.Forms.Padding(0);
         this.label1.Name = "label1";
         this.label1.Size = new System.Drawing.Size(62, 13);
         this.label1.TabIndex = 4;
         this.label1.Text = "Poll Interval";
         this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
         // 
         // rDetectPoll
         // 
         this.rDetectPoll.AutoSize = true;
         this.rDetectPoll.Location = new System.Drawing.Point(6, 19);
         this.rDetectPoll.Name = "rDetectPoll";
         this.rDetectPoll.Size = new System.Drawing.Size(177, 17);
         this.rDetectPoll.TabIndex = 1;
         this.rDetectPoll.Text = "Poll the Window List Periodically";
         this.rDetectPoll.UseVisualStyleBackColor = true;
         this.rDetectPoll.CheckedChanged += new System.EventHandler(this.GatherModeChanged);
         // 
         // rDetectManually
         // 
         this.rDetectManually.AutoSize = true;
         this.rDetectManually.Checked = true;
         this.rDetectManually.Location = new System.Drawing.Point(6, 68);
         this.rDetectManually.Name = "rDetectManually";
         this.rDetectManually.Size = new System.Drawing.Size(165, 17);
         this.rDetectManually.TabIndex = 1;
         this.rDetectManually.TabStop = true;
         this.rDetectManually.Text = "Only when I manually Refresh";
         this.rDetectManually.UseVisualStyleBackColor = true;
         this.rDetectManually.CheckedChanged += new System.EventHandler(this.GatherModeChanged);
         // 
         // tableLayoutPanel2
         // 
         this.tableLayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
         this.tableLayoutPanel2.ColumnCount = 2;
         this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
         this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
         this.tableLayoutPanel2.Controls.Add(this.label3, 0, 0);
         this.tableLayoutPanel2.Controls.Add(this.label4, 1, 0);
         this.tableLayoutPanel2.Controls.Add(this.lstJoysticks, 0, 1);
         this.tableLayoutPanel2.Controls.Add(this.lblCurrentJoystick, 1, 1);
         this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
         this.tableLayoutPanel2.Location = new System.Drawing.Point(5, 18);
         this.tableLayoutPanel2.Name = "tableLayoutPanel2";
         this.tableLayoutPanel2.RowCount = 2;
         this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
         this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel2.Size = new System.Drawing.Size(376, 45);
         this.tableLayoutPanel2.TabIndex = 5;
         // 
         // label3
         // 
         this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                     | System.Windows.Forms.AnchorStyles.Right)));
         this.label3.AutoSize = true;
         this.label3.Location = new System.Drawing.Point(3, 5);
         this.label3.Name = "label3";
         this.label3.Size = new System.Drawing.Size(182, 13);
         this.label3.TabIndex = 1;
         this.label3.Text = "Perferred Gamepad";
         // 
         // label4
         // 
         this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                     | System.Windows.Forms.AnchorStyles.Right)));
         this.label4.AutoSize = true;
         this.label4.Location = new System.Drawing.Point(191, 5);
         this.label4.Name = "label4";
         this.label4.Size = new System.Drawing.Size(182, 13);
         this.label4.TabIndex = 2;
         this.label4.Text = "Active Gamepad";
         // 
         // lstJoysticks
         // 
         this.lstJoysticks.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.lstJoysticks.FormattingEnabled = true;
         this.lstJoysticks.Location = new System.Drawing.Point(3, 21);
         this.lstJoysticks.Name = "lstJoysticks";
         this.lstJoysticks.Size = new System.Drawing.Size(182, 21);
         this.lstJoysticks.TabIndex = 0;
         this.lstJoysticks.SelectedIndexChanged += new System.EventHandler(this.lstJoysticks_SelectedIndexChanged);
         // 
         // lblCurrentJoystick
         // 
         this.lblCurrentJoystick.AutoSize = true;
         this.lblCurrentJoystick.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
         this.lblCurrentJoystick.Dock = System.Windows.Forms.DockStyle.Fill;
         this.lblCurrentJoystick.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
         this.lblCurrentJoystick.Location = new System.Drawing.Point(191, 21);
         this.lblCurrentJoystick.Margin = new System.Windows.Forms.Padding(3);
         this.lblCurrentJoystick.Name = "lblCurrentJoystick";
         this.lblCurrentJoystick.Size = new System.Drawing.Size(182, 21);
         this.lblCurrentJoystick.TabIndex = 3;
         this.lblCurrentJoystick.Text = "Unknown Gamepad";
         this.lblCurrentJoystick.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
         // 
         // groupBox3
         // 
         this.groupBox3.AutoSize = true;
         this.groupBox3.Controls.Add(this.lvGamepadBindList);
         this.groupBox3.Controls.Add(this.flowLayoutPanel2);
         this.groupBox3.Dock = System.Windows.Forms.DockStyle.Fill;
         this.groupBox3.Location = new System.Drawing.Point(3, 73);
         this.groupBox3.Name = "groupBox3";
         this.groupBox3.Padding = new System.Windows.Forms.Padding(5);
         this.groupBox3.Size = new System.Drawing.Size(386, 319);
         this.groupBox3.TabIndex = 4;
         this.groupBox3.TabStop = false;
         this.groupBox3.Text = "Actions";
         // 
         // lvGamepadBindList
         // 
         this.lvGamepadBindList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chBindAction,
            this.chBindButton});
         this.lvGamepadBindList.Dock = System.Windows.Forms.DockStyle.Fill;
         this.lvGamepadBindList.FullRowSelect = true;
         this.lvGamepadBindList.GridLines = true;
         this.lvGamepadBindList.HideSelection = false;
         this.lvGamepadBindList.Location = new System.Drawing.Point(5, 18);
         this.lvGamepadBindList.Name = "lvGamepadBindList";
         this.lvGamepadBindList.Size = new System.Drawing.Size(376, 267);
         this.lvGamepadBindList.TabIndex = 4;
         this.lvGamepadBindList.UseCompatibleStateImageBehavior = false;
         this.lvGamepadBindList.View = System.Windows.Forms.View.Details;
         // 
         // chBindAction
         // 
         this.chBindAction.Text = "Action";
         this.chBindAction.Width = 238;
         // 
         // chBindButton
         // 
         this.chBindButton.Text = "Button";
         this.chBindButton.Width = 108;
         // 
         // flowLayoutPanel2
         // 
         this.flowLayoutPanel2.AutoSize = true;
         this.flowLayoutPanel2.Controls.Add(this.cmdGamepadAssign);
         this.flowLayoutPanel2.Controls.Add(this.cmdGamepadUnassign);
         this.flowLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
         this.flowLayoutPanel2.Location = new System.Drawing.Point(5, 285);
         this.flowLayoutPanel2.Name = "flowLayoutPanel2";
         this.flowLayoutPanel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
         this.flowLayoutPanel2.Size = new System.Drawing.Size(376, 29);
         this.flowLayoutPanel2.TabIndex = 6;
         // 
         // cmdGamepadAssign
         // 
         this.cmdGamepadAssign.Location = new System.Drawing.Point(298, 3);
         this.cmdGamepadAssign.Name = "cmdGamepadAssign";
         this.cmdGamepadAssign.Size = new System.Drawing.Size(75, 23);
         this.cmdGamepadAssign.TabIndex = 5;
         this.cmdGamepadAssign.Text = "Assign...";
         this.cmdGamepadAssign.UseVisualStyleBackColor = true;
         this.cmdGamepadAssign.Click += new System.EventHandler(this.cmdGamepadAssign_Click);
         // 
         // cmdGamepadUnassign
         // 
         this.cmdGamepadUnassign.Location = new System.Drawing.Point(217, 3);
         this.cmdGamepadUnassign.Name = "cmdGamepadUnassign";
         this.cmdGamepadUnassign.Size = new System.Drawing.Size(75, 23);
         this.cmdGamepadUnassign.TabIndex = 6;
         this.cmdGamepadUnassign.Text = "Unassign";
         this.cmdGamepadUnassign.UseVisualStyleBackColor = true;
         this.cmdGamepadUnassign.Click += new System.EventHandler(this.cmdGamepadUnassign_Click);
         // 
         // flowLayoutPanel1
         // 
         this.flowLayoutPanel1.AutoSize = true;
         this.flowLayoutPanel1.Controls.Add(this.cmdOK);
         this.flowLayoutPanel1.Controls.Add(this.cmdCancel);
         this.flowLayoutPanel1.Controls.Add(this.lblVersionText);
         this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
         this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
         this.flowLayoutPanel1.Location = new System.Drawing.Point(5, 422);
         this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
         this.flowLayoutPanel1.Name = "flowLayoutPanel1";
         this.flowLayoutPanel1.Size = new System.Drawing.Size(400, 29);
         this.flowLayoutPanel1.TabIndex = 2;
         // 
         // cmdOK
         // 
         this.cmdOK.Location = new System.Drawing.Point(322, 3);
         this.cmdOK.Name = "cmdOK";
         this.cmdOK.Size = new System.Drawing.Size(75, 23);
         this.cmdOK.TabIndex = 0;
         this.cmdOK.Text = "&Ok";
         this.cmdOK.UseVisualStyleBackColor = true;
         this.cmdOK.Click += new System.EventHandler(this.cmdOK_Click);
         // 
         // cmdCancel
         // 
         this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
         this.cmdCancel.Location = new System.Drawing.Point(241, 3);
         this.cmdCancel.Name = "cmdCancel";
         this.cmdCancel.Size = new System.Drawing.Size(75, 23);
         this.cmdCancel.TabIndex = 1;
         this.cmdCancel.Text = "&Cancel";
         this.cmdCancel.UseVisualStyleBackColor = true;
         this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
         // 
         // lblVersionText
         // 
         this.lblVersionText.Anchor = System.Windows.Forms.AnchorStyles.Left;
         this.lblVersionText.AutoSize = true;
         this.flowLayoutPanel1.SetFlowBreak(this.lblVersionText, true);
         this.lblVersionText.Location = new System.Drawing.Point(103, 8);
         this.lblVersionText.Name = "lblVersionText";
         this.lblVersionText.Size = new System.Drawing.Size(132, 13);
         this.lblVersionText.TabIndex = 2;
         this.lblVersionText.Text = "FFXI Switch Monitor vx.x.x";
         this.lblVersionText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
         // 
         // gMagnifierOptions
         // 
         this.gMagnifierOptions.AutoSize = true;
         this.gMagnifierOptions.Controls.Add(this.tableLayoutPanel3);
         this.gMagnifierOptions.Dock = System.Windows.Forms.DockStyle.Bottom;
         this.gMagnifierOptions.Location = new System.Drawing.Point(3, 347);
         this.gMagnifierOptions.Name = "gMagnifierOptions";
         this.gMagnifierOptions.Size = new System.Drawing.Size(386, 45);
         this.gMagnifierOptions.TabIndex = 3;
         this.gMagnifierOptions.TabStop = false;
         this.gMagnifierOptions.Text = "Magnification";
         // 
         // tableLayoutPanel3
         // 
         this.tableLayoutPanel3.AutoSize = true;
         this.tableLayoutPanel3.ColumnCount = 2;
         this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
         this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
         this.tableLayoutPanel3.Controls.Add(this.txtMagInterval, 1, 0);
         this.tableLayoutPanel3.Controls.Add(this.label9, 0, 0);
         this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
         this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 16);
         this.tableLayoutPanel3.Name = "tableLayoutPanel3";
         this.tableLayoutPanel3.RowCount = 1;
         this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel3.Size = new System.Drawing.Size(380, 26);
         this.tableLayoutPanel3.TabIndex = 0;
         // 
         // txtMagInterval
         // 
         this.txtMagInterval.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.txtMagInterval.Location = new System.Drawing.Point(101, 3);
         this.txtMagInterval.Name = "txtMagInterval";
         this.txtMagInterval.Size = new System.Drawing.Size(276, 20);
         this.txtMagInterval.TabIndex = 1;
         // 
         // label9
         // 
         this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.label9.AutoSize = true;
         this.label9.Location = new System.Drawing.Point(3, 6);
         this.label9.Name = "label9";
         this.label9.Size = new System.Drawing.Size(92, 13);
         this.label9.TabIndex = 0;
         this.label9.Text = "Refresh Rate (ms)";
         // 
         // tabOptions
         // 
         this.tabOptions.Controls.Add(this.tpGeneral);
         this.tabOptions.Controls.Add(this.tpGamepad);
         this.tabOptions.Controls.Add(this.tpMenu);
         this.tabOptions.Dock = System.Windows.Forms.DockStyle.Fill;
         this.tabOptions.Location = new System.Drawing.Point(5, 5);
         this.tabOptions.Name = "tabOptions";
         this.tabOptions.SelectedIndex = 0;
         this.tabOptions.Size = new System.Drawing.Size(400, 417);
         this.tabOptions.TabIndex = 4;
         // 
         // tpGeneral
         // 
         this.tpGeneral.Controls.Add(this.gWindowList);
         this.tpGeneral.Controls.Add(this.gMagnifierOptions);
         this.tpGeneral.Location = new System.Drawing.Point(4, 22);
         this.tpGeneral.Name = "tpGeneral";
         this.tpGeneral.Padding = new System.Windows.Forms.Padding(3);
         this.tpGeneral.Size = new System.Drawing.Size(392, 395);
         this.tpGeneral.TabIndex = 0;
         this.tpGeneral.Text = "General";
         this.tpGeneral.UseVisualStyleBackColor = true;
         // 
         // tpGamepad
         // 
         this.tpGamepad.Controls.Add(this.groupBox3);
         this.tpGamepad.Controls.Add(this.grpGamePad);
         this.tpGamepad.Location = new System.Drawing.Point(4, 22);
         this.tpGamepad.Name = "tpGamepad";
         this.tpGamepad.Padding = new System.Windows.Forms.Padding(3);
         this.tpGamepad.Size = new System.Drawing.Size(392, 395);
         this.tpGamepad.TabIndex = 1;
         this.tpGamepad.Text = "Gamepad";
         this.tpGamepad.UseVisualStyleBackColor = true;
         // 
         // grpGamePad
         // 
         this.grpGamePad.Controls.Add(this.tableLayoutPanel2);
         this.grpGamePad.Dock = System.Windows.Forms.DockStyle.Top;
         this.grpGamePad.Location = new System.Drawing.Point(3, 3);
         this.grpGamePad.Name = "grpGamePad";
         this.grpGamePad.Padding = new System.Windows.Forms.Padding(5);
         this.grpGamePad.Size = new System.Drawing.Size(386, 70);
         this.grpGamePad.TabIndex = 1;
         this.grpGamePad.TabStop = false;
         this.grpGamePad.Text = "GamePad";
         // 
         // tpMenu
         // 
         this.tpMenu.Controls.Add(this.groupBox1);
         this.tpMenu.Controls.Add(this.groupBox4);
         this.tpMenu.Controls.Add(this.groupBox5);
         this.tpMenu.Location = new System.Drawing.Point(4, 22);
         this.tpMenu.Name = "tpMenu";
         this.tpMenu.Padding = new System.Windows.Forms.Padding(3);
         this.tpMenu.Size = new System.Drawing.Size(392, 391);
         this.tpMenu.TabIndex = 2;
         this.tpMenu.Text = "Menu";
         this.tpMenu.UseVisualStyleBackColor = true;
         // 
         // groupBox1
         // 
         this.groupBox1.Controls.Add(this.lvMenuLayout);
         this.groupBox1.Controls.Add(this.tbMenuLayout);
         this.groupBox1.Controls.Add(this.label13);
         this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
         this.groupBox1.Location = new System.Drawing.Point(3, 3);
         this.groupBox1.Name = "groupBox1";
         this.groupBox1.Size = new System.Drawing.Size(386, 145);
         this.groupBox1.TabIndex = 1;
         this.groupBox1.TabStop = false;
         this.groupBox1.Text = "Layout";
         // 
         // lvMenuLayout
         // 
         this.lvMenuLayout.CheckBoxes = true;
         this.lvMenuLayout.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chAction,
            this.chTitle});
         this.lvMenuLayout.Dock = System.Windows.Forms.DockStyle.Fill;
         this.lvMenuLayout.FullRowSelect = true;
         this.lvMenuLayout.GridLines = true;
         this.lvMenuLayout.HideSelection = false;
         this.lvMenuLayout.Location = new System.Drawing.Point(3, 16);
         this.lvMenuLayout.MultiSelect = false;
         this.lvMenuLayout.Name = "lvMenuLayout";
         this.lvMenuLayout.Size = new System.Drawing.Size(357, 74);
         this.lvMenuLayout.TabIndex = 0;
         this.lvMenuLayout.UseCompatibleStateImageBehavior = false;
         this.lvMenuLayout.View = System.Windows.Forms.View.Details;
         this.lvMenuLayout.DoubleClick += new System.EventHandler(this.lvMenuLayout_DoubleClick);
         this.lvMenuLayout.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.lvMenuLayout_KeyPress);
         // 
         // chAction
         // 
         this.chAction.Text = "Action";
         this.chAction.Width = 149;
         // 
         // chTitle
         // 
         this.chTitle.Text = "Title";
         this.chTitle.Width = 180;
         // 
         // tbMenuLayout
         // 
         this.tbMenuLayout.Dock = System.Windows.Forms.DockStyle.Right;
         this.tbMenuLayout.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
         this.tbMenuLayout.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tbbMenuLayoutUp,
            this.tbbMenuLayoutDown});
         this.tbMenuLayout.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
         this.tbMenuLayout.Location = new System.Drawing.Point(360, 16);
         this.tbMenuLayout.Name = "tbMenuLayout";
         this.tbMenuLayout.Padding = new System.Windows.Forms.Padding(0);
         this.tbMenuLayout.Size = new System.Drawing.Size(23, 74);
         this.tbMenuLayout.TabIndex = 2;
         this.tbMenuLayout.Text = "toolStrip1";
         // 
         // tbbMenuLayoutUp
         // 
         this.tbbMenuLayoutUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
         this.tbbMenuLayoutUp.Image = global::FFXISwitchMon.Properties.Resources.arrowup;
         this.tbbMenuLayoutUp.ImageTransparentColor = System.Drawing.Color.Magenta;
         this.tbbMenuLayoutUp.Name = "tbbMenuLayoutUp";
         this.tbbMenuLayoutUp.Size = new System.Drawing.Size(22, 20);
         this.tbbMenuLayoutUp.Text = "Prioritize Higher";
         this.tbbMenuLayoutUp.Click += new System.EventHandler(this.tbbMenuLayoutUp_Click);
         // 
         // tbbMenuLayoutDown
         // 
         this.tbbMenuLayoutDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
         this.tbbMenuLayoutDown.Image = global::FFXISwitchMon.Properties.Resources.arrowdown;
         this.tbbMenuLayoutDown.ImageTransparentColor = System.Drawing.Color.Magenta;
         this.tbbMenuLayoutDown.Name = "tbbMenuLayoutDown";
         this.tbbMenuLayoutDown.Size = new System.Drawing.Size(22, 20);
         this.tbbMenuLayoutDown.Text = "Prioritize Lower";
         this.tbbMenuLayoutDown.Click += new System.EventHandler(this.tbbMenuLayoutDown_Click);
         // 
         // label13
         // 
         this.label13.AutoSize = true;
         this.label13.Dock = System.Windows.Forms.DockStyle.Bottom;
         this.label13.Location = new System.Drawing.Point(3, 90);
         this.label13.Name = "label13";
         this.label13.Size = new System.Drawing.Size(352, 52);
         this.label13.TabIndex = 3;
         this.label13.Text = "Text Tokens:\r\n%magstate% - Displays Hide or Show based on active magnifier window" +
             "s.\r\n%curset% - The name of the current magnifier set\r\n%nextset% - The name of th" +
             "e next magnifier set in the cycle list";
         // 
         // groupBox4
         // 
         this.groupBox4.Controls.Add(this.tableLayoutPanel4);
         this.groupBox4.Dock = System.Windows.Forms.DockStyle.Bottom;
         this.groupBox4.Location = new System.Drawing.Point(3, 148);
         this.groupBox4.Name = "groupBox4";
         this.groupBox4.Size = new System.Drawing.Size(386, 145);
         this.groupBox4.TabIndex = 2;
         this.groupBox4.TabStop = false;
         this.groupBox4.Text = "Appearance";
         // 
         // tableLayoutPanel4
         // 
         this.tableLayoutPanel4.ColumnCount = 2;
         this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
         this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
         this.tableLayoutPanel4.Controls.Add(this.cmdMenuBackgroundColor, 1, 0);
         this.tableLayoutPanel4.Controls.Add(this.label14, 0, 0);
         this.tableLayoutPanel4.Controls.Add(this.label15, 0, 1);
         this.tableLayoutPanel4.Controls.Add(this.label16, 0, 2);
         this.tableLayoutPanel4.Controls.Add(this.label17, 0, 3);
         this.tableLayoutPanel4.Controls.Add(this.cmdMenuBaseColor, 1, 1);
         this.tableLayoutPanel4.Controls.Add(this.cmdMenuSelectorColor, 1, 2);
         this.tableLayoutPanel4.Controls.Add(this.cmdMenuTextColor, 1, 3);
         this.tableLayoutPanel4.Controls.Add(this.label18, 0, 4);
         this.tableLayoutPanel4.Controls.Add(this.udMenuOpacity, 1, 4);
         this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
         this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 16);
         this.tableLayoutPanel4.Name = "tableLayoutPanel4";
         this.tableLayoutPanel4.RowCount = 6;
         this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel4.Size = new System.Drawing.Size(380, 126);
         this.tableLayoutPanel4.TabIndex = 2;
         // 
         // cmdMenuBackgroundColor
         // 
         this.cmdMenuBackgroundColor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.cmdMenuBackgroundColor.BackColor = System.Drawing.Color.Black;
         this.cmdMenuBackgroundColor.Location = new System.Drawing.Point(325, 1);
         this.cmdMenuBackgroundColor.Margin = new System.Windows.Forms.Padding(1);
         this.cmdMenuBackgroundColor.Name = "cmdMenuBackgroundColor";
         this.cmdMenuBackgroundColor.Size = new System.Drawing.Size(54, 23);
         this.cmdMenuBackgroundColor.TabIndex = 0;
         this.cmdMenuBackgroundColor.UseVisualStyleBackColor = false;
         this.cmdMenuBackgroundColor.Click += new System.EventHandler(this.cmdMenuBackgroundColor_Click);
         // 
         // label14
         // 
         this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.label14.AutoSize = true;
         this.label14.Location = new System.Drawing.Point(3, 6);
         this.label14.Name = "label14";
         this.label14.Size = new System.Drawing.Size(318, 13);
         this.label14.TabIndex = 1;
         this.label14.Text = "Background Color";
         // 
         // label15
         // 
         this.label15.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.label15.AutoSize = true;
         this.label15.Location = new System.Drawing.Point(3, 31);
         this.label15.Name = "label15";
         this.label15.Size = new System.Drawing.Size(318, 13);
         this.label15.TabIndex = 2;
         this.label15.Text = "Base Color";
         // 
         // label16
         // 
         this.label16.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.label16.AutoSize = true;
         this.label16.Location = new System.Drawing.Point(3, 56);
         this.label16.Name = "label16";
         this.label16.Size = new System.Drawing.Size(318, 13);
         this.label16.TabIndex = 3;
         this.label16.Text = "Selector Color";
         // 
         // label17
         // 
         this.label17.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.label17.AutoSize = true;
         this.label17.Location = new System.Drawing.Point(3, 81);
         this.label17.Name = "label17";
         this.label17.Size = new System.Drawing.Size(318, 13);
         this.label17.TabIndex = 4;
         this.label17.Text = "Text Color";
         // 
         // cmdMenuBaseColor
         // 
         this.cmdMenuBaseColor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.cmdMenuBaseColor.BackColor = System.Drawing.Color.Black;
         this.cmdMenuBaseColor.Location = new System.Drawing.Point(325, 26);
         this.cmdMenuBaseColor.Margin = new System.Windows.Forms.Padding(1);
         this.cmdMenuBaseColor.Name = "cmdMenuBaseColor";
         this.cmdMenuBaseColor.Size = new System.Drawing.Size(54, 23);
         this.cmdMenuBaseColor.TabIndex = 5;
         this.cmdMenuBaseColor.UseVisualStyleBackColor = false;
         this.cmdMenuBaseColor.Click += new System.EventHandler(this.cmdMenuBaseColor_Click);
         // 
         // cmdMenuSelectorColor
         // 
         this.cmdMenuSelectorColor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.cmdMenuSelectorColor.BackColor = System.Drawing.Color.Black;
         this.cmdMenuSelectorColor.Location = new System.Drawing.Point(325, 51);
         this.cmdMenuSelectorColor.Margin = new System.Windows.Forms.Padding(1);
         this.cmdMenuSelectorColor.Name = "cmdMenuSelectorColor";
         this.cmdMenuSelectorColor.Size = new System.Drawing.Size(54, 23);
         this.cmdMenuSelectorColor.TabIndex = 6;
         this.cmdMenuSelectorColor.UseVisualStyleBackColor = false;
         this.cmdMenuSelectorColor.Click += new System.EventHandler(this.cmdMenuSelectorColor_Click);
         // 
         // cmdMenuTextColor
         // 
         this.cmdMenuTextColor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.cmdMenuTextColor.BackColor = System.Drawing.Color.Black;
         this.cmdMenuTextColor.Location = new System.Drawing.Point(325, 76);
         this.cmdMenuTextColor.Margin = new System.Windows.Forms.Padding(1);
         this.cmdMenuTextColor.Name = "cmdMenuTextColor";
         this.cmdMenuTextColor.Size = new System.Drawing.Size(54, 23);
         this.cmdMenuTextColor.TabIndex = 7;
         this.cmdMenuTextColor.UseVisualStyleBackColor = false;
         this.cmdMenuTextColor.Click += new System.EventHandler(this.cmdMenuTextColor_Click);
         // 
         // label18
         // 
         this.label18.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.label18.AutoSize = true;
         this.label18.Location = new System.Drawing.Point(3, 106);
         this.label18.Name = "label18";
         this.label18.Size = new System.Drawing.Size(318, 13);
         this.label18.TabIndex = 8;
         this.label18.Text = "Opacity";
         // 
         // udMenuOpacity
         // 
         this.udMenuOpacity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.udMenuOpacity.Location = new System.Drawing.Point(327, 103);
         this.udMenuOpacity.Name = "udMenuOpacity";
         this.udMenuOpacity.Size = new System.Drawing.Size(50, 20);
         this.udMenuOpacity.TabIndex = 9;
         // 
         // groupBox5
         // 
         this.groupBox5.Controls.Add(this.tableLayoutPanel5);
         this.groupBox5.Dock = System.Windows.Forms.DockStyle.Bottom;
         this.groupBox5.Location = new System.Drawing.Point(3, 293);
         this.groupBox5.Name = "groupBox5";
         this.groupBox5.Size = new System.Drawing.Size(386, 95);
         this.groupBox5.TabIndex = 3;
         this.groupBox5.TabStop = false;
         this.groupBox5.Text = "Behavior";
         // 
         // tableLayoutPanel5
         // 
         this.tableLayoutPanel5.ColumnCount = 2;
         this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
         this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 56F));
         this.tableLayoutPanel5.Controls.Add(this.chkMenuPlayAudio, 0, 0);
         this.tableLayoutPanel5.Controls.Add(this.label19, 0, 1);
         this.tableLayoutPanel5.Controls.Add(this.udMenuSensitivity, 1, 1);
         this.tableLayoutPanel5.Controls.Add(this.label20, 0, 2);
         this.tableLayoutPanel5.Controls.Add(this.udMenuDrawRate, 1, 2);
         this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
         this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 16);
         this.tableLayoutPanel5.Name = "tableLayoutPanel5";
         this.tableLayoutPanel5.RowCount = 4;
         this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle());
         this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
         this.tableLayoutPanel5.Size = new System.Drawing.Size(380, 76);
         this.tableLayoutPanel5.TabIndex = 0;
         // 
         // chkMenuPlayAudio
         // 
         this.chkMenuPlayAudio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.chkMenuPlayAudio.AutoSize = true;
         this.tableLayoutPanel5.SetColumnSpan(this.chkMenuPlayAudio, 2);
         this.chkMenuPlayAudio.Location = new System.Drawing.Point(3, 3);
         this.chkMenuPlayAudio.Name = "chkMenuPlayAudio";
         this.chkMenuPlayAudio.Size = new System.Drawing.Size(374, 17);
         this.chkMenuPlayAudio.TabIndex = 0;
         this.chkMenuPlayAudio.Text = "Play confirmation sound when menu item selected";
         this.chkMenuPlayAudio.UseVisualStyleBackColor = true;
         // 
         // label19
         // 
         this.label19.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.label19.AutoSize = true;
         this.label19.Location = new System.Drawing.Point(3, 29);
         this.label19.Name = "label19";
         this.label19.Size = new System.Drawing.Size(318, 13);
         this.label19.TabIndex = 1;
         this.label19.Text = "Analog Sensitivity (Distance from center; Up to 30k)";
         // 
         // udMenuSensitivity
         // 
         this.udMenuSensitivity.Increment = new decimal(new int[] {
            500,
            0,
            0,
            0});
         this.udMenuSensitivity.Location = new System.Drawing.Point(327, 26);
         this.udMenuSensitivity.Maximum = new decimal(new int[] {
            30000,
            0,
            0,
            0});
         this.udMenuSensitivity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
         this.udMenuSensitivity.Name = "udMenuSensitivity";
         this.udMenuSensitivity.Size = new System.Drawing.Size(50, 20);
         this.udMenuSensitivity.TabIndex = 2;
         this.udMenuSensitivity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
         // 
         // label20
         // 
         this.label20.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.label20.AutoSize = true;
         this.label20.Location = new System.Drawing.Point(3, 55);
         this.label20.Name = "label20";
         this.label20.Size = new System.Drawing.Size(318, 13);
         this.label20.TabIndex = 3;
         this.label20.Text = "Draw Rate (ms)";
         // 
         // udMenuDrawRate
         // 
         this.udMenuDrawRate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
         this.udMenuDrawRate.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
         this.udMenuDrawRate.Location = new System.Drawing.Point(327, 52);
         this.udMenuDrawRate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
         this.udMenuDrawRate.Name = "udMenuDrawRate";
         this.udMenuDrawRate.Size = new System.Drawing.Size(50, 20);
         this.udMenuDrawRate.TabIndex = 4;
         this.udMenuDrawRate.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
         // 
         // ccColor
         // 
         this.ccColor.FullOpen = true;
         // 
         // fOptions
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(410, 456);
         this.Controls.Add(this.tabOptions);
         this.Controls.Add(this.flowLayoutPanel1);
         this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
         this.MinimumSize = new System.Drawing.Size(315, 485);
         this.Name = "fOptions";
         this.Padding = new System.Windows.Forms.Padding(5);
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
         this.Text = "Options";
         this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.fOptions_FormClosed);
         this.Load += new System.EventHandler(this.fOptions_Load);
         this.gWindowList.ResumeLayout(false);
         this.mnuWindowActions.ResumeLayout(false);
         this.groupBox2.ResumeLayout(false);
         this.groupBox2.PerformLayout();
         this.tableLayoutPanel2.ResumeLayout(false);
         this.tableLayoutPanel2.PerformLayout();
         this.groupBox3.ResumeLayout(false);
         this.groupBox3.PerformLayout();
         this.flowLayoutPanel2.ResumeLayout(false);
         this.flowLayoutPanel1.ResumeLayout(false);
         this.flowLayoutPanel1.PerformLayout();
         this.gMagnifierOptions.ResumeLayout(false);
         this.gMagnifierOptions.PerformLayout();
         this.tableLayoutPanel3.ResumeLayout(false);
         this.tableLayoutPanel3.PerformLayout();
         this.tabOptions.ResumeLayout(false);
         this.tpGeneral.ResumeLayout(false);
         this.tpGeneral.PerformLayout();
         this.tpGamepad.ResumeLayout(false);
         this.tpGamepad.PerformLayout();
         this.grpGamePad.ResumeLayout(false);
         this.tpMenu.ResumeLayout(false);
         this.groupBox1.ResumeLayout(false);
         this.groupBox1.PerformLayout();
         this.tbMenuLayout.ResumeLayout(false);
         this.tbMenuLayout.PerformLayout();
         this.groupBox4.ResumeLayout(false);
         this.tableLayoutPanel4.ResumeLayout(false);
         this.tableLayoutPanel4.PerformLayout();
         ((System.ComponentModel.ISupportInitialize)(this.udMenuOpacity)).EndInit();
         this.groupBox5.ResumeLayout(false);
         this.tableLayoutPanel5.ResumeLayout(false);
         this.tableLayoutPanel5.PerformLayout();
         ((System.ComponentModel.ISupportInitialize)(this.udMenuSensitivity)).EndInit();
         ((System.ComponentModel.ISupportInitialize)(this.udMenuDrawRate)).EndInit();
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.GroupBox gWindowList;
      private System.Windows.Forms.ListView lvWindowList;
      private System.Windows.Forms.GroupBox groupBox2;
      private System.Windows.Forms.ColumnHeader lvcHwnd;
      private System.Windows.Forms.ColumnHeader lvcClassName;
      private System.Windows.Forms.RadioButton rDetectManually;
      private System.Windows.Forms.TextBox txtPollInterval;
      private System.Windows.Forms.Label label1;
      private System.Windows.Forms.RadioButton rDetectPoll;
      private System.Windows.Forms.Label label2;
      private System.Windows.Forms.Label label4;
      private System.Windows.Forms.Label label3;
      private System.Windows.Forms.ComboBox lstJoysticks;
      private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
      private System.Windows.Forms.Label lblCurrentJoystick;
      private System.Windows.Forms.GroupBox groupBox3;
      private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
      private System.Windows.Forms.Button cmdOK;
      private System.Windows.Forms.Button cmdCancel;
      private System.Windows.Forms.GroupBox gMagnifierOptions;
      private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
      private System.Windows.Forms.TextBox txtMagInterval;
      private System.Windows.Forms.Label label9;
      private System.Windows.Forms.ColumnHeader lvcFlags;
      private System.Windows.Forms.ColumnHeader lvcCurrent;
      private System.Windows.Forms.ColumnHeader lvcWindowTitle;
      private System.Windows.Forms.ColumnHeader lvcSlot;
      private System.Windows.Forms.ContextMenuStrip mnuWindowActions;
      private System.Windows.Forms.ToolStripMenuItem miRefreshWindowList;
      private System.Windows.Forms.ToolStripMenuItem miToggleAllowState;
      private System.Windows.Forms.ToolStripMenuItem miMoveWindowUp;
      private System.Windows.Forms.ToolStripMenuItem miMoveWindowDown;
      private System.Windows.Forms.RadioButton rDetectOnSwitch;
      private System.Windows.Forms.Label lblVersionText;
      private System.Windows.Forms.TabControl tabOptions;
      private System.Windows.Forms.TabPage tpGeneral;
      private System.Windows.Forms.TabPage tpGamepad;
      private System.Windows.Forms.TabPage tpMenu;
      private System.Windows.Forms.GroupBox grpGamePad;
      private System.Windows.Forms.GroupBox groupBox1;
      private System.Windows.Forms.ListView lvMenuLayout;
      private System.Windows.Forms.ToolStrip tbMenuLayout;
      private System.Windows.Forms.ColumnHeader chTitle;
      private System.Windows.Forms.Label label13;
      private System.Windows.Forms.GroupBox groupBox4;
      private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
      private System.Windows.Forms.Button cmdMenuBackgroundColor;
      private System.Windows.Forms.Label label14;
      private System.Windows.Forms.Label label15;
      private System.Windows.Forms.Label label16;
      private System.Windows.Forms.Label label17;
      private System.Windows.Forms.Button cmdMenuBaseColor;
      private System.Windows.Forms.Button cmdMenuSelectorColor;
      private System.Windows.Forms.Button cmdMenuTextColor;
      private System.Windows.Forms.Label label18;
      private System.Windows.Forms.NumericUpDown udMenuOpacity;
      private System.Windows.Forms.GroupBox groupBox5;
      private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
      private System.Windows.Forms.CheckBox chkMenuPlayAudio;
      private System.Windows.Forms.Label label19;
      private System.Windows.Forms.ColumnHeader chAction;
      private System.Windows.Forms.ColorDialog ccColor;
      private System.Windows.Forms.ListView lvGamepadBindList;
      private System.Windows.Forms.ColumnHeader chBindAction;
      private System.Windows.Forms.ColumnHeader chBindButton;
      private System.Windows.Forms.NumericUpDown udMenuSensitivity;
      private System.Windows.Forms.Label label20;
      private System.Windows.Forms.NumericUpDown udMenuDrawRate;
      private System.Windows.Forms.ToolStripButton tbbMenuLayoutUp;
      private System.Windows.Forms.ToolStripButton tbbMenuLayoutDown;
      private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
      private System.Windows.Forms.Button cmdGamepadAssign;
      private System.Windows.Forms.Button cmdGamepadUnassign;
   }
}
