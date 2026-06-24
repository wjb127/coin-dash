using Godot;
using System.Collections.Generic;

// 게임 매니저: 코인 스폰, 점수/시간 관리, 게임오버/재시작, UI 갱신
public partial class Main : Node2D
{
    private const int CoinCount = 6;        // 동시에 떠 있는 코인 수
    private const float PickupRadius = 28f; // 코인 줍기 판정 거리
    private const float GameDuration = 30f; // 제한 시간(초)

    private Player _player;
    private readonly List<Coin> _coins = new();
    private Label _scoreLabel;
    private Label _timeLabel;
    private Label _messageLabel;

    private int _score;
    private float _timeLeft;
    private bool _gameOver;
    private Vector2 _arena;
    private readonly RandomNumberGenerator _rng = new();

    public override void _Ready()
    {
        _arena = GetViewportRect().Size;
        _rng.Randomize();

        // 플레이어
        _player = new Player();
        AddChild(_player);

        // UI 레이어
        var ui = new CanvasLayer();
        AddChild(ui);

        _scoreLabel = MakeLabel(new Vector2(12, 8), 20);
        ui.AddChild(_scoreLabel);

        _timeLabel = MakeLabel(new Vector2(_arena.X - 130, 8), 20);
        ui.AddChild(_timeLabel);

        _messageLabel = MakeLabel(new Vector2(0, _arena.Y / 2 - 40), 26);
        _messageLabel.Size = new Vector2(_arena.X, 80);
        _messageLabel.HorizontalAlignment = HorizontalAlignment.Center;
        _messageLabel.VerticalAlignment = VerticalAlignment.Center;
        _messageLabel.Visible = false;
        ui.AddChild(_messageLabel);

        Reset();
    }

    private Label MakeLabel(Vector2 pos, int size)
    {
        var l = new Label { Position = pos };
        l.AddThemeFontSizeOverride("font_size", size);
        return l;
    }

    // 새 게임 시작(초기화)
    private void Reset()
    {
        _score = 0;
        _timeLeft = GameDuration;
        _gameOver = false;
        _messageLabel.Visible = false;
        _player.Position = _arena / 2;

        foreach (var c in _coins)
            c.QueueFree();
        _coins.Clear();

        for (int i = 0; i < CoinCount; i++)
        {
            var coin = new Coin { Position = RandomPos() };
            AddChild(coin);
            _coins.Add(coin);
        }
        UpdateLabels();
    }

    private Vector2 RandomPos()
    {
        const float m = 40f; // 가장자리 여백
        return new Vector2(
            _rng.RandfRange(m, _arena.X - m),
            _rng.RandfRange(m, _arena.Y - m));
    }

    public override void _Process(double delta)
    {
        if (_gameOver)
        {
            if (Input.IsPhysicalKeyPressed(Key.R))
                Reset();
            return;
        }

        _timeLeft -= (float)delta;
        if (_timeLeft <= 0f)
        {
            _timeLeft = 0f;
            EndGame();
            return;
        }

        // 거리 기반 코인 줍기 판정(물리 충돌 없이 단순/확실)
        foreach (var coin in _coins)
        {
            if (_player.Position.DistanceTo(coin.Position) < PickupRadius)
            {
                _score++;
                coin.Position = RandomPos();
                coin.Pop();
            }
        }
        UpdateLabels();
    }

    private void UpdateLabels()
    {
        _scoreLabel.Text = $"점수: {_score}";
        _timeLabel.Text = $"시간: {(int)Mathf.Ceil(_timeLeft)}";
    }

    private void EndGame()
    {
        _gameOver = true;
        UpdateLabels();
        _messageLabel.Text = $"게임 오버!   점수 {_score}\nR 키를 눌러 다시 시작";
        _messageLabel.Visible = true;
    }
}
