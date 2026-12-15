// Вар. 70 — кодирование блока Хэмминга (8,4)
namespace ShannonFanoHamming
{
    using System;
    using System.Text;

    public static class Hamming84Encoder
    {
        static readonly int[,] G4x7 = new int[4, 7]
        {
            { 1, 0, 0, 0,  1, 1, 0 },
            { 0, 1, 0, 0,  1, 0, 1 },
            { 0, 0, 1, 0,  0, 1, 1 },
            { 0, 0, 0, 1,  1, 1, 1 }
        };

        // кодируем 4-битный информационный блок в 8-битную конструкцию
        public static HammingRow EncodeBlock(string info4)
        {
            if (info4 == null || info4.Length != 4)
                throw new ArgumentException("Блок должен содержать ровно 4 бита.");

            int[] d = new int[4];
            for (int i = 0; i < 4; i++) d[i] = info4[i] - '0';

            // умножение d*G mod 2 -> 7-битное кодовое слово
            int[] cw = new int[7];
            for (int col = 0; col < 7; col++)
            {
                int s = 0;
                for (int row = 0; row < 4; row++) s += d[row] * G4x7[row, col];
                cw[col] = s % 2;
            }

            // бит чётности = XOR всех 7 бит
            int parity = 0;
            for (int i = 0; i < 7; i++) parity ^= cw[i];

            var sbCW = new StringBuilder();
            for (int i = 0; i < 7; i++) sbCW.Append(cw[i]);
            string cw7    = sbCW.ToString();
            string full8  = cw7 + parity.ToString();
            string chk3   = cw7.Substring(4, 3);

            return new HammingRow
            {
                InfoBits4 = info4, CheckBits3 = chk3,
                ParityBit1 = parity.ToString(), FullWord8 = full8
            };
        }
    }
}
