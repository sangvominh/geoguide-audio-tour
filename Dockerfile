FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/GeoGuide.Shared/GeoGuide.Shared.csproj src/GeoGuide.Shared/
COPY src/GeoGuide.Cms/GeoGuide.Cms.csproj src/GeoGuide.Cms/
RUN dotnet restore src/GeoGuide.Cms/GeoGuide.Cms.csproj
COPY src/GeoGuide.Shared/ src/GeoGuide.Shared/
COPY src/GeoGuide.Cms/ src/GeoGuide.Cms/
RUN dotnet publish src/GeoGuide.Cms/GeoGuide.Cms.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "GeoGuide.Cms.dll"]
