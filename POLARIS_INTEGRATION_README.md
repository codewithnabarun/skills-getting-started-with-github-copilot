# Polaris Integration Guide (.NET + GitHub Actions)

This document explains how Polaris is integrated in this repository and how to maintain it.

## Workflow location

The workflow file is:

- `.github/workflows/polaris-scan.yml`

## What the workflow does

1. Runs on pull requests targeting `main`.
2. Runs on pushes to `main`.
3. Uses path filters so scans run only when .NET service files change.
4. Runs Polaris SAST scan through the Black Duck Security Scan action.
5. Uploads bridge output artifacts even when runs succeed.

Current path scope:

- `service/Calculator/**`
- `service/Calculator.Tests/**`

## Required GitHub configuration

1. Open repository settings in GitHub.
2. Go to Secrets and variables -> Actions.
3. Add secret:
4. `POLARIS_ACCESS_TOKEN`
5. Add repository variable:
6. `POLARIS_SERVER_URL`
7. Add repository variable:
8. `POLARIS_APPLICATION_NAME`
9. Add repository variable:
10. `POLARIS_PROJECT_NAME`

## Required workflow values

These values are read from GitHub Actions configuration:

1. Secret: `POLARIS_ACCESS_TOKEN`
2. Variables: `POLARIS_SERVER_URL`, `POLARIS_APPLICATION_NAME`, `POLARIS_PROJECT_NAME`

You do not need to edit the workflow file for these values after setup.

## Assessment settings

Default settings in workflow env:

1. `POLARIS_ASSESSMENT_TYPES=SAST`
2. `POLARIS_SOURCE_PATH=service`

## Where to find logs and reports

1. GitHub Actions job logs show Polaris execution details.
2. The workflow prints effective Polaris URL, application, project, branch context, and source path.
3. A downloadable artifact named `polaris-bridge-output` is uploaded from each run.
4. Polaris UI shows persisted findings, policy posture, and historical scan metadata.

## How to verify

1. Create a branch and change any file under `service/Calculator` or `service/Calculator.Tests`.
2. Open a PR to `main`.
3. Confirm `Polaris Scan` workflow starts and completes.
4. Merge/push to `main` and confirm it runs again.
5. Confirm scan metadata appears in Polaris for the configured project.

## Troubleshooting

1. Error: missing `POLARIS_ACCESS_TOKEN`.
2. Fix: add `POLARIS_ACCESS_TOKEN` in repository Actions secrets.
3. Error: missing `POLARIS_SERVER_URL`, `POLARIS_APPLICATION_NAME`, or `POLARIS_PROJECT_NAME`.
4. Fix: add the missing repository variable under Settings -> Secrets and variables -> Actions.
5. Error: scan did not trigger.
6. Fix: confirm target branch is `main` and changed files match workflow path filters.
7. Error: workflow passes but Polaris UI does not show expected project data.
8. Fix: verify printed application and project values in workflow logs match the Polaris UI object you opened.

## Maintenance notes

1. Keep action version `blackduck-inc/black-duck-security-scan` updated.
2. Keep path filters aligned with repository structure changes.
3. Expand `POLARIS_ASSESSMENT_TYPES` only when additional assessment types are required.
