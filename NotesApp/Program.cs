using System;
using System.Windows.Forms;

namespace NotesApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // менеджер заметок
            var manager = new NoteManager();

            // запускаем главную форму
            Application.Run(new MainForm(manager));
        }
    }
}
