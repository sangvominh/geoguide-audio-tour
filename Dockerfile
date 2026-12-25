FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/GeoGuide.Cms/GeoGuide.Cms.csproj src/GeoGuide.Cms/
RUN dotnet restore src/GeoGuide.Cms/GeoGuide.Cms.csproj
COPY src/GeoGuide.Cms/ src/GeoGuide.Cms/
RUN dotnet publish src/GeoGuide.Cms/GeoGuide.Cms.csproj -c Release --no-restore -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir -p wwwroot/static/audio && chown -R $APP_UID wwwroot/static/audio
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "GeoGuide.Cms.dll"]
