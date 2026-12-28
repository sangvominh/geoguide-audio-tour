# Kế hoạch GeoGuide

Mỗi mục tiêu là một thứ khách thấy được, có cách đo và ngày nhắm tới. Các mục tiêu được làm song song. Hạn chung là **tối 31/12/2026**: có bản hoàn chỉnh cho Android và iPhone để cài và trải nghiệm. Nếu một ngày không còn khả thi thì ghi ngày mới kèm lý do ngay tại đây.

Mỗi tính năng phải chạy trên cả Android và iPhone trong đúng ngày của nó. Phép đo chạy trên điện thoại Android ảo và iPhone ảo; kết quả trên điện thoại thật được ghi riêng.

## Lịch

| Ngày | Tính năng, trên cả Android và iPhone | Mục tiêu |
| --- | --- | --- |
| 28/12 | Con dấu cho từng địa điểm và sổ hành trình | Con dấu |
| | Bản Android mới cài đè được lên bản cũ | Nền tảng |
| 29/12 | Tự đọc khi màn hình tắt; Android có thông báo đang chạy và nút dừng | Tour bỏ túi |
| | Sau mỗi điểm, app nói tên, hướng và khoảng cách của điểm kế, bằng tiếng Việt và tiếng Anh | Tour bỏ túi |
| | "Tôi có 45 phút": chọn 30, 45 hoặc 90 phút | Tôi có 45 phút |
| 30/12 | App nhắc khi sắp tới nơi, và khi đi xa dần nếu còn thời gian; không chen vào lời đang kể | Tour bỏ túi |
| | Ảnh xưa và nay cho 5 địa điểm đầu | Sài Gòn xưa và nay |
| | Thêm địa điểm thật; mỗi địa điểm hiện nhãn nguồn nội dung trong app | Nội dung thật |
| | Cuối ngày: mọi thứ đã gộp vào `develop`, sau đó chỉ sửa lỗi | Tất cả |
| 31/12 | Bài thử đi bộ liên tục hết cả tour với màn hình tắt, có đoạn mất mạng giữa đường; thử mọi tính năng cùng nhau | Tất cả |
| | Trước 18:00: file cài Android và iPhone ở link cố định, kèm lộ trình ngắn để trải nghiệm từng tính năng | Tất cả |

## Nền tảng: cài đè bản mới

Bản Android mới cài đè được lên bản cũ và giữ dữ liệu.

- [ ] Bài thử cài bản mới đè lên bản đang có: số bản dựng tăng, các địa điểm đã lưu vẫn còn.
- [ ] Bản ở link tải được ký bằng khóa cố định, đúng dấu chứng thực ghi trong `android.yml`.

iPhone cài bản mới qua Sideloadly theo [cai-iphone.md](cai-iphone.md).

## Các mục tiêu

### Tour bỏ túi (31/12/2026)

Khách bấm bắt đầu rồi cất điện thoại. App nói hướng đi và khoảng cách tới điểm kế, rồi tự kể chuyện khi tới nơi.

**Đạt khi:** điện thoại Android ảo và iPhone ảo đi hết tour trung tâm Sài Gòn với màn hình tắt, sau khi bấm bắt đầu thì không chạm lần nào, và mỗi điểm được đọc đúng một lần, đúng thứ tự.

### "Tôi có 45 phút" (31/12/2026)

Khách chọn thời gian, app ghép một tour từ chỗ đang đứng.

**Đạt khi:** thử từ 5 điểm xuất phát, tổng thời gian đi bộ và nghe của tour nào cũng không vượt thời gian đã chọn. Nơi xuất phát quá xa thì app nói rõ thay vì ghép bừa.

### Con dấu và sổ hành trình (31/12/2026)

Khách nghe trọn một địa điểm thì nhận con dấu của nơi đó và xem lại trong sổ hành trình.

**Đạt khi:** trên cả hai điện thoại ảo, con dấu vẫn còn sau khi đóng app hoặc cập nhật.

### Sài Gòn xưa và nay (31/12/2026)

Khách kéo để so ảnh xưa với ảnh nay tại chỗ đang đứng.

**Đạt khi:** có 5 địa điểm dùng ảnh thật (10 địa điểm vào 24/1/2027), mỗi ảnh ghi nguồn và giấy phép cho dùng lại.

### Nội dung thật, có nguồn (30/12/2026)

Địa điểm và lời giới thiệu lấy từ nguồn tìm được (bản đồ, trang chính thức, báo, blog), không bịa. Khách thấy nguồn ngay trong app.

**Đạt khi:** mọi địa điểm đang hiện đều có nhãn nguồn mở được, và mọi thông tin trong lời giới thiệu đều có trong nguồn đó.

## Điều kiện để gộp mọi thay đổi

- App vẫn tự đọc đúng nơi, kể cả khi mất mạng; các bài thử Android, iPhone và server liên quan đều đạt.
- Thông tin và vị trí mới phải có nguồn, không bịa.

## Việc chỉ Minh làm được

Hiện không có.

## Không làm

AI viết lời thuyết minh, tiếng bíp, bản đồ ngoại tuyến, mã Trial/Full, dữ liệu mẫu hoặc bịa, câu chuyện và nhân vật hư cấu.
