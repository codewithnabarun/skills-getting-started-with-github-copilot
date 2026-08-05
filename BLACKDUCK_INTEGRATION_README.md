# Black Duck Integration Guide (.NET + GitHub Actions)

This document explains how Black Duck is integrated in this repository and how to maintain it.

## Workflow location

The workflow file is:

- `.github/workflows/blackduck-scan.yml`

## What the workflow does

1. Runs on pull requests targeting `main`.
2. Runs on pushes to `main`.
3. Uses path filters so scans run only when .NET service files change.
4. Runs Black Duck SCA (Detect) with policy checks enabled.
5. Fails the workflow if policy violations or scanner errors are found.
6. Writes scan output artifacts so logs are available even when runs succeed.

Current path scope:

- `service/Calculator/**`
- `service/Calculator.Tests/**`

## Required GitHub configuration

1. Open repository settings in GitHub.
2. Go to Secrets and variables -> Actions.
3. Add secret:
4. `BLACKDUCK_TOKEN`
5. Add repository variable:
6. `BLACKDUCK_URL`
7. Add repository variable:
8. `BLACKDUCK_PROJECT_NAME`
9. Add repository variable:
10. `BLACKDUCK_PROJECT_VERSION`

## Required workflow values

These values are now read from GitHub Actions variables via the `vars` context in `.github/workflows/blackduck-scan.yml`:

1. `BLACKDUCK_URL`
2. `BLACKDUCK_PROJECT_NAME`
3. `BLACKDUCK_PROJECT_VERSION`

You no longer need to edit the workflow file to change those values.

For Polaris setup and configuration, use the dedicated guide in `POLARIS_INTEGRATION_README.md`.

## Scan modes used

The workflow now always uses `INTELLIGENT` scan mode for both pull requests and pushes so scans are persisted to Black Duck project/version history.

## Policy gate behavior

Policy gating is enabled using Detect policy check options. If Black Duck reports policy violations, the job fails.

## Where to find logs and reports

1. GitHub Actions job logs show the Detect command output for each run.
2. The workflow logs print the effective Black Duck URL, project name, project version, source path, event type, and git ref.
3. A downloadable artifact named `blackduck-detect-logs` is uploaded from the Black Duck job.
4. The Black Duck UI shows scan results and policy posture, not the raw CI logs.

## How to verify

1. Create a branch and change any file under `service/Calculator` or `service/Calculator.Tests`.
2. Open a PR to `main`.
3. Confirm `Black Duck Scan` workflow starts and completes.
4. Merge/push to `main` and confirm it runs again.

## Troubleshooting

1. Error: missing `BLACKDUCK_TOKEN`.
2. Fix: add `BLACKDUCK_TOKEN` in repository Actions secrets.
3. Error: missing `BLACKDUCK_URL`, `BLACKDUCK_PROJECT_NAME`, or `BLACKDUCK_PROJECT_VERSION`.
4. Fix: add the missing GitHub Actions repository variable under Settings -> Secrets and variables -> Actions.
5. Error: scan did not trigger.
6. Fix: confirm target branch is `main` and changed files match workflow path filters.
7. Error: policy check failed.
8. Fix: review policy violations in Black Duck and remediate dependencies or update policy rules as appropriate.
9. Error: workflow succeeds but Black Duck version shows no Last Scanned timestamp.
10. Fix: verify the printed project/version in workflow logs matches the exact project/version opened in Black Duck UI.
11. Fix: verify source path contains dependency manifests and restore completed successfully.

## Maintenance notes

1. Keep Detect invocation and workflow actions up to date.
2. Keep path filters aligned with repository structure changes.
3. Keep project and version naming strategy consistent with reporting expectations.