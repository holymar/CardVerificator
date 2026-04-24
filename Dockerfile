FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY src/CardVerificator.Contracts/CardVerificator.Contracts.csproj src/CardVerificator.Contracts/
COPY src/CardVerificator.Api/CardVerificator.Api.csproj src/CardVerificator.Api/
RUN dotnet restore src/CardVerificator.Api/CardVerificator.Api.csproj

COPY . .
RUN dotnet publish src/CardVerificator.Api/CardVerificator.Api.csproj -c Release -o /app/out --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/out .

USER $APP_UID

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000
ENTRYPOINT ["dotnet", "CardVerificator.Api.dll"]
