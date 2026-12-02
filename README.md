# 14441-api-consumer-dotnet

Sample ASP.NET Core (.NET 10) minimal API that consumes the DevSecOps templates
([`thesebaz007/14441-devsecops-templates`](https://github.com/thesebaz007/14441-devsecops-templates)).

| Endpoint | |
|---|---|
| `GET /health` | liveness |
| `GET /version` | version, commit and environment of the running build |
| `GET/POST /api/customers` | in-memory sample resource |
| `GET /openapi/v1.json` | OpenAPI document |

## Release
1. `git switch -c release/vX.Y.Z main` and push.
2. Open a PR to `main`: `ci → dev → qa → prod` runs; prod waits for approval.
3. When `deploy / prod / deploy` is green, merge. `vX.Y.Z` is tagged on main.

Pipeline config lives in [`devsecops/`](devsecops) (AzDO vars-file format, reused as-is).

## Local
```bash
dotnet test src/SampleApi.sln
dotnet run --project src/SampleApi
```
