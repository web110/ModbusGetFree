using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RTUDesk
{
    // Deform the symbol in horizontal strips, keeping the rounded tile stationary.
    sealed class AboutIcon : PictureBox
    {
        readonly Timer animation = new Timer { Interval = 16 };
        float x, y, targetX, targetY, shift, targetShift;
        bool inside;

        public AboutIcon()
        {
            DoubleBuffered = true;
            animation.Tick += Advance;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!inside)
            {
                x = e.X;
                y = e.Y;
                targetShift = e.X < Width / 2 ? 1 : -1;
            }
            else if (Math.Abs(e.X - targetX) >= 1)
                targetShift = Math.Sign(e.X - targetX);

            inside = true;
            targetX = e.X;
            targetY = e.Y;
            animation.Start();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            inside = false;
            targetShift = 0;
            animation.Start();
        }

        void Advance(object sender, EventArgs e)
        {
            x += (targetX - x) * .32f;
            y += (targetY - y) * .32f;
            shift += (targetShift - shift) * (inside ? .3f : .2f);
            if (Math.Abs(targetX - x) < .3f && Math.Abs(targetY - y) < .3f &&
                Math.Abs(targetShift - shift) < .01f)
            {
                x = targetX;
                y = targetY;
                shift = targetShift;
                animation.Stop();
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Image == null || shift == 0) return;

            int size = Math.Min(Width, Height);
            int left = (Width - size) / 2, top = (Height - size) / 2;
            int margin = size / 12;
            int pivot = Math.Max(size / 4, Math.Min(size * 3 / 4, (int)x - left));
            var state = e.Graphics.Save();
            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;
            for (int row = 2; row < 14; row++)
            {
                float distance = ((row + .5f) / 16 - (y - top) / size) * 5;
                float weight = Math.Max(0, 1 - distance * distance);
                int delta = (int)Math.Round(shift * size * .135f * weight * weight);
                if (delta == 0) continue;

                int start = row * size / 16;
                int height = (row + 1) * size / 16 - start;
                int split = pivot + delta;
                // Expand on the trailing side and compress on the leading side.
                DrawStrip(e.Graphics, left, top + start, height, size, row, margin, pivot, margin, split);
                DrawStrip(e.Graphics, left, top + start, height, size, row, pivot, size - margin, split, size - margin);
            }
            e.Graphics.Restore(state);
        }

        void DrawStrip(Graphics g, int left, int top, int height, int size, int row,
                       int from, int to, int destFrom, int destTo)
        {
            float scale = Image.Width / (float)size;
            g.DrawImage(Image, new Rectangle(left + destFrom, top, destTo - destFrom, height),
                from * scale, row * Image.Height / 16f, (to - from) * scale, Image.Height / 16f, GraphicsUnit.Pixel);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) animation.Dispose();
            base.Dispose(disposing);
        }
    }
}
