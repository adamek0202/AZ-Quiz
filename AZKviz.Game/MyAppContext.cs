using AZ_Kviz.Forms;
using AZ_Kviz.Utils;
using Serilog;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AZ_Kviz
{
    internal class MyAppContext : ApplicationContext
    {
        private readonly DatabaseFunctions database;
        private readonly AppServices services;

        private uint _selectedSetId;

        private string _playerOneName;
        private string _playerTwoName;

        private Color _playerOneColor;
        private Color _playerTwoColor;

        public MyAppContext(
            DatabaseFunctions database,
            AppServices services)
        {
            this.database = database
                ?? throw new ArgumentNullException(nameof(database));

            this.services = services
                ?? throw new ArgumentNullException(nameof(services));

            ShowQuestionSetSelect();
        }

        private void ShowQuestionSetSelect()
        {
            var form = new QuestionSetSelectForm(database, services);

            form.FormClosed += (s, e) =>
            {
                if (form.DialogResult == DialogResult.OK)
                {
                    _selectedSetId = form.SelectedSetId;

                    ShowPlayersSetup();
                }
                else
                {
                    ExitThread();
                }
            };

            form.Show();
        }

        private void ShowPlayersSetup()
        {
            var form = new PlayersSetupForm(services);

            form.FormClosed += (s, e) =>
            {
                if (form.DialogResult == DialogResult.OK)
                {
                    _playerOneName = form.PlayerOneName;
                    _playerTwoName = form.PlayerTwoName;

                    _playerOneColor = form.PlayerOneColor;
                    _playerTwoColor = form.PlayerTwoColor;

                    StartGame();
                }
                else
                {
                    ShowQuestionSetSelect();
                }
            };

            form.Show();
        }

        private void StartGame()
        {
            Countdown countdown = null;
            MainForm mainGameForm;

            try
            {
                var gameState = new GameState(
                    _playerOneName,
                    _playerOneColor,
                    _playerTwoName,
                    _playerTwoColor);

                countdown = new Countdown(
                    services.Config.Gameplay.Timeouts.AnswerTimeoutSeconds);

                database.ResetQuestionUsage(_selectedSetId);

                mainGameForm = new MainForm(
                    _selectedSetId,
                    gameState,
                    countdown,
                    database,
                    services);
            }
            catch (Exception ex)
            {
                countdown?.Dispose();

                Log.Error(ex, "Chyba při inicializaci hry.");

                MsgBoxes.ErrorBox(
                    "Během přípravy hry došlo k chybě");

                ShowQuestionSetSelect();
                return;
            }

            mainGameForm.FormClosed += (s, e) =>
            {
                Log.Information(
                    "Hra byla ukončena. Důvod: {CloseReason}",
                    e.CloseReason);

                if (e.CloseReason == CloseReason.UserClosing)
                {
                    ShowQuestionSetSelect();
                }
                else
                {
                    ExitThread();
                }
            };

            mainGameForm.Show();
        }
    }
}