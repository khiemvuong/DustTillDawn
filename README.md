# README - My Tower Defense Project

## Giới thiệu

Game Tower Defense theo phong cách Plants vs Zombies kết hợp với các anh hùng từ League of Legends.

## Gameplay

- **Thể loại**: Tower Defense + Hero Control
- **Maps**: 2 maps (Thần giới và Quỷ giới)
- **Heroes**: 7 anh hùng có thể điều khiển
- **Towers**: NPCs phòng thủ (Caitlyn, Braum, Ashe, Ziggs...)
- **Grid System**: Lưới 9x5 như PvZ

## Cấu trúc Project

Xem chi tiết tại: [SETUP_GUIDE.md](SETUP_GUIDE.md)

```
Assets/
├── _Project/                    # Nội dung chính
│   ├── Art/                     # Đồ họa
│   ├── Audio/                   # Âm thanh
│   ├── Prefabs/                 # Prefabs
│   ├── Scenes/                  # Scenes
│   ├── Scripts/                 # C# Scripts
│   └── Settings/                # Cấu hình
├── Plugins/                     # Thư viện bên ngoài
└── Resources/                   # ScriptableObjects
```

## Scripts Chính

### Core

- `GridManager.cs` - Hệ thống lưới
- `GameLoop.cs` - Vòng lặp game
- `InputSystemHandler.cs` - Xử lý input

### Heroes

- `HeroBase.cs` - Base class
- `YasuoController.cs` - Yasuo hero

### NPCs

- `NPCBase.cs` - Base class
- `CaitlynTower.cs` - Xạ thủ
- `BraumTower.cs` - Tanker

### Systems

- `ObjectPooler.cs` - Object pooling
- `Projectile.cs` - Đạn bay

## Tech Stack

- **Unity**: 2022.3+ (URP)
- **Language**: C#
- **Input**: New Input System
- **Rendering**: Universal Render Pipeline (URP)

## Development

1. Clone project
2. Open với Unity 2022.3+
3. Đọc [SETUP_GUIDE.md](SETUP_GUIDE.md)
4. Di chuyển file theo hướng dẫn
5. Setup scenes và prefabs

## Credits

- Art: AI Generated
- Audio: Suno (Music), Bfxr (SFX)
- Inspired by: Plants vs Zombies, League of Legends

## License

Educational Project
