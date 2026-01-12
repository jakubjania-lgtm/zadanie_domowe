using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pszesylka
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /*nazwa funkcji:button1_click
            parametry wejściowe:object sender, EventArgs e
                 wartość zwracana:label5.Text,pictureBox1
                        informacje:Fukncja powoduje ze po klikniecu w przycisk "sprawdź cena" to zmienia sie rodzaj pocztowki na ktora klinkiemy i cena 
                         autor:Jakub Jania*/

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                pictureBox1.Image = Pszesylka.Properties.Resources.pocztowka__3_;
                label5.Text = "1 zł";

            }
            if (radioButton2.Checked)
            {
                pictureBox1.Image = Pszesylka.Properties.Resources.list__3_;
                label5.Text = "1,5 zł";
            }
            if (radioButton3.Checked)
            {
                pictureBox1.Image = Pszesylka.Properties.Resources.paczka__3_;
                label5.Text = "10 zł";
            }
        }
        /*nazwa funkcji:button2_click
            parametry wejściowe:object sender, EventArgs e
                 wartość zwracana:brak
                        informacje:Fukncja powoduje ze po klikniecu w przycisk "Zatwierź" sprawdza poprawnośc kodu pocztowego i wyswietla komunikat o tym czy udalo sie wyslac paczke
                         autor:Jakub Jania*/
        private void button2_Click(object sender, EventArgs e)
        {
            

         
            if (textBox2.Text.Length != 5)
            {
                MessageBox.Show("Nieprawidłowa liczba cyfr w kodzie pocztowym");
            }

         
            if (!textBox2.Text.All(char.IsDigit))
            {
                MessageBox.Show("Kod pocztowy powinien się składać z samych cyfr");
            }

       
            MessageBox.Show("Dane przesyłki zostały wprowadzone");
        }

    }
}
