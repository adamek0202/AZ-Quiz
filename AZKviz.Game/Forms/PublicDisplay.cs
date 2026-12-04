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

            playerOnePanel.PlayerName = gameState.PlayerOne.Name;
            playerTwoPanel.PlayerName = gameState.PlayerTwo.Name;

            playerOnePanel.PlayerColor = gameState.PlayerOne.Color;
            playerTwoPanel.PlayerColor = gameState.PlayerTwo.Color;

            // Inicializace výchozího stavu
            Game_PlayerChanged();
            Game_StatsChanged();
        }

        public void Conclude()
        {
            if (resultsPanel.Visible) return;
            
            // Statistiky na konci hry taháme přímo z instancí hráčů
            resultsPanel.Player1Correct = gameState.PlayerOne.Correct;
            resultsPanel.Player1Wrong = gameState.PlayerOne.Incorrect;

            resultsPanel.Player2Correct = gameState.PlayerTwo.Correct;
            resultsPanel.Player2Wrong = gameState.PlayerTwo.Incorrect;

            resultsPanel.Player1Color = gameState.PlayerOne.Color;
            resultsPanel.Player2Color = gameState.PlayerTwo.Color;
            
            resultsPanel.Visible = true;
        }

        public void HighlightField(uint fieldId) => gameBoard.HighlightField(fieldId);

        public void ClearHighlight() => gameBoard.ClearHighlight();


        private void Game_StatsChanged()
        {
            RunOnUiThread(UpdateStats);
        }

        private void UpdateStats()
        {
            playerOnePanel.Score = gameState.PlayerOne.Points;
            playerTwoPanel.Score = gameState.PlayerTwo.Points;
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
            resultsPanel.Visible = false;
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

            Bitmap newBitmap = Utils.BackgroundGenerator.CreateBackground(
                ClientSize.Width,
                ClientSize.Height);

            Bitmap oldBitmap = backgroundBitmap;
            backgroundBitmap = newBitmap;

            oldBitmap?.Dispose();

            Invalidate();
        }
    }
}