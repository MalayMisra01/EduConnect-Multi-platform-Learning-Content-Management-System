# EduConnect-Multi-platform-Learning-Content-Management-System
an education platform where instructors create courses, students enroll and learn (web + mobile), admins manage the system (C# admin service), with a legacy reporting module in Core Java/JSP for PDF reports and audit logs.
# EduConnect

## Overview
EduConnect is a multi-platform learning platform built using Angular (web), React Native (mobile), Node.js (API), C# (.NET Core admin), and Core Java + JSP (reporting).

## Repos
- web-angular/ - Angular frontend
- mobile-rn/ - React Native app
- api-node/ - Node.js backend
- admin-csharp/ - .NET Core admin microservice
- reports-java/ - Java + JSP reporting module

## Local setup (dev)
1. Start PostgreSQL and create `educonnect` DB.
2. Configure `.env` in `api-node/` with DB and JWT secret.
3. `cd api-node && npm install && npm run migrate && npm start`
4. `cd web-angular && npm install && ng serve`
5. `cd mobile-rn && npm install && npx react-native start`

## Contributing
- Follow branch naming: feat/, fix/, chore/
- Open PRs against `develop`.
