// Spotify Overlay - funny.games
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

// Die Spenden-Links stehen in assets/donate.txt (wird beim Bauen eingebettet), eine Zeile pro Link: Name|https://...
// Zeilen mit DEIN-LINK werden ignoriert.
static class DonateData
{
    static string Read()
    {
        try
        {
            using (Stream rs = Assembly.GetExecutingAssembly().GetManifestResourceStream("donate.txt"))
            {
                if (rs != null)
                    using (StreamReader r = new StreamReader(rs)) return r.ReadToEnd().Trim();
            }
        }
        catch { }
        return "";
    }

    public static List<KeyValuePair<string, string>> Links()
    {
        List<KeyValuePair<string, string>> l = new List<KeyValuePair<string, string>>();
        foreach (string raw in Read().Split('\n'))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.Contains("DEIN-LINK")) continue;
            string name = "", url = line;
            int bar = line.IndexOf('|');
            if (bar > 0)
            {
                name = line.Substring(0, bar).Trim();
                url = line.Substring(bar + 1).Trim();
            }
            if (!url.StartsWith("http")) continue;
            if (name.Length == 0)
            {
                try { name = new Uri(url).Host; }
                catch { name = url; }
            }
            l.Add(new KeyValuePair<string, string>(name, url));
        }
        return l;
    }
}
