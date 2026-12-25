# GeoGuide CMS

ASP.NET Core MVC app cung cap:

- CMS CRUD cho POI
- API `GET /api/pois`
- API `GET /api/pois/{id}`
- API `POST /api/logs/playback`

## Env vars

- `ConnectionStrings__DefaultConnection`: chuoi ket noi PostgreSQL
- `POSTGRES_CONNECTION`: fallback neu khong dung key tren
- `ASPNETCORE_URLS`: tuy chon, vi du `http://localhost:5055`

## Run

1. Tao database PostgreSQL, vi du `geoguide_cms`
2. Cap nhat connection string
3. Chay app:

```powershell
dotnet run --project src/GeoGuide.Cms
```

App tu dong migrate schema va seed 4 POI demo khi khoi dong.

## Deploy (Render + Supabase)

`render.yaml` o thu muc goc mo ta web service chay bang Docker. Khi tao Blueprint tren Render, nhap:

- `ConnectionStrings__DefaultConnection`: chuoi .NET cua Supabase, loai **Session pooler**, dang
  `Host=...pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.<project-ref>;Password=...;SSL Mode=Require;Maximum Pool Size=10`
- `CmsBootstrap__Admin__Password`: mat khau admin lan dau, it nhat 10 ky tu, co chu hoa, chu thuong va so

Mat khau mac dinh chi nam trong `appsettings.Development.json`, khong dung cho ban deploy. Tai khoan tenant demo chi duoc tao khi
co `CmsBootstrap__Tenant__Password` / `CmsBootstrap__VinhKhanhTenant__Password`.

Sau khi deploy, dien dia chi server vao `ProductionBaseUrl` trong `src/GeoGuide.Mobile/Services/PoiApiOptions.cs`;
GitHub Actions se build APK moi.

## Useful URLs

- `/`
- `/PoisAdmin`
- `/api/pois`

## What changed by role

- **User App**: Target backend API consumption is stable.
- **Seller/Owner**: Endpoints for POI submission and AI Advisor.
- **Admin**: Endpoints for review, approval, and rejection.
- **Backend/API**: Implemented reference workflow capabilities like AI Advisor and Localization via UI consoles.
- **Demo limitations**: AI Advisor and TTS APIs are fake implementations intended for UI demo purposes, utilizing hardcoded logic to avoid external dependencies.

## UI-Complete vs API/Placeholder

- **UI-Complete**: Admin Dashboard, Control Center, Workflow Console.
- **API/Placeholder**: AI text generation, text-to-speech audio rendering, offline map tiles generation. All these are mocked via deterministic logic or standard fake JSON responses.
