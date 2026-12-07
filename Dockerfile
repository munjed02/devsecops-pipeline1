FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY DevSecOps.Api/DevSecOps.Api.csproj DevSecOps.Api/

RUN dotnet restore DevSecOps.Api/DevSecOps.Api.csproj

COPY DevSecOps.Api/ DevSecOps.Api/

RUN dotnet publish DevSecOps.Api/DevSecOps.Api.csproj \
    -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "DevSecOps.Api.dll"]