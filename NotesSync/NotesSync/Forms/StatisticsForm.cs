using NotesSync.Controllers;

namespace NotesSync.Forms
{
    /// <summary>
    /// Окно статистики: диаграмма распределения заметок по блокнотам.
    /// Перерисовывается при изменении данных (паттерн «Наблюдатель»).
    /// </summary>
    public class StatisticsForm : Form
    {
        private readonly NoteController _noteController;
        private readonly NotebookController _notebookController;
        private readonly Panel _chartPanel = new();

        public StatisticsForm(NoteController noteController, NotebookController notebookController)
        {
            _noteController = noteController;
            _notebookController = notebookController;
            BuildUi();
            _noteController.DataChanged += (s, e) => _chartPanel.Invalidate();
        }

        private void BuildUi()
        {
            Text = "Статистика";
            ClientSize = new Size(640, 460);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            var title = new Label
            {
                Text = "Распределение заметок по блокнотам",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 44,
                TextAlign = ContentAlignment.MiddleCenter
            };

            _chartPanel.Dock = DockStyle.Fill;
            _chartPanel.Paint += OnPaint;

            Controls.Add(_chartPanel);
            Controls.Add(title);
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            _notebookController.RecalculateCounts(_noteController.Notes);
            var data = _notebookController.Notebooks
                .Select(nb => (nb.Name, Count: nb.NoteCount))
                .Where(x => true)
                .ToList();

            if (!data.Any()) return;
            int max = Math.Max(1, data.Max(d => d.Count));

            var colors = new[]
            {
                Color.FromArgb(0, 120, 215), Color.FromArgb(16, 137, 62),
                Color.FromArgb(202, 80, 16), Color.FromArgb(178, 24, 137),
                Color.FromArgb(120, 120, 120)
            };

            int left = 160, top = 30, barH = 34, gap = 18, width = _chartPanel.Width - left - 80;
            using var font = new Font("Segoe UI", 10);
            using var labelFont = new Font("Segoe UI", 10, FontStyle.Bold);

            for (int i = 0; i < data.Count; i++)
            {
                int y = top + i * (barH + gap);
                int barW = (int)((double)data[i].Count / max * width);
                var color = colors[i % colors.Length];

                g.DrawString(data[i].Name, font, Brushes.Black, 10, y + 8);
                using var brush = new SolidBrush(color);
                g.FillRectangle(brush, left, y, Math.Max(barW, 2), barH);
                g.DrawString(data[i].Count.ToString(), labelFont, Brushes.Black, left + Math.Max(barW, 2) + 8, y + 8);
            }

            int total = _noteController.Notes.Count;
            int active = _noteController.Notes.Count(n => !n.IsArchived);
            g.DrawString($"Всего заметок: {total}   |   активных: {active}   |   блокнотов: {data.Count}",
                font, Brushes.DimGray, 10, _chartPanel.Height - 36);
        }
    }
}
