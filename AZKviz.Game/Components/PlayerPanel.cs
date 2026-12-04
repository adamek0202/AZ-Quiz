using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AZ_Kviz.Components
{
    internal class PlayerPanel : Panel
    {
        private const float DesignWidth = 470f;
        private const float DesignHeight = 170f;
        private const float ReferenceDpi = 96f;

        private string _playerName = "Hráč";
        private int _score;
        private bool _isActive;
        private bool _mirrored;

        private Color _playerColor =
           Color.FromArgb(239, 169, 34);

        private Color _activeBackColor =
            Color.FromArgb(48, 51, 75);

        private Color _inactiveBackColor =
            Color.FromArgb(32, 37, 65);

        private Color _scoreColor = Color.White;

        private string _turnText = "NA TAHU";

        private Font _nameFont =
            new Font("Tahoma", 42f, FontStyle.Bold);

        private Font _scoreFont =
            new Font("Tahoma", 60f, FontStyle.Bold);

        private Font _turnFont =
            new Font("Tahoma", 17.25f, FontStyle.Bold);

        private Font _renderNameFont;
        private Font _renderScoreFont;
        private Font _renderTurnFont;

        public PlayerPanel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            DoubleBuffered = true;

            BorderStyle = BorderStyle.None;
            Padding = Padding.Empty;
            Margin = Padding.Empty;

            Size = new Size(470, 170);

            _renderNameFont = NormalizeFont(_nameFont);
            _renderScoreFont = NormalizeFont(_scoreFont);
            _renderTurnFont = NormalizeFont(_turnFont);
        }

        #region Player properties

        [Category("Player")]
        [DefaultValue("Hráč")]
        public string PlayerName
        {
            get => _playerName;
            set
            {
                _playerName = value ?? string.Empty;
                Invalidate();
            }
        }

        [Category("Player")]
        [DefaultValue(0)]
        public int Score
        {
            get => _score;
            set
            {
                _score = value;
                Invalidate();
            }
        }

        [Category("Player")]
        [DefaultValue(false)]
        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive == value)
                    return;

                _isActive = value;
                Invalidate();
            }
        }

        [Category("Player")]
        public Color PlayerColor
        {
            get => _playerColor;
            set
            {
                _playerColor = value;
                Invalidate();
            }
        }

        #endregion

        #region Appearance properties

        [Category("Appearance")]
        [DefaultValue(false)]
        public bool Mirrored
        {
            get => _mirrored;
            set
            {
                _mirrored = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color ActiveBackColor
        {
            get => _activeBackColor;
            set
            {
                _activeBackColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color InactiveBackColor
        {
            get => _inactiveBackColor;
            set
            {
                _inactiveBackColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(typeof(Color), "White")]
        public Color ScoreColor
        {
            get => _scoreColor;
            set
            {
                _scoreColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue("NA TAHU")]
        public string TurnText
        {
            get => _turnText;
            set
            {
                _turnText = value ?? string.Empty;
                Invalidate();
            }
        }

        #endregion

        #region Typography

        [Category("Typography")]
        public Font NameFont
        {
            get => _nameFont;
            set => SetFont(
                ref _nameFont,
                ref _renderNameFont,
                value);
        }

        [Category("Typography")]
        public Font ScoreFont
        {
            get => _scoreFont;
            set => SetFont(
                ref _scoreFont,
                ref _renderScoreFont,
                value);
        }

        [Category("Typography")]
        public Font TurnFont
        {
            get => _turnFont;
            set => SetFont(
                ref _turnFont,
                ref _renderTurnFont,
                value);
        }

        #endregion

        #region Rendering

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(IsActive ? ActiveBackColor : InactiveBackColor);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if(ClientSize.Width <= 0 ||
                ClientSize.Height <= 0)
            {
                return;
            }

            Graphics g = e.Graphics;
            GraphicsState state = g.Save();

            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                float scaleX = ClientSize.Width / DesignWidth;
                float scaleY = ClientSize.Height / DesignHeight;

                g.ScaleTransform(scaleX, scaleY);

                DrawAccent(g);
                DrawPlayerName(g);
                DrawScore(g);

                if (IsActive)
                {
                    DrawTurnIndicator(g);
                }
            }
            finally
            {
                g.Restore(state);
            }
        }

        private void DrawAccent(Graphics g)
        {
            const float accentWidth = 10f;

            float x = Mirrored ? DesignWidth - accentWidth : 0f;

            using(SolidBrush brush = new SolidBrush(PlayerColor))
            {
                g.FillRectangle(brush, x, 0, accentWidth, DesignHeight);
            }
        }

        private void DrawPlayerName(Graphics g)
        {
            RectangleF bounds = new RectangleF(30, 8, 410, 88);

            DrawText(
                g,
                PlayerName,
                _renderNameFont,
                PlayerColor,
                bounds,
                Mirrored
                    ? StringAlignment.Far
                    : StringAlignment.Near);
        }

        private void DrawScore(Graphics g)
        {
            RectangleF bounds = Mirrored
                ? new RectangleF(30, 88, 160, 76)
                : new RectangleF(280, 88, 160, 76);

            DrawText(
                g,
                Score.ToString(),
                _renderScoreFont,
                ScoreColor,
                bounds,
                Mirrored
                    ? StringAlignment.Near
                    : StringAlignment.Far);
        }

        private void DrawTurnIndicator(Graphics g)
        {
            RectangleF bounds = Mirrored
                ? new RectangleF(190, 110, 250, 48)
                : new RectangleF(30, 110, 250, 48);

            DrawText(
                g,
                TurnText,
                _renderTurnFont,
                PlayerColor,
                bounds,
                Mirrored
                    ? StringAlignment.Far
                    : StringAlignment.Near);
        }

        private static void DrawText(Graphics g, string text, Font font, Color color, RectangleF bounds, StringAlignment alignment)
        {
            if(font == null || string.IsNullOrEmpty(text))
            {
                return;
            }

            using(StringFormat format = new StringFormat(StringFormat.GenericTypographic))
            using(SolidBrush brush = new SolidBrush(color))
            {
                format.Alignment = alignment;
                format.LineAlignment = StringAlignment.Center;
                format.FormatFlags = StringFormatFlags.NoWrap;
                format.Trimming = StringTrimming.EllipsisCharacter;

                using(Font fittedFont = FitFont(g, text, font, bounds, format))
                {
                    g.DrawString(text, fittedFont, brush, bounds, format);
                }
            }
        }

        #endregion

        #region Font management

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
                        "Unsupported font unit.");
            }

            return new Font(font.FontFamily, size, font.Style, GraphicsUnit.Pixel, font.GdiCharSet, font.GdiVerticalFont);
        }

        private void SetFont(ref Font propertyFont, ref Font renderFont, Font value)
        {
            if(value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (value.Equals(propertyFont))
            {
                return;
            }

            Font newPropertyFont = (Font)value.Clone();
            Font newRenderFont;

            try
            {
                newRenderFont = NormalizeFont(newPropertyFont);
            }
            catch
            {
                newPropertyFont.Dispose();
                throw;
            }

            propertyFont?.Dispose();
            renderFont?.Dispose();

            propertyFont = newPropertyFont;
            renderFont = newRenderFont;

            Invalidate();
        }

        private static Font FitFont(Graphics g, string text, Font font, RectangleF bounds, StringFormat format)
        {
            SizeF measured = g.MeasureString(text, font, PointF.Empty, format);

            float scale = Math.Min(
                bounds.Width / Math.Max(1f, measured.Width),
                bounds.Height / Math.Max(1f, measured.Height));

            scale = Math.Min(1f, scale);

            return new Font(
                font.FontFamily,
                Math.Max(1f, font.Size * scale),
                font.Style,
                GraphicsUnit.Pixel,
                font.GdiCharSet,
                font.GdiVerticalFont);
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _nameFont?.Dispose();
                _scoreFont?.Dispose();
                _turnFont?.Dispose();

                _renderNameFont?.Dispose();
                _renderScoreFont?.Dispose();
                _renderTurnFont?.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
