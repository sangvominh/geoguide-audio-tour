import XCTest

/// Uses the app as a visitor with 45 minutes does: choose the time, start the tour and walk to every stop.
final class BuiltTourTests: VisitorTestCase {
    func testTourOf45Minutes() throws {
        launchWithoutTour()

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
        quit()
        app.launchArguments = []
        app.launch()
        waitFor("the tour goes on after the app was closed") { nextStop?.number == 2 }
        waitFor("the way can be heard again") { app.buttons["Nghe lại chỉ đường"].isEnabled }
        tap("Nghe lại chỉ đường")
        screenshot("7-tour-goes-on")

        while let next = nextStop {
            stand(at: try XCTUnwrap(places.first { $0.name == next.name }, "'\(next.name)' is not a place"))
            waitFor("'\(next.name)' was read") { nextStop?.number != next.number && (nextStop != nil || isFinished) }
        }

        XCTAssertTrue(isFinished)
        screenshot("8-tour-finished")
        tap("Kết thúc")
    }

    /// At home, the stories of a tour follow one another without a tap.
    func testHearTourFromAfar() throws {
        launchWithoutTour()
        waitFor("a distance to the nearest place") { shows("Gần nhất") }
        openTours()
        tap("Bắt đầu")
        let first = try XCTUnwrap(stopAt(1))
        // A notice can appear above the button just then and move it, so the tap misses. A visitor taps again.
        let listen = app.buttons["Nghe cả tour từ đây"].firstMatch
        let told = text("Đang đọc • \(first)")
        waitFor("'\(first)' is told") {
            if !told.exists && listen.exists && listen.isHittable {
                print("OK: taps 'Nghe cả tour từ đây'")
                listen.tap()
            }
            return told.waitForExistence(timeout: 15)
        }
        screenshot("16-tour-from-afar")
        waitFor("the next stop follows by itself") { nextStop?.number == 3 && shows("Đang đọc • ") && !shows("Đang đọc • \(first)") }
        tap("Dừng")
        waitFor("the tour can be heard from afar again") { app.buttons["Nghe cả tour từ đây"].exists }
        tap("Kết thúc")
        let confirm = app.alerts.buttons["Kết thúc"]
        waitFor("the app asks before ending") { confirm.exists }
        confirm.tap()
        waitFor("the tour was ended") { nextStop == nil }
    }

    private func stopAt(_ number: Int) -> String? {
        waitFor("the tour asks for stop \(number)") { nextStop?.number == number }
        return nextStop?.name
    }

    private var isFinished: Bool { shows("Bạn đã đi hết tour.") }

    /// From "Điểm tiếp theo 2/4: Nhà thờ Đức Bà (440 m)".
    private var nextStop: (number: Int, name: String)? {
        // One look at the screen: the text can go away between asking whether it is there and reading it.
        guard let label = try? text("Điểm tiếp theo ").snapshot().label,
              let match = label.firstMatch(of: #/Điểm tiếp theo (\d+)\/\d+: (.+?)( \([\d.,]+ k?m\))?$/#),
              let number = Int(match.1) else { return nil }
        return (number, String(match.2))
    }

    private func openTours() {
        tap("Tour đi bộ")
        waitFor("the list of tours opened") { shows("Bạn có bao nhiêu thời gian?") }
    }
}
