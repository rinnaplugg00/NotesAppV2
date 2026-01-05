using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;

namespace NotesApp
{
    public class MainForm : Form
    {
        private readonly NoteManager _manager;

        private DataGridView dgv;
        private ComboBox cbCategoryFilter;
        private Button btnAdd, btnEdit, btnDelete, btnSave;
        private Button btnThemeToggle;

        private readonly List<string> Categories = new()
        {
            "Все", "Общее", "Учёба", "Работа", "Личное", "Покупки"
        };

        private bool isDarkMode = false;

        public MainForm(NoteManager manager)
        {
            _manager = manager;

            InitializeComponents();
            BindData();

            Text = "Заметки";
            Width = 900;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            FormClosing += MainForm_FormClosing;
            dgv.CellDoubleClick += Dgv_CellDoubleClick;

            ApplyTheme();
        }

        private void InitializeComponents()
        {
            dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                MultiSelect = false
            };

            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Заголовок", DataPropertyName = "Title", Width = 350 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Категория", DataPropertyName = "Category", Width = 150 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Создано", DataPropertyName = "Created", Width = 180 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Изменено", DataPropertyName = "Modified", Width = 180 });

            cbCategoryFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150 };
            cbCategoryFilter.Items.AddRange(Categories.ToArray());
            cbCategoryFilter.SelectedIndex = 0;
            cbCategoryFilter.SelectedIndexChanged += (s, e) => ApplyFilter();

            btnAdd = CreateButton("Добавить");
            btnEdit = CreateButton("Редактировать");
            btnDelete = CreateButton("Удалить");
            btnSave = CreateButton("Сохранить");
            btnThemeToggle = CreateButton("🌙", 40);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSave.Click += BtnSave_Click;
            btnThemeToggle.Click += BtnThemeToggle_Click;

            var top = new FlowLayoutPanel()
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10),
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true,
            };

            top.Controls.Add(new Label { Text = "Категория:", AutoSize = true, TextAlign = ContentAlignment.MiddleCenter, Padding = new Padding(0, 8, 0, 0) });
            top.Controls.Add(cbCategoryFilter);
            top.Controls.Add(btnAdd);
            top.Controls.Add(btnEdit);
            top.Controls.Add(btnDelete);
            top.Controls.Add(btnSave);
            top.Controls.Add(btnThemeToggle);

            Controls.Add(dgv);
            Controls.Add(top);
        }

        private Button CreateButton(string text, int width = 100, int height = 30)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = height,
                Margin = new Padding(5)
            };
        }

        private void BtnThemeToggle_Click(object sender, EventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            if (isDarkMode)
            {
                BackColor = Color.FromArgb(45, 45, 48);
                ForeColor = Color.White;

                dgv.BackgroundColor = Color.FromArgb(30, 30, 30);
                dgv.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
                dgv.DefaultCellStyle.ForeColor = Color.White;
                dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 122, 204);
                dgv.DefaultCellStyle.SelectionForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(63, 63, 70);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.EnableHeadersVisualStyles = false;
                dgv.GridColor = Color.FromArgb(63, 63, 70);

                btnThemeToggle.Text = "☀️";
            }
            else
            {
                BackColor = SystemColors.Control;
                ForeColor = SystemColors.ControlText;

                dgv.BackgroundColor = SystemColors.Window;
                dgv.DefaultCellStyle.BackColor = SystemColors.Window;
                dgv.DefaultCellStyle.ForeColor = SystemColors.ControlText;
                dgv.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
                dgv.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText;
                dgv.EnableHeadersVisualStyles = true;
                dgv.GridColor = SystemColors.Control;

                btnThemeToggle.Text = "🌙";
            }

            // обновляем цвета всех кнопок
            foreach (Control c in Controls)
                UpdateControlTheme(c);
        }

        private void UpdateControlTheme(Control control)
        {
            if (control is Button)
            {
                control.BackColor = isDarkMode ? Color.FromArgb(63, 63, 70) : SystemColors.Control;
                control.ForeColor = isDarkMode ? Color.White : SystemColors.ControlText;
            }
            else if (control is FlowLayoutPanel panel)
            {
                foreach (Control c in panel.Controls)
                    UpdateControlTheme(c);
            }
        }

        private void Dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            var note = GetSelectedNote();
            if (note == null) return;

            using var viewer = new NoteViewForm(note, _manager, Categories, isDarkMode); // передаем тему
            viewer.ShowDialog();
            BindData();
        }

        private void BindData()
        {
            dgv.DataSource = _manager.Notes;
        }

        private void ApplyFilter()
        {
            var category = cbCategoryFilter.SelectedItem?.ToString();
            if (category == "Все")
                dgv.DataSource = _manager.Notes;
            else
                dgv.DataSource = new BindingSource
                {
                    DataSource = _manager.Notes.Where(n => n.Category == category).ToList()
                };
        }

        private Note? GetSelectedNote()
        {
            if (dgv.CurrentRow == null) return null;
            return dgv.CurrentRow.DataBoundItem as Note;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var f = new NoteForm(Categories.Where(c => c != "Все").ToList(), isDarkMode); // передаем тему
            if (f.ShowDialog() == DialogResult.OK)
            {
                _manager.Add(f.Note);
                BindData();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            var note = GetSelectedNote();
            if (note == null) { MessageBox.Show("Выберите заметку"); return; }

            var f = new NoteForm(Categories.Where(c => c != "Все").ToList(), isDarkMode, note); // передаем тему
            if (f.ShowDialog() == DialogResult.OK)
            {
                _manager.Update(f.Note);
                BindData();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            var note = GetSelectedNote();
            if (note == null) { MessageBox.Show("Выберите заметку"); return; }

            if (MessageBox.Show("Удалить заметку?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _manager.Delete(note.Id);
                BindData();
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            _manager.Save();
            MessageBox.Show("Сохранено.");
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _manager.Save();
        }
    }
}
