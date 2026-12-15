// Вар. 70 — модульные тесты алгоритма Шеннона-Фано
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ShannonFanoHamming;
using System.Collections.Generic;

namespace ShannonFanoHamming.Tests
{
    [TestClass]
    public class ShannonFanoTests
    {
        // Тест 1: «аааабааабааббб» -> a=0, б=1
        [TestMethod]
        public void Test_AaaBbb_Codes()
        {
            var tbl = ShannonFanoLogic.BuildTable("аааабааабааббб");
            var map = new Dictionary<char, string>();
            foreach (SFEntry e in tbl) map[e.Symbol] = e.Code;
            Assert.AreEqual("0", map['а'], "код символа 'а'");
            Assert.AreEqual("1", map['б'], "код символа 'б'");
        }

        [TestMethod]
        public void Test_AaaBbb_EncodedString()
        {
            string src = "аааабааабааббб";
            var tbl = ShannonFanoLogic.BuildTable(src);
            string encoded = ShannonFanoLogic.Encode(src, tbl);
            Assert.AreEqual("00001000100111", encoded);
        }

        [TestMethod]
        public void Test_AaaBbb_Decode()
        {
            var tbl = ShannonFanoLogic.BuildTable("аааабааабааббб");
            string decoded = ShannonFanoLogic.DecodeText("00001000100111", tbl);
            Assert.AreEqual("аааабааабааббб", decoded);
        }

        // Тест 2: «АБВГАББА» — статистические характеристики
        [TestMethod]
        public void Test_ABVG_Entropy()
        {
            var tbl = ShannonFanoLogic.BuildTable("АБВГАББА");
            double ent = ShannonFanoLogic.CalcEntropy(tbl);
            Assert.IsTrue(System.Math.Abs(ent - 1.8113) < 0.001,
                          "энтропия ~1.8113, получено " + ent.ToString("F4"));
        }

        [TestMethod]
        public void Test_ABVG_AvgLen()
        {
            var tbl = ShannonFanoLogic.BuildTable("АБВГАББА");
            double avg = ShannonFanoLogic.CalcAvgLen(tbl);
            Assert.IsTrue(System.Math.Abs(avg - 1.875) < 0.001,
                          "средняя длина ~1.875, получено " + avg.ToString("F4"));
        }

        [TestMethod]
        public void Test_ABVG_RelRedundancy()
        {
            var tbl = ShannonFanoLogic.BuildTable("АБВГАББА");
            double relRed = ShannonFanoLogic.CalcRelRed(tbl);
            Assert.IsTrue(System.Math.Abs(relRed - 0.0944) < 0.002,
                          "отн. избыточность ~9.44%, получено " + (relRed * 100).ToString("F2") + "%");
        }
    }
}
