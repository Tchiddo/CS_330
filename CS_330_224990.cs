using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CS_330_224990
{
    public partial class Form1 : Form
    // All three TrackBar controlls should be set to 0 (left position) on first program load.  The panel should be set to black (RGB = 0,0,0) on first program load.
    // The color preview panel should display RGB (0,0,0) - a black color - when the program first loads.  The labels should display the current RGB values as the TrackBar controls are moved.
    //The hex code display should read #000000 on first program load.  The hex code display should update as the TrackBar controls are moved.
    // The RGB label should dsiplay "RGB: (0,0,0)" on first program load.  The RGB label should update as the TrackBar controls are moved.
    // The brightness label should display the calculated brightness , with classification on program load.  The brightness label should update as the TrackBar controls are moved.
    //The palette ListBox should be empty on first program load.  The palette ListBox should update as the TrackBar controls are moved.
    // The "Mix with last color" button should be disabled on first program load.  The "Mix with last color" button should be enabled when the palette ListBox has at least one color in it.
    // All three TrackBar controls must use a scroll event that updates the display in real time
    // When any TrackBar is moved, the following should update immediatley: 1. Panel background color 2. Hex code label 3. RGB label 4. Brightness label 5. Hex code in panel header
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
          trkRed.Value = 0;
          trkGreen.Value = 0;
          trkBlue.Value = 0;
          pnlColorPreview.BackColor = Color.Black;
          lblPanelColor.Text = "#000000";
          lblHexDisplay.Text = "#000000";
          lblRGB.Text = "RGB: (0,0,0)";
          lblBrightnessDisplay.Text = "Brightness: 0 (Dark)";
          firstPalette.Items.Clear();
          btnMixColor.Enabled = false;
          trkBlue.Scroll += new EventHandler(UpdateColorDisplay);
          trkGreen.Scroll += new EventHandler(UpdateColorDisplay);
          trkRed.Scroll += new EventHandler(UpdateColorDisplay);
          trkBlue.ValueChanged += new EventHandler(UpdateColorDisplay);
          trkGreen.ValueChanged += new EventHandler(UpdateColorDisplay);
          trkRed.ValueChanged += new EventHandler(UpdateColorDisplay);
        }

        private void lblGreen_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblPanelColor_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void linkLabel1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void UpdateColorDisplay(object sender, EventArgs e)
        {

        }
    }
}

