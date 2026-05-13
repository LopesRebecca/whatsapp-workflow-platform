FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY WhatsAppWorkflow.sln ./
COPY Directory.Build.props ./
COPY src ./src
COPY tests ./tests

RUN dotnet restore src/WhatsAppWorkflow.Workers/WhatsAppWorkflow.Workers.csproj
RUN dotnet publish src/WhatsAppWorkflow.Workers/WhatsAppWorkflow.Workers.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WhatsAppWorkflow.Workers.dll"]
