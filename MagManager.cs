// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
using System;
using System.Collections.Generic;
using System.Text;

namespace FFXISwitchMon {
   public delegate void MagnifierSetCallback(MagSet set);
   public delegate void MagnifierStateCallback(MagData state);

   public class MagData {
      //================================================================================================
      // Storage
      //================================================================================================
      //objects
      internal MagSet m_parent;
      public fMagnifier window;

      //state data
      private Int32 m_left;
      private Int32 m_top;
      private Int32 m_width;
      private Int32 m_height;
      private Int32 m_zoom;
      private Int32 m_offsetx;
      private Int32 m_offsety;
      private WindowFlags m_flags;
      private string m_ID;
      internal bool dirty = false;
      internal bool locked = false;

      //types      
      private const byte DATAVERSION = 0;
      private enum WindowFlags : int {
         WindowVisible    = 1,
         WindowOnTop      = 2,
         WindowBorderLess = 4,
         WindowUnlocked   = 8
      }

      //================================================================================================
      // Constructor
      //================================================================================================
      public MagData(MagSet parent, string ID) : this(parent, ID, null) {}
      public MagData(MagSet parent, string ID, byte[] statedata) {
         m_parent = parent;
         m_ID = ID;

         //Extract the window information.
         IntPtr current = m_parent.m_monitor.CurrentWindow != null ? (IntPtr)m_parent.m_monitor.CurrentWindow.hwnd : (IntPtr)null;
         if (statedata != null) {
            //Read Binary Data
            byte version = statedata[0];                                    //(1 byte)
            //Version 0
            if (version <= 0) {
               m_left         = System.BitConverter.ToInt32(statedata,  1); //(4 bytes)
               m_top          = System.BitConverter.ToInt32(statedata,  5); //(4 bytes)
               m_width        = System.BitConverter.ToInt32(statedata,  9); //(4 bytes)
               m_height       = System.BitConverter.ToInt32(statedata, 13); //(4 bytes)
               m_zoom         = System.BitConverter.ToInt32(statedata, 17); //(4 bytes)
               m_offsetx      = System.BitConverter.ToInt32(statedata, 21); //(4 bytes)
               m_offsety      = System.BitConverter.ToInt32(statedata, 25); //(4 bytes)
               m_flags        = (WindowFlags)System.BitConverter.ToInt32(statedata, 29); //(4 bytes)
            }
            
            window = new fMagnifier(m_parent.m_monitor, this, current);
            if ((m_flags & WindowFlags.WindowVisible) > 0 && m_parent.isActive)
               window.Show();
         } else {
            m_left = -1;
            m_top = -1;
            m_width = -1;
            m_height = -1;
            m_zoom = 50;
            m_offsetx = 0;
            m_offsety = 0;
            m_flags = WindowFlags.WindowVisible | WindowFlags.WindowUnlocked;

            window = new fMagnifier(m_parent.m_monitor, this, current);
            if (m_parent.isActive)
               window.Show();
         }
      }

      //================================================================================================
      // Properties
      //================================================================================================
      public Int32 Left {
         get { return m_left; }
         set {
            if (!locked) {
               m_left = value;
               dirty = true;
            }
         }
      }
      public Int32 Top {
         get { return m_top; }
         set {
            if (!locked) {
               m_top = value;
               dirty = true;
            }
         }
      }
      public Int32 Height {
         get { return m_height; }
         set {
            if (!locked) {
               m_height = value;
               dirty = true;
            }
         }
      }
      public Int32 Width {
         get { return m_width; }
         set {
            if (!locked) {
               m_width = value;
               dirty = true;
            }
         }
      }
      public Int32 Zoom {
         get { return m_zoom; }
         set {
            if (!locked) {
               m_zoom = value;
               dirty = true;
            }
         }
      }
      public Int32 OffsetX {
         get { return m_offsetx; }
         set {
            if (!locked) {
               m_offsetx = value;
               dirty = true;
            }
         }
      }
      public Int32 OffsetY {
         get { return m_offsety; }
         set {
            if (!locked) {
               m_offsety = value;
               dirty = true;
            }
         }
      }
      public bool AlwaysOnTop {
         get { return (m_flags & WindowFlags.WindowOnTop) > 0; }
         set {
            if (!locked) {
               m_flags |= WindowFlags.WindowOnTop;
               if (!value)
                  m_flags -= WindowFlags.WindowOnTop;
               dirty = true;
            }
         }
      }
      public bool BorderLess {
         get { return (m_flags & WindowFlags.WindowBorderLess) > 0; }
         set {
            if (!locked) {
               m_flags |= WindowFlags.WindowBorderLess;
               if (!value)
                  m_flags -= WindowFlags.WindowBorderLess;
               dirty = true;
            }
         }
      }
      public bool Unlocked {
         get { return (m_flags & WindowFlags.WindowUnlocked) > 0; }
         set {
            if (!locked) {
               m_flags |= WindowFlags.WindowUnlocked;
               if (!value)
                  m_flags -= WindowFlags.WindowUnlocked;
               dirty = true;
            }
         }
      }
      public bool Visible {
         get { return (m_flags & WindowFlags.WindowVisible) > 0; }
         set {
            if (!locked) {
               m_flags |= WindowFlags.WindowVisible;
               if (!value)
                  m_flags -= WindowFlags.WindowVisible;
               dirty = true;
            }
         }
      }
      internal string ID {
         get { return m_ID; }
      }

      internal bool isDirty {
         get { return dirty; }
      }
      internal byte[] StateData {
         get {
            byte[] state = new byte[33];

            state[0] = DATAVERSION;
            BitConverter.GetBytes(m_left).CopyTo(state, 1);
            BitConverter.GetBytes(m_top).CopyTo(state, 5);
            BitConverter.GetBytes(m_width).CopyTo(state, 9);
            BitConverter.GetBytes(m_height).CopyTo(state, 13);
            BitConverter.GetBytes(m_zoom).CopyTo(state, 17);
            BitConverter.GetBytes(m_offsetx).CopyTo(state, 21);
            BitConverter.GetBytes(m_offsety).CopyTo(state, 25);
            BitConverter.GetBytes((Int32)m_flags).CopyTo(state, 29);

            return state;
         }
      }

      internal bool StateLocked {
         get { return locked; }
         set { locked = value; }
      }

      //================================================================================================
      // Methods
      //================================================================================================
      public void KillWindow() {
         m_parent.Remove(this);
      }
   }

   public class MagSet {
      //================================================================================================
      // Storage
      //================================================================================================
      internal Dictionary<string, MagData> m_windows;
      internal string m_name;
      internal Options m_config;
      internal MagSets m_parent;
      internal fMonitor m_monitor;
      internal bool m_active;

      //events
      public event MagnifierStateCallback StateCreated;
      public event MagnifierStateCallback StateRemoved;

      //================================================================================================
      // Constructor
      //================================================================================================
      public MagSet(string name, Options config, MagSets parent) {
         //Initialize
         m_config  = config.OpenSubKey(name);
         m_name    = name;
         m_windows = new Dictionary<string, MagData>();
         m_parent  = parent;
         m_monitor = parent.m_monitor;

         //Read the configuration block and initialize state information for any windows found.
         LoadSet();
      }

      //================================================================================================
      // Properties
      //================================================================================================
      public string Name {
         get { return m_name; }
      }
      public Dictionary<string, MagData> Windows {
         get { return m_windows; }
      }
      public bool isActive {
         get { return m_active; }
         internal set {
            m_active = value;
            ChangeActiveState(m_active);
         }
      }

      //================================================================================================
      // Methods
      //================================================================================================
      public void SaveSet() {
         foreach (KeyValuePair<string, MagData> pair in m_windows) {
            if (pair.Value.isDirty)
               m_config[pair.Value.ID] = pair.Value.StateData;
         }
         m_config.Save();
      }
      internal void LoadSet() {
         this.CloseAll();

         //Clear the window list
         m_windows.Clear();

         //Check each value under the set key
         foreach (KeyValuePair<string, object> pair in m_config) {
            if (pair.Value is byte[]) {
               byte[] data = (byte[])pair.Value;
               if (data.GetLength(0) >= 33) {
                  MagData item = new MagData(this, pair.Key, data);
                  m_windows.Add(pair.Key, item);
               } else {
#if DEBUG
                  System.Diagnostics.Trace.WriteLine("Window data for '" + pair.Key + "' discarded due to insufficient size.");
#endif
               }
            } else {
#if DEBUG
               System.Diagnostics.Trace.WriteLine("Window data for '" + pair.Key + "' discarded due to invalid format.");
#endif
            }
         }
      }

      public Dictionary<string, MagData>.Enumerator GetEnumerator() {
         return m_windows.GetEnumerator();
      }

      /// <summary>
      /// Called when the active state for the set changes.
      /// 
      /// This method differs from the standard functions in that:
      /// * The visible state is preserved when deactivating.
      /// * Only windows that were previously visible are opened when activating.
      /// </summary>
      /// <param name="active">Enables or Disables the active state</param>
      private void ChangeActiveState(bool active) {
         IntPtr current = m_parent.m_monitor.CurrentWindow != null ? (IntPtr)m_parent.m_monitor.CurrentWindow.hwnd : (IntPtr)null;
         if (m_windows.Count > 0) {
            foreach(KeyValuePair<string, MagData> item in m_windows) {
               item.Value.StateLocked = true;
               if (active) {
                  if (item.Value.Visible) {
                     if (item.Value.window == null || item.Value.window.IsDisposed)
                        item.Value.window = new fMagnifier(m_parent.m_monitor, item.Value, current);

                     if (item.Value.window.Created) {
                        if (!item.Value.window.Visible)
                           item.Value.window.Visible = true;
                     } else {
                        item.Value.window.Show();
                     }
                  }
               } else {
                  if (item.Value.window != null && !item.Value.window.IsDisposed && item.Value.window.Created)
                     item.Value.window.Close();
               }
               item.Value.StateLocked = false;
               m_active = active;
            }
         }
      }

      /// <summary>
      /// Activates the set
      /// </summary>
      public void Activate() {
         m_parent.ChangeSet(this);
      }

      /// <summary>
      /// Permanently removes the mag state from the set and closes the window. Takes effect immediatly regardless of save().
      /// </summary>
      /// <param name="item">Item to remove</param>
      public void Remove(MagData item) {
         if (m_windows.ContainsValue(item)) {
            if (item.window != null && !item.window.IsDisposed && item.window.Created)
               item.window.Close();
            m_windows.Remove(item.ID);
            m_config.Remove(item.ID);
            if (this.StateRemoved != null)
               this.StateRemoved(item);
         }
      }

      /// <summary>
      /// Determines if any mag windows within the set are open
      /// </summary>
      /// <returns>Returns True if there are any windows currently displayed, otherwise false</returns>
      public bool AnyOpen() {
         if (m_windows.Count > 0) {
            foreach (KeyValuePair<string, MagData> item in m_windows) {
               if (item.Value.window != null && !item.Value.window.IsDisposed && item.Value.window.Created && item.Value.window.Visible == true)
                  return true;
            }
         }
         return false;
      }

      /// <summary>
      /// Opens all mag windows within the set that are invisible or that have been closed
      /// </summary>
      public void OpenAll() {
         //Only manipulate windows while the set is active
         if (!m_active)
            return;
         //Grab the hWnd of the current game window, or use the desktop if there are none
         IntPtr current = m_parent.m_monitor.CurrentWindow != null ? (IntPtr)m_parent.m_monitor.CurrentWindow.hwnd : (IntPtr)null;

         if (m_windows.Count > 0) {
            foreach (KeyValuePair<string, MagData> item in m_windows) {
               if (item.Value.window == null || item.Value.window.IsDisposed)
                  item.Value.window = new fMagnifier(m_parent.m_monitor, item.Value, current);

               if (item.Value.window.Created) {
                  if (!item.Value.window.Visible) {
                     item.Value.window.Visible = true;
                     item.Value.Visible = true;
                  }
               } else {
                  item.Value.window.Show();
                  item.Value.Visible = true;
               }
            }
         }
      }

      /// <summary>
      /// Closes all open windows within the set
      /// </summary>
      public void CloseAll() {
         //Only manipulate windows while the set is active
         if (!m_active)
            return;
         foreach(KeyValuePair<string, MagData> item in m_windows) {
            if (item.Value.window != null && !item.Value.window.IsDisposed && item.Value.window.Created) {
               item.Value.window.Close();
               item.Value.Visible = false;
            }
         }
      }

      /// <summary>
      /// Creates a random 8 character ID. Used to store window states within the configuration.
      /// </summary>
      /// <returns>New non-conflicting window ID</returns>
      private string CreateID() {
         int attempt = 0;

         //Only allow up to 10 attempts.
         while(attempt < 10) {
            //Generate a random ID to assign to the window. 
            StringBuilder builder = new StringBuilder();
            Random random = new Random();
            for(int i = 0; i < 8; i++) {
               builder.Append((char)Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)))); 
            }
            //If the key already exists generate a new one, otherwise return it.
            if (!this.m_windows.ContainsKey(builder.ToString()))
               return builder.ToString();
            attempt++;
         }
         return null;
      }

      /// <summary>
      /// Searches for the first window within the collection that is currently invisible or closed and opens it.
      /// If there are no invisible or closed windows, a new window with default settings is opened instead.
      /// </summary>
      public void OpenNext() {
         //Only manipulate windows while the set is active
         if (!m_active)
            return;
         //Grab the hWnd of the current game window, or use the desktop if there are none
         IntPtr current = m_parent.m_monitor.CurrentWindow != null ? (IntPtr)m_parent.m_monitor.CurrentWindow.hwnd : (IntPtr)null;

         //Look through the state list and find a mag window slot that closed/released
         if (m_windows.Count > 0) {
            foreach (KeyValuePair<string, MagData> item in m_windows) {
               //the window was closed or release, recreate
               if (item.Value.window == null || item.Value.window.IsDisposed)
                  item.Value.window = new fMagnifier(m_parent.m_monitor, item.Value, current);

               //Show the window
               if (item.Value.window.Created) {
                  if (!item.Value.window.Visible) {
                     item.Value.window.Visible = true;
                     item.Value.Visible = true;
                     return;
                  }
               } else {
                  item.Value.window.Show();
                  item.Value.Visible = true;
                  return;
               }
            }
         }

         //Create new state object
         string newid = CreateID();
         MagData newstate = new MagData(this, newid);
         m_windows.Add(newid, newstate);
         if (this.StateCreated != null)
            this.StateCreated(newstate);

      }
   }

   public class MagSets {
      //================================================================================================
      // Storage
      //================================================================================================
      internal fMonitor     m_monitor;
      internal Options      m_config;
      internal Dictionary<string, MagSet> m_sets;
      internal MagSet       m_active;

      //events
      public event MagnifierSetCallback SetChanged;
      public event MagnifierSetCallback SetCreated;
      public event MagnifierSetCallback SetRemoved;

      //================================================================================================
      // Constructor
      //================================================================================================
      public MagSets(fMonitor parent, Options config) {
         m_monitor = parent;
         m_config = config.OpenSubKey("sets");
         m_sets = new Dictionary<string, MagSet>();
         string m_lastset = m_config.GetValue<string>("LastSet", null);

         foreach (string key in m_config.GetSubKeyNames()) {
            m_sets.Add(key, new MagSet(key, m_config, this));
         }
         if (m_sets.Count > 0) {
            if (m_lastset != null && m_sets.ContainsKey(m_lastset)) {
               ChangeSet(m_lastset);
            } else {
               try {
                  Dictionary<string, MagSet>.Enumerator setenum = m_sets.GetEnumerator();
                  setenum.MoveNext();
                  ChangeSet(setenum.Current.Value);
               } catch (Exception) {
               }
            }
         } else {
            MagSet newset = new MagSet("Default", m_config, this);
            m_sets.Add("Default", newset);
            ChangeSet(newset);
         }
      }

      //================================================================================================
      // Properties
      //================================================================================================
      /// <summary>
      /// Retrieves the active set
      /// </summary>
      public MagSet ActiveSet {
         get { return m_active; }
      }

      /// <summary>
      /// Retrieves the number of available sets
      /// </summary>
      public int SetCount {
         get { return m_sets.Count; }
      }

      //================================================================================================
      // Methods
      //================================================================================================
      public Dictionary<string, MagSet>.Enumerator GetEnumerator() {
         return m_sets.GetEnumerator();
      }

      /// <summary>
      /// Opens or Creates a set with the given name
      /// </summary>
      /// <param name="name">Name of the new set to create or open</param>
      /// <returns>Set object</returns>
      public MagSet CreateSet(string name) {
         if (!m_sets.ContainsKey(name)) {
            MagSet newset = new MagSet(name, m_config, this);
            m_sets.Add(name, newset);
            if (SetCreated != null)
               this.SetCreated(newset);
            return newset;
         } else {
            return m_sets[name];
         }
      }

      /// <summary>
      /// Changes the active set
      /// </summary>
      /// <param name="name">Name of the set to activate</param>
      public void ChangeSet(string name) {
         if (m_sets.ContainsKey(name)) {
            ChangeSet(GetSet(name));
         }
      }
      public void ChangeSet(MagSet set) {
         //Only change set if the target set exists within collection
         if (m_sets.ContainsValue(set) && set != this.m_active) {
            //Deactivate all sets
            foreach (KeyValuePair<string, MagSet> pair in m_sets) {
               if (pair.Value != set)
                  pair.Value.isActive = false;
            }
            m_active = set;
            set.isActive = true;
            if (this.SetChanged != null)
               this.SetChanged(set);
         }          
      }

      /// <summary>
      /// Retrieves the set with the given name
      /// </summary>
      /// <param name="name">Name of the set to retrieve</param>
      /// <returns>Set object</returns>
      public MagSet GetSet(string name) {
         try {
            return m_sets[name];
         } catch (KeyNotFoundException) {
         }
         return null;
      }

      /// <summary>
      /// Removes the set from the collection and immediatly removes its state data from the configuration
      /// </summary>
      /// <param name="set">Name of the set to remove</param>
      /// <returns>Returns true if item was removed</returns>
      public bool RemoveSet(MagSet set) {
         if (m_sets.Count > 1 && m_sets.ContainsKey(set.Name)) {
            set.CloseAll();
            m_sets.Remove(set.Name);
            m_config.RemoveSubKey(set.Name);
            if (this.SetRemoved != null)
               this.SetRemoved(set);
            //If the current set was removed, then change to the first set within the collection
            if (set == m_active) {
               try {
                  Dictionary<string, MagSet>.Enumerator setenum = m_sets.GetEnumerator();
                  setenum.MoveNext();
                  ChangeSet(setenum.Current.Value);
               } catch (Exception) {
               }
            }
            return true;
         }
         return false;
      }

      //---------------------------------------------------------------
      // Forward to active set
      //---------------------------------------------------------------
      /// <summary>
      /// Removes the specified window state from the active set
      /// </summary>
      /// <param name="item">Window to remove from the set</param>
      public void Remove(MagData item) {
         if (m_active != null)
            m_active.Remove(item);
      }
      /// <summary>
      /// Determines if any windows from the active set are open
      /// </summary>
      /// <returns>Returns true if any windows are open</returns>
      public bool AnyOpen() {
         if (m_active != null)
            return m_active.AnyOpen();
         return false;
      }
      /// <summary>
      /// Displays any invisible or closed windows from the active set
      /// </summary>
      public void OpenAll() {
         if (m_active != null)
            m_active.OpenAll();
      }
      /// <summary>
      /// Closes all windows from the active set
      /// </summary>
      public void CloseAll() {
         if (m_active != null)
            m_active.CloseAll();
      }
      /// <summary>
      /// Opens an old or Creates a new window from the active set
      /// </summary>
      public void OpenNext() {
         if (m_active != null)
            m_active.OpenNext();
      }
      /// <summary>
      /// Saves the state data for all sets to the configuration
      /// </summary>
      public void Save() {
         if (m_active != null) 
            m_config["LastSet"] = m_active.Name;
         m_config.Save();
         foreach (KeyValuePair<string, MagSet> pair in m_sets) {
            pair.Value.SaveSet();
         }
      }
      
      public MagSet FindNextSet() {
         //Only process if there are 2 or more sets or if there is no active set
         if (m_sets.Count > 1 || m_active == null) {
            MagSet first;
            Dictionary<string, MagSet>.Enumerator setenum = m_sets.GetEnumerator();

            //Load and capture the first set
            setenum.MoveNext();
            first = setenum.Current.Value;

            //There is no active set so just activate the first set found
            if (m_active == null) {
               return first;
            }

            //Loop through each set
            while (setenum.Current.Value != null) {
               if (setenum.Current.Value == this.m_active) {
                  //The active set has been found, so advance the cursor
                  setenum.MoveNext();
                  if (setenum.Current.Value != null) {
                     //Change to the next set
                     return setenum.Current.Value;
                  } else {
                     //The active set was at the end, so change to the first set found
                     return first;
                  }
               }
               setenum.MoveNext();
            }
         }
         return null;
      }
      
      public void ActivateNextSet() {
         //Only process if there are 2 or more sets or if there is no active set
         if (m_sets.Count > 1 || m_active == null) {
            MagSet first;
            Dictionary<string, MagSet>.Enumerator setenum = m_sets.GetEnumerator();

            //Load and capture the first set
            setenum.MoveNext();
            first = setenum.Current.Value;

            //There is no active set so just activate the first set found
            if (m_active == null) {
               this.ChangeSet(first);
               return;
            }

            //Loop through each set
            while (setenum.Current.Value != null) {
               if (setenum.Current.Value == this.m_active) {
                  //The active set has been found, so advance the cursor
                  setenum.MoveNext();
                  if (setenum.Current.Value != null) {
                     //Change to the next set
                     this.ChangeSet(setenum.Current.Value);
                     return;
                  } else {
                     //The active set was at the end, so change to the first set found
                     this.ChangeSet(first);
                     return;
                  }
               }
               setenum.MoveNext();
            }
         }
      }
      public void ActivatePreviousSet() {
         //Only process if there are 2 or more sets or if there is no active set
         if (m_sets.Count > 1 || m_active == null) {
            MagSet previous;
            Dictionary<string, MagSet>.Enumerator setenum = m_sets.GetEnumerator();

            //Load and capture the first set
            previous = null;
            setenum.MoveNext();

            //There is no active set so just activate the first set found
            if (m_active == null) {
               this.ChangeSet(setenum.Current.Value);
               return;
            }

            //Loop through each set
            while (setenum.Current.Value != null) {
               if (setenum.Current.Value == this.m_active) {
                  //The active set has been found
                  if (previous != null) {
                     //Change to the previous set
                     this.ChangeSet(previous);
                     return;
                  } else {
                     //Forward the cursor to the very end
                     while (setenum.Current.Value != null) {
                        previous = setenum.Current.Value;
                        setenum.MoveNext();
                     }

                     //The active set was at the beginning, so change to the last set found
                     this.ChangeSet(previous);
                     return;
                  }
               }

               //Capture the item and then advance the cursor
               previous = setenum.Current.Value;
               setenum.MoveNext();
            }
         }
      }
   }
}
