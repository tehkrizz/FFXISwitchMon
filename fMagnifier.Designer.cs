namespace FFXISwitchMon {
   partial class fMagnifier {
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
         this.mOptions = new System.Windows.Forms.ContextMenuStrip(this.components);
         this.miLockSource = new System.Windows.Forms.ToolStripMenuItem();
         this.miPanMode = new System.Windows.Forms.ToolStripMenuItem();
         this.miAlwaysOnTop = new System.Windows.Forms.ToolStripMenuItem();
         this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
         this.miCloseMag = new System.Windows.Forms.ToolStripMenuItem();
         this.miKillMag = new System.Windows.Forms.ToolStripMenuItem();
         this.mOptions.SuspendLayout();
         this.SuspendLayout();
         // 
         // mOptions
         // 
         this.mOptions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miLockSource,
            this.miPanMode,
            this.miAlwaysOnTop,
            this.toolStripSeparator1,
            this.miCloseMag,
            this.miKillMag});
         this.mOptions.Name = "mOptions";
         this.mOptions.Size = new System.Drawing.Size(184, 142);
         // 
         // miLockSource
         // 
         this.miLockSource.CheckOnClick = true;
         this.miLockSource.Name = "miLockSource";
         this.miLockSource.Size = new System.Drawing.Size(183, 22);
         this.miLockSource.Text = "Lock Source";
         this.miLockSource.Click += new System.EventHandler(this.miLockSource_Click);
         // 
         // miPanMode
         // 
         this.miPanMode.CheckOnClick = true;
         this.miPanMode.Image = global::FFXISwitchMon.Properties.Resources.lockitem;
         this.miPanMode.Name = "miPanMode";
         this.miPanMode.Size = new System.Drawing.Size(183, 22);
         this.miPanMode.Text = "Lock Window";
         this.miPanMode.Click += new System.EventHandler(this.miPanMode_Click);
         // 
         // miAlwaysOnTop
         // 
         this.miAlwaysOnTop.CheckOnClick = true;
         this.miAlwaysOnTop.Name = "miAlwaysOnTop";
         this.miAlwaysOnTop.Size = new System.Drawing.Size(183, 22);
         this.miAlwaysOnTop.Text = "Always On Top";
         this.miAlwaysOnTop.Click += new System.EventHandler(this.miAlwaysOnTop_Click);
         // 
         // toolStripSeparator1
         // 
         this.toolStripSeparator1.Name = "toolStripSeparator1";
         this.toolStripSeparator1.Size = new System.Drawing.Size(180, 6);
         // 
         // miCloseMag
         // 
         this.miCloseMag.Name = "miCloseMag";
         this.miCloseMag.Size = new System.Drawing.Size(183, 22);
         this.miCloseMag.Text = "Hide Magnifier";
         this.miCloseMag.Click += new System.EventHandler(this.miCloseMag_Click);
         // 
         // miKillMag
         // 
         this.miKillMag.Image = global::FFXISwitchMon.Properties.Resources.DeleteHS;
         this.miKillMag.Name = "miKillMag";
         this.miKillMag.Size = new System.Drawing.Size(183, 22);
         this.miKillMag.Text = "Remove Window State";
         this.miKillMag.Click += new System.EventHandler(this.miKillMag_Click);
         // 
         // fMagnifier
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.BackColor = System.Drawing.Color.Fuchsia;
         this.ClientSize = new System.Drawing.Size(292, 266);
         this.ContextMenuStrip = this.mOptions;
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
         this.Name = "fMagnifier";
         this.ShowInTaskbar = false;
         this.Text = "Magnifier";
         this.TopMost = true;
         this.TransparencyKey = System.Drawing.Color.Fuchsia;
         this.Load += new System.EventHandler(this.fMagnifier_Load);
         this.mOptions.ResumeLayout(false);
         this.ResumeLayout(false);

      }

      #endregion

      private System.Windows.Forms.ContextMenuStrip mOptions;
      private System.Windows.Forms.ToolStripMenuItem miAlwaysOnTop;
      private System.Windows.Forms.ToolStripMenuItem miKillMag;
      private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
      private System.Windows.Forms.ToolStripMenuItem miPanMode;
      private System.Windows.Forms.ToolStripMenuItem miLockSource;
      private System.Windows.Forms.ToolStripMenuItem miCloseMag;
   }
}