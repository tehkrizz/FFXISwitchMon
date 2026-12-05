using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using SharpGen.Runtime;
using Vortice.DirectInput;

namespace Joy {
   internal sealed class XInputGamepad {
      // XUSB maps these standard controls to HID Button usages 1 through 10.
      private static readonly ushort[] StandardButtons = {
         0x1000, 0x2000, 0x4000, 0x8000, // A, B, X, Y
         0x0100, 0x0200, 0x0020, 0x0010, // LB, RB, Back, Start
         0x0040, 0x0080                  // Left and right stick buttons
      };

      private readonly Dictionary<int, ushort> buttonMasks;
      private uint? slot;
      private long nextSlotScan;

      private XInputGamepad(Dictionary<int, ushort> buttonMasks) {
         this.buttonMasks = buttonMasks;
      }

      internal static XInputGamepad TryCreate(IDirectInputDevice8 device, int buttonCount) {
         try {
            // Windows includes an IG_ component in the HID path of XInput devices.
            if (device.Properties.InterfacePath?.Contains("&IG_", StringComparison.OrdinalIgnoreCase) != true)
               return null;

            var masks = new Dictionary<int, ushort>();
            foreach (var button in device.GetObjects(DeviceObjectTypeFlags.Button)) {
               int index = button.ObjectId.InstanceNumber;
               if (button.UsagePage == 0x09 && button.Usage >= 1 && button.Usage <= StandardButtons.Length &&
                   (uint)index < (uint)buttonCount)
                  masks[index] = StandardButtons[button.Usage - 1];
            }
            return masks.Count > 0 ? new XInputGamepad(masks) : null;
         } catch (SharpGenException ex) {
            Trace.TraceInformation("XInput identification unavailable: {0}", ex.Message);
            return null;
         }
      }

      internal bool TryRead(out State state) {
         state = default;
         long now = Environment.TickCount64;
         if (now >= nextSlotScan) {
            nextSlotScan = now + 1000;
            slot = null;
            for (uint candidate = 0; candidate < 4; candidate++) {
               if (XInputGetState(candidate, out State candidateState) != 0)
                  continue;
               if (slot.HasValue) {
                  slot = null;
                  return false;
               }
               slot = candidate;
               state = candidateState;
            }
            return slot.HasValue;
         }

         if (slot is uint selected && XInputGetState(selected, out state) == 0)
            return true;

         slot = null;
         return false;
      }

      internal void ApplyButtons(State state, bool[] buttons) {
         foreach (var mapping in buttonMasks)
            buttons[mapping.Key] = (state.Buttons & mapping.Value) != 0;
      }

      [StructLayout(LayoutKind.Sequential)]
      internal struct State {
         public uint Packet;
         public ushort Buttons;
         public byte LeftTrigger, RightTrigger;
         public short X, Y, RightX, RightY;
      }

      [DllImport("xinput1_4.dll")]
      private static extern uint XInputGetState(uint userIndex, out State state);
   }
}
