namespace FlappyBird;

/// <summary>Oyuncunun kontrol ettiği kuş. Konum ve hız bilgisini tutar.</summary>
public class Bird
{
    public const int Size = 32;
    private const float Gravity = 0.6f;       // her karede hıza eklenir (aşağı)
    private const float FlapStrength = -9.5f; // zıplayınca verilen yukarı hız
    private const float MaxFallSpeed = 14f;

    public int X { get; }
    public float Y { get; set; }
    public float Velocity { get; private set; }

    public Bird(int x, int startY)
    {
        X = x;
        Y = startY;
    }

    public Rectangle Bounds => new(X, (int)Y, Size, Size);

    public void Flap() => Velocity = FlapStrength;

    public void Update()
    {
        Velocity = Math.Min(Velocity + Gravity, MaxFallSpeed);
        Y += Velocity;
    }

    public void Reset(int startY)
    {
        Y = startY;
        Velocity = 0;
    }

    public void Draw(Graphics g)
    {
        var r = Bounds;
        g.FillEllipse(Brushes.Gold, r);
        g.DrawEllipse(Pens.DarkOrange, r);
        // göz
        g.FillEllipse(Brushes.White, r.X + 18, r.Y + 6, 10, 10);
        g.FillEllipse(Brushes.Black, r.X + 22, r.Y + 9, 4, 4);
        // gaga
        var beak = new[]
        {
            new Point(r.Right - 2, r.Y + 16),
            new Point(r.Right + 10, r.Y + 20),
            new Point(r.Right - 2, r.Y + 24)
        };
        g.FillPolygon(Brushes.OrangeRed, beak);
    }
}
