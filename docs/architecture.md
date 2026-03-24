# Architecture Overview

## System design

```text
Admin/User Browser
    |
    v
Frontend Admin Dashboard
    |
    v
ASP.NET Core REST API
    |
    +--> Authentication and JWT issuance
    +--> Authorization and permission evaluation
    +--> User management
    +--> Group and role management
    +--> Password and lockout policy enforcement
    +--> Audit logging
    |
    v
Cloud Directory Provider
    |
    +--> Microsoft Entra ID style sync interface
    +--> External provisioning hooks
```

## Security model

- Authentication verifies identity through username and password
- MFA requirement is enforced as a login workflow signal
- Authorization uses RBAC with permissions attached to roles and groups
- Password policy enforces length, complexity, and reset flows
- Failed login attempts trigger account lockout
- Audit events track login, changes to users, groups, and permissions

## Interview talking points

- Authentication answers "who are you"
- Authorization answers "what are you allowed to do"
- RBAC reduces direct permission assignment by grouping access through roles
- JWT keeps the API stateless while carrying identity and role claims
- Cloud directory integration centralizes enterprise user identity
- Audit logs improve traceability and incident response
