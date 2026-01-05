using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NotesApp
{
    public class NoteViewForm : Form
    {
        private readonly Note _note;
        private readonly NoteManager _manager;
        private readonly List<string> _categories;

        private bool isDarkMode;
        private TextBox tbContent;

        public NoteViewForm(Note note, NoteManager manager, List<string> categories, bool isDarkMode)
        {
            _note = note;
            _manager = manager;
            _categories = categories;
            this.isDarkMode = isDarkMode;

            Text = "Просмотр заметки";
            Width = 600;
            Height = 500;
            StartPosition = FormStartPosition.CenterParent;

            InitializeUI();
            ApplyTheme();
        }

        private void InitializeUI()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(10),
                AutoScroll = true
            };

            var lblTitle = new Label
            {
                Text = _note.Title,
                Font = new Font("Calibri", 16, FontStyle.Bold),
                AutoSize = true
            };
            panel.Controls.Add(lblTitle);

            var lblCategory = new Label
            {
                Text = $"Категория: {_note.Category}",
                Font = new Font("Calibri", 10, FontStyle.Italic),
                AutoSize = true,
                Top = 40
            };
            panel.Controls.Add(lblCategory);

            tbContent = new TextBox
            {
                Text = _note.Content,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Width = 550,
                Height = 300,
                Top = 70,
                Font = new Font("Calibri", 11, FontStyle.Regular)
            };
            panel.Controls.Add(tbContent);

            var btnEdit = new Button
            {
                Text = "Редактировать",
                Width = 120,
                Height = 30,
                Top = 380,
                Left = 430
            };
            btnEdit.Click += BtnEdit_Click;
            panel.Controls.Add(btnEdit);

            Controls.Add(panel);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            var f = new NoteForm(_categories, isDarkMode, _note);
            if (f.ShowDialog() == DialogResult.OK)
            {
                _manager.Update(f.Note);
                Close();
            }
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
                case Button btn:
                    btn.BackColor = isDarkMode ? Color.FromArgb(63, 63, 70) : SystemColors.Control;
                    btn.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
                    btn.Font = interfaceFont;
                    break;
                case Label lbl:
                    lbl.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
                    lbl.Font = interfaceFont; // убрали лишнюю проверку
                    break;
                case Panel or GroupBox:
                    foreach (Control c in control.Controls)
                        UpdateControlTheme(c, interfaceFont, contentFont);
                    break;
            }
        }
    }
}
