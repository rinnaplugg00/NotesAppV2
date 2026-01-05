using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NotesApp
{
    public class NoteForm : Form
    {
        private TextBox tbTitle;
        private TextBox tbContent;
        private ComboBox cbCategory;

        public Note Note { get; private set; }
        private bool isDarkMode;

        public NoteForm(List<string> categories, bool isDarkMode, Note? existing = null)
        {
            this.isDarkMode = isDarkMode;
            Note = existing == null ? new Note() : Clone(existing);

            Text = existing == null ? "Добавить заметку" : "Редактировать заметку";
            Width = 600;
            Height = 450;
            StartPosition = FormStartPosition.CenterParent;

            InitializeComponents(categories);
            LoadData();
            ApplyTheme();
        }

        private void InitializeComponents(List<string> categories)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10)
            };

            // Заголовок
            var lblTitle = new Label
            {
                Text = "Заголовок:",
                Left = 10,
                Top = 10,
                AutoSize = true
            };
            panel.Controls.Add(lblTitle);

            tbTitle = new TextBox
            {
                Left = 10,
                Top = 30,
                Width = 550
            };
            panel.Controls.Add(tbTitle);

            // Категория
            var lblCategory = new Label
            {
                Text = "Категория:",
                Left = 10,
                Top = 70,
                AutoSize = true
            };
            panel.Controls.Add(lblCategory);

            cbCategory = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Left = 10,
                Top = 90,
                Width = 200
            };
            cbCategory.Items.AddRange(categories.ToArray());
            panel.Controls.Add(cbCategory);

            // Текст заметки
            var lblContent = new Label
            {
                Text = "Текст заметки:",
                Left = 10,
                Top = 130,
                AutoSize = true
            };
            panel.Controls.Add(lblContent);

            tbContent = new TextBox
            {
                Left = 10,
                Top = 150,
                Width = 550,
                Height = 220,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            panel.Controls.Add(tbContent);

            // Кнопки снизу
            var btnSave = new Button
            {
                Text = "Сохранить",
                DialogResult = DialogResult.OK,
                Width = 100,
                Height = 30,
                Left = 350,
                Top = 10
            };
            btnSave.Click += Save_Click;

            var btnCancel = new Button
            {
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Width = 100,
                Height = 30,
                Left = 460,
                Top = 10
            };

            var bottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50
            };
            bottom.Controls.Add(btnSave);
            bottom.Controls.Add(btnCancel);

            Controls.Add(panel);
            Controls.Add(bottom);
        }

        private void LoadData()
        {
            tbTitle.Text = Note.Title;
            tbContent.Text = Note.Content;

            if (!string.IsNullOrEmpty(Note.Category))
                cbCategory.SelectedItem = Note.Category;
            else
                cbCategory.SelectedIndex = 0;
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbTitle.Text))
            {
                MessageBox.Show("Заголовок не может быть пустым.");
                DialogResult = DialogResult.None;
                return;
            }

            Note.Title = tbTitle.Text;
            Note.Content = tbContent.Text;
            Note.Category = cbCategory.SelectedItem?.ToString() ?? "Общее";
            Note.Modified = DateTime.Now;
        }

        private Note Clone(Note n)
        {
            return new Note
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                Category = n.Category,
                Created = n.Created,
                Modified = n.Modified
            };
        }

        private void ApplyTheme()
        {
            BackColor = isDarkMode ? Color.FromArgb(45, 45, 48) : SystemColors.Control;
            ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;

            Font interfaceFont = new Font("Calibri", 10, FontStyle.Regular);
            Font contentFont = new Font("Calibri", 11, FontStyle.Regular);

            foreach (Control c in Controls)
                UpdateControlTheme(c, interfaceFont, contentFont);
        }

        private void UpdateControlTheme(Control control, Font interfaceFont, Font contentFont)
        {
            switch (control)
            {
                case TextBox tb:
                    tb.BackColor = isDarkMode ? Color.FromArgb(30, 30, 30) : SystemColors.Window;
                    tb.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
                    tb.Font = tb == tbContent ? contentFont : interfaceFont;
                    break;
                case ComboBox cb:
                    cb.BackColor = isDarkMode ? Color.FromArgb(45, 45, 48) : SystemColors.Window;
                    cb.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
                    cb.Font = interfaceFont;
                    break;
                case Button btn:
                    btn.BackColor = isDarkMode ? Color.FromArgb(63, 63, 70) : SystemColors.Control;
                    btn.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
                    btn.Font = interfaceFont;
                    break;
                case Label lbl:
                    lbl.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
                    lbl.Font = interfaceFont;
                    break;
                case Panel or GroupBox:
                    foreach (Control c in control.Controls)
                        UpdateControlTheme(c, interfaceFont, contentFont);
                    break;
            }
        }
    }
}
