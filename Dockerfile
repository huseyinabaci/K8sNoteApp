# Build a�amas�
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish K8sNoteApp.API/K8sNoteApp.API.csproj -c Release -o out

# Runtime a�amas�
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "K8sNoteApp.API.dll"]