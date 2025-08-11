using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tcc_01
{
    public partial class FormEsqueciSenha : Form
    {
        public FormEsqueciSenha()
        {
            InitializeComponent();
        }

        public void EnviarEmail(string destinatario, string nomeUsuario)
        {
            try
            {
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("daitogio@gmail.com");
                mail.To.Add(destinatario);
                mail.Subject = "Cadastro realizado com sucesso!";
                mail.Body = $"Olá {nomeUsuario},\n\nSeu cadastro foi concluído com sucesso!\n\nAbraços,\nEquipe do Sistema\nResponda o nosso questionário e dê seu feedback: https://forms.gle/bpbNwBsx4JvToDLZ8";
                mail.IsBodyHtml = false;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("daitogito@gmail.com", "yayl grdo dwtq mqgc"); // senha de app do Gmail
                smtp.EnableSsl = true;

                smtp.Send(mail);
                MessageBox.Show("E-mail enviado com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao enviar e-mail: " + ex.Message);
            }
        }

    }
}
