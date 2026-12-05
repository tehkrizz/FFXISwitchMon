// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
// Removed file logging and restricted DirectInput DLL loading on 2026-12-15.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Vortice.DirectInput;

namespace FFXISwitchMon
{
   //Application Callback Prototypes
   public delegate void OptionsChangedHandler();
   public delegate void GameWindowEventHandler(FFXIWindow window);

   //Global Classes & Enums
   public class FFXIWindow {
      public IntPtr hwnd;
      public string classname;
      public string title = string.Empty;
      public bool   dirty;
      public bool   unallowactivate;
   }

   public enum ActionCommand {
      ActivateNext = 0,
      ActivatePrev = 1,
      ToggleZoom = 2,
      ToggleMagnifiers = 3,
      CycleSets = 4,
      OpenMenu = 5,
   } 
   
   static class Program {
      public static Dictionary<ActionCommand, string> ActionDescription;
      public static Dictionary<ActionCommand, string> DefaultMenuTitles;
   
      /// <summary>
      /// The main entry point for the application.
      /// </summary>
      [STAThread]
      static void Main() {
         // DirectInput's native imports are defined in a separate assembly.
         NativeLibrary.SetDllImportResolver(typeof(DInput).Assembly, static (libraryName, assembly, _) =>
            NativeLibrary.Load(libraryName, assembly, DllImportSearchPath.System32));
         ApplicationConfiguration.Initialize();
         
         //Global settings
         ActionDescription = new Dictionary<ActionCommand,string>();
         ActionDescription[ActionCommand.ActivateNext]     = "Switch Next";
         ActionDescription[ActionCommand.ActivatePrev]     = "Switch Previous";
         ActionDescription[ActionCommand.ToggleZoom]       = "Toggle Maximize/Normal";
         ActionDescription[ActionCommand.ToggleMagnifiers] = "Toggle Magnifiers";
         ActionDescription[ActionCommand.CycleSets]        = "Cycle Magnifier Set";
         ActionDescription[ActionCommand.OpenMenu]         = "Toggle Menu";

         DefaultMenuTitles = new Dictionary<ActionCommand, string>();
         DefaultMenuTitles[ActionCommand.ActivateNext]     = "Next";
         DefaultMenuTitles[ActionCommand.ActivatePrev]     = "Previous";
         DefaultMenuTitles[ActionCommand.ToggleZoom]       = "Zoom";
         DefaultMenuTitles[ActionCommand.ToggleMagnifiers] = "%magstate%\n%curset%";
         DefaultMenuTitles[ActionCommand.CycleSets]        = "Next:\n%nextset%";

         //Debug Warnings
#if DEBUG
         System.Diagnostics.Trace.WriteLine("----------------------------\nDebug Mode Enabled.\n----------------------------");   
#if FAKEWND
#warning "Fake window generation enabled"
         System.Diagnostics.Trace.WriteLine("WARNING: Fake game window generation ENABLED!");
#endif
#endif

         //This is a windowless app, so only create the form object and start a generic pump
         using var app = new fMonitor();
         Application.Run();            
      }
   }
}
