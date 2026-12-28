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
        let settings = XCUIApplication(bundleIdentifier: "com.apple.Preferences")
        settings.launch()
        let width = home.frame.width

        let end = Date(timeIntervalSinceNow: 75 * 60)
        var round = 1
        while Date() < end {
            restart("GeoGuide", "xcode", round, app, width) { self.app.launch() }
            restart("Settings", "xcode", round, settings, width) { settings.launch() }
            restart("GeoGuide", "icon", round, app, width) { self.tapIcon() }
            round += 1
        }
        print("RESTART finished after \(round - 1) rounds")
    }

    private func restart(
        _ name: String, _ way: String, _ round: Int, _ target: XCUIApplication, _ width: CGFloat, _ open: () -> Void) {
        // The app must be in front and busy before it gets closed.
        target.activate()
        sendPosition()
        Thread.sleep(forTimeInterval: 4)
        sendPosition()

        target.terminate()
        let start = Date()
        open()
        _ = target.wait(for: .runningForeground, timeout: 40)
        _ = target.windows.firstMatch.waitForExistence(timeout: 30)
        Thread.sleep(forTimeInterval: 3)
        let good = write("RESTART \(name)-\(way)-\(round)", target, width, start)
        if good && round % 8 != 1 { return }

        // run.sh takes a picture and, for a bad start, saves what the system said about it.
        print("LOOK \(good ? "good" : "BAD") \(name)-\(way)-\(round)")
        Thread.sleep(forTimeInterval: good ? 5 : 45)
        if good { return }
        _ = write("BAD later", target, width, start)

        // What a visitor would do: go to the home screen and come back.
        XCUIDevice.shared.press(.home)
        Thread.sleep(forTimeInterval: 4)
        target.activate()
        Thread.sleep(forTimeInterval: 6)
        _ = write("BAD after coming back", target, width, start)
        print("LOOK BAD \(name)-\(way)-\(round)-back")
        Thread.sleep(forTimeInterval: 20)
    }

    private func write(_ title: String, _ target: XCUIApplication, _ width: CGFloat, _ start: Date) -> Bool {
        let window = target.windows.firstMatch
        let size = window.exists ? "\(window.frame.width)x\(window.frame.height)" : "none"
        let good = window.exists && window.frame.width == width
        print("\(title) window=\(size) state=\(target.state.rawValue) good=\(good)"
            + " after=\(String(format: "%.1f", Date().timeIntervalSince(start)))s")
        return good
    }

    /// Opens GeoGuide as a person does, without Xcode.
    private func tapIcon() {
        let icon = home.icons["GeoGuide"].firstMatch
        _ = icon.waitForExistence(timeout: 15)
        for _ in 0..<2 where !icon.isHittable { home.swipeLeft() }
        if icon.isHittable { icon.tap() } else { print("RESTART icon not found") }
    }

    private func sendPosition() {
        XCUIDevice.shared.location = XCUILocation(
            location: CLLocation(latitude: market.latitude, longitude: market.longitude))
    }
}
