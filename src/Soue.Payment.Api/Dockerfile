FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY teste-soue.sln .
COPY src/Soue.Payment.Domain/Soue.Payment.Domain.csproj ./src/Soue.Payment.Domain/
COPY src/Soue.Payment.Api/Soue.Payment.Api.csproj ./src/Soue.Payment.Api/
RUN dotnet restore
COPY ./src/ ./src/
WORKDIR /app/src/Soue.Payment.Api
RUN dotnet publish -c Release -o out
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/src/Soue.Payment.Api/out ./
ENTRYPOINT ["dotnet", "Soue.Payment.Api.dll"]