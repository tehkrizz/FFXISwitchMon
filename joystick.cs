// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using SharpGen.Runtime;
using Vortice.DirectInput;

namespace Joy {
   public delegate void ButtonPressCallback(Joystick joystick, int id);

   public sealed class Joystick : IDisposable {
      private readonly IDirectInputDevice8 device;
      private readonly Timer timer;
      private readonly bool[] buttons;
      private readonly XInputGamepad xinput;
      private JoystickState current = new JoystickState();
      private JoystickState sample = new JoystickState();
      private bool hasState;
      private bool? reportedXInput;

      public event ButtonPressCallback ButtonPressDown;
      public event ButtonPressCallback ButtonPressUp;
      public event Action Disconnected;

      internal Joystick(IDirectInputDevice8 device, DeviceInstance instance, IntPtr window) {
         this.device = device;
         Name = instance.InstanceName;
         ID = instance.InstanceGuid;
         device.SetCooperativeLevel(window, CooperativeLevel.Background | CooperativeLevel.NonExclusive).CheckError();
         device.SetDataFormat<RawJoystickState>().CheckError();
         device.Properties.Range = new InputRange(0, 65535);
         NumberButtons = Math.Clamp(device.Capabilities.ButtonCount, 0, current.Buttons.Length);
         buttons = new bool[NumberButtons];
         xinput = XInputGamepad.TryCreate(device, NumberButtons);

         timer = new Timer { Interval = 20 };
         timer.Tick += (_, _) => Poll();
      }

      public string Name { get; }
      public Guid ID { get; }
      public int NumberButtons { get; }
      public int X { get; private set; } = 32767;
      public int Y { get; private set; } = 32767;
      internal bool SupportsXInput => xinput != null;
      internal bool EnableXInput { get; set; }
      internal bool XInputActive { get; private set; }

      public override string ToString() => Name;

      public void Acquire() {
         if (timer.Enabled)
            return;

         hasState = false;
         reportedXInput = null;
         Trace.WriteLine($"Monitoring {Name}; XInput enabled={EnableXInput}.");
         device.Acquire();
         Poll();
         timer.Start();
      }

      public void Unacquire() {
         timer.Stop();
         device.Unacquire();
         hasState = false;
         XInputActive = false;
         X = Y = 32767;
      }

      private void Poll() {
         bool directAvailable = TryReadDirectInput();
         if (directAvailable)
            (current, sample) = (sample, current);

         XInputGamepad.State xbox = default;
         XInputActive = EnableXInput && xinput.TryRead(out xbox);
         if (reportedXInput != XInputActive) {
            Trace.WriteLine($"Controller source: XInput={XInputActive}, DirectInput={directAvailable}.");
            reportedXInput = XInputActive;
         }
         if (!directAvailable && !XInputActive) {
            if (hasState) {
               hasState = false;
               X = Y = 32767;
               Disconnected?.Invoke();
            }
            return;
         }

         if (!directAvailable)
            Array.Clear(current.Buttons);

         if (XInputActive) {
            // XInput owns the standard Xbox buttons. DirectInput can still
            // supply buttons outside the standard Xbox mapping.
            xinput.ApplyButtons(xbox, current.Buttons);
            X = xbox.X + 32768;
            Y = 32767 - xbox.Y;
         } else {
            X = current.X;
            Y = current.Y;
         }

         bool hadState = hasState;
         hasState = true;
         for (int id = 0; id < NumberButtons; id++) {
            bool wasPressed = buttons[id];
            buttons[id] = current.Buttons[id];
            if (!hadState || wasPressed == buttons[id])
               continue;

            if (buttons[id]) {
               Trace.WriteLine($"Controller press: button {id + 1}, XInput={XInputActive}.");
               ButtonPressDown?.Invoke(this, id);
            } else {
               ButtonPressUp?.Invoke(this, id);
            }
         }
      }

      private bool TryReadDirectInput() {
         try {
            if (device.Poll().Failure && (device.Acquire().Failure || device.Poll().Failure))
               return false;

            device.GetCurrentJoystickState(ref sample);
            return true;
         } catch (SharpGenException) {
            // Acquisition can be lost between Poll and GetDeviceState.
            device.Acquire();
            return false;
         }
      }

      public void Dispose() {
         Unacquire();
         timer.Dispose();
         device.Dispose();
      }
   }

   public sealed class Joysticks : IDisposable {
      private readonly Form host = new Form();
      private readonly List<Joystick> devices = new List<Joystick>();
      private readonly IDirectInput8 input;

      public Joysticks() {
         var result = DInput.DirectInput8Create(out input);
         if (result.Failure)
            Trace.TraceWarning("DirectInput initialization failed: " + result);

         Refresh();
      }

      public Joystick this[int index] => devices[index];
      public int Count => devices.Count;
      public List<Joystick>.Enumerator GetEnumerator() => devices.GetEnumerator();

      public Joystick FindJoystick(Guid id) => devices.Find(device => device.ID == id);

      public void Refresh() {
         if (input == null)
            return;

         int xinputDevices = 0;
         Joystick xinputCandidate = null;
         foreach (DeviceInstance instance in input.GetDevices(DeviceClass.GameControl, DeviceEnumerationFlags.AttachedOnly)) {
            Joystick joystick = FindJoystick(instance.InstanceGuid);
            if (joystick == null) {
               if (input.CreateDevice(instance.InstanceGuid, out IDirectInputDevice8 device).Failure)
                  continue;
               try {
                  joystick = new Joystick(device, instance, host.Handle);
                  devices.Add(joystick);
               } catch (SharpGenException ex) {
                  device.Dispose();
                  Trace.TraceWarning("Cannot initialize controller {0}: {1}", instance.InstanceName, ex.Message);
                  continue;
               }
            }

            if (joystick.SupportsXInput) {
               xinputCandidate = joystick;
               xinputDevices++;
            }
         }

         // XInput exposes numbered slots, independent of DirectInput device IDs.
         // Only select it automatically when the device match is unambiguous.
         foreach (Joystick joystick in devices)
            joystick.EnableXInput = xinputDevices == 1 && joystick == xinputCandidate;
      }

      public void Dispose() {
         foreach (Joystick device in devices)
            device.Dispose();

         input?.Dispose();
         host.Dispose();
      }
   }
}
