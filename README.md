# GeoGuide

Khách đi tới gần một địa điểm, điện thoại tự đọc lời giới thiệu của nơi đó, kể cả khi không có mạng.

## Dùng ngay

- **Trang web** cho quản trị viên và chủ quán: https://geoguide-cms.onrender.com. Khi lâu không có ai dùng, lần mở đầu có thể mất khoảng một phút.
- **App Android** (Android 5.0 trở lên, máy 64-bit): [tải geoguide.apk](https://github.com/sangvominh/geoguide-audio-tour/releases/download/android/geoguide.apk) ngay trên điện thoại rồi mở file để cài, không cần đăng nhập. Link này luôn là bản mới nhất đã đạt bài thử trên điện thoại ảo. Trang [phát hành](https://github.com/sangvominh/geoguide-audio-tour/releases/tag/android) ghi rõ bản đó cài đè được hay phải gỡ bản cũ trước.
- **App iPhone** (iOS 15 trở lên): [tải GeoGuide.ipa](https://github.com/sangvominh/geoguide-audio-tour/releases/download/iphone/GeoGuide.ipa) về máy tính. Apple bắt buộc ký app trước khi cài; [docs/cai-iphone.md](docs/cai-iphone.md) hướng dẫn cách làm miễn phí trên Windows.

Lần đầu mở app, chọn ngôn ngữ, cho phép dùng vị trí và để app tải dữ liệu khi còn mạng. Nếu app báo điện thoại chưa có giọng đọc, bấm **Tải giọng** trong thông báo đó.

Dữ liệu ban đầu có 36 địa điểm thật ở TP.HCM và 7 tour. 32 nơi có chuyện kể ngắn bằng tiếng Việt và tiếng Anh, chuyện nào cũng ghi nguồn. Vị trí lấy từ OpenStreetMap và cẩm nang Michelin, chưa được kiểm tra tại chỗ.

## Ai dùng, làm gì

| Người dùng | Ở đâu | Làm được gì |
| --- | --- | --- |
| Khách | App Android, iPhone | Xem bản đồ và danh sách địa điểm, nghe tự động khi tới gần, bấm để nghe hoặc quét mã QR tại địa điểm, đi theo một tour hoặc để app ghép tour 30, 45, 90 phút từ chỗ đang đứng, chọn tiếng Việt hoặc tiếng Anh |
| Chủ quán | Trang web | Đăng ký tài khoản, gửi địa điểm của mình, sửa rồi chờ duyệt lại |
| Quản trị viên | Trang web | Duyệt địa điểm, viết lời thuyết minh, tạo tour, in mã QR, xem thống kê lượt nghe, đặt lại mật khẩu và khóa tài khoản chủ quán |

## Mã nguồn

```
src/GeoGuide.Shared   Phần app và server dùng chung: dữ liệu trao đổi và luật tự đọc
src/GeoGuide.Cms      Server: trang web quản trị, trang chủ quán, API cho app (ASP.NET Core, PostgreSQL)
src/GeoGuide.Mobile   App Android và iPhone (.NET MAUI); phần riêng từng máy ở `Platforms`
tests/GeoGuide.Tests      Test cho luật tự đọc và server
tests/android-emulator    Kiểm tra app thật trên điện thoại Android ảo
tests/ios-simulator       Kiểm tra app thật trên iPhone ảo
docs/ke-hoach.md      Mục tiêu đang làm và cách tự đo
docs/trien-khai.md    Cách đưa server lên mạng và tạo file cài đặt cho điện thoại
docs/cai-iphone.md    Cách cài app lên iPhone từ máy Windows
```

Muốn sửa phần nào thì mở:

| Phần | Nơi sửa |
| --- | --- |
| Khi nào thì tự đọc | `src/GeoGuide.Shared/AutoPlayRule.cs` |
| Chọn ngôn ngữ, chọn lời đọc | `src/GeoGuide.Shared/Narration.cs` |
| Dữ liệu app nhận và gửi | `src/GeoGuide.Shared/ApiContracts.cs` |
| Màn hình bản đồ | `src/GeoGuide.Mobile/Features/Map` |
| Màn hình nghe chuyện | `src/GeoGuide.Mobile/Features/Places` |
| Màu, chữ, kiểu nút, biểu tượng của app | `src/GeoGuide.Mobile/Resources/Styles`, `src/GeoGuide.Mobile/Controls` |
| Tour | `src/GeoGuide.Shared/TourWalk.cs`, `src/GeoGuide.Shared/TourPlanner.cs`, `src/GeoGuide.Mobile/Features/Tours` |
| Chỉ đường theo phố | `src/GeoGuide.Shared/StreetMap.cs`, `src/GeoGuide.Shared/WalkRoute.cs`, `src/GeoGuide.Shared/TourDirections.cs`, `tools/streets` |
| Con dấu, sổ hành trình | `src/GeoGuide.Shared/StampAlbum.cs`, `src/GeoGuide.Mobile/Features/Stamps` |
| Quét mã QR trong app | `src/GeoGuide.Mobile/Features/Scan`, `src/GeoGuide.Mobile/Features/Map/MapPage.Scan.cs` |
| Trang web mở ra từ mã QR | `src/GeoGuide.Cms/Controllers/PlaceController.cs`, `src/GeoGuide.Cms/Views/Place` |
| Chọn chuyện, tách câu | `src/GeoGuide.Shared/Story.cs`, `src/GeoGuide.Shared/Sentences.cs` |
| Đọc thành tiếng | `src/GeoGuide.Mobile/Features/Narration` |
| Tải và lưu dữ liệu trên máy | `src/GeoGuide.Mobile/Features/Sync` |
| Trang quản trị, trang chủ quán | `src/GeoGuide.Cms/Controllers/Admin`, `src/GeoGuide.Cms/Controllers/Seller` |
| Địa điểm ban đầu | `src/GeoGuide.Cms/Data/Seed` |

## Tính năng tự đọc hoạt động thế nào

1. App tải mọi địa điểm đang hiện cùng lời thuyết minh rồi lưu vào máy. Khi mất mạng, app dùng bản đã lưu.
2. App nhận vị trí GPS khoảng 3 giây một lần.
3. Khách ở trong bán kính của một địa điểm đủ 8 giây thì app bắt đầu đọc. Nếu có nhiều nơi, app chọn nơi gần nhất.
4. App không ngắt lời đang đọc. Mỗi nơi chỉ đọc lại sau khi khách đã rời đi và hết thời gian chờ.
5. App báo lượt nghe về server. Lượt nghe lúc mất mạng được gửi sau.

## Tour hoạt động thế nào

1. Quản trị viên chọn các địa điểm và thứ tự ở mục **Tour**. Tour cần ít nhất 2 địa điểm đang hiện.
2. Khách bấm **Tour đi bộ** trên bản đồ rồi chọn một tour. App chỉ còn hiện và tự đọc các điểm của tour đó, kèm số thứ tự và đường đi theo phố.
3. App chỉ đường bằng giọng nói theo phố thật, từng chỗ rẽ một, báo khi sắp tới và tìm đường mới khi khách đi lệch. Không nghe rõ thì bấm nút loa để nghe lại. Khi khách còn ở xa hoặc ngoài vùng có dữ liệu đường (900 m quanh các địa điểm), app chỉ nói hướng và khoảng cách. Tới nơi thì app đọc rồi chuyển sang điểm sau, nên khách có thể cất điện thoại. Khách có thể bỏ qua một điểm hoặc đi khác thứ tự.
4. Tour dùng được khi mất mạng. Đóng app rồi mở lại vẫn đi tiếp từ điểm đang dở.
5. Trong **Tour đi bộ**, khách chọn 30, 45 hoặc 90 phút để app ghép tour từ chỗ đang đứng, qua nhiều địa điểm nhất mà vẫn kịp giờ. App tính đi bộ 4 km/giờ, thời gian nghe và 2 phút dừng xem ở mỗi điểm. Quãng đường đo theo phố thật; ở chỗ không có dữ liệu đường thì lấy khoảng cách thẳng nhân 1,7. Nơi quá xa hoặc ở bên kia sông Sài Gòn thì app báo, không ghép tour.

## Con dấu hoạt động thế nào

1. Nghe hết lời giới thiệu của một nơi thì khách nhận con dấu của nơi đó, kể cả khi nghe từ xa. Bấm dừng giữa chừng thì chưa có.
2. Con dấu ghi rõ nghe tại nơi hay nghe từ xa. Nghe lại khi đứng tại nơi, con dấu được đóng mới.
3. Con dấu chỉ nằm trên điện thoại của khách. Mất mạng, đóng app hoặc cập nhật app không làm mất; gỡ app thì mất.
4. Nơi mới tự có con dấu, hình vẽ theo loại địa điểm. Vài nơi nổi tiếng có hình riêng trong `StampPictures.cs`.

## Mã QR

Quản trị viên in mã ở **Địa điểm > In mã QR** rồi đặt tại địa điểm. Mã chứa địa chỉ `https://<server>/p/<mã địa điểm>`.

- Quét bằng nút **Quét QR** trong app: app đọc ngay, không cần GPS. Nếu máy đã lưu địa điểm thì cũng không cần mạng.
- Quét bằng máy ảnh của điện thoại: trang web của địa điểm mở ra, có nút nghe ngay trên web, và trên Android có thêm nút mở app.

Mã đã in vẫn dùng được trong app khi đổi server, nhưng trang web thì không, vì địa chỉ trong mã là của server cũ.

## Giới hạn hiện tại

App vẫn tự đọc khi tắt màn hình hoặc đang dùng app khác, miễn là chưa vuốt tắt app. Trên Android, thông báo của GeoGuide có nút **Dừng**. Hình bản đồ nền cần mạng. Điện thoại cần có giọng đọc của ngôn ngữ đã chọn.

## Chạy trên máy

Cần .NET 10 và PostgreSQL ở `localhost` (tài khoản `postgres`, mật khẩu `1234`).

```
dotnet run --project src/GeoGuide.Cms --launch-profile http
dotnet test tests/GeoGuide.Tests
```

Lệnh đầu mở trang web ở http://localhost:5005, tự tạo bảng và các địa điểm ban đầu. Đăng nhập bằng `admin@geoguide.local`, mật khẩu nằm trong `src/GeoGuide.Cms/appsettings.Development.json`.

Không cần cài công cụ Android: mỗi khi mã của app thay đổi, GitHub Actions tạo file APK và chạy thử trên điện thoại ảo. Bản trên `develop` đạt bài thử thì thay cho file ở link tải.

## Đưa bản mới lên mạng

Nhánh chính để làm việc là `develop`. Khi mã được gộp vào nhánh này, Render tự cập nhật server. Cách tạo server từ đầu, đổi địa chỉ server và thử trước khi dùng nằm trong [docs/trien-khai.md](docs/trien-khai.md).
