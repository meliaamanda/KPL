using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GuiNGit
{
    public partial class Form1 : Form
    {
        double bil1;
        double bil2;
        int idxOperator;
        bool opr = false;
        
        private void inputAngka (string angka)
        {
            if (opr )
            {
                textBox1.Clear();
                opr = false;
            }
            textBox1.Text += angka;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            inputAngka("0");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            inputAngka("1");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            inputAngka("2");
        }

        private void button8_Click(object sender, EventArgs e)
        {
            inputAngka("3");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            inputAngka("4");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            inputAngka("5");
        }

        private void button9_Click(object sender, EventArgs e)
        {
            inputAngka("6");
        }

        private void button14_Click(object sender, EventArgs e)
        {
            inputAngka("7");
        }

        private void button13_Click(object sender, EventArgs e)
        {
            inputAngka("8");
        }

        private void button12_Click(object sender, EventArgs e)
        {
            inputAngka("9");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bil1 = Convert.ToDouble(textBox1.Text);
            textBox2.Text = "+";
            textBox1.Text = " ";
            opr = true;
            idxOperator = 1;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bil1 = Convert.ToDouble(textBox1.Text);
            textBox2.Text = "-";
            textBox1.Text = " ";
            opr = true;
            idxOperator = 2;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bil1 = Convert.ToDouble(textBox1.Text);
            textBox2.Text = "*";
            textBox1.Text = " ";
            opr = true;
            idxOperator = 3;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bil1 = Convert.ToDouble(textBox1.Text);
            textBox2.Text = "/";
            textBox1.Text = " ";
            opr = true;
            idxOperator = 4;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (opr = true)
            {
                bil2 = Convert.ToDouble(textBox1.Text);
                textBox1.Text = " ";
                textBox2.Text= " ";
                double hasil = 0;

                switch (idxOperator)
                {
                    case 1:
                        hasil = bil1 + bil2;
                        break;
                    case 2:
                        hasil = bil1 - bil2;
                        break;
                    case 3:
                        hasil = bil1 * bil2;
                        break;
                    case 4:
                        hasil = bil1 / bil2;
                        break;
                }

                textBox1.Text = hasil.ToString();
                bil1 = 0;
                bil2 = 0;
                opr = false;
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            bil1 = 0;
            bil2 = 0;
            textBox2.Text = " ";
            textBox1.Text = " ";
        }
    }
}
