import CoreLocation
import XCTest

/// Closes apps and opens them again at once, many times, and writes down the size of the window each time.
/// GeoGuide is compared with apps that come with the iPhone, to tell a fault of the app from one of the virtual iPhone.
final class RestartTests: VisitorTestCase {
    private let home = XCUIApplication(bundleIdentifier: "com.apple.springboard")
    private var market = CLLocationCoordinate2D()

    func testRestartAtOnce() throws {
        // As in the test that failed: a tour is running and the app is speaking while it gets closed.
        app.launch()
        let place = try XCTUnwrap(places.first { $0.name == "Chợ Bến Thành" })
        market = CLLocationCoordinate2D(latitude: place.latitude, longitude: place.longitude)
        stand(at: place)
        waitFor("the phone is at the market") { shows("Gần nhất: \(place.name)") }
        tap("Tour đi bộ")
        waitFor("the list of tours opened") { shows("Bạn có bao nhiêu thời gian?") }
        tap("45 phút")
        waitFor("a tour was made") { shows("Tour 45 phút của bạn") }
        tap("Bắt đầu")
        waitFor("the tour started") { shows("Tour 45 phút của bạn") && !shows("Bạn có bao nhiêu thời gian?") }

        // From here on every restart is only written down, so that one bad restart does not hide the next.
        continueAfterFailure = true
        note("GeoGuide", "before", 0, app, Date())

        let settings = XCUIApplication(bundleIdentifier: "com.apple.Preferences")
        let maps = XCUIApplication(bundleIdentifier: "com.apple.Maps")
        settings.launch()
        maps.launch()
        app.launch()

        let end = Date(timeIntervalSinceNow: 45 * 60)
        var round = 1
        while Date() < end && round <= 25 {
            restart("GeoGuide", "xcode", round, app) { self.app.launch() }
            restart("Settings", "xcode", round, settings) { settings.launch() }
            restart("GeoGuide", "icon", round, app) { self.tapIcon() }
            restart("Maps", "xcode", round, maps) { maps.launch() }
            round += 1
        }
        print("RESTART finished after \(round - 1) rounds")
    }

    private func restart(_ name: String, _ way: String, _ round: Int, _ target: XCUIApplication, _ open: () -> Void) {
        // The app must be in front and busy before it gets closed.
        target.activate()
        sendPosition()
        Thread.sleep(forTimeInterval: 5)
        sendPosition()

        target.terminate()
        let start = Date()
        open()
        _ = target.wait(for: .runningForeground, timeout: 60)
        note(name, way, round, target, start)
    }

    /// Opens GeoGuide as a person does, without Xcode.
    private func tapIcon() {
        let icon = home.icons["GeoGuide"].firstMatch
        _ = icon.waitForExistence(timeout: 20)
        for _ in 0..<3 where !icon.isHittable { home.swipeLeft() }
        if icon.isHittable { icon.tap() } else { print("RESTART icon not found") }
    }

    private func note(_ name: String, _ way: String, _ round: Int, _ target: XCUIApplication, _ start: Date) {
        _ = target.windows.firstMatch.waitForExistence(timeout: 30)
        for wait in [0.0, 8.0] {
            Thread.sleep(forTimeInterval: wait)
            sendPosition()
            let window = target.windows.firstMatch
            let size = window.exists ? "\(window.frame.width)x\(window.frame.height)" : "none"
            let button = target.buttons.firstMatch
            let picture = "\(name)-\(way)-\(round)-\(Int(wait))"
            screenshot(picture)
            print("RESTART \(picture) window=\(size) home=\(home.frame.width)x\(home.frame.height)"
                + " state=\(target.state.rawValue) tappable=\(button.exists && button.isHittable)"
                + " after=\(String(format: "%.1f", Date().timeIntervalSince(start)))s")
        }
    }

    private func sendPosition() {
        XCUIDevice.shared.location = XCUILocation(
            location: CLLocation(latitude: market.latitude, longitude: market.longitude))
    }
}
