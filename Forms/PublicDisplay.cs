using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace AZ_Kviz
{
    internal partial class PublicDisplay : Form
    {
        private readonly Font activeFont = new Font("Arial", 99.75f, FontStyle.Underline);
        private readonly Font inactiveFont = new Font("Arial", 99.75f, FontStyle.Regular);
        private readonly GameState gameState;
        private readonly Countdown countdown;

        private Bitmap backgroundBitmap;

        public PublicDisplay(GameState gameState, Countdown countdown)
        {
            InitializeComponent();

            Disposed += (sender, args) =>
            {
                countdown.Start -= Countdown_Start;
                countdown.TimerTicked -= Countdown_TimerTicked;
                countdown.Finished -= Countdown_Finished;

                gameState.PlayerChanged -= Game_PlayerChanged;
                gameState.StatsChanged -= Game_StatsChanged;

                activeFont.Dispose();
                inactiveFont.Dispose();

                backgroundBitmap?.Dispose();
                backgroundBitmap = null;
            };

            this.gameState = gameState ?? throw new ArgumentNullException(nameof(gameState));
            this.countdown = countdown ?? throw new ArgumentNullException(nameof(countdown));

            countdown.Start += Countdown_Start;
            countdown.TimerTicked += Countdown_TimerTicked;
            countdown.Finished += Countdown_Finished;

            gameState.PlayerChanged += Game_PlayerChanged;
            gameState.StatsChanged += Game_StatsChanged;


            // Nastavení reálných jmen hráčů pro zobrazení na veřejném monitoru
            playerOneLabel.Text = gameState.PlayerOne.Name;
            playerTwoLabel.Text = gameState.PlayerTwo.Name;

            // Inicializace výchozího stavu
            Game_PlayerChanged();
            Game_StatsChanged();
        }

        public void Conclude()
        {
            if (conclusionPanel.Visible) return;
            conclusionPanel.Visible = true;

            // Statistiky na konci hry taháme přímo z instancí hráčů
            playerOneCorrectBox.Text = gameState.PlayerOne.Correct.ToString();
            playerOneIncorrectBox.Text = gameState.PlayerOne.Incorrect.ToString();
            playerTwoCorrectBox.Text = gameState.PlayerTwo.Correct.ToString();
            playerTwoIncorrectBox.Text = gameState.PlayerTwo.Incorrect.ToString();
        }

        public void HighlightField(uint fieldId) => gameBoard.HighlightField(fieldId);

        public void ClearHighlight() => gameBoard.ClearHighlight();


        private void Game_StatsChanged()
        {
            RunOnUiThread(UpdateStats);
        }

        private void UpdateStats()
        {
            playerOneScoreLabel.Text = gameState.PlayerOne.Points.ToString();
            playerTwoScoreLabel.Text = gameState.PlayerTwo.Points.ToString();
        }

        private void Game_PlayerChanged()
        {
            RunOnUiThread(UpdateCurrentPlayer);
        }

        private void UpdateCurrentPlayer()
        {
            bool playerOneActive = ReferenceEquals(
                gameState.CurrentPlayer,
                gameState.PlayerOne);

            bool playerTwoActive = ReferenceEquals(
                gameState.CurrentPlayer,
                gameState.PlayerTwo);

            playerOneLabel.Font = playerOneActive ? activeFont : inactiveFont;
            playerTwoLabel.Font = playerTwoActive ? activeFont : inactiveFont;
        }

        private void Countdown_Finished()
        {
            RunOnUiThread(() => {
                timeIndicator.Visible = false;
            });
        }

        private void Countdown_TimerTicked(int secondsLeft)
        {
            RunOnUiThread(() => UpdateCountdown(secondsLeft));
        }

        private void Countdown_Start()
        {
            int remaining = countdown.Remaining;

            RunOnUiThread(() =>
            {
                if (remaining <= 0)
                {
                    timeIndicator.Visible = false;
                    return;
                }

                timeIndicator.AnimationSpeed = 0;

                timeIndicator.Visible = false;
                timeIndicator.Maximum = remaining;
                timeIndicator.Value = remaining;
                timeIndicator.Text = remaining.ToString();

                timeIndicator.Visible = true;
                timeIndicator.BringToFront();
            });
        }

        public void UpdateTile(uint ind, TileManager.TileStates state)
        {
            gameBoard.UpdateTile(ind, state);
        }

        public void Reset()
        {
            conclusionPanel.Visible = false;
            gameBoard.Reset();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var external = Screen.AllScreens.FirstOrDefault(s => !s.Primary);
            if(external == null)
            {
                return;
            }

            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.Manual;
            FormBorderStyle = FormBorderStyle.None;
            Bounds = external.Bounds;
        }

        private void UpdateCountdown(int seconds)
        {
            timeIndicator.AnimationSpeed = 1000;
            timeIndicator.Text = seconds.ToString();
            timeIndicator.Value = seconds - 1;
        }

        private void RunOnUiThread(Action action)
        {
            if(IsDisposed || Disposing || !IsHandleCreated)
            {
                return;
            }

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(action);
                }
                catch (InvalidOperationException)
                {

                }
            }
            else
            {
                action();
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (backgroundBitmap != null)
            {
                e.Graphics.DrawImageUnscaled(backgroundBitmap, 0, 0);
            }
            else
            {
                e.Graphics.Clear(Color.FromArgb(15, 20, 50));
            }
        }

        private void PublicDisplay_Resize(object sender, EventArgs e)
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            Bitmap newBitmap = CreateBackground(
                ClientSize.Width,
                ClientSize.Height);

            Bitmap oldBitmap = backgroundBitmap;
            backgroundBitmap = newBitmap;

            oldBitmap?.Dispose();

            Invalidate();
        }

        private Bitmap CreateBackground(int width, int height)
        {
            Bitmap bitmap = new Bitmap(
                width,
                height,
                PixelFormat.Format32bppArgb);

            BitmapData data = bitmap.LockBits(
                new Rectangle(0, 0, width, height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format32bppArgb);

            int stride = data.Stride;
            byte[] pixels = new byte[stride * height];

            // Předpočítání prostorových složek září
            float[] glowX = new float[width];
            float[] glowY = new float[height];

            for (int x = 0; x < width; x++)
            {
                float dx = (x / (float)width - 0.50f) / 0.42f;
                glowX[x] = (float)Math.Exp(-dx * dx * 2f);
            }

            for (int y = 0; y < height; y++)
            {
                float dy = (y / (float)height - 0.48f) / 0.75f;
                glowY[y] = (float)Math.Exp(-dy * dy * 2f);
            }

            for (int y = 0; y < height; y++)
            {
                float fy = y / (float)height;

                for (int x = 0; x < width; x++)
                {
                    float fx = x / (float)width;

                    // Základní barevný přechod
                    float r = 10 + 15 * fx;
                    float g = 15 + 3 * fx;
                    float b = 43 + 22 * fx;

                    // Hlavní fialová záře
                    float purple = glowX[x] * glowY[y];

                    r += 22 * purple;
                    g += 7 * purple;
                    b += 43 * purple;

                    // Modrá záře vpravo nahoře
                    float bx = (fx - 0.92f) / 0.38f;
                    float by = (fy - 0.12f) / 0.50f;
                    float blue = (float)Math.Exp(
                        -(bx * bx + by * by) * 2f);

                    r += 1 * blue;
                    g += 9 * blue;
                    b += 29 * blue;

                    // Velmi decentní oranžová záře vlevo dole
                    float ox = (fx - 0.05f) / 0.35f;
                    float oy = (fy - 0.90f) / 0.40f;
                    float orange = (float)Math.Exp(
                        -(ox * ox + oy * oy) * 2f);

                    r += 14 * orange;
                    g += 5 * orange;
                    b += 1 * orange;

                    // Jemný dithering
                    uint hash = (uint)(x * 374761393 + y * 668265263);
                    hash = (hash ^ (hash >> 13)) * 1274126177;
                    hash ^= hash >> 16;

                    float noise = ((hash & 255) / 255f - 0.5f) * 2f;

                    r += noise * 1.2f;
                    g += noise * 1.2f;
                    b += noise * 1.2f;

                    int index = y * stride + x * 4;

                    pixels[index] = (byte)Clamp(b, 0, 255);
                    pixels[index + 1] = (byte)Clamp(g, 0, 255);
                    pixels[index + 2] = (byte)Clamp(r, 0, 255);
                    pixels[index + 3] = 255;
                }
            }

            Marshal.Copy(pixels, 0, data.Scan0, pixels.Length);
            bitmap.UnlockBits(data);

            return bitmap;
        }

        private float Clamp(float value, int min, int max)
        {
            return ((value < min) ? min : (value > max) ? max : value);
        }
    }
}