using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FFXISwitchMon {
   internal sealed class ForegroundInput : IDisposable {
      private const ushort LeftAlt = 0xA4;
      private const uint KeyboardInput = 1;
      private const uint KeyUp = 0x0002;
      private static readonly int InputSize = Marshal.SizeOf<Input>();
      private static readonly int[] Modifiers = { 0x10, 0x11, 0x12, 0x5B, 0x5C }; // Shift, Ctrl, Alt, Windows
      private readonly Timer delay = new Timer { Interval = 40 };
      private Action retry;

      internal ForegroundInput() {
         delay.Tick += (_, _) => {
            delay.Stop();
            Action callback = retry;
            retry = null;
            callback?.Invoke();
         };
      }

      internal bool IsPending => retry != null;

      internal bool TryRequest(Action callback) {
         if (IsPending)
            return false;
         foreach (int modifier in Modifiers) {
            if ((GetAsyncKeyState(modifier) & 0x8000) != 0) {
               Trace.WriteLine("Foreground retry skipped because a keyboard modifier is held.");
               return false;
            }
         }

         // An Alt press releases the system's foreground lock. Translate the
         // user's explicit controller switch into a single balanced Alt tap.
         uint sent = SendInput(2, new[] { MakeKey(0), MakeKey(KeyUp) }, InputSize);
         Trace.WriteLine($"Foreground retry input: {sent} of 2 Alt events submitted.");
         if (sent != 2) {
            if (sent == 1)
               SendInput(1, new[] { MakeKey(KeyUp) }, InputSize);
            return false;
         }
         retry = callback;
         delay.Start();
         return true;
      }

      public void Dispose() {
         retry = null;
         delay.Dispose();
      }

      private static Input MakeKey(uint flags) => new Input {
         Type = KeyboardInput,
         Data = new InputData { Key = new KeyInput { VirtualKey = LeftAlt, Flags = flags } }
      };

      [StructLayout(LayoutKind.Sequential)]
      private struct Input {
         public uint Type;
         public InputData Data;
      }

      // INPUT uses the size and alignment of its largest union member.
      [StructLayout(LayoutKind.Explicit)]
      private struct InputData {
         [FieldOffset(0)] public KeyInput Key;
         [FieldOffset(0)] public MouseInput Mouse;
      }

      [StructLayout(LayoutKind.Sequential)]
      private struct KeyInput {
         public ushort VirtualKey, ScanCode;
         public uint Flags, Time;
         public UIntPtr ExtraInfo;
      }

      [StructLayout(LayoutKind.Sequential)]
      private struct MouseInput {
         public int X, Y;
         public uint MouseData, Flags, Time;
         public UIntPtr ExtraInfo;
      }

      [DllImport("user32.dll", SetLastError = true)]
      private static extern uint SendInput(uint count, Input[] inputs, int inputSize);

      [DllImport("user32.dll")]
      private static extern short GetAsyncKeyState(int virtualKey);
   }
}
