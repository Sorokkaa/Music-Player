using System.Drawing;
using System.Windows.Forms;

namespace Kursova
{
    partial class MS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MS));
            this.duration = new System.Windows.Forms.Label();
            this.time = new System.Windows.Forms.Label();
            this.songlist = new System.Windows.Forms.ListBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.volumebar = new System.Windows.Forms.TrackBar();
            this.searchbox = new System.Windows.Forms.TextBox();
            this.search = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.TextAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.Player = new AxWMPLib.AxWindowsMediaPlayer();
            this.deletebtn = new System.Windows.Forms.PictureBox();
            this.randomIcon = new System.Windows.Forms.PictureBox();
            this.searchIcon = new System.Windows.Forms.PictureBox();
            this.repeatIcon = new System.Windows.Forms.PictureBox();
            this.volumeicon = new System.Windows.Forms.PictureBox();
            this.addbtn = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.previousbtn = new System.Windows.Forms.PictureBox();
            this.nextbtn = new System.Windows.Forms.PictureBox();
            this.playbtn = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.volumebar)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deletebtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.randomIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repeatIcon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.volumeicon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.addbtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.previousbtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nextbtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.playbtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // duration
            // 
            this.duration.AutoSize = true;
            this.duration.Location = new System.Drawing.Point(722, 389);
            this.duration.Name = "duration";
            this.duration.Size = new System.Drawing.Size(34, 13);
            this.duration.TabIndex = 8;
            this.duration.Text = "00:00";
            // 
            // time
            // 
            this.time.AutoSize = true;
            this.time.Location = new System.Drawing.Point(687, 389);
            this.time.Name = "time";
            this.time.Size = new System.Drawing.Size(39, 13);
            this.time.TabIndex = 9;
            this.time.Text = "00:00/";
            // 
            // songlist
            // 
            this.songlist.BackColor = System.Drawing.Color.GhostWhite;
            this.songlist.Cursor = System.Windows.Forms.Cursors.Hand;
            this.songlist.Font = new System.Drawing.Font("Monotype Corsiva", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.songlist.FormattingEnabled = true;
            this.songlist.ItemHeight = 18;
            this.songlist.Location = new System.Drawing.Point(31, 79);
            this.songlist.Name = "songlist";
            this.songlist.Size = new System.Drawing.Size(766, 274);
            this.songlist.TabIndex = 10;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick_1);
            // 
            // volumebar
            // 
            this.volumebar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.volumebar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.volumebar.Location = new System.Drawing.Point(552, 458);
            this.volumebar.Maximum = 100;
            this.volumebar.Name = "volumebar";
            this.volumebar.Size = new System.Drawing.Size(115, 45);
            this.volumebar.TabIndex = 12;
            this.volumebar.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // searchbox
            // 
            this.searchbox.BackColor = System.Drawing.Color.GhostWhite;
            this.searchbox.Location = new System.Drawing.Point(53, 55);
            this.searchbox.Name = "searchbox";
            this.searchbox.Size = new System.Drawing.Size(744, 20);
            this.searchbox.TabIndex = 15;
            this.searchbox.TextChanged += new System.EventHandler(this.searchfunc);
            // 
            // search
            // 
            this.search.AutoSize = true;
            this.search.BackColor = System.Drawing.Color.GhostWhite;
            this.search.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.search.Location = new System.Drawing.Point(55, 58);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(40, 13);
            this.search.TabIndex = 18;
            this.search.Text = "Пошук";
            this.search.Click += new System.EventHandler(this.search_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.GhostWhite;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.TextAbout});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(820, 24);
            this.menuStrip1.TabIndex = 19;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // TextAbout
            // 
            this.TextAbout.Name = "TextAbout";
            this.TextAbout.Size = new System.Drawing.Size(52, 20);
            this.TextAbout.Text = "About";
            this.TextAbout.Click += new System.EventHandler(this.TextAbout_Click);
            // 
            // Player
            // 
            this.Player.Enabled = true;
            this.Player.Location = new System.Drawing.Point(127, 389);
            this.Player.Name = "Player";
            this.Player.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("Player.OcxState")));
            this.Player.Size = new System.Drawing.Size(580, 45);
            this.Player.TabIndex = 3;
            // 
            // deletebtn
            // 
            this.deletebtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deletebtn.Image = ((System.Drawing.Image)(resources.GetObject("deletebtn.Image")));
            this.deletebtn.Location = new System.Drawing.Point(742, 27);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(23, 22);
            this.deletebtn.TabIndex = 20;
            this.deletebtn.TabStop = false;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // randomIcon
            // 
            this.randomIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.randomIcon.Image = global::Kursova.Properties.Resources.random_icon;
            this.randomIcon.Location = new System.Drawing.Point(260, 453);
            this.randomIcon.Name = "randomIcon";
            this.randomIcon.Size = new System.Drawing.Size(40, 35);
            this.randomIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.randomIcon.TabIndex = 17;
            this.randomIcon.TabStop = false;
            this.randomIcon.Click += new System.EventHandler(this.randomIcon_Click);
            // 
            // searchIcon
            // 
            this.searchIcon.BackColor = System.Drawing.Color.GhostWhite;
            this.searchIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchIcon.Image = global::Kursova.Properties.Resources.search_icon;
            this.searchIcon.Location = new System.Drawing.Point(31, 55);
            this.searchIcon.Name = "searchIcon";
            this.searchIcon.Size = new System.Drawing.Size(22, 20);
            this.searchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.searchIcon.TabIndex = 16;
            this.searchIcon.TabStop = false;
            // 
            // repeatIcon
            // 
            this.repeatIcon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.repeatIcon.Image = global::Kursova.Properties.Resources.repeat_icon;
            this.repeatIcon.Location = new System.Drawing.Point(306, 453);
            this.repeatIcon.Name = "repeatIcon";
            this.repeatIcon.Size = new System.Drawing.Size(34, 35);
            this.repeatIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.repeatIcon.TabIndex = 14;
            this.repeatIcon.TabStop = false;
            this.repeatIcon.Click += new System.EventHandler(this.repeatIcon_Click);
            // 
            // volumeicon
            // 
            this.volumeicon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.volumeicon.Image = global::Kursova.Properties.Resources.sound_icon;
            this.volumeicon.Location = new System.Drawing.Point(508, 450);
            this.volumeicon.Name = "volumeicon";
            this.volumeicon.Size = new System.Drawing.Size(38, 38);
            this.volumeicon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.volumeicon.TabIndex = 13;
            this.volumeicon.TabStop = false;
            // 
            // addbtn
            // 
            this.addbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addbtn.Image = global::Kursova.Properties.Resources.add_icon;
            this.addbtn.Location = new System.Drawing.Point(771, 29);
            this.addbtn.Name = "addbtn";
            this.addbtn.Size = new System.Drawing.Size(26, 20);
            this.addbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.addbtn.TabIndex = 11;
            this.addbtn.TabStop = false;
            this.addbtn.Click += new System.EventHandler(this.addbtn_Click);
            // 
            // pictureBox7
            // 
            this.pictureBox7.Location = new System.Drawing.Point(147, 380);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(542, 11);
            this.pictureBox7.TabIndex = 7;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Location = new System.Drawing.Point(119, 360);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(36, 50);
            this.pictureBox6.TabIndex = 6;
            this.pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Location = new System.Drawing.Point(678, 366);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(36, 50);
            this.pictureBox5.TabIndex = 5;
            this.pictureBox5.TabStop = false;
            // 
            // previousbtn
            // 
            this.previousbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.previousbtn.Image = global::Kursova.Properties.Resources.previous_icon;
            this.previousbtn.Location = new System.Drawing.Point(346, 438);
            this.previousbtn.Name = "previousbtn";
            this.previousbtn.Size = new System.Drawing.Size(38, 50);
            this.previousbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.previousbtn.TabIndex = 2;
            this.previousbtn.TabStop = false;
            this.previousbtn.Click += new System.EventHandler(this.previousbtn_Click);
            // 
            // nextbtn
            // 
            this.nextbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.nextbtn.Image = global::Kursova.Properties.Resources.next_icon;
            this.nextbtn.Location = new System.Drawing.Point(451, 438);
            this.nextbtn.Name = "nextbtn";
            this.nextbtn.Size = new System.Drawing.Size(40, 50);
            this.nextbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.nextbtn.TabIndex = 1;
            this.nextbtn.TabStop = false;
            this.nextbtn.Click += new System.EventHandler(this.nextbtn_Click);
            // 
            // playbtn
            // 
            this.playbtn.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.playbtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.playbtn.Image = global::Kursova.Properties.Resources.play_icon;
            this.playbtn.Location = new System.Drawing.Point(390, 430);
            this.playbtn.Name = "playbtn";
            this.playbtn.Size = new System.Drawing.Size(55, 58);
            this.playbtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.playbtn.TabIndex = 0;
            this.playbtn.TabStop = false;
            this.playbtn.Click += new System.EventHandler(this.playbtn_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Location = new System.Drawing.Point(100, 401);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(631, 50);
            this.pictureBox4.TabIndex = 4;
            this.pictureBox4.TabStop = false;
            // 
            // MS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(820, 515);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.search);
            this.Controls.Add(this.randomIcon);
            this.Controls.Add(this.searchIcon);
            this.Controls.Add(this.searchbox);
            this.Controls.Add(this.repeatIcon);
            this.Controls.Add(this.volumeicon);
            this.Controls.Add(this.addbtn);
            this.Controls.Add(this.songlist);
            this.Controls.Add(this.duration);
            this.Controls.Add(this.time);
            this.Controls.Add(this.pictureBox7);
            this.Controls.Add(this.pictureBox6);
            this.Controls.Add(this.pictureBox5);
            this.Controls.Add(this.previousbtn);
            this.Controls.Add(this.nextbtn);
            this.Controls.Add(this.playbtn);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.Player);
            this.Controls.Add(this.volumebar);
            this.Controls.Add(this.menuStrip1);
            this.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.HelpButton = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "MS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MS";
            this.TransparencyKey = System.Drawing.SystemColors.ActiveBorder;
            ((System.ComponentModel.ISupportInitialize)(this.volumebar)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deletebtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.randomIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repeatIcon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.volumeicon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.addbtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.previousbtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nextbtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.playbtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox playbtn;
        private System.Windows.Forms.PictureBox nextbtn;
        private System.Windows.Forms.PictureBox previousbtn;
        private AxWMPLib.AxWindowsMediaPlayer Player;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private PictureBox pictureBox7;
        private Label duration;
        private Label time;
        private ListBox songlist;
        private Timer timer1;
        private TrackBar volumebar;
        private PictureBox volumeicon;
        private PictureBox addbtn;
        private TextBox searchbox;
        private PictureBox searchIcon;
        private PictureBox repeatIcon;
        private PictureBox randomIcon;
        private Label search;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem TextAbout;
        private PictureBox deletebtn;
    }
}

