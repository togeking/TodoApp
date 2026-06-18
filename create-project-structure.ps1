# TodoApp ディレクトリ構成と .gitkeep を作成
$basePath = "C:\Users\demio\MySpace\StudySpace\DotNet\TodoApp"

# 作成するディレクトリのリスト
$directories = @(
    "Documents",
    "src\api\Controllers",
    "src\api\Services",
    "src\api\Services\Interfaces",
    "src\api\Repositories",
    "src\api\Repositories\Interfaces",
    "src\api\Models\DTOs\Requests",
    "src\api\Models\DTOs\Responses",
    "src\api\Models\Entities",
    "src\api\Models\Mappings",
    "src\ui\pages",
    "src\ui\assets\js\components",
    "src\ui\assets\js\pages",
    "src\ui\assets\js\utils",
    "src\ui\assets\js\services",
    "src\ui\assets\css",
    "src\ui\assets\images",
    "src\ui\assets\docs",
    "src\ui\assets\libs"
)

# ディレクトリを作成し、各ディレクトリに .gitkeep を生成
foreach ($dir in $directories) {
    $fullPath = Join-Path $basePath $dir
    New-Item -ItemType Directory -Path $fullPath -Force | Out-Null
    
    # .gitkeep ファイルを作成
    $gitkeepPath = Join-Path $fullPath ".gitkeep"
    New-Item -ItemType File -Path $gitkeepPath -Force | Out-Null
    
    Write-Host "✓ Created: $dir (with .gitkeep)"
}

Write-Host "`nディレクトリ構成と .gitkeep ファイルの作成が完了しました！"