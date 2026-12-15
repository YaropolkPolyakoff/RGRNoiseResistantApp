// Вар. 70 — MainForm конструктор и поля
namespace ShannonFanoHamming
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Text;
    using System.Windows.Forms;

    public partial class MainForm : Form
    {
        private List<SFEntry>    _sfTable;
        private string           _encodedBits;
        private List<HammingRow> _hammingRows;
        private int              _paddingCount;

        public MainForm()
        {
            InitializeComponent();
            ShowMatrices();
        }

        void ShowMatrices()
        {
            int[,] mH  = Hamming84Logic.GetH();
            int[,] mG  = Hamming84Logic.GetG();
            int[,] mHe = Hamming84Logic.GetHext();

            var sb1 = new StringBuilder();
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 7; col++) { sb1.Append(mH[row, col]); sb1.Append(' '); }
                sb1.AppendLine();
            }
            txtMatH.Text = sb1.ToString().Trim();

            var sb2 = new StringBuilder();
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 7; col++) { sb2.Append(mG[row, col]); sb2.Append(' '); }
                sb2.AppendLine();
            }
            txtMatG.Text = sb2.ToString().Trim();

            var sb3 = new StringBuilder();
            for (int row = 0; row < 4; row++)
            {
                for (int col = 0; col < 8; col++) { sb3.Append(mHe[row, col]); sb3.Append(' '); }
                sb3.AppendLine();
            }
            txtMatHext.Text = sb3.ToString().Trim();
        }
    }
}
