# Enrollment Lite (Legacy-style Sample)

Small reference app that mirrors a legacy stack:
- **WCF/SOAP** service (.NET Framework 4.8) with BasicHttpBinding
- **Stored Procedures** (SQL Server)
- **Business Rules** library
- **REST Bridge** (Web API 2) so the Angular app can call HTTP/JSON
- **Angular 14** UI

> Recreated on 2025-11-07T16:18:56.226576Z

## Projects
- `Enrollment.Contracts` – Data & service contracts (WCF)
- `Enrollment.BusinessRules` – Example rules (age, state restriction)
- `Enrollment.Data` – Repository using ADO.NET calling sprocs
- `Enrollment.WcfService` – SOAP service hosting AddEnrollment/GetEnrollment
- `Enrollment.RestBridge` – Simple REST wrapper that calls the SOAP service
- `Enrollment.UI` – Angular 14 app

## Database
Run scripts in `/Database` on SQL Server (in any order after table):

```sql
Database/CreateMemberTable.sql
Database/usp_AddEnrollment.sql
Database/usp_GetEnrollmentById.sql
Database/usp_GetAllEnrollments.sql
Database/usp_UpdateEnrollment.sql
Database/usp_DeleteEnrollment.sql

Update connection string in `Enrollment.WcfService/Web.config` -> `EnrollmentDb`.

## How to Run
1. **WCF Service**: Host under IIS/IIS Express or change base address in `Web.config` to your port. Default `http://localhost:5000/EnrollmentService.svc`.
2. **REST Bridge**: Host under IIS/IIS Express at `http://localhost:5001/`. It forwards to the WCF endpoint.
3. **Angular**:
   ```bash
   cd Enrollment.UI
   npm install
   npm start
   ```
   The UI calls `http://localhost:5001/api/enrollments`.

## Notes
- This is intentionally minimal. Add logging, DI, unit tests, and auth as you evolve it.
