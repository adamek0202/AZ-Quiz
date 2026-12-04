using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AZ_Kviz.Components
{
    public partial class CountdownIndicator : Control
    {
        private int _maximum = 15;
        private int _value = 15;

        private int _animationSpeed = 1000;

        private float _displayValue = 15f;
        private float _animationFrom;
        private float _animationTo;

        private float _ringWidth = 12f;

        private Color _progressColor = Color.FromArgb(239, 169, 34);
        private Color _trackColor = Color.FromArgb(66, 76, 108);

        private readonly Timer animationTimer;
        private readonly Stopwatch animationClock;

        public CountdownIndicator()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            ForeColor = Color.White;

            Size = new Size(400, 400);

            Font = new Font("Tahoma", 72f, FontStyle.Bold);

            Text = "10";

            animationClock = new Stopwatch();

            animationTimer = new Timer
            {
                Interval = 16
            };
            animationTimer.Tick += AnimationTimer_Tick;
        }

        #region Progress properties

        [Category("Progress")]
        [DefaultValue(15)]
        public int Maximum
        {
            get => _maximum;
            set
            {
                _maximum = Math.Max(1, value);

                _value = Math.Min(_value, _maximum);

                StopAnimation();

                _displayValue = _value;

                Invalidate();
            }
        }

        [Category("Progress")]
        [DefaultValue(15)]
        public int Value
        {
            get => _value;
            set
            {
                int next = Math.Max(
                    0, Math.Min(value, Maximum));

                if (_value == next)
                    return;

                _value = next;

                StartAnimation(next);
            }
        }

        [Category("Progress")]
        [DefaultValue(1000)]
        public int AnimationSpeed
        {
            get => _animationSpeed;
            set
            {
                _animationSpeed = Math.Max(0, value);

                if (_animationSpeed == 0)
                {
                    StopAnimation();

                    _displayValue = _value;

                    Invalidate();
                }
            }
        }

        #endregion

        #region Appearance

        [Category("Appearance")]
        public Color ProgressColor
        {
            get => _progressColor;
            set
            {
                _progressColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color TrackColor
        {
            get => _trackColor;
            set
            {
                _trackColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(12f)]
        public float RingWidth
        {
            get => _ringWidth;
            set
            {
                _ringWidth = Math.Max(1f, value);
                Invalidate();
            }
        }

        #endregion

        #region Animation

        private void StartAnimation(float target)
        {
            if(AnimationSpeed <= 0 || !Visible || animationTimer == null)
            {
                StopAnimation();

                _displayValue = target;

                Invalidate();
                return;
            }

            _animationFrom = _displayValue;
            _animationTo = target;

            animationClock.Restart();
            animationTimer.Start();
        }

        private void StopAnimation()
        {
            animationTimer?.Stop();
            animationClock?.Stop();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            float t = Math.Min(1f, animationClock.ElapsedMilliseconds / (float)Math.Max(1, AnimationSpeed));

            _displayValue = _animationFrom + (_animationTo - _animationFrom) * t;

            if(t >= 1f)
            {
                _displayValue = _animationTo;

                StopAnimation();
            }

            Invalidate();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (!Visible)
            {
                StopAnimation();
                _displayValue = _value;
            }
        }

        #endregion

        #region Rendering

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (ClientSize.Width < 2 ||
               ClientSize.Height < 2)
            {
                return;
            }

            Graphics g = e.Graphics;
            GraphicsState state = g.Save();

            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                float diameter = Math.Min(ClientSize.Width, ClientSize.Height);
                float scale = diameter / 200f;

                float offsetX = (ClientSize.Width - diameter) / 2f;
                float offsetY = (ClientSize.Height - diameter) / 2f;

                g.TranslateTransform(offsetX, offsetY);
                g.ScaleTransform(scale, scale);

                DrawRing(g);
                DrawCountdownText(g);
            }
            finally
            {
                g.Restore(state);
            }
        }

        private void DrawRing(Graphics g)
        {
            float thickness = Math.Min(RingWidth, 90f);
            float inset = thickness / 2f + 2f;

            RectangleF bounds = new RectangleF(inset, inset, 200f - 2f * inset, 200f - 2f * inset);

            using(Pen pen = new Pen(TrackColor, thickness))
            {
                g.DrawEllipse(pen, bounds);
            }

            float ratio = Math.Max(0f, Math.Min(1f, _displayValue / Maximum));

            if(ratio <= 0f)
            {
                return;
            }

            using(Pen pen = new Pen(ProgressColor, thickness))
            {
                pen.StartCap = LineCap.Flat;
                pen.EndCap = LineCap.Flat;

                if(ratio >= 1f)
                {
                    g.DrawEllipse(pen, bounds);
                }
                else
                {
                    g.DrawArc(pen, bounds, -90f, ratio * 360f);
                }
            }
        }

        private void DrawCountdownText(Graphics g)
        {
            float fontSize = Font.Unit == GraphicsUnit.Pixel
                ? Font.Size
                : Font.SizeInPoints * 96f / 72f;

            using(Font renderFont = new Font(Font.FontFamily, fontSize, Font.Style, GraphicsUnit.Pixel))
            using(SolidBrush brush = new SolidBrush(ForeColor))
            using(StringFormat format = new StringFormat())
            {
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                format.FormatFlags = StringFormatFlags.NoWrap;

                g.DrawString(Text, renderFont, brush, new Rectangle(0, 0, 200, 200), format);
            }
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                animationTimer?.Stop();
                animationTimer?.Dispose();
                animationClock?.Stop();
            }

            base.Dispose(disposing);
        }
    }
}
