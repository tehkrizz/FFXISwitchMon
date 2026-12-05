// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FFXISwitchMon {
   public partial class fAssignButton : Form {
      int button = 0;
      Joy.Joystick m_joy;

      private fAssignButton(Joy.Joystick joy) {
         InitializeComponent();
         m_joy = joy;
         m_joy.ButtonPressDown += new Joy.ButtonPressCallback(joy_ButtonPressDown);
      }

      void joy_ButtonPressDown(Joy.Joystick Joystick, int ID) {
         button = ID;
         m_joy.ButtonPressDown -= new Joy.ButtonPressCallback(joy_ButtonPressDown);
         this.DialogResult = DialogResult.OK;
         this.Close();
      }

      public static DialogResult GetButton(Form Owner, Joy.Joystick joy, out int button) {
         using var form = new fAssignButton(joy);
         try {
            DialogResult result = form.ShowDialog(Owner);
            button = form.button;
            return result;
         } finally {
            joy.ButtonPressDown -= form.joy_ButtonPressDown;
         }
      }
   }
}
