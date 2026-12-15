// Вар. 70 — модульные тесты кода Хэмминга (8,4)
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShannonFanoHamming;

namespace ShannonFanoHamming.Tests
{
    [TestClass]
    public class Hamming84Tests
    {
        // Тест 3: кодирование 1011 -> 10110100
        [TestMethod]
        public void Test_Encode_1011()
        {
            HammingRow row = Hamming84Encoder.EncodeBlock("1011");
            Assert.AreEqual("1011", row.InfoBits4,  "информационные биты");
            Assert.AreEqual("010",  row.CheckBits3, "проверочные биты");
            Assert.AreEqual("0",    row.ParityBit1, "бит чётности");
            Assert.AreEqual("10110100", row.FullWord8, "полная конструкция");
        }

        // Тест 4: декодирование без ошибок
        [TestMethod]
        public void Test_Decode_NoError()
        {
            DecodeRow dr = Hamming84Decoder.DecodeBlock("10110100", "10110100");
            Assert.AreEqual("000",  dr.Syndrome3,  "синдром");
            Assert.AreEqual("0",    dr.S4bit,      "s4");
            Assert.AreEqual("нет ошибок", dr.StatusText, "статус");
            Assert.AreEqual("1011", dr.FixedInfo4, "исправленные биты");
        }

        // Тест 5: одна ошибка в 1-м информационном бите (инвертирован бит 1)
        // переданное 10110100, принятое 00110100 -> синдром 110, s4=1
        [TestMethod]
        public void Test_Decode_OneError_Bit1()
        {
            DecodeRow dr = Hamming84Decoder.DecodeBlock("10110100", "00110100");
            Assert.AreEqual("110", dr.Syndrome3, "синдром");
            Assert.AreEqual("1",   dr.S4bit,     "s4");
            Assert.IsTrue(dr.StatusText.Contains("позиции 1"), "статус содержит позицию 1");
            Assert.AreEqual("1011", dr.FixedInfo4, "исправленные биты");
        }

        // Тест 6: одна ошибка в 6-м бите (проверочный бит)
        // переданное 10110100, принятое 10110000 -> синдром 010, s4=1
        [TestMethod]
        public void Test_Decode_OneError_Bit6()
        {
            DecodeRow dr = Hamming84Decoder.DecodeBlock("10110100", "10110000");
            Assert.AreEqual("010", dr.Syndrome3, "синдром");
            Assert.AreEqual("1",   dr.S4bit,     "s4");
            Assert.IsTrue(dr.StatusText.Contains("позиции 6"), "статус содержит позицию 6");
            Assert.AreEqual("1011", dr.FixedInfo4, "исправленные биты");
        }

        // Тест 7: одна ошибка в бите чётности (8-й позиции)
        // переданное 10110100, принятое 10110101 -> синдром 000, s4=1
        [TestMethod]
        public void Test_Decode_OneError_ParityBit8()
        {
            DecodeRow dr = Hamming84Decoder.DecodeBlock("10110100", "10110101");
            Assert.AreEqual("000", dr.Syndrome3, "синдром");
            Assert.AreEqual("1",   dr.S4bit,     "s4");
            Assert.IsTrue(dr.StatusText.Contains("бите чётности 8"), "статус указывает на 8-й бит");
            Assert.AreEqual("1011", dr.FixedInfo4, "исправленные биты");
        }

        // Тест 8: две ошибки
        // переданное 10110100, принятое 01110100 -> синдром 011, s4=0
        [TestMethod]
        public void Test_Decode_TwoErrors()
        {
            DecodeRow dr = Hamming84Decoder.DecodeBlock("10110100", "01110100");
            Assert.AreEqual("011", dr.Syndrome3, "синдром");
            Assert.AreEqual("0",   dr.S4bit,     "s4");
            Assert.IsTrue(dr.StatusText.Contains("две ошибки"), "статус указывает на 2 ошибки");
        }

        // Тест 9: три ошибки (ложное исправление 8-го бита)
        // переданное 10110100, принятое 01010100 -> синдром 000, s4=1
        // -> расширенный код «исправляет» 8-й бит (ложно), информационные биты 0101
        [TestMethod]
        public void Test_Decode_ThreeErrors_FalseCorrection()
        {
            DecodeRow dr = Hamming84Decoder.DecodeBlock("10110100", "01010100");
            Assert.AreEqual("000", dr.Syndrome3, "синдром");
            Assert.AreEqual("1",   dr.S4bit,     "s4");
            // расширенный алгоритм: S=000, s4=1 -> исправляет 8-й бит (ложно)
            Assert.IsTrue(dr.StatusText.Contains("бите чётности 8"),
                          "три ошибки дают S=000 s4=1 -> ложная коррекция 8-го бита");
            // информационные биты без исправления = 0101
            Assert.AreEqual("0101", dr.FixedInfo4, "ложно исправленные биты 0101");
        }
    }
}
