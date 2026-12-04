FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY Kanban.Database/ Kanban.Database/
RUN dotnet publish Kanban.Database/Kanban.Database.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish ./
RUN mkdir -p /app/data && chown ${APP_UID}:${APP_UID} /app/data
USER ${APP_UID}
ENTRYPOINT ["dotnet", "Kanban.Database.dll"]