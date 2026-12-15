// Вар. 70 — суперкласс
namespace ShannonFanoHamming
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public static partial class ShannonFanoLogic
    {
        public static string DecodeText(string inputBits, List<SFEntry> codeTable)
        {
            var reverseCodebook = new Dictionary<string, char>();
            foreach (SFEntry entry in codeTable)
                reverseCodebook.Add(entry.Code, entry.Symbol);
            var decoded   = new StringBuilder();
            var candidate = new StringBuilder();
            foreach (char bit in inputBits)
            {
                candidate.Append(bit);
                char symbol;
                if (reverseCodebook.TryGetValue(candidate.ToString(), out symbol))
                {
                    decoded.Append(symbol);
                    candidate.Remove(0, candidate.Length);
                }
            }
            if (candidate.Length > 0) decoded.Append('*');
            return decoded.ToString();
        }

        public static List<string> PartitionBits(string inputBits, int blockLen, out int addedZeros)
        {
            int leftover = inputBits.Length % blockLen;
            addedZeros   = leftover == 0 ? 0 : blockLen - leftover;
            string padded  = inputBits + new string('0', addedZeros);
            var segments   = new List<string>();
            for (int pos = 0; pos < padded.Length; pos += blockLen)
                segments.Add(padded.Substring(pos, blockLen));
            return segments;
        }
    }
}
