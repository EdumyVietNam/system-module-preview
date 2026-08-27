FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY . .

RUN dotnet restore Presentation.SystemManagement.API/Presentation.SystemManagement.API.csproj

RUN dotnet publish Presentation.SystemManagement.API/Presentation.SystemManagement.API.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN adduser --disabled-password --no-create-home appuser
USER appuser

COPY --from=build /app/publish .

EXPOSE 5243

ENTRYPOINT ["dotnet", "Presentation.SystemManagement.API.dll"]
