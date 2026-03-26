using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using HtmlAgilityPack;
using System.Net;
using System.Net.Mail;

namespace copy_SIE
{
    public partial class Form1 : Form
    {
        String codigo,ultimo,error_email;
        int index;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void b1_Click_1(object sender, EventArgs e)
        {
            try
            {
                var htmlDoc1 = new HtmlAgilityPack.HtmlDocument();

                index = 1;
                codigo = "";
                ultimo = "";
                codigo = (string)Clipboard.GetData(DataFormats.Html);
                ultimo = codigo;
                wb.DocumentText = ultimo;
                Clipboard.Clear();

                //t1.Text = ultimo;

                /*if (Clipboard.ContainsText())
                {
                    t1.Text = Clipboard.GetText();
                }
                if (Clipboard.ContainsData(DataFormats.Rtf))
                {
                    rtb1.Rtf = (string)Clipboard.GetData(DataFormats.Rtf);
                }
                if (Clipboard.ContainsData(DataFormats.Html))
                {
                    t3.Text= (string)Clipboard.GetData(DataFormats.Html);
                    wb.DocumentText = t3.Text;
                }
                else if (Clipboard.ContainsImage())
                {
                }*/
            }
            catch (Exception er)
            {
                MessageBox.Show(er.ToString());
            }
        }

        private void b2_Click_1(object sender, EventArgs e)
        {
            try
            {
                int i = 1;
                var htmlDoc2 = new HtmlAgilityPack.HtmlDocument();
                htmlDoc2.LoadHtml(ultimo);
                //var htmlcut2 = htmlDoc2.DocumentNode.SelectSingleNode("//table").NextSibling;
                var htmlcut2 = htmlDoc2.DocumentNode.SelectNodes("//table");

                foreach (var fila in htmlcut2)
                {
                    if (i == index)
                    {
                        wb.DocumentText = fila.OuterHtml;
                        //t1.Text = fila.OuterHtml;
                        index++;
                    }

                    i++;
                }
            }
            catch (Exception er)
            {
                MessageBox.Show(er.ToString());
            }            
        }

      

        private void b3_Click(object sender, EventArgs e)
        {
            try
            {
                if (enviaremail("vwexperienciade10@carone.com.mx", t3.Text.Trim(), "", "", t1.Text.Trim(), t2.Text.Trim() + "<br/><br/>" + wb.DocumentText, t2.Text.Trim() + "<br/><br/>" + wb.DocumentText))
                {
                    MessageBox.Show("Correo Enviado");
                }
                else
                {
                    MessageBox.Show(error_email);
                }
            }
            catch (Exception er)
            {
                MessageBox.Show(er.ToString());
            }
        }


        public bool enviaremail(String from, String to, String cc, String bcc, String subject, String text, String html)
        {
            try
            {
                int i;
                MailMessage correo1 = new MailMessage();
                SmtpClient smtp1 = new SmtpClient();
                if (from == "") return false;
                else correo1.From = new MailAddress(from);
                if (to == "")
                {
                    error_email = "Sin Destinatario";
                    return false;
                }
                else
                {
                    string[] para = Regex.Split(to, ",");
                    for (i = 0; i < para.Length; i++)
                    {
                        if (para[i].ToString() != "") correo1.To.Add(para[i]);
                    }
                }
                if (cc != "")
                {
                    string[] copias = Regex.Split(cc, ",");
                    for (i = 0; i < copias.Length; i++)
                    {
                        if (copias[i] != "") correo1.CC.Add(copias[i]);
                    }
                }
                if (bcc != "")
                {
                    string[] hiden_copias = Regex.Split(bcc, ",");
                    for (i = 0; i < hiden_copias.Length; i++)
                    {
                        if (hiden_copias[i] != "") correo1.Bcc.Add(hiden_copias[i]);
                    }
                }
                correo1.Subject = subject;
                AlternateView item = AlternateView.CreateAlternateViewFromString(text, null, "text/plain");
                AlternateView view2 = AlternateView.CreateAlternateViewFromString(html, null, "text/html");
                correo1.Body = "";
                correo1.IsBodyHtml = true;
                correo1.AlternateViews.Add(item);
                correo1.AlternateViews.Add(view2);
                correo1.Priority = MailPriority.Normal;
                smtp1.Host = "192.168.11.97";
                smtp1.Port = 25;
                smtp1.Credentials = new NetworkCredential(from, "vw*2017C");
                smtp1.Send(correo1);
                correo1 = null;
                smtp1 = null;
                item = null;
                view2 = null;
                return true;
            }
            catch (Exception er)
            {
                error_email = er.ToString();
                return false;
            }
        }



    }
}
