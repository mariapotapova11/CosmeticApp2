namespace CosmeticApp.WinFormUI
{
    // Не-generic класс для дизайнера
    partial class SelectionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxItems = new ListBox();
            buttonSelect = new Button();
            panelMain = new Panel();
            labelTitle = new Label();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // listBoxItems
            // 
            listBoxItems.BorderStyle = BorderStyle.FixedSingle;
            listBoxItems.Font = new Font("Segoe UI", 10F);
            listBoxItems.FormattingEnabled = true;
            listBoxItems.ItemHeight = 23;
            listBoxItems.Location = new Point(20, 70);
            listBoxItems.Name = "listBoxItems";
            listBoxItems.Size = new Size(300, 232);
            listBoxItems.TabIndex = 0;
            // 
            // buttonSelect
            // 
            buttonSelect.BackColor = Color.IndianRed;
            buttonSelect.FlatStyle = FlatStyle.Flat;
            buttonSelect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonSelect.ForeColor = Color.White;
            buttonSelect.Location = new Point(120, 320);
            buttonSelect.Name = "buttonSelect";
            buttonSelect.Size = new Size(100, 40);
            buttonSelect.TabIndex = 1;
            buttonSelect.Text = "Выбрать";
            buttonSelect.UseVisualStyleBackColor = false;
            buttonSelect.Click += buttonSelect_Click;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Controls.Add(labelTitle);
            panelMain.Controls.Add(listBoxItems);
            panelMain.Controls.Add(buttonSelect);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(340, 380);
            panelMain.TabIndex = 2;
            // 
            // labelTitle
            // 
            labelTitle.BackColor = Color.RosyBrown;
            labelTitle.Dock = DockStyle.Top;
            labelTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(340, 50);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "Выбор";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SelectionForm
            // 
            AcceptButton = buttonSelect;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(340, 380);
            Controls.Add(panelMain);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SelectionForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выбор";
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        protected System.Windows.Forms.ListBox listBoxItems;
        protected System.Windows.Forms.Button buttonSelect;
        private System.Windows.Forms.Panel panelMain;
        protected System.Windows.Forms.Label labelTitle;
    }
}