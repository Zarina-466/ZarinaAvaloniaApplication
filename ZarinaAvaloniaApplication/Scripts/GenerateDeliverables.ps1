Add-Type -AssemblyName System.IO.Compression.FileSystem

function Write-Utf8File {
    param(
        [string]$Path,
        [string]$Content
    )

    $dir = Split-Path -Parent $Path
    if (-not [string]::IsNullOrWhiteSpace($dir) -and -not (Test-Path $dir)) {
        New-Item -ItemType Directory -Path $dir -Force | Out-Null
    }

    $encoding = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($Path, $Content, $encoding)
}

function ConvertTo-XmlSafe {
    param([string]$Text)
    $escaped = [Security.SecurityElement]::Escape($Text)
    if ($null -eq $escaped) { return "" }
    return $escaped
}

function New-DocxFromText {
    param(
        [string]$OutputPath,
        [string]$Title,
        [string[]]$Lines
    )

    $tempRoot = Join-Path $env:TEMP ("docx_" + [Guid]::NewGuid().ToString("N"))
    New-Item -ItemType Directory -Path $tempRoot | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $tempRoot "_rels") | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $tempRoot "word") | Out-Null
    New-Item -ItemType Directory -Path (Join-Path $tempRoot "docProps") | Out-Null

    $contentTypes = @"
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
  <Override PartName="/docProps/core.xml" ContentType="application/vnd.openxmlformats-package.core-properties+xml"/>
  <Override PartName="/docProps/app.xml" ContentType="application/vnd.openxmlformats-officedocument.extended-properties+xml"/>
</Types>
"@
    Write-Utf8File -Path (Join-Path $tempRoot "[Content_Types].xml") -Content $contentTypes

    $rels = @"
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties" Target="docProps/core.xml"/>
  <Relationship Id="rId3" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties" Target="docProps/app.xml"/>
</Relationships>
"@
    Write-Utf8File -Path (Join-Path $tempRoot "_rels\.rels") -Content $rels

    $now = [DateTime]::UtcNow.ToString("s") + "Z"
    $core = @"
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<cp:coreProperties xmlns:cp="http://schemas.openxmlformats.org/package/2006/metadata/core-properties" xmlns:dc="http://purl.org/dc/elements/1.1/" xmlns:dcterms="http://purl.org/dc/terms/" xmlns:dcmitype="http://purl.org/dc/dcmitype/" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
  <dc:title>$(ConvertTo-XmlSafe $Title)</dc:title>
  <dc:creator>Zarina</dc:creator>
  <cp:lastModifiedBy>Zarina</cp:lastModifiedBy>
  <dcterms:created xsi:type="dcterms:W3CDTF">$now</dcterms:created>
  <dcterms:modified xsi:type="dcterms:W3CDTF">$now</dcterms:modified>
</cp:coreProperties>
"@
    Write-Utf8File -Path (Join-Path $tempRoot "docProps\core.xml") -Content $core

    $app = @"
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Properties xmlns="http://schemas.openxmlformats.org/officeDocument/2006/extended-properties" xmlns:vt="http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes">
  <Application>Codex</Application>
  <DocSecurity>0</DocSecurity>
  <ScaleCrop>false</ScaleCrop>
  <HeadingPairs>
    <vt:vector size="2" baseType="variant">
      <vt:variant><vt:lpstr>Title</vt:lpstr></vt:variant>
      <vt:variant><vt:i4>1</vt:i4></vt:variant>
    </vt:vector>
  </HeadingPairs>
  <TitlesOfParts>
    <vt:vector size="1" baseType="lpstr">
      <vt:lpstr>Document</vt:lpstr>
    </vt:vector>
  </TitlesOfParts>
  <Company></Company>
  <LinksUpToDate>false</LinksUpToDate>
  <SharedDoc>false</SharedDoc>
  <HyperlinksChanged>false</HyperlinksChanged>
  <AppVersion>1.0</AppVersion>
</Properties>
"@
    Write-Utf8File -Path (Join-Path $tempRoot "docProps\app.xml") -Content $app

    $paragraphs = New-Object System.Collections.Generic.List[string]
    if (-not [string]::IsNullOrWhiteSpace($Title)) {
        $paragraphs.Add("<w:p><w:r><w:rPr><w:b/></w:rPr><w:t xml:space='preserve'>$(ConvertTo-XmlSafe $Title)</w:t></w:r></w:p>")
    }

    foreach ($line in $Lines) {
        $safeLine = ConvertTo-XmlSafe $line
        if ([string]::IsNullOrWhiteSpace($safeLine)) {
            $paragraphs.Add("<w:p/>")
        }
        else {
            $paragraphs.Add("<w:p><w:r><w:t xml:space='preserve'>$safeLine</w:t></w:r></w:p>")
        }
    }

    $body = $paragraphs -join "`n"
    $document = @"
<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<w:document xmlns:wpc="http://schemas.microsoft.com/office/word/2010/wordprocessingCanvas" xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006" xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" xmlns:m="http://schemas.openxmlformats.org/officeDocument/2006/math" xmlns:v="urn:schemas-microsoft-com:vml" xmlns:wp14="http://schemas.microsoft.com/office/word/2010/wordprocessingDrawing" xmlns:wp="http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing" xmlns:w10="urn:schemas-microsoft-com:office:word" xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main" xmlns:w14="http://schemas.microsoft.com/office/word/2010/wordml" xmlns:wpg="http://schemas.microsoft.com/office/word/2010/wordprocessingGroup" xmlns:wpi="http://schemas.microsoft.com/office/word/2010/wordprocessingInk" xmlns:wne="http://schemas.microsoft.com/office/word/2006/wordml" xmlns:wps="http://schemas.microsoft.com/office/word/2010/wordprocessingShape" mc:Ignorable="w14 wp14">
  <w:body>
    $body
    <w:sectPr>
      <w:pgSz w:w="11906" w:h="16838"/>
      <w:pgMar w:top="1134" w:right="1134" w:bottom="1134" w:left="1134" w:header="708" w:footer="708" w:gutter="0"/>
      <w:cols w:space="708"/>
      <w:docGrid w:linePitch="360"/>
    </w:sectPr>
  </w:body>
</w:document>
"@
    Write-Utf8File -Path (Join-Path $tempRoot "word\document.xml") -Content $document

    if (Test-Path $OutputPath) {
        Remove-Item -LiteralPath $OutputPath -Force
    }

    [IO.Compression.ZipFile]::CreateFromDirectory($tempRoot, $OutputPath)
    Remove-Item -LiteralPath $tempRoot -Recurse -Force
}

function New-SimplePdf {
    param(
        [string]$OutputPath,
        [string]$Title,
        [string[]]$Lines
    )

    function Escape-PdfText {
        param([string]$Text)
        if ($null -eq $Text) { return "" }
        return ($Text -replace "\\","\\\\" -replace "\(","\\(" -replace "\)","\\)")
    }

    $content = New-Object System.Collections.Generic.List[string]
    $content.Add("BT")
    $content.Add("/F1 12 Tf")
    $content.Add("50 800 Td")
    if (-not [string]::IsNullOrWhiteSpace($Title)) {
        $content.Add("($(Escape-PdfText $Title)) Tj")
        $content.Add("0 -20 Td")
    }

    foreach ($line in $Lines) {
        if ([string]::IsNullOrWhiteSpace($line)) {
            $content.Add("0 -16 Td")
            continue
        }

        $trimmed = $line
        if ($trimmed.Length -gt 120) {
            $trimmed = $trimmed.Substring(0, 120)
        }
        $content.Add("($(Escape-PdfText $trimmed)) Tj")
        $content.Add("0 -16 Td")
    }
    $content.Add("ET")

    $stream = ($content -join "`n") + "`n"
    $streamBytes = [Text.Encoding]::ASCII.GetBytes($stream)

    $objects = @(
        "1 0 obj`n<< /Type /Catalog /Pages 2 0 R >>`nendobj`n",
        "2 0 obj`n<< /Type /Pages /Kids [3 0 R] /Count 1 >>`nendobj`n",
        "3 0 obj`n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>`nendobj`n",
        "4 0 obj`n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>`nendobj`n",
        ("5 0 obj`n<< /Length " + $streamBytes.Length + " >>`nstream`n" + $stream + "endstream`nendobj`n")
    )

    $header = "%PDF-1.4`n"
    $builder = New-Object System.Text.StringBuilder
    $offsets = New-Object System.Collections.Generic.List[int]
    [void]$builder.Append($header)
    $length = [Text.Encoding]::ASCII.GetByteCount($header)

    foreach ($obj in $objects) {
        $offsets.Add($length)
        [void]$builder.Append($obj)
        $length += [Text.Encoding]::ASCII.GetByteCount($obj)
    }

    $xrefStart = $length
    [void]$builder.Append("xref`n")
    [void]$builder.Append("0 6`n")
    [void]$builder.Append("0000000000 65535 f `n")
    foreach ($offset in $offsets) {
        [void]$builder.Append(($offset.ToString("0000000000")) + " 00000 n `n")
    }
    [void]$builder.Append("trailer`n")
    [void]$builder.Append("<< /Size 6 /Root 1 0 R >>`n")
    [void]$builder.Append("startxref`n")
    [void]$builder.Append($xrefStart)
    [void]$builder.Append("`n%%EOF")

    [System.IO.File]::WriteAllBytes($OutputPath, [Text.Encoding]::ASCII.GetBytes($builder.ToString()))
}

function Read-Lines {
    param([string]$Path)
    if (-not (Test-Path $Path)) { return @() }
    return [System.IO.File]::ReadAllLines($Path)
}

$docMap = @(
    @{ Base = "Docs\UserGuide"; Title = "User Guide"; Source = "Docs\UserGuide.md" },
    @{ Base = "Docs\Specification"; Title = "Specification"; Source = "Docs\Specification.md" },
    @{ Base = "Docs\TestCases"; Title = "Test Cases"; Source = "Docs\TestCases.md" }
)

foreach ($doc in $docMap) {
    $lines = Read-Lines $doc.Source
    New-DocxFromText -OutputPath ($doc.Base + ".docx") -Title $doc.Title -Lines $lines
    New-SimplePdf -OutputPath ($doc.Base + ".pdf") -Title $doc.Title -Lines $lines
}

$diagramSource = "Docs\Diagrams\Template.vsdx"
$diagramTargets = @(
    "Docs\Diagrams\Activity_user",
    "Docs\Diagrams\UseCase_user",
    "Docs\Diagrams\ER_user",
    "Docs\Diagrams\DFD_user",
    "Docs\Diagrams\Class_user"
)

foreach ($target in $diagramTargets) {
    Copy-Item -LiteralPath $diagramSource -Destination ($target + ".vsdx") -Force

    $name = [IO.Path]::GetFileName($target)
    $lines = Read-Lines ("Docs\Diagrams\" + $name + ".md")
    New-SimplePdf -OutputPath ($target + ".pdf") -Title ("Diagram " + $name) -Lines $lines
}
