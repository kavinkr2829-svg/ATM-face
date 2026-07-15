using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
         
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string server = "smtp.gmail.com";
                string from = txtfrom.Text;
                int port = 587;
                using (MailMessage mm = new MailMessage(from, txtto.Text, txtsub.Text, txtbody.Text))
                {
                    using (SmtpClient cli = new SmtpClient(server, port))
                    {
                        cli.UseDefaultCredentials = false;
                        cli.EnableSsl = true;
                        cli.Credentials = new NetworkCredential(from, txtpass.Text);
                        cli.Send(mm);
                        MessageBox.Show("sent");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //        try
            //        {
            //            Cursor = Cursors.WaitCursor;

            //            MailAddress from = new MailAddress("bgatt64@gmail.com", "Bob Gatto");
            //            MailAddress to = new MailAddress("jawahar19032001@gmail.com", "Bob Gatto");

            //            MailMessage eMsg = new MailMessage(from, to);
            //            eMsg.Subject = "Your Password Renewal Request";
            //            eMsg.IsBodyHtml = true;
            //            eMsg.Body = "This is the body.";

            //            SmtpClient eClient = new SmtpClient("smtp.gmail.com", 587);
            //            eClient.EnableSsl = true;
            //            eClient.UseDefaultCredentials = true; 

            //// The following email and password used is that of my own gmail email
            //// that I use for my own personal email.

            //            eClient.Credentials = new System.Net.NetworkCredential("kboy05621@gmail.com", "Jawahar@01");
            //            eClient.Send(eMsg);
            //        }
            //        catch (SmtpException ex)
            //        {
            //            throw new ApplicationException("SmtpException has occurred: " + ex.Message);
            //        }
            //        catch (Exception ex)
            //        {
            //            throw ex;
            //        }
        }
    }
}
