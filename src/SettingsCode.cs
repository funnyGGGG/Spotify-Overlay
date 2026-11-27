// Spotify Overlay - funny.games
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

// Einstellungen und Spiel-Profile als Code teilen. Anmeldedaten, Client-ID und Tastenkuerzel sind nicht dabei.
static class SettingsCode
{
    static readonly string[] Keys = new string[] {
        "Opacity", "Scale", "Popup", "Volume", "Follow", "Dodge", "Waves", "BgOff", "Toast", "PerPixel", "BgAlpha",
        "ShufRep", "VolStep", "StreamFile", "StreamWeb", "StreamFormat", "Discord", "DiscordCover",
        "StreamSafe", "BlockList", "BlockSkip", "Capturable", "Profiles" };

    static string B(bool v) { return v ? "1" : "0"; }
    static bool IsOn(string v) { return v == "1"; }

    static int N(string v, int def, int lo, int hi)
    {
        int n;
        if (!int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) n = def;
        return n < lo ? lo : (n > hi ? hi : n);
    }

    static string Get(string k)
    {
        switch (k)
        {
            case "Opacity": return Config.Opacity.ToString(CultureInfo.InvariantCulture);
            case "Scale": return Config.Scale.ToString(CultureInfo.InvariantCulture);
            case "Popup": return B(Config.Popup);
            case "Volume": return B(Config.Volume);
            case "Follow": return B(Config.Follow);
            case "Dodge": return B(Config.Dodge);
            case "Waves": return B(Config.Waves);
            case "BgOff": return B(Config.BgOff);
            case "Toast": return B(Config.Toast);
            case "PerPixel": return B(Config.PerPixel);
            case "BgAlpha": return Config.BgAlpha.ToString(CultureInfo.InvariantCulture);
            case "ShufRep": return B(Config.ShufRep);
            case "VolStep": return Config.VolStep.ToString(CultureInfo.InvariantCulture);
            case "StreamFile": return B(Config.StreamFile);
            case "StreamWeb": return B(Config.StreamWeb);
            case "StreamFormat": return Config.StreamFormat ?? "";
            case "Discord": return B(Config.Discord);
            case "DiscordCover": return B(Config.DiscordCover);
            case "StreamSafe": return B(Config.StreamSafe);
            case "BlockList": return Config.BlockList ?? "";
            case "BlockSkip": return B(Config.BlockSkip);
            case "Capturable": return B(Config.Capturable);
            case "Profiles": return Config.Profiles ?? "";
        }
        return "";
    }

    static void Set(string k, string v)
    {
        switch (k)
        {
            case "Opacity": Config.Opacity = N(v, 70, 20, 100); break;
            case "Scale": Config.Scale = N(v, 100, 60, 250); break;
            case "Popup": Config.Popup = IsOn(v); break;
            case "Volume": Config.Volume = IsOn(v); break;
            case "Follow": Config.Follow = IsOn(v); break;
            case "Dodge": Config.Dodge = IsOn(v); break;
            case "Waves": Config.Waves = IsOn(v); break;
            case "BgOff": Config.BgOff = IsOn(v); break;
            case "Toast": Config.Toast = IsOn(v); break;
            case "PerPixel": Config.PerPixel = IsOn(v); break;
            case "BgAlpha": Config.BgAlpha = N(v, 100, 0, 100); break;
            case "ShufRep": Config.ShufRep = IsOn(v); break;
            case "VolStep": Config.VolStep = N(v, 5, 1, 25); break;
            case "StreamFile": Config.StreamFile = IsOn(v); break;
            case "StreamWeb": Config.StreamWeb = IsOn(v); break;
            case "StreamFormat": Config.StreamFormat = v; break;
            case "Discord": Config.Discord = IsOn(v); break;
            case "DiscordCover": Config.DiscordCover = IsOn(v); break;
            case "StreamSafe": Config.StreamSafe = IsOn(v); break;
            case "BlockList": Config.BlockList = v; break;
            case "BlockSkip": Config.BlockSkip = IsOn(v); break;
            case "Capturable": Config.Capturable = IsOn(v); break;
            case "Profiles": Config.Profiles = v; break;
        }
    }

    public static string Make()
    {
        StringBuilder sb = new StringBuilder();
        foreach (string k in Keys)
            sb.Append(Uri.EscapeDataString(k)).Append('=').Append(Uri.EscapeDataString(Get(k))).Append('&');
        return "SO2:" + Convert.ToBase64String(Encoding.UTF8.GetBytes(sb.ToString()));
    }

    public static bool Apply(string code, out string error)
    {
        error = "";
        try
        {
            code = (code ?? "").Trim();
            if (!code.StartsWith("SO2:")) { error = "bad"; return false; }
            string text = Encoding.UTF8.GetString(Convert.FromBase64String(code.Substring(4)));
            int n = 0;
            foreach (string pair in text.Split('&'))
            {
                int eq = pair.IndexOf('=');
                if (eq <= 0) continue;
                string k = Uri.UnescapeDataString(pair.Substring(0, eq));
                string v = Uri.UnescapeDataString(pair.Substring(eq + 1));
                if (Array.IndexOf(Keys, k) < 0) continue;
                Set(k, v);
                n++;
            }
            if (n == 0) { error = "bad"; return false; }
            GameProfiles.Load();
            Config.Save();
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }
}

// Fenster zum Teilen: Code erzeugen (und kopieren) oder einen fremden Code anwenden
class ShareCodeForm : Form
{
    static readonly Color BG = Color.FromArgb(24, 24, 24);
    static readonly Color FIELD = Color.FromArgb(40, 40, 40);
    static readonly Color GREEN = Color.FromArgb(29, 185, 84);

    TextBox box;
    Label status;
    public bool Applied = false;

    public ShareCodeForm()
    {
        Text = Lang.T("share_title");
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = BG;
        ClientSize = new Size(480, 340);

        Label info = new Label();
        info.Text = Lang.T("share_info");
        info.ForeColor = Color.FromArgb(190, 190, 190);
        info.BackColor = BG;
        info.Font = new Font("Segoe UI", 9.5f);
        info.Location = new Point(20, 16);
        info.Size = new Size(440, 58);
        Controls.Add(info);

        box = new TextBox();
        box.Multiline = true;
        box.ScrollBars = ScrollBars.Vertical;
        box.Location = new Point(20, 82);
        box.Size = new Size(440, 120);
        box.BackColor = FIELD;
        box.ForeColor = Color.White;
        box.BorderStyle = BorderStyle.None;
        box.Font = new Font("Consolas", 9f);
        Controls.Add(box);

        status = new Label();
        status.ForeColor = GREEN;
        status.BackColor = BG;
        status.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        status.Location = new Point(20, 262);
        status.Size = new Size(440, 22);
        Controls.Add(status);

        FlatBtn make = new FlatBtn(Lang.T("share_make"), GREEN, Color.Black);
        make.Location = new Point(20, 212);
        make.Size = new Size(215, 38);
        make.Click += delegate
        {
            box.Text = SettingsCode.Make();
            try { Clipboard.SetText(box.Text); }
            catch { }
            status.Text = Lang.T("share_copied");
        };
        Controls.Add(make);

        FlatBtn apply = new FlatBtn(Lang.T("share_apply"), FIELD, Color.White);
        apply.Location = new Point(245, 212);
        apply.Size = new Size(215, 38);
        apply.Click += delegate
        {
            string err;
            if (SettingsCode.Apply(box.Text, out err)) { Applied = true; status.Text = Lang.T("share_done"); }
            else status.Text = Lang.T("share_bad");
        };
        Controls.Add(apply);

        FlatBtn close = new FlatBtn(Lang.T("set_close"), BG, Color.FromArgb(170, 170, 170));
        close.Location = new Point(20, 296);
        close.Size = new Size(440, 34);
        close.Click += delegate { Close(); };
        Controls.Add(close);
    }
}
