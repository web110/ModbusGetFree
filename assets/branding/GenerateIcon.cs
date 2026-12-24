using System;using System.IO;using System.Drawing;using System.Drawing.Drawing2D;using System.Drawing.Imaging;using System.Collections.Generic;
class GenerateRtuDeskIcon
{
 static GraphicsPath Rounded(float x, float y, float side, float radius)
 {
  var path = new GraphicsPath();
  float d = radius * 2, offset = side - d;
  path.AddArc(x, y, d, d, 180, 90);
  path.AddArc(x + offset, y, d, d, 270, 90);
  path.AddArc(x + offset, y + offset, d, d, 0, 90);
  path.AddArc(x, y + offset, d, d, 90, 90);
  path.CloseFigure();
  return path;
 }

 static Bitmap Draw(int n)
 {
  var bitmap = new Bitmap(n, n);
  using (var g = Graphics.FromImage(bitmap))
  using (var tile = Rounded(0, 0, n, n * .24f))
  using (var background = new LinearGradientBrush(new Rectangle(0, 0, n, n),
      Color.FromArgb(14, 38, 98), Color.FromArgb(2, 14, 48), 90f))
  using (var mint = new SolidBrush(Color.FromArgb(82, 249, 172)))
  using (var cyan = new SolidBrush(Color.FromArgb(0, 235, 247)))
  {
   g.SmoothingMode = SmoothingMode.AntiAlias;
   g.PixelOffsetMode = PixelOffsetMode.Half;
   g.FillPath(background, tile);

   // Align stroke edges to pixels. Keep two separate peaks even at 16 px.
   float mid = n / 2f;
   float width = n == 16 ? 1.5f : Math.Max(2, (float)Math.Round(n * .044));
   float outer = n <= 24 ? n / 4f : (float)Math.Round(n * .25) + width / 2;
   float inner = n == 16 ? 6.5f : n <= 24 ? mid - 2 : mid - Math.Max(1, (float)Math.Round(n * .066)) - width / 2;
   float top = n <= 24 ? n / 4f - 1 : (float)Math.Round(n * .18) + width / 2;
   float valley = (float)Math.Round(n * .38);
   float end = n <= 24 ? mid - 1 : (float)Math.Round(n * .45) - width / 2;
   float dot = Math.Max(1.25f, n * .048f);
   float left = n * .16f;
   float bus = Math.Max(1.5f, (float)Math.Round(n * .027));
   float y = (float)Math.Round(n * .56);
   float span = (float)Math.Round(n * .25);
   float node = n == 16 ? 2.5f : Math.Max(3, (float)Math.Round(n * .14));
   float row = (float)Math.Round(n * .67);
   g.FillRectangle(cyan, mid - span, y, 2 * span, bus);
   for (int i = -1; i <= 1; i++)
   {
    float x = mid + i * span;
    float start = i == 0 ? valley : y;
    g.FillRectangle(cyan, x - bus / 2, start, bus, row - start + 1);
    using (var square = Rounded(x - node / 2, row, node, node * .24f))
     g.FillPath(cyan, square);
   }
   using (var pen = new Pen(mint, width))
    g.DrawLines(pen, new PointF[] {
     new PointF(left,end), new PointF(outer,end), new PointF(outer,top),
     new PointF(inner,top), new PointF(inner,valley), new PointF(n-inner,valley),
     new PointF(n-inner,top), new PointF(n-outer,top), new PointF(n-outer,end),
     new PointF(n-left,end) });
   foreach (float x in new float[] {left, n-left})
    g.FillEllipse(mint, x-dot, end-dot, dot*2, dot*2);
  }
  return bitmap;
 }
 static void Main(string[] args)
 {
  Directory.CreateDirectory(args[0]);var images=new List<byte[]>();int[] sizes={16,20,24,28,32,40,48,64,96,128,256};
  foreach(int n in sizes)using(var b=Draw(n))using(var ms=new MemoryStream())
  {b.Save(ms,ImageFormat.Png);images.Add(ms.ToArray());if(n==256)b.Save(Path.Combine(args[0],"app.png"),ImageFormat.Png);}
  using(var w=new BinaryWriter(File.Create(Path.Combine(args[0],"app.ico"))))
  {
   w.Write((ushort)0);w.Write((ushort)1);w.Write((ushort)sizes.Length);int offset=6+16*sizes.Length;
   for(int k=0;k<sizes.Length;k++)
   {w.Write((byte)(sizes[k]==256?0:sizes[k]));w.Write((byte)(sizes[k]==256?0:sizes[k]));w.Write((byte)0);w.Write((byte)0);w.Write((ushort)1);w.Write((ushort)32);w.Write(images[k].Length);w.Write(offset);offset+=images[k].Length;}
   foreach(var bytes in images)w.Write(bytes);
  }
 }
}
