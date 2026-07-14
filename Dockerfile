FROM mcr.microsoft.com/dotnet/sdk:10.0

WORKDIR /src

COPY . .

RUN dotnet publish -c Release -o /app/publish

WORKDIR /app/publish

CMD ["dotnet", "docker.dll"]