# Cài GeoGuide lên iPhone từ máy Windows

Apple chỉ cho cài app đã được ký bằng một Apple ID. Cách dưới đây miễn phí: máy tính ký app bằng Apple ID của bạn rồi chép sang iPhone.

## Cần có

- iPhone chạy iOS 15 trở lên, cáp nối máy tính.
- Máy Windows cài [iTunes bản tải từ web Apple](https://www.apple.com/itunes/download/win64) và [Sideloadly](https://sideloadly.io/). Sideloadly cần thêm iCloud bản web, có liên kết trên trang của họ. Bản iTunes và iCloud lấy từ Microsoft Store không dùng được, hãy gỡ trước.
- File [GeoGuide.ipa](https://github.com/sangvominh/geoguide-audio-tour/releases/download/iphone/GeoGuide.ipa), tải về máy tính. Link này luôn là bản mới nhất đã đạt bài thử trên iPhone ảo.

Sideloadly không phải phần mềm của Apple và cần đăng nhập Apple ID để ký. Nên dùng một Apple ID phụ, không dùng tài khoản chính.

## Cài

1. Cắm iPhone vào máy tính, mở khóa và bấm **Tin cậy** (Trust).
2. Mở Sideloadly, kéo `GeoGuide.ipa` vào, nhập Apple ID rồi bấm **Start**. Nhập mật khẩu và mã xác nhận khi được hỏi.
3. Trên iPhone, vào **Cài đặt > Cài đặt chung > VPN & Quản lý thiết bị**, bấm vào Apple ID vừa dùng và chọn **Tin cậy**.
4. Từ iOS 16, vào **Cài đặt > Quyền riêng tư & Bảo mật > Chế độ nhà phát triển**, bật lên. iPhone sẽ khởi động lại.
5. Mở GeoGuide, chọn ngôn ngữ và cho phép dùng vị trí **Khi dùng ứng dụng**, để **Vị trí chính xác** bật.

## Cần biết

- Với Apple ID miễn phí, app dùng được 7 ngày. Sau đó cắm máy và làm lại bước 2, dữ liệu trong app vẫn còn nếu dùng cùng Apple ID. Mỗi iPhone giữ được tối đa 3 app cài kiểu này.
- Tài khoản Apple Developer (99 USD/năm) bỏ được giới hạn 7 ngày và cho phép gửi app cho người khác qua TestFlight.
- App vẫn tự đọc khi khóa màn hình. Nếu vuốt tắt hẳn app thì dừng.
- Nếu app báo thiếu giọng tiếng Việt: **Cài đặt > Trợ năng > Đọc & Nói > Giọng nói > Tiếng Việt**.
