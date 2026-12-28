import UIKit

// An app without any GeoGuide code that only starts as slowly as GeoGuide does on a busy Mac.
// PLAIN_SCENE: with the scene life cycle, as in Apple's own apps. Without it: the older one, as in GeoGuide.

@main
final class AppDelegate: UIResponder, UIApplicationDelegate {
    var window: UIWindow?

    func application(_ application: UIApplication, didFinishLaunchingWithOptions options: [UIApplication.LaunchOptionsKey: Any]?) -> Bool {
        Thread.sleep(forTimeInterval: 8)
        #if !PLAIN_SCENE
        window = UIWindow(frame: UIScreen.main.bounds)
        fill(window!)
        #endif
        return true
    }
}

@MainActor func fill(_ window: UIWindow) {
    let page = UIViewController()
    page.view.backgroundColor = .systemGreen
    let label = UILabel(frame: CGRect(x: 30, y: 200, width: 340, height: 300))
    label.numberOfLines = 0
    label.font = .systemFont(ofSize: 40)
    label.text = "Plain app\nis on the\nscreen now"
    page.view.addSubview(label)
    window.rootViewController = page
    window.makeKeyAndVisible()
}

#if PLAIN_SCENE
@objc(SceneDelegate)
final class SceneDelegate: UIResponder, UIWindowSceneDelegate {
    var window: UIWindow?

    func scene(_ scene: UIScene, willConnectTo session: UISceneSession, options: UIScene.ConnectionOptions) {
        guard let scene = scene as? UIWindowScene else { return }
        window = UIWindow(windowScene: scene)
        fill(window!)
    }
}
#endif
