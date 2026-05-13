using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Text.Json;
using System.Windows.Forms;

namespace StoryEngine
{
    public class EditorForm : Form
    {
        private StoryDefinition _story;
        private TreeView _treeView;
        private PropertyGrid _propertyGrid;

        public EditorForm()
        {
            _story = new StoryDefinition();
            InitializeUI();
            RefreshTree();
        }

        private void InitializeUI()
        {
            this.Text = "Story Editor";
            this.Size = new Size(900, 600);

            var mainMenu = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("New", null, (s, e) => { _story = new StoryDefinition(); RefreshTree(); }));
            fileMenu.DropDownItems.Add(new ToolStripMenuItem("Save to JSON (Debug)", null, SaveJson_Click));
            mainMenu.Items.Add(fileMenu);
            this.Controls.Add(mainMenu);

            var splitContainer = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 300 };

            _treeView = new TreeView { Dock = DockStyle.Fill };
            _treeView.AfterSelect += TreeView_AfterSelect;

            var addBlockBtn = new Button { Text = "Add Block", Dock = DockStyle.Bottom };
            addBlockBtn.Click += (s, e) => { _story.Blocks.Add(new StoryBlock { Id = "block_" + _story.Blocks.Count }); RefreshTree(); };

            splitContainer.Panel1.Controls.Add(_treeView);
            splitContainer.Panel1.Controls.Add(addBlockBtn);

            _propertyGrid = new PropertyGrid { Dock = DockStyle.Fill };
            _propertyGrid.PropertyValueChanged += (s, e) => RefreshTree();
            splitContainer.Panel2.Controls.Add(_propertyGrid);

            this.Controls.Add(splitContainer);
            splitContainer.BringToFront();
        }

        private void RefreshTree()
        {
            _treeView.Nodes.Clear();
            var root = new TreeNode("Story Definition") { Tag = _story };

            var propsNode = new TreeNode("State Properties");
            foreach (var prop in _story.Properties) propsNode.Nodes.Add(new TreeNode(prop.Key) { Tag = prop });

            var blocksNode = new TreeNode("Blocks");
            foreach (var block in _story.Blocks) blocksNode.Nodes.Add(new TreeNode(block.Id) { Tag = block });

            root.Nodes.Add(propsNode);
            root.Nodes.Add(blocksNode);
            _treeView.Nodes.Add(root);
            _treeView.ExpandAll();
        }

        private void TreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Tag != null)
            {
                _propertyGrid.SelectedObject = e.Node.Tag;
            }
        }

        private void SaveJson_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog { Filter = "JSON files (*.json)|*.json" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string json = JsonSerializer.Serialize(_story, options);
                    File.WriteAllText(sfd.FileName, json);
                    MessageBox.Show("Salvat cu succes!");
                }
            }
        }
    }
}