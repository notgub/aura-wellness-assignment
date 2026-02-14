# Use the nightly .NET 10 SDK for building
FROM mcr.microsoft.com/dotnet/nightly/sdk:latest AS build
WORKDIR /src

# Copy everything
COPY . .

# Restore dependencies
RUN dotnet restore "ClinicPos.Api/ClinicPos.Api.csproj"

# Build the project
WORKDIR "/src/ClinicPos.Api"
RUN dotnet build "ClinicPos.Api.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "ClinicPos.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use the nightly ASP.NET Core runtime for the final image
FROM mcr.microsoft.com/dotnet/nightly/aspnet:latest AS final
WORKDIR /app
ENV DOTNET_ROLL_FORWARD=LatestMajor
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ClinicPos.Api.dll"]
