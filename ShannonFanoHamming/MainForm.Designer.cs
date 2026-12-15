// Вариант 70 — Designer MainForm
namespace ShannonFanoHamming
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1   = new System.Windows.Forms.TabControl();
            this.tabPage1      = new System.Windows.Forms.TabPage();
            this.tabPage2      = new System.Windows.Forms.TabPage();
            this.lblInputText  = new System.Windows.Forms.Label();
            this.txtInput      = new System.Windows.Forms.TextBox();
            this.btnEncode     = new System.Windows.Forms.Button();
            this.btnClear1     = new System.Windows.Forms.Button();
            this.lblSFTable    = new System.Windows.Forms.Label();
            this.dgvSFTable    = new System.Windows.Forms.DataGridView();
            this.lblEncBits    = new System.Windows.Forms.Label();
            this.txtEncBits    = new System.Windows.Forms.TextBox();
            this.grpMatrices   = new System.Windows.Forms.GroupBox();
            this.lblMatH       = new System.Windows.Forms.Label();
            this.txtMatH       = new System.Windows.Forms.TextBox();
            this.lblMatG       = new System.Windows.Forms.Label();
            this.txtMatG       = new System.Windows.Forms.TextBox();
            this.lblMatHext    = new System.Windows.Forms.Label();
            this.txtMatHext    = new System.Windows.Forms.TextBox();
            this.lblHmmTbl     = new System.Windows.Forms.Label();
            this.dgvHamming    = new System.Windows.Forms.DataGridView();
            this.grpStats      = new System.Windows.Forms.GroupBox();
            this.txtStats      = new System.Windows.Forms.TextBox();
            this.btnToChannel  = new System.Windows.Forms.Button();
            this.lblSFTable2   = new System.Windows.Forms.Label();
            this.dgvSFTable2   = new System.Windows.Forms.DataGridView();
            this.lblRcvdTbl    = new System.Windows.Forms.Label();
            this.dgvReceived   = new System.Windows.Forms.DataGridView();
            this.btnDecode     = new System.Windows.Forms.Button();
            this.btnClear2     = new System.Windows.Forms.Button();
            this.lblDecTbl     = new System.Windows.Forms.Label();
            this.dgvDecResult  = new System.Windows.Forms.DataGridView();
            this.lblDecText    = new System.Windows.Forms.Label();
            this.txtDecText    = new System.Windows.Forms.TextBox();

            // tabControl1
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);

            // tabPage1
            this.tabPage1.Text       = "Первое окно: Кодирование";
            this.tabPage1.AutoScroll = true;
            this.tabPage1.Controls.Add(this.lblInputText);
            this.tabPage1.Controls.Add(this.txtInput);
            this.tabPage1.Controls.Add(this.btnEncode);
            this.tabPage1.Controls.Add(this.btnClear1);
            this.tabPage1.Controls.Add(this.lblSFTable);
            this.tabPage1.Controls.Add(this.dgvSFTable);
            this.tabPage1.Controls.Add(this.lblEncBits);
            this.tabPage1.Controls.Add(this.txtEncBits);
            this.tabPage1.Controls.Add(this.grpMatrices);
            this.tabPage1.Controls.Add(this.lblHmmTbl);
            this.tabPage1.Controls.Add(this.dgvHamming);
            this.tabPage1.Controls.Add(this.grpStats);
            this.tabPage1.Controls.Add(this.btnToChannel);
            // lblInputText
            this.lblInputText.Text     = "Исходный текст:";
            this.lblInputText.Location = new System.Drawing.Point(10, 10);
            this.lblInputText.Size     = new System.Drawing.Size(120, 20);

            // txtInput
            this.txtInput.Location = new System.Drawing.Point(135, 8);
            this.txtInput.Size     = new System.Drawing.Size(390, 22);

            // btnEncode
            this.btnEncode.Text     = "Закодировать";
            this.btnEncode.Location = new System.Drawing.Point(535, 6);
            this.btnEncode.Size     = new System.Drawing.Size(110, 26);
            this.btnEncode.Click   += new System.EventHandler(this.btnEncode_Click);

            // btnClear1
            this.btnClear1.Text     = "Очистить";
            this.btnClear1.Location = new System.Drawing.Point(655, 6);
            this.btnClear1.Size     = new System.Drawing.Size(90, 26);
            this.btnClear1.Click   += new System.EventHandler(this.btnClear1_Click);

            // lblSFTable
            this.lblSFTable.Text     = "Кодировочная таблица Шеннона-Фано:";
            this.lblSFTable.Location = new System.Drawing.Point(10, 40);
            this.lblSFTable.Size     = new System.Drawing.Size(260, 18);

            // dgvSFTable
            this.dgvSFTable.Location           = new System.Drawing.Point(10, 60);
            this.dgvSFTable.Size               = new System.Drawing.Size(500, 160);
            this.dgvSFTable.ReadOnly           = true;
            this.dgvSFTable.AllowUserToAddRows = false;
            this.dgvSFTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;

            // lblEncBits
            this.lblEncBits.Text     = "Закодированный текст (биты):";
            this.lblEncBits.Location = new System.Drawing.Point(10, 228);
            this.lblEncBits.Size     = new System.Drawing.Size(220, 18);

            // txtEncBits
            this.txtEncBits.Location   = new System.Drawing.Point(10, 248);
            this.txtEncBits.Size       = new System.Drawing.Size(730, 22);
            this.txtEncBits.ReadOnly   = true;
            this.txtEncBits.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;

            // grpMatrices
            this.grpMatrices.Text     = "Матрицы кода Хэмминга (вариант 70)";
            this.grpMatrices.Location = new System.Drawing.Point(10, 278);
            this.grpMatrices.Size     = new System.Drawing.Size(730, 180);
            this.grpMatrices.Controls.Add(this.lblMatH);
            this.grpMatrices.Controls.Add(this.txtMatH);
            this.grpMatrices.Controls.Add(this.lblMatG);
            this.grpMatrices.Controls.Add(this.txtMatG);
            this.grpMatrices.Controls.Add(this.lblMatHext);
            this.grpMatrices.Controls.Add(this.txtMatHext);

            this.lblMatH.Text = "H (3×7):"; this.lblMatH.Location = new System.Drawing.Point(5, 20); this.lblMatH.Size = new System.Drawing.Size(70, 18);
            this.txtMatH.Location = new System.Drawing.Point(5, 40); this.txtMatH.Size = new System.Drawing.Size(220, 110);
            this.txtMatH.Multiline = true; this.txtMatH.ReadOnly = true; this.txtMatH.Font = new System.Drawing.Font("Courier New", 9f);

            this.lblMatG.Text = "G (4×7):"; this.lblMatG.Location = new System.Drawing.Point(240, 20); this.lblMatG.Size = new System.Drawing.Size(70, 18);
            this.txtMatG.Location = new System.Drawing.Point(240, 40); this.txtMatG.Size = new System.Drawing.Size(220, 110);
            this.txtMatG.Multiline = true; this.txtMatG.ReadOnly = true; this.txtMatG.Font = new System.Drawing.Font("Courier New", 9f);

            this.lblMatHext.Text = "H_расш (4×8):"; this.lblMatHext.Location = new System.Drawing.Point(475, 20); this.lblMatHext.Size = new System.Drawing.Size(110, 18);
            this.txtMatHext.Location = new System.Drawing.Point(475, 40); this.txtMatHext.Size = new System.Drawing.Size(240, 110);
            this.txtMatHext.Multiline = true; this.txtMatHext.ReadOnly = true; this.txtMatHext.Font = new System.Drawing.Font("Courier New", 9f);

            // lblHmmTbl
            this.lblHmmTbl.Text     = "Код Хэмминга: кодовые конструкции:";
            this.lblHmmTbl.Location = new System.Drawing.Point(10, 466);
            this.lblHmmTbl.Size     = new System.Drawing.Size(280, 18);

            // dgvHamming
            this.dgvHamming.Location           = new System.Drawing.Point(10, 486);
            this.dgvHamming.Size               = new System.Drawing.Size(730, 180);
            this.dgvHamming.ReadOnly           = true;
            this.dgvHamming.AllowUserToAddRows = false;
            this.dgvHamming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;

            // grpStats
            this.grpStats.Text     = "Расчётные характеристики кода";
            this.grpStats.Location = new System.Drawing.Point(10, 674);
            this.grpStats.Size     = new System.Drawing.Size(730, 155);
            this.grpStats.Controls.Add(this.txtStats);
            this.txtStats.Location = new System.Drawing.Point(5, 20); this.txtStats.Size = new System.Drawing.Size(715, 125);
            this.txtStats.Multiline = true; this.txtStats.ReadOnly = true; this.txtStats.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            // btnToChannel
            this.btnToChannel.Text     = "Передача по каналу связи →";
            this.btnToChannel.Location = new System.Drawing.Point(10, 837);
            this.btnToChannel.Size     = new System.Drawing.Size(220, 28);
            this.btnToChannel.Enabled  = false;
            this.btnToChannel.Click   += new System.EventHandler(this.btnToChannel_Click);

            // tabPage2
            this.tabPage2.Text       = "Второе окно: Канал связи и декодирование";
            this.tabPage2.AutoScroll = true;
            this.tabPage2.Controls.Add(this.lblSFTable2);
            this.tabPage2.Controls.Add(this.dgvSFTable2);
            this.tabPage2.Controls.Add(this.lblRcvdTbl);
            this.tabPage2.Controls.Add(this.dgvReceived);
            this.tabPage2.Controls.Add(this.btnDecode);
            this.tabPage2.Controls.Add(this.btnClear2);
            this.tabPage2.Controls.Add(this.lblDecTbl);
            this.tabPage2.Controls.Add(this.dgvDecResult);
            this.tabPage2.Controls.Add(this.lblDecText);
            this.tabPage2.Controls.Add(this.txtDecText);

            this.lblSFTable2.Text = "Кодировочная таблица Шеннона-Фано:"; this.lblSFTable2.Location = new System.Drawing.Point(10, 10); this.lblSFTable2.Size = new System.Drawing.Size(300, 18);
            this.dgvSFTable2.Location = new System.Drawing.Point(10, 30); this.dgvSFTable2.Size = new System.Drawing.Size(500, 130);
            this.dgvSFTable2.ReadOnly = true; this.dgvSFTable2.AllowUserToAddRows = false;
            this.dgvSFTable2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;

            this.lblRcvdTbl.Text = "Принятые конструкции (редактируйте для внесения ошибок):"; this.lblRcvdTbl.Location = new System.Drawing.Point(10, 168); this.lblRcvdTbl.Size = new System.Drawing.Size(480, 18);
            this.dgvReceived.Location = new System.Drawing.Point(10, 188); this.dgvReceived.Size = new System.Drawing.Size(730, 200);
            this.dgvReceived.AllowUserToAddRows = false;
            this.dgvReceived.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvReceived.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvReceived_CellEndEdit);

            this.btnDecode.Text = "Декодировать и исправить ошибки"; this.btnDecode.Location = new System.Drawing.Point(10, 398); this.btnDecode.Size = new System.Drawing.Size(240, 28);
            this.btnDecode.Enabled = false; this.btnDecode.Click += new System.EventHandler(this.btnDecode_Click);

            this.btnClear2.Text = "Очистить"; this.btnClear2.Location = new System.Drawing.Point(260, 398); this.btnClear2.Size = new System.Drawing.Size(90, 28);
            this.btnClear2.Click += new System.EventHandler(this.btnClear2_Click);

            this.lblDecTbl.Text = "Таблица декодирования:"; this.lblDecTbl.Location = new System.Drawing.Point(10, 434); this.lblDecTbl.Size = new System.Drawing.Size(200, 18);
            this.dgvDecResult.Location = new System.Drawing.Point(10, 454); this.dgvDecResult.Size = new System.Drawing.Size(900, 200);
            this.dgvDecResult.ReadOnly = true; this.dgvDecResult.AllowUserToAddRows = false;
            this.dgvDecResult.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;

            this.lblDecText.Text = "Декодированный текст:"; this.lblDecText.Location = new System.Drawing.Point(10, 662); this.lblDecText.Size = new System.Drawing.Size(180, 18);
            this.txtDecText.Location = new System.Drawing.Point(10, 682); this.txtDecText.Size = new System.Drawing.Size(730, 22); this.txtDecText.ReadOnly = true;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(960, 720);
            this.Controls.Add(this.tabControl1);
            this.Text        = "Теория информации и кодирования — Вариант 70";
            this.MinimumSize = new System.Drawing.Size(980, 760);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage    tabPage1, tabPage2;
        private System.Windows.Forms.Label      lblInputText, lblSFTable, lblEncBits, lblHmmTbl, lblSFTable2, lblRcvdTbl, lblDecTbl, lblDecText;
        private System.Windows.Forms.Label      lblMatH, lblMatG, lblMatHext;
        private System.Windows.Forms.TextBox    txtInput, txtEncBits, txtMatH, txtMatG, txtMatHext, txtStats, txtDecText;
        private System.Windows.Forms.Button     btnEncode, btnClear1, btnToChannel, btnDecode, btnClear2;
        private System.Windows.Forms.DataGridView dgvSFTable, dgvHamming, dgvSFTable2, dgvReceived, dgvDecResult;
        private System.Windows.Forms.GroupBox   grpMatrices, grpStats;
    }
}
