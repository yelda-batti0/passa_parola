using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace passa_parola
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int soruno = 0, dogru = 0, yanlis = 0;



        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            linkLabel1.Text = "Sonraki";
            soruno++;
            this.Text = "Soru" + " " + soruno.ToString();

            if (soruno == 1)
            {
                richTextBox1.Text = "Türkiye'nin başkenti olan şehir.";
                button1.BackColor = Color.Yellow;
            }
            if (soruno == 2)
            {
                richTextBox1.Text = "Denizlerde yolcu ve yük taşıyan büyük ulaşım aracı.";
                button2.BackColor = Color.Yellow;

            }
            if (soruno == 3)
            {
                richTextBox1.Text = "Portakal ve limonda bol bulunan vitamin.";
                button3.BackColor = Color.Yellow;
            }
            if (soruno == 4)
            {
                richTextBox1.Text = "Masallarda sıkça geçen, ateş püskürten efsanevi yaratık.";
                button4.BackColor = Color.Yellow;

            }
            if (soruno == 5)
            {
                richTextBox1.Text = "Evlerimizin çevresini kapatan koruyucu yapı.";
                button24.BackColor = Color.Yellow;
            }

            if (soruno == 6)
            {
                richTextBox1.Text = "Bilimsel deneylerin yapıldığı çalışma alanı.";
                button23.BackColor = Color.Yellow;
            }

            if (soruno == 7)
            {
                richTextBox1.Text = "Güneş sisteminin merkezinde bulunan yıldız.";
                button22.BackColor = Color.Yellow;
            }

            if (soruno == 8)
            {
                richTextBox1.Text = "Hastaların tedavi edildiği sağlık kurumu.";
                button21.BackColor = Color.Yellow;
            }

            if (soruno == 9)
            {
                richTextBox1.Text = "Elektrik devrelerinde kullanılan ve akımın geçmesini sağlayan enerji türü.";
                button20.BackColor = Color.Yellow;
            }

            if (soruno == 10)
            {
                richTextBox1.Text = "Türkiye’nin en kalabalık şehri.";
                button19.BackColor = Color.Yellow;
            }

            if (soruno == 11)
            {
                richTextBox1.Text = "Sporcuların denge ve hareket çalışmaları yaptığı spor dalı.";
                button18.BackColor = Color.Yellow;
            }

            if (soruno == 12)
            {
                richTextBox1.Text = "Bilgisayarda yazı yazmamızı sağlayan donanım parçası.";
                button17.BackColor = Color.Yellow;
            }

            if (soruno == 13)
            {
                richTextBox1.Text = "Denizlerde ve okyanuslarda yaşayan büyük yırtıcı balık türlerinden biri.";
                button16.BackColor = Color.Yellow;
            }

            if (soruno == 14)
            {
                richTextBox1.Text = "Tarihi eserlerin sergilendiği yer.";
                button15.BackColor = Color.Yellow;
            }

            if (soruno == 15)
            {
                richTextBox1.Text = "Bir şeyin sayısını veya miktarını ifade eden kavram.";
                button14.BackColor = Color.Yellow;
            }

            if (soruno == 16)
            {
                richTextBox1.Text = "Öğrencilerin eğitim aldığı kurum.";
                button13.BackColor = Color.Yellow;
            }

            if (soruno == 17)
            {
                richTextBox1.Text = "Resim yapmak için kullanılan boyama aracı.";
                button12.BackColor = Color.Yellow;
            }

            if (soruno == 18)
            {
                richTextBox1.Text = "Müzikte düzenli tekrar eden ses dizisi.";
                button11.BackColor = Color.Yellow;
            }

            if (soruno == 19)
            {
                richTextBox1.Text = "Güneş sisteminde halkalarıyla ünlü gezegen.";
                button10.BackColor = Color.Yellow;
            }

            if (soruno == 20)
            {
                richTextBox1.Text = "Zamanı ölçmeye yarayan cihaz.";
                button9.BackColor = Color.Yellow;
            }

            if (soruno == 21)
            {
                richTextBox1.Text = "Gökyüzünde yolcu taşıyan hava aracı.";
                button8.BackColor = Color.Yellow;
            }

            if (soruno == 22)
            {
                richTextBox1.Text = "Hastalıklara neden olan mikroskobik canlı.";
                button7.BackColor = Color.Yellow;
            }

            if (soruno == 23)
            {
                richTextBox1.Text = "Bilgisayar programlarının genel adı.";
                button6.BackColor = Color.Yellow;
            }

            if (soruno == 24)
            {
                richTextBox1.Text = "Hayvanların sergilendiği ve korunduğu park.";
                button5.BackColor = Color.Yellow;
            }

        }
    


     private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                switch (soruno)
                {
                    case 1:
                        if (textBox1.Text == "ankara")
                        {
                            button1.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button1.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();

                        }

                        break;


                    case 2:
                        if (textBox1.Text == "buharlı gemi")
                        {
                            button2.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();

                        }
                        else
                        {
                            button2.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;


                    case 3:
                        if (textBox1.Text == "c vitamini")
                        {
                            button3.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();


                        }
                        else
                        {
                            button3.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;


                    case 4:
                        if (textBox1.Text == "dev")
                        {
                            button4.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button4.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;


                    case 5:
                        if (textBox1.Text == "eşik")
                        {
                            button24.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button24.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();

                        }

                        break;



                    case 6:
                        if (textBox1.Text == "fen laboratuvarı")
                        {
                            button23.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button23.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 7:
                        if (textBox1.Text == "güneş")
                        {
                            button22.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button22.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;



                    case 8:
                        if (textBox1.Text == "hastane")
                        {
                            button21.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button21.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 9:
                        if (textBox1.Text == "ısı")
                        {
                            button20.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button20.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 10:
                        if (textBox1.Text == "istanbul")
                        {
                            button19.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button19.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 11:
                        if (textBox1.Text == "jimnastik")
                        {
                            button18.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button18.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;
                    case 12:
                        if (textBox1.Text == "klavye")
                        {
                            button17.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button17.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 13:
                        if (textBox1.Text == "lüfer")
                        {
                            button16.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button16.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 14:
                        if (textBox1.Text == "müze")
                        {
                            button15.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button15.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;



                    case 15:
                        if (textBox1.Text == "numara")
                        {
                            button14.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button14.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 16:
                        if (textBox1.Text == "okul")
                        {
                            button13.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button13.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();

                        }

                        break;

                    case 17:
                        if (textBox1.Text == "pastel")
                        {
                            button12.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button12.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 18:
                        if (textBox1.Text == "ritim")
                        {
                            button11.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button11.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;
                    case 19:
                        if (textBox1.Text == "satürn")
                        {
                            button10.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button10.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 20:
                        if (textBox1.Text == "takvim")
                        {
                            button9.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button9.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;
                    case 21:
                        if (textBox1.Text == "uçak")
                        {
                            button8.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button8.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();

                        }

                        break;



                    case 22:
                        if (textBox1.Text == "virüs")
                        {
                            button7.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();

                        }
                        else
                        {
                            button7.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 23:
                        if (textBox1.Text == "yazılım")
                        {
                            button6.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button6.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                    case 24:
                        if (textBox1.Text == "zoolojik park")
                        {
                            button5.BackColor = Color.Green;
                            dogru++;
                            label3.Text = dogru.ToString();
                        }
                        else
                        {
                            button5.BackColor = Color.Red;
                            yanlis++;
                            label4.Text = yanlis.ToString();
                        }

                        break;

                   



                }



            }
        }


    }

    
    }
