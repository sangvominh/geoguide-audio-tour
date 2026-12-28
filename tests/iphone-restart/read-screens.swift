// Reads the texts in screenshots and prints how large they were really drawn, whatever Xcode says about sizes.
// Usage: swift read-screens.swift picture.png...
import AppKit
import Vision

for path in CommandLine.arguments.dropFirst() {
    guard let image = NSImage(contentsOfFile: path)?.cgImage(forProposedRect: nil, context: nil, hints: nil) else { continue }
    let request = VNRecognizeTextRequest()
    request.recognitionLanguages = ["vi-VT", "en-US"]
    try? VNImageRequestHandler(cgImage: image).perform([request])
    let texts = (request.results ?? []).prefix(6).map { found in
        let height = Int(found.boundingBox.height * CGFloat(image.height))
        return "\(found.topCandidates(1).first?.string.prefix(24) ?? "")[\(height)px]"
    }
    let name = URL(fileURLWithPath: path).lastPathComponent
    print("SCREEN \(name) \(image.width)x\(image.height) texts=\(request.results?.count ?? 0): \(texts.joined(separator: " | "))")
}
