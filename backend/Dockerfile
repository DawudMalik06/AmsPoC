FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Ams.Api/Ams.Api.csproj Ams.Api/
COPY Ams.Contracts/Ams.Contracts.csproj Ams.Contracts/
COPY Ams.Modules.AcademicStructureAndSync/Ams.Modules.AcademicStructureAndSync.csproj Ams.Modules.AcademicStructureAndSync/
COPY Ams.Modules.AttendanceManagement/Ams.Modules.AttendanceManagement.csproj Ams.Modules.AttendanceManagement/
COPY Ams.Modules.AuthenticationAndUserManagement/Ams.Modules.AuthenticationAndUserManagement.csproj Ams.Modules.AuthenticationAndUserManagement/
COPY Ams.Modules.ReportingAndAnalytics/Ams.Modules.ReportingAndAnalytics.csproj Ams.Modules.ReportingAndAnalytics/

RUN dotnet restore Ams.Api/Ams.Api.csproj

COPY . .
RUN dotnet publish Ams.Api/Ams.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Ams.Api.dll"]