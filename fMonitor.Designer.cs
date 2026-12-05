// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
namespace FFXISwitchMon {
   partial class fMonitor {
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
         System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fMonitor));
         this.tPoll = new System.Windows.Forms.Timer(this.components);
         this.tStatus = new System.Windows.Forms.NotifyIcon(this.components);
         this.mTray = new System.Windows.Forms.ContextMenuStrip(this.components);
         this.miOptions = new System.Windows.Forms.ToolStripMenuItem();
         this.miRefresh = new System.Windows.Forms.ToolStripMenuItem();
         this.miSwitchNext = new System.Windows.Forms.ToolStripMenuItem();
         this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
         this.miMagnifier = new System.Windows.Forms.ToolStripMenuItem();
         this.miMagnifierOpenAll = new System.Windows.Forms.ToolStripMenuItem();
         this.miMagnifierCloseAll = new System.Windows.Forms.ToolStripMenuItem();
         this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
         this.miNewMagSet = new System.Windows.Forms.ToolStripMenuItem();
         this.miChangeMagSet = new System.Windows.Forms.ToolStripMenuItem();
         this.miRemoveMagSet = new System.Windows.Forms.ToolStripMenuItem();
         this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
         this.miSaveNow = new System.Windows.Forms.ToolStripMenuItem();
         this.miExit = new System.Windows.Forms.ToolStripMenuItem();
         this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
         this.mTray.SuspendLayout();
         this.SuspendLayout();
         // 
         // tStatus
         // 
         this.tStatus.ContextMenuStrip = this.mTray;
         this.tStatus.Icon = ((System.Drawing.Icon)(resources.GetObject("tStatus.Icon")));
         this.tStatus.Text = "FFXI Switch Monitor";
         this.tStatus.Visible = true;
         this.tStatus.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.tStatus_MouseDoubleClick);
         // 
         // mTray
         // 
         this.mTray.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miOptions,
            this.miRefresh,
            this.miSwitchNext,
            this.toolStripSeparator3,
            this.miMagnifier,
            this.miMagnifierOpenAll,
            this.miMagnifierCloseAll,
            this.toolStripSeparator4,
            this.miNewMagSet,
            this.miChangeMagSet,
            this.miRemoveMagSet,
            this.toolStripSeparator2,
            this.miSaveNow,
            this.miExit});
         this.mTray.Name = "mTray";
         this.mTray.Size = new System.Drawing.Size(226, 264);
         // 
         // miOptions
         // 
         this.miOptions.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
         this.miOptions.Image = global::FFXISwitchMon.Properties.Resources.gear_32;
         this.miOptions.ImageTransparentColor = System.Drawing.Color.Fuchsia;
         this.miOptions.Name = "miOptions";
         this.miOptions.Size = new System.Drawing.Size(225, 22);
         this.miOptions.Text = "&Options...";
         this.miOptions.Click += new System.EventHandler(this.miOptions_Click);
         // 
         // miRefresh
         // 
         this.miRefresh.Image = global::FFXISwitchMon.Properties.Resources.SychronizeListHS;
         this.miRefresh.Name = "miRefresh";
         this.miRefresh.Size = new System.Drawing.Size(225, 22);
         this.miRefresh.Text = "&Refresh Game Windows and Controllers";
         this.miRefresh.Click += new System.EventHandler(this.miRefresh_Click);
         this.miSwitchNext.Name = "miSwitchNext";
         this.miSwitchNext.Text = "Switch &Next";
         this.miSwitchNext.Click += new System.EventHandler(this.miSwitchNext_Click);
         // 
         // toolStripSeparator3
         // 
         this.toolStripSeparator3.Name = "toolStripSeparator3";
         this.toolStripSeparator3.Size = new System.Drawing.Size(222, 6);
         // 
         // miMagnifier
         // 
         this.miMagnifier.Image = global::FFXISwitchMon.Properties.Resources.search;
         this.miMagnifier.Name = "miMagnifier";
         this.miMagnifier.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt)
                     | System.Windows.Forms.Keys.M)));
         this.miMagnifier.Size = new System.Drawing.Size(225, 22);
         this.miMagnifier.Text = "New &Magnifier";
         this.miMagnifier.Click += new System.EventHandler(this.miMagnifier_Click);
         // 
         // miMagnifierOpenAll
         // 
         this.miMagnifierOpenAll.Name = "miMagnifierOpenAll";
         this.miMagnifierOpenAll.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt)
                     | System.Windows.Forms.Keys.S)));
         this.miMagnifierOpenAll.Size = new System.Drawing.Size(225, 22);
         this.miMagnifierOpenAll.Text = "Show All Magnifiers";
         this.miMagnifierOpenAll.Click += new System.EventHandler(this.miMagnifierOpenAll_Click);
         // 
         // miMagnifierCloseAll
         // 
         this.miMagnifierCloseAll.Name = "miMagnifierCloseAll";
         this.miMagnifierCloseAll.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Alt)
                     | System.Windows.Forms.Keys.H)));
         this.miMagnifierCloseAll.Size = new System.Drawing.Size(225, 22);
         this.miMagnifierCloseAll.Text = "Hide All Magnifiers";
         this.miMagnifierCloseAll.Click += new System.EventHandler(this.miMagnifierCloseAll_Click);
         // 
         // toolStripSeparator4
         // 
         this.toolStripSeparator4.Name = "toolStripSeparator4";
         this.toolStripSeparator4.Size = new System.Drawing.Size(222, 6);
         // 
         // miNewMagSet
         // 
         this.miNewMagSet.Name = "miNewMagSet";
         this.miNewMagSet.Size = new System.Drawing.Size(225, 22);
         this.miNewMagSet.Text = "New Magnifier Set";
         this.miNewMagSet.Click += new System.EventHandler(this.miNewMagSet_Click);
         // 
         // miChangeMagSet
         // 
         this.miChangeMagSet.Name = "miChangeMagSet";
         this.miChangeMagSet.Size = new System.Drawing.Size(225, 22);
         this.miChangeMagSet.Text = "Change Magnifier Set";
         // 
         // miRemoveMagSet
         // 
         this.miRemoveMagSet.Name = "miRemoveMagSet";
         this.miRemoveMagSet.Size = new System.Drawing.Size(225, 22);
         this.miRemoveMagSet.Text = "Remove Magnifier Set";
         // 
         // toolStripSeparator2
         // 
         this.toolStripSeparator2.Name = "toolStripSeparator2";
         this.toolStripSeparator2.Size = new System.Drawing.Size(222, 6);
         // 
         // miSaveNow
         // 
         this.miSaveNow.Image = global::FFXISwitchMon.Properties.Resources.saveHS;
         this.miSaveNow.Name = "miSaveNow";
         this.miSaveNow.Size = new System.Drawing.Size(225, 22);
         this.miSaveNow.Text = "Save Now";
         this.miSaveNow.Click += new System.EventHandler(this.miSaveNow_Click);
         // 
         // miExit
         // 
         this.miExit.Image = global::FFXISwitchMon.Properties.Resources.DeleteHS;
         this.miExit.Name = "miExit";
         this.miExit.Size = new System.Drawing.Size(225, 22);
         this.miExit.Text = "Exit";
         this.miExit.Click += new System.EventHandler(this.miExit_Click);
         // 
         // toolStripSeparator1
         // 
         this.toolStripSeparator1.Name = "toolStripSeparator1";
         this.toolStripSeparator1.Size = new System.Drawing.Size(149, 6);
         // 
         // fMonitor
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(220, 24);
         this.Name = "fMonitor";
         this.Text = "Switch Monitor";
         this.mTray.ResumeLayout(false);
         this.ResumeLayout(false);

      }

      #endregion

      private System.Windows.Forms.Timer tPoll;
      private System.Windows.Forms.NotifyIcon tStatus;
      private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
      private System.Windows.Forms.ContextMenuStrip mTray;
      private System.Windows.Forms.ToolStripMenuItem miOptions;
      private System.Windows.Forms.ToolStripMenuItem miRefresh;
      private System.Windows.Forms.ToolStripMenuItem miSwitchNext;
      private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
      private System.Windows.Forms.ToolStripMenuItem miMagnifier;
      private System.Windows.Forms.ToolStripMenuItem miMagnifierOpenAll;
      private System.Windows.Forms.ToolStripMenuItem miMagnifierCloseAll;
      private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
      private System.Windows.Forms.ToolStripMenuItem miSaveNow;
      private System.Windows.Forms.ToolStripMenuItem miExit;
      private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
      private System.Windows.Forms.ToolStripMenuItem miNewMagSet;
      private System.Windows.Forms.ToolStripMenuItem miChangeMagSet;
      private System.Windows.Forms.ToolStripMenuItem miRemoveMagSet;
   }
}
