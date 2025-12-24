# Cấu trúc Project

## Mục đích

Thư mục này chứa toàn bộ nội dung chính của game theo chuẩn tổ chức.

## Cấu trúc thư mục

### Art/ - Tài nguyên đồ họa (AI Generated)

- **Characters/** - Sprite sheets 7 Anh hùng và NPC
  - Yasuo, Shadow Summoner, Goblin, v.v.
- **Environment/** - Tilesets lưới PvZ
  - Background, tiles, obstacles
- **UI/** - Giao diện và icon kỹ năng
  - Buttons, panels, skill icons

### Audio/ - Nhạc nền và SFX

- Background music (Suno)
- Sound effects (Bfxr)

### Prefabs/ - Thực thể đã cấu hình

- **Heroes/** - Yasuo, Shadow Summoner...
- **NPCs/** - Caitlyn, Braum, Ashe...
- **Projectiles/** - Đạn Caitlyn, bom Ziggs

### Scenes/ - Màn chơi

- Thần giới
- Quỷ giới

### Scripts/ - Mã nguồn C#

- **Core/** - GridManager, GameLoop, InputSystem
- **Heroes/** - Logic riêng 7 anh hùng
- **NPCs/** - AI các tháp phòng thủ
- **Systems/** - StateMachine, Pooler, SummoningLogic

### Settings/ - Cấu hình

- URP settings
- Input Actions
- Quality settings

## Hướng dẫn di chuyển file hiện tại

1. **Sprite nhân vật** (goblin-Photoroom.png, yasuo-Photoroom.png)
   → Di chuyển đến: `_Project/Art/Characters/`

2. **Scripts** (PlayerMovement2D.cs)
   → Di chuyển đến: `_Project/Scripts/Heroes/`

3. **Scenes** (SampleScene.unity)
   → Di chuyển đến: `_Project/Scenes/`

4. **Settings** (Renderer2D.asset, UniversalRP.asset)
   → Di chuyển đến: `_Project/Settings/`

5. **Input System** (InputSystem_Actions.inputactions)
   → Di chuyển đến: `_Project/Settings/`

## Lưu ý

- Thư mục `Resources/` ở root Assets vẫn giữ nguyên cho ScriptableObjects
- Thư mục `Plugins/` dùng cho thư viện bên thứ ba (Flexalon, Ink...)
