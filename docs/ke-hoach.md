# Kế hoạch GeoGuide

Đích đến: khách đi tới gần một địa điểm, điện thoại tự đọc lời giới thiệu một cách đáng tin, kể cả khi không có mạng, trên Android và iPhone.

Làm lần lượt từng mục tiêu. Một mục tiêu chỉ tính là đạt khi phép đo của nó đạt trên `develop`. Phép đo chạy trên điện thoại ảo; kết quả trên điện thoại thật được ghi riêng.

## 1. Cập nhật dễ (đang làm)

Bản Android mới cài đè được lên bản cũ và giữ dữ liệu, không phải gỡ app.

Đo bằng workflow **Android app**:

- [ ] Bài thử cài bản cho điện thoại đè lên bản đang có, số bản dựng tăng và các địa điểm đã lưu vẫn còn.
- [ ] Bản ở link tải được ký bằng khóa cố định, đúng dấu chứng thực ghi trong `android.yml`.

## 2. Đọc đáng tin

App đọc đúng mọi địa điểm trên đường đi thử, mỗi nơi một lần, đúng thứ tự.

- [ ] Đi qua mọi địa điểm của cả hai tour theo đường đi bộ, không nhảy cóc: Android và iPhone ảo đều đọc đủ, không đọc nhầm nơi.
- [ ] Android vẫn đọc khi khóa màn hình. Hiện nay chưa có: app phải đang mở và màn hình phải sáng.
- [ ] iPhone vẫn đọc khi khóa màn hình. Đã đạt khi app khác đang mở phía trước, chưa thử lúc khóa.
- [ ] Mất mạng giữa đường vẫn đọc đủ, trên cả hai máy.
- [ ] Server ngủ và mất một phút mới trả lời: app vẫn mở ngay và đọc bằng dữ liệu đã lưu.

## 3. Dễ dùng ngay lần đầu

Người mới mở app là nghe được địa điểm đầu tiên mà không cần hướng dẫn.

- [ ] Bài thử cài mới, chỉ bấm những nút app đưa ra, nghe được địa điểm đầu tiên sau nhiều nhất 4 lần chạm, không tính lúc chờ tải giọng đọc.
- [ ] Mỗi thứ còn thiếu (quyền vị trí, GPS, giọng đọc, dữ liệu, âm lượng) đều có thông báo và một nút để sửa.
- [ ] Người ở xa mọi địa điểm vẫn nghe thử được một nơi ngay từ màn hình đầu.

## 4. Nội dung thật

Mỗi địa điểm có vị trí và lời giới thiệu đã đối chiếu nguồn, không bịa.

- [ ] Mỗi địa điểm có ít nhất một nguồn cho vị trí và một nguồn cho từng thông tin trong lời giới thiệu, ghi trong `PoiSeedData.cs` và `PoiContentSeedData.cs`.
- [ ] Vị trí từ hai nguồn độc lập lệch nhau ít hơn bán kính tự đọc. Nơi nào không đối chiếu được thì ẩn khỏi app.
- [ ] Bản tiếng Việt và tiếng Anh nói cùng một nội dung.

## Việc chỉ Minh làm được

- Thêm khóa ký `ANDROID_SIGNING_KEY` vào GitHub (mục tiêu 1).

## Không làm

AI viết lời thuyết minh, tiếng bíp, bản đồ ngoại tuyến, mã Trial/Full, dữ liệu mẫu hoặc bịa.
