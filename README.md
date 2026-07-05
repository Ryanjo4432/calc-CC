# CalcApp — a beginner's CI/CD playground

A tiny C# calculator whose real purpose is to demonstrate **CI/CD with GitHub Actions**.

## Project layout

```
├── src/CalcApp/              the app (Calculator.cs = logic, Program.cs = entry point)
├── tests/CalcApp.Tests/      unit tests (xUnit)
└── .github/workflows/ci-cd.yml   the CI/CD pipeline — read this file, it's commented!
```

## Run it locally

```
dotnet run --project src/CalcApp    # run the app
dotnet test                         # run the tests
```

## What is CI/CD?

- **CI (Continuous Integration)**: every time code is pushed, a server automatically
  builds it and runs the tests. Broken code gets caught in minutes, not weeks.
- **CD (Continuous Delivery/Deployment)**: if CI passes, the same pipeline packages
  the app (and in real projects, deploys it) — no manual "build a release" steps.

The whole pipeline lives in one file: `.github/workflows/ci-cd.yml`.
GitHub runs it automatically on every push to `main` and on every pull request.

## See it in action

1. Create an empty repo on github.com
2. `git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPO.git`
3. `git push -u origin main`
4. Open the **Actions** tab on your GitHub repo and watch the pipeline run.

## Experiments to try

- Break a test on purpose (change `Assert.Equal(5, ...)` to `6`), push, and watch
  the pipeline fail with a red ❌.
- Fix it, push again, watch it go green ✅.
- Open a pull request and see CI run *before* merging — that's the whole point:
  bad code never reaches `main`.
- Download the packaged app from the **Artifacts** section of a successful run.
