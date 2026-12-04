using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace AZ_Kviz.Components
{
    internal class ResultsPanel : Panel
    {
        private const float DesignWidth = 530f;
        private const float DesignHeight = 240f;

        private static readonly Color PanelColor = Color.FromArgb(16, 57, 106);
        private static readonly Color HeaderColor = Color.FromArgb(9, 38, 75);
        private static readonly Color TileColor = Color.FromArgb(24, 72, 121);
        private static readonly Color CorrectColor = Color.FromArgb(56, 182, 107);
        private static readonly Color WrongColor = Color.FromArgb(214, 76, 76);
        private static readonly Color CorrectTextColor = Color.FromArgb(179, 237, 198);
        private static readonly Color WrongTextColor = Color.FromArgb(255, 181, 181);

        private string _player1Name = "Hráč 1";
        private string _player2Name = "Hráč 2";

        private Color _player1Color = Color.FromArgb(215, 123, 28);
        private Color _player2Color = Color.FromArgb(22, 130, 189);

        private const float ReferenceDpi = 96f;

        private Font _headerFont =
            new Font("Tahoma", 16.5f, FontStyle.Bold, GraphicsUnit.Point);

        private Font _playerFont =
            new Font("Tahoma", 16.5f, FontStyle.Bold, GraphicsUnit.Point);

        private Font _captionFont =
            new Font("Tahoma", 11.25f, FontStyle.Regular, GraphicsUnit.Point);

        private Font _scoreFont =
            new Font("Tahoma", 39f, FontStyle.Bold, GraphicsUnit.Point);

        private int _player1Correct;
        private int _player1Wrong;
        private int _player2Correct;
        private int _player2Wrong;

        public ResultsPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true
            );

            DoubleBuffered = true;

            BackColor = PanelColor;
            BorderStyle = BorderStyle.None;
            Padding = new Padding(0);
            Margin = new Padding(0);

            Size = new Size(1060, 460);
        }

        [Category("Results")]
        public string Player1Name
        {
            get => _player1Name;
            set { _player1Name = value; Invalidate(); }
        }

        [Category("Results")]
        public string Player2Name
        {
            get => _player2Name;
            set { _player2Name = value; Invalidate(); }
        }

        [Category("Results")]
        public Color Player1Color
        {
            get => _player1Color;
            set { _player1Color = value; Invalidate(); }
        }

        [Category("Results")]
        public Color Player2Color
        {
            get => _player2Color;
            set { _player2Color = value; Invalidate(); }
        }

        [Category("Results")]
        [DefaultValue(0)]
        public int Player1Correct
        {
            get => _player1Correct;
            set { _player1Correct = value; Invalidate(); }
        }

        [Category("Results")]
        [DefaultValue(0)]
        public int Player1Wrong
        {
            get => _player1Wrong;
            set { _player1Wrong = value; Invalidate(); }
        }

        [Category("Results")]
        [DefaultValue(0)]
        public int Player2Correct
        {
            get => _player2Correct;
            set { _player2Correct = value; Invalidate(); }
        }

        [Category("Results")]
        [DefaultValue(0)]
        public int Player2Wrong
        {
            get => _player2Wrong;
            set { _player2Wrong = value; Invalidate(); }
        }

        [Category("Typography")]
        [DisplayName("Header Font")]
        [Description("Písmo hlavního nadpisu výsledkového panelu.")]
        public Font HeaderFont
        {
            get => _headerFont;
            set
            {
                _headerFont = value ?? throw new ArgumentNullException(nameof(value));
                Invalidate();
            }
        }

        [Category("Typography")]
        [DisplayName("Player Font")]
        [Description("Písmo jmen soutěžících.")]
        public Font PlayerFont
        {
            get => _playerFont;
            set
            {
                _playerFont = value ?? throw new ArgumentNullException(nameof(value));
                Invalidate();
            }
        }

        [Category("Typography")]
        [DisplayName("Caption Font")]
        [Description("Písmo popisků správných a špatných odpovědí.")]
        public Font CaptionFont
        {
            get => _captionFont;
            set
            {
                _captionFont = value ?? throw new ArgumentNullException(nameof(value));
                Invalidate();
            }
        }

        [Category("Typography")]
        [DisplayName("Score Font")]
        [Description("Písmo číselných hodnot výsledků.")]
        public Font ScoreFont
        {
            get => _scoreFont;
            set
            {
                _scoreFont = value ?? throw new ArgumentNullException(nameof(value));
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
                return;

            Graphics g = e.Graphics;
            GraphicsState state = g.Save();

            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                // Vyplnění celé plochy bez ohledu na transformaci
                g.Clear(PanelColor);

                float scaleX = ClientSize.Width / DesignWidth;
                float scaleY = ClientSize.Height / DesignHeight;

                g.ScaleTransform(scaleX, scaleY);

                DrawHeader(g);

                DrawPlayer(
                    g,
                    15,
                    Player1Name,
                    Player1Color,
                    Player1Correct,
                    Player1Wrong
                );

                DrawPlayer(
                    g,
                    273,
                    Player2Name,
                    Player2Color,
                    Player2Correct,
                    Player2Wrong
                );
            }
            finally
            {
                g.Restore(state);
            }
        }

        private void DrawBackground(Graphics g)
        {
            using (GraphicsPath path = CreateRoundedRectangle(new RectangleF(5, 5, 530, 230), 3))
            using (SolidBrush brush = new SolidBrush(PanelColor))
            {
                g.FillPath(brush, path);
            }
        }

        private void DrawHeader(Graphics g)
        {
            FillRectangle(g, HeaderColor, 0, 0, 530, 44);

            DrawText(
                g,
                "VÝSLEDKY",
                new RectangleF(0, 0, 530, 44),
                HeaderFont,
                Color.White
            );
        }

        private void DrawPlayer(
            Graphics g,
            float x,
            string name,
            Color playerColor,
            int correct,
            int wrong)
        {
            FillRectangle(g, playerColor, x, 57, 242, 40);

            DrawText(
                g,
                name,
                new RectangleF(x + 5, 57, 232, 40),
                PlayerFont,
                Color.White
            );

            DrawResultTile(
                g, x, "Správně", correct,
                CorrectColor, CorrectTextColor
            );

            DrawResultTile(
                g, x + 125, "Špatně", wrong,
                WrongColor, WrongTextColor
            );
        }

        private void DrawResultTile(
            Graphics g,
            float x,
            string caption,
            int value,
            Color accentColor,
            Color textColor)
        {
            FillRectangle(g, TileColor, x, 105, 117, 110);

            DrawText(
                g,
                caption,
                new RectangleF(x, 112, 117, 29),
                CaptionFont,
                textColor
            );

            DrawText(
                g,
                value.ToString(),
                new RectangleF(x, 136, 117, 70),
                ScoreFont,
                Color.White
            );

            FillRectangle(g, accentColor, x, 211, 117, 4);
        }

        private static void DrawText(
            Graphics g,
            string text,
            RectangleF bounds,
            Font font,
            Color color)
        {
            using (Font normalizedFont = NormalizeFont(font))
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                format.FormatFlags = StringFormatFlags.NoWrap;

                g.DrawString(
                    text ?? string.Empty,
                    normalizedFont,
                    brush,
                    bounds,
                    format
                );
            }
        }

        private static Font NormalizeFont(Font font)
        {
            float size;

            switch (font.Unit)
            {
                case GraphicsUnit.Pixel:
                    size = font.Size;
                    break;

                case GraphicsUnit.Point:
                    size = font.Size * ReferenceDpi / 72f;
                    break;

                case GraphicsUnit.Inch:
                    size = font.Size * ReferenceDpi;
                    break;

                case GraphicsUnit.Millimeter:
                    size = font.Size * ReferenceDpi / 25.4f;
                    break;

                case GraphicsUnit.Document:
                    size = font.Size * ReferenceDpi / 300f;
                    break;

                default:
                    throw new NotSupportedException(
                        $"Unsupported font unit: {font.Unit}");
            }

            return new Font(
                font.FontFamily,
                size,
                font.Style,
                GraphicsUnit.Pixel,
                font.GdiCharSet,
                font.GdiVerticalFont
            );
        }

        private static void FillRectangle(Graphics g, Color color, float x, float y, float width, float height)
        {
            using (SolidBrush brush = new SolidBrush(color))
            {
                g.FillRectangle(brush, x, y, width, height);
            }
        }

        private static GraphicsPath CreateRoundedRectangle(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();

            float d = radius * 2;

            path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);

            path.CloseFigure();

            return path;
        }

        public void UpdateResults(int player1Correct, int player1Wrong, int player2Correct, int player2Wrong)
        {
            _player1Correct = player1Correct;
            _player1Wrong = player1Wrong;
            _player2Correct = player2Correct;
            _player2Wrong = player2Wrong;

            Invalidate();
        }

        private void ResetResults()
        {
            UpdateResults(0, 0, 0, 0);
        }
    }
}
