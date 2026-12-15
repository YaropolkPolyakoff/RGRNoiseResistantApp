// Вар. 70 — данные и матрицы кода Хэмминга (8,4) с расширенным битом чётности
namespace ShannonFanoHamming
{
    public sealed class HammingRow
    {
        public string InfoBits4;      // 4 информационных бита
        public string CheckBits3;     // 3 проверочных бита
        public string ParityBit1;     // 1 бит чётности
        public string FullWord8;      // полная 8-битная конструкция
    }

    public sealed class DecodeRow
    {
        public string Sent8;          // переданная конструкция
        public string Received8;      // принятая конструкция (редактируется)
        public string S4bit;          // общий бит чётности s4
        public string Syndrome3;      // синдром S (3 бита)
        public string StatusText;     // статус ошибки
        public string FixedInfo4;     // исправленные информационные биты
    }

    public static class Hamming84Logic
    {
        // Матрица H (3x7) вариант 70
        static readonly int[,] MatH = new int[3, 7]
        {
            { 1, 1, 0, 1, 1, 0, 0 },
            { 1, 0, 1, 1, 0, 1, 0 },
            { 0, 1, 1, 1, 0, 0, 1 }
        };

        // Порождающая матрица G (4x7): первые 4 столбца = единичная, последние 3 = P^T
        // Из H = [P | I3], G = [I4 | P^T]
        // Столбцы H (позиции 1-7): h1=(1,1,0), h2=(1,0,1), h3=(0,1,1), h4=(1,1,1), h5=(1,0,0), h6=(0,1,0), h7=(0,0,1)
        // Информационные позиции: 1,2,3,4 -> проверочные позиции: 5,6,7
        // G строки: i-й ряд единичной матрицы + вычисленные проверочные биты
        static readonly int[,] MatG = new int[4, 7]
        {
            { 1, 0, 0, 0,  1, 1, 0 },
            { 0, 1, 0, 0,  1, 0, 1 },
            { 0, 0, 1, 0,  0, 1, 1 },
            { 0, 0, 0, 1,  1, 1, 1 }
        };

        // Расширенная проверочная матрица H_ext (4x8): добавлена строка единиц и столбец бита чётности
        static readonly int[,] MatHext = new int[4, 8]
        {
            { 1, 1, 0, 1, 1, 0, 0,  0 },
            { 1, 0, 1, 1, 0, 1, 0,  0 },
            { 0, 1, 1, 1, 0, 0, 1,  0 },
            { 1, 1, 1, 1, 1, 1, 1,  1 }
        };

        public static int[,] GetH()    => MatH;
        public static int[,] GetG()    => MatG;
        public static int[,] GetHext() => MatHext;
    }
}
