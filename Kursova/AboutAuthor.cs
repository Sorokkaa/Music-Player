using System;
using System.Windows.Forms;

namespace Kursova
{
    public partial class AboutAuthor : Form
    {
        private TextBox textAbout;
        public AboutAuthor()
        {
            InitializeComponents();
            StartPosition = FormStartPosition.CenterScreen;
            this.Focus();
        }
        private void InitializeComponents()
        {
            
            this.Text = "About";
            this.Size = new System.Drawing.Size(300, 150);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
           
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            textAbout = new TextBox(); 
            textAbout.Multiline = true;
            textAbout.ReadOnly = true;
            textAbout.Dock = DockStyle.Fill;
            textAbout.TextAlign = HorizontalAlignment.Center;

            this.Controls.Add(textAbout);
        }

        public void SetAuthorInfo(string line1, string line2, string line3, string line4)
        {
            textAbout.Text = $"{line1}\r\n{line2}\r\n{line3}\r\n{line4}";
        }

        private void AboutAuthor_Load(object sender, EventArgs e)
        {

        }

    }
}
