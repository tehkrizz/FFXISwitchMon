namespace FFXISwitchMon {
   partial class fMenu {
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
         System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fMenu));
         this.liIcons = new System.Windows.Forms.ImageList(this.components);
         this.tDraw = new System.Windows.Forms.Timer(this.components);
         this.SuspendLayout();
         // 
         // liIcons
         // 
         this.liIcons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("liIcons.ImageStream")));
         this.liIcons.TransparentColor = System.Drawing.Color.Transparent;
         this.liIcons.Images.SetKeyName(0, "menu_nextwindow.png");
         this.liIcons.Images.SetKeyName(1, "menu_prevwindow.png");
         this.liIcons.Images.SetKeyName(2, "menu_zoom.png");
         this.liIcons.Images.SetKeyName(3, "menu_togglemag.png");
         this.liIcons.Images.SetKeyName(4, "menu_cyclemag.png");
         // 
         // tDraw
         // 
         this.tDraw.Interval = 10;
         this.tDraw.Tick += new System.EventHandler(this.tDraw_Tick);
         // 
         // fMenu
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(300, 300);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
         this.Name = "fMenu";
         this.Opacity = 0.8;
         this.ShowInTaskbar = false;
         this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
         this.Text = "fMenu";
         this.TopMost = true;
         this.TransparencyKey = System.Drawing.Color.Fuchsia;
         this.Load += new System.EventHandler(this.fMenu_Load);
         this.ResumeLayout(false);

      }

      #endregion

      private System.Windows.Forms.ImageList liIcons;
      private System.Windows.Forms.Timer tDraw;
   }
}