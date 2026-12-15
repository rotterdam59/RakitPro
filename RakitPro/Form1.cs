using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RakitPro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.CenterToScreen();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer1.Interval = 1000;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = DateTime.Now.ToString("dddd, dd MM yyyy HH:mm:ss", new CultureInfo("en-US"));
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var form = new orderForm();
            form.FormClosed += (_, __) => Show();
            this.Hide();
            form.Show();
        }
    }
}
