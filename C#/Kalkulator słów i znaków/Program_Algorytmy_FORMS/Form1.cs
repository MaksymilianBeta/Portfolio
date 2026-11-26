using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Program_Algorytmy_FORMS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string tekst;

        public void bt_import_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Plik txt|*.txt";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (ofd.FileName.EndsWith(".txt"))
                {
                    tekst = File.ReadAllText(ofd.FileName);
                    rtb.Text = tekst;
                }
            }
        }
        public void bt_oblicz_Click(object sender, EventArgs e)
        {
            tekst = rtb.Text;
            if (tekst == "")
            {
                label_wynik.Text = "Nie można policzyć słów i znaków w pustym tekście.";
                return;
            }
            tekst = Regex.Replace(tekst, @"[\p{P}\p{S}]", "");
            tekst = Regex.Replace(tekst, @"\s+", " ").Trim();
            bool jestAzjatycki = Regex.IsMatch(tekst, @"\p{IsCJKUnifiedIdeographs}");
            int licznikZnakow = 0;
            int licznikSlow = 0;
            Stopwatch stoper = Stopwatch.StartNew();
            for (int i = 0; i < tekst.Length; i++)
            {
                char c = tekst[i];

                if (char.IsWhiteSpace(c))
                {
                    if (!jestAzjatycki) licznikSlow++;
                }
                else
                {
                    licznikZnakow++;
                    if (jestAzjatycki) licznikSlow++;
                }
            }
            if (!jestAzjatycki) licznikSlow++;
            stoper.Stop();
            label_wynik.Text = $"Znaki: {licznikZnakow}\r\n" +
                               $"Słowa: {licznikSlow}\r\n" +
                               $"W milisekundach: {stoper.Elapsed.TotalMilliseconds} ms";
        }
    }
}
