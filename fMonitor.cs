// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
// Added stable window positions and vacancy handling on 2026-12-21.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace FFXISwitchMon {
   public partial class fMonitor : Form {
      //Constants
      private const string classmatch = "FFXiClass";
      private const string polname = "pol.exe";
      private const string config_key = "SOFTWARE\\FFXISwitchMon";
      public  const string appversion = "1.1.1";

      //Application Pieces
      private readonly WindowOrder windowOrder = new();
      private Dictionary<int, ActionCommand> bindlist;

      private Joy.Joysticks joys;
      private Joy.Joystick  joystick;
      private Options config;      
      private fOptions opt;
      private MagSets MagSetManager;
      private Timer tGather;

      //Local config
      private int currentindex = 0;
      private int m_gather_mode;
      private ForegroundInput foregroundInput;

      //Game Window Events
      public event Action WindowListChanged;
      public event GameWindowEventHandler WindowChanged;
      public event OptionsChangedHandler OptionsUpdated;
           
      //==========================================================================================
      // Constructor
      //==========================================================================================
      public fMonitor() {
         joys = new Joy.Joysticks();
         InitializeComponent();

         //Load the configuration
         Dictionary<string, object> defaults = new Dictionary<string, object>();
         defaults["gathermode"] = 2;

         config = new Options(config_key, defaults);
         bindlist = new Dictionary<int,ActionCommand>();
         LoadBindings();

         m_gather_mode = config.GetValue<int>("gathermode", 2);

         //Detect FFXI game windows
         RefreshGameWindows();

         SelectDefaultJoystick();
         Disposed += (_, _) => {
            foregroundInput?.Dispose();
            joys.Dispose();
         };

         //Initialize Magnifiers
         MagSetManager = new MagSets(this, this.config);
         foreach (KeyValuePair<string, MagSet> pair in MagSetManager) {
            ToolStripItem newitem;
            newitem = this.miChangeMagSet.DropDownItems.Add(pair.Value.Name);
            newitem.Click += new EventHandler(miChangeMagSet_SubItem_Click);
            newitem.Tag = pair.Value;

            newitem = this.miRemoveMagSet.DropDownItems.Add(pair.Value.Name);
            newitem.Click += new EventHandler(miRemoveMagSet_SubItem_Click);
            newitem.Tag = pair.Value;
         }
         MagSetManager_SetChanged(MagSetManager.ActiveSet);
         MagSetManager.SetCreated += new MagnifierSetCallback(MagSetManager_SetCreated);
         MagSetManager.SetRemoved += new MagnifierSetCallback(MagSetManager_SetRemoved);
         MagSetManager.SetChanged += new MagnifierSetCallback(MagSetManager_SetChanged);
         
         tGather = new Timer(components);
         tGather.Tick += new EventHandler(tGather_Tick);
         tGather.Interval = config.GetValue<int>("gatherinterval", 1000);
         tGather.Enabled = (m_gather_mode == 1);

         //Setup Events
         this.OptionsUpdated += fMonitor_OptionsUpdated;
      }

      //==========================================================================================
      // Properties
      //==========================================================================================
      public Joy.Joysticks Joysticks {
         get { return this.joys; }
      }
      public Options Config {
         get { return this.config; }
      }
      public IReadOnlyList<FFXIWindow> WindowList => windowOrder.Slots;
      [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
      internal Joy.Joystick ActiveJoystick {
         get { return joystick; }
         set {
            if (value != joystick) {
               if (joystick != null) {
                  joystick.ButtonPressDown -= joystick_ButtonPressDown;
                  joystick.Unacquire();
               }
               joystick = value;
               if (joystick != null) {
                  joystick.ButtonPressDown += joystick_ButtonPressDown;
                  joystick.Acquire();
               }
            }
         }
      }
      public Dictionary<int, ActionCommand> BindList {
         get { return bindlist; }        
      }
      public MagSets MagManager {
         get { return this.MagSetManager; }
      }

      private void SelectDefaultJoystick() {
         if (joystick != null || joys.Count == 0)
            return;

         if (Guid.TryParse(config.GetValue<string>("lastjoy"), out Guid id))
            ActiveJoystick = joys.FindJoystick(id);

         ActiveJoystick ??= joys[0];
      }
      
      //==========================================================================================
      // Utility Functions
      //==========================================================================================
      /// <summary>
      /// Enumerate the current game windows loaded on your system
      /// </summary>
      internal void RefreshGameWindows() {
         FFXIWindow previous = CurrentWindow;
         IntPtr previousHandle = previous?.hwnd ?? IntPtr.Zero;
         var detected = new List<FFXIWindow>();
         if (!WinAPI.EnumWindows((hWnd, _) => EnumWindowCallBack(hWnd, detected), IntPtr.Zero))
            return;

#if FAKEWND && DEBUG
         //Add Fake Windows
         if (detected.Count == 0) {
            IntPtr hWnd = WinAPI.GetDesktopWindow();
            //Add the window to the internal list
            for (int i = 0; i < 3; i++) {
               FFXIWindow item = new FFXIWindow();
               item.hwnd = hWnd;
               item.classname = "FAKEWND";
               detected.Add(item);
            }         
         }
#endif

         if (windowOrder.Refresh(detected)) {
            WindowListChanged?.Invoke();
            FFXIWindow current = CurrentWindow;
            if (previous != current || previousHandle != (current?.hwnd ?? IntPtr.Zero))
               WindowChanged?.Invoke(current);
         }
      }

      // Filter by class before querying the executable path.
      private static bool EnumWindowCallBack(IntPtr hWnd, List<FFXIWindow> detected) {
         if (WinAPI.GetParent(hWnd) != IntPtr.Zero)
            return true;

         var className = new StringBuilder(256);
         if (WinAPI.GetClassName(hWnd, className, className.Capacity) == 0 ||
             !classmatch.Equals(className.ToString(), StringComparison.Ordinal))
            return true;

         WinAPI.GetWindowThreadProcessId(hWnd, out uint pid);
         if (pid == 0)
            return true;

         // Query the image path without inspecting process modules, including across bitness.
         using var process = WinAPI.OpenProcess(WinAPI.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
         if (process.IsInvalid)
            return true;

         var path = new StringBuilder(32768);
         uint size = (uint)path.Capacity;
         if (!WinAPI.QueryFullProcessImageName(process, 0, path, ref size) ||
             !polname.Equals(System.IO.Path.GetFileName(path.ToString()), StringComparison.OrdinalIgnoreCase))
            return true;

         int titleCapacity = Math.Clamp(WinAPI.GetWindowTextLength(hWnd), 255, 32767) + 1;
         var titleBuffer = new StringBuilder(titleCapacity);
         WinAPI.GetWindowText(hWnd, titleBuffer, titleCapacity);
         string title = titleBuffer.ToString();

         long creationTime = 0;
         if (WinAPI.GetProcessTimes(process, out long startTime, out _, out _, out _))
            creationTime = startTime;

         detected.Add(new FFXIWindow {
            hwnd = hWnd,
            classname = classmatch,
            title = title,
            ProcessId = pid,
            ProcessStartTime = creationTime
         });
         return true;
      }

      private static bool IsLiveWindow(FFXIWindow window) {
         if (!window.IsConnected || !WinAPI.IsWindow(window.hwnd))
            return false;
#if FAKEWND && DEBUG
         if (window.classname == "FAKEWND")
            return true;
#endif
         WinAPI.GetWindowThreadProcessId(window.hwnd, out uint pid);
         if (pid == 0 || pid != window.ProcessId)
            return false;
         if (window.ProcessStartTime == 0)
            return true;

         using var process = WinAPI.OpenProcess(WinAPI.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
         return !process.IsInvalid &&
            WinAPI.GetProcessTimes(process, out long startTime, out _, out _, out _) &&
            startTime == window.ProcessStartTime;
      }

      private static bool TryActivateWindow(IntPtr window) {
         if (WinAPI.GetForegroundWindow() == window)
            return true;
         if (WinAPI.IsIconic(window))
            WinAPI.ShowWindowAsync(window, WinAPI.ShowWindowFlags.SW_RESTORE);

         return WinAPI.SetForegroundWindow(window) && ConfirmForeground(window);
      }

      private static bool ConfirmForeground(IntPtr window) {
         if (WinAPI.GetForegroundWindow() != window) {
            // Cross-thread activation is asynchronous. Give the target a bounded
            // opportunity to handle the activation before committing the switch.
            WinAPI.SendMessageTimeout(window, WinAPI.WindowMessage.WM_NULL, IntPtr.Zero, IntPtr.Zero,
               WinAPI.SMTO_BLOCK | WinAPI.SMTO_ABORTIFHUNG, 150, out _);
         }
         return WinAPI.GetForegroundWindow() == window;
      }

      public FFXIWindow CurrentWindow =>
         (uint)currentindex < (uint)WindowList.Count && WindowList[currentindex].IsConnected
            ? WindowList[currentindex] : null;

      internal bool MoveWindow(FFXIWindow window, int destination) {
         int index = windowOrder.IndexOf(window);
         FFXIWindow currentSlot = (uint)currentindex < (uint)WindowList.Count ? WindowList[currentindex] : null;
         if (!windowOrder.Move(index, destination))
            return false;

         if (currentSlot != null)
            currentindex = windowOrder.IndexOf(currentSlot);
         WindowListChanged?.Invoke();
         return true;
      }

      private void SwitchWindow(int direction, Action<bool, string> report = null, bool fromController = false) {
         if (foregroundInput?.IsPending == true) {
            report?.Invoke(false, "A window switch is already pending.");
            return;
         }
         if (m_gather_mode == 2)
            RefreshGameWindows();

         IntPtr foreground = WinAPI.GetForegroundWindow();
         int foregroundIndex = windowOrder.FindForeground(foreground);
         if (foregroundIndex >= 0 && !IsLiveWindow(WindowList[foregroundIndex]))
            foregroundIndex = -1;
         System.Diagnostics.Trace.WriteLine($"Switch requested: direction={direction}, controller={fromController}, foreground={foreground}, gameAtForeground={foregroundIndex >= 0}, slots={WindowList.Count}.");
         int index = foregroundIndex >= 0 ? foregroundIndex : currentindex;
         FFXIWindow target = windowOrder.FindNext(index, direction, foreground, IsLiveWindow);
         if (target != null) {
            IntPtr retryOrigin = fromController && foregroundIndex >= 0 ? foreground : IntPtr.Zero;
            CompleteSwitch(target, report, retryOrigin);
            return;
         }

         report?.Invoke(false, "No other enabled FFXI window.");
      }

      private void CompleteSwitch(FFXIWindow target, Action<bool, string> report, IntPtr retryOrigin = default) {
         int index = windowOrder.IndexOf(target);
         if (index < 0 || target.unallowactivate || !IsLiveWindow(target)) {
            report?.Invoke(false, "The selected FFXI window is unavailable.");
            return;
         }
         if (!TryActivateWindow(target.hwnd)) {
            if (retryOrigin != IntPtr.Zero && WinAPI.GetForegroundWindow() == retryOrigin) {
               foregroundInput ??= new ForegroundInput();
               if (foregroundInput.TryRequest(() => {
                  IntPtr foreground = WinAPI.GetForegroundWindow();
                  if (foreground != retryOrigin && foreground != target.hwnd) {
                     report?.Invoke(false, "Foreground changed before the switch.");
                     return;
                  }
                  CompleteSwitch(target, report);
               }))
                  return;
            }
            report?.Invoke(false, "Windows declined foreground focus.");
            System.Diagnostics.Trace.TraceWarning("Windows did not activate FFXI window {0}.", target.hwnd);
            return;
         }
         System.Diagnostics.Trace.WriteLine($"Switch confirmed: foreground={target.hwnd}.");
         currentindex = index;
         WindowChanged?.Invoke(target);
         report?.Invoke(true, "Switched windows.");
      }

      internal void ActivateCurrentWindow() {
         if (m_gather_mode == 2)
            RefreshGameWindows();

         if (CurrentWindow is FFXIWindow current && IsLiveWindow(current))
            TryActivateWindow(current.hwnd);
      }

      /// <summary>
      /// Toggles the current game window between the normal and maximize states
      /// </summary>
      internal void ToggleZoom() {
#if DEBUG
         System.Diagnostics.Trace.WriteLine("ACTION: Toggle Zoom");
#endif
         if (CurrentWindow is FFXIWindow current && IsLiveWindow(current)) {
            IntPtr hWnd = current.hwnd;
            if (WinAPI.IsZoomed(hWnd) || WinAPI.IsIconic(hWnd)) {
               WinAPI.ShowWindow(hWnd, WinAPI.ShowWindowFlags.SW_RESTORE);
            } else {
               WinAPI.ShowWindow(hWnd, WinAPI.ShowWindowFlags.SW_MAXIMIZE);
            }
         }
      }

      internal void ToggleMagnifiers() {
#if DEBUG
         System.Diagnostics.Trace.WriteLine("ACTION: Toggle Magnifiers");
#endif
         if (MagSetManager.AnyOpen()) {
            MagSetManager.CloseAll();
         } else {
            MagSetManager.OpenAll();
            ActivateCurrentWindow();
         }
      }

      internal void CycleMagSet() {
#if DEBUG
         System.Diagnostics.Trace.WriteLine("ACTION: Cycle Mag Set");
#endif
         MagSetManager.ActivateNextSet();
      }
      
      public void ExecuteCommand(ActionCommand Command) {
         switch(Command) {
            case ActionCommand.ActivateNext:
               SwitchWindow(1);
               break;
            case ActionCommand.ActivatePrev:
               SwitchWindow(-1);
               break;
            case ActionCommand.ToggleZoom:
               this.ToggleZoom();
               break;
            case ActionCommand.ToggleMagnifiers:
               this.ToggleMagnifiers();
               break;
            case ActionCommand.CycleSets:
               this.CycleMagSet();
               break;
            case ActionCommand.OpenMenu:
               if (joystick != null) {
                  var menuwindow = new fMenu(this, joystick);
                  menuwindow.Show();
               }
               break;
         }
      }

      //==========================================================================================
      // Events
      //==========================================================================================
      private void LoadBindings() {
         bindlist.Clear();
         AddBinding("buttonflipnext", ActionCommand.ActivateNext);
         AddBinding("buttonflipprev", ActionCommand.ActivatePrev);
         AddBinding("buttonmaxtoggle", ActionCommand.ToggleZoom);
         AddBinding("buttonmagtoggle", ActionCommand.ToggleMagnifiers);
         AddBinding("buttoncycleset", ActionCommand.CycleSets);
         AddBinding("buttonopenmenu", ActionCommand.OpenMenu, 5);
      }

      private void AddBinding(string setting, ActionCommand command, int defaultButton = -1) {
         int button = config.GetValue(setting, defaultButton);
         if (button >= 0)
            bindlist.TryAdd(button, command);
      }

      void fMonitor_OptionsUpdated() {
         LoadBindings();

         m_gather_mode = config.GetValue<int>("gathermode", 2);
         tGather.Enabled = (m_gather_mode == 1);
         tGather.Interval = config.GetValue<int>("gatherinterval", 1000);
      }

      void joystick_ButtonPressDown(Joy.Joystick joystick, int id) {
         if (opt?.IsAssigningButton == true) {
            System.Diagnostics.Trace.WriteLine("Controller press reserved for binding capture.");
            return;
         }

         if (!bindlist.TryGetValue(id, out ActionCommand command)) {
            System.Diagnostics.Trace.WriteLine($"Button {id + 1} has no active binding.");
            return;
         }

         if (command is ActionCommand.ActivateNext or ActionCommand.ActivatePrev) {
            int direction = command == ActionCommand.ActivateNext ? 1 : -1;
            SwitchWindow(direction, fromController: true);
         } else {
            ExecuteCommand(command);
         }
      }


      void MagSetManager_SetChanged(MagSet set) {
         if (set != null) {
            foreach (ToolStripItem menuitem in this.miChangeMagSet.DropDownItems){
               if (menuitem.Tag == set) {
                  menuitem.Image = global::FFXISwitchMon.Properties.Resources.RightArrow;
                  menuitem.ImageTransparentColor = System.Drawing.Color.Fuchsia;
               } else {
                  menuitem.Image = null;
               }
            }
            foreach (ToolStripItem menuitem in this.miRemoveMagSet.DropDownItems){
               if (((MagSet)menuitem.Tag).Name == set.Name) {
                  menuitem.Image = global::FFXISwitchMon.Properties.Resources.RightArrow;
                  menuitem.ImageTransparentColor = System.Drawing.Color.Fuchsia;
               } else {
                  menuitem.Image = null;
               }
            }
         }
      }

      void MagSetManager_SetRemoved(MagSet set) {
         foreach (ToolStripItem menuitem in this.miChangeMagSet.DropDownItems){
            if (menuitem.Tag == set) {
               menuitem.Click -= new EventHandler(miChangeMagSet_SubItem_Click);
               miChangeMagSet.DropDownItems.Remove(menuitem);
               break;
            }
         }
         foreach (ToolStripItem menuitem in this.miRemoveMagSet.DropDownItems){
            if (menuitem.Tag == set) {
               menuitem.Click -= new EventHandler(miRemoveMagSet_SubItem_Click);
               miRemoveMagSet.DropDownItems.Remove(menuitem);
               break;
            }
         }
      }

      void MagSetManager_SetCreated(MagSet set) {
         ToolStripItem newitem;
         newitem = this.miChangeMagSet.DropDownItems.Add(set.Name);
         newitem.Click += new EventHandler(miChangeMagSet_SubItem_Click);
         newitem.Tag = set;

         newitem = this.miRemoveMagSet.DropDownItems.Add(set.Name);
         newitem.Click += new EventHandler(miRemoveMagSet_SubItem_Click);
         newitem.Tag = set;
      }

      private void miOptions_Click(object sender, EventArgs e) {
         if (opt == null || opt.IsDisposed || (!opt.IsDisposed && !opt.Created)) {
            joys.Refresh();
            SelectDefaultJoystick();
            using var dialog = new fOptions(this);
            opt = dialog;
            if (dialog.ShowDialog(this) == DialogResult.OK)
               OptionsUpdated?.Invoke();
         }
      }

      private void miRefresh_Click(object sender, EventArgs e) {
         joys.Refresh();
         SelectDefaultJoystick();
         RefreshGameWindows();
      }

      private void miSwitchNext_Click(object sender, EventArgs e) {
         // The tray menu must close before Windows will grant foreground focus.
         mTray.BeginInvoke((Action)(() => {
            SwitchWindow(1, (success, result) => {
               if (!success)
                  tStatus.ShowBalloonTip(2500, "FFXI Switch Monitor", result, ToolTipIcon.Warning);
            });
         }));
      }

      private void miExit_Click(object sender, EventArgs e) {
         //Save state info
         MagSetManager.Save();
         //Save program config
         config.Save();

         //Deallocate objects
         MagSetManager.SetCreated -= new MagnifierSetCallback(MagSetManager_SetCreated);
         MagSetManager.SetRemoved -= new MagnifierSetCallback(MagSetManager_SetRemoved);
         MagSetManager.SetChanged -= new MagnifierSetCallback(MagSetManager_SetChanged);
         tStatus.Dispose();

         //Kill the thread
         Application.Exit();
      }

      private void miMagnifier_Click(object sender, EventArgs e) {
         MagSetManager.OpenNext();
      }
      
      private void miMagnifierOpenAll_Click(object sender, EventArgs e) {
         this.MagSetManager.OpenAll();
      }

      private void miMagnifierCloseAll_Click(object sender, EventArgs e) {
         this.MagSetManager.CloseAll();
      }

      private void tStatus_MouseDoubleClick(object sender, MouseEventArgs e) {
         if (e.Button == MouseButtons.Left) {
            miOptions_Click(sender, e);
         }
      }

      void tGather_Tick(object sender, EventArgs e) {
         RefreshGameWindows();
      }

      private void miSaveNow_Click(object sender, EventArgs e) {
         if (!config.CanPersist) {
            MessageBox.Show("Windows settings storage is unavailable. Changes apply to this session only.",
               "Switch Monitor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
         }
         MagSetManager.Save();
         config.Save();
         MessageBox.Show("Configuration has been successfully written.", "Switch Monitor", MessageBoxButtons.OK, MessageBoxIcon.Information);
      }

      private void miNewMagSet_Click(object sender, EventArgs e) {
         string newname;
         if (fInputBox.GetTextResult(out newname) == DialogResult.OK) {
            MagSet set = MagSetManager.CreateSet(newname);
            MagSetManager.ChangeSet(set);
         }
      }

      private void miChangeMagSet_SubItem_Click(object sender, EventArgs e) {
         try {
            ToolStripItem menuitem = (ToolStripItem)sender;
            MagSet set = (MagSet)menuitem.Tag;
            MagSetManager.ChangeSet(set);
         } catch (Exception ex) {
            System.Diagnostics.Trace.WriteLine("Error changing set: " + ex.Message);
         }
      }

      private void miRemoveMagSet_SubItem_Click(object sender, EventArgs e) {
         try {
            if (MagSetManager.SetCount > 1) {
               ToolStripItem menuitem = (ToolStripItem)sender;
               MagSet set = (MagSet)menuitem.Tag;

               if (MessageBox.Show("Do you really wish to permanently remove the set '" + set.Name + "'?", "Switch Monitor", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes) {
                  MagSetManager.RemoveSet(set);
               }
            } else {
               MessageBox.Show("There is only one set available and cannot be removed. Create a new set first if you wish to remove it.", "Switch Monitor", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
         } catch (Exception ex) {
            System.Diagnostics.Trace.WriteLine("Error removing set: " + ex.Message);
         }
      }
   }
}
