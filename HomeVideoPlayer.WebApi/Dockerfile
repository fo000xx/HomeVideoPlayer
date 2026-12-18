FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY HomeVideoPlayer.WebApi/HomeVideoPlayer.WebApi.csproj HomeVideoPlayer.WebApi/
RUN dotnet restore HomeVideoPlayer.WebApi/HomeVideoPlayer.WebApi.csproj
COPY HomeVideoPlayer.WebApi/ HomeVideoPlayer.WebApi/
WORKDIR /src/HomeVideoPlayer.WebApi
RUN dotnet publish HomeVideoPlayer.WebApi.csproj --configuration Release --output /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS development
WORKDIR /src
RUN apt-get update \
    && apt-get install --yes --no-install-recommends ffmpeg libimage-exiftool-perl \
    && ln -s /usr/bin/exiftool /usr/local/bin/ExifTool \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /tmp/dotnet-home /tmp/nuget-packages \
    && chmod 1777 /tmp/dotnet-home /tmp/nuget-packages
COPY HomeVideoPlayer.WebApi/HomeVideoPlayer.WebApi.csproj HomeVideoPlayer.WebApi/
RUN dotnet restore HomeVideoPlayer.WebApi/HomeVideoPlayer.WebApi.csproj
COPY HomeVideoPlayer.WebApi/ HomeVideoPlayer.WebApi/
EXPOSE 8080
CMD ["dotnet", "watch", "run", "--project", "/src/HomeVideoPlayer.WebApi/HomeVideoPlayer.WebApi.csproj", "--no-launch-profile"]

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update \
    && apt-get install --yes --no-install-recommends ffmpeg libimage-exiftool-perl \
    && ln -s /usr/bin/exiftool /usr/local/bin/ExifTool \
    && rm -rf /var/lib/apt/lists/* \
    && mkdir -p /app/data /media/input /media/library /media/backup /media/quarantine \
    && chown -R 1000:1000 /app /media
WORKDIR /app
COPY --from=build --chown=1000:1000 /app/publish .
USER 1000:1000
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "HomeVideoPlayer.WebApi.dll"]
