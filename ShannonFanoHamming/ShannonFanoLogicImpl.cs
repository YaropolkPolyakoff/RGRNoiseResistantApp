// Вар. 70 — реализация алгоритма Шеннона-Фано (часть 2)
namespace ShannonFanoHamming
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public static partial class ShannonFanoLogic
    {
        public static List<SFEntry> BuildTable(string inText)
        {
            if (string.IsNullOrEmpty(inText))
                throw new ArgumentException("Пустой текст.");
            var fd = new Dictionary<char, int>();
            foreach (char ch in inText)
            {
                int prev = 0; fd.TryGetValue(ch, out prev); fd[ch] = prev + 1;
            }
            int N = inText.Length;
            var keys = new List<char>(fd.Keys);
            keys.Sort(delegate(char a, char b) { int r = fd[b] - fd[a]; return r != 0 ? r : a.CompareTo(b); });
            var rows = new List<SFEntry>();
            foreach (char k in keys)
                rows.Add(new SFEntry { Symbol = k, Freq = fd[k], Prob = (double)fd[k] / N });
            if (rows.Count == 1) { rows[0].Code = "0"; return rows; }
            RecSF(rows, 0, rows.Count - 1);
            return rows;
        }

        static void RecSF(List<SFEntry> rows, int lo, int hi)
        {
            if (lo >= hi) return;
            double s = 0.0; for (int i = lo; i <= hi; i++) s += rows[i].Prob;
            double r2 = 0.0; int sp2 = lo; double bst2 = double.MaxValue;
            for (int i = lo; i < hi; i++)
            {
                r2 += rows[i].Prob;
                double d2 = Math.Abs(r2 - (s - r2));
                if (d2 < bst2) { bst2 = d2; sp2 = i; }
            }
            for (int i = lo; i <= sp2; i++) rows[i].Code += "0";
            for (int i = sp2 + 1; i <= hi; i++) rows[i].Code += "1";
            RecSF(rows, lo, sp2); RecSF(rows, sp2 + 1, hi);
        }

        public static string Encode(string text, List<SFEntry> tbl)
        {
            var mp2 = new Dictionary<char, string>();
            foreach (SFEntry e in tbl) mp2[e.Symbol] = e.Code;
            var sb2 = new StringBuilder();
            foreach (char c in text) sb2.Append(mp2[c]);
            return sb2.ToString();
        }

        // методы Decode, CalcEntropy, CalcAvgLen и пр. — в ShannonFanoMath.cs
    }
}
