using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Main_Load(object sender, EventArgs e)
        {
            Timer timer = new Timer();
            timer1.Start();

        }

        private void BtnNext_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // الهدف: نريد النص أن ينزل حتى يصل للنقطة 100 من الأعلى
            int targetY = 90;

            if (label1.Top < targetY)
            {
                // سطر الحركة: نزيد مكان "القنبلة" (Top) بمقدار 5 بيكسل في كل مرة
                label1.Top += 5;
            }
            else
            {
                // إذا وصل للهدف، نوقف التايمر عشان ميفضلش شغال في الخلفية
                timer1.Stop();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form Frm = new Page2();
            Frm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
