import XCTest

/// Listens at home: finds a place, hears its stories one after another and picks another one from the list.
final class StoriesTests: VisitorTestCase {
    func testListenFromAfar() throws {
        let palace = try XCTUnwrap(places.first { $0.name == "Dinh Độc Lập" })
        let titles = palace.stories.map { story in story.texts.first { $0.languageCode == "vi" }?.title ?? "" }
        let count = titles.count
        XCTAssertGreaterThan(count, 2)

        app.launch()
        waitFor("a distance to the nearest place") { shows("Gần nhất") }
        tap("Xem tất cả")
        let search = app.textFields.firstMatch
        waitFor("the list can be searched") { search.exists && search.isHittable }
        search.tap()
        search.typeText("Dinh")
        let place = app.staticTexts[palace.name].firstMatch
        waitFor("the palace was found") { place.exists && place.isHittable }
        place.tap()

        waitFor("the first story is open") { shows("Chuyện 1/\(count)") }
        screenshot("13-story")
        tap("Nghe")
        waitFor("it is being read") { app.buttons["Dừng"].exists }
        Thread.sleep(forTimeInterval: 5)
        screenshot("14-story-read")
        waitFor("the second story follows by itself") { shows("Chuyện 2/\(count)") && app.buttons["Dừng"].exists }
        tap("Chuyện sau")
        waitFor("the visitor went on to the third story") { shows("Chuyện 3/\(count)") }

        // The title on the page itself is the open story, so the first one is only in the list.
        let first = app.staticTexts[titles[0]].firstMatch
        waitFor("the list of stories is below the text") {
            if first.exists && first.isHittable { return true }
            app.swipeUp()
            return false
        }
        screenshot("15-story-list")
        first.tap()
        waitFor("the first story is open again") { shows("Chuyện 1/\(count)") && app.buttons["Dừng"].exists }
        tap("Dừng")
        waitFor("the visitor stopped it") { app.buttons["Nghe"].exists }
        tap("Quay lại")
    }
}
