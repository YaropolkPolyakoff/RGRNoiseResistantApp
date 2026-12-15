// Вар. 70 — статистические характеристики кода
namespace ShannonFanoHamming
{
    using System;
    using System.Collections.Generic;

    public static partial class ShannonFanoLogic
    {
        public static double CalcEntropy(List<SFEntry> tbl)
        {
            double h = 0.0;
            foreach (SFEntry e in tbl)
                if (e.Prob > 0.0) h -= e.Prob * Math.Log(e.Prob, 2.0);
            return h;
        }

        public static double CalcAvgLen(List<SFEntry> tbl)
        {
            double avg = 0.0;
            foreach (SFEntry e in tbl) avg += e.Prob * e.Code.Length;
            return avg;
        }

        public static double CalcHmax(List<SFEntry> tbl) => tbl.Count > 1 ? Math.Log(tbl.Count, 2.0) : 0.0;

        public static double CalcAbsRed(List<SFEntry> tbl) => CalcAvgLen(tbl) - CalcEntropy(tbl);

        public static double CalcRelRed(List<SFEntry> tbl)
        {
            double hm = CalcHmax(tbl);
            return hm > 0.0 ? 1.0 - CalcEntropy(tbl) / hm : 0.0;
        }
    }
}
