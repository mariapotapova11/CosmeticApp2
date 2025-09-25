namespace CosmeticApp.WinFormUI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dataGridViewCosmetics = new DataGridView();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonDelete = new Button();
            buttonFind = new Button();
            buttonShowByBrand = new Button();
            buttonShowExpensive = new Button();
            buttonShowAll = new Button();
            panelHeader = new Panel();
            labelHeader = new Label();
            panelControls = new Panel();
            panelFilters = new Panel();
            labelFilters = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCosmetics).BeginInit();
            panelHeader.SuspendLayout();
            panelControls.SuspendLayout();
            panelFilters.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridViewCosmetics
            // 
            dataGridViewCosmetics.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCosmetics.BackgroundColor = Color.White;
            dataGridViewCosmetics.BorderStyle = BorderStyle.Fixed3D;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridViewCosmetics.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCosmetics.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Window;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dataGridViewCosmetics.DefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCosmetics.GridColor = Color.FromArgb(224, 224, 224);
            dataGridViewCosmetics.Location = new Point(20, 80);
            dataGridViewCosmetics.Name = "dataGridViewCosmetics";
            dataGridViewCosmetics.RowHeadersWidth = 51;
            dataGridViewCosmetics.Size = new Size(798, 400);
            dataGridViewCosmetics.TabIndex = 0;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.Green;
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonAdd.ForeColor = Color.White;
            buttonAdd.Location = new Point(20, 20);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(100, 35);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.BackColor = Color.YellowGreen;
            buttonUpdate.FlatStyle = FlatStyle.Flat;
            buttonUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonUpdate.ForeColor = Color.White;
            buttonUpdate.Location = new Point(130, 20);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(100, 35);
            buttonUpdate.TabIndex = 2;
            buttonUpdate.Text = "Обновить";
            buttonUpdate.UseVisualStyleBackColor = false;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = Color.OliveDrab;
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonDelete.ForeColor = Color.White;
            buttonDelete.Location = new Point(240, 20);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(100, 35);
            buttonDelete.TabIndex = 3;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonFind
            // 
            buttonFind.BackColor = Color.YellowGreen;
            buttonFind.FlatStyle = FlatStyle.Flat;
            buttonFind.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonFind.ForeColor = Color.White;
            buttonFind.Location = new Point(20, 72);
            buttonFind.Name = "buttonFind";
            buttonFind.Size = new Size(120, 35);
            buttonFind.TabIndex = 4;
            buttonFind.Text = "Найти по ID";
            buttonFind.UseVisualStyleBackColor = false;
            buttonFind.Click += buttonFind_Click;
            // 
            // buttonShowByBrand
            // 
            buttonShowByBrand.BackColor = Color.OliveDrab;
            buttonShowByBrand.FlatStyle = FlatStyle.Flat;
            buttonShowByBrand.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonShowByBrand.ForeColor = Color.White;
            buttonShowByBrand.Location = new Point(150, 72);
            buttonShowByBrand.Name = "buttonShowByBrand";
            buttonShowByBrand.Size = new Size(182, 35);
            buttonShowByBrand.TabIndex = 5;
            buttonShowByBrand.Text = "Показать по бренду";
            buttonShowByBrand.UseVisualStyleBackColor = false;
            buttonShowByBrand.Click += buttonShowByBrand_Click;
            // 
            // buttonShowExpensive
            // 
            buttonShowExpensive.BackColor = Color.ForestGreen;
            buttonShowExpensive.FlatStyle = FlatStyle.Flat;
            buttonShowExpensive.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonShowExpensive.ForeColor = Color.White;
            buttonShowExpensive.Location = new Point(20, 122);
            buttonShowExpensive.Name = "buttonShowExpensive";
            buttonShowExpensive.Size = new Size(120, 35);
            buttonShowExpensive.TabIndex = 6;
            buttonShowExpensive.Text = "Дорогие (>1500)";
            buttonShowExpensive.UseVisualStyleBackColor = false;
            buttonShowExpensive.Click += buttonShowExpensive_Click;
            // 
            // buttonShowAll
            // 
            buttonShowAll.BackColor = Color.LimeGreen;
            buttonShowAll.FlatStyle = FlatStyle.Flat;
            buttonShowAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonShowAll.ForeColor = Color.White;
            buttonShowAll.Location = new Point(150, 122);
            buttonShowAll.Name = "buttonShowAll";
            buttonShowAll.Size = new Size(182, 35);
            buttonShowAll.TabIndex = 7;
            buttonShowAll.Text = "Показать все";
            buttonShowAll.UseVisualStyleBackColor = false;
            buttonShowAll.Click += buttonShowAll_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(103, 58, 183);
            panelHeader.Controls.Add(labelHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1182, 70);
            panelHeader.TabIndex = 8;
            // 
            // labelHeader
            // 
            labelHeader.BackColor = Color.GreenYellow;
            labelHeader.Dock = DockStyle.Fill;
            labelHeader.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            labelHeader.ForeColor = Color.Black;
            labelHeader.Location = new Point(0, 0);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new Size(1182, 70);
            labelHeader.TabIndex = 0;
            labelHeader.Text = "Добро пожаловать в наш магазин!\r\n";
            labelHeader.TextAlign = ContentAlignment.MiddleCenter;
            labelHeader.Click += labelHeader_Click;
            // 
            // panelControls
            // 
            panelControls.BackColor = Color.FromArgb(240, 240, 240);
            panelControls.Controls.Add(buttonAdd);
            panelControls.Controls.Add(buttonUpdate);
            panelControls.Controls.Add(buttonDelete);
            panelControls.Dock = DockStyle.Bottom;
            panelControls.Location = new Point(0, 531);
            panelControls.Name = "panelControls";
            panelControls.Size = new Size(1182, 70);
            panelControls.TabIndex = 9;
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.FromArgb(250, 250, 250);
            panelFilters.Controls.Add(labelFilters);
            panelFilters.Controls.Add(buttonFind);
            panelFilters.Controls.Add(buttonShowAll);
            panelFilters.Controls.Add(buttonShowByBrand);
            panelFilters.Controls.Add(buttonShowExpensive);
            panelFilters.Dock = DockStyle.Right;
            panelFilters.Location = new Point(824, 70);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(358, 461);
            panelFilters.TabIndex = 10;
            // 
            // labelFilters
            // 
            labelFilters.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelFilters.ForeColor = Color.FromArgb(64, 64, 64);
            labelFilters.Location = new Point(20, 25);
            labelFilters.Name = "labelFilters";
            labelFilters.Size = new Size(312, 30);
            labelFilters.TabIndex = 8;
            labelFilters.Text = "Фильтры и поиск:";
            // 
            // MainForm
            // 
            BackColor = Color.White;
            ClientSize = new Size(1182, 601);
            Controls.Add(panelFilters);
            Controls.Add(panelControls);
            Controls.Add(panelHeader);
            Controls.Add(dataGridViewCosmetics);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1200, 640);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Косметический Магазин";
            ((System.ComponentModel.ISupportInitialize)dataGridViewCosmetics).EndInit();
            panelHeader.ResumeLayout(false);
            panelControls.ResumeLayout(false);
            panelFilters.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewCosmetics;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
        private Button buttonFind;
        private Button buttonShowByBrand;
        private Button buttonShowExpensive;
        private Button buttonShowAll;
        private Panel panelHeader;
        private Label labelHeader;
        private Panel panelControls;
        private Panel panelFilters;
        private Label labelFilters;
    }
}