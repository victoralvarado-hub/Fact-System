using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Fact_System
{
    public partial class Form1 : Form
    {
        string url;
        public Form1(string img_url)
        {
            
            InitializeComponent();
            url = img_url;
        }

        public void Form1_Load(object sender, EventArgs e)
        {
            this.pictureBox1.Image = Image.FromFile(url);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}