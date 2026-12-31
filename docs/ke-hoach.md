# Kế hoạch GeoGuide

Đích đến: khách nghe chuyện thật của Sài Gòn ngay tại nơi nó xảy ra. Tới gần một địa điểm, điện thoại tự kể, kể cả khi tắt màn hình hoặc không có mạng, trên Android và iPhone.

Mỗi mục tiêu là một thứ khách thấy được, có cách đo và ngày nhắm tới. Các mục tiêu được làm song song. Hạn chung là **tối 31/12/2026**: có bản hoàn chỉnh cho Android và iPhone để cài và trải nghiệm. Nếu một ngày không còn khả thi thì ghi ngày mới kèm lý do ngay tại đây.

Mỗi tính năng phải chạy trên cả Android và iPhone trong đúng ngày của nó. Phép đo chạy trên điện thoại Android ảo và iPhone ảo; kết quả trên điện thoại thật được ghi riêng.

## Lịch

| Ngày | Tính năng, trên cả Android và iPhone | Mục tiêu |
| --- | --- | --- |
| 28/12 | Con dấu cho từng địa điểm và sổ hành trình (xong) | Con dấu |
| | Bản Android mới cài đè được lên bản cũ (xong) | Nền tảng |
| | Tự đọc khi màn hình tắt; Android có thông báo đang chạy và nút dừng (xong) | Tour bỏ túi |
| | App nói tên, hướng và khoảng cách của điểm kế, nhắc khi sắp tới hoặc đi xa dần (xong) | Tour bỏ túi |
| | "Tôi có 45 phút": chọn 30, 45 hoặc 90 phút (xong) | Tôi có 45 phút |
| | Ảnh xưa và nay (xong) | Sài Gòn xưa và nay |
| | Chuyện ngắn có nhãn nguồn, màn hình nghe chuyện (xong) | Chuyện thật |
| 29/12 | Tour trung tâm bảy điểm; bài thử đi bộ liên tục hết cả tour với màn hình tắt, có đoạn mất mạng (xong) | Tour bỏ túi |
| | Một lượt iPhone ảo trên `develop` đạt đủ mọi bài cùng lúc (xong) | Tất cả |
| | Chuyện mở đầu bằng "Đây là…" thay cho "Bạn đang ở…", để nghe ở nhà cũng đúng (xong) | Chuyện thật |
| 30/12 | Chuyện đầu tiên đọc ngay lúc mở app; ảnh thật trên thẻ địa điểm (xong) | Giao diện |
| | Đi qua app như người mới trên cả hai điện thoại ảo, sửa chỗ khó hiểu hoặc giật (xong) | Giao diện |
| | Nghe cả tour ngay tại nhà: ở xa, chuyện của từng điểm tự nối nhau (xong) | Chuyện thật |
| | Đủ 10 nơi ở trung tâm có từ 3 chuyện thật trở lên, 55 chuyện tất cả (xong) | Chuyện thật |
| | Mọi thứ đã gộp vào `develop`, từ đây chỉ sửa lỗi (xong) | Tất cả |
| 31/12 | Thử tổng lần cuối trên bản sẽ phát hành (xong) | Tất cả |
| | Trước 18:00: file cài Android và iPhone ở link cố định, kèm lộ trình ngắn để trải nghiệm từng tính năng (xong) | Tất cả |

## Đợt tiếp theo (từ 31/12)

Minh muốn làm tiếp hết tốc lực, có lượt là làm ngay. Bốn việc chạy song song, gộp vào `develop` theo đợt khi đạt trên cả hai điện thoại ảo:

| Việc | Mục tiêu | Dự kiến |
| --- | --- | --- |
| Chỉ đường theo phố thật: app nói rẽ vào phố nào, đi bao xa, báo khi đi lệch; bản đồ vẽ đúng đường đi | Tour bỏ túi | xong 31/12 |
| Tour 30, 45, 90 phút tính bằng quãng đường thật, để ghép được nhiều điểm hơn mà vẫn kịp giờ | Tôi có 45 phút | xong 31/12 |
| Thêm bảy nơi mới, mỗi nơi có từ 3 chuyện thật, 99 chuyện tất cả | Chuyện thật | xong 31/12 |
| Ảnh xưa và nay từ 5 lên 10 nơi | Sài Gòn xưa và nay | xong 31/12 |
| Đứng trên vỉa hè trước mọi nơi đều được nghe; bản đồ đi theo khách; độ dài tour tính theo phố | Tour bỏ túi | xong 31/12 |
| Nút loa để nghe lại chỉ đường khi phố ồn | Tour bỏ túi | 1/1 |
| Thêm bốn tour có sẵn: khách sạn xưa và phóng viên, Chợ Lớn, Tân Định tới Xá Lợi, Thảo Cầm Viên tới chùa Ngọc Hoàng | Tour bỏ túi | xong 31/12 |
| Soi lại và làm đẹp từng màn hình | Giao diện | 2/1 |

**iPhone (29/12):** bản dựng 63 trên `develop` đạt cả ba phần và đã có ở link cố định; phần chạm phải chạy lại một lần vì máy Mac không tải được công cụ. Màn hình đen chỉ gặp trên iPhone ảo khi Xcode tắt rồi mở lại app ngay (4 trong 95 lần; 0 trong 25 lần mở bằng biểu tượng): lệnh mở đến khi app cũ chưa thoát hẳn. Về màn hình chính rồi mở lại là hết. Bài thử chờ một lúc trước khi mở lại. Chưa thử trên iPhone thật. Bản dựng 79 (cùng mã với Android 100) đạt cả ba phần ngay lần đầu và có đủ mọi tính năng, kể cả nghe cả tour tại nhà và đi hết tour bảy điểm khi khóa máy.

## Nền tảng: cài đè bản mới

Bản Android mới cài đè được lên bản cũ và giữ dữ liệu.

- [x] Bài thử cài bản mới đè lên bản đang có: số bản dựng tăng, các địa điểm đã lưu vẫn còn.
- [x] Bản ở link tải được ký bằng khóa cố định, đúng dấu chứng thực ghi trong `android.yml`.

iPhone cài bản mới qua Sideloadly theo [cai-iphone.md](cai-iphone.md).

## Các mục tiêu

### Chuyện thật của Sài Gòn (31/12/2026), mục tiêu chính

Mỗi nơi có 3 đến 5 chuyện ngắn về lịch sử, kiến trúc và con người, kèm ảnh xưa và nay. Nội dung lấy từ nguồn tìm được (trang chính thức, báo, sách, bản đồ), không bịa; khách mở được nguồn ngay trong app.

**Đạt khi:** có khoảng 10 nơi ở trung tâm như vậy, mọi thông tin đều có trong nguồn đi kèm; trên cả hai điện thoại ảo, khách nghe hết chuyện ở một nơi, sang nơi kế và nghe tiếp khi mất mạng.

### Tour bỏ túi (31/12/2026)

Khách bấm bắt đầu rồi cất điện thoại. App chỉ đường tới điểm kế, rồi tự kể chuyện khi tới nơi.

Đường phố quanh các địa điểm lấy từ OpenStreetMap và nằm sẵn trong app (`streets.json`), nên chỉ đường được cả khi mất mạng. Khi có địa điểm mới trong `poi-fallback.json`, GitHub tự tải dữ liệu đường (lượt chạy "Street data"); lấy file đó về rồi chạy `tools/streets/make.py`. Ở chỗ không có dữ liệu đường, app nói hướng và khoảng cách như trước.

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

### Giao diện (31/12/2026)

Mọi màn hình cùng một phong cách, đẹp và mượt, người mới hiểu ngay.

**Đạt khi:** đi qua app như người mới từ lần mở đầu trên cả hai điện thoại ảo, chụp lại từng màn hình, và đã sửa mọi chỗ khó hiểu, vỡ chữ hoặc giật.

## Điều kiện để gộp mọi thay đổi

- App vẫn tự đọc đúng nơi, kể cả khi mất mạng; các bài thử Android, iPhone và server liên quan đều đạt.
- Thông tin và vị trí mới phải có nguồn, không bịa.

## Việc chỉ Minh làm được

Hiện không có.

## Không làm

AI viết lời thuyết minh, tiếng bíp, bản đồ ngoại tuyến, mã Trial/Full, dữ liệu mẫu hoặc bịa, câu chuyện và nhân vật hư cấu, săn câu đố.
