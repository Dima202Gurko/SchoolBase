FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PerformanceAnalysis.Api/PerformanceAnalysis.Api.csproj", "PerformanceAnalysis.Api/"]
RUN dotnet restore "PerformanceAnalysis.Api/PerformanceAnalysis.Api.csproj"
COPY PerformanceAnalysis.Api/ PerformanceAnalysis.Api/
WORKDIR "/src/PerformanceAnalysis.Api"
RUN dotnet build "PerformanceAnalysis.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PerformanceAnalysis.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PerformanceAnalysis.Api.dll"]FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["PerformanceAnalysis.Api/PerformanceAnalysis.Api.csproj", "PerformanceAnalysis.Api/"]
RUN dotnet restore "PerformanceAnalysis.Api/PerformanceAnalysis.Api.csproj"
COPY PerformanceAnalysis.Api/ PerformanceAnalysis.Api/
WORKDIR "/src/PerformanceAnalysis.Api"
RUN dotnet build "PerformanceAnalysis.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PerformanceAnalysis.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
EXPOSE 8081
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PerformanceAnalysis.Api.dll"]
