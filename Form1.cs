using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace shapes
{
    public partial class Form1 : Form
    {
        private List<Point> points = new List<Point>();

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.KeyPreview = true;

            this.MouseClick += new MouseEventHandler(this.Form1_MouseClick);
            this.KeyDown += new KeyEventHandler(this.Form1_KeyDown);

            UpdatePointCount();
        }

        // Цэгийн тоог харуулах
        private void UpdatePointCount()
        {
            this.Text = "Цэг зурах программ - Цэгийн тоо: " + points.Count;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void Form1_MouseClick(object? sender, MouseEventArgs e)
        {
            // Зүүн товч дарвал цэг нэмнэ
            if (e.Button == MouseButtons.Left)
            {
                points.Add(e.Location);
            }

            // Баруун товч дарвал сүүлийн цэгийг устгана
            else if (e.Button == MouseButtons.Right)
            {
                if (points.Count > 0)
                {
                    points.RemoveAt(points.Count - 1);
                }
            }

            UpdatePointCount();
            this.Invalidate();
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            // R товч дарвал бүх цэгийг цэвэрлэнэ
            if (e.KeyCode == Keys.R)
            {
                points.Clear();

                UpdatePointCount();
                this.Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen pen = new Pen(Color.Black, 2);
            Brush brush = Brushes.Red;

            int pointRadius = 4;

            // Цэгүүдийг шугамаар холбох
            if (points.Count > 1)
            {
                e.Graphics.DrawLines(pen, points.ToArray());
            }

            // Цэгүүдийг улаанаар зурах
            foreach (var pt in points)
            {
                e.Graphics.FillEllipse(
                    brush,
                    pt.X - pointRadius,
                    pt.Y - pointRadius,
                    pointRadius * 2,
                    pointRadius * 2
                );
            }

            pen.Dispose();
        }
    }
}