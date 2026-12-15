// Вар. 70 — передача в канал
namespace ShannonFanoHamming
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public partial class MainForm
    {
        void btnToChannel_Click(object sender, EventArgs ev)
        {
            if (_sfTable == null || _hammingRows == null) return;
            LoadSFGrid(dgvSFTable2, _sfTable);
            SetupReceivedGrid();
            dgvDecResult.Rows.Clear();
            dgvDecResult.Columns.Clear();
            txtDecText.Clear();
            btnDecode.Enabled = true;
            tabControl1.SelectedIndex = 1;
        }

        void SetupReceivedGrid()
        {
            dgvReceived.Columns.Clear(); dgvReceived.Rows.Clear();
            dgvReceived.Columns.Add("sC", "Переданная (8 бит)");
            dgvReceived.Columns["sC"].ReadOnly = true;
            var col2 = new DataGridViewTextBoxColumn { Name = "rC", HeaderText = "Принятая (8 бит)", ReadOnly = false };
            dgvReceived.Columns.Add(col2);
            for (int i = 0; i < _hammingRows.Count; i++)
                dgvReceived.Rows.Add(_hammingRows[i].FullWord8, _hammingRows[i].FullWord8);
        }

        void dgvReceived_CellEndEdit(object sender, DataGridViewCellEventArgs ev)
        {
            if (ev.ColumnIndex != 1 || ev.RowIndex < 0) return;
            var cell  = dgvReceived.Rows[ev.RowIndex].Cells[1];
            string nv = cell.Value == null ? "" : cell.Value.ToString();
            bool ok   = nv.Length == 8;
            if (ok) for (int k = 0; k < 8 && ok; k++) ok = nv[k] == '0' || nv[k] == '1';
            if (!ok)
            {
                cell.Value = dgvReceived.Rows[ev.RowIndex].Cells[0].Value;
                MessageBox.Show("Только строки из 0 и 1 длиной 8 символов.", "Ошибка ввода",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string orig = dgvReceived.Rows[ev.RowIndex].Cells[0].Value.ToString();
            cell.Style.BackColor = (nv == orig) ? Color.White : Color.LightCoral;
        }
    }
}
