FROM mcr.microsoft.com/dotnet/sdk:8.0-alpine AS build
WORKDIR /src

COPY Presentation.Common/Presentation.Common.csproj ./Presentation.Common/
COPY Presentation.Context/Presentation.Context.csproj ./Presentation.Context/
COPY Presentation.Extensions/Presentation.Extensions.csproj ./Presentation.Extensions/
COPY Presentation.Models/Presentation.Models.csproj ./Presentation.Models/
COPY Presentation.Repository/Presentation.Repository.csproj ./Presentation.Repository/
COPY Presentation.Services/Presentation.Services.csproj ./Presentation.Services/
COPY Presentation.SystemManagement.API/Presentation.SystemManagement.API.csproj ./Presentation.SystemManagement.API/
COPY CommonLibrary/CommonLibrary.csproj ./CommonLibrary/

RUN dotnet restore Presentation.SystemManagement.API/Presentation.SystemManagement.API.csproj

COPY . .

RUN dotnet publish Presentation.SystemManagement.API/Presentation.SystemManagement.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:DebugType=None \
    /p:DebugSymbols=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS runtime

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:5243
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

RUN apk add --no-cache \
    curl \
    icu-libs \
    icu-data-full \
    && addgroup -g 1001 -S appgroup \
    && adduser -u 1001 -S appuser -G appgroup \
    && mkdir -p /app \
    && chown -R appuser:appgroup /app

WORKDIR /app

COPY --from=build --chown=appuser:appgroup /app/publish .

USER appuser

EXPOSE 5243

HEALTHCHECK --interval=30s --timeout=10s --start-period=15s --retries=3 \
    CMD curl -f http://localhost:5243/health || exit 1

ENTRYPOINT ["dotnet", "Presentation.SystemManagement.API.dll"]
