import XCTest

/// Drags the line between the old and the recent photo of a place all the way to both sides.
final class ComparePhotosTests: VisitorTestCase {
    private let then = "Khoảng 1895"
    private let now = "2011"

    func testDragBetweenOldAndRecentPhoto() throws {
        let cathedral = try XCTUnwrap(places.first { $0.name == "Nhà thờ Đức Bà" })
        stand(at: cathedral)
        app.launch()
        waitFor("the phone is at the cathedral") { shows("Gần nhất: \(cathedral.name)") }

        let place = app.staticTexts[cathedral.name].firstMatch
        waitFor("the cathedral is in the list") { place.exists && place.isHittable }
        place.tap()
        let compare = app.buttons["So ảnh xưa và nay"].firstMatch
        waitFor("its page opened") { app.buttons["Quay lại"].exists }
        waitFor("its page offers two photos below the story") {
            if compare.exists && compare.isHittable { return true }
            app.swipeUp()
            return false
        }
        screenshot("9-place-with-photos")

        compare.tap()
        waitFor("both photos are shown") { photos.exists && photosShow(then, now) }
        Thread.sleep(forTimeInterval: 4)
        screenshot("10-photos")

        drag(from: 0.5, to: 0.98)
        waitFor("only the old photo is left") { photosShow(then) && !photosShow(then, now) }
        screenshot("11-old-photo")

        drag(from: 0.95, to: 0.02)
        waitFor("only the recent photo is left") { photosShow(now) && !photosShow(then, now) }
        screenshot("12-recent-photo")
    }

    /// The photos say aloud which of them can be seen.
    private var photos: XCUIElement {
        app.descendants(matching: .any).matching(NSPredicate(format: "label BEGINSWITH %@", "Đang hiện ảnh: ")).firstMatch
    }

    private func photosShow(_ years: String...) -> Bool {
        let label = photos.exists ? photos.label : ""
        return years.allSatisfy { label.contains($0) }
    }

    private func drag(from start: Double, to end: Double) {
        photos.coordinate(withNormalizedOffset: CGVector(dx: start, dy: 0.5))
            .press(forDuration: 0.1, thenDragTo: photos.coordinate(withNormalizedOffset: CGVector(dx: end, dy: 0.5)))
    }
}
