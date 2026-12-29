import CoreLocation
import XCTest

/// What the tests on the virtual iPhone share: finding texts, tapping buttons and standing at a place.
class VisitorTestCase: XCTestCase {
    struct Place: Decodable {
        let name: String
        let latitude: Double
        let longitude: Double
        let stories: [Story]
    }

    struct Story: Decodable {
        let texts: [StoryText]
    }

    struct StoryText: Decodable {
        let languageCode: String
        let title: String
    }

    let app = XCUIApplication(bundleIdentifier: "com.geoguide.mobile")
    private(set) var places: [Place] = []

    private var position = CLLocationCoordinate2D(latitude: 10.9, longitude: 106.6)

    override func setUpWithError() throws {
        continueAfterFailure = false
        let file = try XCTUnwrap(Bundle(for: Self.self).url(forResource: "poi-fallback", withExtension: "json"))
        places = try JSONDecoder().decode([Place].self, from: Data(contentsOf: file))

        quit()
    }

    /// Closes the app and waits until it is really gone. On a busy Mac that took up to 10 seconds, longer than Xcode
    /// thinks. When Xcode opens the app again before that, the home screen never shows its window: the app runs
    /// behind a black screen until someone goes to the home screen and back. Opening it with its icon was fine 25 times.
    func quit() {
        app.terminate()
        _ = app.wait(for: .notRunning, timeout: 60)
        Thread.sleep(forTimeInterval: 20)
    }

    /// Without the tour that another test may have left unfinished, because a tour hides all other places.
    func launchWithoutTour() {
        app.launchArguments = ["-tour_id", "none"]
        app.launch()
    }

    /// The place with this name that can be tapped; the screen below may show it too.
    func tapPlace(_ name: String) {
        let places = app.staticTexts.matching(NSPredicate(format: "label == %@", name))
        waitFor("'\(name)' can be chosen") { places.allElementsBoundByIndex.contains { $0.isHittable } }
        places.allElementsBoundByIndex.first { $0.isHittable }?.tap()
    }

    func text(_ start: String) -> XCUIElement {
        app.staticTexts.matching(NSPredicate(format: "label BEGINSWITH %@", start)).firstMatch
    }

    func shows(_ start: String) -> Bool { text(start).exists }

    func tap(_ button: String) {
        let element = app.buttons[button].firstMatch
        waitFor("the button '\(button)'") { element.exists && element.isHittable }
        element.tap()
    }

    func stand(at place: Place) {
        position = CLLocationCoordinate2D(latitude: place.latitude, longitude: place.longitude)
    }

    /// The virtual iPhone is slow, and the app asks up to four times when the voice does not start.
    func waitFor(_ description: String, _ condition: () -> Bool) {
        let end = Date(timeIntervalSinceNow: 240)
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

    /// Asks tap.sh for a picture and waits until it is taken. Xcode's own pictures time out on a busy Mac,
    /// and that failed the whole test although the app was fine.
    func screenshot(_ name: String) {
        guard let folder = ProcessInfo.processInfo.environment["SCREENSHOTS"] else { return }
        let request = "\(folder)/\(name).wanted"
        guard FileManager.default.createFile(atPath: request, contents: nil) else { return }
        let end = Date(timeIntervalSinceNow: 60)
        while FileManager.default.fileExists(atPath: request) && Date() < end {
            Thread.sleep(forTimeInterval: 0.5)
        }
        try? FileManager.default.removeItem(atPath: request)
    }
}
