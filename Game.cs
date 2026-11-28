namespace FlappyBird;

/// <summary>
/// Oyun mantığı (kuş, borular, skor, hız, durum). Çizim ve olaylar MainForm'da,
/// kurallar burada tutulur; böylece sınıf tasarımı ayrık ve açıklaması kolay olur.
/// </summary>
public class Game
{
    private const int PipeCount = 3;
    private const int PipeSpacing = 230;
    private const float BaseSpeed = 3.5f;
    private const float SpeedPerLevel = 0.5f;
    private const float MaxSpeed = 9f;
    private const int PointsPerLevel = 5;

    private static readonly string HighScorePath =
        Path.Combine(AppContext.BaseDirectory, "highscore.txt");

    private readonly Random _rnd = new();

    public int Width { get; }
    public int Height { get; }
    public int GroundHeight { get; } = 80;
    public int GroundTop => Height - GroundHeight;

    public Bird Bird { get; private set; }
    public List<Pipe> Pipes { get; } = new();
    public GameState State { get; private set; } = GameState.Ready;

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int Level => Score / PointsPerLevel + 1;
    public float Speed => Math.Min(BaseSpeed + (Level - 1) * SpeedPerLevel, MaxSpeed);

    public Game(int width, int height)
    {
        Width = width;
        Height = height;
        Bird = new Bird(90, height / 2 - Bird.Size);
        HighScore = LoadHighScore();
        Reset();
    }

    /// <summary>Yeni oyun: her şeyi başlangıç değerlerine döndürür.</summary>
    public void Reset()
    {
        Bird.Reset(Height / 2 - Bird.Size);
        Pipes.Clear();
        for (int i = 0; i < PipeCount; i++)
            Pipes.Add(new Pipe(Width + 100 + i * PipeSpacing, GroundTop, _rnd));

        Score = 0;
        State = GameState.Ready;
    }

    /// <summary>Boşluk/Yukarı tuşuna basıldığında çağrılır.</summary>
    public void Flap()
    {
        if (State == GameState.Ready)
            State = GameState.Running;

        if (State == GameState.Running)
            Bird.Flap();
    }

    /// <summary>Her timer tikinde bir kare ilerletir.</summary>
    public void Update()
    {
        if (State != GameState.Running) return;

        Bird.Update();

        foreach (var pipe in Pipes)
        {
            pipe.Update(Speed);

            // Kuş boruyu tamamen geçtiyse skor artır
            if (!pipe.Passed && pipe.X + Pipe.Width < Bird.X)
            {
                pipe.Passed = true;
                Score++;
            }
        }

        RecyclePipes();
        CheckCollisions();
    }

    /// <summary>Ekrandan çıkan boruyu en sağdaki borunun arkasına yeniden yerleştirir.</summary>
    private void RecyclePipes()
    {
        foreach (var pipe in Pipes)
        {
            if (pipe.IsOffScreen)
            {
                float maxX = Pipes.Max(p => p.X);
                pipe.X = maxX + PipeSpacing;
                pipe.Randomize(_rnd);
            }
        }
    }

    private void CheckCollisions()
    {
        // Tavan: kuşu ekranda tut
        if (Bird.Y < 0)
            Bird.Y = 0;

        // Zemin
        if (Bird.Bounds.Bottom >= GroundTop)
        {
            EndGame();
            return;
        }

        // Borular
        var b = Bird.Bounds;
        foreach (var pipe in Pipes)
        {
            if (b.IntersectsWith(pipe.TopRect) || b.IntersectsWith(pipe.BottomRect))
            {
                EndGame();
                return;
            }
        }
    }

    private void EndGame()
    {
        State = GameState.GameOver;
        if (Score > HighScore)
        {
            HighScore = Score;
            SaveHighScore();
        }
    }

    // ---- En yüksek skor dosyası (isteğe bağlı geliştirme) ----

    private static int LoadHighScore()
    {
        try
        {
            if (File.Exists(HighScorePath) &&
                int.TryParse(File.ReadAllText(HighScorePath), out int value))
                return Math.Max(0, value);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return 0;
    }

    private void SaveHighScore()
    {
        try { File.WriteAllText(HighScorePath, HighScore.ToString()); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
