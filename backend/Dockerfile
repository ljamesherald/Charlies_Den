# Multi-stage build: the large SDK image compiles the app, and only the
# small ASP.NET runtime image ships. Build context is the /backend folder.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy only the files that affect package restore first, so Docker can cache
# the restore layer and skip it when only .cs files change.
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/CharliesDen.Domain/CharliesDen.Domain.csproj src/CharliesDen.Domain/
COPY src/CharliesDen.Application/CharliesDen.Application.csproj src/CharliesDen.Application/
COPY src/CharliesDen.Infrastructure/CharliesDen.Infrastructure.csproj src/CharliesDen.Infrastructure/
COPY src/CharliesDen.Api/CharliesDen.Api.csproj src/CharliesDen.Api/
RUN dotnet restore src/CharliesDen.Api/CharliesDen.Api.csproj

COPY src/ src/
RUN dotnet publish src/CharliesDen.Api/CharliesDen.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# The official images include a non-root "app" user; don't run as root.
USER $APP_UID
ENTRYPOINT ["dotnet", "CharliesDen.Api.dll"]
