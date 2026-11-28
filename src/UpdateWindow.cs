// Spotify Overlay - funny.games
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

// Fenster, das ein Update anzeigt, herunterlaedt und startet
class UpdateForm : Form
{
    static readonly Color BG = Color.FromArgb(24, 24, 24);

    Overlay ov;
    UpdateInfo info;
    Label lTitle, lVer, lStatus;
    TextBox tNotes;
    Bar bar;
    FlatBtn bNow, bLater;
    bool busy = false;
    bool rollback = false;

    public UpdateForm(Overlay overlay, UpdateInfo update, bool startNow)
    {
        ov = overlay;
        info = update;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(480, 384);
        BackColor = BG;
        ForeColor = Color.White;
        Text = "Spotify Overlay";
        TopMost = true;
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

        Panel head = new Panel();
        head.Location = new Point(0, 0);
        head.Size = new Size(480, 84);
        head.BackColor = Color.FromArgb(32, 32, 32);
        Controls.Add(head);

        Panel accent = new Panel();
        accent.Location = new Point(0, 84);
        accent.Size = new Size(480, 3);
        accent.BackColor = Color.FromArgb(29, 185, 84);
        Controls.Add(accent);

        PictureBox logo = new PictureBox();
        logo.Location = new Point(20, 16);
        logo.Size = new Size(52, 52);
        logo.SizeMode = PictureBoxSizeMode.Zoom;
        logo.BackColor = head.BackColor;
        logo.Image = Logo();
        head.Controls.Add(logo);

        lTitle = new Label();
        lTitle.Text = Lang.T("upd_title");
        lTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
        lTitle.ForeColor = Color.FromArgb(29, 185, 84);
        lTitle.Location = new Point(86, 12);
        lTitle.Size = new Size(380, 34);
        head.Controls.Add(lTitle);

        lVer = new Label();
        lVer.Text = Lang.T("upd_versions", App.Version, info.Ver.ToString());
        lVer.Font = new Font("Segoe UI", 10.5f);
        lVer.ForeColor = Color.FromArgb(190, 190, 190);
        lVer.Location = new Point(88, 48);
        lVer.Size = new Size(380, 24);
        head.Controls.Add(lVer);

        tNotes = new TextBox();
        tNotes.Multiline = true;
        tNotes.ReadOnly = true;
        tNotes.ScrollBars = ScrollBars.Vertical;
        tNotes.Location = new Point(22, 104);
        tNotes.Size = new Size(436, 160);
        tNotes.BackColor = Color.FromArgb(34, 34, 34);
        tNotes.ForeColor = Color.White;
        tNotes.BorderStyle = BorderStyle.None;
        string notesText = string.IsNullOrEmpty(info.Notes) ? "" : Lang.T("upd_notes") + ":\r\n" + Changelog.FromNotes(info.Notes, Lang.Cur);
        if (Contact.HasDonate)
            notesText += (notesText.Length > 0 ? "\r\n\r\n" : "") + Lang.T("donate_update");
        tNotes.Text = notesText;
        Controls.Add(tNotes);

        lStatus = new Label();
        lStatus.Location = new Point(22, 274);
        lStatus.Size = new Size(436, 22);
        lStatus.ForeColor = Color.FromArgb(190, 190, 190);
        Controls.Add(lStatus);

        bar = new Bar();
        bar.Location = new Point(22, 302);
        bar.Size = new Size(436, 8);
        Controls.Add(bar);

        bLater = new FlatBtn(Lang.T("upd_later"), Color.FromArgb(40, 40, 40), Color.White);
        bLater.Location = new Point(206, 332);
        bLater.Click += delegate { Close(); };
        Controls.Add(bLater);

        bNow = new FlatBtn(Lang.T("upd_now"), Color.FromArgb(29, 185, 84), Color.Black);
        bNow.Location = new Point(336, 332);
        bNow.Click += delegate { Start(); };
        Controls.Add(bNow);

        if (Contact.HasDonate)
        {
            FlatBtn bDonate = new FlatBtn(Lang.T("set_donate"), Color.FromArgb(40, 40, 40), Color.FromArgb(29, 185, 84));
            bDonate.Location = new Point(22, 332);
            bDonate.Size = new Size(140, 34);
            bDonate.Click += delegate { using (DonateForm f = new DonateForm(Contact.DonateLinks())) f.ShowDialog(this); };
            Controls.Add(bDonate);
        }

        if (startNow) Shown += delegate { Start(); };
    }

    static Image Logo()
    {
        try
        {
            using (System.IO.Stream rs = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("cover.png"))
            {
                if (rs != null) return new Bitmap(rs);
            }
        }
        catch { }
        return null;
    }

    // Fuer "Version wechseln": gleiche Abfolge wie beim Update, aber mit einer aelteren oder anderen Version
    public void SetRollback()
    {
        rollback = true;
        lTitle.Text = Lang.T("roll_title");
        bNow.Text = Lang.T("roll_now");
        lStatus.Text = Lang.T("roll_note");
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (busy) e.Cancel = true;   // waehrend des Herunterladens nicht schliessen
        base.OnFormClosing(e);
    }

    void Start()
    {
        if (busy) return;
        busy = true;
        bNow.Enabled = false;
        bLater.Enabled = false;
        string file = Updater.TempFile();

        WebClient wc = new WebClient();
        wc.Headers[HttpRequestHeader.UserAgent] = "SpotifyOverlay";
        wc.DownloadProgressChanged += delegate(object s, DownloadProgressChangedEventArgs e)
        {
            bar.Value = e.ProgressPercentage;
            lStatus.Text = Lang.T("upd_down", e.ProgressPercentage);
        };
        wc.DownloadFileCompleted += delegate(object s, AsyncCompletedEventArgs e)
        {
            wc.Dispose();
            if (e.Error != null)
            {
                busy = false;
                lStatus.Text = Lang.T("pl_err", e.Error.Message);
                bLater.Enabled = true;
                bNow.Enabled = true;
                return;
            }
            bar.Value = 100;
            lStatus.Text = Lang.T("upd_inst");
            if (rollback)
            {
                // damit die gewaehlte Version bleibt, wird die automatische Update-Suche ausgeschaltet
                Config.AutoUpdate = false;
                Config.Save();
            }
            try { Process.Start(file, "/update"); } catch { }
            busy = false;
            ov.ExitAll();
        };
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
        wc.DownloadFileAsync(new Uri(info.Url), file);
    }
}
