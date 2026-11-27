// Spotify Overlay - funny.games
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

// "Was ist neu"-Archiv: liest CHANGELOG.md (wird beim Bauen eingebettet) und gibt es in der gewaehlten Sprache aus
static class Changelog
{
    static string[] lines;

    static string[] Lines()
    {
        if (lines == null)
        {
            string t = "";
            try
            {
                using (Stream rs = Assembly.GetExecutingAssembly().GetManifestResourceStream("CHANGELOG.md"))
                {
                    if (rs != null)
                        using (StreamReader r = new StreamReader(rs)) t = r.ReadToEnd();
                }
            }
            catch { }
            lines = t.Replace("\r", "").Split('\n');
        }
        return lines;
    }

    public static List<string> Versions()
    {
        List<string> v = new List<string>();
        foreach (string l in Lines())
            if (l.StartsWith("## ")) v.Add(l.Substring(3).Trim());
        return v;
    }

    public static string Section(string version, string lang)
    {
        string tag = lang == "de" ? "- **DE:** " : "- **EN:** ";
        StringBuilder sb = new StringBuilder();
        bool inSec = false;
        foreach (string l in Lines())
        {
            if (l.StartsWith("## ")) { inSec = l.Substring(3).Trim() == version; continue; }
            if (inSec && l.StartsWith(tag))
                sb.Append("\u2022 ").Append(l.Substring(tag.Length).Replace("**", "")).Append("\n\n");
        }
        return sb.ToString().Trim().Replace("\n", "\r\n");
    }
}
