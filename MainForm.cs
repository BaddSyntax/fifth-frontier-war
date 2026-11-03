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
            InitializeMenuBar();

            // Initialize side panel
            InitializeSidePanel();

            // Initialize hex hover readouts
            InitializeHexHoverReadouts();

            // Initialize turn-phase control buttons
            InitializeTurnPhaseControlButtons();
        }

        private void InitializeMenuBar()
        {
            MenuStrip menuStrip = new MenuStrip();
            this.Controls.Add(menuStrip);

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("File");
            menuStrip.Items.Add(fileMenu);

            ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("Exit");
            fileMenu.DropDownItems.Add(exitMenuItem);
            exitMenuItem.Click += ExitMenuItem_Click;
        }

        private void ExitMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void InitializeSidePanel()
        {
            Panel sidePanel = new Panel();
            sidePanel.Dock = DockStyle.Right;
            sidePanel.Width = 200;
            this.Controls.Add(sidePanel);

            // Add unit inspection controls to the side panel
            // Example: sidePanel.Controls.Add(new Label { Text = "Unit Inspection" });
        }

        private void InitializeHexHoverReadouts()
        {
            // Add hex hover readouts to the map renderer
            // Example: mapRenderer.HexHover += MapRenderer_HexHover;
        }

        private void MapRenderer_HexHover(object sender, HexHoverEventArgs e)
        {
            // Handle hex hover events
        }

        private void InitializeTurnPhaseControlButtons()
        {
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
    }
}
