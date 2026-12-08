# LunarHome – Lịch âm Việt Nam cá nhân (Android, .NET MAUI)

Ứng dụng lịch âm Việt Nam offline với **widget màn hình chính** phong cách Liquid Glass, dành cho OPPO Reno 15 (ColorOS 17 / Android 16).

## Công nghệ đã chọn
- **.NET 10.0.402 SDK + workload `maui-android`** (MAUI 10.x, target `net10.0-android`, min SDK 26, target SDK 36). Đây là bản đang được hỗ trợ; không hạ cấp.
- CommunityToolkit.Mvvm (duy nhất một gói ngoài). Không có backend, không quyền INTERNET.
- Máy dev không có quyền admin, nên SDK .NET + Android SDK được cài **cục bộ** trong `.toolchain/` (bỏ qua bởi git). Dùng `. .\env.ps1` để kích hoạt.

## Cấu trúc
```
src/LunarHome.Core    Logic thuần C# (không phụ thuộc MAUI): lịch âm, Can Chi, trăng, ngày lễ, settings, nội dung widget
src/LunarHome         App MAUI: Views / ViewModels / Controls / Resources/Styles + Platforms/Android (widget)
tests/LunarHome.Tests 83 unit test xUnit
```
Widget (C# trên `AppWidgetProvider` + `RemoteViews`) **dùng chính LunarHome.Core**, không nhân đôi thuật toán.

## Thuật toán lịch âm
- Nguồn: **Hồ Ngọc Đức, "Âm lịch Việt Nam"** (https://www.informatik.uni-leipzig.de/~duc/amlich/), dựa trên Jean Meeus, *Astronomical Algorithms*. Thuật toán công bố cho dùng phi thương mại kèm ghi nguồn; mã C# ở đây là bản viết lại độc lập cho mục đích cá nhân.
- Múi giờ cố định **UTC+7** (nên một số năm khác lịch Trung Quốc: 1985, 2007, 2030…).
- Sửa một lỗi hiếm của bản gốc: ước lượng `k` có thể lệch 1 tháng và trả "ngày 0" (vd. 5/7/2054); đã thêm vòng hiệu chỉnh.
- Can Chi tháng theo **tháng âm lịch** (quy ước lịch Việt phổ biến), không theo tiết khí như Bát Tự.
- Trăng: elongation Mặt Trăng–Mặt Trời (chuỗi Meeus ch. 47 rút gọn), sai số pha chính ≈ ±1 giờ.
- Giờ hoàng đạo và ngày lễ là **bảng quy tắc truyền thống**, hiển thị tách riêng khỏi dữ liệu tính toán thiên văn.

## Kiểm chứng (thực tế đã làm)
`dotnet test` → 89/89 đạt:
- Mùng 1 Tết 2000–2030 (gồm các năm khác Trung Quốc: 2007 = 17/2, 2030 = 2/2; 1985 = 21/1); chuyển đổi 2 chiều.
- Tháng nhuận: 2004, 2006, 2009, 2012, 2014, 2017, 2020, 2023 (nhuận 2), 2025 (nhuận 6); năm 1984 không nhuận (khác Trung Quốc); 2026/2027 không nhuận.
- Ranh giới tháng (30/2 → 1/2 nhuận → 1/3), tất niên, Trung Thu, Giỗ Tổ; vòng chuyển đổi mọi ngày 1990–2060 (liên tục, mỗi năm ≤ 1 tháng nhuận); 24 tiết khí/năm.
- **Giới hạn trung thực:** các mốc tham chiếu một phần lấy từ kiến thức lịch đã công bố, chỉ một số được đối chiếu trực tiếp bằng nguồn web (Tết 2000, 2007, 2027, 2030; khác biệt 1984/1985). Chưa đối chiếu từng ngày với một lịch vạn niên chính thức — nên so vài ngày bạn quan tâm với lịch in/lịch chính thống.

## Hình mặt trăng
`MoonImageRenderer` (Core, thuần toán học) vẽ trăng có kết cấu — biển trăng, hố Tycho/Copernicus/Kepler…, tia sáng Tycho, hố nhỏ ngẫu nhiên cố định — rồi đổ bóng theo góc pha thật (định luật Lommel–Seeliger, có ánh sáng đất ở phần tối). App (MAUI `Image` từ PNG) và widget (`Bitmap` từ mảng ARGB) dùng chung đúng một hình. Vị trí các biển/hố là xấp xỉ theo toạ độ selenographic, đây là hình minh hoạ, không phải bản đồ chính xác.

## Widget – cơ chế cập nhật (không polling)
| Sự kiện | Cơ chế |
|---|---|
| Thêm widget / hết chu kỳ an toàn 1 giờ | `AppWidgetProvider.OnUpdate` |
| Qua nửa đêm | 1 alarm/ngày (`USE_EXACT_ALARM`), tự đặt lại |
| Khởi động lại, cập nhật app, đổi ngày/giờ/múi giờ | `WidgetEventReceiver` |
| Mở app / đổi Cài đặt | `LunarWidgetProvider.UpdateAll` |
| Kéo to/nhỏ widget | `OnAppWidgetOptionsChanged` → chọn layout wide (≥230dp) hoặc compact |
- Cấu hình dùng chung qua SharedPreferences `lunarhome_settings`.
- Chạm widget → mở màn **Chi tiết ngày hôm nay**.
- Giới hạn RemoteViews: không có blur nền thật, không có view tùy biến/XAML. "Kính" được xấp xỉ bằng `layer-list` (thân gradient trong suốt, 2 vệt sáng radial, vệt phản chiếu phía trên, viền sáng đôi). Kiểu nền mặc định là **Kính trắng** (thân trắng đục ~80–90% + vệt sáng + viền trắng, chữ xanh đậm để đọc được trên mọi hình nền); 4 kiểu tối còn lại vẫn chọn được trong Cài đặt. Phần kính ôm sát nội dung (≈ 55dp) và căn giữa ô lưới; **ô lưới của launcher không thu nhỏ được** nên khoảng trống còn lại là trong suốt. Độ trong suốt chỉnh bằng `setImageAlpha`.
- ColorOS có thể chặn tự khởi động/tiết kiệm pin: nên đặt LunarHome ở "Cho phép hoạt động nền / Tự khởi chạy".

## Build & cài đặt
```powershell
. .\env.ps1
dotnet test tests\LunarHome.Tests
dotnet publish src\LunarHome -c Release -f net10.0-android -p:AndroidSdkDirectory=$env:ANDROID_HOME -p:JavaSdkDirectory="$env:JAVA_HOME" -o artifacts
```
APK đã ký (keystore cá nhân trong `signing/`, **hãy sao lưu**; mất keystore thì không cập nhật đè được): `dist/LunarHome-1.0.apk`.
Cài: bật USB debugging rồi `adb install -r dist\LunarHome-1.0.apk`, hoặc chép APK sang máy và mở (cho phép cài từ nguồn không rõ). Thêm widget: nhấn giữ màn hình chính → Widget → LunarHome.
