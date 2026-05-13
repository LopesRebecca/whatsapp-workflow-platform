FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY WhatsAppWorkflow.sln ./
COPY Directory.Build.props ./
COPY src ./src
COPY tests ./tests

RUN dotnet restore src/WhatsAppWorkflow.Api/WhatsAppWorkflow.Api.csproj
RUN dotnet publish src/WhatsAppWorkflow.Api/WhatsAppWorkflow.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "WhatsAppWorkflow.Api.dll"]
