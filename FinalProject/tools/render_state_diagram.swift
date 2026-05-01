import AppKit

let width: CGFloat = 1700
let height: CGFloat = 1000
let output = "ML3_State_Events_Diagram.png"

struct Node {
    let title: [String]
    let x: CGFloat
    let y: CGFloat
    let rx: CGFloat
    let ry: CGFloat
}

struct Arrow {
    let label: String
    let labelX: CGFloat
    let labelY: CGFloat
    let start: CGPoint
    let c1: CGPoint
    let c2: CGPoint
    let end: CGPoint
}

let nodes = [
    Node(title: ["Initialize"], x: 210, y: 150, rx: 145, ry: 64),
    Node(title: ["Gain", "Altitude"], x: 310, y: 445, rx: 155, ry: 74),
    Node(title: ["Cruising"], x: 710, y: 150, rx: 145, ry: 64),
    Node(title: ["Say", "Hi"], x: 710, y: 445, rx: 125, ry: 66),
    Node(title: ["Final", "Approach"], x: 1080, y: 315, rx: 170, ry: 76),
    Node(title: ["ML Over", "LZ"], x: 1370, y: 575, rx: 160, ry: 76),
    Node(title: ["ML", "Landed"], x: 1370, y: 820, rx: 150, ry: 70)
]

let arrows = [
    Arrow(label: "Beginning Approach", labelX: 465, labelY: 105,
          start: CGPoint(x: 355, y: 150), c1: CGPoint(x: 445, y: 138), c2: CGPoint(x: 520, y: 138), end: CGPoint(x: 565, y: 150)),
    Arrow(label: "Needs Altitude", labelX: 150, labelY: 300,
          start: CGPoint(x: 220, y: 214), c1: CGPoint(x: 225, y: 290), c2: CGPoint(x: 250, y: 335), end: CGPoint(x: 285, y: 372)),
    Arrow(label: "Safe Altitude", labelX: 540, labelY: 315,
          start: CGPoint(x: 455, y: 410), c1: CGPoint(x: 545, y: 360), c2: CGPoint(x: 600, y: 250), end: CGPoint(x: 645, y: 205)),
    Arrow(label: "Say Hi", labelX: 775, labelY: 300,
          start: CGPoint(x: 710, y: 214), c1: CGPoint(x: 710, y: 285), c2: CGPoint(x: 710, y: 345), end: CGPoint(x: 710, y: 379)),
    Arrow(label: "Final Approach", labelX: 940, labelY: 145,
          start: CGPoint(x: 850, y: 160), c1: CGPoint(x: 920, y: 175), c2: CGPoint(x: 955, y: 225), end: CGPoint(x: 972, y: 256)),
    Arrow(label: "Final Approach", labelX: 940, labelY: 455,
          start: CGPoint(x: 835, y: 430), c1: CGPoint(x: 900, y: 405), c2: CGPoint(x: 920, y: 375), end: CGPoint(x: 932, y: 355)),
    Arrow(label: "Over LZ", labelX: 1295, labelY: 435,
          start: CGPoint(x: 1195, y: 370), c1: CGPoint(x: 1260, y: 430), c2: CGPoint(x: 1310, y: 490), end: CGPoint(x: 1328, y: 504)),
    Arrow(label: "Left LZ", labelX: 1040, labelY: 625,
          start: CGPoint(x: 1210, y: 585), c1: CGPoint(x: 1010, y: 640), c2: CGPoint(x: 870, y: 355), end: CGPoint(x: 770, y: 207)),
    Arrow(label: "Landed", labelX: 1470, labelY: 720,
          start: CGPoint(x: 1370, y: 651), c1: CGPoint(x: 1374, y: 705), c2: CGPoint(x: 1374, y: 735), end: CGPoint(x: 1371, y: 750))
]

func drawCenteredText(_ lines: [String], x: CGFloat, y: CGFloat, width: CGFloat, size: CGFloat, color: NSColor = .black, weight: NSFont.Weight = .bold) {
    let paragraph = NSMutableParagraphStyle()
    paragraph.alignment = .center
    let attributes: [NSAttributedString.Key: Any] = [
        .font: NSFont.systemFont(ofSize: size, weight: weight),
        .foregroundColor: color,
        .paragraphStyle: paragraph
    ]
    let lineHeight = size * 1.18
    let totalHeight = CGFloat(lines.count) * lineHeight
    for (index, line) in lines.enumerated() {
        let topY = y - totalHeight / 2 + CGFloat(index) * lineHeight
        let rect = NSRect(x: x - width / 2, y: height - topY - lineHeight, width: width, height: lineHeight + 8)
        line.draw(in: rect, withAttributes: attributes)
    }
}

func drawLabel(_ text: String, x: CGFloat, y: CGFloat, width: CGFloat = 320) {
    drawCenteredText([text], x: x, y: y, width: width, size: 28, color: NSColor(calibratedRed: 0.88, green: 0.06, blue: 0.06, alpha: 1))
}

func drawArrowPath(_ context: CGContext, _ arrow: Arrow) {
    context.move(to: arrow.start)
    context.addCurve(to: arrow.end, control1: arrow.c1, control2: arrow.c2)
}

func drawArrowHead(_ context: CGContext, _ c2: CGPoint, _ end: CGPoint) {
    let angle = atan2(end.y - c2.y, end.x - c2.x)
    let length: CGFloat = 25
    let spread: CGFloat = 0.48
    let p1 = CGPoint(x: end.x - length * cos(angle - spread), y: end.y - length * sin(angle - spread))
    let p2 = CGPoint(x: end.x - length * cos(angle + spread), y: end.y - length * sin(angle + spread))

    context.beginPath()
    context.move(to: end)
    context.addLine(to: p1)
    context.addLine(to: p2)
    context.closePath()
    context.fillPath()
}

let image = NSImage(size: NSSize(width: width, height: height))
image.lockFocus()

NSColor.white.setFill()
NSRect(x: 0, y: 0, width: width, height: height).fill()

guard let context = NSGraphicsContext.current?.cgContext else {
    fatalError("Could not create drawing context")
}

context.saveGState()
context.translateBy(x: 0, y: height)
context.scaleBy(x: 1, y: -1)

context.setStrokeColor(NSColor(calibratedWhite: 0.2, alpha: 1).cgColor)
context.setLineWidth(4)
context.setLineCap(.round)
for arrow in arrows {
    context.beginPath()
    drawArrowPath(context, arrow)
    context.strokePath()
}

for node in nodes {
    let rect = CGRect(x: node.x - node.rx, y: node.y - node.ry, width: node.rx * 2, height: node.ry * 2)
    context.setFillColor(NSColor.white.cgColor)
    context.fillEllipse(in: rect)
    context.setStrokeColor(NSColor(calibratedWhite: 0.2, alpha: 1).cgColor)
    context.setLineWidth(4)
    context.strokeEllipse(in: rect)
}

context.setFillColor(NSColor(calibratedWhite: 0.2, alpha: 1).cgColor)
for arrow in arrows {
    drawArrowHead(context, arrow.c2, arrow.end)
}

context.restoreGState()

for node in nodes {
    drawCenteredText(node.title, x: node.x, y: node.y, width: node.rx * 1.8, size: 40)
}

for arrow in arrows {
    drawLabel(arrow.label, x: arrow.labelX, y: arrow.labelY)
}

image.unlockFocus()

guard let tiff = image.tiffRepresentation,
      let bitmap = NSBitmapImageRep(data: tiff),
      let data = bitmap.representation(using: .png, properties: [:]) else {
    fatalError("Could not render PNG")
}

try data.write(to: URL(fileURLWithPath: output))
