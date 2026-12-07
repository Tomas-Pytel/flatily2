# Stage 1: build with the full .NET SDK.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# global.json pins the SDK version, so it must be there before the first dotnet command.
COPY ["global.json", "./"]

# Copy only the project file and restore first. This layer stays cached until the .csproj changes,
# so code changes do not download NuGet packages again.
COPY ["Flatily.Api/Flatily.Api.csproj", "Flatily.Api/"]
RUN dotnet restore "Flatily.Api/Flatily.Api.csproj"

# Copy the API source only. Test projects do not belong in the image.
COPY Flatily.Api/ Flatily.Api/

# Packages are already restored above. UseAppHost=false skips the native executable
RUN dotnet publish "Flatily.Api/Flatily.Api.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Stage 2: runtime image. ASP.NET Core runtime only, no SDK and no source code.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Run as the non-root user that the base image provides.
USER $APP_UID

# Documentation only: the base image already listens on 8080 (ASPNETCORE_HTTP_PORTS).
EXPOSE 8080

# Exec form: dotnet gets SIGTERM directly and can shut down cleanly.
ENTRYPOINT ["dotnet", "Flatily.Api.dll"]
