namespace AZ_Kviz
{
    partial class PublicDisplay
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PublicDisplay));
            this.playerOnePanel = new AZ_Kviz.Components.PlayerPanel();
            this.playerTwoPanel = new AZ_Kviz.Components.PlayerPanel();
            this.resultsPanel = new AZ_Kviz.Components.ResultsPanel();
            this.gameBoard = new AZ_Kviz.Components.GameBoard();
            this.timeIndicator = new AZ_Kviz.Components.CountdownIndicator();
            this.SuspendLayout();
            // 
            // playerOnePanel
            // 
            this.playerOnePanel.ActiveBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(75)))));
            this.playerOnePanel.InactiveBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.playerOnePanel.Location = new System.Drawing.Point(9, 9);
            this.playerOnePanel.Margin = new System.Windows.Forms.Padding(0);
            this.playerOnePanel.Name = "playerOnePanel";
            this.playerOnePanel.NameFont = new System.Drawing.Font("Tahoma", 45.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.playerOnePanel.PlayerColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(123)))), ((int)(((byte)(28)))));
            this.playerOnePanel.ScoreFont = new System.Drawing.Font("Tahoma", 65.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.playerOnePanel.Size = new System.Drawing.Size(470, 170);
            this.playerOnePanel.TabIndex = 8;
            this.playerOnePanel.TurnFont = new System.Drawing.Font("Tahoma", 17.25F, System.Drawing.FontStyle.Bold);
            // 
            // playerTwoPanel
            // 
            this.playerTwoPanel.ActiveBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(51)))), ((int)(((byte)(75)))));
            this.playerTwoPanel.InactiveBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(37)))), ((int)(((byte)(65)))));
            this.playerTwoPanel.Location = new System.Drawing.Point(1438, 9);
            this.playerTwoPanel.Margin = new System.Windows.Forms.Padding(0);
            this.playerTwoPanel.Mirrored = true;
            this.playerTwoPanel.Name = "playerTwoPanel";
            this.playerTwoPanel.NameFont = new System.Drawing.Font("Tahoma", 45.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.playerTwoPanel.PlayerColor = System.Drawing.Color.DeepSkyBlue;
            this.playerTwoPanel.ScoreFont = new System.Drawing.Font("Tahoma", 65.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.playerTwoPanel.Size = new System.Drawing.Size(470, 170);
            this.playerTwoPanel.TabIndex = 8;
            this.playerTwoPanel.TurnFont = new System.Drawing.Font("Tahoma", 17.25F, System.Drawing.FontStyle.Bold);
            // 
            // resultsPanel
            // 
            this.resultsPanel.BackColor = System.Drawing.Color.Transparent;
            this.resultsPanel.CaptionFont = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.resultsPanel.HeaderFont = new System.Drawing.Font("Tahoma", 16.5F, System.Drawing.FontStyle.Bold);
            this.resultsPanel.Location = new System.Drawing.Point(431, 296);
            this.resultsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.resultsPanel.Name = "resultsPanel";
            this.resultsPanel.Player1Color = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(123)))), ((int)(((byte)(28)))));
            this.resultsPanel.Player1Name = "Hráč 1";
            this.resultsPanel.Player2Color = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(130)))), ((int)(((byte)(189)))));
            this.resultsPanel.Player2Name = "Hráč 2";
            this.resultsPanel.PlayerFont = new System.Drawing.Font("Tahoma", 16.5F, System.Drawing.FontStyle.Bold);
            this.resultsPanel.ScoreFont = new System.Drawing.Font("Tahoma", 39F, System.Drawing.FontStyle.Bold);
            this.resultsPanel.Size = new System.Drawing.Size(1060, 492);
            this.resultsPanel.TabIndex = 7;
            this.resultsPanel.Visible = false;
            // 
            // gameBoard
            // 
            this.gameBoard.BackColor = System.Drawing.Color.Transparent;
            this.gameBoard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gameBoard.FitToTiles = false;
            this.gameBoard.Interactive = true;
            this.gameBoard.LabelFont = new System.Drawing.Font("Verdana Pro Semibold", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.gameBoard.Location = new System.Drawing.Point(0, 0);
            this.gameBoard.Name = "gameBoard";
            this.gameBoard.Size = new System.Drawing.Size(1920, 1080);
            this.gameBoard.TabIndex = 6;
            this.gameBoard.Text = "gameBoard1";
            this.gameBoard.UseVisualEffects = true;
            // 
            // timeIndicator
            // 
            this.timeIndicator.BackColor = System.Drawing.Color.Transparent;
            this.timeIndicator.Font = new System.Drawing.Font("Tahoma", 72F, System.Drawing.FontStyle.Bold);
            this.timeIndicator.ForeColor = System.Drawing.Color.White;
            this.timeIndicator.Location = new System.Drawing.Point(1494, 478);
            this.timeIndicator.Name = "timeIndicator";
            this.timeIndicator.ProgressColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(169)))), ((int)(((byte)(34)))));
            this.timeIndicator.Size = new System.Drawing.Size(400, 400);
            this.timeIndicator.TabIndex = 9;
            this.timeIndicator.Text = "countdownIndicator1";
            this.timeIndicator.TrackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(76)))), ((int)(((byte)(108)))));
            // 
            // PublicDisplay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1920, 1080);
            this.ControlBox = false;
            this.Controls.Add(this.timeIndicator);
            this.Controls.Add(this.playerOnePanel);
            this.Controls.Add(this.playerTwoPanel);
            this.Controls.Add(this.resultsPanel);
            this.Controls.Add(this.gameBoard);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PublicDisplay";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.Text = "AZ-Kvíz - Herní plán";
            this.Resize += new System.EventHandler(this.PublicDisplay_Resize);
            this.ResumeLayout(false);

        }

        #endregion
        private Components.GameBoard gameBoard;
        private Components.ResultsPanel resultsPanel;
        private Components.PlayerPanel playerTwoPanel;
        private Components.PlayerPanel playerOnePanel;
        private Components.CountdownIndicator timeIndicator;
    }
}