namespace FlappyBird;

/// <summary>Bir boru çifti: üstte ve altta boru, ortada kuşun geçeceği boşluk.</summary>
public class Pipe
{
    public const int Width = 70;
    public const int GapHeight = 160;
    private const int MinMargin = 70; // boşluğun tavana/zemine minimum uzaklığı

    public float X { get; set; }
    public int GapY { get; private set; }   // boşluğun üst kenarı
    public bool Passed { get; set; }        // kuş bu boruyu geçti mi (skor için)

    private readonly int _groundTop;

    public Pipe(float x, int groundTop, Random rnd)
    {
        _groundTop = groundTop;
        X = x;
        Randomize(rnd);
    }

    /// <summary>Boşluğun yüksekliğini rastgele yeniden belirler.</summary>
    public void Randomize(Random rnd)
    {
        int maxGapY = _groundTop - GapHeight - MinMargin;
        GapY = rnd.Next(MinMargin, maxGapY);
        Passed = false;
    }

    public Rectangle TopRect => new((int)X, 0, Width, GapY);
    public Rectangle BottomRect => new((int)X, GapY + GapHeight, Width, _groundTop - (GapY + GapHeight));

    public void Update(float speed) => X -= speed;

    public bool IsOffScreen => X + Width < 0;

    public void Draw(Graphics g)
    {
        DrawPipe(g, TopRect);
        DrawPipe(g, BottomRect);
    }

    private static void DrawPipe(Graphics g, Rectangle r)
    {
        g.FillRectangle(Brushes.ForestGreen, r);
        g.DrawRectangle(Pens.DarkGreen, r);
    }
}
