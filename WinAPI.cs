// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
// Added the process creation time query on 2026-12-21.
using System;
using System.Text.RegularExpressions;
using System.Text;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace FFXISwitchMon
{
   [return: MarshalAs(UnmanagedType.Bool)]
   public delegate bool EnumWindowCallBack(IntPtr hwnd, IntPtr lParam);
   class WinAPI {
      public const uint PROCESS_TERMINATE = (0x0001);
      public const uint PROCESS_CREATE_THREAD = (0x0002);
      public const uint PROCESS_SET_SESSIONID = (0x0004);
      public const uint PROCESS_VM_OPERATION = (0x0008);
      public const uint PROCESS_VM_READ = (0x0010);
      public const uint PROCESS_VM_WRITE = (0x0020);
      public const uint PROCESS_DUP_HANDLE = (0x0040);
      public const uint PROCESS_CREATE_PROCESS = (0x0080);
      public const uint PROCESS_SET_QUOTA = (0x0100);
      public const uint PROCESS_SET_INFORMATION = (0x0200);
      public const uint PROCESS_QUERY_INFORMATION = (0x0400);
      public const uint PROCESS_SUSPEND_RESUME = (0x0800);

      public enum WindowMessage : int {
         WM_NULL                         = 0x0000,
         WM_CREATE                       = 0x0001,
         WM_DESTROY                      = 0x0002,
         WM_MOVE                         = 0x0003,
         WM_SIZE                         = 0x0005,
         WM_ACTIVATE                     = 0x0006,
         WM_SETFOCUS                     = 0x0007,
         WM_KILLFOCUS                    = 0x0008,
         WM_ENABLE                       = 0x000A,
         WM_SETREDRAW                    = 0x000B,
         WM_SETTEXT                      = 0x000C,
         WM_GETTEXT                      = 0x000D,
         WM_GETTEXTLENGTH                = 0x000E,
         WM_PAINT                        = 0x000F,
         WM_CLOSE                        = 0x0010,
         WM_QUERYENDSESSION              = 0x0011,
         WM_QUERYOPEN                    = 0x0013,
         WM_ENDSESSION                   = 0x0016,
         WM_QUIT                         = 0x0012,
         WM_ERASEBKGND                   = 0x0014,
         WM_SYSCOLORCHANGE               = 0x0015,
         WM_SHOWWINDOW                   = 0x0018,
         WM_WININICHANGE                 = 0x001A,
         WM_DEVMODECHANGE                = 0x001B,
         WM_ACTIVATEAPP                  = 0x001C,
         WM_FONTCHANGE                   = 0x001D,
         WM_TIMECHANGE                   = 0x001E,
         WM_CANCELMODE                   = 0x001F,
         WM_SETCURSOR                    = 0x0020,
         WM_MOUSEACTIVATE                = 0x0021,
         WM_CHILDACTIVATE                = 0x0022,
         WM_QUEUESYNC                    = 0x0023,
         WM_GETMINMAXINFO                = 0x0024,
         WM_PAINTICON                    = 0x0026,
         WM_ICONERASEBKGND               = 0x0027,
         WM_NEXTDLGCTL                   = 0x0028,
         WM_SPOOLERSTATUS                = 0x002A,
         WM_DRAWITEM                     = 0x002B,
         WM_MEASUREITEM                  = 0x002C,
         WM_DELETEITEM                   = 0x002D,
         WM_VKEYTOITEM                   = 0x002E,
         WM_CHARTOITEM                   = 0x002F,
         WM_SETFONT                      = 0x0030,
         WM_GETFONT                      = 0x0031,
         WM_SETHOTKEY                    = 0x0032,
         WM_GETHOTKEY                    = 0x0033,
         WM_QUERYDRAGICON                = 0x0037,
         WM_COMPAREITEM                  = 0x0039,
         WM_GETOBJECT                    = 0x003D,
         WM_COMPACTING                   = 0x0041,
         WM_COMMNOTIFY                   = 0x0044, /* no longer suported */
         WM_WINDOWPOSCHANGING            = 0x0046,
         WM_WINDOWPOSCHANGED             = 0x0047,
         WM_POWER                        = 0x0048,
         WM_COPYDATA                     = 0x004A,
         WM_CANCELJOURNAL                = 0x004B,
         WM_NOTIFY                       = 0x004E,
         WM_INPUTLANGCHANGEREQUEST       = 0x0050,
         WM_INPUTLANGCHANGE              = 0x0051,
         WM_TCARD                        = 0x0052,
         WM_HELP                         = 0x0053,
         WM_USERCHANGED                  = 0x0054,
         WM_NOTIFYFORMAT                 = 0x0055,
         WM_CONTEXTMENU                  = 0x007B,
         WM_STYLECHANGING                = 0x007C,
         WM_STYLECHANGED                 = 0x007D,
         WM_DISPLAYCHANGE                = 0x007E,
         WM_GETICON                      = 0x007F,
         WM_SETICON                      = 0x0080,
         WM_NCCREATE                     = 0x0081,
         WM_NCDESTROY                    = 0x0082,
         WM_NCCALCSIZE                   = 0x0083,
         WM_NCHITTEST                    = 0x0084,
         WM_NCPAINT                      = 0x0085,
         WM_NCACTIVATE                   = 0x0086,
         WM_GETDLGCODE                   = 0x0087,
         WM_NCMOUSEMOVE                  = 0x00A0,
         WM_NCLBUTTONDOWN                = 0x00A1,
         WM_NCLBUTTONUP                  = 0x00A2,
         WM_NCLBUTTONDBLCLK              = 0x00A3,
         WM_NCRBUTTONDOWN                = 0x00A4,
         WM_NCRBUTTONUP                  = 0x00A5,
         WM_NCRBUTTONDBLCLK              = 0x00A6,
         WM_NCMBUTTONDOWN                = 0x00A7,
         WM_NCMBUTTONUP                  = 0x00A8,
         WM_NCMBUTTONDBLCLK              = 0x00A9,
         WM_NCXBUTTONDOWN                = 0x00AB,
         WM_NCXBUTTONUP                  = 0x00AC,
         WM_NCXBUTTONDBLCLK              = 0x00AD,
         WM_KEYFIRST                     = 0x0100,
         WM_KEYDOWN                      = 0x0100,
         WM_KEYUP                        = 0x0101,
         WM_CHAR                         = 0x0102,
         WM_DEADCHAR                     = 0x0103,
         WM_SYSKEYDOWN                   = 0x0104,
         WM_SYSKEYUP                     = 0x0105,
         WM_SYSCHAR                      = 0x0106,
         WM_SYSDEADCHAR                  = 0x0107,
         WM_UNICHAR                      = 0x0109,
         WM_KEYLAST                      = 0x0109,
         WM_IME_STARTCOMPOSITION         = 0x010D,
         WM_IME_ENDCOMPOSITION           = 0x010E,
         WM_IME_COMPOSITION              = 0x010F,
         WM_IME_KEYLAST                  = 0x010F,
         WM_INITDIALOG                   = 0x0110,
         WM_COMMAND                      = 0x0111,
         WM_SYSCOMMAND                   = 0x0112,
         WM_TIMER                        = 0x0113,
         WM_HSCROLL                      = 0x0114,
         WM_VSCROLL                      = 0x0115,
         WM_INITMENU                     = 0x0116,
         WM_INITMENUPOPUP                = 0x0117,
         WM_MENUSELECT                   = 0x011F,
         WM_MENUCHAR                     = 0x0120,
         WM_ENTERIDLE                    = 0x0121,
         WM_MENURBUTTONUP                = 0x0122,
         WM_MENUDRAG                     = 0x0123,
         WM_MENUGETOBJECT                = 0x0124,
         WM_UNINITMENUPOPUP              = 0x0125,
         WM_MENUCOMMAND                  = 0x0126,
         WM_CHANGEUISTATE                = 0x0127,
         WM_UPDATEUISTATE                = 0x0128,
         WM_QUERYUISTATE                 = 0x0129,
      }

      public enum SystemCommand : int {
         SC_SIZE                         = 0xF000,
         SC_MOVE                         = 0xF010,
         SC_MINIMIZE                     = 0xF020,
         SC_MAXIMIZE                     = 0xF030,
         SC_NEXTWINDOW                   = 0xF040,
         SC_PREVWINDOW                   = 0xF050,
         SC_CLOSE                        = 0xF060,
         SC_VSCROLL                      = 0xF070,
         SC_HSCROLL                      = 0xF080,
         SC_MOUSEMENU                    = 0xF090,
         SC_KEYMENU                      = 0xF100,
         SC_ARRANGE                      = 0xF110,
         SC_RESTORE                      = 0xF120,
         SC_TASKLIST                     = 0xF130,
         SC_SCREENSAVE                   = 0xF140,
         SC_HOTKEY                       = 0xF150,
         SC_DEFAULT                      = 0xF160,
         SC_MONITORPOWER                 = 0xF170,
         SC_CONTEXTHELP                  = 0xF180,
         SC_SEPARATOR                    = 0xF00F,
      }
      
      public enum MousePosition : int {
         HTERROR                         = (-2),
         HTTRANSPARENT                   = (-1),
         HTNOWHERE                       = 0,
         HTCLIENT                        = 1,
         HTCAPTION                       = 2,
         HTSYSMENU                       = 3,
         HTGROWBOX                       = 4,
         HTSIZE                          = HTGROWBOX,
         HTMENU                          = 5,
         HTHSCROLL                       = 6,
         HTVSCROLL                       = 7,
         HTMINBUTTON                     = 8,
         HTMAXBUTTON                     = 9,
         HTLEFT                          = 10,
         HTRIGHT                         = 11,
         HTTOP                           = 12,
         HTTOPLEFT                       = 13,
         HTTOPRIGHT                      = 14,
         HTBOTTOM                        = 15,
         HTBOTTOMLEFT                    = 16,
         HTBOTTOMRIGHT                   = 17,
         HTBORDER                        = 18,
         HTREDUCE                        = HTMINBUTTON,
         HTZOOM                          = HTMAXBUTTON,
         HTSIZEFIRST                     = HTLEFT,
         HTSIZELAST                      = HTBOTTOMRIGHT,
         HTOBJECT                        = 19,
         HTCLOSE                         = 20,
         HTHELP                          = 21,
      }
      
      public enum ShowWindowFlags : uint {
         SW_HIDE            = 0,
         SW_SHOWNORMAL      = 1,
         SW_NORMAL          = 1,
         SW_SHOWMINIMIZED   = 2,
         SW_SHOWMAXIMIZED   = 3,
         SW_MAXIMIZE        = 3,
         SW_SHOWNOACTIVATE  = 4,
         SW_SHOW            = 5,
         SW_MINIMIZE        = 6,
         SW_SHOWMINNOACTIVE = 7,
         SW_SHOWNA          = 8,
         SW_RESTORE         = 9,
         SW_SHOWDEFAULT     = 10,
         SW_FORCEMINIMIZE   = 11,
         SW_MAX             = 11
      }

      public enum StretchMode {
         STRETCH_ANDSCANS    = 1,
         STRETCH_ORSCANS     = 2,
         STRETCH_DELETESCANS = 3,
         STRETCH_HALFTONE    = 4,
      }

      public enum RasterOperation {
         BLACKNESS   = 0x00000042, /* dest = BLACK*/
         DSTINVERT   = 0x00550009, /* dest = (NOT dest)*/
         MERGECOPY   = 0x00C000CA, /* dest = (source AND pattern)*/
         MERGEPAINT  = 0x00BB0226, /* dest = (NOT source) OR dest*/
         NOTSRCCOPY  = 0x00330008, /* dest = (NOT source)*/
         NOTSRCERASE = 0x001100A6, /* dest = (NOT src) AND (NOT dest) */
         PATCOPY     = 0x00F00021, /* dest = pattern*/
         PATINVERT   = 0x005A0049, /* dest = pattern XOR dest*/
         PATPAINT    = 0x00FB0A09, /* dest = DPSnoo*/
         SRCAND      = 0x008800C6, /* dest = source AND dest*/
         SRCCOPY     = 0x00CC0020, /* dest = source*/
         SRCERASE    = 0x00440328, /* dest = source AND (NOT dest )*/
         SRCINVERT   = 0x00660046, /* dest = source XOR dest*/
         SRCPAINT    = 0x00EE0086, /* dest = source OR dest*/
         WHITENESS   = 0x00FF0062, /* dest = WHITE*/
      };

      public enum PenStyle {
         PS_SOLID       = 0, //The pen is solid. 
         PS_DASH        = 1, //The pen is dashed. 
         PS_DOT         = 2, //The pen is dotted. 
         PS_DASHDOT     = 3, //The pen has alternating dashes and dots. 
         PS_DASHDOTDOT  = 4, //The pen has alternating dashes and double dots. 
         PS_NULL        = 5, //The pen is invisible. 
         PS_INSIDEFRAME = 6
      };

      public enum BinaryRasterOperations {
         R2_BLACK = 1,
         R2_NOTMERGEPEN = 2,
         R2_MASKNOTPEN = 3,
         R2_NOTCOPYPEN = 4,
         R2_MASKPENNOT = 5,
         R2_NOT = 6,
         R2_XORPEN = 7,
         R2_NOTMASKPEN = 8,
         R2_MASKPEN = 9,
         R2_NOTXORPEN = 10,
         R2_NOP = 11,
         R2_MERGENOTPEN = 12,
         R2_COPYPEN = 13,
         R2_MERGEPENNOT = 14,
         R2_MERGEPEN = 15,
         R2_WHITE = 16
      }

      public enum BrushStyle : uint {
         BS_SOLID         = 0,
         BS_HOLLOW        = 1,
         BS_NULL          = 1,
         BS_HATCHED       = 2,
         BS_PATTERN       = 3,
         BS_INDEXED       = 4,
         BS_DIBPATTERN    = 5,
         BS_DIBPATTERNPT  = 6,
         BS_PATTERN8X8    = 7,
         BS_DIBPATTERN8X8 = 8,
         BS_MONOPATTERN   = 9
      }

      public enum HatchStyle : long {
         HS_HORIZONTAL = 0, /* ----- */
         HS_VERTICAL   = 1, /* ||||| */
         HS_FDIAGONAL  = 2, /* \\\\\ */
         HS_BDIAGONAL  = 3, /* ///// */
         HS_CROSS      = 4, /* +++++ */
         HS_DIAGCROSS  = 5  /* xxxxx */
      }
            
      [StructLayout(LayoutKind.Sequential)]
      public struct POINT {
         public int X;
         public int Y;
      }

      [Serializable, StructLayout(LayoutKind.Sequential)]
      public struct RECT {
         public int Left;
         public int Top;
         public int Right;
         public int Bottom;
      }
      
      [StructLayout(LayoutKind.Sequential)]
      public struct WINDOWPLACEMENT {
         public int length;
         public int flags;
         public int showCmd;
         public POINT ptMinPosition;
         public POINT ptMaxPosition;
         public RECT rcNormalPosition;
         public static WINDOWPLACEMENT Default {
            get {
               WINDOWPLACEMENT result = new WINDOWPLACEMENT();
               result.length = Marshal.SizeOf(result);
               return result;
            }
         }
      }

      [StructLayout(LayoutKind.Sequential)]
      public struct LOGBRUSH {
         public BrushStyle lbStyle; //brush style
         public UInt32     lbColor; //colorref RGB(...)
         public HatchStyle lbHatch; //hatch style
      }

      [StructLayout(LayoutKind.Sequential)]
      public struct Message {
         public IntPtr hWnd;
         public IntPtr msg;
         public IntPtr wParam;
         public IntPtr lParam;
         public uint time;
         public System.Drawing.Point p;
      }

      public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

      [DllImport("kernel32.dll", SetLastError = true)]
      public static extern SafeProcessHandle OpenProcess(uint desiredAccess, bool inheritHandle, uint processId);

      [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
      public static extern bool QueryFullProcessImageName(SafeProcessHandle process, uint flags, StringBuilder path, ref uint size);

      [DllImport("kernel32.dll", SetLastError = true)]
      public static extern bool GetProcessTimes(SafeProcessHandle process, out long creationTime,
         out long exitTime, out long kernelTime, out long userTime);

      [DllImport("user32.dll")]
      public static extern bool EnumWindows(EnumWindowCallBack callback, IntPtr parameter);

      [DllImport("user32.dll", CharSet = CharSet.Unicode)]
      public static extern int GetClassName(IntPtr hwnd, StringBuilder className, int maxCount);

      [DllImport("user32.dll", CharSet = CharSet.Unicode)]
      public static extern int GetWindowTextLength(IntPtr hWnd);

      [DllImport("user32.dll", CharSet = CharSet.Unicode)]
      public static extern int GetWindowText(IntPtr hWnd, StringBuilder title, int maxCount);

      [DllImport("user32.dll")]
      public static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

      [DllImport("user32.dll")]
      public static extern IntPtr GetParent(IntPtr hWnd);

      [DllImport("user32.dll")]
      public static extern bool ShowWindow(IntPtr hWnd, ShowWindowFlags nCmdShow);

      [DllImport("user32.dll")]
      public static extern IntPtr SetActiveWindow(IntPtr hWnd);

      [DllImport("user32.dll")]
      public static extern IntPtr BringWindowToTop(IntPtr hWnd);

      [DllImport("user32.dll")]
      public static extern bool SetForegroundWindow(IntPtr hWnd);

      [DllImport("user32.dll")]
      public static extern bool IsWindow(IntPtr hWnd);

      [DllImport("user32.dll")]
      public static extern bool ShowWindowAsync(IntPtr hWnd, ShowWindowFlags nCmdShow);

      public const uint SMTO_BLOCK = 0x0001;
      public const uint SMTO_ABORTIFHUNG = 0x0002;

      [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
      public static extern IntPtr SendMessageTimeout(IntPtr hWnd, WindowMessage message,
         IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out UIntPtr result);

      [DllImport("user32.dll")]
      public static extern bool SetWindowPlacement(IntPtr hWnd, [In] ref WINDOWPLACEMENT lpwndpl);

      [DllImport("user32.dll")]
      [return: MarshalAs(UnmanagedType.Bool)]
      public static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

      [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = false)]
      public static extern IntPtr SendMessage(IntPtr hWnd, WindowMessage Msg, IntPtr wParam, IntPtr lParam);

      [DllImport("user32.dll")]
      public static extern IntPtr GetForegroundWindow();

      [DllImport("user32.dll")]
      public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

      [DllImport("user32.dll")]
      public static extern bool IsIconic(IntPtr hWnd);

      [DllImport("user32.dll")]
      public static extern bool IsZoomed(IntPtr hWnd);

      [DllImport("kernel32.dll")]
      public static extern IntPtr GetCurrentThread();

      [DllImport("kernel32.dll")]
      public static extern uint GetCurrentThreadId();

      [DllImport("user32.dll")]
      public static extern IntPtr SetFocus(IntPtr hWnd);

      [DllImport("user32.dll")]
      public static extern IntPtr GetDC(IntPtr hWnd);

      [DllImport("user32.dll")]
      public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

      [DllImport("gdi32.dll")]
      public static extern bool StretchBlt(
         IntPtr hdcDest, int nXOriginDest, int nYOriginDest, int nWidthDest, int nHeightDest,
         IntPtr hdcSrc, int nXOriginSrc, int nYOriginSrc, int nWidthSrc, int nHeightSrc,
         RasterOperation dwRop
      );

      [DllImport("gdi32.dll")]
      public static extern bool BitBlt(
         IntPtr hdc, int nXDest, int nYDest, int nWidth, int nHeight,
         IntPtr hdcSrc, int nXSrc, int nYSrc, RasterOperation dwRop
      );

      [DllImport("user32.dll")]
      public static extern IntPtr GetDesktopWindow();

      [DllImport("gdi32.dll")]
      public static extern bool Rectangle(IntPtr hDC, int nLeftRect, int nTopRect, int nRightRect, int nBottomRect);

      [DllImport("gdi32.dll")]
      public static extern IntPtr CreatePen(PenStyle Style, int Width, uint Color);

      [DllImport("gdi32.dll")]
      public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

      [DllImport("gdi32.dll")]
      public static extern bool DeleteObject(IntPtr hObject);

      [DllImport("gdi32.dll")]
      public static extern int SetROP2(IntPtr hdc, BinaryRasterOperations fnDrawMode);

      [DllImport("gdi32.dll")]
      public static extern IntPtr CreateBrushIndirect(ref LOGBRUSH lplb);

      [DllImport("gdi32.dll", SetLastError = true)]
      public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

      [DllImport("gdi32.dll")]
      public static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);

      [DllImport("gdi32.dll")]
      public static extern uint GetBoundsRect(IntPtr hDC, out RECT lprcBounds, uint flags);

      [DllImport("user32.dll")]
      public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);

      [DllImport("user32.dll")]
      public static extern int FillRect(IntPtr hDC, [In] ref RECT lprc, IntPtr hbr);

      [DllImport("user32.dll")]
      public static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);
      
      [DllImport("kernel32.dll", SetLastError=true)]
      public static extern int GetTickCount();

      [System.Security.SuppressUnmanagedCodeSecurity]
      [DllImport("User32.dll", CharSet=CharSet.Auto)]
      public static extern bool PeekMessage(out Message msg, IntPtr hWnd, uint messageFilterMin, uint messageFilterMax, uint flags);

      [DllImport("gdi32.dll")]
      public static extern bool BitBlt(IntPtr hdc, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, uint dwRop);

      [DllImport("gdi32.dll")]
      public static extern bool DeleteDC(IntPtr hdc);
   }
}
