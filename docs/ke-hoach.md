# Kế hoạch GeoGuide

Mỗi mục tiêu là một thứ khách thấy được, có cách đo và ngày nhắm tới. Làm lần lượt; đạt mục tiêu này mới sang mục tiêu sau. Nếu một ngày không còn khả thi thì ghi ngày mới kèm lý do ngay tại đây.

Phép đo chạy trên điện thoại ảo. Kết quả trên điện thoại thật được ghi riêng.

## Làm trước: cài đè bản mới

Bản Android mới cài đè được lên bản cũ và giữ dữ liệu. Mọi mục tiêu bên dưới đều cần khách cập nhật app.

- [ ] Bài thử cài bản mới đè lên bản đang có: số bản dựng tăng, các địa điểm đã lưu vẫn còn.
- [ ] Bản ở link tải được ký bằng khóa cố định, đúng dấu chứng thực ghi trong `android.yml`.

## 1. Đi tour bỏ túi (3/1/2027)

Khách bấm bắt đầu rồi cất điện thoại. App nói hướng đi và khoảng cách tới điểm kế, rồi tự kể chuyện khi tới nơi.

**Đạt khi:** điện thoại Android ảo đi hết tour trung tâm Sài Gòn với màn hình tắt, sau khi bấm bắt đầu thì không chạm lần nào, và mỗi điểm được đọc đúng một lần, đúng thứ tự.

| Ngày | Xong khi |
| --- | --- |
| 28/12 | Bài thử cài đè đạt |
| 29/12 | Android nhận vị trí và đọc khi màn hình tắt, có thông báo đang chạy và nút dừng; bài thử tắt màn hình đọc được một điểm |
| 30/12 | Sau mỗi điểm, app nói tên, hướng và khoảng cách của điểm kế, bằng tiếng Việt và tiếng Anh |
| 31/12 | Trên đường đi, app nhắc lại khi còn gần tới nơi và khi khách đi xa dần; không chen vào lời đang kể |
| 1/1 | Bài thử đi bộ liên tục giữa các điểm thay vì nhảy tới nơi, hết cả tour với màn hình tắt |
| 2/1 | Cũng bài đó khi mất mạng giữa đường; iPhone ảo đi được cùng tour |
| 3/1 | Ngày dự phòng, rồi phát hành |

## 2. "Tôi có 45 phút" (10/1/2027)

Khách chọn thời gian, app ghép một tour từ chỗ đang đứng.

**Đạt khi:** thử từ 5 điểm xuất phát, tổng thời gian đi bộ và nghe của tour nào cũng không vượt thời gian đã chọn. Nơi xuất phát quá xa thì app nói rõ thay vì ghép bừa.

## 3. Săn địa điểm (17/1/2027)

App đọc câu đố. Khách tự tìm tới nơi thì mở được câu chuyện và nhận con dấu.

**Đạt khi:** chơi hết một cuộc săn 6 điểm trên điện thoại ảo, và con dấu vẫn còn sau khi đóng app hoặc cập nhật.

## 4. Sài Gòn xưa và nay (24/1/2027)

Khách kéo để so ảnh xưa với ảnh nay tại chỗ đang đứng.

**Đạt khi:** có 10 địa điểm dùng ảnh thật, mỗi ảnh ghi nguồn và giấy phép cho dùng lại. Việc tìm ảnh bắt đầu sớm, vì đây là phần dễ trễ nhất.

## Điều kiện để gộp mọi thay đổi

- App vẫn tự đọc đúng nơi, kể cả khi mất mạng; các bài thử Android, iPhone và server liên quan đều đạt.
- Thông tin và vị trí mới phải có nguồn, không bịa.

## Việc chỉ Minh làm được

- Thêm khóa ký `ANDROID_SIGNING_KEY` vào GitHub, một lần duy nhất.

## Không làm

AI viết lời thuyết minh, tiếng bíp, bản đồ ngoại tuyến, mã Trial/Full, dữ liệu mẫu hoặc bịa.
