using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FFXISwitchMon {
   public partial class fInputBox : Form {
      private string m_value = null;   
      private fInputBox() {
         InitializeComponent();
      }

      public string Value {
         get { return m_value; }
      }

      private void cmdOK_Click(object sender, EventArgs e) {
         this.m_value = txtPrompt.Text;
         this.DialogResult = DialogResult.OK;
         this.Close();
      }

      private void cmdCancel_Click(object sender, EventArgs e) {
         this.DialogResult = DialogResult.Cancel;
         this.Close();
      }

      public static string GetText() {
         fInputBox box = new fInputBox();
         box.StartPosition = FormStartPosition.CenterScreen;
         box.ShowDialog();
         return box.Value;
      }
      public static string GetText(Form Owner) {
         fInputBox box = new fInputBox();
         box.StartPosition = FormStartPosition.CenterParent;
         box.ShowDialog(Owner);
         return box.Value;
      }
      public static string GetText(string Title, string DefaultValue) {
         fInputBox box = new fInputBox();
         box.lblCaption.Text = Title;
         box.txtPrompt.Text = DefaultValue;
         box.StartPosition = FormStartPosition.CenterScreen;
         box.ShowDialog();
         return box.Value;
      }
      public static DialogResult GetTextResult(out string value) {
         fInputBox box = new fInputBox();
         box.StartPosition = FormStartPosition.CenterScreen;
         DialogResult result = box.ShowDialog();
         value = box.Value;
         return result;
      }
      public static DialogResult GetTextResult(string Title, string DefaultValue, out string value) {
         fInputBox box = new fInputBox();
         box.lblCaption.Text = Title;
         box.txtPrompt.Text = DefaultValue;
         box.StartPosition = FormStartPosition.CenterScreen;
         DialogResult result = box.ShowDialog();
         value = box.Value;
         return result;
      }
   }
}