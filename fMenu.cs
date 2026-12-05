// Modified from Xabis' FFXISwitchMon, SourceForge revision 84, on 2026-12-04.
// Embedded the menu confirmation sound on 2026-12-15.
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Media;

namespace FFXISwitchMon {
   public partial class fMenu : Form {
      private Graphics gMenu;
      BufferedGraphicsContext buffermgr;
      Joy.Joystick m_joy;
      fMonitor m_parent;
      private readonly Stream menuSoundStream;
      private readonly SoundPlayer m_player;

      int offsetangle = 270; //default selector to first item (which is rotated -90)

      Pen   ui_penBase;
      Pen   ui_penSelector;
      Pen   ui_penSelectorCircle;

      Brush ui_backgroundColor;
      Brush ui_textColor;
      
      Font  ui_font;      
      int   ui_itemcount;
      int   ui_itemchunksize;
      int   ui_centerX;
      int   ui_centerY;
      int   ui_iconsize;
      int   ui_joysensitivity = 5000;

      int   ui_animation_step;
      int   ui_next_think;
      int   ui_last_selected;
      int   ui_cur_selected;

      int   dragorginx = 0;
      int   dragorginy = 0;
      bool  m_dragmode = false;

      const double RADTODEG = 180 / Math.PI;
      const double DEGTORAD = Math.PI / 180;

      Image[] imagelist;

      private class MenuItem {
         private int           m_iconindex;
         private string        m_menutext;
         private ActionCommand m_action;
         
         public MenuItem(int IconIndex, string MenuText, ActionCommand Command) {
            m_iconindex = IconIndex;
            m_menutext = MenuText;
            m_action = Command;
         }
         public int IconIndex {
            get { return m_iconindex; }
            set { m_iconindex = value; }
         }
         public string MenuText {
            get { return m_menutext; }
            set { m_menutext = value; }
         }
         public ActionCommand Command {
            get { return m_action; }
            set { m_action = value; }
         }
      }
      
      private MenuItem[] menuitems = new MenuItem[] {
         new MenuItem(0, "Next"                , ActionCommand.ActivateNext),
         new MenuItem(1, "Previous"            , ActionCommand.ActivatePrev),
         new MenuItem(2, "Zoom"                , ActionCommand.ToggleZoom),
         new MenuItem(3, "%magstate%\n%curset%", ActionCommand.ToggleMagnifiers),
         new MenuItem(4, "Next:\n%nextset%"    , ActionCommand.CycleSets),
      };

      public fMenu(fMonitor parent, Joy.Joystick joystick) {
         InitializeComponent();

         m_parent = parent;
         m_joy = joystick;

         //Precache the icon images into the image list array.
         //  This may seem goofy, but it is important: Accessing the objects via a collection many times
         //  a second will shoot cpu usage up to 100%. Accessing from a flat array uses minimal cpu.
         //  This will also support "custom" images in the future as the current icon set is embedded.
         imagelist = new Image[liIcons.Images.Count];
         for (int i = 0; i < liIcons.Images.Count; i++) {
            imagelist[i] = liIcons.Images[i];
         }


         Options menulayout = m_parent.Config.OpenSubKey("menu");

         string menuorderin = menulayout.GetValue<string>("order");
         if (menuorderin != null && menuorderin != "") {
            //cache the menu text from registry
            Dictionary<ActionCommand, string> menu_textlist = new Dictionary<ActionCommand, string>();
            foreach(string item in Enum.GetNames(typeof(ActionCommand))) {
               ActionCommand value = (ActionCommand)Enum.Parse(typeof(ActionCommand), item);
               if (value != ActionCommand.OpenMenu) {
                  try {
                     menu_textlist[value] = menulayout.GetValue<string>("action:" + item, Program.DefaultMenuTitles[value]);
                  } catch {}
               }
            }

            string[] chunks = menuorderin.Split('|');
            menuitems = new MenuItem[chunks.Length];
            for (int chunkpos = 0; chunkpos < chunks.Length; chunkpos++) {
               try {
                  int cmdvalue = int.Parse(chunks[chunkpos]);
                  ActionCommand cmd = (ActionCommand)cmdvalue;
                  menuitems[chunkpos] = new MenuItem((int)cmd, menu_textlist[cmd], cmd);
               } catch {}
            }
         }


         //Gather information about the application state
         bool   isMagOpen = m_parent.MagManager.AnyOpen();
         string setCurrent = m_parent.MagManager.ActiveSet.Name;
         string setNext = "(none)";
         MagSet nextset = m_parent.MagManager.FindNextSet();
         if (nextset != null)
            setNext = nextset.Name;
         
         //Replace string tokens in the menu text, if any.
         for(int i = 0; i < menuitems.GetUpperBound(0) + 1; i++) {
            menuitems[i].MenuText = Regex.Replace(menuitems[i].MenuText, "%magstate%", isMagOpen ? "Hide" : "Show");
            menuitems[i].MenuText = Regex.Replace(menuitems[i].MenuText, "%curset%", setCurrent);
            menuitems[i].MenuText = Regex.Replace(menuitems[i].MenuText, "%nextset%", setNext);
         }

         this.Top = m_parent.Config.GetValue<int>("menutop", 0);
         this.Left = m_parent.Config.GetValue<int>("menuleft", 0);


         //Set window opacity
         try {
            double opacity = ((double)m_parent.Config.GetValue<int>("menuopacity", 80) / 100);
            if (opacity < 0.1)
               opacity = 0.1;
            if (opacity > 1)
               opacity = 1;
            this.Opacity = opacity;
         } catch {
            this.Opacity = 0.8;
         }

         //Set sensitivity level
         ui_joysensitivity = m_parent.Config.GetValue<int>("menusensitivity", 5000);
         if (ui_joysensitivity < 1)
            ui_joysensitivity = 1;
         if (ui_joysensitivity > 30000)
            ui_joysensitivity = 30000;
            
         tDraw.Interval = m_parent.Config.GetValue<int>("menudrawrate", 10);

         //UI Colors
         ui_font = new Font("Arial", 12, FontStyle.Bold);
         ui_backgroundColor = new SolidBrush(Color.FromArgb(m_parent.Config.GetValue<int>("menucolorbg", Color.SlateGray.ToArgb())));
         this.BackColor = Color.FromArgb(m_parent.Config.GetValue<int>("menucolorbg", Color.SlateGray.ToArgb()));
         ui_textColor = new SolidBrush(Color.FromArgb(m_parent.Config.GetValue<int>("menucolortext", Color.Black.ToArgb())));
         ui_penBase = new Pen(Color.FromArgb(m_parent.Config.GetValue<int>("menucolorbase", Color.White.ToArgb())));
         ui_penSelector = new Pen(Color.FromArgb(m_parent.Config.GetValue<int>("menucolorselector", Color.White.ToArgb())), 2);
         ui_penSelectorCircle = new Pen(Color.FromArgb(m_parent.Config.GetValue<int>("menucolorbase", Color.White.ToArgb())), 8);

         //UI Cached calculations
         ui_iconsize = liIcons.ImageSize.Width > liIcons.ImageSize.Height ? liIcons.ImageSize.Width : liIcons.ImageSize.Height;
         ui_itemcount = (menuitems.GetUpperBound(0) + 1);
         ui_itemchunksize = 360 / ui_itemcount;
         ui_centerX = this.ClientRectangle.Width / 2;
         ui_centerY = this.ClientRectangle.Height / 2;

         ui_animation_step = 0;
         ui_next_think = 0;
         ui_last_selected = -1;
         ui_cur_selected = -1;

         //Create buffer to draw on
         buffermgr = new BufferedGraphicsContext();
         gMenu = Graphics.FromHwnd(this.Handle);

         if (m_parent.Config.GetValue<int>("menusound", 1) > 0) {
            menuSoundStream = typeof(fMenu).Assembly.GetManifestResourceStream("FFXISwitchMon.MenuFeedback.wav");
            if (menuSoundStream != null)
               m_player = new SoundPlayer(menuSoundStream);
         }
         
         this.Resize += new EventHandler(fMenu_Resize);
         this.FormClosing += new FormClosingEventHandler(fMenu_FormClosing);
         this.FormClosed += new FormClosedEventHandler(fMenu_FormClosed);
         this.MouseDown += new MouseEventHandler(fMenu_MouseDown);
         this.MouseUp += new MouseEventHandler(fMenu_MouseUp);
         this.MouseMove += new MouseEventHandler(fMenu_MouseMove);
         m_joy.ButtonPressUp += new Joy.ButtonPressCallback(m_joy_ButtonPressUp);
         m_joy.Disconnected += Close;
      }

      void fMenu_FormClosing(object sender, FormClosingEventArgs e) {
         //Save menu window options to the config
         m_parent.Config["menutop"] = this.Top;
         m_parent.Config["menuleft"] = this.Left;
      }

      void fMenu_MouseMove(object sender, MouseEventArgs e) {
         if (m_dragmode) {
            int newX = (Cursor.Position.X - dragorginx);
            int newY = (Cursor.Position.Y - dragorginy);

            if (newX != this.Left || newY != this.Top) {
               this.Left = newX;
               this.Top = newY;
            }
         }
      }

      void fMenu_MouseUp(object sender, MouseEventArgs e) {
         m_dragmode = false;
      }

      void fMenu_MouseDown(object sender, MouseEventArgs e) {
         //Factor form border into movement if being displayed
         Point offset = new Point(0, 0);
         if (this.FormBorderStyle != FormBorderStyle.None) {
            Rectangle roffset = this.RectangleToClient(this.Bounds);
            offset.X = roffset.X;
            offset.Y = roffset.Y;
         }

         dragorginx = e.X - offset.X;
         dragorginy = e.Y - offset.Y;

         m_dragmode = true;
      }

      void fMenu_FormClosed(object sender, FormClosedEventArgs e) {
         m_joy.ButtonPressUp -= new Joy.ButtonPressCallback(m_joy_ButtonPressUp);
         m_joy.Disconnected -= Close;
         m_player?.Dispose();
         menuSoundStream?.Dispose();
         ui_font.Dispose();
         ui_backgroundColor.Dispose();
         ui_textColor.Dispose();
         ui_penBase.Dispose();
         ui_penSelector.Dispose();
         ui_penSelectorCircle.Dispose();
         gMenu.Dispose();
         buffermgr.Dispose();
      }

      void m_joy_ButtonPressUp(Joy.Joystick Joystick, int ID) {
         if (m_parent.BindList.ContainsKey(ID)) {
            if (m_parent.BindList[ID] == ActionCommand.OpenMenu) {
               if (ui_cur_selected >= 0) {
                  m_parent.ExecuteCommand(menuitems[ui_cur_selected].Command);
                  try {
                     m_player?.Play();
                  } catch {}
               }
               this.Close();
            }
         }
      }

      void fMenu_Resize(object sender, EventArgs e) {
         ui_centerX = this.ClientRectangle.Width / 2;
         ui_centerY = this.ClientRectangle.Height / 2;
      }

      protected override void OnPaint(PaintEventArgs e) {
         DrawFrame();
      }

      /* MATH FUN:
       * 
       * Conversions:
       * ------------
       * degree  = radians * (180 / PI)
       * radians = degree * (PI / 180)
       * 
       * X-Axis Clockwise Rotation:
       * --------------------------
       * x = Math.cos(angle) * radius + xcenter;
       * y = Math.sin(angle) * radius + ycenter;
       * > reverse cos/sin for counter-clockwise
       * 
       * Angle Discovery:
       * ----------------
       * tan = opposite / adjacent (lengths)
       * rad = atan(tan)
       * deg = rad * (180 / PI)
       * 
       * Rotating around a reference point:
       * ----------------------------------
       * x, y       = current location
       * xRel, yRel = center of rotation
       * sin, cos   = math.sin(angle), math.cos(angle)
       * 
       * newx = x * cos - y * sin - xRel * cos + yRel * sin + xRel
       * newy = x * sin + y * cos - xRel * sin - yRel * cos + yRel
       * 
       * Moving objects in a specified direction:
       * ----------------------------------------
       * dx,dy = number of units to move object.
       * x += (dx * Math.Cos(rad));
       * y += (dy * Math.Sin(rad));
       *
       */

      private void DrawFrame() {
         if (!this.IsDisposed) {
            //Wee! Vector Graphics!
            try {
               //Create a buffer to draw on in the background to supress as much flickering as possible
               using BufferedGraphics buffer = buffermgr.Allocate(this.gMenu, this.ClientRectangle);
               buffer.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

               //Paint the background
               buffer.Graphics.FillRectangle(ui_backgroundColor, this.ClientRectangle);
               try {
                  //Grab the system time for use in the menu animations
                  int tick = WinAPI.GetTickCount();
                  double sin = 0;
                  double cos = 0;
               
                  //Convert the joystick axis to an angle
                  int jx = 32767 - m_joy.X;
                  int jy = 32767 - m_joy.Y;

                  //Calculate how far the analog joystick has been pushed away from the center.                  
                  int pushlength = (int)Math.Sqrt(Math.Pow(Math.Abs((double)jx), 2) + Math.Pow(Math.Abs((double)jy), 2));

                  //Only calculate joystick angle if it has been pushed out a bit. This prevents some goofy behavior with the menu.
                  int selchunk = -1;
                  if (pushlength > ui_joysensitivity) {
                     //Compute line angle and adjust for quadrant and slope
                     if (jx >= 0 && jy >= 0) { //Top Left
                        offsetangle = (int)(180 + Math.Atan(Math.Abs((double)jy / (double)jx)) * RADTODEG);
                     } else if (jx < 0 && jy >= 0) { //Top Right
                        offsetangle = (int)(270 + Math.Atan(Math.Abs((double)jx / (double)jy)) * RADTODEG);
                     } else if (jx < 0 && jy < 0) { //Bottom Right
                        offsetangle = (int)(Math.Atan(Math.Abs((double)jy / (double)jx)) * RADTODEG);
                     } else if (jx >= 0 && jy < 0) { //Bottom Left
                        offsetangle = (int)(90 + Math.Atan(Math.Abs((double)jx / (double)jy)) * RADTODEG);
                     }

                     //Normalize the offsetangle and calculate the currently selected item
                     int normalizedangle = offsetangle + 90 + (ui_itemchunksize / 2); //Align with icon rotation and shift selection to properly fall within area boundaries
                     if (normalizedangle >= 360)
                        normalizedangle -= 360;
                     selchunk = normalizedangle / ui_itemchunksize;
                  }

                  //Draw UI Circle Object
                  buffer.Graphics.DrawEllipse(ui_penSelectorCircle, (float)(ui_centerX - 47), (float)(ui_centerY - 47), 94, 94);

                  //Only draw the menu text and selector if the push sensitivity has been reached
                  if (selchunk >= 0) {
                     //Draw UI Help Text
                     string helptext = menuitems[selchunk].MenuText;
                     SizeF sz = buffer.Graphics.MeasureString(helptext, ui_font, new SizeF(85, 85));
                     buffer.Graphics.DrawString(helptext, ui_font, ui_textColor, new RectangleF((float)ui_centerX - (sz.Width / 2), (float)ui_centerY - (sz.Height / 2), 85, 85));

                     //Draw UI Selector
                     // The selector arrow is plotted at a fixed location on grid space assuming angle 0.
                     // Then the points are rotated around a reference point (center of dialog) based on the joystick angle.
                     Point p1 = new Point();
                     Point p2 = new Point();
                     int oldx, oldy;
                     sin = Math.Sin(offsetangle * DEGTORAD);
                     cos = Math.Cos(offsetangle * DEGTORAD);

                     oldx = (ui_centerX + 57);
                     oldy = (ui_centerY);
                     p1.X = (int)(oldx * cos - oldy * sin - ui_centerX * cos + ui_centerY * sin + ui_centerX);
                     p1.Y = (int)(oldx * sin + oldy * cos - ui_centerX * sin - ui_centerY * cos + ui_centerY);

                     oldx = (ui_centerX + 52);
                     oldy = (ui_centerY - 10);
                     p2.X = (int)(oldx * cos - oldy * sin - ui_centerX * cos + ui_centerY * sin + ui_centerX);
                     p2.Y = (int)(oldx * sin + oldy * cos - ui_centerX * sin - ui_centerY * cos + ui_centerY);
                     
                     buffer.Graphics.DrawLine(ui_penSelector, p1, p2);

                     oldx = (ui_centerX + 57);
                     oldy = (ui_centerY);
                     p1.X = (int)(oldx * cos - oldy * sin - ui_centerX * cos + ui_centerY * sin + ui_centerX);
                     p1.Y = (int)(oldx * sin + oldy * cos - ui_centerX * sin - ui_centerY * cos + ui_centerY);

                     oldx = (ui_centerX + 52);
                     oldy = (ui_centerY + 10);
                     p2.X = (int)(oldx * cos - oldy * sin - ui_centerX * cos + ui_centerY * sin + ui_centerX);
                     p2.Y = (int)(oldx * sin + oldy * cos - ui_centerX * sin - ui_centerY * cos + ui_centerY);

                     buffer.Graphics.DrawLine(ui_penSelector, p1, p2);
                  }                     

                  //Reset the animation loop if a new menu item is selected
                  if (ui_cur_selected != selchunk) {
                     ui_next_think = 0;
                     ui_animation_step = 0;
                     ui_last_selected = ui_cur_selected;
                     ui_cur_selected = selchunk;
                  }
                  //Increase the animation step
                  if (tick >= ui_next_think && ui_animation_step < 20) {
                     ui_animation_step += 4;
                     ui_next_think = tick + 1;
                  }

                  //Draw UI Icons
                  for (int i = 0; i < ui_itemcount; i++) {
                     //Calculate the base angle to place the icon
                     int baseangle = (ui_itemchunksize * i) - 90; //Hardcoded -90 starts the first icon at top
                     if (baseangle >= 360)
                        baseangle -= 360;
                     sin = Math.Sin(baseangle * DEGTORAD);
                     cos = Math.Cos(baseangle * DEGTORAD);

                     //Calculate the coodinates of the menu icon
                     int x = (int)(cos * 90 + (this.Width / 2 - (ui_iconsize / 2)));
                     int y = (int)(sin * 90 + (this.Height / 2 - (ui_iconsize / 2)));

                     //Animate the last selected icon
                     if (ui_last_selected == i) {
                        x += (int)(Math.Abs(20 - ui_animation_step) * cos);
                        y += (int)(Math.Abs(20 - ui_animation_step) * sin);
                     }
                     //Animate the current selected icon
                     if (ui_cur_selected == i) {
                        x += (int)((double)ui_animation_step * cos);
                        y += (int)((double)ui_animation_step * sin);
                     }

                     //Render the icon to the buffer
                     buffer.Graphics.DrawImageUnscaled(imagelist[menuitems[i].IconIndex], x, y);
                  }
#if DEBUG
               } catch (Exception ex) {
                  System.Diagnostics.Trace.WriteLine("Menu DrawFrame: Exception thrown during render phase: " + ex.Message);
               }
#else
               } catch {}               
#endif

               //Flip the buffer to the magnifier window
               buffer.Render(this.gMenu);
#if DEBUG
            } catch (Exception ex) {
               System.Diagnostics.Trace.WriteLine("Menu DrawFrame: " + ex.Message);
            }
#else
            } catch {}               
#endif
         }         
      }

      private void tDraw_Tick(object sender, EventArgs e) {
         DrawFrame();
      }

      private void fMenu_Load(object sender, EventArgs e) {
         tDraw.Enabled = true;
      }
   }
}
