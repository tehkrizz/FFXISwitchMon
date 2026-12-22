// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
// Added vacancy handling for the current magnifier source on 2026-12-21.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FFXISwitchMon {
   public partial class fMagnifier : Form {
      //====================================================================================
      // STORAGE
      //====================================================================================
      fMonitor m_parent;
      MagData  m_state;

      int      dragorginx, dragorginy,
               dragoffsetx, dragoffsety;

      bool     m_dragmode = false;
      bool     m_cancelmenu = false;
      bool     m_locksource = false;
      
      private Timer tMain;

      private IntPtr hWndTarget;
      private Graphics gMagnifier, gSource;
      BufferedGraphicsContext buffermgr;

      private Size clientborder;

      //====================================================================================
      // CONSTRUCTOR
      //====================================================================================
      public fMagnifier(fMonitor parent, MagData statedata, IntPtr InitialHwnd) {
         InitializeComponent();
         
         this.m_parent = parent;
         this.m_state = statedata;
         
         clientborder = new Size(this.Bounds.Width - this.ClientRectangle.Width, this.Bounds.Height - this.ClientRectangle.Height);

         buffermgr = new BufferedGraphicsContext();
         gMagnifier = Graphics.FromHwnd(this.Handle);

         SetSource(InitialHwnd);

         //Load in settings from the state object         
         this.TopMost = statedata.AlwaysOnTop;
         this.miAlwaysOnTop.Checked = statedata.AlwaysOnTop;
         if (statedata.Left >= 0)
            this.Left = statedata.Left;
         if (statedata.Top >= 0)
            this.Top = statedata.Top;
         if (statedata.Width >= 0)
            this.Width = statedata.Width;
         if (statedata.Height >= 0)
            this.Height = statedata.Height;

         SetBorderMode(!m_state.BorderLess);
         miPanMode.Checked = !statedata.Unlocked;

         this.dragoffsetx = 0;
         this.dragoffsety = 0;

         //Enable events
         this.Move += new EventHandler(fMagnifier_Move);
         this.Resize += new EventHandler(fMagnifier_Resize);
         this.MouseDown += new MouseEventHandler(fMagnifier_MouseDown);
         this.MouseUp += new MouseEventHandler(fMagnifier_MouseUp);
         this.MouseMove += new MouseEventHandler(fMagnifier_MouseMove);
         this.MouseWheel += new MouseEventHandler(fMagnifier_MouseWheel);
         this.DoubleClick += new EventHandler(fMagnifier_DoubleClick);
         this.Paint += new PaintEventHandler(fMagnifier_Paint);
         this.FormClosed += new FormClosedEventHandler(fMagnifier_FormClosed);
         this.FormClosing += new FormClosingEventHandler(fMagnifier_FormClosing);
         this.mOptions.Opening += new CancelEventHandler(mOptions_Opening);
         this.m_parent.OptionsUpdated += m_parent_OptionsUpdated;

         this.tMain = new Timer(this.components);
         this.tMain.Interval = m_parent.Config.GetValue<int>("maginterval", 30);
         this.tMain.Tick += new EventHandler(tMain_Tick);
         this.tMain.Enabled = false;
      }

      //====================================================================================
      // EVENTS
      //====================================================================================
      //------------------------------------------------------------------------------------
      // Application Communication
      //------------------------------------------------------------------------------------
      void m_parent_OptionsUpdated() {
         this.tMain.Interval = m_parent.Config.GetValue<int>("maginterval", 30);
      }

      //The active source window has changed, update magnifier
      void m_parent_WindowChanged(FFXIWindow window) {
         if (window != null) {
            this.SetSource(window.hwnd);
         } else if (!m_locksource) {
            // A vacant switch position has no game window to magnify.
            gSource?.Dispose();
            gSource = null;
            hWndTarget = IntPtr.Zero;
         }
      }

      //------------------------------------------------------------------------------------
      // Window Events
      //------------------------------------------------------------------------------------
      //Prevent the default form logic from drawing the background color to counter fill flicker
      protected override void OnPaintBackground(PaintEventArgs e) {}

      void fMagnifier_Paint(object sender, PaintEventArgs e) {
         DrawFrame();
      }

      void fMagnifier_Resize(object sender, EventArgs e) {
         if (this.FormBorderStyle == FormBorderStyle.None) {
            m_state.Width = this.Width + clientborder.Width;
            m_state.Height = this.Height + clientborder.Height;
         } else {
            m_state.Width = this.Width;
            m_state.Height = this.Height;
         }
      }      

      void fMagnifier_Move(object sender, EventArgs e) {
         m_state.Left = this.Left;
         m_state.Top = this.Top;
      }

      private void fMagnifier_Load(object sender, EventArgs e) {
         m_parent.WindowChanged += m_parent_WindowChanged;
         tMain.Enabled = true;
      }

      void fMagnifier_FormClosing(object sender, FormClosingEventArgs e) {
         this.m_state.Visible = false;
         this.tMain.Enabled = false;
      }

      void fMagnifier_FormClosed(object sender, FormClosedEventArgs e) {
         m_parent.WindowChanged -= m_parent_WindowChanged;
         m_parent.OptionsUpdated -= m_parent_OptionsUpdated;
         gSource?.Dispose();
         gMagnifier.Dispose();
         buffermgr.Dispose();
      }

      void tMain_Tick(object sender, EventArgs e) {
         DrawFrame();
      }

      //------------------------------------------------------------------------------------
      // Mouse Interaction 
      //------------------------------------------------------------------------------------
      protected override void WndProc(ref Message m) {
         if (!m_state.Unlocked) {
            //Prevent moving or sizing the window
            if ((m.Msg == (int)WinAPI.WindowMessage.WM_SYSCOMMAND) && (m.WParam.ToInt32() == (int)WinAPI.SystemCommand.SC_MOVE))
               return;
            if ((m.Msg == (int)WinAPI.WindowMessage.WM_SYSCOMMAND) && (m.WParam.ToInt32() == (int)WinAPI.SystemCommand.SC_SIZE))
               return;
            if ((m.Msg == (int)WinAPI.WindowMessage.WM_NCLBUTTONDOWN))
               return;
         }
         base.WndProc(ref m);
      }

      void fMagnifier_MouseDown(object sender, MouseEventArgs e) {
         if (m_state.Unlocked) {
            switch (e.Button) {
               case MouseButtons.Left:
                  dragorginx = e.X;
                  dragorginy = e.Y;
                  break;
               case MouseButtons.Right:
                  //Factor form border into movement if being displayed
                  Point offset = new Point(0, 0);
                  if (this.FormBorderStyle != FormBorderStyle.None) {
                     Rectangle roffset = this.RectangleToClient(this.Bounds);
                     offset.X = roffset.X;
                     offset.Y = roffset.Y;
                  }

                  dragorginx = e.X - offset.X;
                  dragorginy = e.Y - offset.Y;
                  break;
            }
         }
         this.m_cancelmenu = false;
         m_dragmode = true;
      }

      void fMagnifier_MouseUp(object sender, MouseEventArgs e) {
         if (m_state.Unlocked) {
            switch(e.Button) {
               case MouseButtons.Left:
                  //Capture movement differences
                  m_state.OffsetX = m_state.OffsetX + dragoffsetx;
                  m_state.OffsetY = m_state.OffsetY + dragoffsety;
                  dragoffsetx = 0;
                  dragoffsety = 0;
                  break;
            }
         }
         m_dragmode = false;
      }

      void fMagnifier_MouseMove(object sender, MouseEventArgs e) {
         if (m_dragmode && m_state.Unlocked) {
            switch(e.Button) {
               case MouseButtons.Left:
                  //Update window to reflect new panning offset and redraw
                  dragoffsetx = e.X - dragorginx;
                  dragoffsety = e.Y - dragorginy;
                  DrawFrame();
                  break;
               case MouseButtons.Right:
                  int newX = (Cursor.Position.X - dragorginx);
                  int newY = (Cursor.Position.Y - dragorginy);

                  if (newX != this.Left || newY != this.Top) {
                     this.m_cancelmenu = true;
                     this.Left = newX;
                     this.Top = newY;
                  }
                  break;
            }
         }
      }

      void fMagnifier_MouseWheel(object sender, MouseEventArgs e) {
         if (m_state.Unlocked) {
            bool direction = e.Delta > 0;
            int dents = (Math.Abs(e.Delta) / 120);
            if (direction) {
               m_state.Zoom = m_state.Zoom + dents;
            } else {
               m_state.Zoom = m_state.Zoom - dents;
               if (m_state.Zoom <= 0)
                  m_state.Zoom = 1;
            }
            DrawFrame();
         }
      }

      void fMagnifier_DoubleClick(object sender, EventArgs e) {
         if (m_state.Unlocked) {
            SetBorderMode(this.FormBorderStyle == FormBorderStyle.None);
         }
      }

      //------------------------------------------------------------------------------------
      // Context Menu Events
      //------------------------------------------------------------------------------------
      private void miAlwaysOnTop_Click(object sender, EventArgs e) {
         if (sender is ToolStripMenuItem) {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            this.TopMost = menu.Checked;
            this.m_state.AlwaysOnTop = menu.Checked;
         }
      }

      private void miKillMag_Click(object sender, EventArgs e) {
         if (MessageBox.Show("This action will permanently remove the state information for this magnification window.\n\n Do you really wish to do this?", "Confirm Action", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes) {
            m_state.KillWindow();
         }
      }

      private void miLockSource_Click(object sender, EventArgs e) {
         if (sender is ToolStripMenuItem) {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            this.m_locksource = menu.Checked;
            
            if (!menu.Checked) {
               //Since the source locking was removed snap back to the current window
               if (m_parent.CurrentWindow != null) {
                  this.SetSource(m_parent.CurrentWindow.hwnd);
               }
            }
         }
      }

      private void miPanMode_Click(object sender, EventArgs e) {
         if (sender is ToolStripMenuItem) {
            ToolStripMenuItem menu = (ToolStripMenuItem)sender;
            this.m_state.Unlocked = !menu.Checked;
         }
      }

      private void miCloseMag_Click(object sender, EventArgs e) {
         this.Close();
      }

      //Suppress the context menu if the magnifier was moved
      void mOptions_Opening(object sender, CancelEventArgs e) {
         if (this.m_cancelmenu) {
            e.Cancel = true;
            this.m_cancelmenu = false;
         }
      }

      //====================================================================================
      // BEHAVIOR
      //====================================================================================
      private void SetBorderMode(bool border) {
         this.m_state.BorderLess = !border;
         if (border) {
            this.FormBorderStyle = FormBorderStyle.SizableToolWindow;
            m_state.Width = this.Width;
            m_state.Height = this.Height;
         } else {
            this.FormBorderStyle = FormBorderStyle.None;
            m_state.Width = this.Width + clientborder.Width;
            m_state.Height = this.Height + clientborder.Height;
         }
      }

      /// <summary>
      /// Main Rendering Loop
      /// </summary>
      private void DrawFrame() {
         if (!this.IsDisposed) {
            try {
               Rectangle client = this.RectangleToScreen(this.ClientRectangle);
               int scalex = ((client.Width * m_state.Zoom) / 100);
               int scaley = ((client.Height * m_state.Zoom) / 100);
               
               //Create a buffer to draw on in the background to supress as much flickering as possible
               using BufferedGraphics buffer = buffermgr.Allocate(this.gMagnifier, this.ClientRectangle);
               //Paint a background
               buffer.Graphics.FillRectangle(Brushes.SlateGray, this.ClientRectangle);

               //Attempt to capture the screen from the source and scale it appropriatly into the buffer
               try {
                  if (this.gSource != null) {
                     IntPtr destination = buffer.Graphics.GetHdc();
                     try {
                        IntPtr source = gSource.GetHdc();
                        try {
                           WinAPI.StretchBlt(destination, 0, 0, client.Width, client.Height, source,
                              m_state.OffsetX + dragoffsetx, m_state.OffsetY + dragoffsety,
                              scalex, scaley, WinAPI.RasterOperation.SRCCOPY);
                        } finally {
                           gSource.ReleaseHdc(source);
                        }
                     } finally {
                        buffer.Graphics.ReleaseHdc(destination);
                     }

                     if (this.m_dragmode) {
                        Rectangle band = new Rectangle(m_state.OffsetX + dragoffsetx, m_state.OffsetY + dragoffsety, scalex, scaley);
                        gSource.DrawRectangle(Pens.Blue, band);
                     }
                  }
               } catch(ArgumentException ex) {
                  gSource?.Dispose();
                  gSource = null;
                  hWndTarget = IntPtr.Zero;
                  SetSource(WinAPI.GetDesktopWindow());
                  System.Diagnostics.Trace.WriteLine("DrawFrame: ArgumentException during capture, assuming source was removed. (" + ex.Message + ")");
               } catch(Exception ex) {
                  System.Diagnostics.Trace.WriteLine("DrawFrame: Unknown Exception occurred during capture: " + ex.Message);
               }

               //Flip the buffer to the magnifier window
               buffer.Render(this.gMagnifier);
            } catch (Exception ex) {
               System.Diagnostics.Trace.WriteLine("DrawFrame: " + ex.Message);
            }
         }
      }

      /// <summary>
      /// Attaches the magnifier to a new window
      /// </summary>
      /// <param name="hWnd">Window Handle</param>
      public void SetSource(IntPtr hWnd) {
         if (!m_locksource) {
            IntPtr target = hWnd != IntPtr.Zero ? hWnd : WinAPI.GetDesktopWindow();
            if (gSource != null && hWndTarget == target)
               return;

            Graphics source = Graphics.FromHwnd(target);
            gSource?.Dispose();
            gSource = source;
            hWndTarget = target;
         }
      }
   }
}
