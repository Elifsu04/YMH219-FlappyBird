namespace FlappyBird;

/// <summary>Ana pencere: Timer ile oyun döngüsü, klavye olayları ve çizim.</summary>
public class MainForm : Form
{
    private const int GameWidth = 480;
    private const int GameHeight = 640;

    private readonly Game _game;
    private readonly System.Windows.Forms.Timer _timer;
    private readonly Button _btnNew;

    public MainForm()
    {
        Text = "YMH219 - Flappy Bird";
        ClientSize = new Size(GameWidth, GameHeight);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;   // titreme olmasın
        KeyPreview = true;       // butona odak olsa bile tuşları form yakalasın

        _game = new Game(GameWidth, GameHeight);

        _btnNew = new Button
        {
            Text = "Yeni Oyun (R)",
            Location = new Point(10, 10),
            Size = new Size(110, 30),
            TabStop = false      // Boşluk tuşu butonu tetiklemesin
        };
        _btnNew.Click += (_, _) => RestartGame();
        Controls.Add(_btnNew);

        _timer = new System.Windows.Forms.Timer { Interval = 16 }; // ~60 FPS
        _timer.Tick += GameTick;
        _timer.Start();
    }

    private void GameTick(object? sender, EventArgs e)
    {
        _game.Update();
        Invalidate();
    }

    private void RestartGame()
    {
        _game.Reset();
        Focus();                 // butona tıklandıktan sonra odağı forma ver
        Invalidate();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
        {
            if (_game.State == GameState.GameOver)
                RestartGame();
            else
                _game.Flap();
            e.Handled = true;
        }
        else if (e.KeyCode == Keys.R)
        {
            RestartGame();
            e.Handled = true;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        // Gökyüzü
        g.Clear(Color.SkyBlue);

        // Borular
        foreach (var pipe in _game.Pipes)
            pipe.Draw(g);

        // Zemin
        var ground = new Rectangle(0, _game.GroundTop, GameWidth, _game.GroundHeight);
        g.FillRectangle(Brushes.SandyBrown, ground);
        g.FillRectangle(Brushes.OliveDrab, 0, _game.GroundTop, GameWidth, 12);

        // Kuş
        _game.Bird.Draw(g);

        DrawHud(g);
        DrawStateMessage(g);
    }

    private void DrawHud(Graphics g)
    {
        using var big = new Font("Segoe UI", 28, FontStyle.Bold);
        using var small = new Font("Segoe UI", 11, FontStyle.Bold);

        DrawCenteredText(g, _game.Score.ToString(), big, new Rectangle(0, 45, GameWidth, 60));

        string info = $"Seviye: {_game.Level}   Hız: {_game.Speed:0.0}   En yüksek: {_game.HighScore}";
        g.DrawString(info, small, Brushes.Black, 130, 16);
    }

    private void DrawStateMessage(Graphics g)
    {
        using var title = new Font("Segoe UI", 32, FontStyle.Bold);
        using var sub = new Font("Segoe UI", 14, FontStyle.Bold);
        var area = new Rectangle(0, 120, GameWidth, 80);

        switch (_game.State)
        {
            case GameState.Ready:
                DrawCenteredText(g, "Hazır!", title, area);
                DrawCenteredText(g, "Başlamak için BOŞLUK veya ↑ tuşuna bas", sub,
                    new Rectangle(0, 190, GameWidth, 30));
                break;

            case GameState.GameOver:
                DrawCenteredText(g, "GAME OVER", title, area, Brushes.Firebrick);
                DrawCenteredText(g, $"Skor: {_game.Score}   En yüksek: {_game.HighScore}", sub,
                    new Rectangle(0, 190, GameWidth, 30));
                DrawCenteredText(g, "Yeniden başlamak için BOŞLUK veya R", sub,
                    new Rectangle(0, 220, GameWidth, 30));
                break;
        }
    }

    private static void DrawCenteredText(Graphics g, string text, Font font, Rectangle area, Brush? brush = null)
    {
        using var sf = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };
        // gölge + asıl yazı
        g.DrawString(text, font, Brushes.Black, new Rectangle(area.X + 2, area.Y + 2, area.Width, area.Height), sf);
        g.DrawString(text, font, brush ?? Brushes.White, area, sf);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _timer.Dispose();
        base.Dispose(disposing);
    }
}
