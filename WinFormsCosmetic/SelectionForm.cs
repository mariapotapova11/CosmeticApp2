using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CosmeticApp.WinFormUI
{
    // Базовый не-generic класс
    public partial class SelectionForm : Form
    {
        public SelectionForm()
        {
            InitializeComponent();
        }

        public SelectionForm(string title, object items) : this()
        {
            this.Text = title;
            labelTitle.Text = title;
            listBoxItems.DataSource = items;

            // Добавляем обработчики событий
            listBoxItems.DoubleClick += listBoxItems_DoubleClick;
            listBoxItems.KeyDown += listBoxItems_KeyDown;
        }

        public object SelectedValue => listBoxItems.SelectedItem;

        protected virtual void buttonSelect_Click(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedItem != null)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Выберите элемент из списка.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void listBoxItems_DoubleClick(object sender, EventArgs e)
        {
            buttonSelect_Click(sender, e);
        }

        private void listBoxItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                buttonSelect_Click(sender, e);
                e.Handled = true;
            }
        }
    }

    // Generic класс для типизированного использования
    public class SelectionForm<T> : SelectionForm where T : Enum
    {
        public new T SelectedValue => (T)base.SelectedValue;

        public SelectionForm(string title, List<T> items) : base(title, items)
        {
        }

        protected override void buttonSelect_Click(object sender, EventArgs e)
        {
            if (listBoxItems.SelectedItem != null)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Выберите элемент из списка.", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}