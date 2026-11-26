using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace tescik
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private DataTable pracownicy=new DataTable();
        private void Form1_Load(object sender, EventArgs e)
        {
            pracownicy.Columns.Add("Imie");
            pracownicy.Columns.Add("Nazwisko");
            pracownicy.Columns.Add("Stanowisko");
            pracownicy.Columns.Add("Wynagrodzenie");
            dataGridView1.DataSource = pracownicy;
            dataGridView1.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            comboBox1.Items.Add("Wszyscy");
            comboBox1.Items.Add("Pracownik");
            comboBox1.Items.Add("Kierownik");
            comboBox1.Items.Add("Dyrektor");
            comboBox1.Items.Add("Zarzad");
            comboBox1.SelectedIndex = 0;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pracownicy.Rows.Add(
                textBox1.Text,
                textBox2.Text,
                textBox3.Text,
                Wynagrodzenie()
                );
        }
        private int Wynagrodzenie() {
            int wynagrodzenie = int.Parse(textBox4.Text);
            int premia = int.Parse(textBox5.Text);
            return premia+ wynagrodzenie;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pracownicy.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int wiersz=dataGridView1.SelectedRows[0].Index;

            pracownicy.Rows[wiersz]["Imie"] = textBox1.Text;
            pracownicy.Rows[wiersz]["Nazwisko"] = textBox2.Text;
            pracownicy.Rows[wiersz]["Stanowisko"] = textBox3.Text;
            pracownicy.Rows[wiersz]["Wynagrodzenie"] = Wynagrodzenie();
        }
        private void Filtruj() {
            string stanowisko = comboBox1.Text;
            DataView dv = pracownicy.DefaultView;
            if (comboBox1.Text == "Wszyscy")
            {
                dv.RowFilter = "";
            }
            else { 
            dv.RowFilter = $"Stanowisko='{stanowisko}'";
            }
            dataGridView1.DataSource = dv;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Filtruj();
        }
    }
}
