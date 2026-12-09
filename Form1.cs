using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Lab7_Flyweight
{
    public partial class Form1 : Form
    {
        private readonly List<Bird> _skyBirds = new List<Bird>();
        private readonly BirdFactory _birdFactory = new BirdFactory();
        private readonly Random _rnd = new Random();

        public Form1()
        {
            InitializeComponent();

            btnAddBirds.Click += btnAddBirds_Click;
            btnClearSky.Click += btnClearSky_Click;
            picSky.Paint += picSky_Paint;
            timer1.Tick += timer1_Tick;

            cmbSpecies.Items.AddRange(new string[] { "Ластівка", "Горобець", "Орел", "Чайка" });
            cmbSpecies.SelectedIndex = 0;

            timer1.Interval = 30;
            timer1.Start();
            UpdateStats();
        }

        private void btnAddBirds_Click(object sender, EventArgs e)
        {
            string selectedSpecies = cmbSpecies.SelectedItem.ToString();
            int count = (int)numCount.Value;

            // Отримуємо або створюємо один спільний об'єкт BirdType через фабрику
            BirdType sharedType = _birdFactory.GetBirdType(selectedSpecies);

            for (int i = 0; i < count; i++)
            {
                float x = _rnd.Next(0, picSky.Width);
                float y = _rnd.Next(20, picSky.Height - 20);
                float phase = (float)(_rnd.NextDouble() * Math.PI * 2);

                _skyBirds.Add(new Bird(x, y, sharedType, phase));
            }

            UpdateStats();
            picSky.Invalidate();
        }

        private void btnClearSky_Click(object sender, EventArgs e)
        {
            _skyBirds.Clear();
            UpdateStats();
            picSky.Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (_skyBirds.Count == 0) return;

            foreach (var bird in _skyBirds)
            {
                bird.Fly(picSky.Width);
            }

            // Перемальовуємо небо (PictureBox має вбудовану подвійну буферизацію, тому не мерехтить)
            picSky.Invalidate();
        }

        private void picSky_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            foreach (var bird in _skyBirds)
            {
                bird.Draw(e.Graphics);
            }
        }

        private void UpdateStats()
        {
            lblMemoryStats.Text = $"Птахів на небі: {_skyBirds.Count} | Унікальних об'єктів BirdType у пам'яті: {_birdFactory.CachedTypesCount}";
        }
    }
}