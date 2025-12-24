# Heroes Scripts

Thư mục này chứa logic riêng cho từng anh hùng.

## Danh sách 7 Anh hùng

### 1. Yasuo (Kiếm sĩ gió)

- Kỹ năng: Dash nhanh, gây sát thương AoE
- Script: YasuoController.cs

### 2. Shadow Summoner (Triệu hồi bóng tối)

- Kỹ năng: Triệu hồi minion, buff đồng đội
- Script: ShadowSummonerController.cs

### 3. Goblin Warrior (Chiến binh goblin)

- Kỹ năng: Tanker, stun địch
- Script: GoblinWarriorController.cs

### 4-7. [Thêm các anh hùng khác]

## Template Script Anh hùng

Mỗi script anh hùng nên kế thừa từ `HeroBase.cs` và implement:

- Movement
- Attack
- Special Abilities
- Animation Control
