// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
// Added window reordering and vacant row display on 2026-12-21.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Joy;

namespace FFXISwitchMon {
   public partial class fOptions : Form {
      fMonitor m_parent;
      Joystick m_activejoy;
      object m_focusedcontrol;
      bool m_cancel = false;
      private bool assigningButton;
      internal bool IsAssigningButton => assigningButton;
      int m_gathermode = 0;
      private FFXIWindow draggedWindow;

      private Dictionary<ActionCommand, int> forwardbindlist;
      private Dictionary<ActionCommand, string> menu_textlist = new Dictionary<ActionCommand, string>();
      private List<int> menu_orderlist = new List<int>();
      private bool isOrderNew = false;

      public fOptions(fMonitor parent) {
         InitializeComponent();
         m_parent = parent;
         
         //Load the configuration and populate the various lists
         PopulateBindList();
         LoadConfig();
         PopulateWindowList();
         PopulateJoystickList();
         PopulateMenuActions();
         
         this.lblVersionText.Text = "FFXI Switch Monitor v" + fMonitor.appversion;
         this.Resize += new EventHandler(fOptions_Resize);
      }

      void fOptions_Resize(object sender, EventArgs e) {
         System.Diagnostics.Trace.WriteLine(this.Width + "/" + this.Height);
      }

      /// <summary>
      /// Detects when an action listbox has lost focus
      /// </summary>
      void control_nofocus(object sender, EventArgs e) {
         if (m_focusedcontrol == sender)
            m_focusedcontrol = null;
      }

      /// <summary>
      /// Detects when an action listbox has gained focus
      /// </summary>
      void control_focus(object sender, EventArgs e) {
         m_focusedcontrol = sender;
      }

      /// <summary>
      /// Displays each switch position, including vacant positions.
      /// </summary>
      private void PopulateWindowList() {
         var selected = lvWindowList.SelectedItems.Cast<ListViewItem>()
            .Select(item => (FFXIWindow)item.Tag).ToHashSet();
         var focused = lvWindowList.FocusedItem?.Tag as FFXIWindow;

         lvWindowList.BeginUpdate();
         try {
            lvWindowList.Items.Clear();
            for (int i = 0; i < m_parent.WindowList.Count; i++) {
               FFXIWindow window = m_parent.WindowList[i];
               ListViewItem item = CreateWindowItem(window, i);
               lvWindowList.Items.Add(item);
               item.Selected = selected.Contains(window);
               if (window == focused)
                  item.Focused = true;
            }
         } finally {
            lvWindowList.EndUpdate();
         }
      }

      private ListViewItem CreateWindowItem(FFXIWindow window, int index) {
         return new ListViewItem(new[] {
            window.IsConnected ? window.hwnd.ToString() : string.Empty,
            window.IsConnected ? window.classname : string.Empty,
            GetFlagText(window),
            m_parent.CurrentWindow == window ? "*" : string.Empty,
            window.IsConnected ? window.title : "(Vacant)",
            (index + 1).ToString()
         }) {
            Tag = window,
            ForeColor = window.IsConnected ? lvWindowList.ForeColor : SystemColors.GrayText,
            ToolTipText = window.IsConnected ? window.title : "New clients fill vacant slots in order."
         };
      }

      private string GetFlagText(FFXIWindow window) =>
         !window.IsConnected ? string.Empty : window.unallowactivate ? "D" : "-";
      
      /// <summary>
      /// Populates the dropdown box with the joysticks found on the system
      /// </summary>
      private void PopulateJoystickList() {
         lstJoysticks.Items.Clear();
         foreach (Joystick joystick in m_parent.Joysticks) {
            lstJoysticks.Items.Add(joystick);
         }
         lstJoysticks.SelectedItem = m_parent.ActiveJoystick;
      }

      private void PopulateBindList() {
         this.lvGamepadBindList.Items.Clear();

         foreach(string item in Enum.GetNames(typeof(ActionCommand))) {
            ActionCommand value = (ActionCommand)Enum.Parse(typeof(ActionCommand), item);
            ListViewItem newitem = lvGamepadBindList.Items.Add(Program.ActionDescription[value]);
            newitem.SubItems.Add("(unassigned)");
            newitem.Tag = value;
         }
      }

      private void PopulateMenuActions() {
         this.lvMenuLayout.Items.Clear();

         foreach(string item in Enum.GetNames(typeof(ActionCommand))) {
            ActionCommand value = (ActionCommand)Enum.Parse(typeof(ActionCommand), item);
            if (value != ActionCommand.OpenMenu) {
               ListViewItem newitem = lvMenuLayout.Items.Add(Program.ActionDescription[value]);
               newitem.SubItems.Add(menu_textlist[value].Replace("\n", "\\n"));
               newitem.Tag = value;
               newitem.Checked = (menu_orderlist.Count == 0 && isOrderNew);
            }
         }

         //rearrange items based on stored order
         for (int i = 0; i < menu_orderlist.Count; i++) {
            foreach (ListViewItem item in lvMenuLayout.Items) {
               if ((int)item.Tag == menu_orderlist[i]) {
                  if (item.Index != i) {
                     try {
                        item.Remove();
                        lvMenuLayout.Items.Insert(i, item);
                        item.Checked = true;
                     } catch (Exception ex) {
                        System.Diagnostics.Trace.WriteLine("move ex: " + ex.Message);
                     }
                  } else {
                     item.Checked = true;
                  }
               }
            }
         }

      }
      
      void fOptions_Load(object sender, System.EventArgs e) {
         m_parent.WindowListChanged += PopulateWindowList;
         m_parent.WindowChanged += m_parent_WindowChanged;
         foreach (Joystick joystick in m_parent.Joysticks) {
            joystick.ButtonPressDown += new ButtonPressCallback(joystick_ButtonPressDown);
         }
      }

      void fOptions_FormClosed(object sender, System.Windows.Forms.FormClosedEventArgs e) {
         if (!m_cancel)
            this.SaveConfig();
         if (m_activejoy != null && m_activejoy != m_parent.ActiveJoystick)
            m_activejoy.Unacquire();
         m_parent.WindowListChanged -= PopulateWindowList;
         m_parent.WindowChanged -= m_parent_WindowChanged;
         foreach (Joystick joystick in m_parent.Joysticks) {
            joystick.ButtonPressDown -= new ButtonPressCallback(joystick_ButtonPressDown);
         }
      }

      void m_parent_WindowChanged(FFXIWindow window) {
         foreach (ListViewItem item in lvWindowList.Items)
            item.SubItems[lvcCurrent.Index].Text = item.Tag == window ? "*" : string.Empty;
      }

      /// <summary>
      /// A button has been pressed. If an action list has focus then change the selection to the button index
      /// </summary>
      void joystick_ButtonPressDown(Joystick Joystick, int ID) {
         if (m_focusedcontrol != null) {
            ComboBox box = (ComboBox)m_focusedcontrol;
            box.SelectedIndex = ID + 1;
         }
      }

      /// <summary>
      /// Load the the current configuration into local variables
      /// </summary>
      private void LoadConfig() {
         //General Tab
         //------------
         this.txtPollInterval.Text = m_parent.Config.GetValue<int>("gatherinterval", 1000).ToString();
         this.txtMagInterval.Text  = m_parent.Config.GetValue<int>("maginterval", 30).ToString();
         m_gathermode = m_parent.Config.GetValue<int>("gathermode", 0);
         switch(m_gathermode) {
            case 0:
               this.rDetectManually.Checked = true;
               break;
            case 1:
               this.rDetectPoll.Checked = true;
               break;
            case 2:
               this.rDetectOnSwitch.Checked = true;
               break;
         }
         
         //Gamepad Tab
         //------------
         forwardbindlist = new Dictionary<ActionCommand, int>();
         forwardbindlist[ActionCommand.ActivateNext]     = m_parent.Config.GetValue<int>("buttonflipnext" , -1);
         forwardbindlist[ActionCommand.ActivatePrev]     = m_parent.Config.GetValue<int>("buttonflipprev" , -1);
         forwardbindlist[ActionCommand.ToggleZoom]       = m_parent.Config.GetValue<int>("buttonmaxtoggle", -1);
         forwardbindlist[ActionCommand.ToggleMagnifiers] = m_parent.Config.GetValue<int>("buttonmagtoggle", -1);
         forwardbindlist[ActionCommand.CycleSets]        = m_parent.Config.GetValue<int>("buttoncycleset" , -1);
         forwardbindlist[ActionCommand.OpenMenu]         = m_parent.Config.GetValue<int>("buttonopenmenu" ,  5);
         
         for(int i = 0; i < lvGamepadBindList.Items.Count; i++) {
            int id = forwardbindlist[(ActionCommand)lvGamepadBindList.Items[i].Tag];
            if (id >= 0)
               lvGamepadBindList.Items[i].SubItems[1].Text = "Button " + (id + 1);
         }

         //Menu Tab
         //------------
         this.cmdMenuBackgroundColor.BackColor = Color.FromArgb(m_parent.Config.GetValue<int>("menucolorbg", Color.SlateGray.ToArgb()));
         this.cmdMenuBaseColor.BackColor = Color.FromArgb(m_parent.Config.GetValue<int>("menucolorbase", Color.White.ToArgb()));
         this.cmdMenuSelectorColor.BackColor = Color.FromArgb(m_parent.Config.GetValue<int>("menucolorselector", Color.White.ToArgb()));
         this.cmdMenuTextColor.BackColor = Color.FromArgb(m_parent.Config.GetValue<int>("menucolortext", Color.Black.ToArgb()));
         this.udMenuOpacity.Value = m_parent.Config.GetValue<int>("menuopacity", 80);
         this.udMenuSensitivity.Value = m_parent.Config.GetValue<int>("menusensitivity", 5000);
         this.udMenuDrawRate.Value = m_parent.Config.GetValue<int>("menudrawrate", 10);
         this.chkMenuPlayAudio.Checked = (m_parent.Config.GetValue<int>("menusound", 1) > 0 ? true : false);

         Options menulayout = m_parent.Config.OpenSubKey("menu");

         //cache the menu text from registry
         foreach(string item in Enum.GetNames(typeof(ActionCommand))) {
            ActionCommand value = (ActionCommand)Enum.Parse(typeof(ActionCommand), item);
            if (value != ActionCommand.OpenMenu) {
               try {
                  menu_textlist[value] = menulayout.GetValue<string>("action:" + item, Program.DefaultMenuTitles[value]);
               } catch {}
            }
         }

         //cache the menu order         
         if (!menulayout.Exists("order")) {
            isOrderNew = true;
         } else {
            string menuorderin = menulayout.GetValue<string>("order");
            if (menuorderin != null && menuorderin != "") {
               string[] chunks = menuorderin.Split('|');
               for (int chunkpos = 0; chunkpos < chunks.Length; chunkpos++) {
                  try {
                     int cmdvalue = int.Parse(chunks[chunkpos]);
                     menu_orderlist.Add(cmdvalue);
                  } catch {}
               }
            }
         }
      }

      /// <summary>
      /// Saves the configuration data
      /// </summary>
      private void SaveConfig() {
         //General Tab
         //------------
         m_parent.Config["gatherinterval"] = int.Parse(this.txtPollInterval.Text);
         m_parent.Config["gathermode"] = m_gathermode;
         m_parent.Config["maginterval"] = int.Parse(this.txtMagInterval.Text);

         //Gamepad Tab
         //------------
         if (m_activejoy != null) {
            m_parent.Config["lastjoy"] = m_activejoy.ID.ToString("D");
            m_parent.ActiveJoystick = m_activejoy;
         }

         m_parent.Config["buttonflipnext"] = forwardbindlist[ActionCommand.ActivateNext];
         m_parent.Config["buttonflipprev"] = forwardbindlist[ActionCommand.ActivatePrev];
         m_parent.Config["buttonmaxtoggle"] = forwardbindlist[ActionCommand.ToggleZoom];
         m_parent.Config["buttonmagtoggle"] = forwardbindlist[ActionCommand.ToggleMagnifiers];
         m_parent.Config["buttoncycleset"] = forwardbindlist[ActionCommand.CycleSets];
         m_parent.Config["buttonopenmenu"] = forwardbindlist[ActionCommand.OpenMenu];

         //Menu Tab
         //------------
         m_parent.Config["menucolorbg"] = this.cmdMenuBackgroundColor.BackColor.ToArgb();
         m_parent.Config["menucolorbase"] = this.cmdMenuBaseColor.BackColor.ToArgb();
         m_parent.Config["menucolorselector"] = this.cmdMenuSelectorColor.BackColor.ToArgb();
         m_parent.Config["menucolortext"] = this.cmdMenuTextColor.BackColor.ToArgb();
         m_parent.Config["menuopacity"] = (int)this.udMenuOpacity.Value;
         m_parent.Config["menusensitivity"] = (int)this.udMenuSensitivity.Value;
         m_parent.Config["menudrawrate"] = (int)this.udMenuDrawRate.Value;
         m_parent.Config["menusound"] = this.chkMenuPlayAudio.Checked ? 1 : 0;

         Options menulayout = m_parent.Config.OpenSubKey("menu");

         //menu text
         foreach(string item in Enum.GetNames(typeof(ActionCommand))) {
            ActionCommand value = (ActionCommand)Enum.Parse(typeof(ActionCommand), item);
            if (value != ActionCommand.OpenMenu) {
               try {
                  menulayout["action:" + item] = menu_textlist[value];
               } catch {}
            }
         }

         //menu order
         string neworder = "";
         for (int i = 0; i < lvMenuLayout.Items.Count; i++) {
            if (lvMenuLayout.Items[i].Checked)
               neworder += (neworder == "" ? "" : "|") + (int)lvMenuLayout.Items[i].Tag;
         }
         menulayout["order"] = neworder;

         //Write config         
         menulayout.Save();
         m_parent.Config.Save();
      }

      /// <summary>
      /// Determines if the selected joystick has been changed. If changed then the joystick
      /// is aquired (if not the current global active stick) and the action lists are updated
      /// with the number of buttons the device contains.
      /// </summary>
      private void SetActiveJoystick() {
         if (lstJoysticks.SelectedItem != null && m_activejoy != lstJoysticks.SelectedItem) {
            Joystick oldjoy = m_activejoy;
            m_activejoy = (Joystick)lstJoysticks.SelectedItem;

            if (oldjoy != null && oldjoy != m_parent.ActiveJoystick)
               oldjoy.Unacquire();
            if (m_activejoy != m_parent.ActiveJoystick)
               m_activejoy.Acquire();
            lblCurrentJoystick.Text = m_activejoy.Name;

            if (m_activejoy != null && (oldjoy == null || m_activejoy.NumberButtons != oldjoy.NumberButtons)) {
               //You can modify dictionary entries during an enum and you can only use enums to grab the keys (dumb), so copy the keylist.
               List<ActionCommand>keylist = new List<ActionCommand>();
               foreach (ActionCommand key in forwardbindlist.Keys) {
                  keylist.Add(key);
               }
               //Unassign any binding if the specified id falls outside the button range
               foreach (ActionCommand key in keylist) {
                  if (forwardbindlist[key] >= m_activejoy.NumberButtons) {
                     forwardbindlist[key] = -1;
                     for (int i = 0; i < lvGamepadBindList.Items.Count; i++) {
                        if ((ActionCommand)lvGamepadBindList.Items[i].Tag == key) {
                           lvGamepadBindList.Items[i].SubItems[1].Text = "(unassigned)";
                           break;
                        }
                     }
                  }
               }
            }
         }
      }
            
      private void lstJoysticks_SelectedIndexChanged(object sender, EventArgs e) {
         SetActiveJoystick();
      }

      private void cmdCancel_Click(object sender, EventArgs e) {
         //prevent config save from firing when closing the form
         m_cancel = true;
      }

      private void GatherModeChanged(object sender, EventArgs e) {
         if (this.rDetectManually.Checked) {
            this.m_gathermode = 0;
         } else if(this.rDetectPoll.Checked) {
            this.m_gathermode = 1;
         } else {
            this.m_gathermode = 2;
         }
      }

      private void miToggleAllowState_Click(object sender, EventArgs e) {
         foreach (ListViewItem item in lvWindowList.SelectedItems) {
            FFXIWindow window = (FFXIWindow)item.Tag;
            if (window.IsConnected) {
               window.unallowactivate = !window.unallowactivate;
               item.SubItems[lvcFlags.Index].Text = GetFlagText(window);
            }
         }
      }

      private void mnuWindowActions_Opening(object sender, CancelEventArgs e) {
         int index = lvWindowList.SelectedItems.Count == 1 ? lvWindowList.SelectedItems[0].Index : -1;
         miMoveWindowUp.Enabled = index > 0;
         miMoveWindowDown.Enabled = index >= 0 && index < lvWindowList.Items.Count - 1;
         miToggleAllowState.Enabled = lvWindowList.SelectedItems.Cast<ListViewItem>()
            .Any(item => ((FFXIWindow)item.Tag).IsConnected);
      }

      private void miMoveWindowUp_Click(object sender, EventArgs e) => MoveSelectedWindow(-1);

      private void miMoveWindowDown_Click(object sender, EventArgs e) => MoveSelectedWindow(1);

      private void MoveSelectedWindow(int direction) {
         if (lvWindowList.SelectedItems.Count == 1) {
            ListViewItem item = lvWindowList.SelectedItems[0];
            int destination = item.Index + direction;
            if (m_parent.MoveWindow((FFXIWindow)item.Tag, destination))
               lvWindowList.Items[destination].EnsureVisible();
         }
      }

      private void lvWindowList_ItemDrag(object sender, ItemDragEventArgs e) {
         if (e.Button != MouseButtons.Left || lvWindowList.SelectedItems.Count != 1)
            return;

         draggedWindow = (FFXIWindow)((ListViewItem)e.Item).Tag;
         try {
            // Keep the process data inside the application during drag and drop.
            lvWindowList.DoDragDrop("FFXISwitchMon.WindowOrder", DragDropEffects.Move);
         } finally {
            draggedWindow = null;
         }
      }

      private void lvWindowList_DragOver(object sender, DragEventArgs e) {
         Point point = lvWindowList.PointToClient(new Point(e.X, e.Y));
         ListViewItem item = lvWindowList.GetItemAt(point.X, point.Y);
         e.Effect = draggedWindow != null && item != null && item.Tag != draggedWindow
            ? DragDropEffects.Move : DragDropEffects.None;
      }

      private void lvWindowList_DragDrop(object sender, DragEventArgs e) {
         Point point = lvWindowList.PointToClient(new Point(e.X, e.Y));
         ListViewItem item = lvWindowList.GetItemAt(point.X, point.Y);
         if (draggedWindow != null && item != null) {
            int destination = item.Index;
            if (m_parent.MoveWindow(draggedWindow, destination))
               lvWindowList.Items[destination].EnsureVisible();
         }
      }

      private void miRefreshWindowList_Click(object sender, EventArgs e) {
         m_parent.RefreshGameWindows();
      }

      private void cmdMenuBackgroundColor_Click(object sender, EventArgs e) {
         ccColor.Color = this.cmdMenuBackgroundColor.BackColor;
         if (ccColor.ShowDialog() == DialogResult.OK) {
            this.cmdMenuBackgroundColor.BackColor = ccColor.Color;
         }
      }

      private void cmdMenuBaseColor_Click(object sender, EventArgs e) {
         ccColor.Color = this.cmdMenuBaseColor.BackColor;
         if (ccColor.ShowDialog() == DialogResult.OK) {
            this.cmdMenuBaseColor.BackColor = ccColor.Color;
         }
      }

      private void cmdMenuSelectorColor_Click(object sender, EventArgs e) {
         ccColor.Color = this.cmdMenuSelectorColor.BackColor;
         if (ccColor.ShowDialog() == DialogResult.OK) {
            this.cmdMenuSelectorColor.BackColor = ccColor.Color;
         }
      }

      private void cmdMenuTextColor_Click(object sender, EventArgs e) {
         ccColor.Color = this.cmdMenuTextColor.BackColor;
         if (ccColor.ShowDialog() == DialogResult.OK) {
            this.cmdMenuTextColor.BackColor = ccColor.Color;
         }
      }


      private void tbbMenuLayoutUp_Click(object sender, EventArgs e) {
         if (lvMenuLayout.SelectedItems.Count != 1) {
            MessageBox.Show("You must select an item from the list to perform that action.", "Options", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
         }
         if (lvMenuLayout.SelectedItems[0].Index <= 0)
            return;

         ListViewItem item = lvMenuLayout.SelectedItems[0];
         int idx = item.Index;
         item.Remove();
         lvMenuLayout.Items.Insert(idx - 1, item);
         item.EnsureVisible();
      }
      private void tbbMenuLayoutDown_Click(object sender, EventArgs e) {
         if (lvMenuLayout.SelectedItems.Count != 1) {
            MessageBox.Show("You must select an item from the list to perform that action.", "Options", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
         }
         if (lvMenuLayout.SelectedItems[0].Index >= lvMenuLayout.Items.Count - 1)
            return;
         
         ListViewItem item = lvMenuLayout.SelectedItems[0];
         int idx = item.Index;
         item.Remove();
         lvMenuLayout.Items.Insert(idx + 1, item);
         item.EnsureVisible();
      }

      private void lvMenuLayout_DoubleClick(object sender, System.EventArgs e) {
         if (lvMenuLayout.SelectedItems.Count != 1) {
            MessageBox.Show("You must select an item from the list to perform that action.", "Options", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
         }
         
         string result;
         ActionCommand cmd = (ActionCommand)lvMenuLayout.SelectedItems[0].Tag;

         if (fInputBox.GetTextResult("New Menu Title", menu_textlist[cmd].Replace("\n", "\\n"), out result) == DialogResult.OK) {
            menu_textlist[cmd] = result.Replace("\\n", "\n");
         }
      }

      void lvMenuLayout_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e) {
         if (e.KeyChar == '\n' || e.KeyChar == '\r')
            lvMenuLayout_DoubleClick(sender, e);
      }

      void cmdOK_Click(object sender, System.EventArgs e) {
         int cnt = 0;
         foreach (ListViewItem item in lvMenuLayout.Items) {
            if (item.Checked)
               cnt++;
         }
         if (cnt < 2) {
            MessageBox.Show("You must select 2 or more menu items within the menu layout area", "Options", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
         }

         this.DialogResult = DialogResult.OK;
         this.Close();
      }

      private void cmdGamepadAssign_Click(object sender, EventArgs e) {
         if (m_activejoy == null) {
            MessageBox.Show("There are no active joysticks on the system.", "Options", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
         }
         if (lvGamepadBindList.SelectedItems.Count != 1) {
            MessageBox.Show("You must select an item from the list to perform that action.", "Options", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
         }

         ListViewItem item = lvGamepadBindList.SelectedItems[0];
         int id;
         DialogResult result;
         assigningButton = true;
         try {
            result = fAssignButton.GetButton(this, m_activejoy, out id);
         } finally {
            assigningButton = false;
         }
         if (result == DialogResult.OK) {
            foreach (ListViewItem other in lvGamepadBindList.Items) {
               if (other != item && forwardbindlist[(ActionCommand)other.Tag] == id)
                  SetButtonBinding(other, -1);
            }
            SetButtonBinding(item, id);
         }
      }

      private void cmdGamepadUnassign_Click(object sender, EventArgs e) {
         if (lvGamepadBindList.SelectedItems.Count != 1) {
            MessageBox.Show("You must select an item from the list to perform that action.", "Options", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
         }
         SetButtonBinding(lvGamepadBindList.SelectedItems[0], -1);
      }

      private void SetButtonBinding(ListViewItem item, int button) {
         forwardbindlist[(ActionCommand)item.Tag] = button;
         item.SubItems[1].Text = button < 0 ? "(unassigned)" : "Button " + (button + 1);
      }
   }
} 
