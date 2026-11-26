using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pojazdy_po2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                Samochod s1 = new Samochod(textBox1.Text, textBox2.Text, int.Parse(textBox3.Text),
                    int.Parse(textBox4.Text), int.Parse(textBox5.Text), textBox6.Text, int.Parse(textBox7.Text), int.Parse(textBox8.Text));
                richTextBox1.Text = s1.WyswietlDane();
            }
            else if (radioButton2.Checked)
            {
                Motocykl m1 = new Motocykl(textBox9.Text, textBox10.Text, int.Parse(textBox11.Text),
                int.Parse(textBox12.Text), textBox13.Text, double.Parse(textBox14.Text));
                richTextBox1.Text = m1.WyswietlDane();
            }
            else if (radioButton3.Checked)
            {
                Elektryk e1 = new Elektryk(textBox15.Text, textBox16.Text, int.Parse(textBox17.Text),
                int.Parse(textBox18.Text), int.Parse(textBox19.Text), int.Parse(textBox20.Text));
                richTextBox1.Text = e1.WyswietlDane();
            }
        }
    }
}
