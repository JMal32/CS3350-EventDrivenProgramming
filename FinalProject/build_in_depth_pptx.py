from datetime import datetime
from html import escape
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED


OUT = Path("Mars_Lander_Episode3_InDepth_Presentation.pptx")


slides = [
    {
        "section": "Overview",
        "title": "Mars Lander Episode 3",
        "subtitle": "State-machine solution for cave navigation",
        "bullets": [
            "Goal: enter the cave and land safely",
            "Approach: line up first, then commit",
            "Same state machine handles both test cases",
        ],
        "code": "No code screenshot on this slide",
        "accent": "2DD4BF",
    },
    {
        "section": "Problem",
        "title": "Why Episode 3 Is Different",
        "subtitle": "The landing zone is inside a C-shaped cave",
        "bullets": [
            "A direct descent hits terrain",
            "The lander must find an entrance path",
            "The controller must react to position and speed every turn",
        ],
        "code": "Screenshot idea: replay image of cave terrain",
        "accent": "F59E0B",
    },
    {
        "section": "Constraints",
        "title": "Assignment Rules I Had To Respect",
        "subtitle": "No trig, no separate left/right approach states",
        "bullets": [
            "No Math.Sin, Math.Cos, or Math.Tan",
            "No left_approach or right_approach states",
            "One state diagram should work for both test cases",
        ],
        "code": "Screenshot: ML3_Final.cs lines 3-11",
        "accent": "F97316",
    },
    {
        "section": "Architecture",
        "title": "Program Structure",
        "subtitle": "Three classes with clear responsibilities",
        "bullets": [
            "Player: input, output, shared values",
            "Lander: scanning, state choice, navigation",
            "Reporter: event messages",
        ],
        "code": "Screenshot: ML3_Final.cs lines 300-376",
        "accent": "38BDF8",
    },
    {
        "section": "State Machine",
        "title": "State Flow",
        "subtitle": "Same states for both test cases",
        "bullets": [
            "Initialize -> GainAltitude -> Cruising",
            "Cruising can optionally trigger SayHi",
            "FinalApproach -> OverLZ -> Landed",
        ],
        "code": "Screenshot: ML3_Final.cs lines 3-11",
        "accent": "A78BFA",
    },
    {
        "section": "Landscape",
        "title": "Finding The Real Landing Zone",
        "subtitle": "The lowest flat segment is treated as the target",
        "bullets": [
            "Flat segment: two neighboring y values match",
            "Lowest flat segment avoids cave-roof confusion",
            "Stores left edge, right edge, and height",
        ],
        "code": "Screenshot: ML3_Final.cs lines 36-75",
        "accent": "22C55E",
    },
    {
        "section": "Landscape",
        "title": "Computed Terrain Values",
        "subtitle": "Values calculated once, then reused every turn",
        "bullets": [
            "lzCenter points at the middle of the platform",
            "safeY controls cruising altitude",
            "approachX gives the entrance lineup target",
        ],
        "code": "Screenshot: ML3_Final.cs lines 77-95",
        "accent": "22C55E",
    },
    {
        "section": "Compliance",
        "title": "Why Clearance Is Not A Forbidden Shortcut",
        "subtitle": "It is a continuous safety margin, not a second route",
        "bullets": [
            "clearance is one numeric buffer",
            "maxSafeY caps altitude so the lander does not miss the cave",
            "No special state is created for either test case",
        ],
        "code": "Screenshot: ML3_Final.cs lines 78-93",
        "accent": "FACC15",
    },
    {
        "section": "Approach",
        "title": "Entrance Lineup Logic",
        "subtitle": "The lander targets an approach point before landing",
        "bullets": [
            "approachX is outside the cave entrance",
            "The lander aims there before aiming at the platform",
            "Only the target value changes, not the state machine",
        ],
        "code": "Screenshot: ML3_Final.cs line 95",
        "accent": "06B6D4",
    },
    {
        "section": "Runtime",
        "title": "What Happens Every Turn",
        "subtitle": "Read current telemetry, choose state, output command",
        "bullets": [
            "Reads x, y, horizontal speed, vertical speed",
            "Selects a state from current conditions",
            "Returns rotate and power",
        ],
        "code": "Screenshot: ML3_Final.cs lines 98-160",
        "accent": "0EA5E9",
    },
    {
        "section": "Runtime",
        "title": "State Selection Priority",
        "subtitle": "Order matters because some states are more urgent",
        "bullets": [
            "SayHi and OverLZ are checked before general cruising",
            "FinalApproach latches once it starts",
            "GainAltitude handles low-altitude safety",
        ],
        "code": "Screenshot: ML3_Final.cs lines 112-136",
        "accent": "0EA5E9",
    },
    {
        "section": "SayHi",
        "title": "SayHi State",
        "subtitle": "Required fly-over event for Test Case 2",
        "bullets": [
            "Triggers once when the fly-over route is active",
            "Uses a short two-direction rotation",
            "Other visible wiggling is steering correction",
        ],
        "code": "Screenshot: ML3_Final.cs lines 112-115 and 138-143",
        "accent": "EC4899",
    },
    {
        "section": "Final Approach",
        "title": "Committing To The Cave Entrance",
        "subtitle": "The target changes only after lineup is controlled",
        "bullets": [
            "Must be near approachX",
            "Horizontal speed must be between -28 and 28",
            "Target changes from approachX to lzCenter",
        ],
        "code": "Screenshot: ML3_Final.cs lines 120-123 and 155-159",
        "accent": "8B5CF6",
    },
    {
        "section": "Motion",
        "title": "Travel Rotation Logic",
        "subtitle": "Simple threshold steering instead of trig",
        "bullets": [
            "Low altitude: prioritize safety and braking",
            "High speed: tilt opposite movement",
            "Position error: tilt toward target",
        ],
        "code": "Screenshot: ML3_Final.cs lines 233-283",
        "accent": "14B8A6",
    },
    {
        "section": "Landing",
        "title": "Landing Zone Behavior",
        "subtitle": "Once over the platform, slow down and descend",
        "bullets": [
            "OverLZ starts only when low and inside bounds",
            "landingRotation reduces horizontal speed",
            "Power 4 protects against fast vertical descent",
        ],
        "code": "Screenshot: ML3_Final.cs lines 144-150 and 286-297",
        "accent": "84CC16",
    },
    {
        "section": "Events",
        "title": "Event-Driven Reporting",
        "subtitle": "Reporter prints each major milestone once",
        "bullets": [
            "Each event has a boolean guard",
            "Reporter writes messages to stderr",
            "Logs prove the state transitions happened",
        ],
        "code": "Screenshot: ML3_Final.cs lines 162-224 and 340-376",
        "accent": "FB7185",
    },
    {
        "section": "Results",
        "title": "Test Results",
        "subtitle": "Both final project cases pass",
        "bullets": [
            "Test Case 1: lower entrance route passed",
            "Test Case 2: fly-over route passed",
            "SayHi fires in Test Case 2 as required",
        ],
        "code": "Screenshot idea: success lines from both replays",
        "accent": "34D399",
    },
    {
        "section": "Wrap-Up",
        "title": "Final Takeaway",
        "subtitle": "A staged controller solved the cave problem",
        "bullets": [
            "Find platform",
            "Line up with entrance",
            "Enter cave",
            "Land with controlled speed",
        ],
        "code": "No code screenshot on this slide",
        "accent": "2DD4BF",
    },
]


def tx(text):
    return escape(text, quote=True)


def solid_fill(color):
    return f'<a:solidFill><a:srgbClr val="{color}"/></a:solidFill>'


def text_run(text, size=2400, color="F8FAFC", bold=False, font="Aptos"):
    bold_attr = ' b="1"' if bold else ""
    return (
        f'<a:r><a:rPr lang="en-US" sz="{size}"{bold_attr}>'
        f'<a:solidFill><a:srgbClr val="{color}"/></a:solidFill>'
        f'<a:latin typeface="{font}"/></a:rPr><a:t>{tx(text)}</a:t></a:r>'
    )


def shape_textbox(shape_id, x, y, w, h, paragraphs, fill=None, line=None, radius=False):
    fill_xml = solid_fill(fill) if fill else "<a:noFill/>"
    line_xml = solid_fill(line) if line else "<a:noFill/>"
    body = []
    for para in paragraphs:
        if isinstance(para, str):
            para = {"text": para}
        align = para.get("align", "l")
        mar_l = para.get("marL", 0)
        indent = para.get("indent", 0)
        body.append(
            f'<a:p><a:pPr algn="{align}" marL="{mar_l}" indent="{indent}"/>'
            f'{text_run(para["text"], para.get("size", 2400), para.get("color", "F8FAFC"), para.get("bold", False), para.get("font", "Aptos"))}'
            "</a:p>"
        )
    prst = "roundRect" if radius else "rect"
    return f"""
    <p:sp>
      <p:nvSpPr><p:cNvPr id="{shape_id}" name="TextBox {shape_id}"/><p:cNvSpPr txBox="1"/><p:nvPr/></p:nvSpPr>
      <p:spPr>
        <a:xfrm><a:off x="{x}" y="{y}"/><a:ext cx="{w}" cy="{h}"/></a:xfrm>
        <a:prstGeom prst="{prst}"><a:avLst/></a:prstGeom>
        {fill_xml}
        <a:ln>{line_xml}</a:ln>
      </p:spPr>
      <p:txBody>
        <a:bodyPr wrap="square" anchor="mid"><a:spAutoFit/></a:bodyPr>
        <a:lstStyle/>
        {''.join(body)}
      </p:txBody>
    </p:sp>
    """


def rect(shape_id, x, y, w, h, color, alpha=None):
    alpha_xml = f'<a:alpha val="{alpha}"/>' if alpha else ""
    return f"""
    <p:sp>
      <p:nvSpPr><p:cNvPr id="{shape_id}" name="Rect {shape_id}"/><p:cNvSpPr/><p:nvPr/></p:nvSpPr>
      <p:spPr>
        <a:xfrm><a:off x="{x}" y="{y}"/><a:ext cx="{w}" cy="{h}"/></a:xfrm>
        <a:prstGeom prst="rect"><a:avLst/></a:prstGeom>
        <a:solidFill><a:srgbClr val="{color}">{alpha_xml}</a:srgbClr></a:solidFill>
        <a:ln><a:noFill/></a:ln>
      </p:spPr>
    </p:sp>
    """


def slide_xml(slide, idx):
    accent = slide["accent"]
    shapes = [
        rect(2, 0, 0, 12192000, 6858000, "0F172A"),
        rect(3, 0, 0, 420000, 6858000, accent),
        rect(4, 420000, 0, 11772000, 420000, "111827"),
        rect(5, 420000, 6460000, 11772000, 398000, "111827"),
        shape_textbox(
            6,
            650000,
            730000,
            7200000,
            690000,
            [{"text": slide["section"].upper(), "size": 1500, "color": accent, "bold": True}],
        ),
        shape_textbox(
            7,
            650000,
            1190000,
            8000000,
            820000,
            [{"text": slide["title"], "size": 3900, "color": "FFFFFF", "bold": True}],
        ),
        shape_textbox(
            8,
            690000,
            1900000,
            7000000,
            520000,
            [{"text": slide["subtitle"], "size": 1700, "color": "CBD5E1"}],
        ),
    ]

    y = 2800000
    for i, bullet in enumerate(slide["bullets"]):
        shapes.append(rect(20 + i, 860000, y + 80000, 120000, 120000, accent))
        shapes.append(
            shape_textbox(
                30 + i,
                1100000,
                y,
                6600000,
                420000,
                [{"text": bullet, "size": 2050, "color": "F8FAFC"}],
            )
        )
        y += 650000

    shapes.extend(
        [
            rect(70, 8320000, 1000000, 3000000, 3500000, "1E293B"),
            rect(71, 8320000, 1000000, 3000000, 90000, accent),
            shape_textbox(
                72,
                8580000,
                1280000,
                2500000,
                480000,
                [{"text": "CODE / VISUAL", "size": 1500, "color": accent, "bold": True}],
            ),
            shape_textbox(
                73,
                8580000,
                1770000,
                2450000,
                1350000,
                [{"text": slide["code"], "size": 1700, "color": "E2E8F0"}],
            ),
            shape_textbox(
                74,
                8580000,
                3340000,
                2420000,
                750000,
                [{"text": "Insert screenshot or diagram here during final editing.", "size": 1450, "color": "94A3B8"}],
            ),
            shape_textbox(
                75,
                650000,
                6540000,
                3000000,
                260000,
                [{"text": "Mars Lander Episode 3", "size": 1150, "color": "94A3B8"}],
            ),
            shape_textbox(
                76,
                10700000,
                6540000,
                900000,
                260000,
                [{"text": f"{idx:02d}", "size": 1150, "color": "94A3B8", "align": "r"}],
            ),
        ]
    )

    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:sld xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"
       xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
       xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main">
  <p:cSld>
    <p:spTree>
      <p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr>
      <p:grpSpPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/><a:chOff x="0" y="0"/><a:chExt cx="0" cy="0"/></a:xfrm></p:grpSpPr>
      {''.join(shapes)}
    </p:spTree>
  </p:cSld>
  <p:clrMapOvr><a:masterClrMapping/></p:clrMapOvr>
</p:sld>"""


def content_types():
    slide_overrides = "\n".join(
        f'<Override PartName="/ppt/slides/slide{i}.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slide+xml"/>'
        for i in range(1, len(slides) + 1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/docProps/app.xml" ContentType="application/vnd.openxmlformats-officedocument.extended-properties+xml"/>
  <Override PartName="/docProps/core.xml" ContentType="application/vnd.openxmlformats-package.core-properties+xml"/>
  <Override PartName="/ppt/presentation.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.presentation.main+xml"/>
  <Override PartName="/ppt/slideMasters/slideMaster1.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slideMaster+xml"/>
  <Override PartName="/ppt/slideLayouts/slideLayout1.xml" ContentType="application/vnd.openxmlformats-officedocument.presentationml.slideLayout+xml"/>
  <Override PartName="/ppt/theme/theme1.xml" ContentType="application/vnd.openxmlformats-officedocument.theme+xml"/>
  {slide_overrides}
</Types>"""


def presentation_xml():
    ids = "\n".join(
        f'<p:sldId id="{255 + i}" r:id="rId{i}"/>' for i in range(1, len(slides) + 1)
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:presentation xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"
    xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
    xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main">
  <p:sldMasterIdLst><p:sldMasterId id="2147483648" r:id="rId{len(slides) + 1}"/></p:sldMasterIdLst>
  <p:sldIdLst>{ids}</p:sldIdLst>
  <p:sldSz cx="12192000" cy="6858000" type="wide"/>
  <p:notesSz cx="6858000" cy="9144000"/>
  <p:defaultTextStyle/>
</p:presentation>"""


def presentation_rels():
    rels = [
        f'<Relationship Id="rId{i}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slide" Target="slides/slide{i}.xml"/>'
        for i in range(1, len(slides) + 1)
    ]
    rels.append(
        f'<Relationship Id="rId{len(slides) + 1}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster" Target="slideMasters/slideMaster1.xml"/>'
    )
    rels.append(
        f'<Relationship Id="rId{len(slides) + 2}" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme" Target="theme/theme1.xml"/>'
    )
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  {''.join(rels)}
</Relationships>"""


def simple_rels(target, rel_type):
    return f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="{rel_type}" Target="{target}"/>
</Relationships>"""


slide_layout = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:sldLayout xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"
    xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
    xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main" type="blank" preserve="1">
  <p:cSld name="Blank"><p:spTree><p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr><p:grpSpPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/><a:chOff x="0" y="0"/><a:chExt cx="0" cy="0"/></a:xfrm></p:grpSpPr></p:spTree></p:cSld>
  <p:clrMapOvr><a:masterClrMapping/></p:clrMapOvr>
</p:sldLayout>"""

slide_master = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<p:sldMaster xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main"
    xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"
    xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main">
  <p:cSld><p:spTree><p:nvGrpSpPr><p:cNvPr id="1" name=""/><p:cNvGrpSpPr/><p:nvPr/></p:nvGrpSpPr><p:grpSpPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="0" cy="0"/><a:chOff x="0" y="0"/><a:chExt cx="0" cy="0"/></a:xfrm></p:grpSpPr></p:spTree></p:cSld>
  <p:clrMap bg1="lt1" tx1="dk1" bg2="lt2" tx2="dk2" accent1="accent1" accent2="accent2" accent3="accent3" accent4="accent4" accent5="accent5" accent6="accent6" hlink="hlink" folHlink="folHlink"/>
  <p:sldLayoutIdLst><p:sldLayoutId id="2147483649" r:id="rId1"/></p:sldLayoutIdLst>
  <p:txStyles><p:titleStyle/><p:bodyStyle/><p:otherStyle/></p:txStyles>
</p:sldMaster>"""

theme = """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<a:theme xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" name="Mars Dark">
  <a:themeElements>
    <a:clrScheme name="Mars Dark"><a:dk1><a:srgbClr val="0F172A"/></a:dk1><a:lt1><a:srgbClr val="F8FAFC"/></a:lt1><a:dk2><a:srgbClr val="111827"/></a:dk2><a:lt2><a:srgbClr val="E2E8F0"/></a:lt2><a:accent1><a:srgbClr val="2DD4BF"/></a:accent1><a:accent2><a:srgbClr val="F59E0B"/></a:accent2><a:accent3><a:srgbClr val="38BDF8"/></a:accent3><a:accent4><a:srgbClr val="A78BFA"/></a:accent4><a:accent5><a:srgbClr val="22C55E"/></a:accent5><a:accent6><a:srgbClr val="EC4899"/></a:accent6><a:hlink><a:srgbClr val="38BDF8"/></a:hlink><a:folHlink><a:srgbClr val="A78BFA"/></a:folHlink></a:clrScheme>
    <a:fontScheme name="Aptos"><a:majorFont><a:latin typeface="Aptos Display"/></a:majorFont><a:minorFont><a:latin typeface="Aptos"/></a:minorFont></a:fontScheme>
    <a:fmtScheme name="Default"><a:fillStyleLst><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:fillStyleLst><a:lnStyleLst><a:ln w="9525"><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:ln></a:lnStyleLst><a:effectStyleLst><a:effectStyle><a:effectLst/></a:effectStyle></a:effectStyleLst><a:bgFillStyleLst><a:solidFill><a:schemeClr val="phClr"/></a:solidFill></a:bgFillStyleLst></a:fmtScheme>
  </a:themeElements>
</a:theme>"""


def write_pptx():
    now = datetime.utcnow().isoformat(timespec="seconds") + "Z"
    with ZipFile(OUT, "w", ZIP_DEFLATED) as z:
        z.writestr("[Content_Types].xml", content_types())
        z.writestr("_rels/.rels", """<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="ppt/presentation.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties" Target="docProps/core.xml"/>
  <Relationship Id="rId3" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties" Target="docProps/app.xml"/>
</Relationships>""")
        z.writestr("docProps/core.xml", f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<cp:coreProperties xmlns:cp="http://schemas.openxmlformats.org/package/2006/metadata/core-properties" xmlns:dc="http://purl.org/dc/elements/1.1/" xmlns:dcterms="http://purl.org/dc/terms/" xmlns:dcmitype="http://purl.org/dc/dcmitype/" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  <dc:title>Mars Lander Episode 3</dc:title><dc:creator>Justin Malone</dc:creator><cp:lastModifiedBy>Codex</cp:lastModifiedBy><dcterms:created xsi:type="dcterms:W3CDTF">{now}</dcterms:created><dcterms:modified xsi:type="dcterms:W3CDTF">{now}</dcterms:modified>
</cp:coreProperties>""")
        z.writestr("docProps/app.xml", f"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Properties xmlns="http://schemas.openxmlformats.org/officeDocument/2006/extended-properties" xmlns:vt="http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes"><Application>Codex</Application><PresentationFormat>On-screen Show (16:9)</PresentationFormat><Slides>{len(slides)}</Slides></Properties>""")
        z.writestr("ppt/presentation.xml", presentation_xml())
        z.writestr("ppt/_rels/presentation.xml.rels", presentation_rels())
        z.writestr("ppt/theme/theme1.xml", theme)
        z.writestr("ppt/slideMasters/slideMaster1.xml", slide_master)
        z.writestr("ppt/slideMasters/_rels/slideMaster1.xml.rels", simple_rels("../slideLayouts/slideLayout1.xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout"))
        z.writestr("ppt/slideLayouts/slideLayout1.xml", slide_layout)
        z.writestr("ppt/slideLayouts/_rels/slideLayout1.xml.rels", simple_rels("../slideMasters/slideMaster1.xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster"))
        for i, slide in enumerate(slides, start=1):
            z.writestr(f"ppt/slides/slide{i}.xml", slide_xml(slide, i))
            z.writestr(f"ppt/slides/_rels/slide{i}.xml.rels", simple_rels("../slideLayouts/slideLayout1.xml", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout"))


if __name__ == "__main__":
    write_pptx()
    print(OUT)
