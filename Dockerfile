FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
COPY certs/ /usr/local/share/ca-certificates/
RUN update-ca-certificates
WORKDIR /src
COPY DemoApi/DemoApi.csproj DemoApi/
RUN dotnet restore DemoApi/DemoApi.csproj
COPY DemoApi/ DemoApi/
RUN dotnet publish DemoApi/DemoApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "DemoApi.dll"]
