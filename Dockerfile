# 1️. Build stage（建置階段）
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build


WORKDIR /app

# 一次複製整個專案目錄，確保所有相依專案都在
COPY . ./

# 還原 NuGet 套件（確保 nuget.config 存在）
RUN dotnet restore Poker.CMS.Scheduler.sln --configfile nuget.config

# 建置並發布
RUN dotnet publish Poker.CMS.Scheduler.sln -c Release -o /app/publish --no-restore \
    -p:ContinuousIntegrationBuild=true

# 2️. Runtime stage（運行階段）
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime


WORKDIR /app

# 複製已經編譯並發佈的應用程式
COPY --from=build /app/publish .


ENTRYPOINT ["dotnet", "Poker.CMS.Scheduler.Api.dll"]