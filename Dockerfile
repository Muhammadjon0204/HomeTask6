# syntax=docker/dockerfile:1

# ---- Build stage ----
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY CoworkingBooking.sln ./
COPY src/CoworkingBooking.Domain/CoworkingBooking.Domain.csproj src/CoworkingBooking.Domain/
COPY src/CoworkingBooking.Application/CoworkingBooking.Application.csproj src/CoworkingBooking.Application/
COPY src/CoworkingBooking.Infrastructure/CoworkingBooking.Infrastructure.csproj src/CoworkingBooking.Infrastructure/
COPY src/CoworkingBooking.API/CoworkingBooking.API.csproj src/CoworkingBooking.API/

RUN dotnet restore src/CoworkingBooking.API/CoworkingBooking.API.csproj

COPY src/ src/

RUN dotnet publish src/CoworkingBooking.API/CoworkingBooking.API.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ---- Runtime stage ----
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_RUNNING_IN_CONTAINER=true

EXPOSE 8080

COPY --from=build /app/publish .

USER app

ENTRYPOINT ["dotnet", "CoworkingBooking.API.dll"]
