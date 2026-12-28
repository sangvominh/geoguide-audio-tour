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

        // Launching over the app of the test before once left a black screen on the virtual iPhone.
        app.terminate()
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

    /// The virtual iPhone is slow, and a stop is only read when the one before is finished.
    func waitFor(_ description: String, _ condition: () -> Bool) {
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

    func screenshot(_ name: String) {
        guard let folder = ProcessInfo.processInfo.environment["SCREENSHOTS"] else { return }
        try? XCUIScreen.main.screenshot().pngRepresentation.write(to: URL(fileURLWithPath: "\(folder)/\(name).png"))
    }
}
