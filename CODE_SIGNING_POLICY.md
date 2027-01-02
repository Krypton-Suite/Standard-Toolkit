# Code Signing Policy

## Purpose

Krypton Suite uses code signing to help users identify authentic Krypton Suite releases, detect unauthorised modification, and verify the integrity and publisher provenance of distributed binaries and NuGet packages.

This policy applies to release artifacts produced and distributed by the Krypton Suite Standard Toolkit project. It does not make unsigned development builds, locally built binaries, or third-party dependencies official Krypton Suite releases.

## Signing provider and certificate ownership

Krypton Suite uses SignPath for managed code signing. Where the SignPath Foundation open-source signing programme is used, the signing certificate is issued in the name of the SignPath Foundation. The certificate identifies the publisher under that programme; it is not a certificate personally owned by an individual Krypton Suite maintainer.

The project will not describe a Foundation-issued certificate as being issued in the name of Krypton Suite or an individual maintainer.

## Scope of signed artifacts

The intended release-signing scope includes:

- First-party Krypton Suite Windows executable files (`.exe`).
- First-party Krypton Suite managed and native library files (`.dll`).
- NuGet packages published by the Standard Toolkit project (`.nupkg`), using NuGet package signing.
- Other distributable executable artifacts only where their format is supported by the configured SignPath artifact configuration and the project has explicitly approved their inclusion.

Third-party dependencies are not represented as Krypton Suite-authored binaries and are not automatically included in the signing scope. Build outputs, reference assemblies, intermediate files, test fixtures, and temporary validation artifacts are not release artifacts.

## Signing environments and policies

The project maintains separate SignPath signing policies for validation and production:

- **test-signing** is used for isolated integration tests and pipeline validation. Its test certificate may be self-signed and is not expected to establish trust on ordinary Windows or NuGet client installations.
- **release-signing** is reserved for approved release artifacts and the production certificate. It must not be used for routine validation or enabled for release use until certificate issuance, trusted-build verification, origin verification, and approval requirements have been confirmed.

Test-signed files must never be published as official releases or distributed as production-signed packages.

## Build provenance and approval

Release signing must be performed from the project's authorised GitHub repository and approved build workflows. Signing requests must be associated with identifiable source revisions and reproducible workflow runs.

Production signing must retain the configured SignPath trusted-build and origin-verification controls. Each release signing request must follow the approval requirements configured for the production signing policy. The submitter and approver responsibilities must follow the SignPath Foundation programme requirements and the project's assigned roles.

Signing credentials and webhook URLs must be stored only in GitHub Actions secrets or the relevant secure provider configuration. They must never be committed to the repository, written to workflow logs, embedded in artifacts, or included in Discord notifications.

## Verification and timestamping

The signing workflow must verify, as applicable:

- The presence of the expected signing certificate.
- The signer certificate identity and thumbprint.
- The presence and validity of a trusted timestamp.
- Authenticode signature integrity for PE binaries.
- NuGet package signature integrity and the expected signer identity.
- Certificate-chain trust separately from signature integrity.

A successful cryptographic signature-integrity check does not, by itself, prove that the certificate is trusted by the operating system or package client. Validation using the self-signed test certificate must explicitly report its expected trust limitation. Production acceptance requires successful verification against the production certificate chain and the applicable Windows and NuGet trust policies.

Timestamping is required for production signatures so that signatures can remain verifiable after the signing certificate expires, subject to the timestamp and certificate-chain validity rules of the relevant platform.

## Release and publishing safeguards

- Signing validation workflows must remain isolated from release and publishing workflows.
- Test workflows must not publish packages, create releases, or alter release assets.
- Production signing must not bypass existing release approvals or repository protections.
- NuGet.org trusted publishing through GitHub Actions OIDC must remain independent and unchanged by the code-signing integration.
- Only approved, final release artifacts may be submitted to the production signing policy.
- Signed release artifacts must be verified before publication.
- Any signing failure must fail the release process rather than silently fall back to unsigned artifacts.

## Public attribution

When the SignPath Foundation open-source signing programme is used, the project will provide the required public attribution in an appropriate repository, project, and release-information location:

> Free code signing provided by SignPath.io, certificate by SignPath Foundation

The project will also maintain the programme-required visible code-signing policy and links to this document.

## Incident handling and certificate changes

Suspected compromise, unauthorised signing, unexpected certificate changes, or signing-policy misconfiguration must be treated as a security incident. The project must suspend affected signing activity, preserve relevant workflow and provider audit information, and follow SignPath's certificate and account-security procedures.

Changes to signing certificates, signing policies, trusted build configuration, artifact configurations, or approval requirements must be reviewed and documented before being used for production releases.

## Policy maintenance

This policy is maintained with the Standard Toolkit repository. It must be reviewed when the signing provider, certificate, release workflow, artifact scope, or programme requirements change.
