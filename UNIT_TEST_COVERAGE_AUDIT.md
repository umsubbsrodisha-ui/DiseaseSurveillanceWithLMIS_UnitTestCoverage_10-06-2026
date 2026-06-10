# Unit Test Coverage Audit - 10-06-2026 Disease Surveillance with LMIS

## Handler inventory

- `Surveillance.Application/Features/Cases/Commands/CreateCaseHandler.cs` — existing/added tests: CreateCaseHandlerDeepTests.cs, CreateCaseHandlerTests.cs, CreateCaseHandlerValidationTests.cs
- `Surveillance.Application/Features/Cases/Commands/UpdateCaseHandler.cs` — existing/added tests: UpdateCaseHandlerTests.cs, UpdateCaseStatusHandlerTests.cs
- `Surveillance.Application/Features/Cases/Commands/UpdateCaseStatusHandler.cs` — existing/added tests: HandlerBranchCompletionTests.cs, UpdateCaseStatusHandlerTests.cs
- `Surveillance.Application/Features/Cases/Queries/GetAllLabTestsHandler.cs` — existing/added tests: GetAllLabTestsHandlerTests.cs
- `Surveillance.Application/Features/Cases/Queries/GetAllSampleTypesHandler.cs` — existing/added tests: GetAllSampleTypesHandlerTests.cs
- `Surveillance.Application/Features/Cases/Queries/GetAllSymptomsHandler.cs` — existing/added tests: GetAllSymptomsHandlerTests.cs
- `Surveillance.Application/Features/Cases/Queries/GetCaseByIdHandler.cs` — existing/added tests: GetCaseByIdHandlerTests.cs, HandlerBranchCompletionTests.cs
- `Surveillance.Application/Features/Cases/Queries/GetCaseForEditHandler.cs` — existing/added tests: GetCaseForEditHandlerTests.cs, HandlerBranchCompletionTests.cs
- `Surveillance.Application/Features/Cases/Queries/GetCommunicableRecordsQueryHandler.cs` — existing/added tests: GetCommunicableRecordsHandlerTests.cs
- `Surveillance.Application/Features/Dashboard/Queries/GetDashboardSummaryHandler.cs` — existing/added tests: GetDashboardSummaryHandlerTests.cs
- `Surveillance.Application/Features/Dashboard/Queries/GetFacilityDiseaseBreakdownHandler.cs` — existing/added tests: GetFacilityDiseaseBreakdownHandlerTests.cs
- `Surveillance.Application/Features/Facilities/Queries/GetCasesByFacilityHandler.cs` — existing/added tests: GetCasesByFacilityHandlerTests.cs
- `Surveillance.Application/Features/GIS/Queries/GetCaseLocationsHandler.cs` — existing/added tests: GetCaseLocationsHandlerTests.cs
- `Surveillance.Application/Features/GIS/Queries/GetWardCaseCountsHandler.cs` — existing/added tests: GetWardCaseCountsHandlerTests.cs
- `Surveillance.Application/Features/Lab/Commands/EnterLabResultHandler.cs` — existing/added tests: EnterLabResultHandlerDeepTests.cs, EnterLabResultHandlerTests.cs, HandlerBranchCompletionTests.cs
- `Surveillance.Application/Features/Lab/Queries/GetCaseLabReportByCaseIdHandler.cs` — existing/added tests: GetCaseLabReportByCaseIdHandlerTests.cs
- `Surveillance.Application/Features/Lab/Queries/GetLabReportByIdHandler.cs` — existing/added tests: GetLabReportByIdHandlerTests.cs, GetLabReportQueryTests.cs, HandlerBranchCompletionTests.cs
- `Surveillance.Application/Features/Lab/Queries/GetLabWorkbenchHandler.cs` — existing/added tests: GetLabWorkbenchHandlerTests.cs, GetLabWorkbenchQueryTests.cs
- `Surveillance.Application/Features/MasterData/Queries/GetAllDiseasesHandler.cs` — existing/added tests: GetAllDiseasesHandlerTests.cs
- `Surveillance.Application/Features/Notifications/Commands/MarkNotificationsReadHandler.cs` — existing/added tests: HandlerBranchCompletionTests.cs, MarkNotificationsReadHandlerTests.cs
- `Surveillance.Application/Features/Notifications/Queries/GetNotificationsHandler.cs` — existing/added tests: GetNotificationsHandlerDeepTests.cs, GetNotificationsHandlerTests.cs, HandlerBranchCompletionTests.cs
- `Surveillance.Application/Features/Samples/Commands/UpdateSampleStatusHandler.cs` — existing/added tests: HandlerBranchCompletionTests.cs, UpdateSampleStatusHandlerDeepTests.cs, UpdateSampleStatusHandlerTests.cs
- `Surveillance.Application/Features/Samples/Queries/GetSampleQueueHandler.cs` — existing/added tests: GetSampleQueueHandlerTests.cs

## Added in this pass

- `Surveillance.Application.Tests/HandlerBranchCompletionTests.cs` adds branch tests for UpdateCaseStatus, UpdateSampleStatus, EnterLabResult, GetNotifications, MarkNotificationsRead, GetLabReportById, GetCaseById, and GetCaseForEdit.

- `coverage.runsettings` limits coverage measurement to `Surveillance.Application` so Infrastructure/Presentation do not pull handler coverage down.

- `scripts/generate-handler-coverage.ps1` was fixed: `$pkgs` variable had an extra `$`, which would break the script.


## Commands to run locally

```powershell

dotnet test .\Surveillance.Application.Tests\Surveillance.Application.Tests.csproj --collect:"XPlat Code Coverage" --settings .\coverage.runsettings

.\scripts\generate-handler-coverage.ps1

```


## 100% coverage warning

100% line/branch coverage is achievable only after running the report and closing the exact uncovered lines. Handler code contains many branches, null paths, and validation throws, so the coverage XML is the final source of truth.
