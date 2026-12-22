// Window ordering and vacant positions added on 2026-12-21.
using System;
using System.Collections.Generic;
using System.Linq;

namespace FFXISwitchMon {
   public class FFXIWindow {
      public IntPtr hwnd;
      public string classname;
      public string title = string.Empty;
      public bool unallowactivate;

      internal uint ProcessId { get; set; }
      internal long ProcessStartTime { get; set; }
      internal bool IsConnected { get; set; } = true;
   }

   internal sealed class WindowOrder {
      private readonly List<FFXIWindow> slots = new();

      internal IReadOnlyList<FFXIWindow> Slots => slots;

      internal int IndexOf(FFXIWindow window) => slots.IndexOf(window);

      internal int FindForeground(IntPtr hwnd) =>
         slots.FindIndex(window => window.IsConnected && window.hwnd == hwnd);

      internal bool Move(int from, int to) {
         if ((uint)from >= (uint)slots.Count || (uint)to >= (uint)slots.Count || from == to)
            return false;

         FFXIWindow window = slots[from];
         slots.RemoveAt(from);
         slots.Insert(to, window);
         return true;
      }

      internal bool Refresh(IReadOnlyList<FFXIWindow> detected) {
         var remaining = new List<FFXIWindow>(detected);
         var matched = new bool[slots.Count];
         bool changed = false;

         // Match exact handles first, so a process with more than one window
         // keeps each of its existing positions.
         for (int i = 0; i < slots.Count; i++) {
            FFXIWindow slot = slots[i];
            int match = remaining.FindIndex(window => window.hwnd == slot.hwnd && SameProcess(slot, window));
            if (match >= 0) {
               changed |= UpdateSlot(slot, remaining[match]);
               remaining.RemoveAt(match);
               matched[i] = true;
            }
         }

         // A window can be recreated by the same process. If its process
         // identity is still known, retain its position even with a new handle.
         for (int i = 0; i < slots.Count; i++) {
            if (matched[i])
               continue;

            FFXIWindow slot = slots[i];
            int match = remaining.FindIndex(window => slot.ProcessStartTime != 0 &&
               window.ProcessStartTime == slot.ProcessStartTime && SameProcess(slot, window));
            if (match >= 0) {
               changed |= UpdateSlot(slot, remaining[match]);
               remaining.RemoveAt(match);
            } else if (slot.IsConnected) {
               slot.IsConnected = false;
               changed = true;
            }
         }

         // Only newly discovered processes fill vacant positions. If several
         // arrive between refreshes, use their creation order.
         foreach (FFXIWindow window in remaining
            .OrderBy(window => window.ProcessStartTime == 0 ? long.MaxValue : window.ProcessStartTime)
            .ThenBy(window => window.ProcessId)) {
            window.IsConnected = true;
            int vacant = slots.FindIndex(slot => !slot.IsConnected);
            if (vacant >= 0)
               slots[vacant] = window;
            else
               slots.Add(window);

            changed = true;
         }

         return changed;
      }

      internal FFXIWindow FindNext(int index, int direction, IntPtr foreground,
         Func<FFXIWindow, bool> isLive) {
         for (int attempt = 0; attempt < slots.Count; attempt++) {
            index = (index + direction + slots.Count) % slots.Count;
            FFXIWindow window = slots[index];
            if (window.IsConnected && !window.unallowactivate && window.hwnd != foreground && isLive(window))
               return window;
         }

         return null;
      }

      private static bool SameProcess(FFXIWindow slot, FFXIWindow window) =>
         slot.ProcessId == window.ProcessId &&
         (slot.ProcessStartTime == 0 || window.ProcessStartTime == 0 ||
            slot.ProcessStartTime == window.ProcessStartTime);

      private static bool UpdateSlot(FFXIWindow slot, FFXIWindow window) {
         bool changed = !slot.IsConnected || slot.hwnd != window.hwnd ||
            slot.title != window.title || slot.classname != window.classname;

         slot.IsConnected = true;
         slot.hwnd = window.hwnd;
         slot.title = window.title;
         slot.classname = window.classname;
         if (window.ProcessStartTime != 0)
            slot.ProcessStartTime = window.ProcessStartTime;

         return changed;
      }
   }
}
