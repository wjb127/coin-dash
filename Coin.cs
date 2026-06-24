using Godot;

// 코인: 살짝 맥동하는 금색 원. 주워지면 Pop()으로 잠깐 커졌다 줄어듦.
public partial class Coin : Node2D
{
    private float _t;
    private float _popScale = 1f;

    public override void _Process(double delta)
    {
        _t += (float)delta * 4f;
        if (_popScale > 1f)
            _popScale = Mathf.MoveToward(_popScale, 1f, (float)delta * 4f);
        QueueRedraw(); // 반지름이 매 프레임 변하므로 다시 그림
    }

    public void Pop() => _popScale = 1.8f;

    public override void _Draw()
    {
        float pulse = 1f + Mathf.Sin(_t) * 0.08f;
        float r = 10f * pulse * _popScale;
        DrawCircle(Vector2.Zero, r, new Color(1f, 0.84f, 0.20f));
        DrawCircle(Vector2.Zero, r * 0.55f, new Color(1f, 0.95f, 0.60f));
    }
}
