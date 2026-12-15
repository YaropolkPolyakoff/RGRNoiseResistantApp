// Вариант 70 — интерфейс данных
namespace ShannonFanoHamming
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    // Запись таблицы Шеннона-Фано
    public sealed class SFEntry
    {
        public char Symbol;
        public int Freq;
        public double Prob;
        public string Code = "";
    }

    // Результат кодирования Шеннона-Фано
    public sealed class SFResult
    {
        public List<SFEntry> Table;
        public string EncodedBits;
        public int PaddingAdded;
        public List<string> Blocks;
        public double Entropy;
        public double AvgLen;
        public double Hmax;
        public double AbsRedundancy;
        public double RelRedundancy;
    }

    public static partial class ShannonFanoLogic
    {
    }
}
