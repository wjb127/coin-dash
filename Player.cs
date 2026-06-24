using Godot;

// 플레이어: 화살표/WASD 이동 + 화면 경계 클램프. 도형은 코드로 그림.
public partial class Player : Node2D
{
    private const float Speed = 260f;
    private Vector2 _arena;

    public override void _Ready()
    {
        _arena = GetViewportRect().Size;
        ZIndex = 1; // 코인 위에 그려지도록
    }

    public override void _Process(double delta)
    {
        var dir = Vector2.Zero;
        if (Input.IsPhysicalKeyPressed(Key.Left) || Input.IsPhysicalKeyPressed(Key.A)) dir.X -= 1;
        if (Input.IsPhysicalKeyPressed(Key.Right) || Input.IsPhysicalKeyPressed(Key.D)) dir.X += 1;
        if (Input.IsPhysicalKeyPressed(Key.Up) || Input.IsPhysicalKeyPressed(Key.W)) dir.Y -= 1;
        if (Input.IsPhysicalKeyPressed(Key.Down) || Input.IsPhysicalKeyPressed(Key.S)) dir.Y += 1;

        if (dir != Vector2.Zero)
        {
            Position += dir.Normalized() * Speed * (float)delta;
            const float m = 16f;
            Position = new Vector2(
                Mathf.Clamp(Position.X, m, _arena.X - m),
                Mathf.Clamp(Position.Y, m, _arena.Y - m));
        }
    }

    public override void _Draw()
    {
        var body = new Color(0.30f, 0.85f, 0.95f);
        DrawRect(new Rect2(-14, -14, 28, 28), body);
        // 눈
        DrawCircle(new Vector2(-5, -3), 3f, Colors.Black);
        DrawCircle(new Vector2(6, -3), 3f, Colors.Black);
    }
}
