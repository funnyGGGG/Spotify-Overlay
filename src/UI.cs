// Spotify Overlay - funny.games
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

// Gemeinsame Farben und Formen fuer alle Fenster: dunkler, moderner Stil mit runden Karten
static class Pal
{
    public static readonly Color Bg = Color.FromArgb(13, 13, 13);
    public static readonly Color Side = Color.FromArgb(8, 8, 8);
    public static readonly Color Card = Color.FromArgb(22, 22, 22);
    public static readonly Color Field = Color.FromArgb(34, 34, 34);
    public static readonly Color Border = Color.FromArgb(42, 42, 42);
    public static readonly Color Dim = Color.FromArgb(150, 150, 150);
    public static readonly Color Green = Color.FromArgb(29, 185, 84);

    static Image logo;

    // Das App-Logo (steckt als cover.png in der EXE)
    public static Image Logo()
    {
        if (logo == null)
        {
            try
            {
                using (System.IO.Stream rs = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("cover.png"))
                {
                    if (rs != null) logo = new Bitmap(rs);
                }
            }
            catch { }
        }
        return logo;
    }

    // Eigene Schrift: Bahnschrift (Windows 10), sonst Segoe UI. Wirkt wie die Schrift eines Spiele-Launchers.
    static string fam;
    public static string Family
    {
        get
        {
            if (fam == null)
            {
                fam = "Segoe UI";
                try
                {
                    foreach (FontFamily ff in FontFamily.Families)
                    {
                        if (ff.Name == "Bahnschrift SemiBold") { fam = ff.Name; break; }
                        if (ff.Name == "Bahnschrift") fam = ff.Name;
                    }
                }
                catch { }
            }
            return fam;
        }
    }

    public static GraphicsPath Round(Rectangle r, int d)
    {
        GraphicsPath gp = new GraphicsPath();
        int dd = d * 2;
        gp.AddArc(r.X, r.Y, dd, dd, 180, 90);
        gp.AddArc(r.Right - dd, r.Y, dd, dd, 270, 90);
        gp.AddArc(r.Right - dd, r.Bottom - dd, dd, dd, 0, 90);
        gp.AddArc(r.X, r.Bottom - dd, dd, dd, 90, 90);
        gp.CloseFigure();
        return gp;
    }
}

// Runder Button im dunklen Stil (mit Hover und Druck-Zustand)
class FlatBtn : Button
{
    bool hov, down;
    public bool Outline;      // Knopf mit Rand und ganz runden Enden (wie im Launcher oben rechts)
    public bool Plain;        // ohne Rahmen und Schatten, nur beim Drueberfahren hell (Fenster-Knoepfe)

    public FlatBtn(string text, Color bg, Color fg)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Text = text;
        BackColor = bg;
        ForeColor = fg;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = new Font(Pal.Family, 10f);
        Cursor = Cursors.Hand;
        TabStop = false;
        Size = new Size(130, 36);
    }

    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; down = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.Clear(Parent != null ? Parent.BackColor : Color.Black);
        Color fill = BackColor;
        if (!Enabled) fill = ControlPaint.Dark(fill, 0.3f);
        else if (down) fill = ControlPaint.Dark(fill, 0.1f);
        else if (hov) fill = ControlPaint.Light(fill, 0.25f);
        if (Plain)
        {
            if (hov || down)
                using (GraphicsPath pp0 = Pal.Round(new Rectangle(0, 0, Width - 1, Height - 1), 8))
                using (SolidBrush pb0 = new SolidBrush(ControlPaint.Light(fill, 0.5f)))
                    g.FillPath(pb0, pp0);
        }
        else
        {
            // erhabener Knopf mit Schatten an der Unterkante, der sich beim Klicken eindrueckt
            int rad = Outline ? Math.Max(9, (Height - 4) / 2) : 9;
            Rectangle face = new Rectangle(0, down ? 2 : 0, Width - 1, Height - 4);
            Rectangle shadow = new Rectangle(0, 3, Width - 1, Height - 4);
            using (GraphicsPath sp = Pal.Round(shadow, rad))
            using (SolidBrush sb = new SolidBrush(ControlPaint.Dark(fill, 0.45f)))
                g.FillPath(sb, sp);
            using (GraphicsPath gp = Pal.Round(face, rad))
            {
                using (SolidBrush fb = new SolidBrush(fill)) g.FillPath(fb, gp);
                if (Outline)
                    using (Pen pn = new Pen(hov ? Pal.Green : Color.FromArgb(70, 70, 70), 1.5f)) g.DrawPath(pn, gp);
            }
        }
        using (StringFormat sf = new StringFormat())
        using (SolidBrush t = new SolidBrush(Enabled ? ForeColor : Color.FromArgb(120, 120, 130)))
        {
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            sf.Trimming = StringTrimming.EllipsisCharacter;
            sf.FormatFlags = StringFormatFlags.NoWrap;
            g.DrawString(Text, Font, t, new RectangleF(4, (!Plain && down) ? 2 : 0, Width - 8, Plain ? Height : Height - 4), sf);
        }
    }
}

// Fortschrittsbalken (gruen -> orange)
class Bar : Control
{
    int val;

    public int Value
    {
        get { return val; }
        set { val = Math.Max(0, Math.Min(100, value)); Invalidate(); }
    }

    public Bar()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(Color.FromArgb(36, 36, 50));
        int w = (int)(Width * val / 100.0);
        if (w < 2) return;
        using (LinearGradientBrush b = new LinearGradientBrush(new Rectangle(0, 0, w, Height), Color.FromArgb(29, 185, 84), Color.FromArgb(232, 120, 40), 0f))
            g.FillRectangle(b, 0, 0, w, Height);
    }
}

// Feld, in das man ein Tastenkuerzel eintippt (jede Taste, mit oder ohne Strg/Alt/Umschalt)
class KeyBox : TextBox
{
    public KeyBox()
    {
        ReadOnly = true;
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = Color.FromArgb(40, 40, 40);
        ForeColor = Color.White;
        Cursor = Cursors.Hand;
    }

    protected override bool IsInputKey(Keys keyData) { return true; }

    // ProcessCmdKey bekommt wirklich alle Tasten, auch F10, Alt+... und die Medientasten
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Keys k = keyData & Keys.KeyCode;
        if (k == Keys.Back || k == Keys.Delete) { Text = ""; return true; }
        if (k == Keys.ControlKey || k == Keys.ShiftKey || k == Keys.Menu || k == Keys.LWin || k == Keys.RWin) return true;
        if (k == Keys.None) return true;

        string s = "";
        if ((keyData & Keys.Control) != 0) s += "Ctrl+";
        if ((keyData & Keys.Alt) != 0) s += "Alt+";
        if ((keyData & Keys.Shift) != 0) s += "Shift+";
        Text = s + k.ToString();
        return true;
    }
}

// Schalter (an/aus) mit Beschriftung
class Toggle : Control
{
    bool on;
    public event EventHandler CheckedChanged;

    public bool Checked
    {
        get { return on; }
        set
        {
            if (on == value) return;
            on = value;
            Invalidate();
            if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
        }
    }

    public Toggle()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Height = 26;
        ForeColor = Color.White;
        Font = new Font(Pal.Family, 10f);
    }

    protected override void OnClick(EventArgs e)
    {
        Checked = !on;
        base.OnClick(e);
    }

    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.Clear(Parent != null ? Parent.BackColor : Color.Black);

        int w = 36, h = 20, y = (Height - h) / 2;
        using (GraphicsPath p = new GraphicsPath())
        {
            p.AddArc(0, y, h, h, 90, 180);
            p.AddArc(w - h, y, h, h, 270, 180);
            p.CloseFigure();
            using (SolidBrush b = new SolidBrush(on ? Color.FromArgb(29, 185, 84) : Color.FromArgb(62, 62, 82)))
                g.FillPath(b, p);
        }
        g.FillEllipse(Brushes.White, on ? w - h + 3 : 3, y + 3, h - 6, h - 6);

        using (StringFormat sf = new StringFormat(StringFormatFlags.NoWrap))
        using (SolidBrush t = new SolidBrush(ForeColor))
        {
            sf.LineAlignment = StringAlignment.Center;
            sf.Trimming = StringTrimming.EllipsisCharacter;
            g.DrawString(Text, Font, t, new RectangleF(w + 12, 0, Width - w - 12, Height), sf);
        }
    }
}

// Schieberegler im selben Stil
class Slider : Control
{
    int min = 0, max = 100, val = 50;
    bool drag;
    public event EventHandler ValueChanged;

    public int Minimum { get { return min; } set { min = value; Invalidate(); } }
    public int Maximum { get { return max; } set { max = value; Invalidate(); } }
    public int Value
    {
        get { return val; }
        set
        {
            int v = Math.Max(min, Math.Min(max, value));
            if (v == val) return;
            val = v;
            Invalidate();
            if (ValueChanged != null) ValueChanged(this, EventArgs.Empty);
        }
    }

    public Slider()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Height = 24;
    }

    void FromX(int x)
    {
        double f = (x - 8) / (double)(Width - 16);
        Value = min + (int)Math.Round(f * (max - min));
    }

    protected override void OnMouseDown(MouseEventArgs e) { drag = true; FromX(e.X); base.OnMouseDown(e); }
    protected override void OnMouseMove(MouseEventArgs e) { if (drag) FromX(e.X); base.OnMouseMove(e); }
    protected override void OnMouseUp(MouseEventArgs e) { drag = false; base.OnMouseUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent != null ? Parent.BackColor : Color.Black);
        float f = (val - min) / (float)(max - min);
        float x = 8 + f * (Width - 16), cy = Height / 2f;
        using (SolidBrush t = new SolidBrush(Color.FromArgb(56, 56, 76)))
            g.FillRectangle(t, 8, cy - 2, Width - 16, 4);
        using (SolidBrush b = new SolidBrush(Color.FromArgb(29, 185, 84)))
            g.FillRectangle(b, 8, cy - 2, x - 8, 4);
        g.FillEllipse(Brushes.White, x - 8, cy - 8, 16, 16);
    }
}

// Eintrag in der Seitenleiste der Einstellungen
class NavItem : Control
{
    bool sel, hover;
    static int mdl2 = -1;     // gibt es die Symbolschrift (ab Windows 10)?

    public string Glyph = "";

    public static bool HasSymbols()
    {
        if (mdl2 < 0)
        {
            mdl2 = 0;
            try
            {
                foreach (FontFamily ff in FontFamily.Families)
                    if (ff.Name == "Segoe MDL2 Assets") { mdl2 = 1; break; }
            }
            catch { }
        }
        return mdl2 == 1;
    }

    public bool Selected { get { return sel; } set { sel = value; Invalidate(); } }

    public NavItem()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Height = 40;
        Font = new Font(Pal.Family, 10.5f);
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.Clear(Pal.Side);
        Rectangle r = new Rectangle(10, 3, Width - 21, Height - 9);
        if (sel)
        {
            // aktiver Tab: kraeftige gruene Kachel mit dunklerer Unterkante (flach, ohne Leuchten)
            using (GraphicsPath sp = Pal.Round(new Rectangle(r.X, r.Y + 3, r.Width, r.Height), 12))
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(16, 112, 52)))
                g.FillPath(sb, sp);
            using (GraphicsPath fp = Pal.Round(r, 12))
            using (SolidBrush fb = new SolidBrush(Pal.Green))
                g.FillPath(fb, fp);
        }
        else if (hover)
            using (GraphicsPath hp = Pal.Round(r, 12))
            using (SolidBrush hb = new SolidBrush(Color.FromArgb(26, 26, 26)))
                g.FillPath(hb, hp);
        bool icon = Glyph.Length > 0 && HasSymbols();
        using (StringFormat sf = new StringFormat(StringFormatFlags.NoWrap))
        using (SolidBrush t = new SolidBrush(sel ? Color.White : Color.FromArgb(150, 150, 170)))
        {
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            sf.Trimming = StringTrimming.EllipsisCharacter;
            if (icon)
            {
                using (Font gf = new Font("Segoe MDL2 Assets", 16f))
                using (SolidBrush gb2 = new SolidBrush(sel ? Color.White : Color.FromArgb(125, 125, 148)))
                    g.DrawString(Glyph, gf, gb2, new RectangleF(0, 3, Width, 28), sf);
                using (Font lf = new Font(Pal.Family, 6.75f, FontStyle.Bold))
                    g.DrawString(Text.ToUpper(), lf, t, new RectangleF(2, Height - 24, Width - 4, 14), sf);
            }
            else
                using (Font lf = new Font(Pal.Family, 8f, FontStyle.Bold))
                    g.DrawString(Text.ToUpper(), lf, t, new RectangleF(2, 0, Width - 4, Height), sf);
        }
    }
}

// Kachel fuer die Startseite: ein Schalter als grosse Flaeche mit Name und An/Aus
class TileBtn : Control
{
    public Toggle Src;
    public string Title = "";
    public string OnText = "ON";
    public string OffText = "OFF";
    bool hov;

    public TileBtn(Toggle src)
    {
        Src = src;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Cursor = Cursors.Hand;
        Size = new Size(178, 84);
        Src.CheckedChanged += delegate { Invalidate(); };
    }

    protected override void OnMouseEnter(EventArgs e) { hov = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hov = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnClick(EventArgs e)
    {
        Src.Checked = !Src.Checked;
        Invalidate();
        base.OnClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.Clear(Parent != null ? Parent.BackColor : Pal.Bg);
        bool on = Src.Checked;
        using (GraphicsPath gp = Pal.Round(new Rectangle(0, 0, Width - 1, Height - 1), 12))
        {
            using (SolidBrush b = new SolidBrush(hov ? Color.FromArgb(30, 30, 30) : Pal.Card)) g.FillPath(b, gp);
            using (Pen pn = new Pen(on ? Pal.Green : Pal.Border, on ? 2f : 1f)) g.DrawPath(pn, gp);
        }
        using (StringFormat fmt = new StringFormat())
        {
            fmt.Trimming = StringTrimming.EllipsisCharacter;
            using (Font tf = new Font(Pal.Family, 10.5f, FontStyle.Bold))
            using (SolidBrush tb = new SolidBrush(Color.White))
                g.DrawString(Title, tf, tb, new RectangleF(16, 14, Width - 32, 40), fmt);
            using (Font stf = new Font(Pal.Family, 8.5f, FontStyle.Bold))
            using (SolidBrush sb = new SolidBrush(on ? Pal.Green : Pal.Dim))
                g.DrawString(on ? OnText : OffText, stf, sb, new RectangleF(16, Height - 28, Width - 32, 18), fmt);
        }
    }
}
