param(
    [string]$TemplatePath = "",
    [string]$SourceMarkdownPath = "Docs\\ZarinaReport.md",
    [string]$OutputDocxPath = "",
    [string]$TestCasesMarkdownPath = "Docs\\TestCases.md",
    [switch]$DisableCustomDiagramImages
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Resolve-TemplatePath {
    param([string]$Current)

    if (-not [string]::IsNullOrWhiteSpace($Current) -and (Test-Path -LiteralPath $Current)) {
        return (Resolve-Path -LiteralPath $Current).Path
    }

    $desktop = [Environment]::GetFolderPath("Desktop")
    $templateItem = Get-ChildItem -LiteralPath $desktop -Filter "KvalikAvalonia_*.docx" |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1

    if ($null -eq $templateItem) {
        throw "Template file KvalikAvalonia_*.docx not found on Desktop."
    }

    return $templateItem.FullName
}

function Resolve-OutputPath {
    param([string]$Current)

    if (-not [string]::IsNullOrWhiteSpace($Current)) {
        return $Current
    }

    $baseDir = Join-Path (Get-Location).Path "Docs"
    $name = [string]::Concat(
        [char]0x0417, [char]0x0430, [char]0x0440, [char]0x0438, [char]0x043D, [char]0x0430,
        [char]0x041E, [char]0x0442, [char]0x0447, [char]0x0435, [char]0x0442,
        ".docx"
    )
    return Join-Path $baseDir $name
}

function Escape-Xml {
    param([string]$Text)
    if ($null -eq $Text) { return "" }
    $escaped = [Security.SecurityElement]::Escape($Text)
    if ($null -eq $escaped) { return "" }
    return $escaped
}

function Read-LinesUtf8 {
    param([string]$Path)
    if (-not (Test-Path -LiteralPath $Path)) {
        throw "Markdown source not found: $Path"
    }
    return [System.IO.File]::ReadAllLines((Resolve-Path -LiteralPath $Path), [System.Text.UTF8Encoding]::new($false))
}

function Add-Paragraph {
    param(
        [System.Collections.Generic.List[object]]$Items,
        [string]$Text,
        [string]$Style = "",
        [string]$Align = ""
    )
    $Items.Add([pscustomobject]@{
            Type  = "paragraph"
            Text  = $Text
            Style = $Style
            Align = $Align
        }) | Out-Null
}

function Add-PageBreak {
    param([System.Collections.Generic.List[object]]$Items)
    $Items.Add([pscustomobject]@{ Type = "pagebreak" }) | Out-Null
}

function Add-Image {
    param(
        [System.Collections.Generic.List[object]]$Items,
        [string]$Key
    )
    $Items.Add([pscustomobject]@{
            Type = "image"
            Key  = $Key
        }) | Out-Null
}

function Add-Table {
    param(
        [System.Collections.Generic.List[object]]$Items,
        [string[]]$Header,
        [System.Collections.Generic.List[object]]$Rows
    )

    $Items.Add([pscustomobject]@{
            Type   = "table"
            Header = $Header
            Rows   = $Rows
        }) | Out-Null
}

function Split-MarkdownRow {
    param([string]$Line)

    $raw = $Line.Trim()
    if ($raw.StartsWith("|")) { $raw = $raw.Substring(1) }
    if ($raw.EndsWith("|")) { $raw = $raw.Substring(0, $raw.Length - 1) }

    $parts = $raw.Split("|")
    $cells = New-Object System.Collections.Generic.List[string]
    foreach ($p in $parts) {
        $cells.Add($p.Trim()) | Out-Null
    }
    return $cells.ToArray()
}

function Is-MarkdownDelimiterRow {
    param([string]$Line)
    return ($Line.Trim() -match '^\|(?:\s*:?-{3,}:?\s*\|)+\s*$')
}

function Get-FirstMarkdownTableFromLines {
    param([string[]]$Lines)

    $i = 0
    while ($i -lt $Lines.Count - 1) {
        $line = $Lines[$i].Trim()
        $next = $Lines[$i + 1].Trim()
        if ($line.StartsWith("|") -and (Is-MarkdownDelimiterRow $next)) {
            $header = Split-MarkdownRow $Lines[$i]
            $rows = [System.Collections.Generic.List[object]]::new()
            $i += 2
            while ($i -lt $Lines.Count) {
                $rowLine = $Lines[$i].Trim()
                if (-not $rowLine.StartsWith("|")) { break }
                $row = Split-MarkdownRow $Lines[$i]
                $rows.Add($row) | Out-Null
                $i++
            }
            return [pscustomobject]@{
                Header = $header
                Rows   = $rows
            }
        }
        $i++
    }

    return $null
}

function Parse-MarkdownToItems {
    param(
        [string[]]$Lines,
        [object]$InjectedTestCasesTable = $null
    )

    $items = [System.Collections.Generic.List[object]]::new()
    $inCodeBlock = $false

    $i = 0
    while ($i -lt $Lines.Count) {
        $line = $Lines[$i]
        $trimmed = $line.TrimEnd()
        $stripped = $trimmed.Trim()

        if ($stripped -eq '[[PAGEBREAK]]') {
            Add-PageBreak -Items $items
            $i++
            continue
        }

        if ($stripped -eq '[[TESTCASES_TABLE]]') {
            if ($null -ne $InjectedTestCasesTable) {
                Add-Table -Items $items -Header $InjectedTestCasesTable.Header -Rows $InjectedTestCasesTable.Rows
            }
            $i++
            continue
        }

        if ($stripped -match '^\[\[IMG:(activity|usecase|er|dfd|class)\]\]$') {
            Add-Image -Items $items -Key $Matches[1]
            $i++
            continue
        }

        if ($stripped -match '^```') {
            $inCodeBlock = -not $inCodeBlock
            $i++
            continue
        }

        if (-not $inCodeBlock -and $i -lt $Lines.Count - 1 -and $stripped.StartsWith("|") -and (Is-MarkdownDelimiterRow $Lines[$i + 1])) {
            $header = Split-MarkdownRow $Lines[$i]
            $rows = [System.Collections.Generic.List[object]]::new()
            $i += 2
            while ($i -lt $Lines.Count) {
                $rowCandidate = $Lines[$i].Trim()
                if (-not $rowCandidate.StartsWith("|")) { break }
                $rows.Add((Split-MarkdownRow $Lines[$i])) | Out-Null
                $i++
            }
            Add-Table -Items $items -Header $header -Rows $rows
            continue
        }

        if ($inCodeBlock) {
            if ([string]::IsNullOrWhiteSpace($trimmed)) {
                Add-Paragraph -Items $items -Text ""
            }
            else {
                Add-Paragraph -Items $items -Text $trimmed
            }
            $i++
            continue
        }

        if ($trimmed -match '^###\s+(.+)$') {
            Add-Paragraph -Items $items -Text $Matches[1] -Style "31"
        }
        elseif ($trimmed -match '^##\s+(.+)$') {
            Add-Paragraph -Items $items -Text $Matches[1] -Style "21"
        }
        elseif ($trimmed -match '^#\s+(.+)$') {
            Add-Paragraph -Items $items -Text $Matches[1] -Style "1"
        }
        elseif ($trimmed -match '^[-*]\s+(.+)$') {
            Add-Paragraph -Items $items -Text $Matches[1] -Style "a0"
        }
        elseif ($trimmed -match '^\d+\.\s+(.+)$') {
            Add-Paragraph -Items $items -Text $Matches[1] -Style "a"
        }
        elseif ($trimmed -match '^`(.+)`$') {
            Add-Paragraph -Items $items -Text $Matches[1]
        }
        elseif ([string]::IsNullOrWhiteSpace($trimmed)) {
            Add-Paragraph -Items $items -Text ""
        }
        else {
            Add-Paragraph -Items $items -Text $trimmed
        }

        $i++
    }

    return $items
}

function Build-TableXml {
    param([object]$TableObj)

    $header = @($TableObj.Header)
    $rows = @($TableObj.Rows)
    $colCount = $header.Count
    foreach ($row in $rows) {
        if ($row.Count -gt $colCount) { $colCount = $row.Count }
    }

    if ($colCount -le 0) {
        return ""
    }

    $cellWidth = [Math]::Floor(9000 / $colCount)
    if ($cellWidth -lt 800) { $cellWidth = 800 }

    $gridCols = New-Object System.Collections.Generic.List[string]
    for ($i = 0; $i -lt $colCount; $i++) {
        $gridCols.Add("<w:gridCol w:w='$cellWidth'/>") | Out-Null
    }

    $rowXml = New-Object System.Collections.Generic.List[string]

    $headerCells = New-Object System.Collections.Generic.List[string]
    for ($i = 0; $i -lt $colCount; $i++) {
        $txt = ""
        if ($i -lt $header.Count) { $txt = Escape-Xml $header[$i] }
        $headerCells.Add("<w:tc><w:tcPr><w:tcW w:w='$cellWidth' w:type='dxa'/><w:shd w:val='clear' w:color='auto' w:fill='D9E1F2'/><w:vAlign w:val='center'/></w:tcPr><w:p><w:r><w:rPr><w:b/></w:rPr><w:t xml:space='preserve'>$txt</w:t></w:r></w:p></w:tc>") | Out-Null
    }
    $rowXml.Add("<w:tr>" + ($headerCells -join "") + "</w:tr>") | Out-Null

    foreach ($row in $rows) {
        $cells = New-Object System.Collections.Generic.List[string]
        for ($i = 0; $i -lt $colCount; $i++) {
            $txt = ""
            if ($i -lt $row.Count) { $txt = Escape-Xml ([string]$row[$i]) }
            $cells.Add("<w:tc><w:tcPr><w:tcW w:w='$cellWidth' w:type='dxa'/><w:vAlign w:val='top'/></w:tcPr><w:p><w:r><w:t xml:space='preserve'>$txt</w:t></w:r></w:p></w:tc>") | Out-Null
        }
        $rowXml.Add("<w:tr>" + ($cells -join "") + "</w:tr>") | Out-Null
    }

    return "<w:tbl xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'><w:tblPr><w:tblW w:w='0' w:type='auto'/><w:tblBorders><w:top w:val='single' w:sz='8' w:space='0' w:color='1F2937'/><w:left w:val='single' w:sz='8' w:space='0' w:color='1F2937'/><w:bottom w:val='single' w:sz='8' w:space='0' w:color='1F2937'/><w:right w:val='single' w:sz='8' w:space='0' w:color='1F2937'/><w:insideH w:val='single' w:sz='6' w:space='0' w:color='9CA3AF'/><w:insideV w:val='single' w:sz='6' w:space='0' w:color='9CA3AF'/></w:tblBorders><w:tblCellMar><w:top w:w='60' w:type='dxa'/><w:left w:w='60' w:type='dxa'/><w:bottom w:w='60' w:type='dxa'/><w:right w:w='60' w:type='dxa'/></w:tblCellMar></w:tblPr><w:tblGrid>" + ($gridCols -join "") + "</w:tblGrid>" + ($rowXml -join "") + "</w:tbl>"
}

function Build-DocumentXml {
    param(
        [string]$Template,
        [System.Collections.Generic.List[object]]$Items
    )

    $zip = [IO.Compression.ZipFile]::OpenRead($Template)
    try {
        $docEntry = $zip.Entries | Where-Object { $_.FullName -eq "word/document.xml" }
        if ($null -eq $docEntry) {
            throw "word/document.xml not found in template."
        }

        $reader = New-Object IO.StreamReader($docEntry.Open())
        $rawXml = $reader.ReadToEnd()
        $reader.Close()
    }
    finally {
        $zip.Dispose()
    }

    [xml]$docXml = $rawXml
    $ns = New-Object System.Xml.XmlNamespaceManager($docXml.NameTable)
    $ns.AddNamespace("w", "http://schemas.openxmlformats.org/wordprocessingml/2006/main")

    $body = $docXml.SelectSingleNode("//w:body", $ns)
    if ($null -eq $body) {
        throw "w:body not found in template."
    }

    $sectPr = $docXml.SelectSingleNode("//w:body/w:sectPr", $ns)
    if ($null -eq $sectPr) {
        throw "w:sectPr not found in template."
    }
    $sectClone = $sectPr.CloneNode($true)

    while ($body.HasChildNodes) {
        [void]$body.RemoveChild($body.FirstChild)
    }

    $imageMap = @{
        activity = @{ Rid = "rId8"; Cx = "5760000"; Cy = "2600000"; DocPrId = "1"; DocPrName = "Picture 1"; FileName = "activity_custom.png" }
        usecase  = @{ Rid = "rId9"; Cx = "5000000"; Cy = "6500000"; DocPrId = "2"; DocPrName = "Picture 2"; FileName = "usecase_custom.png" }
        er       = @{ Rid = "rId10"; Cx = "5760000"; Cy = "2600000"; DocPrId = "3"; DocPrName = "Picture 3"; FileName = "er_custom.png" }
        dfd      = @{ Rid = "rId11"; Cx = "5760000"; Cy = "2600000"; DocPrId = "4"; DocPrName = "Picture 4"; FileName = "dfd_custom.png" }
        class    = @{ Rid = "rId12"; Cx = "5000000"; Cy = "5600000"; DocPrId = "5"; DocPrName = "Picture 5"; FileName = "class_custom.png" }
    }

    foreach ($item in $Items) {
        if ($item.Type -eq "pagebreak") {
            $frag = $docXml.CreateDocumentFragment()
            $frag.InnerXml = "<w:p xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'><w:r><w:br w:type='page'/></w:r></w:p>"
            [void]$body.AppendChild($frag)
            continue
        }

        if ($item.Type -eq "image") {
            if (-not $imageMap.ContainsKey($item.Key)) {
                continue
            }

            $img = $imageMap[$item.Key]
            $imgXml = @"
<w:p xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'>
  <w:r>
    <w:rPr>
      <w:noProof />
      <w:lang w:val='ru-RU' w:eastAsia='ru-RU' />
    </w:rPr>
    <w:drawing>
      <wp:inline distT='0' distB='0' distL='0' distR='0' xmlns:wp='http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing'>
        <wp:extent cx='$($img.Cx)' cy='$($img.Cy)' />
        <wp:effectExtent l='0' t='0' r='0' b='0' />
        <wp:docPr id='$($img.DocPrId)' name='$($img.DocPrName)' />
        <wp:cNvGraphicFramePr>
          <a:graphicFrameLocks xmlns:a='http://schemas.openxmlformats.org/drawingml/2006/main' noChangeAspect='1' />
        </wp:cNvGraphicFramePr>
        <a:graphic xmlns:a='http://schemas.openxmlformats.org/drawingml/2006/main'>
          <a:graphicData uri='http://schemas.openxmlformats.org/drawingml/2006/picture'>
            <pic:pic xmlns:pic='http://schemas.openxmlformats.org/drawingml/2006/picture'>
              <pic:nvPicPr>
                <pic:cNvPr id='0' name='$($img.FileName)' />
                <pic:cNvPicPr />
              </pic:nvPicPr>
              <pic:blipFill>
                <a:blip r:embed='$($img.Rid)' xmlns:r='http://schemas.openxmlformats.org/officeDocument/2006/relationships' />
                <a:stretch><a:fillRect /></a:stretch>
              </pic:blipFill>
              <pic:spPr>
                <a:xfrm>
                  <a:off x='0' y='0' />
                  <a:ext cx='$($img.Cx)' cy='$($img.Cy)' />
                </a:xfrm>
                <a:prstGeom prst='rect'><a:avLst /></a:prstGeom>
              </pic:spPr>
            </pic:pic>
          </a:graphicData>
        </a:graphic>
      </wp:inline>
    </w:drawing>
  </w:r>
</w:p>
"@
            $frag = $docXml.CreateDocumentFragment()
            $frag.InnerXml = $imgXml
            [void]$body.AppendChild($frag)
            continue
        }

        if ($item.Type -eq "table") {
            $tblXml = Build-TableXml -TableObj $item
            if (-not [string]::IsNullOrWhiteSpace($tblXml)) {
                $frag = $docXml.CreateDocumentFragment()
                $frag.InnerXml = $tblXml
                [void]$body.AppendChild($frag)
                $after = $docXml.CreateDocumentFragment()
                $after.InnerXml = "<w:p xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'/>"
                [void]$body.AppendChild($after)
            }
            continue
        }

        $pPrParts = New-Object System.Collections.Generic.List[string]
        if (-not [string]::IsNullOrWhiteSpace($item.Style)) {
            $pPrParts.Add("<w:pStyle w:val='" + (Escape-Xml $item.Style) + "'/>") | Out-Null
        }
        if (-not [string]::IsNullOrWhiteSpace($item.Align)) {
            $pPrParts.Add("<w:jc w:val='" + (Escape-Xml $item.Align) + "'/>") | Out-Null
        }

        $pPrXml = ""
        if ($pPrParts.Count -gt 0) {
            $pPrXml = "<w:pPr>" + ($pPrParts -join "") + "</w:pPr>"
        }

        $textEscaped = Escape-Xml $item.Text
        if ([string]::IsNullOrEmpty($textEscaped)) {
            $pXml = "<w:p xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'>" + $pPrXml + "</w:p>"
        }
        else {
            $pXml = "<w:p xmlns:w='http://schemas.openxmlformats.org/wordprocessingml/2006/main'>" + $pPrXml + "<w:r><w:t xml:space='preserve'>" + $textEscaped + "</w:t></w:r></w:p>"
        }

        $frag = $docXml.CreateDocumentFragment()
        $frag.InnerXml = $pXml
        [void]$body.AppendChild($frag)
    }

    [void]$body.AppendChild($sectClone)
    return $docXml.OuterXml
}

function Save-FromTemplate {
    param(
        [string]$Template,
        [string]$Output,
        [string]$DocumentXml,
        [bool]$UseCustomDiagramImages
    )

    $tempDir = Join-Path $env:TEMP ("zarina_report_" + [Guid]::NewGuid().ToString("N"))
    $tempZip = Join-Path $env:TEMP ("zarina_report_" + [Guid]::NewGuid().ToString("N") + ".zip")

    [IO.Compression.ZipFile]::ExtractToDirectory($Template, $tempDir)

    $docPath = Join-Path $tempDir "word\\document.xml"
    $utf8 = [System.Text.UTF8Encoding]::new($false)
    [System.IO.File]::WriteAllText($docPath, $DocumentXml, $utf8)

    if ($UseCustomDiagramImages) {
        $base = Join-Path (Get-Location).Path "Docs\\Diagrams\\Rendered"
        $imageReplacements = @{
            "image1.png" = "activity_custom.png"
            "image2.png" = "usecase_custom.png"
            "image3.png" = "er_custom.png"
            "image4.png" = "dfd_custom.png"
            "image5.png" = "class_custom.png"
        }

        foreach ($target in $imageReplacements.Keys) {
            $srcPath = Join-Path $base $imageReplacements[$target]
            $dstPath = Join-Path $tempDir ("word\\media\\" + $target)
            if (Test-Path -LiteralPath $srcPath) {
                Copy-Item -LiteralPath $srcPath -Destination $dstPath -Force
            }
        }
    }

    if (Test-Path -LiteralPath $Output) {
        Remove-Item -LiteralPath $Output -Force
    }

    [IO.Compression.ZipFile]::CreateFromDirectory($tempDir, $tempZip)
    Move-Item -LiteralPath $tempZip -Destination $Output -Force
    Remove-Item -LiteralPath $tempDir -Recurse -Force
}

$templatePathResolved = Resolve-TemplatePath -Current $TemplatePath
$outputPathResolved = Resolve-OutputPath -Current $OutputDocxPath
$lines = Read-LinesUtf8 -Path $SourceMarkdownPath

$testCasesTable = $null
if (Test-Path -LiteralPath $TestCasesMarkdownPath) {
    $tcLines = Read-LinesUtf8 -Path $TestCasesMarkdownPath
    $testCasesTable = Get-FirstMarkdownTableFromLines -Lines $tcLines
}

$items = Parse-MarkdownToItems -Lines $lines -InjectedTestCasesTable $testCasesTable
$xml = Build-DocumentXml -Template $templatePathResolved -Items $items
Save-FromTemplate -Template $templatePathResolved -Output $outputPathResolved -DocumentXml $xml -UseCustomDiagramImages:(-not $DisableCustomDiagramImages)

$result = Get-Item -LiteralPath $outputPathResolved
Write-Output ("CREATED: " + $result.FullName)
Write-Output ("SIZE: " + $result.Length)
