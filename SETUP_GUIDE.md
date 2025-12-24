# Project Setup Guide

## Cấu trúc đã tạo

### ✅ Thư mục

- `_Project/Art/` - Characters, Environment, UI
- `_Project/Audio/` - Music và SFX
- `_Project/Prefabs/` - Heroes, NPCs, Projectiles
- `_Project/Scenes/` - Game scenes
- `_Project/Scripts/` - Core, Heroes, NPCs, Systems
- `_Project/Settings/` - Cấu hình game
- `Plugins/` - Thư viện bên ngoài

### ✅ Scripts đã tạo

#### Core Systems

- **GridManager.cs** - Hệ thống lưới 9x5 như Plants vs Zombies
- **GameLoop.cs** - Quản lý game states, waves, resources
- **InputSystemHandler.cs** - Xử lý input, placement, selection

#### Heroes

- **HeroBase.cs** - Base class cho tất cả heroes
- **YasuoController.cs** - Yasuo với dash và wind slash

#### NPCs/Towers

- **NPCBase.cs** - Base class cho tất cả towers
- **CaitlynTower.cs** - Xạ thủ tầm xa với projectile
- **BraumTower.cs** - Tanker với shield ability

#### Systems

- **ObjectPooler.cs** - Tối ưu hiệu năng với object pooling
- **Projectile.cs** - Logic cho đạn bay

## Bước tiếp theo

### 1. Di chuyển file hiện có

Trong Unity Editor, di chuyển các file sau:

```
Assets/PlayerMovement2D.cs
  → Assets/_Project/Scripts/Heroes/

Assets/goblin-Photoroom.png
Assets/yasuo-Photoroom.png
  → Assets/_Project/Art/Characters/

Assets/Scenes/SampleScene.unity
  → Assets/_Project/Scenes/

Assets/Settings/Renderer2D.asset
Assets/Settings/UniversalRP.asset
  → Assets/_Project/Settings/

Assets/InputSystem/InputSystem_Actions.inputactions
  → Assets/_Project/Settings/
```

### 2. Tạo thêm Heroes (cần 5 heroes nữa)

Kế thừa từ `HeroBase.cs`:

- Shadow Summoner (Triệu hồi minion)
- Goblin Warrior (Tanker)
- Lightning Mage (AoE damage)
- Assassin (Single target burst)
- Support Healer (Buff team)

### 3. Tạo thêm NPCs/Towers

Kế thừa từ `NPCBase.cs`:

- Ashe Tower (Slow effect)
- Ziggs Tower (Bom AoE)
- Lux Tower (Laser beam)

### 4. Tạo ScriptableObjects

Trong `Assets/Resources/`, tạo:

- HeroData.cs (ScriptableObject cho hero stats)
- TowerData.cs (ScriptableObject cho tower stats)
- WaveData.cs (Cấu hình waves)

### 5. Setup Scenes

Trong `_Project/Scenes/`:

- MainMenu.unity
- ThanGioi.unity (Thần giới)
- QuyGioi.unity (Quỷ giới)

### 6. UI System

Tạo trong `_Project/Scripts/UI/`:

- UIManager.cs
- HeroSelectionPanel.cs
- ResourceDisplay.cs
- WaveDisplay.cs

### 7. Audio

Thêm vào `_Project/Audio/`:

- BackgroundMusic/ (Suno AI)
- SFX/ (Bfxr)
  - Attack sounds
  - Ability sounds
  - UI sounds

### 8. Art Assets

Thêm vào `_Project/Art/`:

- **Characters/** - Sprite sheets cho 7 heroes + NPCs
- **Environment/** - Tilesets cho 2 maps
- **UI/** - Buttons, panels, skill icons

## Cách sử dụng Scripts

### Setup GridManager

1. Tạo Empty GameObject → Add GridManager component
2. Cấu hình: Grid Width = 9, Height = 5, Cell Size = 1
3. Enable "Show Grid" để thấy lưới

### Setup GameLoop

1. Tạo Empty GameObject → Add GameLoop component
2. Cấu hình starting mana, base health, waves

### Setup Heroes

1. Tạo GameObject với Sprite
2. Add Rigidbody2D (Gravity = 0, Freeze Rotation = true)
3. Add Collider2D
4. Add YasuoController (hoặc hero khác)
5. Cấu hình stats và attack point

### Setup Towers

1. Tạo GameObject với Sprite
2. Add Collider2D
3. Add CaitlynTower/BraumTower
4. Cấu hình detection range, attack range, layers

## Notes

- Tất cả scripts dùng Singleton pattern cho Managers
- Event-driven architecture để loose coupling
- Object pooling cho projectiles
- ScriptableObjects cho data management

## Các tính năng cần implement thêm

- [ ] Health System interface (IHealth)
- [ ] Damage System
- [ ] Animation Controller
- [ ] Sound Manager
- [ ] Wave Manager
- [ ] UI System
- [ ] Save/Load System
- [ ] Upgrade System
- [ ] Special Effects (VFX)
