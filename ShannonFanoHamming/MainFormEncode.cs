// Вар. 70 — вкладка кодирования (обработчики кнопок)
namespace ShannonFanoHamming
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Windows.Forms;

    public partial class MainForm
    {
        void btnEncode_Click(object sender, EventArgs ev)
        {
            string srcTxt = txtInput.Text;
            if (string.IsNullOrEmpty(srcTxt))
            {
                MessageBox.Show("Введите исходный текст.", "Ошибка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _sfTable     = ShannonFanoLogic.BuildTable(srcTxt);
            _encodedBits = ShannonFanoLogic.Encode(srcTxt, _sfTable);
            txtEncBits.Text = _encodedBits;
            LoadSFGrid(dgvSFTable, _sfTable);
            List<string> blockLst = ShannonFanoLogic.PartitionBits(
                                        _encodedBits, 4, out _paddingCount);
            _hammingRows = new List<HammingRow>();
            for (int bi = 0; bi < blockLst.Count; bi++)
                _hammingRows.Add(Hamming84Encoder.EncodeBlock(blockLst[bi]));
            LoadHammingGrid();
            LoadStats();
            btnToChannel.Enabled = true;
        }

        void LoadSFGrid(DataGridView grd, List<SFEntry> tbl)
        {
            grd.Columns.Clear(); grd.Rows.Clear();
            grd.Columns.Add("C1", "Символ x_i");
            grd.Columns.Add("C2", "Частота");
            grd.Columns.Add("C3", "Вероятность");
            grd.Columns.Add("C4", "Код");
            for (int i = 0; i < tbl.Count; i++)
                grd.Rows.Add(tbl[i].Symbol.ToString(), tbl[i].Freq,
                             tbl[i].Prob.ToString("F4"), tbl[i].Code);
        }

        void LoadHammingGrid()
        {
            dgvHamming.Columns.Clear(); dgvHamming.Rows.Clear();
            dgvHamming.Columns.Add("H1", "Информационные биты (4 бита)");
            dgvHamming.Columns.Add("H2", "Проверочные биты (3 бита)");
            dgvHamming.Columns.Add("H3", "Бит чётности (1 бит)");
            dgvHamming.Columns.Add("H4", "Полная конструкция (8 бит)");
            for (int i = 0; i < _hammingRows.Count; i++)
                dgvHamming.Rows.Add(_hammingRows[i].InfoBits4, _hammingRows[i].CheckBits3,
                                    _hammingRows[i].ParityBit1, _hammingRows[i].FullWord8);
        }

        void LoadStats()
        {
            double en  = ShannonFanoLogic.CalcEntropy(_sfTable);
            double av  = ShannonFanoLogic.CalcAvgLen(_sfTable);
            double hm  = ShannonFanoLogic.CalcHmax(_sfTable);
            double ar  = ShannonFanoLogic.CalcAbsRed(_sfTable);
            double rr  = ShannonFanoLogic.CalcRelRed(_sfTable);
            var sb = new StringBuilder();
            sb.AppendLine("d_min(базовое)=3, d_min(расш.)=4");
            sb.AppendLine("Граница Хэмминга: 2^4=16 >= 1+7=8 (код не является совершенным)");
            sb.AppendLine(string.Format("H(X)  = {0:F4} бит/символ", en));
            sb.AppendLine(string.Format("l_cp  = {0:F4} бит/символ", av));
            sb.AppendLine(string.Format("H_max = {0:F4} бит/символ", hm));
            sb.AppendLine(string.Format("Абс. избыточность = {0:F4} бит/символ", ar));
            sb.AppendLine(string.Format("Отн. избыточность = {0:F4} ({1:F2}%)", rr, rr * 100.0));
            txtStats.Text = sb.ToString();
        }

        void btnClear1_Click(object sender, EventArgs ev)
        {
            txtInput.Clear(); txtEncBits.Clear(); txtStats.Clear();
            dgvSFTable.Rows.Clear(); dgvSFTable.Columns.Clear();
            dgvHamming.Rows.Clear(); dgvHamming.Columns.Clear();
            _sfTable = null; _encodedBits = null;
            _hammingRows = null; _paddingCount = 0;
            btnToChannel.Enabled = false;
        }
    }
}
