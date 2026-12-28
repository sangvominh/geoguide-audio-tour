import CoreLocation
import XCTest

/// Uses the app as a visitor with 45 minutes does: choose the time, start the tour and walk to every stop.
final class BuiltTourTests: XCTestCase {
    private struct Place: Decodable {
        let name: String
        let latitude: Double
        let longitude: Double
    }

    private let app = XCUIApplication(bundleIdentifier: "com.geoguide.mobile")
    private var places: [Place] = []

    private var position = CLLocationCoordinate2D(latitude: 10.9, longitude: 106.6)

    override func setUpWithError() throws {
        continueAfterFailure = false
        let file = try XCTUnwrap(Bundle(for: Self.self).url(forResource: "poi-fallback", withExtension: "json"))
        places = try JSONDecoder().decode([Place].self, from: Data(contentsOf: file))
    }

    func testTourOf45Minutes() throws {
        app.launch()

        // Far from every place, the app says so.
        waitFor("a distance to the nearest place") { shows("Gần nhất") }
        openTours()
        tap("45 phút")
        waitFor("the app says that this is too far") { shows("Chỗ này quá xa") }
        screenshot("5-too-far")
        tap("Quay lại")

        // From the market, it makes a tour.
        let market = try XCTUnwrap(places.first { $0.name == "Chợ Bến Thành" })
        stand(at: market)
        waitFor("the phone is at the market") { shows("Gần nhất: \(market.name)") }
        openTours()
        tap("45 phút")
        waitFor("a tour was made") { shows("Tour 45 phút của bạn") }
        screenshot("6-tour-made")
        tap("Bắt đầu")
        waitFor("the tour started") { shows("Tour 45 phút của bạn") && !shows("Bạn có bao nhiêu thời gian?") }

        // It goes on where it was after the app was closed.
        waitFor("stop 1 was read") { nextStop?.number == 2 }
        app.terminate()
        app.launch()
        waitFor("the tour goes on after the app was closed") { nextStop?.number == 2 }
        screenshot("7-tour-goes-on")

        while let next = nextStop {
            stand(at: try XCTUnwrap(places.first { $0.name == next.name }, "'\(next.name)' is not a place"))
            waitFor("'\(next.name)' was read") { nextStop?.number != next.number && (nextStop != nil || isFinished) }
        }

        XCTAssertTrue(isFinished)
        screenshot("8-tour-finished")
    }

    private var isFinished: Bool { shows("Bạn đã đi hết tour.") }

    /// From "Điểm tiếp theo 2/4: Nhà thờ Đức Bà (440 m)".
    private var nextStop: (number: Int, name: String)? {
        let label = text("Điểm tiếp theo ")
        guard label.exists,
              let match = label.label.firstMatch(of: #/Điểm tiếp theo (\d+)\/\d+: (.+?)( \([\d.]+ k?m\))?$/#),
              let number = Int(match.1) else { return nil }
        return (number, String(match.2))
    }

    private func text(_ start: String) -> XCUIElement {
        app.staticTexts.matching(NSPredicate(format: "label BEGINSWITH %@", start)).firstMatch
    }

    private func shows(_ start: String) -> Bool { text(start).exists }

    private func openTours() {
        tap("Tour đi bộ")
        waitFor("the list of tours opened") { shows("Bạn có bao nhiêu thời gian?") }
    }

    private func tap(_ button: String) {
        let element = app.buttons[button].firstMatch
        waitFor("the button '\(button)'") { element.exists && element.isHittable }
        element.tap()
    }

    private func stand(at place: Place) {
        position = CLLocationCoordinate2D(latitude: place.latitude, longitude: place.longitude)
    }

    /// The virtual iPhone is slow, and a stop is only read when the one before is finished.
    private func waitFor(_ description: String, _ condition: () -> Bool) {
        let end = Date(timeIntervalSinceNow: 180)
        repeat {
            // Sent again and again, as a real GPS does. It must be a new location each time: the app ignores old ones.
            XCUIDevice.shared.location = XCUILocation(
                location: CLLocation(latitude: position.latitude, longitude: position.longitude))
            if condition() {
                print("OK: \(description)")
                return
            }
            Thread.sleep(forTimeInterval: 1)
        } while Date() < end

        screenshot("failed")
        print(app.debugDescription)
        XCTFail("Not seen: \(description)")
    }

    private func screenshot(_ name: String) {
        guard let folder = ProcessInfo.processInfo.environment["SCREENSHOTS"] else { return }
        try? XCUIScreen.main.screenshot().pngRepresentation.write(to: URL(fileURLWithPath: "\(folder)/\(name).png"))
    }
}
