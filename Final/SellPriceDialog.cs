using System;
using System.Windows.Forms;

namespace Lab2
{
    static class SellPriceDialog
    {
        public static int Show(string itemName)
        {
            using var dialog = new Form
            {
                Text = "Продажа",
                ClientSize = new System.Drawing.Size(300, 120),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var label = new Label
            {
                Text = $"Укажите цену продажи для \"{itemName}\":",
                AutoSize = true,
                Location = new System.Drawing.Point(12, 15)
            };

            var nud = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 999999,
                Value = 0,
                Location = new System.Drawing.Point(12, 40),
                Width = 120
            };

            var btnOk = new Button
            {
                Text = "Продать",
                DialogResult = DialogResult.OK,
                Location = new System.Drawing.Point(12, 75),
                AutoSize = true
            };

            var btnCancel = new Button
            {
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Location = new System.Drawing.Point(100, 75),
                AutoSize = true
            };

            dialog.Controls.AddRange(new Control[] { label, nud, btnOk, btnCancel });
            dialog.AcceptButton = btnOk;
            dialog.CancelButton = btnCancel;

            return dialog.ShowDialog() == DialogResult.OK ? (int)nud.Value : -1;
        }
    }
}