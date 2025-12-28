FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080


#Build the Service
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /services
COPY ["/PharCa.DetailsService", "microservices/PharCa.DetailsService/"]
COPY ["/PharCa.Data", "microservices/PharCa.Data/"]
RUN dotnet restore "./microservices/PharCa.DetailsService/PharCa.DetailsService.csproj"
COPY . .
RUN dotnet build "./microservices/PharCa.DetailsService/PharCa.DetailsService.csproj" -c Release -o /app/build

#Publish
FROM build AS publish
RUN dotnet publish "./microservices/PharCa.DetailsService/PharCa.DetailsService.csproj" -c Release -o /app/publish /p:UseAppHost=false

#Production
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PharCa.DetailsService.dll"]