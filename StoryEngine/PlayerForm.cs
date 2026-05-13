using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace StoryEngine
{
    public partial class PlayerForm : Form
    {
        private GameState _gameState = new GameState();
        private Panel _hudPanel;
        private Label _storyTextLabel;
        private FlowLayoutPanel _decisionsPanel;
        private PictureBox _backgroundPictureBox;

        // Salvăm calea către arhivă pentru a putea scoate pozele pe parcurs
        private string _currentZipPath;

        public PlayerForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Story Player";
            this.Size = new Size(800, 600);

            var mainMenu = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("File");
            var openItem = new ToolStripMenuItem("Open Story ZIP", null, OpenStory_Click);
            fileMenu.DropDownItems.Add(openItem);
            mainMenu.Items.Add(fileMenu);
            this.MainMenuStrip = mainMenu;
            this.Controls.Add(mainMenu);

            _hudPanel = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.LightGray };
            this.Controls.Add(_hudPanel);

            var splitContainer = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 350 };

            _backgroundPictureBox = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.Black };
            splitContainer.Panel1.Controls.Add(_backgroundPictureBox);

            var bottomSplit = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 500 };

            _storyTextLabel = new Label { Dock = DockStyle.Fill, Font = new Font("Arial", 12), Padding = new Padding(10), AutoSize = false };
            bottomSplit.Panel1.Controls.Add(_storyTextLabel);

            _decisionsPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, AutoScroll = true, Padding = new Padding(10) };
            bottomSplit.Panel2.Controls.Add(_decisionsPanel);

            splitContainer.Panel2.Controls.Add(bottomSplit);
            this.Controls.Add(splitContainer);
            splitContainer.BringToFront();
        }

        private void OpenStory_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog() { Filter = "Zip files (*.zip)|*.zip" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadStory(ofd.FileName);
                }
            }
        }

        private void LoadStory(string zipPath)
        {
            try
            {
                _currentZipPath = zipPath; // Memorăm arhiva deschisă

                using (var archive = ZipFile.OpenRead(zipPath))
                {
                    var jsonEntry = archive.GetEntry("story.json");
                    if (jsonEntry == null) throw new Exception("Fișierul story.json lipsește din arhivă.");

                    using (var stream = jsonEntry.Open())
                    using (var reader = new StreamReader(stream))
                    {
                        string json = reader.ReadToEnd();
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var storyDef = JsonSerializer.Deserialize<StoryDefinition>(json, options);
                        _gameState.Initialize(storyDef);
                        RenderCurrentBlock();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la încărcare: " + ex.Message);
            }
        }

        private void RenderCurrentBlock()
        {
            if (_gameState.CurrentBlock == null) return;

            this.Text = _gameState.Story.Title;
            _storyTextLabel.Text = _gameState.CurrentBlock.Text;

            RenderHUD();
            RenderBackground(); // Apelăm afișarea pozei

            _decisionsPanel.Controls.Clear();

            if (_gameState.CurrentBlock.IsFinal)
            {
                var lbl = new Label { Text = "=== SFÂRȘIT ===", Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true };
                _decisionsPanel.Controls.Add(lbl);
                return;
            }

            foreach (var decision in _gameState.CurrentBlock.Decisions)
            {
                if (ConditionEvaluator.Evaluate(decision.Condition, _gameState))
                {
                    var btn = new Button
                    {
                        Text = decision.Text,
                        Width = _decisionsPanel.Width - 30,
                        Height = 40,
                        Tag = decision
                    };
                    btn.Click += Decision_Click;
                    _decisionsPanel.Controls.Add(btn);
                }
            }
        }

        // Metoda NOUĂ care extrage și afișează poza
        private void RenderBackground()
        {
            if (_backgroundPictureBox.Image != null)
            {
                _backgroundPictureBox.Image.Dispose();
                _backgroundPictureBox.Image = null;
            }

            if (!string.IsNullOrEmpty(_gameState.CurrentBlock.BackgroundImage) && !string.IsNullOrEmpty(_currentZipPath))
            {
                try
                {
                    using (var archive = ZipFile.OpenRead(_currentZipPath))
                    {
                        // Căutăm poza în arhivă, ignorând diferențele de litere mari/mici
                        var entry = archive.Entries.FirstOrDefault(e => e.FullName.Equals(_gameState.CurrentBlock.BackgroundImage, StringComparison.OrdinalIgnoreCase));

                        if (entry != null)
                        {
                            using (var stream = entry.Open())
                            {
                                _backgroundPictureBox.Image = Image.FromStream(stream);
                            }
                        }
                    }
                }
                catch
                {
                    // Dacă poza nu e găsită sau e coruptă, lăsăm fundalul negru
                }
            }
        }

        private void RenderHUD()
        {
            _hudPanel.Controls.Clear();
            int x = 10;
            var visibleProps = _gameState.Story.Properties.Where(p => p.VisibleInHud).OrderBy(p => p.HudOrder);
            foreach (var prop in visibleProps)
            {
                var lbl = new Label
                {
                    Text = $"{prop.HudLabel}: {_gameState.Properties[prop.Key]}",
                    Location = new Point(x, 15),
                    AutoSize = true,
                    Font = new Font("Arial", 10, FontStyle.Bold)
                };
                _hudPanel.Controls.Add(lbl);
                x += 120;
            }
        }

        private void Decision_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            var decision = btn.Tag as DecisionDefinition;

            if (decision.Effects != null)
            {
                foreach (var effect in decision.Effects)
                {
                    var def = _gameState.GetPropertyDef(effect.Property);
                    if (def != null)
                    {
                        int current = _gameState.Properties[effect.Property];
                        if (effect.Type == "ADD") current += effect.Value;
                        else if (effect.Type == "SET") current = effect.Value;

                        current = Math.Max(def.Min, Math.Min(def.Max, current));
                        _gameState.Properties[effect.Property] = current;

                        // Redirecționări automate
                        if (current == def.Min && !string.IsNullOrEmpty(def.OnMinBlock))
                        {
                            _gameState.CurrentBlock = _gameState.GetBlock(def.OnMinBlock);
                            RenderCurrentBlock();
                            return;
                        }
                        else if (current == def.Max && !string.IsNullOrEmpty(def.OnMaxBlock))
                        {
                            _gameState.CurrentBlock = _gameState.GetBlock(def.OnMaxBlock);
                            RenderCurrentBlock();
                            return;
                        }
                    }
                }
            }

            _gameState.CurrentBlock = _gameState.GetBlock(decision.TargetBlock);
            RenderCurrentBlock();
        }
    }
}