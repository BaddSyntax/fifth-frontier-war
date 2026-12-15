#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FifthFrontierWar
{
    public partial class MainForm : Form
    {
        private MapRenderer mapRenderer;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        public MainForm()
        {
            Text = "Fifth Frontier War - Tabletop Wargame";
            Size = new Size(1280, 800);
            StartPosition = FormStartPosition.CenterScreen;

            // Instantiate status strip
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Ready");
            statusStrip.Items.Add(statusLabel);
            Controls.Add(statusStrip);

            // Instantiate map renderer canvas
            mapRenderer = new MapRenderer
            {
                Dock = DockStyle.Fill
            };
            Controls.Add(mapRenderer);

            // Set up basic menu
            MenuStrip menuStrip = new MenuStrip();
            ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
            ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("&Exit", null, (s, e) => Close());
            fileMenu.DropDownItems.Add(exitMenuItem);
            menuStrip.Items.Add(fileMenu);
            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);
        }
    }
}