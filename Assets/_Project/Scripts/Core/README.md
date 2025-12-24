# Core Scripts

Thư mục này chứa các script hệ thống cốt lõi của game.

## Danh sách Scripts Cần Tạo

### 1. GridManager.cs

- Quản lý lưới chiến đấu (grid system)
- Vị trí unit, path finding
- Cell occupation

### 2. GameLoop.cs

- Vòng lặp game chính
- Wave management
- Game states (Menu, Playing, Paused, GameOver)

### 3. InputSystem.cs

- Xử lý input từ người chơi
- Touch/Click detection
- Hero selection và placement

### 4. WaveManager.cs

- Quản lý các đợt địch
- Spawn logic
- Difficulty scaling

### 5. ResourceManager.cs

- Quản lý tài nguyên (mana, gold)
- Economy system

## Quy tắc Code

- Sử dụng Singleton cho Manager classes
- Event-driven architecture
- Clean code principles
