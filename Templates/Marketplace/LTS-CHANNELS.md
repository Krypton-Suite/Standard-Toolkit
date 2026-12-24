# Visual Studio Marketplace LTS channels

The LTS Marketplace listings are managed through `channels.json` and one publishing workflow. Do not create a workflow or Trusted Publishing policy for each toolkit version.

## Architecture

- `channels.json` is the authoritative configuration on `master`.
- There are exactly two reusable LTS slots, numbered `1` and `2`.
- `.github/workflows/publish-lts-templates.yml` is the only LTS publishing workflow.
- Configure one Visual Studio Marketplace Trusted Publishing policy for:
  - Publisher: `KryptonSuite`
  - Repository: `Krypton-Suite/Standard-Toolkit`
  - Workflow: `.github/workflows/publish-lts-templates.yml`
  - GitHub environment: `production`
- The workflow's `publish-lts-marketplace` job requests `id-token: write` and uses the `production` environment. The build job does not receive an OIDC token.
- Each toolkit major version has a permanent, unique VSIX identity and Marketplace `internalName`, for example `Krypton.Suite.StandardToolkit.Templates.LTS.V125`.

One Trusted Publishing policy is sufficient for both slots because both use the same repository, workflow file and environment. Do not create slot-specific or version-specific policies.

## Current planned slots

| Slot | Toolkit version | Source branch | Status | Enabled |
|---|---:|---|---|---:|
| 1 | V125 | `V125` | Planned | No |
| 2 | V145 | `V145` | Planned | No |

Both entries are deliberately disabled until the corresponding source branch exists, the Marketplace listing has been created, and the listing identity has been checked.

## Activating an LTS listing

1. Create the Visual Studio Marketplace listing for the exact `marketplaceInternalName` and publisher `KryptonSuite`. Use the matching `displayName`.
2. Confirm that the source branch exists and contains the six template definitions and VSIX project. The shared build action, NuGet template-reference helper and Marketplace publishing script are checked out from `master`, so they do not need to be backported to each LTS branch.
3. Edit the corresponding slot in `channels.json` on `master`:
   - Set `status` to `supported`.
   - Set `enabled` to `true`.
   - Confirm `toolkitVersion`, `sourceBranch`, `marketplaceInternalName` and `displayName` agree.
4. Keep the total number of enabled, supported entries at two or fewer.
5. Run **Publish LTS Visual Studio Templates** from the `master` branch and select the slot.
6. Initially leave **Submit the VSIX to the configured LTS Marketplace listing** unchecked. Inspect the generated GitHub release and VSIX artifact first.
7. Once the listing and VSIX have been verified, rerun the workflow with Marketplace publishing enabled. The run requires approval through the `production` environment.

The workflow refuses to publish a slot unless it is both `enabled: true` and `status: supported`. It also validates the slot count, unique toolkit versions and identities, version/branch naming, and expected Marketplace identity.

## Updating and retiring LTS versions

- Publish maintenance updates by rerunning the same workflow for the relevant slot. The VSIX version uses the LTS toolkit major version plus the build date, so each LTS listing has its own version sequence.
- Never change an existing LTS Marketplace identity to point at a different toolkit major version. Marketplace identities are permanent.
- When a version reaches end of support, set its status to `retired` and `enabled` to `false`. Retain the Marketplace listing and its identity; update its overview with an end-of-support notice or unpublish it according to the release policy.
- To reuse the vacated slot, replace its configuration with the new toolkit major version, matching `V{major}` source branch, new version-specific Marketplace identity and display name. Git history retains the old slot configuration.
- Never delete the old Marketplace listing's identity or reuse it for a later LTS version.

## Adding a future LTS version

Only edit `channels.json`. Do not add a new workflow, composite action, publishing script, artifact name, or Trusted Publishing policy. Reuse the vacated slot and assign a new identity based on the new toolkit major version.

## Safety and operational notes

- `TEMPLATES_RELEASE_DISABLED=true` continues to act as the shared template-release kill switch.
- Marketplace submission is an explicit workflow-dispatch choice and is separate from building the GitHub release artifact.
- The Marketplace listing must exist before its first submission. Creating the listing is a one-time Marketplace administration task per LTS toolkit major version; automation does not remove that requirement.
- The workflow must be dispatched from `master`, ensuring the slot configuration comes from the default branch. It then checks out the configured LTS source branch for the actual template build.
- The LTS project templates use the standard `Krypton.Standard.Toolkit` package ID, consistent with the LTS branch's package publication model.

