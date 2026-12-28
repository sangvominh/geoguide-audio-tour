# Đưa GeoGuide lên mạng

Server chạy trên Render, dữ liệu nằm ở Supabase, file cài đặt Android (APK) do GitHub Actions tạo.

## 1. Lấy chuỗi kết nối Supabase

Trong Supabase, bấm **Connect** và chọn **Session pooler**. Ghép thông tin ở đó theo mẫu sau:

```
Host=...pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.<project-ref>;Password=...;SSL Mode=Require;Maximum Pool Size=10
```

## 2. Tạo server trên Render

Chọn **New > Blueprint** rồi chọn kho mã này. Render đọc `render.yaml` và hỏi hai giá trị:

| Tên | Giá trị |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Chuỗi kết nối ở bước 1 |
| `CmsBootstrap__Admin__Password` | Mật khẩu quản trị, ít nhất 10 ký tự, có chữ hoa, chữ thường và số |

Server tự tạo bảng và các địa điểm ban đầu trong lần chạy đầu. Đăng nhập bằng `admin@geoguide.local` và mật khẩu vừa đặt.

Giá trị trên Render chỉ dùng để tạo tài khoản quản trị lần đầu. Sau đó, muốn đổi mật khẩu thì đăng nhập rồi bấm vào tên của bạn ở góc trên bên phải.

Gói miễn phí của Render tắt server khi không có ai dùng, nên lần mở đầu tiên có thể mất khoảng một phút. App vẫn dùng dữ liệu đã lưu trong lúc chờ.

## 3. Tạo file APK

1. Mỗi khi mã của app được gộp vào `develop`, GitHub tạo APK mới và chạy thử trên điện thoại ảo. Nếu đạt, APK được đưa lên link cố định, không cần đăng nhập GitHub: https://github.com/sangvominh/geoguide-audio-tour/releases/download/android/geoguide.apk
2. Mở link đó trên điện thoại rồi mở file vừa tải để cài. Các bản ký bằng cùng một khóa thì cài đè lên nhau được và giữ nguyên dữ liệu trong app; trang tải ghi rõ bản đó có phải gỡ bản cũ không.

Khóa ký nằm trong **Settings > Secrets and variables > Actions > Secrets**, tên `ANDROID_SIGNING_KEY` (tệp PKCS12 mã hóa base64). Thiếu khóa này thì APK vẫn được tạo nhưng không cài đè được. Hãy giữ một bản sao ở nơi riêng tư, không đưa vào kho mã: mất khóa thì mọi người phải gỡ app để cài bản mới, lộ khóa thì người khác tạo được bản cập nhật giả.

APK của các nhánh khác nằm ở **Actions > Android app**, mục `geoguide-android-apk`.

APK kết nối tới `https://geoguide-cms.onrender.com`. Nếu đổi server, vào **Settings > Secrets and variables > Actions > Variables**, đặt biến `SERVER_URL` là địa chỉ mới rồi chạy lại.

App và server phải cùng phiên bản: khi đổi `ApiContracts.cs`, hãy triển khai lại server và cài lại app.

## 4. Thử trước khi dùng

1. Trong trang quản trị, thêm một địa điểm ở ngay nơi bạn đứng, bật hiện trên app và viết lời thuyết minh.
2. Đóng hẳn app rồi mở lại để tải địa điểm mới.
3. Bật Vị trí và âm lượng media, đứng yên khoảng 10 giây. Điện thoại phải tự đọc.
4. Tắt mạng, đóng app, mở lại rồi thử nghe một địa điểm khác.

Các quán Vĩnh Khánh có sẵn là quán thật, vị trí tra từ Google Maps và OpenStreetMap (nguồn ghi cạnh từng tọa độ trong `PoiSeedData.cs`). Chưa ai kiểm tra tại chỗ, nên hãy đi thử một vòng trước khi cho khách dùng. Nếu app đọc sai chỗ, sửa vĩ độ, kinh độ hoặc bán kính tự đọc trong trang quản trị.
