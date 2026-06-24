# Coin Dash 🪙

Godot 4.7 (.NET / C#) 로 만든 미니 게임. 외부 에셋 없이 **코드로 도형을 직접 그려서**(`DrawRect` / `DrawCircle`) 의존성 0으로 동작한다.

제한 시간 30초 안에 금색 코인을 최대한 많이 줍는 아케이드 게임.

## 플레이 방법

- **이동**: 방향키 또는 `WASD`
- **목표**: 코인에 가까이 가면 자동으로 주워지고 새 위치로 리스폰. 30초 안에 최대한 많이!
- **재시작**: 게임 오버 후 `R`

## 실행

1. [Godot 4.7 .NET (C#) 에디션](https://godotengine.org/download) + [.NET SDK 8+](https://dotnet.microsoft.com/download) 설치
2. 이 저장소 클론
   ```bash
   git clone https://github.com/<your-id>/coin-dash.git
   ```
3. Godot 에디터에서 `coin-dash` 폴더를 Import 후 열기
4. `F5`로 실행 (첫 실행 시 C# 솔루션 자동 빌드)

명령줄에서 바로 실행:
```bash
godot --path coin-dash
```

## 구조

| 파일 | 역할 |
|------|------|
| `project.godot` | 프로젝트 설정 (창 640×360, 배경색, 메인 씬) |
| `Main.tscn` | 메인 씬 (루트 노드 + `Main.cs`) |
| `Main.cs` | 게임 매니저 — 코인 스폰, 점수/타이머, 게임오버/재시작, UI |
| `Player.cs` | 플레이어 — 이동 + 화면 경계 처리 + 도형 그리기 |
| `Coin.cs` | 코인 — 맥동 애니메이션 + 줍힐 때 팝 효과 |
| `coin-dash.csproj` / `.sln` | C# 프로젝트 (Godot.NET.Sdk 4.7 / net8.0) |

## 쉽게 바꿔볼 값

- `Main.cs`: `CoinCount`(코인 수), `GameDuration`(제한 시간), `PickupRadius`(줍기 거리)
- `Player.cs`: `Speed`(이동 속도)

## 기술 스택

- Godot Engine 4.7 (.NET)
- C# / .NET 8
- 즉시 모드 드로잉 (CanvasItem `_Draw`), 거리 기반 충돌 판정

## 라이선스

MIT
