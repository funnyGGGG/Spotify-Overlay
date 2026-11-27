// Spotify Overlay - funny.games
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

// Spenden-Fenster: freundlich, freiwillig, mit einem Knopf pro Betrag
class DonateForm : Form
{
    static readonly Color BG = Color.FromArgb(24, 24, 24);
    static readonly Color FIELD = Color.FromArgb(40, 40, 40);
    static readonly Color GREEN = Color.FromArgb(29, 185, 84);

    public DonateForm(List<KeyValuePair<string, string>> links)
    {
        Text = Lang.T("set_donate");
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = BG;
        int w = 400;
        int y = 20;

        Label head = new Label();
        head.Text = Lang.T("donate_head");
        head.ForeColor = GREEN;
        head.BackColor = BG;
        head.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        head.Location = new Point(24, y);
        head.Size = new Size(w - 48, 30);
        Controls.Add(head);
        y += 38;

        Label info = new Label();
        info.Text = Lang.T("donate_text");
        info.ForeColor = Color.FromArgb(190, 190, 190);
        info.BackColor = BG;
        info.Font = new Font("Segoe UI", 9.5f);
        info.Location = new Point(24, y);
        info.Size = new Size(w - 48, 58);
        Controls.Add(info);
        y += 68;

        foreach (KeyValuePair<string, string> d in links)
        {
            string url = d.Value;
            FlatBtn b = new FlatBtn(d.Key, FIELD, Color.White);
            b.Location = new Point(24, y);
            b.Size = new Size(w - 48, 40);
            b.Click += delegate { try { Process.Start(url); } catch { } };
            Controls.Add(b);
            y += 48;
        }

        y += 6;
        FlatBtn close = new FlatBtn(Lang.T("set_close"), BG, Color.FromArgb(170, 170, 170));
        close.Location = new Point(24, y);
        close.Size = new Size(w - 48, 36);
        close.Click += delegate { Close(); };
        Controls.Add(close);
        y += 46;
        ClientSize = new Size(w, y);
    }
}
