// Spotify Overlay - funny.games
using System.Collections.Generic;

// Alle Texte in Englisch (Standard) und Deutsch
static class Lang
{
    public static string Cur = "en";
    static Dictionary<string, string[]> t = new Dictionary<string, string[]>();

    static void A(string key, string en, string de)
    {
        t[key] = new string[] { en, de };
    }

    static Lang()
    {
        // Overlay
        A("idle", "Nothing playing", "Nichts wird abgespielt");
        A("notStarted", "Spotify is not running", "Spotify nicht gestartet");
        A("tray_toggle", "Show / hide overlay", "Overlay ein-/ausblenden");
        A("tray_settings", "Settings", "Einstellungen");
        A("tray_update", "Check for updates", "Nach Updates suchen");
        A("tray_exit", "Quit completely", "Komplett beenden");
        A("upd_new", "Update {0} found - installing...", "Update {0} gefunden - wird installiert...");
        A("upd_avail", "Update {0} is available", "Update {0} ist verfügbar");
        A("upd_none", "You are up to date", "Du bist auf dem neuesten Stand");
        A("upd_fail", "Update check failed", "Update-Suche fehlgeschlagen");
        A("dc_paused", "Paused", "Pausiert");
        A("upd_norepo", "No update repository set", "Kein Update-Repository eingestellt");
        A("dc_status", "Discord status: {0}", "Discord-Status: {0}");
        A("set_keys", "Keybinds (work in games too)", "Tastenkürzel (funktionieren auch im Spiel)");
        A("hk_volup", "Volume up (Spotify only)", "Lauter (nur Spotify)");
        A("hk_voldown", "Volume down (Spotify only)", "Leiser (nur Spotify)");
        A("hk_next", "Next song", "Nächster Song");
        A("hk_prev", "Previous song", "Vorheriger Song");
        A("hk_play", "Play / pause", "Play / Pause");
        A("hk_toggle", "Show / hide overlay", "Overlay ein-/ausblenden");
        A("hk_hint", "Click a box and press any key (with or without Ctrl/Alt/Shift). Backspace clears it.", "In ein Feld klicken und eine beliebige Taste drücken (mit oder ohne Strg/Alt/Umschalt). Rücktaste löscht.");
        // neu in 1.7
        A("ad_title", "Advertisement", "Werbung");
        A("tray_playlists", "Playlists", "Playlists");
        A("set_spid", "Spotify Client ID (for playlists)", "Spotify-Client-ID (für Playlists)");
        A("set_spid_hint", "Redirect URI for your Spotify app: http://127.0.0.1:8898/callback", "Redirect URI für deine Spotify-App: http://127.0.0.1:8898/callback");
        A("set_help", "Help / Tutorial", "Hilfe / Anleitung");
        A("help_title", "Help / Tutorial", "Hilfe / Anleitung");
        A("help_text", "## Move and resize\nDrag the overlay with the mouse. Drag the small grip in the bottom-right corner to resize it. In the settings you can also use the Size slider and reset the position.\n\n## Controls\nThe buttons (previous, play/pause, next) control only Spotify, even if a YouTube video is open. Click or drag the progress bar to skip. The slider changes only Spotify's volume.\n\n## Lyrics\nThe lyrics button opens a window with the lyrics of the current song and follows the song line by line. Click it again to close. The lyrics are looked up online at lrclib.net when the window is open.\n\n## Playlists\nThe list button shows your Spotify playlists. Setup: 1. Open developer.spotify.com/dashboard and create an app. 2. Add the Redirect URI http://127.0.0.1:8898/callback 3. Copy the Client ID into Settings -> Connections. 4. Click the list button and choose Connect. Without Spotify Premium the playlist is opened in Spotify and you press play there. You can also skip the setup: in the playlist window click Add link after copying a playlist link in Spotify.\n\n## Discord activity\nSwitch it on in Settings -> Connections. Discord then shows the song, the cover and how long it runs. It shows Paused when you pause. The Discord desktop app must be running and Display current activity must be on.\n\n## Keybinds\nSettings -> Controls. Click a box and press the keys. Any key works. Keys without Ctrl/Alt/Shift are taken away from all other programs while the overlay runs, so choose carefully.\n\n## Click-through mode\nMakes the overlay invisible to the mouse, so clicks in the game do not hit it. Set a keybind or use the tray menu. An orange frame shows that it is on.\n\n## Taskbar and tray\nThe overlay has its own taskbar button. Click it to show / hide. Right-click it and choose Close to quit. The tray menu has Quit completely.\n\n## Ads\nDuring ads the overlay shows Advertisement and the ad picture if Spotify provides it.\n\n## Transparency\nSettings -> Look -> Transparency. \"Advanced transparency\" (restart needed) lets the background be more see-through than text and cover. \"Hide the background\" in General makes the background invisible.\n\n## Search and reset\nIn the settings you can search for a function in the left bar and jump to it. The button Reset tab only resets the tab you are on.\n\n## Shuffle and repeat\nSettings -> Look -> Buttons. Two small buttons next to the volume slider for shuffle and repeat.\n\n## What's new and sharing\nSettings -> What's new lists every version. Settings -> Updates -> Share settings turns your settings and game profiles into a code you can send to friends.\n\n## Switch version\nSettings -> Updates -> Switch version. Load the list of versions, pick one and install it. Automatic updates are switched off so the version stays.\n\n## Song change animation\nSettings -> Look. For a new song a small card with cover, title and artist slides in at the bottom right for a few seconds.\n\n## Screen sharing\nSettings -> Connections. The overlay, the lyrics window and the settings show up as windows in Discord and OBS. For OBS you can also use the web page from Settings -> Streamer, with ?lyrics=1 for lyrics or /lyrics for lyrics only.\n\n## Stream safe\nSettings -> Stream safe. Songs from your list are hidden in the stream (OBS page and text file) and can be skipped automatically.\n\n## Game profiles\nSettings -> Game profiles. Add a program (for example RobloxPlayerBeta, or javaw:Minecraft for Minecraft Java) and choose size, opacity, popup mode, click-through and position for it. The overlay uses the profile while that program is in front and goes back to normal when you leave. In the Settings window you always see the normal values.\n\n## Dodge mode and mini waves\nSettings -> General. Dodge mode makes the overlay almost see-through while the mouse is over it, so it never blocks a crosshair or a button. Mini waves are small bars that move with the loudness of Spotify (they need the volume slider). \"Hide the background\" makes the dark background invisible so only text, cover and buttons stay; click and drag on the text or cover then.\n\n## Streamer\nSettings -> Streamer. Writes the current song to a text file and offers a web page for OBS (Browser source). Everything stays on your PC.\n\n## Follow Spotify\nSettings -> General -> Follow Spotify. The overlay appears when Spotify starts and hides when Spotify is closed.\n\n## Updates\nThe app checks GitHub for new versions and offers to install them.", "## Verschieben und Größe\nDas Overlay mit der Maus ziehen. Die kleine Ecke unten rechts ändert die Größe. In den Einstellungen gibt es auch einen Größen-Regler und die Position lässt sich zurücksetzen.\n\n## Steuerung\nDie Tasten (Zurück, Play/Pause, Weiter) steuern nur Spotify, auch wenn ein YouTube-Video offen ist. Auf den Fortschrittsbalken klicken oder ziehen zum Vorspulen. Der Regler ändert nur die Lautstärke von Spotify.\n\n## Songtext\nDer Songtext-Button öffnet ein Fenster mit dem Text des aktuellen Songs und folgt dem Lied Zeile für Zeile. Nochmal klicken schließt es. Der Text wird bei geöffnetem Fenster online bei lrclib.net gesucht.\n\n## Playlists\nDer Listen-Button zeigt deine Spotify-Playlists. Einrichten: 1. developer.spotify.com/dashboard öffnen und eine App erstellen. 2. Die Redirect URI http://127.0.0.1:8898/callback eintragen. 3. Die Client ID unter Einstellungen -> Verbindungen einfügen. 4. Auf den Listen-Button klicken und Verbinden wählen. Ohne Spotify Premium wird die Playlist in Spotify geöffnet und du drückst dort auf Play. Du kannst die Einrichtung auch überspringen: Im Playlist-Fenster nach dem Kopieren eines Playlist-Links in Spotify auf Link hinzufügen klicken.\n\n## Discord-Aktivität\nUnter Einstellungen -> Verbindungen einschalten. Discord zeigt dann Song, Cover und die Restzeit. Bei Pause steht dort Pausiert. Die Discord-Desktop-App muss laufen und Aktuelle Aktivität anzeigen muss an sein.\n\n## Tastenkürzel\nEinstellungen -> Steuerung. In ein Feld klicken und die Tasten drücken. Jede Taste geht. Tasten ohne Strg/Alt/Umschalt werden solange das Overlay läuft allen anderen Programmen weggenommen, wähle also mit Bedacht.\n\n## Durchklickbar-Modus\nMacht das Overlay für die Maus unsichtbar, damit Klicks im Spiel es nicht treffen. Ein Tastenkürzel setzen oder das Tray-Menü nutzen. Ein oranger Rahmen zeigt, dass er an ist.\n\n## Taskleiste und Tray\nDas Overlay hat einen eigenen Button in der Taskleiste. Klick blendet es ein/aus. Rechtsklick und Schließen beendet es. Im Tray-Menü gibt es Komplett beenden.\n\n## Werbung\nBei Werbung zeigt das Overlay Werbung und das Werbebild, falls Spotify eines liefert.\n\n## Transparenz\nEinstellungen -> Aussehen -> Transparenz. Mit „Erweiterte Transparenz“ (Neustart nötig) kann der Hintergrund durchsichtiger sein als Text und Cover. „Hintergrund ausblenden“ unter Allgemein macht den Hintergrund unsichtbar.\n\n## Suchen und zurücksetzen\nIn den Einstellungen kannst du links nach einer Funktion suchen und direkt dorthin springen. Der Knopf Tab zurücksetzen setzt nur den Tab zurück, auf dem du bist.\n\n## Zufall und Wiederholen\nEinstellungen -> Aussehen -> Knöpfe. Zwei kleine Knöpfe neben dem Lautstärkeregler für Zufall und Wiederholen.\n\n## Was ist neu und Teilen\nEinstellungen -> Was ist neu zeigt jede Version. Einstellungen -> Updates -> Einstellungen teilen macht aus deinen Einstellungen und Spiel-Profilen einen Code, den du Freunden schicken kannst.\n\n## Version wechseln\nEinstellungen -> Updates -> Version wechseln. Liste der Versionen laden, eine wählen und installieren. Automatische Updates werden ausgeschaltet, damit die Version bleibt.\n\n## Songwechsel-Animation\nEinstellungen -> Aussehen. Bei einem neuen Song gleitet unten rechts kurz eine kleine Karte mit Cover, Titel und Interpret herein.\n\n## Bildschirm teilen\nEinstellungen -> Verbindungen. Overlay, Songtext-Fenster und Einstellungen erscheinen als Fenster in Discord und OBS. Für OBS gibt es auch die Webseite aus Einstellungen -> Streamer, mit ?lyrics=1 für den Songtext oder /lyrics nur für den Songtext.\n\n## Stream-sicher\nEinstellungen -> Stream-sicher. Songs von deiner Liste werden im Stream (OBS-Seite und Textdatei) ausgeblendet und können automatisch übersprungen werden.\n\n## Spiel-Profile\nEinstellungen -> Spiel-Profile. Ein Programm hinzufügen (zum Beispiel RobloxPlayerBeta oder javaw:Minecraft für Minecraft Java) und Größe, Deckkraft, Popup-Modus, Durchklickbar und Position dafür wählen. Solange das Programm vorne ist, gilt das Profil, danach geht alles zurück auf normal. In den Einstellungen siehst du immer die normalen Werte.\n\n## Ausweich-Modus und Mini-Wellen\nEinstellungen -> Allgemein. Der Ausweich-Modus macht das Overlay fast durchsichtig, solange die Maus darüber ist, damit es nie ein Fadenkreuz oder einen Knopf blockiert. Die Mini-Wellen sind kleine Balken, die sich zur Lautstärke von Spotify bewegen (sie brauchen den Lautstärkeregler). „Hintergrund ausblenden“ macht den dunklen Hintergrund unsichtbar, sodass nur Text, Cover und Knöpfe bleiben; klicke und ziehe dann am Text oder am Cover.\n\n## Streamer\nEinstellungen -> Streamer. Schreibt den aktuellen Song in eine Textdatei und bietet eine Webseite für OBS (Browser-Quelle) an. Alles bleibt auf deinem PC.\n\n## Spotify folgen\nEinstellungen -> Allgemein -> Spotify folgen. Das Overlay erscheint, wenn Spotify startet, und versteckt sich, wenn Spotify beendet wird.\n\n## Updates\nDie App sucht bei GitHub nach neuen Versionen und bietet die Installation an.");
        A("pl_title", "My playlists", "Meine Playlists");
        A("pl_noid", "Enter your Spotify Client ID in the settings first (gear icon). The help window explains how to get one.", "Trage zuerst deine Spotify-Client-ID in den Einstellungen ein (Zahnrad). Das Hilfe-Fenster erklärt, wie du sie bekommst.");
        A("pl_connect", "Connect Spotify", "Mit Spotify verbinden");
        A("pl_connecting", "Waiting for the login in your browser ...", "Warte auf die Anmeldung im Browser ...");
        A("pl_loading", "Loading ...", "Lade ...");
        A("pl_play", "Play", "Abspielen");
        A("pl_refresh", "Refresh", "Aktualisieren");
        A("pl_logout", "Disconnect", "Trennen");
        A("pl_err", "Error: {0}", "Fehler: {0}");
        A("pl_empty", "No playlists found", "Keine Playlists gefunden");
        A("pl_opened", "Opened in Spotify - press play there.", "In Spotify geöffnet - dort auf Play drücken.");
        A("pl_started", "Playing.", "Wird abgespielt.");
        A("upd_title", "Update available", "Update verfügbar");
        A("upd_versions", "Version {0}  →  {1}", "Version {0}  →  {1}");
        A("upd_now", "Update now", "Jetzt aktualisieren");
        A("upd_later", "Later", "Später");
        A("upd_down", "Downloading ... {0} %", "Lade herunter ... {0} %");
        A("upd_inst", "Installing ...", "Installiere ...");
        A("upd_notes", "What's new", "Neuigkeiten");
        A("sub_update", "Updating to version {0}", "Aktualisiere auf Version {0}");
        // neu in 1.17 bis 1.21
        A("pl_h401", "Your Spotify login expired. Click Disconnect and connect again.", "Deine Spotify-Anmeldung ist abgelaufen. Auf Trennen klicken und neu verbinden.");
        A("pl_h403", "Spotify says this account is not allowed. In your Spotify app on developer.spotify.com/dashboard open Settings -> User Management and add your Spotify e-mail address.", "Spotify sagt, dieses Konto ist nicht erlaubt. In deiner Spotify-App auf developer.spotify.com/dashboard unter Settings -> User Management deine Spotify-E-Mail-Adresse eintragen.");
        A("pl_hredir", "Check that the Redirect URI in your Spotify app is exactly http://127.0.0.1:8898/callback and that the Client ID is correct.", "Prüfe, ob die Redirect URI in deiner Spotify-App genau http://127.0.0.1:8898/callback lautet und die Client-ID stimmt.");
        A("pl_hport", "Port 8898 is already in use. Close other programs that use it and try again.", "Port 8898 wird schon benutzt. Schließe andere Programme, die ihn nutzen, und versuche es erneut.");
        A("tab_general", "General", "Allgemein");
        A("tab_controls", "Controls", "Steuerung");
        A("tab_connections", "Connections", "Verbindungen");
        A("tab_updates", "Updates", "Updates");
        A("tab_help", "Help & Contact", "Hilfe & Kontakt");
        A("grp_discord", "Discord activity", "Discord-Aktivität");
        A("grp_spotify", "Spotify playlists", "Spotify-Playlists");
        A("set_version", "Installed version: {0}", "Installierte Version: {0}");
        A("set_check", "Check for updates", "Nach Updates suchen");
        A("set_checking", "Checking ...", "Suche läuft ...");
        A("set_repo", "Updates come from: github.com/{0}", "Updates kommen von: github.com/{0}");
        A("set_norepo", "No update source set in this build.", "In dieser Version ist keine Update-Quelle eingestellt.");
        A("set_contact", "Questions, bugs or ideas? Join our Discord!", "Fragen, Fehler oder Ideen? Komm auf unseren Discord!");
        A("set_discord_btn", "Join the Discord", "Zum Discord");
        A("set_github_btn", "GitHub page", "GitHub-Seite");
        A("set_nodiscord", "The Discord link has not been set yet.", "Der Discord-Link ist noch nicht eingestellt.");
        A("set_copy", "Copy", "Kopieren");
        A("set_copied", "Copied", "Kopiert");
        A("step_setup", "Setup", "Einrichtung");
        A("step_install", "Installing", "Installation");
        A("step_done", "Finished", "Fertig");
        A("head_install", "Install Spotify Overlay", "Spotify Overlay installieren");
        A("head_update", "Updating Spotify Overlay", "Spotify Overlay wird aktualisiert");
        A("head_uninstall", "Remove Spotify Overlay", "Spotify Overlay entfernen");
        A("head_working", "Please wait", "Bitte warten");
        A("lbl_version", "Version {0}", "Version {0}");
        // neu in 1.19
        A("tab_streamer", "Streamer", "Streamer");
        A("set_follow", "Follow Spotify: show the overlay only while Spotify is running", "Spotify folgen: Overlay nur zeigen, solange Spotify läuft");
        A("str_info", "Show your music in OBS, Streamlabs and other stream programs. Everything stays on your PC.", "Zeig deine Musik in OBS, Streamlabs und anderen Stream-Programmen. Alles bleibt auf deinem PC.");
        A("str_grp_file", "Song text file", "Songtext-Datei");
        A("str_file", "Write the current song to a text file (for OBS)", "Aktuellen Song in eine Textdatei schreiben (für OBS)");
        A("str_format", "Text format - use {artist} and {title}", "Textformat - mit {artist} und {title}");
        A("str_path", "File: {0}", "Datei: {0}");
        A("str_folder", "Open folder", "Ordner öffnen");
        A("str_grp_web", "Browser overlay", "Browser-Overlay");
        A("str_web", "Provide the overlay as a web page for OBS (Browser source)", "Overlay als Webseite für OBS bereitstellen (Browser-Quelle)");
        A("str_hint", "OBS: add a Browser source, paste the link, width 480, height 120. Make it bigger with ?scale=1.5 at the end of the link, hide the progress bar with ?bar=0.", "OBS: Eine Browser-Quelle hinzufügen, den Link einfügen, Breite 480, Höhe 120. Größer machen mit ?scale=1.5 am Ende des Links, Fortschrittsbalken ausblenden mit ?bar=0.");
        A("pl_local", "No login needed: copy a playlist link in Spotify (Playlist -> Share -> Copy link), then click Add link. Double-click a playlist to open it in Spotify.", "Ohne Anmeldung: In Spotify einen Playlist-Link kopieren (Playlist -> Teilen -> Link kopieren), dann auf Link hinzufügen klicken. Doppelklick auf eine Playlist öffnet sie in Spotify.");
        A("pl_add", "Add link", "Link hinzufügen");
        A("pl_remove", "Remove", "Entfernen");
        A("pl_badlink", "No Spotify playlist link found in the clipboard. Copy the link in Spotify first.", "Kein Spotify-Playlist-Link in der Zwischenablage. Kopiere den Link zuerst in Spotify.");
        A("pl_have", "This playlist is already in the list.", "Diese Playlist ist schon in der Liste.");
        A("pl_adding", "Adding ...", "Wird hinzugefügt ...");

        A("tab_profiles", "Game profiles", "Spiel-Profile");
        A("prof_info", "Every second or two the overlay checks which program is in front. If it matches a profile, the profile is used. When you leave the game, everything goes back to normal.", "Alle ein bis zwei Sekunden schaut das Overlay, welches Programm vorne ist. Passt es zu einem Profil, wird das Profil benutzt. Verlässt du das Spiel, geht alles zurück auf normal.");
        A("prof_app", "Choose a program that is open right now (start the game first)", "Wähle ein Programm, das gerade offen ist (starte zuerst das Spiel)");
        A("prof_add", "Add profile", "Profil hinzufügen");
        A("prof_del", "Remove", "Entfernen");
        A("prof_grp", "Selected profile", "Gewähltes Profil");
        A("prof_op", "Opacity", "Deckkraft");
        A("prof_click", "Click-through on", "Durchklickbar an");
        A("prof_pos_now", "Use the current overlay position", "Aktuelle Overlay-Position nehmen");
        A("prof_pos_clear", "Clear", "Löschen");
        A("prof_pos", "Position: {0}, {1}", "Position: {0}, {1}");
        A("prof_pos_none", "Position: not set (the overlay stays where it is)", "Position: nicht gesetzt (das Overlay bleibt, wo es ist)");
        A("prof_pick", "Add a profile or select one from the list.", "Füge ein Profil hinzu oder wähle eines aus der Liste.");
        A("set_dodge", "Dodge mode: almost see-through when the mouse is over it", "Ausweich-Modus: fast durchsichtig, wenn die Maus darüber ist");
        A("set_waves", "Mini waves that move with Spotify's loudness", "Mini-Wellen zur Lautstärke von Spotify");
        A("set_volstep", "Volume step for the keybinds", "Lautstärke-Schritt der Tastenkürzel");
        A("set_donate", "Donate", "Spenden");
        A("donate_head", "Support the app", "Die App unterstützen");
        A("donate_text", "The app is and stays free. If you like it, you can support me with a donation. It is completely voluntary - you do not have to.", "Die App ist und bleibt kostenlos. Wenn sie dir gefällt, kannst du mich mit einer Spende unterstützen. Das ist komplett freiwillig - du musst nicht.");
        A("donate_tour", "Like the app? You can support me with a donation - completely voluntary. You find it in Settings -> Help & Contact.", "Gefällt dir die App? Du kannst mich mit einer Spende unterstützen - komplett freiwillig. Du findest es unter Einstellungen -> Hilfe & Kontakt.");
        A("donate_update", "Like the app? You can support me with a donation - completely voluntary:", "Gefällt dir die App? Du kannst mich mit einer Spende unterstützen - komplett freiwillig:");
        A("set_bgoff", "Hide the background (text, cover and buttons stay)", "Hintergrund ausblenden (Text, Cover und Knöpfe bleiben)");
        A("set_dc_retry", "Reconnect", "Neu verbinden");
        A("dc_help", "No activity in Discord? Start the Discord desktop app first, turn on activity sharing in Discord (Activity Privacy) and do not use the Invisible status.", "Keine Aktivität in Discord? Starte zuerst die Discord-App am PC, schalte in Discord die Aktivitätsfreigabe an (Aktivitätsstatus) und nutze nicht den Status Unsichtbar.");
        A("tab_design", "Look", "Aussehen");
        A("des_info", "A song change animation and how see-through the overlay is.", "Eine Songwechsel-Animation und wie durchsichtig das Overlay ist.");
        A("des_grp_toast", "Song change", "Songwechsel");
        A("des_toast", "Animation with cover, title and artist for a new song", "Animation mit Cover, Titel und Interpret bei neuem Song");
        A("des_toast_hint", "A small card slides in at the bottom right for a few seconds. It is not shown in popup mode.", "Eine kleine Karte gleitet unten rechts für ein paar Sekunden herein. Im Popup-Modus wird sie nicht gezeigt.");
        A("des_trans_grp", "Transparency", "Transparenz");
        A("des_pp", "Advanced transparency (restart needed)", "Erweiterte Transparenz (Neustart nötig)");
        A("des_bga", "Background opacity", "Deckkraft des Hintergrunds");
        A("des_pp_hint", "With this on, the background can be more see-through than text and cover (the opacity slider in General then sets the whole overlay). It needs a restart. If something looks wrong, turn it off and restart the app.", "Wenn das an ist, kann der Hintergrund durchsichtiger sein als Text und Cover (der Deckkraft-Regler unter Allgemein gilt dann für das ganze Overlay). Neustart nötig. Sieht etwas falsch aus, schalte es aus und starte die App neu.");
        A("roll_grp", "Switch version", "Version wechseln");
        A("roll_info", "Go back to an older version (or pick another one) if a version is buggy. Load the list, pick a version and install it.", "Geh zu einer älteren Version zurück (oder wähle eine andere), wenn eine Version Fehler hat. Liste laden, Version wählen und installieren.");
        A("roll_load", "Load versions", "Versionen laden");
        A("roll_install", "Install this version", "Diese Version installieren");
        A("roll_current", "installed", "installiert");
        A("roll_pick", "Load the list and pick a version first.", "Lade zuerst die Liste und wähle eine Version.");
        A("roll_title", "Switch version", "Version wechseln");
        A("roll_now", "Install this version", "Diese Version installieren");
        A("roll_note", "Automatic updates will be switched off so this version stays. You can turn them on again in the settings.", "Automatische Updates werden ausgeschaltet, damit diese Version bleibt. Du kannst sie in den Einstellungen wieder einschalten.");
        A("srch_label", "Search settings", "Einstellungen suchen");
        A("reset_btn", "Reset tab", "Tab zurücksetzen");
        A("reset_confirm", "Reset the settings of this tab to the defaults? Other tabs stay as they are.", "Die Einstellungen dieses Tabs auf die Standardwerte zurücksetzen? Die anderen Tabs bleiben, wie sie sind.");
        A("reset_done", "Tab reset", "Tab zurückgesetzt");
        A("des_grp_btn", "Buttons", "Knöpfe");
        A("set_shuf", "Show shuffle and repeat buttons", "Zufall- und Wiederholen-Knöpfe zeigen");
        A("shuf_hint", "Two small buttons next to the volume slider. They use Spotify's Windows media session or, if you are logged in to Spotify (Premium), the Spotify service. Not every Spotify setup allows this.", "Zwei kleine Knöpfe neben dem Lautstärkeregler. Sie nutzen die Windows-Mediensitzung von Spotify oder, wenn du bei Spotify angemeldet bist (Premium), den Spotify-Dienst. Nicht jede Spotify-Einrichtung erlaubt das.");
        A("mode_fail", "Shuffle or repeat did not work. Spotify needs Premium and the Spotify login (Playlists window) for this.", "Zufall oder Wiederholen hat nicht geklappt. Dafür braucht Spotify Premium und die Spotify-Anmeldung (Playlist-Fenster).");
        A("cap_grp", "Streaming", "Übertragung");
        A("share_btn", "Open stream window", "Übertragungs-Fenster öffnen");
        A("tray_share", "Stream window (for Discord / OBS)", "Übertragungs-Fenster (für Discord / OBS)");
        A("vol_test", "Test volume", "Lautstärke testen");
        A("srch_none", "Nothing found.", "Nichts gefunden.");
        A("wn_head", "New in {0}", "Neu in {0}");
        A("wn1_t", "Game profiles", "Spiel-Profile");
        A("wn1_x", "The overlay recognizes your game and uses its own size, opacity and position for it. Set it up in Settings -> Game profiles.", "Das Overlay erkennt dein Spiel und nutzt dafür eigene Größe, Deckkraft und Position. Einrichten unter Einstellungen -> Spiel-Profile.");
        A("wn2_t", "Stream and OBS", "Stream und OBS");
        A("wn2_x", "A song text file, an OBS web page that looks exactly like the overlay and a stream window for Discord. See Settings -> Streamer and Connections.", "Eine Songtext-Datei, eine OBS-Webseite, die genau wie das Overlay aussieht, und ein Übertragungs-Fenster für Discord. Siehe Einstellungen -> Streamer und Verbindungen.");
        A("wn3_t", "Search and reset", "Suchen und zurücksetzen");
        A("wn3_x", "Search for any setting on the left in the settings and it shows up right away. Reset tab only resets the tab you are on.", "Such links in den Einstellungen nach einer Funktion, und sie erscheint sofort. Tab zurücksetzen setzt nur den Tab zurück, auf dem du bist.");
        A("wn4_t", "Look and buttons", "Aussehen und Knöpfe");
        A("wn4_x", "Hide the background, set the transparency, a song change animation, shuffle and repeat buttons and scrolling long titles. See Settings -> Look.", "Hintergrund ausblenden, Transparenz einstellen, Songwechsel-Animation, Knöpfe für Zufall und Wiederholen und Laufschrift bei langen Titeln. Siehe Einstellungen -> Aussehen.");
        A("wn5_t", "Updates and Discord", "Updates und Discord");
        A("wn5_x", "Switch to another version in Settings -> Updates if one is buggy. Your Discord activity now has Discord and GitHub buttons.", "Wechsle unter Einstellungen -> Updates die Version, wenn eine Fehler hat. Deine Discord-Aktivität hat jetzt Knöpfe für Discord und GitHub.");
        A("cap_toggle", "Show overlay, lyrics and settings as windows in Discord and OBS", "Overlay, Songtext und Einstellungen als Fenster in Discord und OBS zeigen");
        A("cap_hint", "Then Discord and OBS list the overlay twice: Spotify Overlay and Spotify Overlay (Stream, a live copy). If one is empty, pick the other.", "Dann listen Discord und OBS das Overlay zweimal: Spotify Overlay und Spotify Overlay (Stream, eine Live-Kopie). Ist eines leer, nimm das andere.");
        A("tab_safe", "Stream safe", "Stream-sicher");
        A("tab_news", "What's new", "Was ist neu");
        A("safe_info", "Hides songs you pick from the stream: the OBS page and the text file show a notice instead. On your own screen everything stays as it is. The app cannot know which songs are copyrighted, so you decide.", "Blendet Songs, die du auswählst, im Stream aus: Die OBS-Seite und die Textdatei zeigen dann einen Hinweis. Auf deinem eigenen Bildschirm bleibt alles, wie es ist. Die App kann nicht wissen, welche Songs urheberrechtlich geschützt sind, also entscheidest du.");
        A("safe_grp", "Stream safe mode", "Stream-sicher-Modus");
        A("safe_toggle", "Hide songs from the list in the stream", "Songs von der Liste im Stream ausblenden");
        A("safe_list", "Artists or titles to hide (one per line)", "Interpreten oder Titel zum Ausblenden (einer pro Zeile)");
        A("safe_skip", "Skip these songs automatically", "Diese Songs automatisch überspringen");
        A("safe_hint", "Type a name or part of a title. Capital letters do not matter. Many streamers put songs here that cause copyright claims or that they are not allowed to play on stream.", "Schreib einen Namen oder einen Teil des Titels. Groß- und Kleinschreibung ist egal. Viele Streamer tragen hier Songs ein, die Urheberrechts-Ärger machen oder die sie im Stream nicht spielen dürfen.");
        A("safe_hidden", "Song hidden (stream safe)", "Song ausgeblendet (Stream-sicher)");
        A("news_ver", "Version", "Version");
        A("news_none", "No notes for this version.", "Keine Notizen zu dieser Version.");
        A("upd_balloon", "Version {0} is available. See what is new in Settings -> What's new.", "Version {0} ist da. Was neu ist, steht in den Einstellungen unter Was ist neu.");
        A("roll_open", "Switch version...", "Version wechseln...");
        A("share_grp", "Share settings", "Einstellungen teilen");
        A("share_open", "Share or import a code...", "Code teilen oder einfügen...");
        A("share_short", "Copy your settings and game profiles as a code, or paste a code from someone else.", "Kopiere deine Einstellungen und Spiel-Profile als Code oder füge einen Code von jemand anderem ein.");
        A("share_title", "Share settings", "Einstellungen teilen");
        A("share_info", "The code contains your settings and game profiles, not your Spotify login. Send it to friends or put it online. A code from someone else replaces your matching settings.", "Der Code enthält deine Einstellungen und Spiel-Profile, nicht deine Spotify-Anmeldung. Schick ihn Freunden oder stell ihn online. Ein Code von jemand anderem ersetzt deine passenden Einstellungen.");
        A("share_make", "Create code and copy", "Code erzeugen und kopieren");
        A("share_apply", "Apply code", "Code anwenden");
        A("share_copied", "Code copied.", "Code kopiert.");
        A("share_done", "Settings applied.", "Einstellungen übernommen.");
        A("share_bad", "That is not a valid code.", "Das ist kein gültiger Code.");
        A("disclaimer_short", "Unofficial fan project. Not affiliated with Spotify.", "Inoffizielles Fan-Projekt. Nicht mit Spotify verbunden.");
        A("disclaimer_long", "Spotify Overlay is an unofficial fan project. It is not affiliated with, endorsed by or sponsored by Spotify. Spotify is a trademark of Spotify AB.", "Spotify Overlay ist ein inoffizielles Fan-Projekt. Es steht in keiner Verbindung zu Spotify und wird nicht von Spotify unterstützt oder gesponsert. Spotify ist eine Marke von Spotify AB.");
        A("vol_nologin", "not logged in (log in to Spotify for an exact match)", "nicht angemeldet (für exakte Lautstärke bei Spotify anmelden)");
        A("win_settings", "Spotify Overlay - Settings", "Spotify Overlay - Einstellungen");
        A("news_since", "All news since {0}", "Alles Neue seit {0}");
        A("news_head", "News", "Neuigkeiten");
        A("news_ask", "Install the update now or later?", "Das Update jetzt oder später installieren?");
        A("wn_last_t", "That was it", "Das war's");
        A("wn_last_x", "All news stay in Settings -> What's new. Have fun!", "Alles Neue steht weiter in den Einstellungen unter Was ist neu. Viel Spaß!");
        A("tr_btn", "Tour", "Tour");
        A("tr_next", "Next", "Weiter");
        A("tr_back", "Back", "Zurück");
        A("tr_done", "Done", "Fertig");
        A("tr_count", "{0} / {1}", "{0} / {1}");
        A("tr_search_t", "Search", "Suche");
        A("tr_search_x", "Type a word and the matching settings show up right away. Try Discord.", "Tipp ein Wort, und die passenden Einstellungen erscheinen sofort. Probier Discord.");
        A("tr_news_t", "News column", "News-Spalte");
        A("tr_news_x", "The latest versions and a found update are listed here. A click opens the full list.", "Hier stehen die letzten Versionen und ein gefundenes Update. Ein Klick öffnet die ganze Liste.");
        A("tr_archive_t", "What's new archive", "Was ist neu");
        A("tr_archive_x", "Pick any version and read what changed. After an update this page opens by itself.", "Wähle eine Version und lies, was sich geändert hat. Nach einem Update öffnet sich diese Seite von selbst.");
        A("tr_safe_t", "Stream safe", "Stream-sicher");
        A("tr_safe_x", "Put artists or titles on the list. They are hidden in OBS and in the text file, and can be skipped.", "Trag Interpreten oder Titel in die Liste ein. Sie werden in OBS und in der Textdatei ausgeblendet und können übersprungen werden.");
        A("tr_share_t", "Share settings", "Einstellungen teilen");
        A("tr_share_x", "Turn your settings and game profiles into a code for friends, or paste a code from someone else.", "Mach aus deinen Einstellungen und Spiel-Profilen einen Code für Freunde oder füge einen Code von jemand anderem ein.");
        A("tr_roll_t", "Switch version", "Version wechseln");
        A("tr_roll_x", "If a version is buggy, pick an older one here and install it.", "Hat eine Version Fehler, wähle hier eine ältere und installiere sie.");
        A("tr_capture_t", "Discord and OBS", "Discord und OBS");
        A("tr_capture_x", "With this on, the overlay, the lyrics and the settings show up as windows when you share a window.", "Ist das an, erscheinen Overlay, Songtext und Einstellungen beim Teilen eines Fensters als Fenster.");
        A("tr_reset_t", "Reset tab", "Tab zurücksetzen");
        A("tr_reset_x", "Resets only the tab you are on. Everything else stays as it is.", "Setzt nur den Tab zurück, auf dem du bist. Alles andere bleibt, wie es ist.");
        A("tr_shuf_t", "Shuffle and repeat", "Zufall und Wiederholen");
        A("tr_shuf_x", "Two small buttons next to the volume slider on the overlay.", "Zwei kleine Knöpfe neben dem Lautstärkeregler am Overlay.");
        A("tr_voltest_t", "Volume test", "Lautstärke testen");
        A("tr_voltest_x", "Shows what Windows and Spotify report. Log in to Spotify for an exact match.", "Zeigt, was Windows und Spotify melden. Melde dich bei Spotify an für eine genaue Übereinstimmung.");
        A("tr_profiles_t", "Game profiles", "Spiel-Profile");
        A("tr_profiles_x", "Pick a game that is open and give it its own size, opacity and position.", "Wähle ein offenes Spiel und gib ihm eigene Größe, Deckkraft und Position.");
        A("tr_obs_t", "OBS page", "OBS-Seite");
        A("tr_obs_x", "Turn this on and paste the link into an OBS browser source. For lyrics add ?lyrics=1.", "Schalte das an und füge den Link in eine OBS-Browserquelle ein. Für den Songtext hänge ?lyrics=1 an.");
        A("tr_follow_t", "Follow Spotify", "Spotify folgen");
        A("tr_follow_x", "The overlay shows only while Spotify is running.", "Das Overlay erscheint nur, solange Spotify läuft.");
        // neu in 1.18
        A("set_opacity", "Opacity (lower = more see-through)", "Deckkraft (niedriger = durchsichtiger)");
        A("set_size", "Size", "Größe");
        A("set_resetpos", "Reset position", "Position zurücksetzen");
        A("grp_look", "Appearance", "Aussehen");
        A("grp_behavior", "Behavior", "Verhalten");
        A("set_dccover", "Show the album cover in Discord (looked up online)", "Album-Cover in Discord anzeigen (wird online gesucht)");
        A("hk_click", "Click-through on / off", "Durchklickbar an / aus");
        A("hk_lyrics", "Show / hide lyrics", "Songtext ein-/ausblenden");
        A("tray_click", "Click-through mode", "Durchklickbar-Modus");
        A("tray_lyrics", "Lyrics", "Songtext");
        A("ct_on", "Click-through is ON. Turn it off with your keybind or in the tray menu.", "Durchklickbar ist AN. Ausschalten mit deinem Tastenkürzel oder im Tray-Menü.");
        A("ct_off", "Click-through is off.", "Durchklickbar ist aus.");
        A("ly_title", "Lyrics", "Songtext");
        A("ly_loading", "Loading lyrics ...", "Songtext wird geladen ...");
        A("ly_none", "No lyrics found for this song.", "Für diesen Song wurde kein Songtext gefunden.");
        A("ly_instr", "Instrumental - no lyrics.", "Instrumental - kein Text.");
        A("ly_ad", "No lyrics during ads.", "Während der Werbung gibt es keinen Songtext.");
        A("ly_credit", "Lyrics: lrclib.net", "Songtexte: lrclib.net");
        A("ly_wait", "Waiting for a song ...", "Warte auf einen Song ...");
        A("pl_free", "You do not have Spotify Premium, so playback cannot be started from outside. The playlist was opened in Spotify - press play there.", "Du hast kein Spotify Premium, deshalb kann das Abspielen nicht von außen gestartet werden. Die Playlist wurde in Spotify geöffnet - drücke dort auf Play.");
        A("help_card_title", "Need help?", "Brauchst du Hilfe?");
        A("help_card_text", "Ask on our Discord. Bugs and ideas are welcome.", "Frag auf unserem Discord. Fehler und Ideen sind willkommen.");
        A("set_issue", "Report a problem", "Problem melden");
        A("set_tour", "Show the tour again", "Tour noch einmal zeigen");
        A("set_guide", "Quick guide", "Kurzanleitung");
        A("tour_next", "Next", "Weiter");
        A("tour_back", "Back", "Zurück");
        A("tour_done", "Let's go", "Los geht's");
        A("tour_skip", "Skip", "Überspringen");
        A("tour1_t", "Welcome to Spotify Overlay", "Willkommen bei Spotify Overlay");
        A("tour1_x", "Your Spotify song, always visible - also in games. This short tour shows you the most important things.", "Dein Spotify-Song, immer sichtbar - auch im Spiel. Diese kurze Tour zeigt dir das Wichtigste.");
        A("tour2_t", "Move and resize", "Verschieben und Größe");
        A("tour2_x", "Drag the overlay anywhere you like. Drag the small grip in the bottom-right corner to make it bigger or smaller.", "Zieh das Overlay an eine beliebige Stelle. Die kleine Ecke unten rechts macht es größer oder kleiner.");
        A("tour3_t", "Control Spotify", "Spotify steuern");
        A("tour3_x", "The buttons only control Spotify, even if a YouTube video is open. Click the progress bar to skip, and use the slider for Spotify's volume.", "Die Tasten steuern nur Spotify, auch wenn ein YouTube-Video offen ist. Klick auf den Fortschrittsbalken zum Vorspulen, der Regler ändert nur Spotifys Lautstärke.");
        A("tour4_t", "Lyrics, playlists, settings", "Songtext, Playlists, Einstellungen");
        A("tour4_x", "The icons on the right open the lyrics, your playlists and the settings. There you also find keybinds, click-through mode and Discord activity.", "Die Symbole rechts öffnen den Songtext, deine Playlists und die Einstellungen. Dort findest du auch Tastenkürzel, den Durchklickbar-Modus und die Discord-Aktivität.");
        A("tour5_t", "Need help?", "Hilfe?");
        A("set_save", "Save", "Speichern");
        A("set_saved", "Saved", "Gespeichert");
        A("set_unsaved", "You have unsaved changes. Save them now?", "Du hast ungespeicherte Änderungen. Jetzt speichern?");
        A("tour5_x", "Questions or ideas? Join our Discord. The help and the link are in Settings -> Help & Contact. Updates install automatically.", "Fragen oder Ideen? Komm auf unseren Discord. Die Hilfe und den Link findest du unter Einstellungen -> Hilfe & Kontakt. Updates werden automatisch installiert.");




        // Einstellungen
        A("set_title", "Settings", "Einstellungen");
        A("set_lang", "Language", "Sprache");
        A("set_popup", "Only show as popup when the song changes", "Nur als Popup bei Songwechsel");
        A("set_volume", "Show Spotify volume slider", "Spotify-Lautstärkeregler anzeigen");
        A("set_discord", "Show music in Discord activity", "Musik in der Discord-Aktivität anzeigen");
        A("set_discordid", "Own Discord application ID (optional - leave empty to use the built-in one)", "Eigene Discord-Anwendungs-ID (optional - leer lassen für die eingebaute)");
        A("set_update", "Check for updates when the app starts (never installs by itself)", "Beim Start nach Updates suchen (installiert nie von selbst)");
        A("set_auto", "Start with Windows", "Mit Windows starten");
        A("set_tip", "Tip: drag the bottom-right corner of the overlay to resize it.", "Tipp: Zum Ändern der Größe die untere rechte Ecke des Overlays ziehen.");
        A("set_close", "Close", "Schließen");

        // Installer
        A("sub_install", "Installation · Version {0}", "Installation · Version {0}");
        A("sub_uninstall", "Uninstall", "Deinstallation");
        A("lang_label", "Language", "Sprache");
        A("intro", "Always shows the song that is playing on Spotify.", "Zeigt dir immer den aktuellen Spotify-Song an.");
        A("intro2", "You don't need to close any other programs.\nUsage (approx.): 0.2 MB disk · 20–40 MB RAM\nProcessor: practically 0 %", "Du musst dafür keine anderen Programme schließen.\nVerbrauch (ungefähr): ca. 0,2 MB Speicher · ca. 20–40 MB RAM\nProzessor: praktisch 0 %");
        A("folder", "Install folder", "Installationsordner");
        A("browse", "Browse", "Durchsuchen");
        A("browse_desc", "Where should Spotify Overlay be installed?", "Wo soll Spotify Overlay installiert werden?");
        A("chk_desktop", "Create desktop shortcut", "Desktop-Verknüpfung erstellen");
        A("chk_auto", "Start with Windows", "Mit Windows automatisch starten");
        A("chk_discord", "Show music in Discord activity (can be turned off later)", "Musik in der Discord-Aktivität anzeigen (später abschaltbar)");
        A("chk_update", "Check for updates automatically", "Automatisch nach Updates suchen");
        A("btn_cancel", "Cancel", "Abbrechen");
        A("btn_install", "Install", "Installieren");
        A("btn_uninstall", "Uninstall", "Deinstallieren");
        A("btn_finish", "Finish", "Fertig");
        A("bad_dir", "Please enter a valid folder.", "Bitte einen gültigen Ordner angeben.");
        A("uninst_q", "Do you really want to remove Spotify Overlay?", "Möchtest du Spotify Overlay wirklich entfernen?");
        A("uninst_text", "The program, shortcuts and autostart entry will be deleted.\nInstalled in: {0}", "Das Programm, die Verknüpfungen und der Autostart-Eintrag werden gelöscht.\nInstalliert in: {0}");
        A("st_kill", "Closing running version ...", "Beende laufende Version ...");
        A("st_dir", "Creating folder ...", "Lege Ordner an ...");
        A("st_copy", "Copying files ...", "Kopiere Programmdateien ...");
        A("st_links", "Creating shortcuts ...", "Erstelle Verknüpfungen ...");
        A("st_reg", "Registering with Windows ...", "Trage in Windows ein ...");
        A("st_done", "Done!", "Fertig!");
        A("st_un1", "Closing Spotify Overlay ...", "Beende Spotify Overlay ...");
        A("st_un2", "Deleting files ...", "Lösche Dateien ...");
        A("st_un3", "Removing shortcuts ...", "Entferne Verknüpfungen ...");
        A("st_un4", "Removing Windows entries ...", "Entferne Windows-Einträge ...");
        A("done_inst", "Done!", "Fertig!");
        A("done_un", "Uninstalled", "Deinstalliert");
        A("done_text", "Spotify Overlay was installed to:\n{0}\n\nTip: drag the bottom-right corner of the overlay to resize it.\nTo quit: right-click the tray icon and choose \"Quit completely\".", "Spotify Overlay wurde installiert nach:\n{0}\n\nTipp: Zum Ändern der Größe die untere rechte Ecke des Overlays ziehen.\nBeenden: Rechtsklick auf das Symbol in der Taskleiste → „Komplett beenden“.");
        A("done_un_text", "Spotify Overlay was removed from this PC.", "Spotify Overlay wurde von diesem PC entfernt.");
        A("run_now", "Start Spotify Overlay now", "Spotify Overlay jetzt starten");
        A("err", "An error occurred:\n{0}", "Es ist ein Fehler aufgetreten:\n{0}");
    }

    public static string T(string key)
    {
        string[] v;
        if (!t.TryGetValue(key, out v)) return key;
        return Cur == "de" ? v[1] : v[0];
    }

    public static string T(string key, params object[] args)
    {
        return string.Format(T(key), args);
    }
}
