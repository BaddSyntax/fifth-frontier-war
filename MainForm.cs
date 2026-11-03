using System;
using System.Windows.Forms;

namespace MapRendererApp
{
    public partial class MainForm : Form
    {
        private MapRenderer mapRenderer;

        public MainForm()
        {
            InitializeComponent();
            InitializeMapRenderer();
        }

        private void InitializeMapRenderer()
        {
            mapRenderer = new MapRenderer();
            this.Controls.Add(mapRenderer);
            mapRenderer.Dock = DockStyle.Fill;

            // Initialize menu bar
            MenuStrip menuStrip = new MenuStrip();
            this.Controls.Add(menuStrip);

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("File");
            menuStrip.Items.Add(fileMenu);

            ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("Exit");
            fileMenu.DropDownItems.Add(exitMenuItem);
            exitMenuItem.Click += (object? sender, EventArgs e) => ExitMenuItem_Click(sender, e);

            // Initialize side panel
            Panel sidePanel = new Panel();
            sidePanel.Dock = DockStyle.Right;
            sidePanel.Width = 200;
            this.Controls.Add(sidePanel);

            // Initialize hex hover readouts
            // Example: mapRenderer.HexHover += MapRenderer_HexHover;

            // Initialize turn-phase control buttons
            Panel buttonPanel = new Panel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 50;
            this.Controls.Add(buttonPanel);

            // Add turn-phase control buttons
            // Example: buttonPanel.Controls.Add(new Button { Text = "Reinforcement Selection" });
            // Example: buttonPanel.Controls.Add(new Button { Text = "Movement" });
            // Example: buttonPanel.Controls.Add(new Button { Text = "Combat" });
            // Example: buttonPanel.Controls.Add(new Button { Text = "Plotting and Reorganization" });
        }

        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
