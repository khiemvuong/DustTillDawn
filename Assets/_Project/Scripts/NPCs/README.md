# NPCs Scripts

Thư mục này chứa AI và logic cho các tháp phòng thủ (NPCs).

## Danh sách NPCs

### 1. Caitlyn (Xạ thủ tầm xa)

- Attack type: Projectile
- Range: Long
- Script: CaitlynTower.cs

### 2. Braum (Tanker phòng thủ)

- Attack type: Melee
- Ability: Shield block
- Script: BraumTower.cs

### 3. Ashe (Kiểm soát đám đông)

- Attack type: Slow effect
- Range: Medium
- Script: AsheTower.cs

### 4. Ziggs (Bom AoE)

- Attack type: Area damage
- Range: Medium
- Script: ZiggsTower.cs

## Template NPC Script

Mỗi NPC script nên kế thừa từ `NPCBase.cs` và implement:

- Target detection
- Attack logic
- Animation states
- Upgrade system
