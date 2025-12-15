# Hướng dẫn sửa lỗi Unity

## Đã thực hiện:
✅ Đã xóa các package gây lỗi khỏi `Packages/manifest.json`:
- `com.unity.2d.aseprite` (không cần cho Flappy Bird)
- `com.unity.2d.tilemap.extras` (không cần cho Flappy Bird)
- `com.unity.2d.animation` (không cần cho Flappy Bird)
- `com.unity.2d.psdimporter` (không cần cho Flappy Bird)
- `com.unity.2d.spriteshape` (không cần cho Flappy Bird)
- `com.unity.2d.tilemap` (không cần cho Flappy Bird)
- `com.unity.ide.visualstudio` (chỉ cần cho IDE integration)

⚠️ **QUAN TRỌNG**: Các lỗi vẫn còn vì Unity đang sử dụng cache cũ. Cần xóa Library folder để Unity rebuild lại.

## Các bước tiếp theo:

### Bước 1: Đóng Unity Editor hoàn toàn
- Đảm bảo Unity Editor đã được đóng hoàn toàn (không chỉ minimize)

### Bước 2: Xóa thư mục Library
Chạy script `delete_library.ps1` hoặc xóa thủ công:
- Vào thư mục: `E:\Lab01_225054186\Lab01_225054186`
- Xóa thư mục `Library` (Unity sẽ tự tạo lại khi mở)

### Bước 3: Mở lại Unity
- Mở lại project Unity
- Đợi Unity rebuild (có thể mất 2-5 phút)
- Kiểm tra Console: nếu hết lỗi đỏ, thành công!

### Bước 4: Gắn GameManager script
1. Chọn GameObject `GameManager` trong Hierarchy
2. Trong Inspector, nhấn "Add Component"
3. Gõ "GameManager" và chọn script
4. Kéo `ScoreText` từ Hierarchy vào ô `Score Text`

### Bước 5: Setup ScoreTrigger
1. Mở Prefab `pipeHolder` (hoặc prefab ống nước)
2. Tạo GameObject con tên `PointArea`
3. Thêm Box Collider 2D, bật "Is Trigger"
4. Điều chỉnh kích thước để nằm giữa khoảng trống của 2 ống
5. Gắn script `ScoreTrigger.cs` vào `PointArea`
6. Đảm bảo Bird có Tag là "Player"

