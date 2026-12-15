// Вар. 70 — декодирование кода Хэмминга (8,4) с расширенным битом чётности
namespace ShannonFanoHamming
{
    using System;

    public static class Hamming84Decoder
    {
        // Проверочная матрица H^T (7x3)
        static readonly int[,] HT = new int[7, 3]
        {
            { 1, 1, 0 },
            { 1, 0, 1 },
            { 0, 1, 1 },
            { 1, 1, 1 },
            { 1, 0, 0 },
            { 0, 1, 0 },
            { 0, 0, 1 }
        };

        // Декодирование 8-битной принятой конструкции
        public static DecodeRow DecodeBlock(string sent8, string received8)
        {
            if (received8 == null || received8.Length != 8)
                throw new ArgumentException("Принятое слово должно содержать ровно 8 бит.");

            int[] r = new int[8];
            for (int i = 0; i < 8; i++) r[i] = received8[i] - '0';

            // s4 = сумма всех 8 принятых бит mod 2
            int s4 = 0;
            for (int i = 0; i < 8; i++) s4 ^= r[i];

            // синдром S = r[0..6] * H^T mod 2
            int[] syn = new int[3];
            for (int col = 0; col < 3; col++)
            {
                int acc = 0;
                for (int row = 0; row < 7; row++) acc += r[row] * HT[row, col];
                syn[col] = acc % 2;
            }

            string synStr = syn[0].ToString() + syn[1].ToString() + syn[2].ToString();
            bool synZero  = synStr == "000";

            // исправление: копируем принятые биты
            int[] corrected = new int[8];
            for (int i = 0; i < 8; i++) corrected[i] = r[i];

            string status;
            if (synZero && s4 == 0)
            {
                status = "нет ошибок";
            }
            else if (synZero && s4 == 1)
            {
                // ошибка в бите чётности (8-й позиции)
                corrected[7] ^= 1;
                status = "одна ошибка в бите чётности 8 (исправлена)";
            }
            else if (!synZero && s4 == 1)
            {
                // одиночная ошибка: найдём позицию по синдрому
                int errPos = FindErrorPosition(synStr);
                if (errPos >= 1 && errPos <= 7) corrected[errPos - 1] ^= 1;
                status = "одна ошибка в позиции " + errPos.ToString() + " (исправлена)";
            }
            else
            {
                // двойная ошибка
                status = "две ошибки (неисправимы)";
            }

            string fixed7 = corrected[0].ToString() + corrected[1].ToString() + corrected[2].ToString() + corrected[3].ToString()
                          + corrected[4].ToString() + corrected[5].ToString() + corrected[6].ToString();
            string info4  = corrected[0].ToString() + corrected[1].ToString() + corrected[2].ToString() + corrected[3].ToString();

            return new DecodeRow { Sent8 = sent8, Received8 = received8,
                S4bit = s4.ToString(), Syndrome3 = synStr, StatusText = status, FixedInfo4 = info4 };
        }

        static int FindErrorPosition(string synStr)
        {
            // столбцы H (позиции 1-7):
            string[] cols = { "110", "101", "011", "111", "100", "010", "001" };
            for (int i = 0; i < cols.Length; i++)
                if (cols[i] == synStr) return i + 1;
            return -1;
        }
    }
}
