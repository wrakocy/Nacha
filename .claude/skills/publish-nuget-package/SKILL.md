---
name: publish-nuget-package
description: Publish a new Wrak.Nacha version to NuGet after a feature or refactor is complete. Use at the end of a change to propose a version bump and cut a release — never push a release tag without the user confirming the exact version number first.
---

# Publishing to NuGet

Publishing happens via [.github/workflows/publish.yml](../../../.github/workflows/publish.yml), triggered by pushing a `vX.Y.Z` tag. That workflow builds, tests, packs, and pushes to NuGet.org using Trusted Publishing (OIDC) — no long-lived API key or secret is stored anywhere (the `NuGet/login` step exchanges the OIDC token for a short-lived key that is used for the push), and this skill never runs `dotnet nuget push` itself. The tag is the workflow's only trigger; never add a manual one (`workflow_dispatch`), because it would skip the release review in step 6.

This repo bumps `<Version>` in `Wrak.Nacha.csproj` for every public-facing change. Follow that pattern.

1. **When a feature or refactor is complete**, ask the user if they want to publish a new package version. Don't publish unprompted.
2. **Propose a version number** based on semver plus this repo's convention:
   - New or changed public API (a new record property, validator rule or option) → bump minor (`1.0.0` → `1.1.0`).
   - Bug fix or internal refactor with no public API change → bump patch (`1.0.0` → `1.0.1`).
   - Breaking change to existing public API or parsing/validation behavior → bump major.
3. **Wait for the user to explicitly confirm the exact version number.** Never proceed on an assumed or previously-suggested version — always get their confirmation of the final X.Y.Z before tagging.
4. **Update `<Version>`** in [Wrak.Nacha/Wrak.Nacha.csproj](../../../Wrak.Nacha/Wrak.Nacha.csproj) to match, if it isn't already there.
5. **Verify the tree is clean before releasing** — run these in order and stop (and fix, or ask the user) if any of them fail or change files:
   ```
   dotnet format Wrak.Nacha.slnx --verify-no-changes
   dotnet build Wrak.Nacha.slnx
   dotnet test Wrak.Nacha.UnitTests/Wrak.Nacha.UnitTests.csproj
   ```
   If `dotnet format --verify-no-changes` fails, run `dotnet format Wrak.Nacha.slnx` to apply fixes, and re-run build and test. Leave the fixes uncommitted: they are reviewed in step 6 and committed in step 7.
   Then check `git status`: the only uncommitted or untracked changes may be the version bump and any format fixes. If there is anything else, stop and ask the user.
   You can also sanity-check the package locally without publishing: `dotnet pack Wrak.Nacha.slnx -c Release -p:Version=X.Y.Z -o artifacts`.
6. **Review the release** — find the previous release tag with `git describe --tags --abbrev=0 --match "v[0-9]*.[0-9]*.[0-9]*"` (not the new version, which isn't tagged yet). The glob also matches prerelease tags such as `v1.2.0-rc1`, so check the result is exactly `v` plus three dot-separated numbers with no suffix (if not, ask the user which tag to use), then confirm it with the user. Launch the `code-reviewer` and `security-reviewer` agents in parallel, as those agent types, on `git diff <previous-tag>` (no `..HEAD`, so the uncommitted version bump and fixes are included) plus untracked files, with the step 5 results, per `CLAUDE.md` "Required reviews". Don't tag while either verdict is `FAIL`; show the user both verdicts and any open findings. Rules paths listed under `User review required` that were committed since the previous tag don't block it: the user reviewed them at commit time. An uncommitted one needs the user's explicit review before step 7 (`CLAUDE.md` "Required reviews" step 5).
7. **Commit** the version bump (and any formatting fixes) exactly as reviewed. If anything changes after step 6, review again.
8. **Tag and push** — this is the step that triggers the publish workflow, so only do it after the user's explicit confirmation from step 3 and passing reviews from step 6:
   ```
   git tag -a vX.Y.Z -m "vX.Y.Z"
   git push origin vX.Y.Z
   ```
9. If the workflow's `release` GitHub Environment has required reviewers configured, it will pause for a human approval click before the actual NuGet push — point the user to the Actions tab if so.
10. This is irreversible — a published NuGet version can't be unpublished or overwritten. If anything about the version number, test results, or package contents is uncertain, stop and ask rather than guessing.

## One-time repo setup (not part of a normal publish — do only if asked)

- A `NUGET_USER` secret (nuget.org profile name, not email) must exist, scoped to the `release` GitHub Environment (Settings → Environments → `release` → Environment secrets) rather than as a plain repository secret — that way it's only exposed to runs of the `release` environment. If the environment has required reviewers, it's only exposed to a run that has passed their approval; as of this writing none are configured.
- A Trusted Publishing policy must exist on nuget.org (Account → Trusted Publishing) for repository owner `wrakocy`, repository `Nacha`, workflow file `publish.yml`.
- Optionally, a `release` GitHub Environment with required reviewers, for a manual approval gate on every publish.
