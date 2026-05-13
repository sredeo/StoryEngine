using System;
using System.Windows.Forms;

namespace StoryEngine
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Asigură-te că rulezi MainForm (sau Form1, în funcție de cum ai denumit fișierul anterior)
            Application.Run(new MainForm());
        }
    }
}