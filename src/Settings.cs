// Spotify Overlay - funny.games
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

// Einstellungen: Seitenleiste mit fuenf Bereichen. Aenderungen wirken sofort zur Vorschau,
// gespeichert wird erst mit "Speichern".
class SettingsForm : Form
{
    static readonly Color BG = Pal.Bg;
    static readonly Color SIDE = Pal.Side;
    static readonly Color FIELD = Pal.Field;
    static readonly Color CARD = Pal.Card;
    static readonly Color DIM = Pal.Dim;
    static readonly Color GREEN = Pal.Green;
    static readonly string[] NavKeys = { "tab_general", "tab_controls", "tab_connections", "tab_streamer", "tab_safe", "tab_profiles", "tab_design", "tab_updates", "tab_news", "tab_help", "tab_home" };
    static readonly string[] HkText = { "hk_volup", "hk_voldown", "hk_next", "hk_prev", "hk_play", "hk_toggle", "hk_click", "hk_lyrics" };
    const int HK = 8;

    Overlay ov;
    bool loading = true, dirty = false;
    int curTab = 0;
    TextBox tSearch;
    Label lSearch;
    Panel pageSearch;
    bool searchBusy = false;
    List<Control> movedC = new List<Control>();
    List<Control> movedP = new List<Control>();
    List<Point> movedL = new List<Point>();
    List<int> movedH = new List<int>();
    List<Control> searchTemp = new List<Control>();
    FlatBtn bReset;
    FlatBtn bTopGit, bTopDisc, bTopDon, bTopTour;
    Label hHome;
    Panel heroPanel;
    PictureBox heroPic;
    FlatBtn bHeroToggle;
    List<TileBtn> tiles = new List<TileBtn>();
    System.Windows.Forms.Timer heroTimer;

    [DllImport("user32.dll")]
    static extern bool ReleaseCapture();
    [DllImport("user32.dll")]
    static extern IntPtr SendMessage(IntPtr h, int msg, IntPtr w, IntPtr l);
    [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
    static extern IntPtr SendMessageText(IntPtr h, int msg, IntPtr w, string l);

    // Fenster an der Kopfleiste ziehen
    void DragWindow(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);   // WM_NCLBUTTONDOWN, HTCAPTION
    }

    // Grauer Hinweistext im leeren Suchfeld
    void SetCue()
    {
        try { SendMessageText(tSearch.Handle, 0x1501, (IntPtr)1, lSearch.Text); }
        catch { }
    }
    Panel newsList;
    Label lNewsHead;
    Label hSafe, lSafeInfo, gSafe, lBlock, lSafeHint, hNews, lPend, lNewsVer, lNewsDisc;
    Toggle tSafe, tSkip;
    TextBox tBlock;
    ComboBox cbNews;
    RichTextBox rtbNews;
    FlatBtn bPend, bPendLater, bNewsDonate;
    string newsSince = "";
    bool hasSince = false;
    const int TABS = 11;
    const int HOME = 10;   // Startseite: steht in der Leiste ganz oben, ist aber die letzte Seite in der Liste
    static readonly int[] NavOrder = new int[] { 10, 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
    // Symbole der Tabs (Segoe MDL2 Assets): Allgemein, Steuerung, Verbindungen, Streamer, Stream-sicher, Profile, Aussehen, Updates, Was ist neu, Hilfe
    static readonly string[] NavGlyphs = new string[] { "\uE713", "\uE765", "\uE774", "\uE714", "\uE72E", "\uE7FC", "\uE790", "\uE895", "\uE946", "\uE897", "\uE80F" };
    NavItem[] nav = new NavItem[TABS];
    Panel[] pages = new Panel[TABS];
    Label lSideVer, lSaved;
    FlatBtn bSave, bClose;
    System.Windows.Forms.Timer savedTimer;

    // Stand beim Oeffnen (zum Zuruecksetzen)
    string snapLang, snapSpId;
    int snapOpacity, snapScale;
    bool snapPopup, snapVolume, snapDiscord, snapCover, snapUpdate, snapFollow, snapStrFile, snapStrWeb, snapDodge, snapWaves, snapBgOff, snapToast, snapCap, snapPP, snapShuf, snapSafe, snapSkip;
    int snapBgA;
    string snapBlock;
    string snapStrFmt, snapProfiles;
    int snapVolStep;
    string[] snapHk = new string[HK];

    // Allgemein
    Label hGeneral, gLook, gBehavior, lLang, lOpacity, lOpVal, lOpHint, lSize, lSizeVal;
    ComboBox cbLang;
    Slider slOpacity, slSize;
    FlatBtn bResetPos;
    Toggle tPopup, tVolume, tAuto, tFollow, tDodge, tWaves, tBgOff;
    // Steuerung
    Label hControls, lHint, lVolStep, lVolStepVal;
    Slider slVolStep;
    Label[] hkLabels = new Label[HK];
    KeyBox[] hkBoxes = new KeyBox[HK];
    // Verbindungen
    Label hConn, gDiscord, lStatus, gSpotify, lSpId, lSpHint, lDcHelp, gCap, lCapHint;
    Toggle tCap;
    FlatBtn bVolTest;
    Label lVolTest;
    FlatBtn bDcRetry;
    Toggle tDiscord, tCover;
    TextBox tSpId;
    FlatBtn bCopy;
    // Streamer
    Label hStr, lStrInfo, gStrFile, lStrFmt, lStrPath, gStrWeb, lStrUrl, lStrHint;
    Toggle tStrFile, tStrWeb;
    TextBox tStrFmt;
    FlatBtn bStrFolder, bStrCopy;
    // Design
    Label hDes, lDesInfo, gDesToast, lToastHint, gDesTrans, lBgA, lBgAVal, lPPHint;
    Toggle tToast, tPP, tShuf;
    Label gDesBtn, lShufHint;
    Slider slBgA;
    // Spiele-Profile
    Label hProf, lProfInfo, lProfApp, gProfEdit, lProfSize, lProfSizeVal, lProfOp, lProfOpVal, lProfPos;
    ListBox lbProf;
    ComboBox cbProfApp;
    FlatBtn bProfAdd, bProfDel, bProfPos, bProfPosClear;
    Slider slProfSize, slProfOp;
    Toggle tProfPopup, tProfClick, tProfVol;
    bool profLoading = false;
    // Updates
    Label hUpd, lVersion, lRepo, lResult, gRoll, lRollInfo, gShareCode, lShareInfo;
    FlatBtn bRollLoad, bShareCode;
    Toggle tUpdate;
    FlatBtn bCheck;
    // Hilfe und Kontakt
    Label hHelp, lCardTitle, lCardText, lGuide;
    Panel card;
    RichTextBox rtb;
    FlatBtn bDiscord, bGitHub, bIssue, bTour, bDonate;

    public SettingsForm(Overlay overlay)
    {
        ov = overlay;
        FormBorderStyle = FormBorderStyle.None;   // eigene Fensterleiste wie bei Spiele-Launchern
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1060, 674);
        BackColor = BG;
        ForeColor = Color.White;
        Font = new Font(Pal.Family, 10f);
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        BuildSidebar();
        for (int i = 0; i < TABS; i++)
        {
            Panel p = new Panel();
            p.Location = new Point(100, 64);
            p.Size = new Size(630, 546);
            p.BackColor = BG;
            p.Visible = false;
            Controls.Add(p);
            pages[i] = p;
            p.Paint += PagePaint;
        }
        pageSearch = new Panel();
        pageSearch.Location = new Point(100, 64);
        pageSearch.Size = new Size(630, 546);
        pageSearch.BackColor = BG;
        pageSearch.AutoScroll = true;
        pageSearch.Visible = false;
        Controls.Add(pageSearch);
        BuildBottomBar();
        BuildGeneral(pages[0]);
        BuildControls(pages[1]);
        BuildConnections(pages[2]);
        BuildStreamer(pages[3]);
        BuildSafe(pages[4]);
        BuildProfiles(pages[5]);
        BuildDesign(pages[6]);
        BuildUpdates(pages[7]);
        BuildNews(pages[8]);
        BuildHelp(pages[9]);
        BuildHome(pages[HOME]);
        CollapseHints();
        for (int k = 0; k < TABS; k++) StyleCards(pages[k]);
        BuildNewsPanel();

        LoadValues();
        TakeSnapshot();
        Texts();
        ShowTab(HOME);
        loading = false;
        WireEvents();

        savedTimer = new System.Windows.Forms.Timer();
        savedTimer.Interval = 2200;
        savedTimer.Tick += delegate { savedTimer.Stop(); lSaved.Text = ""; };

        System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
        t.Interval = 1000;
        t.Tick += delegate { lStatus.Text = Lang.T("dc_status", DiscordRpc.Status); };
        t.Start();
        Disposed += delegate { t.Stop(); t.Dispose(); savedTimer.Dispose(); };
    }

    // ---------- Bausteine ----------
    Label Lbl(Control p, int x, int y, int w, int h, float size, Color c, FontStyle st, Color back)
    {
        Label l = new Label();
        l.Location = new Point(x, y);
        l.Size = new Size(w, h);
        l.BackColor = back;
        l.UseMnemonic = false;   // "&" in "Hilfe & Kontakt" nicht als Tastenkuerzel behandeln
        l.ForeColor = c;
        l.Font = new Font(Pal.Family, size, st);
        p.Controls.Add(l);
        return l;
    }

    Label Lbl(Control p, int x, int y, int w, int h, float size, Color c, FontStyle st)
    {
        return Lbl(p, x, y, w, h, size, c, st, BG);
    }

    Label Head(Panel p)
    {
        return Lbl(p, 36, 20, 560, 42, 21f, Color.White, FontStyle.Bold);
    }

    Label Group(Panel p, int y)
    {
        Label l = Lbl(p, 36, y, 560, 22, 9f, DIM, FontStyle.Bold);
        l.Tag = "grp";   // um jede Gruppe wird ein feiner Rahmen gezeichnet (siehe PagePaint)
        return l;
    }

    // Weniger Text: Die langen grauen Erklaerungen in den Karten verschwinden, die Elemente darunter ruecken auf.
    // Der Text erscheint als Hinweis, wenn man mit der Maus auf das Element darueber faehrt.
    void CollapseHints()
    {
        ToolTip tt = new ToolTip();
        tt.InitialDelay = 250;
        tt.AutoPopDelay = 15000;
        Label[] hints = new Label[] { lPPHint, lShufHint, lToastHint, lSafeHint, lRollInfo };
        foreach (Label h in hints)
        {
            if (h == null || h.Parent == null) continue;
            Control par = h.Parent;
            Control target = null;
            foreach (Control c in par.Controls)
            {
                if (c == h || c is Label) continue;
                if (c.Top < h.Top && (target == null || c.Top > target.Top)) target = c;
            }
            int delta = h.Height + 4;
            foreach (Control c in par.Controls)
                if (c != h && c.Top > h.Top) c.Top -= delta;
            h.Visible = false;
            if (target == null) continue;
            Control tg = target;
            Label hint = h;
            tg.MouseEnter += delegate { tt.SetToolTip(tg, hint.Text); };
        }
    }

    // Jede Gruppe bekommt eine eigene runde Karte (etwas hellerer Hintergrund). Die Bedienelemente der Gruppe wandern hinein.
    void StyleCards(Panel p)
    {
        List<Control> gs = new List<Control>();
        foreach (Control c in p.Controls)
            if (c.Tag != null && c.Tag.ToString() == "grp") gs.Add(c);
        if (gs.Count == 0) return;
        gs.Sort(delegate(Control a, Control b) { return a.Top.CompareTo(b.Top); });
        List<Control> all = new List<Control>();
        foreach (Control c in p.Controls) all.Add(c);
        for (int i = 0; i < gs.Count; i++)
        {
            int top = gs[i].Top - 12;
            int bottom = i + 1 < gs.Count ? gs[i + 1].Top - 18 : p.Height - 2;
            if (bottom - top < 30) continue;
            int nextTop = i + 1 < gs.Count ? gs[i + 1].Top - 4 : int.MaxValue;
            List<Control> inside = new List<Control>();
            foreach (Control c in all)
                if (!(c is Panel) && c.Top >= gs[i].Top - 4 && c.Top < nextTop) inside.Add(c);
            Panel card = new Panel();
            card.Location = new Point(22, top);
            card.Size = new Size(592, bottom - top);
            card.BackColor = CARD;
            card.Tag = "card";   // so findet die Suche die ganzen Gruppen
            card.Region = new Region(CardPath(new Rectangle(0, 0, card.Width, card.Height), 12));
            p.Controls.Add(card);
            foreach (Control c in inside)
            {
                int nx = c.Left - 22, ny = c.Top - top;
                c.Parent = card;
                c.Location = new Point(nx, ny);
                if (c is Label) c.BackColor = CARD;
            }
        }
    }

    static GraphicsPath CardPath(Rectangle r, int d)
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

    // Jede Gruppe bekommt einen feinen abgerundeten Rahmen: die Seiten wirken geordneter
    static void Glow(Graphics g, Rectangle r, Color c)
    {
        using (GraphicsPath gp = new GraphicsPath())
        {
            gp.AddEllipse(r);
            using (PathGradientBrush pg = new PathGradientBrush(gp))
            {
                pg.CenterColor = c;
                pg.SurroundColors = new Color[] { Color.FromArgb(0, c.R, c.G, c.B) };
                g.FillPath(pg, gp);
            }
        }
    }

    void PagePaint(object sender, PaintEventArgs e)
    {
        Panel p = (Panel)sender;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        List<Control> gs = new List<Control>();
        foreach (Control c in p.Controls)
            if (c.Tag != null && c.Tag.ToString() == "grp") gs.Add(c);
        if (gs.Count == 0) return;
        gs.Sort(delegate(Control a, Control b) { return a.Top.CompareTo(b.Top); });
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        for (int i = 0; i < gs.Count; i++)
        {
            int top = gs[i].Top - 10;
            int bottom = i + 1 < gs.Count ? gs[i + 1].Top - 16 : p.Height - 8;
            if (bottom - top < 30) continue;
            using (GraphicsPath gp = CardPath(new Rectangle(22, top, 592, bottom - top), 10))
            using (Pen pen = new Pen(Color.FromArgb(54, 54, 54), 1f))
                e.Graphics.DrawPath(pen, gp);
        }
    }

    TextBox Box(Panel p, int x, int y, int w)
    {
        TextBox t = new TextBox();
        t.Location = new Point(x, y);
        t.Size = new Size(w, 28);
        t.BackColor = FIELD;
        t.ForeColor = Color.White;
        t.BorderStyle = BorderStyle.FixedSingle;
        p.Controls.Add(t);
        return t;
    }

    Toggle Tog(Panel p, int y)
    {
        Toggle t = new Toggle();
        t.Location = new Point(36, y);
        t.Size = new Size(560, 26);
        p.Controls.Add(t);
        return t;
    }

    // Schmale Symbol-Leiste links, dunkle Kopfleiste oben (Titel, Suche, runde Knoepfe), News-Spalte rechts
    void BuildSidebar()
    {
        Panel side = new Panel();
        side.Location = new Point(0, 0);
        side.Size = new Size(100, 674);
        side.BackColor = SIDE;
        Controls.Add(side);

        PictureBox logo = new PictureBox();
        logo.Image = Pal.Logo();
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        logo.BackColor = SIDE;
        logo.Location = new Point(28, 10);
        logo.Size = new Size(44, 44);
        side.Controls.Add(logo);

        for (int v = 0; v < TABS; v++)
        {
            int idx = NavOrder[v];
            NavItem n = new NavItem();
            n.Glyph = NavGlyphs[idx];
            n.Location = new Point(0, 66 + v * 53);
            n.Size = new Size(100, 51);
            n.Click += delegate { ShowTab(idx); };
            side.Controls.Add(n);
            nav[idx] = n;
        }

        Panel top = new Panel();
        top.Location = new Point(100, 0);
        top.Size = new Size(960, 64);
        top.BackColor = SIDE;
        Controls.Add(top);

        Label title = new Label();
        title.Text = "SPOTIFY OVERLAY";
        title.Font = new Font(Pal.Family, 13f, FontStyle.Bold);
        title.ForeColor = Color.White;
        title.BackColor = SIDE;
        title.Location = new Point(22, 9);
        title.Size = new Size(210, 26);   // schmal genug, damit er das Suchfeld nicht verdeckt
        top.Controls.Add(title);

        lSideVer = new Label();
        lSideVer.ForeColor = Color.FromArgb(120, 120, 140);
        lSideVer.BackColor = SIDE;
        lSideVer.Font = new Font("Segoe UI", 8.5f);
        lSideVer.Location = new Point(24, 36);
        lSideVer.Size = new Size(200, 18);
        top.Controls.Add(lSideVer);

        lSearch = new Label();
        lSearch.ForeColor = Color.FromArgb(130, 130, 150);
        lSearch.BackColor = SIDE;
        lSearch.Font = new Font("Segoe UI", 8.5f);
        lSearch.TextAlign = ContentAlignment.MiddleRight;
        lSearch.Size = new Size(110, 20);   // nur fuer den Hinweistext im Suchfeld

        tSearch = new TextBox();
        tSearch.Location = new Point(244, 18);
        tSearch.Size = new Size(206, 28);
        tSearch.BackColor = FIELD;
        tSearch.ForeColor = Color.White;
        tSearch.BorderStyle = BorderStyle.FixedSingle;
        tSearch.Font = new Font(Pal.Family, 10f);
        tSearch.TextChanged += delegate { SearchNow(); };
        tSearch.HandleCreated += delegate { SetCue(); };
        top.Controls.Add(tSearch);

        bTopGit = new FlatBtn("GitHub", Pal.Card, Color.White);
        bTopGit.Outline = true;
        bTopGit.Location = new Point(768, 15);
        bTopGit.Size = new Size(94, 34);
        bTopGit.Click += delegate { Open(Contact.GitHub); };
        top.Controls.Add(bTopGit);

        bTopDisc = new FlatBtn("Discord", Pal.Card, Color.White);
        bTopDisc.Outline = true;
        bTopDisc.Location = new Point(666, 15);
        bTopDisc.Size = new Size(94, 34);
        bTopDisc.Click += delegate { Open(Contact.Discord); };
        bTopDisc.Visible = Contact.HasDiscord;
        top.Controls.Add(bTopDisc);

        bTopDon = new FlatBtn("", Pal.Card, Pal.Green);
        bTopDon.Outline = true;
        bTopDon.Location = new Point(546, 15);
        bTopDon.Size = new Size(112, 34);
        bTopDon.Click += delegate { ShowDonate(); };
        bTopDon.Visible = Contact.HasDonate;
        top.Controls.Add(bTopDon);

        bTopTour = new FlatBtn("", Pal.Card, Color.White);
        bTopTour.Outline = true;
        bTopTour.Location = new Point(462, 15);
        bTopTour.Size = new Size(76, 34);
        bTopTour.Click += delegate { StartTour("0.0"); };
        top.Controls.Add(bTopTour);

        // Fenster-Knoepfe rechts oben
        bool sym = NavItem.HasSymbols();
        FlatBtn bMin = new FlatBtn(sym ? "\uE921" : "_", SIDE, Color.FromArgb(170, 170, 190));
        bMin.Plain = true;
        bMin.Font = sym ? new Font("Segoe MDL2 Assets", 9f) : new Font(Pal.Family, 10f, FontStyle.Bold);
        bMin.Location = new Point(874, 14);
        bMin.Size = new Size(36, 34);
        bMin.Click += delegate { WindowState = FormWindowState.Minimized; };
        top.Controls.Add(bMin);
        FlatBtn bClose = new FlatBtn(sym ? "\uE8BB" : "X", SIDE, Color.FromArgb(170, 170, 190));
        bClose.Plain = true;
        bClose.Font = sym ? new Font("Segoe MDL2 Assets", 9f) : new Font(Pal.Family, 10f, FontStyle.Bold);
        bClose.Location = new Point(914, 14);
        bClose.Size = new Size(36, 34);
        bClose.Click += delegate { Close(); };
        top.Controls.Add(bClose);

        top.MouseDown += DragWindow;
        title.MouseDown += DragWindow;
        lSideVer.MouseDown += DragWindow;
        logo.MouseDown += DragWindow;
    }

    // News-Spalte rechts: die letzten Versionen als Karten, ein gefundenes Update ganz oben
    void BuildNewsPanel()
    {
        Panel np = new Panel();
        np.Location = new Point(730, 64);
        np.Size = new Size(330, 610);
        np.BackColor = SIDE;
        Controls.Add(np);

        lNewsHead = new Label();
        lNewsHead.ForeColor = Color.White;
        lNewsHead.BackColor = SIDE;
        lNewsHead.Font = new Font(Pal.Family, 10f, FontStyle.Bold);
        lNewsHead.Location = new Point(18, 16);
        lNewsHead.Size = new Size(260, 22);
        np.Controls.Add(lNewsHead);

        Panel line = new Panel();
        line.Location = new Point(18, 44);
        line.Size = new Size(294, 2);
        line.BackColor = Pal.Border;
        np.Controls.Add(line);

        newsList = new Panel();
        newsList.Location = new Point(0, 54);
        newsList.Size = new Size(330, 556);
        newsList.BackColor = SIDE;
        newsList.AutoScroll = true;
        np.Controls.Add(newsList);
        RefreshNewsPanel();
    }

    Panel NewsCard(int y, int h, bool accent)
    {
        Panel c = new Panel();
        c.Location = new Point(18, y);
        c.Size = new Size(294, h);
        c.BackColor = Pal.Card;
        c.Cursor = Cursors.Hand;
        c.Region = new Region(CardPath(new Rectangle(0, 0, c.Width, c.Height), 12));
        Color border = accent ? Pal.Green : Pal.Card;
        c.Paint += delegate(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath gp = CardPath(new Rectangle(1, 1, c.Width - 3, c.Height - 3), 11))
            using (Pen pn = new Pen(border, 2f))
                e.Graphics.DrawPath(pn, gp);
        };
        c.Click += delegate { ShowNews(); };
        newsList.Controls.Add(c);
        return c;
    }

    Label NewsLabel(Panel c, string text, int x, int y, int w, int h, float size, FontStyle st, Color col)
    {
        Label l = new Label();
        l.Text = text;
        l.Location = new Point(x, y);
        l.Size = new Size(w, h);
        l.Font = new Font(Pal.Family, size, st);
        l.ForeColor = col;
        l.BackColor = Pal.Card;
        l.Cursor = Cursors.Hand;
        l.Click += delegate { ShowNews(); };
        c.Controls.Add(l);
        return l;
    }

    void RefreshNewsPanel()
    {
        if (newsList == null) return;
        newsList.Controls.Clear();
        int y = 6;
        UpdateInfo pu = ov.PendingUpdate;
        if (pu != null && pu.Ver > Updater.Current)
        {
            Panel c = NewsCard(y, 118, true);
            NewsLabel(c, Lang.T("upd_avail", pu.Ver), 14, 12, 266, 22, 10f, FontStyle.Bold, Pal.Green);
            NewsLabel(c, Lang.T("news_ask"), 14, 38, 266, 22, 8.5f, FontStyle.Regular, Pal.Dim);
            FlatBtn ins = new FlatBtn(Lang.T("upd_now"), Pal.Green, Color.Black);
            ins.Location = new Point(14, 68);
            ins.Size = new Size(128, 36);
            ins.Click += delegate { ov.InstallPending(); };
            c.Controls.Add(ins);
            FlatBtn later = new FlatBtn(Lang.T("upd_later"), Pal.Field, Color.White);
            later.Location = new Point(152, 68);
            later.Size = new Size(128, 36);
            later.Click += delegate { ov.DismissPending(); UpdatePend(); };
            c.Controls.Add(later);
            y += 130;
        }
        int shown = 0;
        foreach (string ver in Changelog.Versions())
        {
            if (shown >= 4) break;
            string txt = Changelog.Section(ver, Lang.Cur);
            if (txt.Length == 0) continue;
            string[] bullets = txt.Split(new string[] { "\r\n\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            int n = Math.Min(3, bullets.Length);
            int h = 46 + n * 40;
            Panel c = NewsCard(y, h, false);
            NewsLabel(c, (Lang.T("news_ver") + " " + ver).ToUpper(), 14, 12, 266, 22, 9.5f, FontStyle.Bold, Color.White);
            for (int k = 0; k < n; k++)
            {
                string bl = bullets[k];
                if (bl.Length > 96) bl = bl.Substring(0, 93) + "...";
                NewsLabel(c, bl, 14, 40 + k * 40, 266, 38, 8.5f, FontStyle.Regular, Color.FromArgb(200, 200, 215));
            }
            y += h + 12;
            shown++;
        }
    }

    void BuildBottomBar()
    {
        Panel bar = new Panel();
        bar.Location = new Point(100, 610);
        bar.Size = new Size(630, 64);
        bar.BackColor = Pal.Side;
        Controls.Add(bar);

        lSaved = Lbl(bar, 36, 20, 170, 24, 10f, GREEN, FontStyle.Bold, Pal.Side);

        bReset = new FlatBtn("", FIELD, Color.White);
        bReset.Location = new Point(216, 12);
        bReset.Size = new Size(140, 40);
        bReset.Click += delegate { ResetSection(); };
        bar.Controls.Add(bReset);

        bClose = new FlatBtn("", FIELD, Color.White);
        bClose.Location = new Point(366, 12);
        bClose.Size = new Size(110, 40);
        bClose.Click += delegate { Close(); };
        bar.Controls.Add(bClose);

        bSave = new FlatBtn("", GREEN, Color.Black);
        bSave.Location = new Point(486, 12);
        bSave.Size = new Size(110, 40);
        bSave.Click += delegate { SaveAll(); Close(); };
        bar.Controls.Add(bSave);
    }

    // Ein paar Woerter, die dasselbe meinen: wer Transparenz sucht, will auch Deckkraft und Hintergrund sehen
    static string[] SearchAliases(string q)
    {
        List<string> l = new List<string>();
        l.Add(q);
        if (q.StartsWith("transpar") || q.StartsWith("durchsicht") || q.StartsWith("deckkr") || q.StartsWith("opac"))
        {
            l.Add("transparen"); l.Add("deckkraft"); l.Add("opacity"); l.Add("hintergrund"); l.Add("background");
        }
        if (q.StartsWith("laut") || q.StartsWith("volum")) { l.Add("lautst"); l.Add("volume"); }
        if (q.StartsWith("stream") || q.StartsWith("obs")) { l.Add("obs"); l.Add("stream"); }
        return l.ToArray();
    }

    static bool CardMatches(Panel card, string[] qs)
    {
        foreach (string al in qs)
        {
            List<Control> hits = new List<Control>();
            SearchCollect(card, al, hits);
            if (hits.Count > 0) return true;
        }
        return false;
    }

    // Funktionen suchen: Passt etwas in einer Gruppe, erscheint die GANZE Gruppe direkt im Einstellungsfenster
    // (bei "Transparenz" zum Beispiel alles aus der Gruppe Transparenz, auch die Deckkraft des Hintergrunds).
    void SearchNow()
    {
        if (searchBusy) return;
        SearchRestore();
        string q = tSearch.Text.Trim().ToLower();
        if (q.Length < 2)
        {
            pageSearch.Visible = false;
            for (int k = 0; k < TABS; k++) pages[k].Visible = k == curTab;
            return;
        }
        string[] qs = SearchAliases(q);
        for (int k = 0; k < TABS; k++) pages[k].Visible = false;
        pageSearch.Visible = true;
        pageSearch.BringToFront();
        pageSearch.AutoScrollPosition = new Point(0, 0);

        Label cap = new Label();
        cap.Text = Lang.T("srch_for", tSearch.Text.Trim());
        cap.ForeColor = DIM;
        cap.BackColor = BG;
        cap.Font = new Font("Segoe UI", 9.5f);
        cap.Location = new Point(24, 14);
        cap.Size = new Size(560, 22);
        pageSearch.Controls.Add(cap);
        searchTemp.Add(cap);

        int y = 46;
        bool any = false;
        for (int k = 0; k < TABS; k++)
        {
            bool tabHit = false;
            foreach (string al in qs)
                if (nav[k].Text.ToLower().Contains(al)) tabHit = true;
            List<Panel> hits = new List<Panel>();
            foreach (Control c in pages[k].Controls)
            {
                Panel pc = c as Panel;
                if (pc == null || pc.Tag == null || pc.Tag.ToString() != "card") continue;
                if (tabHit || CardMatches(pc, qs)) hits.Add(pc);
            }
            if (hits.Count == 0) continue;
            hits.Sort(delegate(Panel pa, Panel pb) { return pa.Top.CompareTo(pb.Top); });

            Label head = new Label();
            head.Text = nav[k].Text.ToUpper();
            head.ForeColor = Color.White;
            head.BackColor = BG;
            head.Font = new Font(Pal.Family, 10.5f, FontStyle.Bold);
            head.Location = new Point(24, y);
            head.Size = new Size(560, 24);
            pageSearch.Controls.Add(head);
            searchTemp.Add(head);
            y += 32;

            foreach (Panel rc in hits)
            {
                int contentBottom = 0;
                foreach (Control cc in rc.Controls)
                    if (cc.Bottom > contentBottom) contentBottom = cc.Bottom;
                int newH = Math.Min(rc.Height, contentBottom + 16);
                movedC.Add(rc);
                movedP.Add(pages[k]);
                movedL.Add(rc.Location);
                movedH.Add(rc.Height);
                rc.Parent = pageSearch;
                rc.Location = new Point(22, y);
                if (newH != rc.Height)
                {
                    rc.Height = newH;
                    rc.Region = new Region(CardPath(new Rectangle(0, 0, rc.Width, rc.Height), 12));
                }
                y += rc.Height + 14;
                any = true;
            }
            y += 6;
        }
        if (!any)
        {
            Label none = new Label();
            none.Text = Lang.T("srch_none");
            none.ForeColor = DIM;
            none.BackColor = BG;
            none.Font = new Font("Segoe UI", 10f);
            none.Location = new Point(24, 46);
            none.Size = new Size(560, 24);
            pageSearch.Controls.Add(none);
            searchTemp.Add(none);
        }
    }

    static void SearchCollect(Control c, string q, List<Control> hits)
    {
        foreach (Control ch in c.Controls)
        {
            if ((ch is Label || ch is Toggle || ch is FlatBtn) && ch.Text.Length > 2 && ch.Text.ToLower().Contains(q))
                hits.Add(ch);
            SearchCollect(ch, q, hits);
        }
    }

    // Alles, was fuer die Suche verschoben wurde, wieder an seinen Platz bringen
    void SearchRestore()
    {
        for (int i = movedC.Count - 1; i >= 0; i--)
        {
            Control c = movedC[i];
            c.Parent = movedP[i];
            c.Location = movedL[i];
            if (i < movedH.Count && movedH[i] > 0)
            {
                c.Height = movedH[i];
                Panel pc = c as Panel;
                if (pc != null) pc.Region = new Region(CardPath(new Rectangle(0, 0, pc.Width, pc.Height), 12));
            }
        }
        movedC.Clear();
        movedP.Clear();
        movedL.Clear();
        movedH.Clear();
        foreach (Control t in searchTemp)
        {
            pageSearch.Controls.Remove(t);
            t.Dispose();
        }
        searchTemp.Clear();
    }

    // Nur den aktuellen Tab auf die Standardwerte zuruecksetzen
    void ResetSection()
    {
        if (curTab >= 8) return;   // Was ist neu und Hilfe: nichts zurueckzusetzen
        if (MessageBox.Show(this, Lang.T("reset_confirm"), Lang.T("reset_btn"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        switch (curTab)
        {
            case 0:
                ov.PreviewScale(100);
                Config.Opacity = 70;
                Config.Popup = false;
                Config.Volume = true;
                Config.Follow = false;
                Config.Dodge = false;
                Config.Waves = false;
                Config.BgOff = false;
                break;
            case 1:
                for (int i = 0; i < HK; i++) Config.Hk[i] = "";
                Config.VolStep = 5;
                break;
            case 2:
                Config.Discord = true;
                Config.DiscordCover = true;
                Config.Capturable = true;
                break;
            case 3:
                Config.StreamFile = false;
                Config.StreamWeb = false;
                Config.StreamFormat = "{artist} - {title}";
                break;
            case 4:
                Config.StreamSafe = false;
                Config.BlockList = "";
                Config.BlockSkip = false;
                break;
            case 5:
                GameProfiles.Items.Clear();
                GameProfiles.Store();
                ProfRefreshList();
                ProfShow();
                break;
            case 6:
                Config.Toast = false;
                Config.PerPixel = false;
                Config.BgAlpha = 100;
                Config.ShufRep = false;
                break;
            case 7:
                Config.AutoUpdate = true;
                break;
        }
        bool wasLoading = loading;
        loading = true;
        LoadValues();
        loading = wasLoading;
        Apply();
        lSaved.Text = Lang.T("reset_done");
    }

    void ShowTab(int i)
    {
        curTab = i;
        if (pageSearch != null && (pageSearch.Visible || (tSearch != null && tSearch.Text.Length > 0)))
        {
            SearchRestore();
            pageSearch.Visible = false;
            searchBusy = true;
            tSearch.Text = "";
            searchBusy = false;
        }
        for (int k = 0; k < TABS; k++)
        {
            pages[k].Visible = (k == i);
            nav[k].Selected = (k == i);
        }
    }

    void BuildGeneral(Panel p)
    {
        hGeneral = Head(p);

        gLook = Group(p, 78);
        lLang = Lbl(p, 36, 116, 280, 24, 10f, Color.White, FontStyle.Regular);
        cbLang = new ComboBox();
        cbLang.DropDownStyle = ComboBoxStyle.DropDownList;
        cbLang.Items.AddRange(new object[] { "English", "Deutsch" });
        cbLang.Location = new Point(366, 112);
        cbLang.Size = new Size(230, 28);
        cbLang.FlatStyle = FlatStyle.Flat;
        cbLang.BackColor = FIELD;
        cbLang.ForeColor = Color.White;
        p.Controls.Add(cbLang);

        lOpacity = Lbl(p, 36, 162, 300, 24, 10f, Color.White, FontStyle.Regular);
        slOpacity = new Slider();
        slOpacity.Minimum = 20;
        slOpacity.Maximum = 100;
        slOpacity.Location = new Point(340, 158);
        slOpacity.Size = new Size(200, 28);
        p.Controls.Add(slOpacity);
        lOpVal = Lbl(p, 548, 162, 50, 24, 10f, DIM, FontStyle.Regular);

        lSize = Lbl(p, 36, 208, 300, 24, 10f, Color.White, FontStyle.Regular);
        slSize = new Slider();
        slSize.Minimum = 60;
        slSize.Maximum = 250;
        slSize.Location = new Point(340, 204);
        slSize.Size = new Size(200, 28);
        p.Controls.Add(slSize);
        lSizeVal = Lbl(p, 548, 208, 50, 24, 10f, DIM, FontStyle.Regular);

        bResetPos = new FlatBtn("", FIELD, Color.White);
        bResetPos.Location = new Point(36, 252);
        bResetPos.Size = new Size(210, 36);
        bResetPos.Click += delegate { ov.ResetPosition(); };
        p.Controls.Add(bResetPos);

        gBehavior = Group(p, 302);
        tPopup = Tog(p, 330);
        tBgOff = Tog(p, 360);
        tVolume = Tog(p, 390);
        tAuto = Tog(p, 420);
        tFollow = Tog(p, 450);
        tDodge = Tog(p, 480);
        tWaves = Tog(p, 510);
    }

    void BuildControls(Panel p)
    {
        hControls = Head(p);
        lHint = Lbl(p, 36, 70, 560, 56, 9.5f, DIM, FontStyle.Regular);
        for (int i = 0; i < HK; i++)
        {
            hkLabels[i] = Lbl(p, 36, 138 + i * 46 + 4, 300, 24, 10f, Color.White, FontStyle.Regular);
            hkBoxes[i] = new KeyBox();
            hkBoxes[i].Location = new Point(366, 138 + i * 46);
            hkBoxes[i].Size = new Size(230, 28);
            p.Controls.Add(hkBoxes[i]);
        }
        lVolStep = Lbl(p, 36, 510, 300, 24, 10f, Color.White, FontStyle.Regular);
        slVolStep = new Slider();
        slVolStep.Minimum = 1;
        slVolStep.Maximum = 25;
        slVolStep.Location = new Point(340, 506);
        slVolStep.Size = new Size(200, 28);
        p.Controls.Add(slVolStep);
        lVolStepVal = Lbl(p, 548, 510, 50, 24, 10f, DIM, FontStyle.Regular);
    }

    void BuildConnections(Panel p)
    {
        hConn = Head(p);
        gDiscord = Group(p, 80);
        tDiscord = Tog(p, 110);
        tCover = Tog(p, 148);
        lStatus = Lbl(p, 36, 190, 390, 22, 9.5f, DIM, FontStyle.Regular);
        bDcRetry = new FlatBtn("", FIELD, Color.White);
        bDcRetry.Location = new Point(436, 186);
        bDcRetry.Size = new Size(160, 28);
        bDcRetry.Click += delegate { ov.ReconnectDiscord(); };
        p.Controls.Add(bDcRetry);
        lDcHelp = Lbl(p, 36, 216, 560, 34, 9f, DIM, FontStyle.Regular);
        gCap = Group(p, 436);
        tCap = Tog(p, 462);
        lCapHint = Lbl(p, 36, 484, 560, 28, 8f, DIM, FontStyle.Regular);
        bVolTest = new FlatBtn("", FIELD, Color.White);
        bVolTest.Location = new Point(36, 514);
        bVolTest.Size = new Size(200, 30);
        bVolTest.Click += delegate { VolTest(); };
        p.Controls.Add(bVolTest);
        lVolTest = Lbl(p, 246, 512, 350, 32, 8.5f, DIM, FontStyle.Regular);

        gSpotify = Group(p, 252);
        lSpId = Lbl(p, 36, 284, 560, 22, 9.5f, DIM, FontStyle.Regular);
        tSpId = Box(p, 36, 308, 560);
        lSpHint = Lbl(p, 36, 346, 560, 44, 9f, DIM, FontStyle.Regular);
        bCopy = new FlatBtn("", FIELD, Color.White);
        bCopy.Location = new Point(36, 396);
        bCopy.Size = new Size(150, 34);
        bCopy.Click += delegate
        {
            try { Clipboard.SetText(SpotifyApi.Redirect); } catch { }
            bCopy.Text = Lang.T("set_copied");
        };
        p.Controls.Add(bCopy);
    }

    void BuildStreamer(Panel p)
    {
        hStr = Head(p);
        lStrInfo = Lbl(p, 36, 66, 560, 40, 9.5f, DIM, FontStyle.Regular);

        gStrFile = Group(p, 118);
        tStrFile = Tog(p, 148);
        lStrFmt = Lbl(p, 36, 186, 560, 22, 9.5f, DIM, FontStyle.Regular);
        tStrFmt = Box(p, 36, 210, 560);
        lStrPath = Lbl(p, 36, 246, 560, 22, 9f, DIM, FontStyle.Regular);
        bStrFolder = new FlatBtn("", FIELD, Color.White);
        bStrFolder.Location = new Point(36, 274);
        bStrFolder.Size = new Size(200, 34);
        bStrFolder.Click += delegate
        {
            try { Directory.CreateDirectory(Streamer.Folder); Process.Start(Streamer.Folder); } catch { }
        };
        p.Controls.Add(bStrFolder);

        gStrWeb = Group(p, 332);
        tStrWeb = Tog(p, 362);
        lStrUrl = Lbl(p, 36, 402, 560, 24, 10.5f, Color.White, FontStyle.Bold);
        bStrCopy = new FlatBtn("", FIELD, Color.White);
        bStrCopy.Location = new Point(36, 432);
        bStrCopy.Size = new Size(200, 34);
        bStrCopy.Click += delegate
        {
            try { Clipboard.SetText(Streamer.Url); } catch { }
            bStrCopy.Text = Lang.T("set_copied");
        };
        p.Controls.Add(bStrCopy);
        lStrHint = Lbl(p, 36, 476, 560, 60, 9f, DIM, FontStyle.Regular);
    }

    // Ein Link: direkt oeffnen. Mehrere Links: kleines Menue unter dem Knopf.
    // Lautstaerke-Test: zeigt, was Windows und Spotify melden (hilft, wenn Overlay und Spotify nicht gleich laut sind)
    void VolTest()
    {
        lVolTest.Text = Lang.T("set_checking");
        System.Threading.Thread t = new System.Threading.Thread(delegate()
        {
            string win = SpotifyAudio.Debug();
            string api = Lang.T("vol_nologin");
            if (SpotifyApi.LoggedIn)
            {
                int pv = -1;
                try { pv = SpotifyApi.GetVolume(); }
                catch { }
                api = pv >= 0 ? pv + "%" : "n/a";
            }
            try { BeginInvoke(new Action(delegate { lVolTest.Text = "Windows: " + win + "   Spotify: " + api; })); }
            catch { }
        });
        t.IsBackground = true;
        t.Start();
    }

    void ShowDonate()
    {
        List<KeyValuePair<string, string>> l = Contact.DonateLinks();
        if (l.Count == 0) return;
        using (DonateForm f = new DonateForm(l)) f.ShowDialog(this);
    }

    void BuildDesign(Panel p)
    {
        hDes = Head(p);
        lDesInfo = Lbl(p, 36, 62, 560, 40, 9.5f, DIM, FontStyle.Regular);

        gDesToast = Group(p, 110);
        tToast = Tog(p, 142);
        lToastHint = Lbl(p, 36, 172, 560, 36, 9f, DIM, FontStyle.Regular);

        gDesTrans = Group(p, 226);
        tPP = Tog(p, 258);
        lBgA = Lbl(p, 36, 298, 300, 24, 10f, Color.White, FontStyle.Regular);
        slBgA = new Slider();
        slBgA.Minimum = 0;
        slBgA.Maximum = 100;
        slBgA.Location = new Point(340, 294);
        slBgA.Size = new Size(200, 28);
        p.Controls.Add(slBgA);
        lBgAVal = Lbl(p, 548, 298, 50, 24, 10f, DIM, FontStyle.Regular);
        lPPHint = Lbl(p, 36, 330, 560, 62, 9f, DIM, FontStyle.Regular);

        gDesBtn = Group(p, 404);
        tShuf = Tog(p, 436);
        lShufHint = Lbl(p, 36, 466, 560, 64, 9f, DIM, FontStyle.Regular);
    }

    // ---------- Gefuehrte Tour: zeigt Schritt fuer Schritt, was neu ist, und springt zu jeder Stelle ----------
    class TourStep
    {
        public Version Since;
        public int Tab;
        public Control Target;
        public string Key;
    }

    List<TourStep> tourSteps = new List<TourStep>();
    int tourIdx = 0;
    Panel[] tourFrame = null;
    Panel tourCard;
    Label tourTitle, tourText, tourCount;
    FlatBtn tourBack, tourNext, tourEnd;

    static void TourAdd(List<TourStep> l, string since, int tab, Control target, string key)
    {
        if (target == null) return;
        TourStep st = new TourStep();
        st.Since = new Version(since);
        st.Tab = tab;
        st.Target = target;
        st.Key = key;
        l.Add(st);
    }

    // since = Version, von der aus aktualisiert wurde ("0.0" zeigt alles)
    public void StartTour(string since)
    {
        Version sv;
        if (!Version.TryParse(since ?? "", out sv)) sv = new Version(0, 0);
        List<TourStep> all = new List<TourStep>();
        TourAdd(all, "2.2", HOME, heroPanel, "home");
        TourAdd(all, "2.2", 0, tSearch, "search");
        TourAdd(all, "2.2", 0, newsList != null ? newsList.Parent : null, "news");
        TourAdd(all, "2.2", 8, cbNews, "archive");
        TourAdd(all, "2.2", 4, tSafe, "safe");
        TourAdd(all, "2.2", 7, bShareCode, "share");
        TourAdd(all, "2.2", 7, bRollLoad, "roll");
        TourAdd(all, "2.2", 2, tCap, "capture");
        TourAdd(all, "2.1", 0, bReset, "reset");
        TourAdd(all, "2.1", 6, tShuf, "shuf");
        TourAdd(all, "2.1", 2, bVolTest, "voltest");
        TourAdd(all, "2.0", 5, bProfAdd, "profiles");
        TourAdd(all, "2.0", 3, tStrWeb, "obs");
        TourAdd(all, "2.0", 0, tFollow, "follow");
        tourSteps = new List<TourStep>();
        foreach (TourStep t in all)
            if (t.Since > sv) tourSteps.Add(t);
        if (tourSteps.Count == 0) return;
        BuildTourUi();
        TourGo(0, 1);
    }

    void BuildTourUi()
    {
        if (tourFrame != null) return;
        tourFrame = new Panel[4];
        for (int i = 0; i < 4; i++)
        {
            tourFrame[i] = new Panel();
            tourFrame[i].BackColor = Pal.Green;
            tourFrame[i].Visible = false;
            Controls.Add(tourFrame[i]);
        }
        tourCard = new Panel();
        tourCard.Size = new Size(350, 160);
        tourCard.BackColor = Pal.Card;
        tourCard.Region = new Region(CardPath(new Rectangle(0, 0, 350, 160), 14));
        tourCard.Paint += delegate(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath gp = CardPath(new Rectangle(1, 1, 347, 157), 13))
            using (Pen pn = new Pen(Pal.Green, 2f))
                e.Graphics.DrawPath(pn, gp);
        };
        tourCard.Visible = false;
        Controls.Add(tourCard);

        tourTitle = new Label();
        tourTitle.Font = new Font(Pal.Family, 12f, FontStyle.Bold);
        tourTitle.ForeColor = Color.White;
        tourTitle.BackColor = Pal.Card;
        tourTitle.Location = new Point(18, 14);
        tourTitle.Size = new Size(280, 24);
        tourCard.Controls.Add(tourTitle);

        tourText = new Label();
        tourText.Font = new Font(Pal.Family, 9.5f);
        tourText.ForeColor = Color.FromArgb(205, 205, 220);
        tourText.BackColor = Pal.Card;
        tourText.Location = new Point(18, 46);
        tourText.Size = new Size(314, 64);
        tourCard.Controls.Add(tourText);

        tourCount = new Label();
        tourCount.Font = new Font("Segoe UI", 8.5f);
        tourCount.ForeColor = Pal.Dim;
        tourCount.BackColor = Pal.Card;
        tourCount.Location = new Point(18, 126);
        tourCount.Size = new Size(90, 22);
        tourCard.Controls.Add(tourCount);

        tourEnd = new FlatBtn("X", Pal.Card, Pal.Dim);
        tourEnd.Plain = true;
        tourEnd.Location = new Point(312, 8);
        tourEnd.Size = new Size(30, 28);
        tourEnd.Click += delegate { TourEnd(); };
        tourCard.Controls.Add(tourEnd);

        tourBack = new FlatBtn(Lang.T("tr_back"), Pal.Field, Color.White);
        tourBack.Location = new Point(138, 114);
        tourBack.Size = new Size(94, 36);
        tourBack.Click += delegate { if (tourIdx > 0) TourGo(tourIdx - 1, -1); };
        tourCard.Controls.Add(tourBack);

        tourNext = new FlatBtn(Lang.T("tr_next"), Pal.Green, Color.Black);
        tourNext.Location = new Point(240, 114);
        tourNext.Size = new Size(100, 36);
        tourNext.Click += delegate { TourGo(tourIdx + 1, 1); };
        tourCard.Controls.Add(tourNext);
    }

    void TourGo(int idx, int dir)
    {
        while (idx >= 0 && idx < tourSteps.Count)
        {
            TourStep st = tourSteps[idx];
            ShowTab(st.Tab);
            if (st.Target.Visible && st.Target.Width > 0)
            {
                tourIdx = idx;
                TourPlace(st);
                return;
            }
            idx += dir;
        }
        TourEnd();
    }

    void TourPlace(TourStep st)
    {
        Control t = st.Target;
        Rectangle r = RectangleToClient(t.RectangleToScreen(new Rectangle(0, 0, t.Width, t.Height)));
        r.Inflate(6, 6);
        tourFrame[0].SetBounds(r.X, r.Y, r.Width, 3);
        tourFrame[1].SetBounds(r.X, r.Bottom - 3, r.Width, 3);
        tourFrame[2].SetBounds(r.X, r.Y, 3, r.Height);
        tourFrame[3].SetBounds(r.Right - 3, r.Y, 3, r.Height);
        foreach (Panel f in tourFrame) { f.Visible = true; f.BringToFront(); }
        int cx = Math.Max(108, Math.Min(r.X, ClientSize.Width - tourCard.Width - 16));
        int cy = r.Bottom + 14;
        if (cy + tourCard.Height > ClientSize.Height - 8) cy = r.Y - tourCard.Height - 14;
        if (cy < 70)
        {
            cy = 80;
            cx = r.Right + 16 > ClientSize.Width - tourCard.Width - 16 ? 108 : r.Right + 16;
        }
        tourCard.Location = new Point(cx, cy);
        tourTitle.Text = Lang.T("tr_" + st.Key + "_t");
        tourText.Text = Lang.T("tr_" + st.Key + "_x");
        tourCount.Text = Lang.T("tr_count", tourIdx + 1, tourSteps.Count);
        tourNext.Text = tourIdx + 1 >= tourSteps.Count ? Lang.T("tr_done") : Lang.T("tr_next");
        tourBack.Text = Lang.T("tr_back");
        tourBack.Visible = tourIdx > 0;
        tourCard.Visible = true;
        tourCard.BringToFront();
    }

    void TourEnd()
    {
        if (tourFrame != null)
            foreach (Panel f in tourFrame) f.Visible = false;
        if (tourCard != null) tourCard.Visible = false;
    }

    // Startseite: das Overlay live in gross, ein grosser Knopf zum Zeigen oder Verstecken
    // und Kacheln fuer die wichtigsten Schalter
    void BuildHome(Panel p)
    {
        hHome = Head(p);

        heroPanel = new Panel();
        heroPanel.Location = new Point(36, 70);
        heroPanel.Size = new Size(558, 176);
        heroPanel.BackColor = CARD;
        heroPanel.Region = new Region(CardPath(new Rectangle(0, 0, 558, 176), 14));
        p.Controls.Add(heroPanel);

        heroPic = new PictureBox();
        heroPic.Location = new Point(12, 12);
        heroPic.Size = new Size(534, 152);
        heroPic.SizeMode = PictureBoxSizeMode.Zoom;
        heroPic.BackColor = CARD;
        heroPanel.Controls.Add(heroPic);

        bHeroToggle = new FlatBtn("", GREEN, Color.Black);
        bHeroToggle.Font = new Font(Pal.Family, 12f, FontStyle.Bold);
        bHeroToggle.Location = new Point(36, 262);
        bHeroToggle.Size = new Size(558, 54);
        bHeroToggle.Click += delegate { ov.TaskbarClick(); };
        p.Controls.Add(bHeroToggle);

        Toggle[] src = new Toggle[] { tPopup, tDodge, tWaves, tFollow, tToast, tBgOff };
        for (int i = 0; i < src.Length; i++)
        {
            TileBtn t = new TileBtn(src[i]);
            t.Location = new Point(36 + (i % 3) * 190, 336 + (i / 3) * 96);
            p.Controls.Add(t);
            tiles.Add(t);
        }

        heroTimer = new System.Windows.Forms.Timer();
        heroTimer.Interval = 250;
        heroTimer.Tick += delegate { HeroRefresh(); };
        heroTimer.Start();
    }

    void HeroRefresh()
    {
        if (IsDisposed) { heroTimer.Stop(); return; }
        if (heroPic == null || !pages[HOME].Visible) return;
        try
        {
            bHeroToggle.Text = Lang.T(ov.Visible ? "home_hide" : "home_show");
            Bitmap b = ov.Snapshot(0, 0);
            if (b == null) return;
            Image old = heroPic.Image;
            heroPic.Image = b;
            if (old != null) old.Dispose();
        }
        catch { }
    }

    // Stream-sicher: Songs von einer Liste im Stream nicht zeigen
    void BuildSafe(Panel p)
    {
        hSafe = Head(p);
        lSafeInfo = Lbl(p, 36, 62, 560, 56, 9.5f, DIM, FontStyle.Regular);
        gSafe = Group(p, 122);
        tSafe = Tog(p, 154);
        lBlock = Lbl(p, 36, 196, 560, 22, 9.5f, DIM, FontStyle.Regular);
        tBlock = new TextBox();
        tBlock.Multiline = true;
        tBlock.ScrollBars = ScrollBars.Vertical;
        tBlock.Location = new Point(36, 222);
        tBlock.Size = new Size(560, 150);
        tBlock.BackColor = FIELD;
        tBlock.ForeColor = Color.White;
        tBlock.BorderStyle = BorderStyle.None;
        tBlock.Font = new Font(Pal.Family, 10f);
        p.Controls.Add(tBlock);
        tSkip = Tog(p, 384);
        lSafeHint = Lbl(p, 36, 420, 560, 100, 9f, DIM, FontStyle.Regular);
    }

    // Was ist neu: alle Versionen zum Nachlesen, ein gefundenes Update, Spenden und der Hinweis zu Spotify
    void BuildNews(Panel p)
    {
        hNews = Head(p);
        lPend = Lbl(p, 36, 62, 280, 26, 11f, GREEN, FontStyle.Bold);
        bPendLater = new FlatBtn("", FIELD, Color.White);
        bPendLater.Location = new Point(326, 58);
        bPendLater.Size = new Size(110, 34);
        bPendLater.Click += delegate { ov.DismissPending(); UpdatePend(); };
        p.Controls.Add(bPendLater);
        bPend = new FlatBtn("", GREEN, Color.Black);
        bPend.Location = new Point(446, 58);
        bPend.Size = new Size(150, 34);
        bPend.Click += delegate { ov.InstallPending(); };
        p.Controls.Add(bPend);
        lPend.Visible = false;
        bPend.Visible = false;
        bPendLater.Visible = false;

        lNewsVer = Lbl(p, 36, 100, 200, 22, 9.5f, DIM, FontStyle.Regular);
        cbNews = new ComboBox();
        cbNews.DropDownStyle = ComboBoxStyle.DropDownList;
        cbNews.Location = new Point(36, 124);
        cbNews.Size = new Size(200, 28);
        cbNews.FlatStyle = FlatStyle.Flat;
        cbNews.BackColor = FIELD;
        cbNews.ForeColor = Color.White;
        cbNews.SelectedIndexChanged += delegate { NewsShow(); };
        p.Controls.Add(cbNews);

        rtbNews = new RichTextBox();
        rtbNews.ReadOnly = true;
        rtbNews.BackColor = FIELD;
        rtbNews.ForeColor = Color.White;
        rtbNews.BorderStyle = BorderStyle.None;
        rtbNews.Font = new Font(Pal.Family, 10f);
        rtbNews.Location = new Point(36, 164);
        rtbNews.Size = new Size(560, 270);
        p.Controls.Add(rtbNews);

        bNewsDonate = new FlatBtn("", GREEN, Color.Black);
        bNewsDonate.Location = new Point(36, 446);
        bNewsDonate.Size = new Size(220, 36);
        bNewsDonate.Click += delegate { ShowDonate(); };
        bNewsDonate.Visible = Contact.HasDonate;
        p.Controls.Add(bNewsDonate);

        lNewsDisc = Lbl(p, 36, 492, 560, 46, 8.5f, DIM, FontStyle.Regular);
        FillNews();
    }

    void FillNews()
    {
        cbNews.Items.Clear();
        hasSince = false;
        Version sv, cv;
        if (newsSince.Length > 0 && Version.TryParse(newsSince, out sv) && Version.TryParse(App.Version, out cv) && sv < cv)
        {
            // gerade aktualisiert: ganz oben "Alles Neue seit deiner letzten Version"
            cbNews.Items.Add(Lang.T("news_since", newsSince == "0.0" ? "..." : newsSince));
            hasSince = true;
        }
        foreach (string v in Changelog.Versions()) cbNews.Items.Add(v);
        int sel = 0;
        if (!hasSince)
            for (int i = 0; i < cbNews.Items.Count; i++)
            {
                Version a, b;
                if (Version.TryParse(cbNews.Items[i].ToString(), out a) && Version.TryParse(App.Version, out b) && a == b) { sel = i; break; }
            }
        if (cbNews.Items.Count > 0) cbNews.SelectedIndex = sel;
    }

    void NewsShow()
    {
        if (cbNews.SelectedIndex < 0) return;
        string t;
        if (hasSince && cbNews.SelectedIndex == 0)
        {
            Version sv;
            t = Version.TryParse(newsSince, out sv) ? Changelog.Since(sv, Lang.Cur) : "";
        }
        else t = Changelog.Section(cbNews.SelectedItem.ToString(), Lang.Cur);
        rtbNews.Text = t.Length > 0 ? t : Lang.T("news_none");
    }

    // Ein gefundenes Update: seine Neuerungen stehen direkt hier, mit Knopf zum Installieren
    void UpdatePend()
    {
        RefreshNewsPanel();
        UpdateInfo pu = ov.PendingUpdate;
        bool has = pu != null && pu.Ver > Updater.Current;
        lPend.Visible = has;
        bPend.Visible = has;
        bPendLater.Visible = has;
        if (has)
        {
            lPend.Text = Lang.T("upd_avail", pu.Ver);
            rtbNews.Text = string.IsNullOrEmpty(pu.Notes) ? Lang.T("news_none") : Changelog.FromNotes(pu.Notes, Lang.Cur);
        }
    }

    public void ShowNews()
    {
        ShowNews("");
    }

    // since = Version, von der aus aktualisiert wurde: dann steht ganz oben alles Neue seitdem
    public void ShowNews(string since)
    {
        newsSince = since ?? "";
        ShowTab(8);
        FillNews();
        UpdatePend();
    }

    void BuildProfiles(Panel p)
    {
        hProf = Head(p);
        lProfInfo = Lbl(p, 36, 62, 560, 44, 9.5f, DIM, FontStyle.Regular);

        lbProf = new ListBox();
        lbProf.Location = new Point(36, 112);
        lbProf.Size = new Size(240, 132);
        lbProf.BackColor = FIELD;
        lbProf.ForeColor = Color.White;
        lbProf.BorderStyle = BorderStyle.None;
        lbProf.Font = new Font(Pal.Family, 10.5f);
        lbProf.SelectedIndexChanged += delegate { ProfShow(); };
        p.Controls.Add(lbProf);

        lProfApp = Lbl(p, 296, 108, 300, 48, 9f, DIM, FontStyle.Regular);
        cbProfApp = new ComboBox();
        cbProfApp.DropDownStyle = ComboBoxStyle.DropDownList;
        cbProfApp.Location = new Point(296, 160);
        cbProfApp.Size = new Size(300, 28);
        cbProfApp.FlatStyle = FlatStyle.Flat;
        cbProfApp.BackColor = FIELD;
        cbProfApp.ForeColor = Color.White;
        cbProfApp.DropDown += delegate { ProfFillApps(); };
        p.Controls.Add(cbProfApp);

        bProfAdd = new FlatBtn("", GREEN, Color.Black);
        bProfAdd.Location = new Point(296, 200);
        bProfAdd.Size = new Size(144, 34);
        bProfAdd.Click += delegate { ProfAdd(); };
        p.Controls.Add(bProfAdd);

        bProfDel = new FlatBtn("", FIELD, Color.White);
        bProfDel.Location = new Point(452, 200);
        bProfDel.Size = new Size(144, 34);
        bProfDel.Click += delegate { ProfDelete(); };
        p.Controls.Add(bProfDel);

        gProfEdit = Group(p, 262);
        lProfSize = Lbl(p, 36, 296, 300, 24, 10f, Color.White, FontStyle.Regular);
        slProfSize = new Slider();
        slProfSize.Minimum = 60;
        slProfSize.Maximum = 250;
        slProfSize.Location = new Point(340, 292);
        slProfSize.Size = new Size(200, 28);
        slProfSize.ValueChanged += delegate { lProfSizeVal.Text = slProfSize.Value + " %"; ProfEdit(); };
        p.Controls.Add(slProfSize);
        lProfSizeVal = Lbl(p, 548, 296, 50, 24, 10f, DIM, FontStyle.Regular);

        lProfOp = Lbl(p, 36, 336, 300, 24, 10f, Color.White, FontStyle.Regular);
        slProfOp = new Slider();
        slProfOp.Minimum = 20;
        slProfOp.Maximum = 100;
        slProfOp.Location = new Point(340, 332);
        slProfOp.Size = new Size(200, 28);
        slProfOp.ValueChanged += delegate { lProfOpVal.Text = slProfOp.Value + " %"; ProfEdit(); };
        p.Controls.Add(slProfOp);
        lProfOpVal = Lbl(p, 548, 336, 50, 24, 10f, DIM, FontStyle.Regular);

        tProfPopup = Tog(p, 376);
        tProfClick = Tog(p, 410);
        tProfVol = Tog(p, 444);
        tProfPopup.CheckedChanged += delegate { ProfEdit(); };
        tProfClick.CheckedChanged += delegate { ProfEdit(); };
        tProfVol.CheckedChanged += delegate { ProfEdit(); };

        lProfPos = Lbl(p, 36, 482, 560, 22, 9.5f, DIM, FontStyle.Regular);
        bProfPos = new FlatBtn("", FIELD, Color.White);
        bProfPos.Location = new Point(36, 508);
        bProfPos.Size = new Size(300, 32);
        bProfPos.Click += delegate { ProfSetPos(true); };
        p.Controls.Add(bProfPos);
        bProfPosClear = new FlatBtn("", FIELD, Color.White);
        bProfPosClear.Location = new Point(346, 508);
        bProfPosClear.Size = new Size(120, 32);
        bProfPosClear.Click += delegate { ProfSetPos(false); };
        p.Controls.Add(bProfPosClear);

        ProfFillApps();
        ProfRefreshList();
        ProfShow();
    }

    void ProfRefreshList()
    {
        int keep = lbProf.SelectedIndex;
        lbProf.Items.Clear();
        foreach (GameProfile g in GameProfiles.Items) lbProf.Items.Add(g.Exe);
        if (keep >= 0 && keep < lbProf.Items.Count) lbProf.SelectedIndex = keep;
    }

    // Nur Programme, die gerade offen sind und ein Fenster haben
    void ProfFillApps()
    {
        string cur = cbProfApp.Text;
        string own = Path.GetFileNameWithoutExtension(Application.ExecutablePath);
        List<string> names = new List<string>();
        try
        {
            foreach (Process pr in Process.GetProcesses())
            {
                try
                {
                    string wt = pr.MainWindowTitle;
                    string pn = pr.ProcessName;
                    if (wt.Length > 0 && !string.Equals(pn, own, StringComparison.OrdinalIgnoreCase))
                    {
                        if (string.Equals(pn, "javaw", StringComparison.OrdinalIgnoreCase) && wt.IndexOf("Minecraft", StringComparison.OrdinalIgnoreCase) >= 0)
                            pn = "javaw:Minecraft";
                        if (!names.Contains(pn)) names.Add(pn);
                    }
                }
                catch { }
                pr.Dispose();
            }
        }
        catch { }
        names.Sort(StringComparer.OrdinalIgnoreCase);
        cbProfApp.Items.Clear();
        cbProfApp.Items.AddRange(names.ToArray());
        if (cur.Length > 0) cbProfApp.Text = cur;
        if (cbProfApp.SelectedIndex < 0 && cbProfApp.Items.Count > 0) cbProfApp.SelectedIndex = 0;
    }

    // Zeigt die Werte des gewaehlten Profils
    void ProfShow()
    {
        int i = lbProf.SelectedIndex;
        bool has = i >= 0 && i < GameProfiles.Items.Count;
        profLoading = true;
        slProfSize.Enabled = has;
        slProfOp.Enabled = has;
        tProfPopup.Enabled = has;
        tProfClick.Enabled = has;
        tProfVol.Enabled = has;
        bProfPos.Enabled = has;
        bProfPosClear.Enabled = has;
        if (has)
        {
            GameProfile g = GameProfiles.Items[i];
            slProfSize.Value = Math.Max(60, Math.Min(250, g.Scale));
            slProfOp.Value = Math.Max(20, Math.Min(100, g.Opacity));
            tProfPopup.Checked = g.Popup;
            tProfClick.Checked = g.Click;
            tProfVol.Checked = g.Volume;
            lProfPos.Text = g.HasPos ? Lang.T("prof_pos", g.X, g.Y) : Lang.T("prof_pos_none");
        }
        else
        {
            slProfSize.Value = 100;
            slProfOp.Value = 70;
            tProfPopup.Checked = false;
            tProfClick.Checked = false;
            tProfVol.Checked = true;
            lProfPos.Text = Lang.T("prof_pick");
        }
        lProfSizeVal.Text = slProfSize.Value + " %";
        lProfOpVal.Text = slProfOp.Value + " %";
        profLoading = false;
    }

    void ProfEdit()
    {
        if (loading || profLoading) return;
        int i = lbProf.SelectedIndex;
        if (i < 0 || i >= GameProfiles.Items.Count) return;
        GameProfile g = GameProfiles.Items[i];
        g.Scale = slProfSize.Value;
        g.Opacity = slProfOp.Value;
        g.Popup = tProfPopup.Checked;
        g.Click = tProfClick.Checked;
        g.Volume = tProfVol.Checked;
        GameProfiles.Store();
        dirty = true;
    }

    void ProfAdd()
    {
        string n = (cbProfApp.Text ?? "").Trim();
        if (n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) n = n.Substring(0, n.Length - 4);
        if (n.Length == 0) return;
        int at = -1;
        for (int i = 0; i < GameProfiles.Items.Count; i++)
            if (string.Equals(GameProfiles.Items[i].Exe, n, StringComparison.OrdinalIgnoreCase)) at = i;
        if (at < 0)
        {
            GameProfile g = new GameProfile();
            g.Exe = n;
            g.Scale = Math.Max(60, Math.Min(250, ov.ScalePercent));
            g.Opacity = Config.Opacity;
            g.Popup = Config.Popup;
            g.Click = false;
            g.Volume = Config.Volume;
            GameProfiles.Items.Add(g);
            GameProfiles.Store();
            dirty = true;
            at = GameProfiles.Items.Count - 1;
        }
        ProfRefreshList();
        lbProf.SelectedIndex = at;
    }

    void ProfDelete()
    {
        int i = lbProf.SelectedIndex;
        if (i < 0 || i >= GameProfiles.Items.Count) return;
        GameProfiles.Items.RemoveAt(i);
        GameProfiles.Store();
        dirty = true;
        lbProf.SelectedIndex = -1;
        ProfRefreshList();
        ProfShow();
    }

    // Position des Overlays im Profil merken (oder loeschen)
    void ProfSetPos(bool set)
    {
        int i = lbProf.SelectedIndex;
        if (i < 0 || i >= GameProfiles.Items.Count) return;
        GameProfile g = GameProfiles.Items[i];
        g.X = set ? ov.Left : int.MinValue;
        g.Y = set ? ov.Top : int.MinValue;
        GameProfiles.Store();
        dirty = true;
        ProfShow();
    }

    void BuildUpdates(Panel p)
    {
        hUpd = Head(p);
        lVersion = Lbl(p, 36, 84, 560, 24, 10.5f, Color.White, FontStyle.Regular);
        lRepo = Lbl(p, 36, 112, 560, 24, 9.5f, DIM, FontStyle.Regular);
        tUpdate = Tog(p, 164);
        bCheck = new FlatBtn("", GREEN, Color.Black);
        bCheck.Location = new Point(36, 216);
        bCheck.Size = new Size(220, 40);
        bCheck.Click += delegate
        {
            lResult.Text = Lang.T("set_checking");
            ov.CheckForUpdates(delegate(string msg) { lResult.Text = msg; });
        };
        p.Controls.Add(bCheck);
        lResult = Lbl(p, 36, 270, 560, 60, 10f, Color.White, FontStyle.Regular);

        gRoll = Group(p, 344);
        lRollInfo = Lbl(p, 36, 376, 560, 40, 9f, DIM, FontStyle.Regular);
        bRollLoad = new FlatBtn("", FIELD, Color.White);
        bRollLoad.Location = new Point(36, 420);
        bRollLoad.Size = new Size(260, 34);
        bRollLoad.Click += delegate { using (VersionsForm f = new VersionsForm(ov)) f.ShowDialog(this); };
        p.Controls.Add(bRollLoad);

        gShareCode = Group(p, 466);
        bShareCode = new FlatBtn("", FIELD, Color.White);
        bShareCode.Location = new Point(36, 496);
        bShareCode.Size = new Size(260, 34);
        bShareCode.Click += delegate { ShareCodeDialog(); };
        p.Controls.Add(bShareCode);
        lShareInfo = Lbl(p, 306, 492, 290, 44, 8.5f, DIM, FontStyle.Regular);
    }

    // Einstellungen und Profile als Code teilen oder einen Code anwenden
    void ShareCodeDialog()
    {
        using (ShareCodeForm f = new ShareCodeForm())
        {
            f.ShowDialog(this);
            if (f.Applied)
            {
                bool wasLoading = loading;
                loading = true;
                LoadValues();
                loading = wasLoading;
                ProfRefreshList();
                ProfShow();
            }
        }
    }

    void BuildHelp(Panel p)
    {
        hHelp = Head(p);

        // Karte mit Discord und Links
        card = new Panel();
        card.Location = new Point(36, 72);
        card.Size = new Size(560, 158);
        card.BackColor = CARD;
        p.Controls.Add(card);

        Panel stripe = new Panel();
        stripe.Location = new Point(0, 0);
        stripe.Size = new Size(4, 158);
        stripe.BackColor = Color.FromArgb(88, 101, 242);
        card.Controls.Add(stripe);

        lCardTitle = Lbl(card, 22, 14, 520, 26, 13f, Color.White, FontStyle.Bold, CARD);
        lCardText = Lbl(card, 22, 42, 520, 22, 9.5f, DIM, FontStyle.Regular, CARD);

        bDiscord = new FlatBtn("", Color.FromArgb(88, 101, 242), Color.White);
        bDiscord.Location = new Point(22, 78);
        bDiscord.Size = new Size(200, 36);
        bDiscord.Click += delegate { Open(Contact.Discord); };
        card.Controls.Add(bDiscord);

        bGitHub = new FlatBtn("", FIELD, Color.White);
        bGitHub.Location = new Point(230, 78);
        bGitHub.Size = new Size(140, 36);
        bGitHub.Click += delegate { Open(Contact.GitHub); };
        card.Controls.Add(bGitHub);

        bIssue = new FlatBtn("", FIELD, Color.White);
        bIssue.Location = new Point(22, 118);
        bIssue.Size = new Size(200, 32);
        bIssue.Click += delegate { Open(Contact.GitHub + "/issues/new"); };
        card.Controls.Add(bIssue);

        bTour = new FlatBtn("", FIELD, Color.White);
        bTour.Location = new Point(230, 118);
        bTour.Size = new Size(200, 32);
        bTour.Click += delegate { ov.ShowWelcome(); };
        card.Controls.Add(bTour);

        bDonate = new FlatBtn("", GREEN, Color.Black);
        bDonate.Location = new Point(438, 118);
        bDonate.Size = new Size(112, 32);
        bDonate.Click += delegate { ShowDonate(); };
        card.Controls.Add(bDonate);

        lGuide = Group(p, 250);
        rtb = new RichTextBox();
        rtb.Location = new Point(36, 280);
        rtb.Size = new Size(560, 250);
        rtb.ReadOnly = true;
        rtb.BorderStyle = BorderStyle.None;
        rtb.BackColor = FIELD;
        rtb.ForeColor = Color.White;
        rtb.ScrollBars = RichTextBoxScrollBars.Vertical;
        p.Controls.Add(rtb);
    }

    static void Open(string url)
    {
        try { if (!string.IsNullOrEmpty(url)) Process.Start(url); } catch { }
    }

    // ---------- Werte, Speichern, Zuruecksetzen ----------
    void LoadValues()
    {
        cbLang.SelectedIndex = Config.Language == "de" ? 1 : 0;
        slOpacity.Value = Math.Max(20, Math.Min(100, Config.Opacity));
        lOpVal.Text = slOpacity.Value + " %";
        slSize.Value = Math.Max(60, Math.Min(250, ov.ScalePercent));
        lSizeVal.Text = slSize.Value + " %";
        tPopup.Checked = Config.Popup;
        tVolume.Checked = Config.Volume;
        tAuto.Checked = AutostartOn();
        tFollow.Checked = Config.Follow;
        tStrFile.Checked = Config.StreamFile;
        tStrWeb.Checked = Config.StreamWeb;
        tStrFmt.Text = Config.StreamFormat ?? "";
        tDodge.Checked = Config.Dodge;
        tWaves.Checked = Config.Waves;
        tBgOff.Checked = Config.BgOff;
        tPP.Checked = Config.PerPixel;
        tShuf.Checked = Config.ShufRep;
        tSafe.Checked = Config.StreamSafe;
        tSkip.Checked = Config.BlockSkip;
        tBlock.Text = (Config.BlockList ?? "").Replace("\n", "\r\n");
        slBgA.Value = Math.Max(0, Math.Min(100, Config.BgAlpha));
        lBgAVal.Text = slBgA.Value + " %";
        tToast.Checked = Config.Toast;
        tCap.Checked = Config.Capturable;
        slVolStep.Value = Math.Max(1, Math.Min(25, Config.VolStep));
        lVolStepVal.Text = slVolStep.Value + " %";
        tDiscord.Checked = Config.Discord;
        tCover.Checked = Config.DiscordCover;
        tUpdate.Checked = Config.AutoUpdate;
        tSpId.Text = Config.SpotifyId ?? "";
        for (int i = 0; i < HK; i++) hkBoxes[i].Text = Config.Hk[i];
    }

    void TakeSnapshot()
    {
        snapLang = Config.Language;
        snapOpacity = Config.Opacity;
        snapScale = ov.ScalePercent;
        snapPopup = Config.Popup;
        snapVolume = Config.Volume;
        snapDiscord = Config.Discord;
        snapCover = Config.DiscordCover;
        snapUpdate = Config.AutoUpdate;
        snapFollow = Config.Follow;
        snapStrFile = Config.StreamFile;
        snapStrWeb = Config.StreamWeb;
        snapStrFmt = Config.StreamFormat ?? "";
        snapDodge = Config.Dodge;
        snapWaves = Config.Waves;
        snapBgOff = Config.BgOff;
        snapPP = Config.PerPixel;
        snapShuf = Config.ShufRep;
        snapSafe = Config.StreamSafe;
        snapSkip = Config.BlockSkip;
        snapBlock = Config.BlockList ?? "";
        snapBgA = Config.BgAlpha;
        snapToast = Config.Toast;
        snapCap = Config.Capturable;
        snapVolStep = Config.VolStep;
        snapProfiles = Config.Profiles ?? "";
        snapSpId = Config.SpotifyId ?? "";
        for (int i = 0; i < HK; i++) snapHk[i] = Config.Hk[i];
    }

    void Revert()
    {
        Config.Language = snapLang;
        Lang.Cur = snapLang;
        Config.Opacity = snapOpacity;
        Config.Popup = snapPopup;
        Config.Volume = snapVolume;
        Config.Discord = snapDiscord;
        Config.DiscordCover = snapCover;
        Config.AutoUpdate = snapUpdate;
        Config.Follow = snapFollow;
        Config.StreamFile = snapStrFile;
        Config.StreamWeb = snapStrWeb;
        Config.StreamFormat = snapStrFmt;
        Config.Dodge = snapDodge;
        Config.Waves = snapWaves;
        Config.BgOff = snapBgOff;
        Config.PerPixel = snapPP;
        Config.ShufRep = snapShuf;
        Config.StreamSafe = snapSafe;
        Config.BlockSkip = snapSkip;
        Config.BlockList = snapBlock;
        Config.BgAlpha = snapBgA;
        Config.Toast = snapToast;
        Config.Capturable = snapCap;
        Config.VolStep = snapVolStep;
        Config.Profiles = snapProfiles;
        GameProfiles.Load();
        Config.SpotifyId = snapSpId;
        for (int i = 0; i < HK; i++) Config.Hk[i] = snapHk[i];
        ov.PreviewScale(snapScale);
        ov.ApplySettings();
        dirty = false;
    }

    void SaveAll()
    {
        Config.Save();
        SetAutostart(tAuto.Checked);
        ov.SavePosition();     // speichert auch die Groesse
        TakeSnapshot();
        dirty = false;
        lSaved.Text = "\u2713 " + Lang.T("set_saved");
        savedTimer.Stop();
        savedTimer.Start();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (dirty)
        {
            DialogResult r = MessageBox.Show(Lang.T("set_unsaved"), Lang.T("set_title"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (r == DialogResult.Cancel) { e.Cancel = true; return; }
            if (r == DialogResult.Yes) SaveAll();
            else Revert();
        }
        base.OnFormClosing(e);
    }

    void WireEvents()
    {
        cbLang.SelectedIndexChanged += delegate
        {
            if (loading) return;
            Config.Language = cbLang.SelectedIndex == 1 ? "de" : "en";
            Lang.Cur = Config.Language;
            Texts();
            Apply();
        };
        slOpacity.ValueChanged += delegate { lOpVal.Text = slOpacity.Value + " %"; if (!loading) Apply(); };
        slSize.ValueChanged += delegate { lSizeVal.Text = slSize.Value + " %"; if (!loading) { ov.PreviewScale(slSize.Value); dirty = true; } };
        tPopup.CheckedChanged += delegate { if (!loading) Apply(); };
        tVolume.CheckedChanged += delegate { if (!loading) Apply(); };
        tAuto.CheckedChanged += delegate { if (!loading) dirty = true; };
        tDiscord.CheckedChanged += delegate { if (!loading) Apply(); };
        tCover.CheckedChanged += delegate { if (!loading) Apply(); };
        tUpdate.CheckedChanged += delegate { if (!loading) Apply(); };
        tFollow.CheckedChanged += delegate { if (!loading) Apply(); };
        tStrFile.CheckedChanged += delegate { if (!loading) Apply(); };
        tStrWeb.CheckedChanged += delegate { if (!loading) Apply(); };
        tStrFmt.TextChanged += delegate { if (!loading) Apply(); };
        tDodge.CheckedChanged += delegate { if (!loading) Apply(); };
        tWaves.CheckedChanged += delegate { if (!loading) Apply(); };
        tBgOff.CheckedChanged += delegate { if (!loading) Apply(); };
        tPP.CheckedChanged += delegate { if (!loading) Apply(); };
        tShuf.CheckedChanged += delegate { if (!loading) Apply(); };
        tSafe.CheckedChanged += delegate { if (!loading) Apply(); };
        tSkip.CheckedChanged += delegate { if (!loading) Apply(); };
        tBlock.TextChanged += delegate { if (!loading) Apply(); };
        slBgA.ValueChanged += delegate { lBgAVal.Text = slBgA.Value + " %"; if (!loading) Apply(); };
        tToast.CheckedChanged += delegate { if (!loading) Apply(); };
        tCap.CheckedChanged += delegate { if (!loading) Apply(); };
        slVolStep.ValueChanged += delegate { lVolStepVal.Text = slVolStep.Value + " %"; if (!loading) Apply(); };
        tSpId.TextChanged += delegate { if (!loading) Apply(); };
        for (int i = 0; i < HK; i++) hkBoxes[i].TextChanged += delegate { if (!loading) Apply(); };
    }

    void Texts()
    {
        Text = Lang.T("set_title");
        for (int i = 0; i < TABS; i++) nav[i].Text = Lang.T(NavKeys[i]);
        lSideVer.Text = Lang.T("lbl_version", App.Version);
        bSave.Text = Lang.T("set_save");
        bClose.Text = Lang.T("set_close");

        hGeneral.Text = Lang.T("tab_general");
        gLook.Text = Lang.T("grp_look").ToUpper();
        lLang.Text = Lang.T("set_lang");
        lOpacity.Text = Lang.T("set_opacity");
        lSize.Text = Lang.T("set_size");
        bResetPos.Text = Lang.T("set_resetpos");
        gBehavior.Text = Lang.T("grp_behavior").ToUpper();
        tPopup.Text = Lang.T("set_popup");
        tVolume.Text = Lang.T("set_volume");
        tAuto.Text = Lang.T("set_auto");
        tFollow.Text = Lang.T("set_follow");
        tDodge.Text = Lang.T("set_dodge");
        tWaves.Text = Lang.T("set_waves");
        tBgOff.Text = Lang.T("set_bgoff");

        hControls.Text = Lang.T("tab_controls");
        lHint.Text = Lang.T("hk_hint");
        lVolStep.Text = Lang.T("set_volstep");
        for (int i = 0; i < HK; i++) hkLabels[i].Text = Lang.T(HkText[i]);

        hConn.Text = Lang.T("tab_connections");
        gDiscord.Text = Lang.T("grp_discord").ToUpper();
        tDiscord.Text = Lang.T("set_discord");
        tCover.Text = Lang.T("set_dccover");
        lStatus.Text = Lang.T("dc_status", DiscordRpc.Status);
        bDcRetry.Text = Lang.T("set_dc_retry");
        lDcHelp.Text = Lang.T("dc_help");
        gCap.Text = Lang.T("cap_grp").ToUpper();
        tCap.Text = Lang.T("cap_toggle");
        lCapHint.Text = Lang.T("cap_hint") + "  [" + ov.ShareDiag() + "]";
        bVolTest.Text = Lang.T("vol_test");
        gSpotify.Text = Lang.T("grp_spotify").ToUpper();
        lSpId.Text = Lang.T("set_spid");
        lSpHint.Text = Lang.T("set_spid_hint");
        bCopy.Text = Lang.T("set_copy");

        hStr.Text = Lang.T("tab_streamer");
        lStrInfo.Text = Lang.T("str_info");
        gStrFile.Text = Lang.T("str_grp_file").ToUpper();
        tStrFile.Text = Lang.T("str_file");
        lStrFmt.Text = Lang.T("str_format");
        lStrPath.Text = Lang.T("str_path", Streamer.FilePath);
        bStrFolder.Text = Lang.T("str_folder");
        gStrWeb.Text = Lang.T("str_grp_web").ToUpper();
        tStrWeb.Text = Lang.T("str_web");
        lStrUrl.Text = Streamer.Url;
        bStrCopy.Text = Lang.T("set_copy");
        lStrHint.Text = Lang.T("str_hint");

        hProf.Text = Lang.T("tab_profiles");
        lProfInfo.Text = Lang.T("prof_info");
        lProfApp.Text = Lang.T("prof_app");
        bProfAdd.Text = Lang.T("prof_add");
        bProfDel.Text = Lang.T("prof_del");
        gProfEdit.Text = Lang.T("prof_grp").ToUpper();
        lProfSize.Text = Lang.T("set_size");
        lProfOp.Text = Lang.T("prof_op");
        tProfPopup.Text = Lang.T("set_popup");
        tProfClick.Text = Lang.T("prof_click");
        tProfVol.Text = Lang.T("set_volume");
        bProfPos.Text = Lang.T("prof_pos_now");
        bProfPosClear.Text = Lang.T("prof_pos_clear");
        ProfShow();

        hDes.Text = Lang.T("tab_design");
        lDesInfo.Text = Lang.T("des_info");
        gDesToast.Text = Lang.T("des_grp_toast").ToUpper();
        tToast.Text = Lang.T("des_toast");
        lToastHint.Text = Lang.T("des_toast_hint");
        gDesTrans.Text = Lang.T("des_trans_grp").ToUpper();
        tPP.Text = Lang.T("des_pp");
        lBgA.Text = Lang.T("des_bga");
        lPPHint.Text = Lang.T("des_pp_hint");
        gDesBtn.Text = Lang.T("des_grp_btn").ToUpper();
        tShuf.Text = Lang.T("set_shuf");
        lShufHint.Text = Lang.T("shuf_hint");
        hSafe.Text = Lang.T("tab_safe");
        lSafeInfo.Text = Lang.T("safe_info");
        gSafe.Text = Lang.T("safe_grp").ToUpper();
        tSafe.Text = Lang.T("safe_toggle");
        lBlock.Text = Lang.T("safe_list");
        tSkip.Text = Lang.T("safe_skip");
        lSafeHint.Text = Lang.T("safe_hint");
        hNews.Text = Lang.T("tab_news");
        lNewsVer.Text = Lang.T("news_ver");
        bPend.Text = Lang.T("upd_now");
        bPendLater.Text = Lang.T("upd_later");
        bNewsDonate.Text = Lang.T("set_donate");
        lNewsDisc.Text = Lang.T("disclaimer_long");
        RefreshNewsPanel();
        lSearch.Text = Lang.T("srch_label");
        hHome.Text = Lang.T("tab_home");
        string[] tk = { "tile_popup", "tile_dodge", "tile_waves", "tile_follow", "tile_toast", "tile_bg" };
        for (int ti = 0; ti < tiles.Count && ti < tk.Length; ti++)
        {
            tiles[ti].Title = Lang.T(tk[ti]);
            tiles[ti].OnText = Lang.T("tile_on");
            tiles[ti].OffText = Lang.T("tile_off");
            tiles[ti].Invalidate();
        }
        bHeroToggle.Text = Lang.T(ov.Visible ? "home_hide" : "home_show");
        Text = Lang.T("win_settings");
        bTopDon.Text = Lang.T("set_donate");
        bTopTour.Text = Lang.T("tr_btn");
        if (tSearch.IsHandleCreated) SetCue();
        if (lNewsHead != null) lNewsHead.Text = Lang.T("news_head").ToUpper();
        bReset.Text = Lang.T("reset_btn");

        hUpd.Text = Lang.T("tab_updates");
        gRoll.Text = Lang.T("roll_grp").ToUpper();
        lRollInfo.Text = Lang.T("roll_info");
        bRollLoad.Text = Lang.T("roll_open");
        gShareCode.Text = Lang.T("share_grp").ToUpper();
        bShareCode.Text = Lang.T("share_open");
        lShareInfo.Text = Lang.T("share_short");
        lVersion.Text = Lang.T("set_version", App.Version);
        lRepo.Text = Updater.Configured ? Lang.T("set_repo", Updater.Repo) : Lang.T("set_norepo");
        tUpdate.Text = Lang.T("set_update");
        bCheck.Text = Lang.T("set_check");

        hHelp.Text = Lang.T("tab_help");
        lCardTitle.Text = Lang.T("help_card_title");
        lCardText.Text = Contact.HasDiscord ? Lang.T("help_card_text") : Lang.T("set_nodiscord");
        bDiscord.Text = Lang.T("set_discord_btn");
        bDiscord.Visible = Contact.HasDiscord;
        bGitHub.Text = Lang.T("set_github_btn");
        bGitHub.Visible = Contact.GitHub.Length > 0;
        bGitHub.Location = new Point(Contact.HasDiscord ? 230 : 22, 78);
        bIssue.Text = Lang.T("set_issue");
        bIssue.Visible = Contact.GitHub.Length > 0;
        bTour.Text = Lang.T("set_tour");
        bDonate.Text = Lang.T("set_donate");
        bDonate.Visible = Contact.HasDonate;
        lGuide.Text = Lang.T("set_guide").ToUpper();
        FillGuide();
    }

    // Anleitung: Ueberschriften ("## ...") gruen und fett, Text normal
    void FillGuide()
    {
        rtb.Clear();
        foreach (string raw in Lang.T("help_text").Split('\n'))
        {
            string line = raw.TrimEnd('\r');
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;
            if (line.StartsWith("## "))
            {
                rtb.SelectionFont = new Font(Pal.Family, 10.5f, FontStyle.Bold);
                rtb.SelectionColor = GREEN;
                rtb.SelectedText = line.Substring(3) + "\n";
            }
            else
            {
                rtb.SelectionFont = new Font(Pal.Family, 9.5f, FontStyle.Regular);
                rtb.SelectionColor = Color.FromArgb(215, 215, 215);
                rtb.SelectedText = line + "\n";
            }
        }
        if (Contact.HasDonate)
        {
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;
            rtb.SelectionFont = new Font(Pal.Family, 10.5f, FontStyle.Bold);
            rtb.SelectionColor = GREEN;
            rtb.SelectedText = "\n" + Lang.T("donate_head") + "\n";
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;
            rtb.SelectionFont = new Font(Pal.Family, 9.5f, FontStyle.Regular);
            rtb.SelectionColor = Color.FromArgb(215, 215, 215);
            rtb.SelectedText = Lang.T("donate_text") + "\n";
        }
        rtb.Select(0, 0);
    }

    // Werte uebernehmen (Vorschau), gespeichert wird erst mit "Speichern"
    void Apply()
    {
        Config.Opacity = slOpacity.Value;
        Config.Popup = tPopup.Checked;
        Config.Volume = tVolume.Checked;
        Config.Discord = tDiscord.Checked;
        Config.DiscordCover = tCover.Checked;
        Config.AutoUpdate = tUpdate.Checked;
        Config.Follow = tFollow.Checked;
        Config.StreamFile = tStrFile.Checked;
        Config.StreamWeb = tStrWeb.Checked;
        Config.StreamFormat = tStrFmt.Text;
        Config.Dodge = tDodge.Checked;
        Config.Waves = tWaves.Checked;
        Config.BgOff = tBgOff.Checked;
        Config.PerPixel = tPP.Checked;
        Config.ShufRep = tShuf.Checked;
        Config.StreamSafe = tSafe.Checked;
        Config.BlockSkip = tSkip.Checked;
        Config.BlockList = tBlock.Text.Replace("\r\n", "\n");
        Config.BgAlpha = slBgA.Value;
        Config.Toast = tToast.Checked;
        Config.Capturable = tCap.Checked;
        Config.VolStep = slVolStep.Value;
        Config.SpotifyId = tSpId.Text.Trim();
        for (int i = 0; i < HK; i++) Config.Hk[i] = hkBoxes[i].Text;
        dirty = true;
        ov.ApplySettings();
    }

    static bool AutostartOn()
    {
        try
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
                return k != null && k.GetValue("SpotifyOverlay") != null;
        }
        catch { return false; }
    }

    static void SetAutostart(bool on)
    {
        try
        {
            using (RegistryKey k = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))
            {
                if (on) k.SetValue("SpotifyOverlay", "\"" + Application.ExecutablePath + "\"");
                else k.DeleteValue("SpotifyOverlay", false);
            }
        }
        catch { }
    }
}
