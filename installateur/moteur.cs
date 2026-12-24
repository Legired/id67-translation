// Moteur de l'installateur : applique traduction.dat (des differences, pas des fichiers du jeu) au jeu du joueur.
// Compile sur place par installer.ps1 avec le compilateur fourni dans Windows : rester en C# 5.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
public class Arret : Exception { public Arret(string m) : base(m) { } }
public static class Moteur {
    class Ligne { public string genre, chemin, sha1, sha2, entree; public long t1, t2; }
    class Entree { public int i; public string nom; public uint drap; public int parent; public int taille, stock; public long secteur; }
    static bool fr; const string SAUVE = "sauvegarde-traduction", JOURNAL = "journal.txt", ARCHIVE = "data/ACROBATA.xaf"; const int SECTEUR = 0x800;
    static string D(string f, string e) { return fr ? f : e; }
    static void Dire(string f, string e) { Console.WriteLine(D(f, e)); }
    static string Chemin(string racine, string c) { return Path.Combine(racine, c.Replace('/', '\\')); }
    static string Hexa(byte[] h) { return BitConverter.ToString(h).Replace("-", "").ToLowerInvariant(); }
    static string Sha(byte[] b) { using (SHA1 s = SHA1.Create()) return Hexa(s.ComputeHash(b)); }
    static string ShaFichier(string p) { using (SHA1 s = SHA1.Create()) using (FileStream f = File.OpenRead(p)) return Hexa(s.ComputeHash(f)); }

    // ---- differences
    static byte[] Appliquer(byte[] a, byte[] d, long taille) {
        byte[] r = new byte[taille]; int p = 0, q = 0;
        while (p < d.Length) {
            if (d[p] == 1) { int n = BitConverter.ToInt32(d, p + 1); Buffer.BlockCopy(d, p + 5, r, q, n); p += 5 + n; q += n; }
            else { int o = BitConverter.ToInt32(d, p + 1), n = BitConverter.ToInt32(d, p + 5); Buffer.BlockCopy(a, o, r, q, n); p += 9; q += n; }
        }
        if (q != taille) throw new Arret(D("traduction.dat est abîmé.", "traduction.dat is damaged.")); return r;
    }
    static uint[] table;
    static uint Crc(byte[] b, int o, int n) {
        if (table == null) { uint[] t = new uint[256]; for (uint k = 0; k < 256; k++) { uint c = k; for (int j = 0; j < 8; j++) c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1; t[k] = c; } table = t; }
        uint x = 0xFFFFFFFF; for (int k = 0; k < n; k++) x = table[(x ^ b[o + k]) & 255] ^ (x >> 8); return x ^ 0xFFFFFFFF;
    }
    // Modifie l'executable du joueur ; null si ses octets ne sont pas ceux attendus aux endroits a changer.
    static byte[] Exe(byte[] a, byte[] d) {
        int t1 = BitConverter.ToInt32(d, 0), t2 = BitConverter.ToInt32(d, 4), n = BitConverter.ToInt32(d, 8), p = 12; if (a.Length != t1) return null;
        byte[] r = new byte[t2]; Buffer.BlockCopy(a, 0, r, 0, t1);
        for (int k = 0; k < n; k++) {
            int o = BitConverter.ToInt32(d, p), l = BitConverter.ToInt32(d, p + 4); uint c = BitConverter.ToUInt32(d, p + 8); p += 12;
            if (Crc(a, o, l) != c) return null; Buffer.BlockCopy(d, p, r, o, l); p += l;
        }
        Buffer.BlockCopy(d, p, r, t1, t2 - t1); return r;
    }

    // ---- archives .xaf
    static byte[] Lire(Stream f, long pos, int n) { byte[] b = new byte[n]; f.Position = pos; int k = 0; while (k < n) { int m = f.Read(b, k, n - k); if (m <= 0) throw new EndOfStreamException(); k += m; } return b; }
    static Dictionary<string, Entree> Entrees(Stream f) {
        byte[] h = Lire(f, 0, 0x100); if (Encoding.ASCII.GetString(h, 0, 4) != "xaf0") throw new Arret(D("ACROBATA.xaf n'est pas une archive du jeu.", "ACROBATA.xaf is not a game archive."));
        int n = BitConverter.ToInt32(h, 12); byte[] t = Lire(f, 0x100, n * 0xB0); Encoding sj = Encoding.GetEncoding(932); Entree[] es = new Entree[n];
        for (int k = 0; k < n; k++) {
            int o = k * 0xB0, l = 0; while (l < 0x80 && t[o + l] != 0) l++; int c = o + 0x80;
            es[k] = new Entree { i = k, nom = sj.GetString(t, o, l), drap = BitConverter.ToUInt32(t, c), parent = BitConverter.ToInt32(t, c + 4), taille = BitConverter.ToInt32(t, c + 20), stock = BitConverter.ToInt32(t, c + 24), secteur = BitConverter.ToUInt32(t, c + 32) };
        }
        Dictionary<string, Entree> r = new Dictionary<string, Entree>();
        foreach (Entree e in es) { if ((e.drap & 1) == 0) continue; string s = e.nom; int p = e.parent; while (p != 0) { s = es[p].nom + "/" + s; p = es[p].parent; } r[s] = e; }
        return r;
    }
    static byte[] Lzw(byte[] d, int debut, int taille) {
        byte[] r = new byte[taille]; int q = 0; int[] ou = new int[4096], lg = new int[4096]; int nb = 256, larg = 9, pos = debut, bits = 0; uint acc = 0; int po = -1, pl = 0;
        while (q < taille) {
            while (bits < larg) { if (pos >= d.Length) throw new Arret(D("ACROBATA.xaf est abîmé.", "ACROBATA.xaf is damaged.")); acc = (acc << 8) | d[pos++]; bits += 8; }
            bits -= larg; int code = (int)(acc >> bits); acc &= (1u << bits) - 1; int o, l, ici = q;
            if (code < 256) { if (q < taille) r[q++] = (byte)code; l = 1; }
            else {
                if (code < nb) { o = ou[code]; l = lg[code]; } else { o = po; l = pl + 1; }
                for (int k = 0; k < l && q < taille; k++) r[q++] = r[o + k];
            }
            if (po >= 0) { ou[nb] = po; lg[nb] = pl + 1; nb++; }    // precedent + premier octet de celui-ci : deja a la suite dans la sortie
            po = ici; pl = l;
            if (nb == (1 << larg) - 1) { if (larg < 12) larg++; else { nb = 256; larg = 9; po = -1; } }
        }
        return r;
    }
    static byte[] Contenu(Stream f, Entree e) { byte[] b = Lire(f, e.secteur * SECTEUR, e.stock); return b.Length > 4 && b[0] == 'Y' && b[1] == 'S' ? Lzw(b, 4, e.taille) : b; }

    // ---- sauvegarde et retour en arriere
    static void Ecrire(string p, byte[] b) { Directory.CreateDirectory(Path.GetDirectoryName(p)); File.WriteAllBytes(p, b); }
    static void Pousser(string de, string vers) { Directory.CreateDirectory(Path.GetDirectoryName(vers)); if (File.Exists(vers)) { File.SetAttributes(vers, FileAttributes.Normal); File.Delete(vers); } File.Move(de, vers); }
    static bool Remettre(string jeu) {
        string s = Path.Combine(jeu, SAUVE), j = Path.Combine(s, JOURNAL); if (!File.Exists(j)) return false;
        string[] L = File.ReadAllLines(j, Encoding.UTF8);
        foreach (string l in L) {
            if (l.Length < 3) continue; string c = l.Substring(2), ici = Chemin(jeu, c), garde = Chemin(s, c);
            if (l[0] == 'M') { if (File.Exists(garde)) Pousser(garde, ici); }                      // fichier modifie : l'original revient
            else if (l[0] == 'N' && File.Exists(ici)) { File.SetAttributes(ici, FileAttributes.Normal); File.Delete(ici); }   // fichier que nous avions ajoute
        }
        File.Delete(j); foreach (string d in Directory.GetDirectories(s)) Vider(d); if (Directory.GetFileSystemEntries(s).Length == 0) Directory.Delete(s); return true;
    }
    static void Vider(string d) { foreach (string x in Directory.GetDirectories(d)) Vider(x); if (Directory.GetFileSystemEntries(d).Length == 0) Directory.Delete(d); }

    public static bool EstJeu(string d) { return d.Length > 0 && File.Exists(Chemin(d, ARCHIVE)); }
    public static bool Retirer(string jeu, bool francais) {
        fr = francais; if (!Remettre(jeu)) { Dire("Aucune traduction à retirer ici.", "No translation to remove here."); return false; }
        Dire("Le jeu d'origine est remis.", "The original game is back."); return true;
    }
    static byte[] Donnee(ZipArchive z, string nom) { using (Stream s = z.GetEntry(nom).Open()) using (MemoryStream m = new MemoryStream()) { s.CopyTo(m); return m.ToArray(); } }

    public static void Installer(string jeu, string dat, bool francais) {
        fr = francais;
        using (ZipArchive z = ZipFile.OpenRead(dat)) {
            List<Ligne> L = new List<Ligne>(); string[] T = Encoding.UTF8.GetString(Donnee(z, "manifeste.txt")).Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            for (int k = 1; k < T.Length; k++) { string[] c = T[k].Split('\t'); L.Add(new Ligne { genre = c[0], chemin = c[1], t1 = long.Parse(c[2]), sha1 = c[3], t2 = long.Parse(c[4]), sha2 = c[5], entree = c[6] }); }
            if (Remettre(jeu)) Dire("Une traduction était déjà installée : elle est retirée avant de mettre la nouvelle.", "A translation was already installed: it was removed before installing the new one.");
            // 1. tout controler avant de toucher a quoi que ce soit
            Dire("Vérification du jeu...", "Checking the game..."); string exe = null; byte[] neuf = null; long place = 0;
            foreach (Ligne l in L) {
                if (l.genre == "Z") place += l.t2; else if (l.genre != "X") place += l.t2 + (l.genre == "F" ? 0 : 0);
                if (l.genre != "X") continue; byte[] d = Donnee(z, l.entree); List<string> E = new List<string>(Directory.GetFiles(jeu, "*.exe"));
                E.Sort((a, b) => string.Equals(Path.GetFileName(b), l.chemin, StringComparison.OrdinalIgnoreCase).CompareTo(string.Equals(Path.GetFileName(a), l.chemin, StringComparison.OrdinalIgnoreCase)));
                foreach (string p in E) { if (new FileInfo(p).Length != l.t1) continue; byte[] b = File.ReadAllBytes(p), r = Exe(b, d); if (r == null) continue; if (Sha(b) == l.sha1 && Sha(r) != l.sha2) throw new Arret(D("traduction.dat est abîmé.", "traduction.dat is damaged.")); exe = p; neuf = r; break; }
            }
            if (exe == null) throw new Arret(D("Aucun .exe de ce dossier n'est celui que la traduction connaît. Rien n'a été modifié.\nIl faut le jeu japonais d'origine, avec son exécutable déchiffré (dump), sans autre patch de traduction.",
                "No .exe in this folder is the one this translation knows. Nothing was changed.\nYou need the original Japanese game with its decrypted executable (dump), without another translation patch."));
            string archive = Chemin(jeu, ARCHIVE); List<string> autres = new List<string>(), ecrits = new List<string>();
            DriveInfo disque = null; try { disque = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(jeu))); } catch (ArgumentException) { }
            if (disque != null && disque.AvailableFreeSpace < place + 100000000) throw new Arret(D("Il faut " + (place / 1000000 + 100) + " Mo libres sur le disque du jeu.", "You need " + (place / 1000000 + 100) + " MB free on the game's drive."));
            foreach (Ligne l in L) { if (l.genre != "F") continue; string p = Chemin(jeu, l.chemin); if (!File.Exists(p) || new FileInfo(p).Length != l.t1 || ShaFichier(p) != l.sha1) autres.Add(l.chemin); }
            Dictionary<string, Entree> es; using (FileStream f = File.OpenRead(archive)) {
                es = Entrees(f); foreach (Ligne l in L) { Entree e; if ((l.genre == "A" || l.genre == "V") && (!es.TryGetValue(l.chemin, out e) || e.taille != l.t1)) throw new Arret(D("ACROBATA.xaf n'est pas celui du jeu d'origine. Rien n'a été modifié.", "ACROBATA.xaf is not the original one. Nothing was changed.")); }
            }
            if (autres.Count > 0) {
                Dire(autres.Count + " fichier(s) du jeu ne sont pas d'origine, par exemple " + autres[0] + ".", autres.Count + " game file(s) are not original, for example " + autres[0] + ".");
                throw new Arret(D("Rien n'a été modifié. Repars du jeu japonais d'origine, ou retire l'autre patch.", "Nothing was changed. Start from the original Japanese game, or remove the other patch."));
            }
            // 2. le journal d'abord : meme si l'installation est coupee, on peut revenir en arriere
            string s = Path.Combine(jeu, SAUVE), rel = Path.GetFileName(exe); Directory.CreateDirectory(s); StringBuilder J = new StringBuilder();
            foreach (Ligne l in L) { string c = l.genre == "X" ? rel : l.genre == "A" || l.genre == "V" ? "data/ACROBATA/" + l.chemin : l.chemin; J.Append(File.Exists(Chemin(jeu, c)) ? "M " : "N ").Append(c).Append('\n'); }
            File.WriteAllText(Path.Combine(s, JOURNAL), J.ToString(), new UTF8Encoding(false));
            try {
                // 3. textes, puis executable, puis ecrans
                Dire("Textes...", "Texts..."); foreach (Ligne l in L) { if (l.genre != "F") continue; string p = Chemin(jeu, l.chemin); byte[] r = Appliquer(File.ReadAllBytes(p), Donnee(z, l.entree), l.t2); Verifier(r, l); Garder(jeu, l.chemin); Ecrire(p, r); }
                Garder(jeu, rel); Ecrire(exe, neuf);
                Dire("Écrans et images (une minute environ)...", "Screens and images (about a minute)..."); Garder(jeu, ARCHIVE); string garde = Chemin(s, ARCHIVE); int fait = 0, total = 0; foreach (Ligne l in L) if (l.genre == "A" || l.genre == "V") total++;
                File.Copy(garde, archive); File.SetAttributes(archive, FileAttributes.Normal);
                using (FileStream f = File.OpenRead(garde)) using (FileStream o = new FileStream(archive, FileMode.Open, FileAccess.ReadWrite)) {
                    L.Sort((a, b) => string.CompareOrdinal(a.chemin, b.chemin)); byte[] tete = Lire(o, 0, 0x100); long fin = o.Length;
                    foreach (Ligne l in L) {
                        if (l.genre != "A" && l.genre != "V") continue; Entree e = es[l.chemin]; byte[] a = Contenu(f, e);
                        if (Sha(a) != l.sha1) throw new Arret(D("ACROBATA.xaf n'est pas celui du jeu d'origine.", "ACROBATA.xaf is not the original one.")); byte[] r = Appliquer(a, Donnee(z, l.entree), l.t2); Verifier(r, l);
                        string c = "data/ACROBATA/" + l.chemin; if (File.Exists(Chemin(jeu, c))) Garder(jeu, c); Ecrire(Chemin(jeu, c), r);
                        if (l.genre == "A") {
                            long champs = 0x100 + (long)e.i * 0xB0 + 0x80; o.Position = fin; o.Write(r, 0, r.Length); byte[] vide = new byte[(SECTEUR - r.Length % SECTEUR) % SECTEUR]; o.Write(vide, 0, vide.Length); long secteur = fin / SECTEUR; fin = o.Position;
                            Poser(o, champs, 1); Poser(o, champs + 0x14, (uint)r.Length); Poser(o, champs + 0x18, (uint)r.Length); Poser(o, champs + 0x20, (uint)secteur);
                        }
                        fait++; if (fait % 50 == 0) Console.WriteLine("  " + fait + " / " + total);
                    }
                    long sect = fin / SECTEUR, idx = BitConverter.ToInt64(tete, 0x20); Buffer.BlockCopy(BitConverter.GetBytes(sect), 0, tete, 0x18, 8); Buffer.BlockCopy(BitConverter.GetBytes(sect - idx), 0, tete, 0x28, 8); o.Position = 0; o.Write(tete, 0, 0x100);
                }
                foreach (Ligne l in L) if (l.genre == "Z" && (new FileInfo(archive).Length != l.t2 || ShaFichier(archive) != l.sha2)) throw new Arret(D("L'archive terminée n'est pas celle attendue.", "The finished archive is not the expected one."));
            } catch (Exception) { Dire("Problème pendant l'installation : je remets le jeu d'origine.", "Something went wrong: putting the original game back."); Remettre(jeu); throw; }
            Dire("Terminé. Exécutable modifié : " + rel + ". Les fichiers d'origine sont dans le dossier " + SAUVE + ".", "Done. Patched executable: " + rel + ". The original files are in the folder " + SAUVE + ".");
        }
    }
    static void Verifier(byte[] r, Ligne l) { if (Sha(r) != l.sha2) throw new Arret(D("Contrôle raté : ", "Check failed: ") + l.chemin); }
    static void Garder(string jeu, string c) { Pousser(Chemin(jeu, c), Chemin(Path.Combine(jeu, SAUVE), c)); }
    static void Poser(FileStream o, long p, uint v) { o.Position = p; o.Write(BitConverter.GetBytes(v), 0, 4); }
}
