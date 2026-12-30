FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY nuget.config .
COPY FiapConexaoSolidaria.Campaigns/FiapConexaoSolidaria.Campaigns.csproj FiapConexaoSolidaria.Campaigns/
RUN dotnet restore FiapConexaoSolidaria.Campaigns/FiapConexaoSolidaria.Campaigns.csproj

COPY FiapConexaoSolidaria.Campaigns/ FiapConexaoSolidaria.Campaigns/
RUN dotnet publish FiapConexaoSolidaria.Campaigns/FiapConexaoSolidaria.Campaigns.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "FiapConexaoSolidaria.Campaigns.dll"]
