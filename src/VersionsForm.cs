// Spotify Overlay - funny.games
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

// Menue zum Wechseln der Version: alle letzten Versionen mit einem Knopf zum Installieren
class VersionsForm : Form
{
    static readonly Color BG = Color.FromArgb(24, 24, 24);
    static readonly Color FIELD = Color.FromArgb(40, 40, 40);
    static readonly Color GREEN = Color.FromArgb(29, 185, 84);

    Overlay ov;
    Panel list;
    Label status;

    public VersionsForm(Overlay o)
    {
        ov = o;
        Text = Lang.T("roll_title");
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        BackColor = BG;
        ClientSize = new Size(440, 440);

        Label head = new Label();
        head.Text = Lang.T("roll_title");
        head.ForeColor = GREEN;
        head.BackColor = BG;
        head.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        head.Location = new Point(20, 16);
        head.Size = new Size(400, 30);
        Controls.Add(head);

        status = new Label();
        status.Text = Lang.T("set_checking");
        status.ForeColor = Color.FromArgb(190, 190, 190);
        status.BackColor = BG;
        status.Font = new Font("Segoe UI", 9.5f);
        status.Location = new Point(20, 50);
        status.Size = new Size(400, 40);
        Controls.Add(status);

        list = new Panel();
        list.Location = new Point(20, 96);
        list.Size = new Size(400, 290);
        list.BackColor = BG;
        list.AutoScroll = true;
        Controls.Add(list);

        FlatBtn close = new FlatBtn(Lang.T("set_close"), FIELD, Color.White);
        close.Location = new Point(20, 396);
        close.Size = new Size(400, 36);
        close.Click += delegate { Close(); };
        Controls.Add(close);

        ThreadPool.QueueUserWorkItem(delegate
        {
            List<UpdateInfo> l = null;
            try { if (Updater.Configured) l = Updater.Recent(); }
            catch { }
            try { BeginInvoke(new Action(delegate { Fill(l); })); }
            catch { }
        });
    }

    void Fill(List<UpdateInfo> l)
    {
        if (l == null || l.Count == 0) { status.Text = Lang.T("upd_fail"); return; }
        status.Text = Lang.T("roll_info");
        int y = 0;
        foreach (UpdateInfo u in l)
        {
            UpdateInfo item = u;
            bool cur = item.Ver == Updater.Current;

            Label v = new Label();
            v.Text = item.Ver.ToString() + (cur ? "   (" + Lang.T("roll_current") + ")" : "");
            v.ForeColor = cur ? GREEN : Color.White;
            v.BackColor = BG;
            v.Font = new Font("Segoe UI", 11f, cur ? FontStyle.Bold : FontStyle.Regular);
            v.Location = new Point(0, y + 7);
            v.Size = new Size(250, 24);
            list.Controls.Add(v);

            FlatBtn b = new FlatBtn(cur ? Lang.T("roll_current") : Lang.T("roll_install"), cur ? FIELD : GREEN, cur ? Color.White : Color.Black);
            b.Enabled = !cur;
            b.Location = new Point(256, y);
            b.Size = new Size(124, 34);
            b.Click += delegate
            {
                UpdateForm f = new UpdateForm(ov, item, false);
                f.SetRollback();
                f.Show();
                Close();
            };
            list.Controls.Add(b);
            y += 44;
        }
    }
}
