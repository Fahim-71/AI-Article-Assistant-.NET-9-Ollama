FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["AI.Tutorial/AI.Tutorial.csproj", "AI.Tutorial/"]
RUN dotnet restore "AI.Tutorial/AI.Tutorial.csproj"
COPY . .
WORKDIR /src/AI.Tutorial
RUN dotnet publish "AI.Tutorial.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "AI.Tutorial.dll"]
