# BUILD
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build

WORKDIR /src
COPY PacketLossChecker.csproj .
RUN dotnet restore PacketLossChecker.csproj

COPY . .
RUN dotnet publish PacketLossChecker.csproj -c Release -o /app --no-restore

# RUN
FROM mcr.microsoft.com/dotnet/runtime:11.0

WORKDIR /app

COPY --from=build /app .

ENTRYPOINT ["dotnet", "PacketLossChecker.dll"]
