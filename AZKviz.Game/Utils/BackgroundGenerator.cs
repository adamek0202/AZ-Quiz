using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace AZ_Kviz.Utils
{
    internal static class BackgroundGenerator
    {
        public static Bitmap CreateBackground(int width, int height)
        {
            Bitmap bitmap = new Bitmap(
                width,
                height,
                PixelFormat.Format32bppArgb);

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.TextRenderingHint = TextRenderingHint.AntiAlias;

                // Celé pozadí navrhujeme nad referenční plochou 1920x1080
                float scaleX = width / 1920f;
                float scaleY = height / 1080f;

                g.ScaleTransform(scaleX, scaleY);

                DrawBackgroundBase(g);
                DrawBackgroundMainGlow(g);
                DrawBackgroundLargeShapes(g);
                DrawBackgroundBands(g);
                DrawBackgroundAccentLines(g);
                DrawBackgroundCornerGlows(g);
                DrawBackgroundVignette(g);
            }

            return bitmap;
        }

        private static void DrawBackgroundBase(Graphics g)
        {
            Rectangle rect = new Rectangle(0, 0, 1920, 1080);

            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(10, 14, 34),
                Color.FromArgb(30, 22, 72),
                LinearGradientMode.Horizontal))
            {
                ColorBlend blend = new ColorBlend
                {
                    Positions = new[] { 0f, 0.45f, 1f },
                    Colors = new[]
                    {
                        Color.FromArgb(8, 12, 30),
                        Color.FromArgb(20, 18, 58),
                        Color.FromArgb(26, 22, 70)
                    }
                };

                brush.InterpolationColors = blend;
                g.FillRectangle(brush, rect);
            }
        }

        private static void DrawBackgroundMainGlow(Graphics g)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(420, 80, 1080, 860);

                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterPoint = new PointF(960, 470);
                    brush.CenterColor = Color.FromArgb(130, 78, 58, 170);
                    brush.SurroundColors = new[]
                    {
                Color.FromArgb(0, 78, 58, 170)
            };

                    g.FillPath(brush, path);
                }
            }

            // jemná druhá modřejší záře
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(560, 180, 800, 600);

                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterPoint = new PointF(960, 470);
                    brush.CenterColor = Color.FromArgb(55, 90, 120, 220);
                    brush.SurroundColors = new[]
                    {
                Color.FromArgb(0, 90, 120, 220)
            };

                    g.FillPath(brush, path);
                }
            }
        }

        private static void DrawBackgroundLargeShapes(Graphics g)
        {
            PointF[] leftLower =
            {
                new PointF(0, 760),
                new PointF(540, 430),
                new PointF(780, 430),
                new PointF(160, 980),
                new PointF(0, 980)
            };

            PointF[] rightUpper =
            {
                new PointF(1340, 0),
                new PointF(1920, 0),
                new PointF(1920, 330),
                new PointF(1560, 540),
                new PointF(1320, 320)
            };

            PointF[] rightMiddle =
            {
                new PointF(1490, 260),
                new PointF(1920, 110),
                new PointF(1920, 500),
                new PointF(1620, 640),
                new PointF(1390, 450)
            };

            PointF[] leftUpperSoft =
            {
                new PointF(0, 0),
                new PointF(420, 0),
                new PointF(630, 180),
                new PointF(280, 310),
                new PointF(0, 220)
            };

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(22, 120, 150, 230)))
            {
                g.FillPolygon(brush, leftLower);
            }

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(18, 70, 110, 220)))
            {
                g.FillPolygon(brush, rightUpper);
            }

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(14, 170, 120, 255)))
            {
                g.FillPolygon(brush, rightMiddle);
            }

            using (SolidBrush brush = new SolidBrush(Color.FromArgb(10, 120, 90, 200)))
            {
                g.FillPolygon(brush, leftUpperSoft);
            }
        }

        private static void DrawBackgroundBands(Graphics g)
        {
            using (SolidBrush topBrush = new SolidBrush(Color.FromArgb(28, 8, 12, 28)))
            {
                g.FillRectangle(topBrush, 0, 0, 1920, 110);
            }

            using (SolidBrush bottomBrush = new SolidBrush(Color.FromArgb(18, 6, 10, 24)))
            {
                g.FillRectangle(bottomBrush, 0, 930, 1920, 150);
            }

            // jemný středový horizontální pás
            using (SolidBrush midBrush = new SolidBrush(Color.FromArgb(10, 110, 130, 210)))
            {
                g.FillRectangle(midBrush, 0, 440, 1920, 180);
            }
        }

        private static void DrawBackgroundAccentLines(Graphics g)
        {
            using (Pen pen1 = new Pen(Color.FromArgb(40, 120, 170, 255), 2f))
            using (Pen pen2 = new Pen(Color.FromArgb(24, 100, 150, 240), 1f))
            {
                g.DrawLine(pen1, 0, 885, 720, 430);
                g.DrawLine(pen2, 0, 915, 820, 390);

                g.DrawLine(pen1, 1460, 0, 1920, 220);
                g.DrawLine(pen2, 1370, 0, 1920, 290);

                g.DrawLine(pen2, 420, 1080, 1080, 640);
                g.DrawLine(pen2, 1280, 700, 1920, 420);
            }
        }

        private static void DrawBackgroundCornerGlows(Graphics g)
        {
            // levý dolní oranžový nádech
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(-180, 760, 520, 420);

                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterPoint = new PointF(80, 970);
                    brush.CenterColor = Color.FromArgb(60, 255, 150, 30);
                    brush.SurroundColors = new[]
                    {
                Color.FromArgb(0, 255, 150, 30)
            };

                    g.FillPath(brush, path);
                }
            }

            // pravý horní modrý nádech
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(1540, -120, 470, 380);

                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterPoint = new PointF(1780, 70);
                    brush.CenterColor = Color.FromArgb(58, 70, 170, 255);
                    brush.SurroundColors = new[]
                    {
                Color.FromArgb(0, 70, 170, 255)
            };

                    g.FillPath(brush, path);
                }
            }
        }

        private static void DrawBackgroundVignette(Graphics g)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddRectangle(new Rectangle(0, 0, 1920, 1080));

                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterPoint = new PointF(960, 520);
                    brush.CenterColor = Color.FromArgb(0, 0, 0, 0);

                    brush.SurroundColors = new[]
                    {
                Color.FromArgb(70, 0, 0, 0),
                Color.FromArgb(70, 0, 0, 0),
                Color.FromArgb(70, 0, 0, 0),
                Color.FromArgb(70, 0, 0, 0)
            };

                    g.FillRectangle(brush, 0, 0, 1920, 1080);
                }
            }
        }
    }
}
