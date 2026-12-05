namespace FFXISwitchMon {
   partial class fInputBox {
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
         this.txtPrompt = new System.Windows.Forms.TextBox();
         this.cmdOK = new System.Windows.Forms.Button();
         this.cmdCancel = new System.Windows.Forms.Button();
         this.lblCaption = new System.Windows.Forms.Label();
         this.SuspendLayout();
         // 
         // txtPrompt
         // 
         this.txtPrompt.Location = new System.Drawing.Point(6, 19);
         this.txtPrompt.Name = "txtPrompt";
         this.txtPrompt.Size = new System.Drawing.Size(233, 20);
         this.txtPrompt.TabIndex = 0;
         // 
         // cmdOK
         // 
         this.cmdOK.Location = new System.Drawing.Point(165, 43);
         this.cmdOK.Name = "cmdOK";
         this.cmdOK.Size = new System.Drawing.Size(73, 21);
         this.cmdOK.TabIndex = 1;
         this.cmdOK.Text = "OK";
         this.cmdOK.UseVisualStyleBackColor = true;
         this.cmdOK.Click += new System.EventHandler(this.cmdOK_Click);
         // 
         // cmdCancel
         // 
         this.cmdCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
         this.cmdCancel.Location = new System.Drawing.Point(91, 43);
         this.cmdCancel.Name = "cmdCancel";
         this.cmdCancel.Size = new System.Drawing.Size(73, 21);
         this.cmdCancel.TabIndex = 2;
         this.cmdCancel.Text = "Cancel";
         this.cmdCancel.UseVisualStyleBackColor = true;
         this.cmdCancel.Click += new System.EventHandler(this.cmdCancel_Click);
         // 
         // lblCaption
         // 
         this.lblCaption.AutoSize = true;
         this.lblCaption.Location = new System.Drawing.Point(3, 4);
         this.lblCaption.Name = "lblCaption";
         this.lblCaption.Size = new System.Drawing.Size(57, 13);
         this.lblCaption.TabIndex = 3;
         this.lblCaption.Text = "Set Name:";
         // 
         // fInputBox
         // 
         this.AcceptButton = this.cmdOK;
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.CancelButton = this.cmdCancel;
         this.ClientSize = new System.Drawing.Size(246, 70);
         this.Controls.Add(this.lblCaption);
         this.Controls.Add(this.cmdCancel);
         this.Controls.Add(this.cmdOK);
         this.Controls.Add(this.txtPrompt);
         this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
         this.Name = "fInputBox";
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
         this.Text = "New Set";
         this.ResumeLayout(false);
         this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.TextBox txtPrompt;
      private System.Windows.Forms.Button cmdOK;
      private System.Windows.Forms.Button cmdCancel;
      private System.Windows.Forms.Label lblCaption;
   }
}