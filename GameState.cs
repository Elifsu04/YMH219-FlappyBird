namespace FlappyBird;

/// <summary>Oyunun içinde bulunabileceği üç durum.</summary>
public enum GameState
{
    Ready,      // Başlamaya hazır, ilk tuş basışı bekleniyor
    Running,    // Oyun oynanıyor
    GameOver    // Çarpışma oldu
}
