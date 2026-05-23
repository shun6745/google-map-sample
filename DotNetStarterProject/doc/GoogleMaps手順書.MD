# Google Maps API 手順書

この手順書は `DotNetStarterProject` に実装済みの Google Maps 表示機能を基準にしています。

## 前提

- ASP.NET Core MVC アプリケーション
- Google Maps Platform の API キーを発行済み
- 有効化する API: `Maps JavaScript API`
- API キーは Git に含めない

## 1. Google Cloud 側の設定

Google Cloud Console で以下を設定します。

1. Google Cloud プロジェクトを作成
2. Billing を有効化
3. `Maps JavaScript API` を有効化
4. API キーを作成
5. API キーに制限を設定

開発中の HTTP リファラー制限例:

```text
http://localhost:5005/*
```

本番環境では本番ドメインを追加します。

```text
https://example.com/*
```

API 制限では `Maps JavaScript API` のみ許可します。

## 2. API キーの保存場所

API キーは以下のローカル専用ファイルに設定します。

```text
DotNetStarterProject/appsettings.Local.json
```

設定例:

```json
{
  "GoogleMaps": {
    "ApiKey": "AIzaSyxxxxxxxxxxxxxxxxxxxxxxxxxxxx"
  }
}
```

`appsettings.Local.json` は `.gitignore` に追加済みのため、Git には含まれません。

共有用のサンプルは以下です。

```text
DotNetStarterProject/appsettings.Local.example.json
```

## 3. 設定ファイルの読み込み

`Program.cs` で `appsettings.Local.json` を追加読み込みしています。

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
```

この設定により、`GoogleMaps:ApiKey` を `IConfiguration` から取得できます。

## 4. Controller

`HomeController` で API キーを ViewModel に渡します。

```csharp
return View(new HomeIndexViewModel
{
    SampleItems = sampleItems,
    GoogleMapsApiKey = _configuration["GoogleMaps:ApiKey"] ?? string.Empty
});
```

## 5. ViewModel

作成先:

```text
Models/HomeIndexViewModel.cs
```

```csharp
namespace DotNetStarterProject.Models;

public sealed class HomeIndexViewModel
{
    public IReadOnlyList<SampleItem> SampleItems { get; init; } = [];

    public string GoogleMapsApiKey { get; init; } = string.Empty;
}
```

## 6. View

作成先:

```text
Views/Home/Index.cshtml
```

API キーが設定されている場合のみ Google Maps JavaScript API を読み込みます。

```cshtml
@if (hasGoogleMapsApiKey)
{
    @section Scripts {
        <script>
            window.initMap = function () {
                const tokyoStation = { lat: 35.681236, lng: 139.767125 };
                const map = new google.maps.Map(document.getElementById("map"), {
                    center: tokyoStation,
                    zoom: 15,
                    mapTypeControl: false,
                    streetViewControl: false
                });

                new google.maps.Marker({
                    position: tokyoStation,
                    map,
                    title: "東京駅"
                });
            };
        </script>
        <script src="https://maps.googleapis.com/maps/api/js?key=@Model.GoogleMapsApiKey&callback=initMap" async defer></script>
    }
}
```

## 7. 動作確認

API キーを `appsettings.Local.json` に設定後、アプリを起動します。

```bash
dotnet run --project DotNetStarterProject/DotNetStarterProject.csproj --urls http://localhost:5005
```

ブラウザで以下にアクセスします。

```text
http://localhost:5005
```

ログイン後、ホーム画面に東京駅周辺の地図が表示されます。

## 8. 注意点

- API キーを `.cshtml`、`.cs`、`appsettings.json`、`appsettings.Development.json` に直接書かない
- Google Cloud Console で HTTP リファラー制限を必ず設定する
- API 制限で `Maps JavaScript API` のみに絞る
- 公開前に予算アラートを設定する
- API キーを誤って Git にコミットした場合は、Google Cloud Console でキーを再発行する
