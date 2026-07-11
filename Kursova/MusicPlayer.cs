using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace Kursova
{
    public partial class MS : Form
    {
        private List<string> Musics = new List<string>();
        Queue<string> q = new Queue<string>();

        private Dictionary<string, string> songIndexToOriginalIndex = new Dictionary<string, string>();

        private const int distanceThreshold = 500;
        private int lastPlayedIndex = -1;

        private bool isPlaying = false;
        private bool isRepeating = false;
        private bool isRandom = false;

        private Image playImage;
        private Image pauseImage;
        private Image originalRepeatImage;
        private Image originalRandomImage;
        private Timer darkenTimer = new Timer();



        public MS()
        {
            InitializeComponent();

            playImage = Properties.Resources.play_icon;
            pauseImage = Properties.Resources.pause_icon;

            originalRepeatImage = Properties.Resources.repeat_icon;
            originalRandomImage = Properties.Resources.random_icon;

            darkenTimer.Interval = 50;
            darkenTimer.Tick += DarkenTimer_Tick;

            volumeicon.MouseEnter += PictureBoxVolume_MouseEnter;
            volumeicon.MouseLeave += PictureBoxVolume_MouseLeave;
            volumebar.MouseDown += trackBar1_MouseDown;
            volumebar.Scroll += VolumeTrackBar_Scroll;

            searchbox.Click += searchBox_Click;
            searchbox.TextChanged += SearchTextBox_TextChanged;
            searchbox.Leave += SearchTextBox_Leave;
            searchbox.Enter += SearchTextBox_Enter;

            songlist.SelectedIndexChanged += Songlist_SelectedIndexChanged;
            Player.PlayStateChange += Player_PlayStateChange;

            this.Click += Form1_Click;

            volumebar.Visible = false;
            search.Visible = true;


        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {

            if (searchbox.Text.Trim() != "")
            {
                search.Visible = false;
            }
            else
            {
                search.Visible = true;
            }
        }

        private void SearchTextBox_Leave(object sender, EventArgs e)
        {

            if (searchbox.Text.Trim() == "")
            {
                search.Visible = true;
            }
        }

        private void SearchTextBox_Enter(object sender, EventArgs e)
        {
            search.Visible = false;
        }
        private void Player_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {

            if ((WMPLib.WMPPlayState)e.newState == WMPLib.WMPPlayState.wmppsMediaEnded)
            {
                if (isRepeating)
                {
                    Player.Ctlcontrols.play();
                }
                else
                {
                    PlayNextSong();
                }
            }
            else if (isPlaying)
            {
                try
                {
                    Player.Ctlcontrols.play();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error playing media: {ex.Message}");
                }
            }

            playbtn.Image = SetImageOpacity(isPlaying ? pauseImage : playImage, 0.5f);
            darkenTimer.Start();
        }
        private void playbtn_Click(object sender, EventArgs e)
        {
            isPlaying = !isPlaying;
            if (isPlaying)
            {
                Player.Ctlcontrols.play();
            }
            else
            {
                Player.Ctlcontrols.pause();
            }

            playbtn.Image = SetImageOpacity(isPlaying ? pauseImage : playImage, 0.5f);
            darkenTimer.Start();
        }


        private Image SetImageOpacity(Image image, float opacity)
        {
            Bitmap bmp = new Bitmap(image.Width, image.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix matrix = new ColorMatrix();
                matrix.Matrix33 = opacity;

                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                g.DrawImage(image, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, attributes);
            }
            return bmp;
        }

        private void Songlist_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (searchbox.Text.Trim() != "")
            {
                PlaySelectedSongFromSearchResults();
            }
            else
            {
                PlaySelectedSong();
            }
        }
        private void PlaySelectedSongFromSearchResults()
        {
            int selectedIndex = songlist.SelectedIndex;

            if (songIndexToOriginalIndex.ContainsKey(selectedIndex.ToString()))
            {
                try
                {

                    int originalIndex = int.Parse(songIndexToOriginalIndex[selectedIndex.ToString()]);
                    Player.URL = Musics[originalIndex];
                    duration.Text = Player.currentMedia.durationString;
                    timer1.Start();
                    Player.Ctlcontrols.play();
                    isPlaying = true;
                    playbtn.Image = pauseImage;
                }
                catch (System.IndexOutOfRangeException)
                {
                    MessageBox.Show("Invalid song index", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void PlaySelectedSong()
        {
            int selectedIndex = songlist.SelectedIndex;

            if (selectedIndex >= 0 && selectedIndex < songlist.Items.Count)
            {
                try
                {
                    Player.URL = Musics[selectedIndex];
                    duration.Text = Player.currentMedia.durationString;
                    timer1.Start();
                    Player.Ctlcontrols.play();
                    isPlaying = true;
                    playbtn.Image = pauseImage;
                }
                catch (System.IndexOutOfRangeException)
                {
                    MessageBox.Show("Invalid song index", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void timer1_Tick_1(object sender, EventArgs e)
        {
            time.Text = Player.Ctlcontrols.currentPositionString;

            if (Player.playState == WMPLib.WMPPlayState.wmppsMediaEnded)
            {
                PlayNextSong();
            }

            if (Player.currentMedia != null)
            {
                duration.Text = Player.currentMedia.durationString;
            }
        }

        private void DarkenTimer_Tick(object sender, EventArgs e)
        {
            if (isPlaying)
            {
                playbtn.Image = pauseImage;
            }
            else
            {
                playbtn.Image = playImage;
                darkenTimer.Stop();
            }
        }

        private async void nextbtn_Click(object sender, EventArgs e)
        {
            PlayNextSong();

            Image originalImage = nextbtn.Image;

            nextbtn.Image = SetImageOpacity(originalImage, 0.5f);

            await Task.Delay(50);

            nextbtn.Image = originalImage;


        }

        private async void previousbtn_Click(object sender, EventArgs e)
        {
            PlayPreviousSong();

            Image originalImage = previousbtn.Image;

            previousbtn.Image = SetImageOpacity(originalImage, 0.5f);

            await Task.Delay(50);

            previousbtn.Image = originalImage;
        }

        private void PlayNextSong()
        {
            if (songlist.Items.Count > 0)
            {
                int nextIndex;

                if (isRandom)
                {
                    Random random = new Random();

                    List<int> availableIndexes = Enumerable.Range(0, songlist.Items.Count).ToList();

                    availableIndexes.Remove(lastPlayedIndex);

                    nextIndex = availableIndexes[random.Next(0, availableIndexes.Count)];

                    lastPlayedIndex = nextIndex;
                }
                else
                {
                    int currentIndex = songlist.SelectedIndex;
                    nextIndex = (currentIndex == songlist.Items.Count - 1) ? 0 : currentIndex + 1;
                }

                PlaySongByIndex(nextIndex);
            }
        }


        private void PlayPreviousSong()
        {
            if (songlist.Items.Count > 0)
            {
                int currentIndex = songlist.SelectedIndex;

                int previousIndex = (currentIndex == 0) ? songlist.Items.Count - 1 : currentIndex - 1;

                PlaySongByIndex(previousIndex);
            }
        }

        private void PlaySongByIndex(int index)
        {
            try
            {
                if (songIndexToOriginalIndex.ContainsKey(index.ToString()))
                {
                    int originalIndex = int.Parse(songIndexToOriginalIndex[index.ToString()]);

                    songlist.SelectedIndex = index;
                    Player.URL = Musics[originalIndex];
                    duration.Text = Player.currentMedia.durationString;
                    timer1.Start();
                    Player.Ctlcontrols.play();
                }
                else
                {
                    songlist.SelectedIndex = index;
                    Player.URL = Musics[index];
                    duration.Text = Player.currentMedia.durationString;
                    timer1.Start();
                    Player.Ctlcontrols.play();
                }
            }
            catch (System.IndexOutOfRangeException)
            {
                MessageBox.Show("Invalid song index", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VolumeTrackBar_Scroll(object sender, EventArgs e)
        {
            Player.settings.volume = volumebar.Value;

        }

        private void PictureBoxVolume_MouseEnter(object sender, EventArgs e)
        {
            volumebar.Visible = true;
        }

        private void PictureBoxVolume_MouseLeave(object sender, EventArgs e)
        {
            Rectangle keepVisibleRect = new Rectangle(
            volumeicon.Left - distanceThreshold,
            volumeicon.Top - distanceThreshold,
            volumeicon.Width + 2 * distanceThreshold,
            volumeicon.Height + 2 * distanceThreshold
        );

            if (!keepVisibleRect.Contains(volumeicon.PointToClient(MousePosition)))
            {
                if (volumebar.Visible)
                {
                    volumebar.Visible = false;
                }
            }
        }

        private void trackBar1_MouseDown(object sender, MouseEventArgs e)
        {
            volumebar.Focus();

            this.ActiveControl = null;
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Multiselect = true;

            if (open.ShowDialog() == DialogResult.OK)
            {
                AddSongsToList(open.FileNames);
            }
        }

        private void AddSongsToList(string[] songPaths)
        {
            foreach (var songPath in songPaths)
            {
                if (!Musics.Contains(songPath))
                {
                    Musics.Add(songPath);
                    q.Enqueue(Path.GetFileName(songPath));
                }
            }

            UpdateSongList();
        }

        private void UpdateSongList()
        {
            songlist.Items.Clear();
            foreach (string id in q)
            {
                songlist.Items.Add(id);
            }
        }

        private void repeatIcon_Click(object sender, EventArgs e)
        {
            isRepeating = !isRepeating;

            if (isRepeating)
            {
                repeatIcon.Image = SetImageOpacity(originalRepeatImage, 0.5f);
            }
            else
            {
                repeatIcon.Image = originalRepeatImage;
            }

        }

        private void searchfunc(object sender, EventArgs e)
        {
            String[] arr = q.ToArray();
            String search = searchbox.Text.ToLower();

            var items = (from a in arr
                         where a.ToLower().Contains(search)
                         select a).ToArray<String>();

            songlist.Items.Clear();
            songIndexToOriginalIndex.Clear();

            for (int i = 0; i < items.Length; i++)
            {
                songlist.Items.Add(items[i]);

                int originalIndex = Array.IndexOf(q.ToArray(), items[i]);
                songIndexToOriginalIndex[i.ToString()] = originalIndex.ToString();
            }
        }

        private void searchBox_Click(object sender, EventArgs e)
        {
            searchbox.Text = string.Empty;
        }

        private void randomIcon_Click(object sender, EventArgs e)
        {
            isRandom = !isRandom;

            if (isRandom)
            {
                randomIcon.Image = SetImageOpacity(originalRandomImage, 0.5f);
            }
            else
            {
                randomIcon.Image = originalRandomImage;
            }
        }

        private void search_Click(object sender, EventArgs e)
        {
            searchbox.Focus();
        }

        private void Form1_Click(object sender, EventArgs e)
        {
            if (!searchbox.Bounds.Contains(this.PointToClient(Cursor.Position)) &&
                !search.Bounds.Contains(this.PointToClient(Cursor.Position)))
            {
                this.ActiveControl = null;
            }
        }

        private void TextAbout_Click(object sender, EventArgs e)
        {
            AboutAuthor aboutAuthorForm = new AboutAuthor();
            aboutAuthorForm.SetAuthorInfo("MusicPlayer - MS", "Author - Sorochuk Yurii", "Gmail - soroka1488777@gmail.com", "Made for OOP");
            aboutAuthorForm.ShowDialog(this);
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            DeleteSelectedSong();
        }
        private void DeleteSelectedSong()
        {
            if (songlist.SelectedIndex != -1)
            {
                int selectedIndex = songlist.SelectedIndex;

                if (songIndexToOriginalIndex.ContainsKey(selectedIndex.ToString()))
                {
                    int originalIndex = int.Parse(songIndexToOriginalIndex[selectedIndex.ToString()]);

                    Musics.RemoveAt(originalIndex);
                    q = new Queue<string>(Musics.Select(Path.GetFileName));

                    int nextIndex = (originalIndex == Musics.Count) ? 0 : originalIndex;

                    UpdateSongList();

                    PlaySongByIndex(nextIndex);
                }
                else
                {
                    Musics.RemoveAt(selectedIndex);
                    q = new Queue<string>(Musics.Select(Path.GetFileName));

                    int nextIndex = (selectedIndex == Musics.Count) ? 0 : selectedIndex;

                    UpdateSongList();

                    PlaySongByIndex(nextIndex);
                }
            }
            else
            {
                MessageBox.Show("Please select a song to delete.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}