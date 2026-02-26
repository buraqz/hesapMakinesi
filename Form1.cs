using System.Data.SQLite;

namespace hesapMakinesi
{
    public partial class Form1 : Form
    {

        string baglantiCumlesi = "Data Source=hesap.db;Version=3;";

        string islem;
        double sayi1;
        double sayi2;
        double sonuc;
        bool kontrol = false;
        string kayit;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "1";
            this.ActiveControl = null;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "2";
            this.ActiveControl = null;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "3";
            this.ActiveControl = null;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "4";
            this.ActiveControl = null;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "5";
            this.ActiveControl = null;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "6";
            this.ActiveControl = null;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "7";
            this.ActiveControl = null;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "8";
            this.ActiveControl = null;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "9";
            this.ActiveControl = null;
        }

        private void button0_Click(object sender, EventArgs e)
        {
            TextBox1.Text += "0";
            this.ActiveControl = null;
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            TextBox1.Clear();
            sayi1 = 0;
            sayi2 = 0;
            sonuc = 0;
            islem = null;
            kontrol = false;
            this.ActiveControl = null;
        }

        private void buttonArti_Click(object sender, EventArgs e)
        {
            if (double.TryParse(TextBox1.Text, out sayi1))
            {
                TextBox1.Clear();
                islem = "+";
            }
            else
            {
                MessageBox.Show("Ýþlem seçmeden önce sayý girmeniz gerekmektedir.", "Uyarý!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.ActiveControl = null;
        }

        private void buttonEksi_Click(object sender, EventArgs e)
        {
            if (double.TryParse(TextBox1.Text, out sayi1))
            {
                TextBox1.Clear();
                islem = "-";
            }
            else
            {
                MessageBox.Show("Ýþlem seçmeden önce sayý girmeniz gerekmektedir.", "Uyarý!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.ActiveControl = null;
        }

        private void buttonCarpi_Click(object sender, EventArgs e)
        {
            if (double.TryParse(TextBox1.Text, out sayi1))
            {
                TextBox1.Clear();
                islem = "*";
            }
            else
            {
                MessageBox.Show("Ýþlem seçmeden önce sayý girmeniz gerekmektedir.", "Uyarý!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.ActiveControl = null;
        }

        private void buttonBölme_Click(object sender, EventArgs e)
        {
            if (double.TryParse(TextBox1.Text, out sayi1))
            {
                TextBox1.Clear();
                islem = "/";
            }
            else
            {
                MessageBox.Show("Ýþlem seçmeden önce sayý girmeniz gerekmektedir.", "Uyarý!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.ActiveControl = null;
        }

        private void buttonEsit_Click(object sender, EventArgs e)
        {
            if (double.TryParse(TextBox1.Text, out sayi2))
            {
                switch (islem)
                {
                    case "+":
                        sonuc = sayi1 + sayi2;
                        kontrol = true;
                        break;
                    case "-":
                        sonuc = sayi1 - sayi2;
                        kontrol = true;
                        break;
                    case "*":
                        sonuc = sayi1 * sayi2;
                        kontrol = true;
                        break;
                    case "/":
                        sonuc = sayi1 / sayi2;
                        kontrol = true;
                        break;
                    default:
                        MessageBox.Show("Geçerli bir iþlem seçmediniz, iþlemi sýfýrlayýp yeniden baþlayýn.", "Uyarý!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        kontrol = false;
                        break;
                }

                if (kontrol)
                {
                    TextBox1.Text = Convert.ToString(sonuc);
                    kayit = $"{sayi1} {islem} {sayi2} = {sonuc}";
                    gecmisListesi.Items.Insert(0, kayit);

                    using (var baglanti = new SQLiteConnection(baglantiCumlesi))
                    {
                        baglanti.Open();
                        var ekleKomutu = new SQLiteCommand("INSERT INTO Gecmis (Islem) VALUES (@islem)", baglanti);
                        ekleKomutu.Parameters.AddWithValue("@islem", kayit);
                        ekleKomutu.ExecuteNonQuery();
                    }

                }
            }
            else
            {
                MessageBox.Show("Ýþlemi tamamlamadan önce iki sayý girmeniz gerekmektedir.", "Uyarý!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                kontrol = false;
            }
            this.ActiveControl = null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                var tabloKomut = new SQLiteCommand("CREATE TABLE IF NOT EXISTS Gecmis (Id INTEGER PRIMARY KEY AUTOINCREMENT, Islem TEXT)", baglanti);
                tabloKomut.ExecuteNonQuery();

                var getirKomut = new SQLiteCommand("SELECT Islem FROM Gecmis ORDER BY Id DESC LIMIT 10", baglanti);
                var oku = getirKomut.ExecuteReader();

                while (oku.Read())
                {
                    gecmisListesi.Items.Add(oku["Islem"].ToString());
                }
            }
        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (char.IsDigit(e.KeyChar))
            {
                TextBox1.Text += e.KeyChar.ToString();
            }
            else if (e.KeyChar == (char)Keys.Back)
            {
                if (TextBox1.Text.Length > 0)
                {
                    TextBox1.Text = TextBox1.Text.Remove(TextBox1.Text.Length - 1);
                }
            }
            else if (e.KeyChar == '+' || e.KeyChar == '-' || e.KeyChar == '*' || e.KeyChar == '/')
            {
                if (e.KeyChar == '+')
                {
                    buttonArti.PerformClick();
                }
                else if (e.KeyChar == '-')
                {
                    buttonEksi.PerformClick();
                }
                else if (e.KeyChar == '*')
                {
                    buttonCarpi.PerformClick();
                }
                else if (e.KeyChar == '/')
                {
                    buttonBölme.PerformClick();
                }
            }
            e.Handled = true;
        }

        private void buttonDel_Click(object sender, EventArgs e)
        {
            if (TextBox1.Text.Length > 0)
            {
                TextBox1.Text = TextBox1.Text.Remove(TextBox1.Text.Length - 1);
            }
        }
        private void buttonGecmisTemizle_Click(object sender, EventArgs e)
        {
            gecmisListesi.Items.Clear();

            using (var baglanti = new SQLiteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                var silKomutu = new SQLiteCommand("DELETE FROM Gecmis", baglanti);
                silKomutu.ExecuteNonQuery();

                var sayaciSifirla = new SQLiteCommand("UPDATE sqlite_sequence SET seq = 0 WHERE name = 'Gecmis'", baglanti);
                sayaciSifirla.ExecuteNonQuery();
            }
            this.ActiveControl = null;
        }
    }
}
