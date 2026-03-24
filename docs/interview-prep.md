# Interview Preparation

## Authentication vs Authorization

- Authentication confirms the user identity
- Authorization decides which actions the user can perform after identity is known

## RBAC

Role-Based Access Control assigns permissions to roles, then assigns users to those roles directly or through groups.

## Azure AD / Microsoft Entra ID

Microsoft Entra ID is a cloud identity provider that manages users, groups, applications, sign-in policies, and federation.

## JWT

JSON Web Tokens allow a backend to issue signed identity tokens that clients send with each request. The API validates the signature and reads claims such as user ID and role.

## API security

- HTTPS only
- JWT bearer authentication
- Password hashing
- Lockout policy
- MFA-aware login workflow
- Audit logging
- Secret storage in Azure Key Vault for production

## MFA

Multi-Factor Authentication requires an additional factor beyond the password, such as an authenticator app code, to reduce account takeover risk.
