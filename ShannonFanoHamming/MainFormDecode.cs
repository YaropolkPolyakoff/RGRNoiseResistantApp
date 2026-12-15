// Вар. 70 — декодирование во втором окне
namespace ShannonFanoHamming
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Windows.Forms;

    public partial class MainForm
    {
        void btnDecode_Click(object sender, EventArgs ev)
        {
            if (_sfTable == null || _hammingRows == null)
            {
                MessageBox.Show("Сначала выполните кодирование.",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvDecResult.Columns.Clear(); dgvDecResult.Rows.Clear();
            dgvDecResult.Columns.Add("D1", "Переданная (8 бит)");
            dgvDecResult.Columns.Add("D2", "Принятая с помехами (8 бит)");
            dgvDecResult.Columns.Add("D3", "s4");
            dgvDecResult.Columns.Add("D4", "Синдром S (3 бита)");
            dgvDecResult.Columns.Add("D5", "Статус / Анализ ошибки");
            dgvDecResult.Columns.Add("D6", "Исправленные инф. биты (4 бита)");

            var allInfoBits = new StringBuilder();
            for (int ri = 0; ri < dgvReceived.Rows.Count; ri++)
            {
                string sent8  = dgvReceived.Rows[ri].Cells[0].Value.ToString();
                string rcvd8  = dgvReceived.Rows[ri].Cells[1].Value.ToString();
                DecodeRow dr  = Hamming84Decoder.DecodeBlock(sent8, rcvd8);
                dgvDecResult.Rows.Add(dr.Sent8, dr.Received8, dr.S4bit, dr.Syndrome3,
                                      dr.StatusText, dr.FixedInfo4);
                allInfoBits.Append(dr.FixedInfo4);
            }

            // удаляем добавленные при дополнении нули
            string fullBits = allInfoBits.ToString();
            if (_paddingCount > 0 && fullBits.Length >= _paddingCount)
                fullBits = fullBits.Substring(0, fullBits.Length - _paddingCount);

            // декодируем по таблице Шеннона-Фано
            txtDecText.Text = ShannonFanoLogic.DecodeText(fullBits, _sfTable);
        }

        void btnClear2_Click(object sender, EventArgs ev)
        {
            dgvSFTable2.Rows.Clear(); dgvSFTable2.Columns.Clear();
            dgvReceived.Rows.Clear(); dgvReceived.Columns.Clear();
            dgvDecResult.Rows.Clear(); dgvDecResult.Columns.Clear();
            txtDecText.Clear();
            btnDecode.Enabled = false;
        }
    }
}
