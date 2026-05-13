using System;
using System.Drawing;
using System.Windows.Forms;

namespace StoryEngine
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            this.Text = "Story Engine Launcher";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            var title = new Label
            {
                Text = "Story Engine",
                Font = new Font("Arial", 20, FontStyle.Bold),
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 80
            };

            var btnPlayer = new Button { Text = "Rulează Poveste (Player)", Top = 100, Left = 100, Width = 200, Height = 50 };
            btnPlayer.Click += (s, e) => { new PlayerForm().Show(); };

            var btnEditor = new Button { Text = "Editează Poveste (Editor)", Top = 160, Left = 100, Width = 200, Height = 50 };
            btnEditor.Click += (s, e) => { new EditorForm().Show(); };

            this.Controls.Add(title);
            this.Controls.Add(btnPlayer);
            this.Controls.Add(btnEditor);
        }
    }
}