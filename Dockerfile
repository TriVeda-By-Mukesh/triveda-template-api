FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Directory.Build.props .
COPY src/TrivedaTemplate.Domain/TrivedaTemplate.Domain.csproj src/TrivedaTemplate.Domain/
COPY src/TrivedaTemplate.Application/TrivedaTemplate.Application.csproj src/TrivedaTemplate.Application/
COPY src/TrivedaTemplate.Infrastructure/TrivedaTemplate.Infrastructure.csproj src/TrivedaTemplate.Infrastructure/
COPY src/TrivedaTemplate.Api/TrivedaTemplate.Api.csproj src/TrivedaTemplate.Api/
RUN dotnet restore src/TrivedaTemplate.Api/TrivedaTemplate.Api.csproj

COPY src/ src/
RUN dotnet publish src/TrivedaTemplate.Api/TrivedaTemplate.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "TrivedaTemplate.Api.dll"]
