import XCTest

/// Listens at home: finds a place, hears its stories one after another and picks another one from the list.
final class StoriesTests: VisitorTestCase {
    func testListenFromAfar() throws {
        let palace = try XCTUnwrap(places.first { $0.name == "Dinh Độc Lập" })
        let titles = palace.stories.map { story in story.texts.first { $0.languageCode == "vi" }?.title ?? "" }
        let count = titles.count
        XCTAssertGreaterThan(count, 2)

        launchWithoutTour()
        waitFor("a distance to the nearest place") { shows("Gần nhất") }
        tap("Xem tất cả")
        let search = app.textFields.firstMatch
        waitFor("the list can be searched") { search.exists && search.isHittable }
        waitFor("the search field takes text") {
            // On a busy Mac a tap can be over before the field is ready; the visitor then taps again.
            search.tap()
            let end = Date(timeIntervalSinceNow: 10)
            while !hasFocus(search), Date() < end { Thread.sleep(forTimeInterval: 1) }
            return hasFocus(search)
        }
        search.typeText("Dinh")
        tapPlace(palace.name)

        waitFor("the first story is open") { shows("Chuyện 1/\(count)") }
        screenshot("13-story")
        tap("Nghe")
        waitFor("it is being read") { app.buttons["Dừng"].exists }
        Thread.sleep(forTimeInterval: 5)
        screenshot("14-story-read")
        waitFor("the second story follows by itself") {
            tryAgainIfAsked()
            return shows("Chuyện 2/\(count)") && app.buttons["Dừng"].exists
        }
        tap("Chuyện sau")
        waitFor("the visitor went on to the third story") { shows("Chuyện 3/\(count)") }

        let first = app.staticTexts["1. \(titles[0])"].firstMatch
        waitFor("the list of stories is below the text") {
            if first.exists && first.isHittable { return true }
            app.swipeUp()
            return false
        }
        screenshot("15-story-list")
        // While the app reads, the voice goes to the chosen story too. On a slow Mac all stories can be over by now;
        // then a tap only opens the story, and the visitor starts it.
        let isReading = app.buttons["Dừng"].exists
        first.tap()
        waitFor("the first story is open again") { shows("Chuyện 1/\(count)") }
        if !isReading { tap("Nghe") }
        waitFor("the chosen story is being read") { app.buttons["Dừng"].exists }
        tap("Dừng")
        waitFor("the visitor stopped it") { app.buttons["Nghe"].exists }
        tap("Quay lại")
    }

    private func hasFocus(_ field: XCUIElement) -> Bool { field.value(forKey: "hasKeyboardFocus") as? Bool ?? false }

    /// On a very busy Mac the voice of the virtual iPhone can fail to start within the 40 seconds the app gives it.
    /// The app then asks the visitor to try again, so do that. An app that never reads still fails the test.
    private func tryAgainIfAsked() {
        guard shows("Không đọc được địa điểm này. Hãy thử lại."), app.buttons["Nghe"].exists else { return }
        print("OK: the voice did not start, so the visitor tries again as the app asks")
        app.buttons["Nghe"].tap()
    }
}
