# File Di Chuyển Checklist

## ⚠️ Quan trọng - Phải di chuyển trong Unity Editor

**KHÔNG** di chuyển bằng Windows Explorer để giữ nguyên metadata và references!

## Checklist di chuyển file

### 📝 Scripts

- [ ] `Assets/PlayerMovement2D.cs`
  - **Đến:** `Assets/_Project/Scripts/Heroes/`
  - **Lý do:** Đây là script điều khiển player/hero

### 🎨 Art Assets

- [ ] `Assets/goblin-Photoroom.png` + `.meta`
  - **Đến:** `Assets/_Project/Art/Characters/`
- [ ] `Assets/yasuo-Photoroom.png` + `.meta`
  - **Đến:** `Assets/_Project/Art/Characters/`

### 🎬 Scenes

- [ ] `Assets/Scenes/SampleScene.unity` + `.meta`
  - **Đến:** `Assets/_Project/Scenes/`

### ⚙️ Settings

- [ ] `Assets/Settings/Renderer2D.asset` + `.meta`
  - **Đến:** `Assets/_Project/Settings/`
- [ ] `Assets/Settings/UniversalRP.asset` + `.meta`

  - **Đến:** `Assets/_Project/Settings/`

- [ ] `Assets/InputSystem/InputSystem_Actions.inputactions` + `.meta`
  - **Đến:** `Assets/_Project/Settings/`

### 📦 Profiles

- [ ] `Assets/DefaultVolumeProfile.asset` + `.meta`
  - **Đến:** `Assets/_Project/Settings/`
- [ ] `Assets/UniversalRenderPipelineGlobalSettings.asset` + `.meta`
  - **Đến:** `Assets/_Project/Settings/`

## Hướng dẫn di chuyển trong Unity

### Cách 1: Drag & Drop

1. Mở Unity Editor
2. Trong Project window, kéo thả file từ vị trí cũ sang thư mục mới
3. Unity sẽ tự động cập nhật references

### Cách 2: Cut & Paste

1. Click chuột phải vào file → Cut (Ctrl+X)
2. Click chuột phải vào thư mục đích → Paste (Ctrl+V)

## ✅ Sau khi di chuyển

### Kiểm tra:

- [ ] Không có file bị missing reference (màu hồng trong Inspector)
- [ ] Scenes vẫn mở được bình thường
- [ ] Scripts vẫn compile được
- [ ] Materials/Prefabs vẫn có đúng references

### Dọn dẹp:

- [ ] Xóa thư mục `Assets/Settings/Scenes/` nếu trống
- [ ] Xóa thư mục `Assets/Scenes/` nếu trống
- [ ] Xóa thư mục `Assets/InputSystem/` nếu trống

## 📋 Thư mục có thể xóa sau khi di chuyển

Các thư mục này có thể xóa nếu đã trống:

- `Assets/Settings/Scenes/`
- `Assets/Scenes/`
- `Assets/InputSystem/`

**GIỮ LẠI** các thư mục:

- `Assets/Resources/` - Dùng cho dynamic loading
- `Assets/Settings/` - Vẫn có file còn lại

## 🔄 Nếu có lỗi

Nếu sau khi di chuyển có missing references:

1. Mở file có lỗi trong Inspector
2. Kéo thả lại asset đúng vào field bị missing
3. Hoặc: Undo (Ctrl+Z) và thử di chuyển lại

## 📝 Notes

- File `.meta` sẽ tự động theo file chính
- Unity sẽ tự động update scene references
- Prefab references sẽ được giữ nguyên
- Script references trong GameObjects sẽ không bị ảnh hưởng
