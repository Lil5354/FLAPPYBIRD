# Script để xóa thư mục Library và PackageCache trong Unity project
# Chạy script này SAU KHI đã đóng Unity Editor hoàn toàn

$projectPath = "E:\Lab01_225054186\Lab01_225054186"
$libraryPath = Join-Path $projectPath "Library"
$packageCachePath = Join-Path $libraryPath "PackageCache"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Script xóa Library và PackageCache" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra và xóa PackageCache trước
if (Test-Path $packageCachePath) {
    Write-Host "Tìm thấy thư mục PackageCache..." -ForegroundColor Yellow
    Write-Host "Đang xóa PackageCache (có thể mất vài phút)..." -ForegroundColor Yellow
    
    try {
        Remove-Item -Path $packageCachePath -Recurse -Force -ErrorAction Stop
        Write-Host "✅ Đã xóa PackageCache thành công!" -ForegroundColor Green
    }
    catch {
        Write-Host "⚠️  Không thể xóa PackageCache: $_" -ForegroundColor Yellow
        Write-Host "Tiếp tục với Library..." -ForegroundColor Yellow
    }
}
else {
    Write-Host "Không tìm thấy PackageCache (có thể đã bị xóa)." -ForegroundColor Gray
}

Write-Host ""

# Kiểm tra và xóa Library
if (Test-Path $libraryPath) {
    Write-Host "Tìm thấy thư mục Library tại: $libraryPath" -ForegroundColor Green
    Write-Host "Đang xóa thư mục Library (có thể mất vài phút)..." -ForegroundColor Yellow
    
    try {
        Remove-Item -Path $libraryPath -Recurse -Force -ErrorAction Stop
        Write-Host "✅ Đã xóa thư mục Library thành công!" -ForegroundColor Green
        Write-Host ""
        Write-Host "========================================" -ForegroundColor Green
        Write-Host "✅ HOÀN TẤT!" -ForegroundColor Green
        Write-Host "========================================" -ForegroundColor Green
        Write-Host "Bây giờ bạn có thể mở lại Unity Editor." -ForegroundColor Cyan
        Write-Host "Unity sẽ tự động rebuild lại Library (mất 2-5 phút)." -ForegroundColor Cyan
    }
    catch {
        Write-Host "❌ Lỗi khi xóa thư mục Library: $_" -ForegroundColor Red
        Write-Host ""
        Write-Host "Có thể Unity Editor vẫn đang mở hoặc có file đang được sử dụng." -ForegroundColor Yellow
        Write-Host "Hãy đảm bảo:" -ForegroundColor Yellow
        Write-Host "  1. Unity Editor đã được đóng HOÀN TOÀN" -ForegroundColor Yellow
        Write-Host "  2. Không có process Unity nào đang chạy trong Task Manager" -ForegroundColor Yellow
        Write-Host "  3. Thử chạy lại script này" -ForegroundColor Yellow
    }
}
else {
    Write-Host "Không tìm thấy thư mục Library. Có thể đã bị xóa hoặc đường dẫn không đúng." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "Nhấn phím bất kỳ để thoát..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

