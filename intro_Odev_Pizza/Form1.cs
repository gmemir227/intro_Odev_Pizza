using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace intro_Odev_Pizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double genelToplam = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Kılıç Pizza";
        }
        private void GenelToplamHesapla()
        {
            genelToplam = 0;
            foreach (string item in lstSiparisler.Items)
            {
                string[] parcalar = item.Split(':');
                string fiyatParcasi = parcalar[parcalar.Length - 1].Replace("TL","");
                genelToplam += Convert.ToDouble(fiyatParcasi);
            }
            lblGenelToplam.Text = genelToplam.ToString() + " TL";
        }
        private void AlanlariTemizle()
        {
            cmbBoyut.SelectedIndex = -1;
            foreach (Control ctrl in groupBoxPizzalar.Controls)
            {
                if(ctrl is RadioButton rb)
                {
                    rb.Checked = false;
                }
            }
            foreach (Control ctrl in groupBoxMalzemeler.Controls)
            {
                if(ctrl is CheckBox chk)
                {
                    chk.Checked = false;
                }
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if(cmbBoyut.SelectedIndex==-1)
            {
                MessageBox.Show("Lütfen pizza boyutu seçiniz.");
                return;
            }

            bool pizzaSecildi = false;
            string secilenPizzaCesidi = "";
            double pizzaFiyati = 55;

            foreach (Control ctrl in groupBoxPizzalar.Controls)
            {
                if(ctrl is RadioButton rb && rb.Checked)
                {
                    secilenPizzaCesidi=rb.Text;
                    pizzaSecildi = true;
                    break;
                }
                
            }
            
            if(!pizzaSecildi)
            {
                MessageBox.Show("Lütfen pizza çeşidi seçiniz.");
                return;
            }

            double boyutFiyati = 0;
            string secilenBoyut = cmbBoyut.SelectedItem.ToString();
            if(secilenBoyut.Contains("10"))
            {
                boyutFiyati=10;
            }
            else if(secilenBoyut.Contains("15"))
            {
                boyutFiyati = 15;
            }
            else if (secilenBoyut.Contains("20"))
            {
                boyutFiyati = 20;
            }
            else if (secilenBoyut.Contains("30"))
            {
                boyutFiyati = 30;
            }
            else if (secilenBoyut.Contains("40"))
            {
                boyutFiyati = 40;
            }

            string ekMalzemeler = "";
            double ekMalzemeFiyati = 0;
            int sayac = 0;

            foreach (Control ctrl in groupBoxMalzemeler.Controls)
            {
                if (ctrl is CheckBox chk && chk.Checked)
                {
                    ekMalzemeler += chk.Text + ", ";
                    ekMalzemeFiyati += 15;
                    sayac++;
                }
            }

            if (sayac == 0) ekMalzemeler = "Yok";
            else ekMalzemeler = ekMalzemeler.TrimEnd(' ', ',');

            double toplamSiparis = boyutFiyati + pizzaFiyati + ekMalzemeFiyati;
            string siparisSatiri = $"Boyut: {secilenBoyut.Split(' ')[0]}| Çeşit: {secilenPizzaCesidi} | Ekstra: {ekMalzemeler} | Tutar: {toplamSiparis} TL";
            lstSiparisler.Items.Add(siparisSatiri);
            GenelToplamHesapla();

            AlanlariTemizle();

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if(lstSiparisler.SelectedIndex!=-1)
            {
                lstSiparisler.Items.RemoveAt(lstSiparisler.SelectedIndex);
                GenelToplamHesapla();
            }
        }
    }
}
