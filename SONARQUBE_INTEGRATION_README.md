# SonarQube Cloud Integration Guide (.NET + GitHub Actions)

This document explains how SonarQube Cloud is integrated in this repository and how to maintain it.

## What is already implemented

The workflow file is:

- `.github/workflows/sonarqube-dotnet.yml`

It runs SonarQube Cloud analysis for the .NET service on:

- Pull requests to `main`
- Pushes to `main`

It follows the SonarScanner for .NET flow:

1. `dotnet sonarscanner begin`
2. Build and test with coverage
3. `dotnet sonarscanner end`

## Prerequisites

1. A SonarQube Cloud account and organization.
2. A SonarQube Cloud project for this repository.
3. A token generated in SonarQube Cloud.
4. Repository admin access to set GitHub secrets.

## One-time SonarQube Cloud setup

1. Go to SonarQube Cloud and create/select your organization.
2. Create or import the project for this GitHub repository.
3. Copy these values from SonarQube Cloud:
4. Organization key.
5. Project key.
6. Generate a token for CI use.

## One-time GitHub setup

1. Open repository settings in GitHub.
2. Go to Secrets and variables -> Actions.
3. Create repository secret:
4. Name: `SONAR_TOKEN`
5. Value: token created in SonarQube Cloud.

## Configure workflow values in this repo

Open `.github/workflows/sonarqube-dotnet.yml` and update:

1. `SONAR_ORGANIZATION`
2. `SONAR_PROJECT_KEY`

Current scope is intentionally limited to the .NET service:

- `service/Calculator/**`
- `service/Calculator.Tests/**`

## How coverage is collected

Coverage is generated with `dotnet-coverage` in Cobertura format and imported by SonarQube using:

- `sonar.cs.cobertura.reportsPaths`
- `sonar.coverage.exclusions=**/Program.cs` to exclude the ASP.NET Core entrypoint from unit-test coverage metrics.

Current report output path:

- `service/Calculator.Tests/TestResults/coverage.cobertura.xml`

## Trigger behavior

The workflow triggers on:

1. `pull_request` to `main` for key PR events.
2. `push` to `main`.

Path filters are enabled so non-.NET changes do not trigger this workflow.

## Quality Gate behavior

Quality Gate waiting is enabled:

- `sonar.qualitygate.wait=true`

If the Quality Gate fails, the workflow fails.

## Verify the integration

1. Create a branch and change a file under `service/Calculator` or `service/Calculator.Tests`.
2. Open a pull request targeting `main`.
3. Confirm the `SonarQube .NET Scan` workflow starts.
4. Confirm workflow logs show begin -> build/test/coverage -> end.
5. Confirm analysis appears in SonarQube Cloud for the configured project.
6. Merge and confirm workflow also runs on push to `main`.

## Troubleshooting

1. Error: missing SONAR_TOKEN.
2. Fix: add repository secret `SONAR_TOKEN` in GitHub Actions secrets.
3. Error: organization or project not found.
4. Fix: verify `SONAR_ORGANIZATION` and `SONAR_PROJECT_KEY` values in workflow.
5. Error: no coverage imported.
6. Fix: confirm coverage file path exists and matches `sonar.cs.cobertura.reportsPaths`.
7. Error: workflow did not run.
8. Fix: confirm branch target is `main` and changed files match workflow `paths` filter.
9. Error: You are running CI analysis while Automatic Analysis is enabled.
10. Fix: in SonarQube Cloud, open your project and disable Automatic Analysis so only CI-based analysis is used.
11. Path in SonarQube Cloud UI: Administration -> Analysis Method -> turn off Automatic Analysis.

## Maintenance notes

1. Keep action versions updated periodically.
2. Recheck .NET SDK version in workflow when project target framework changes.
3. Keep path filters aligned if service folders are renamed.
