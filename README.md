# todo-angular-dotnet

A simple full-stack Todo application built with **ASP.NET Core Minimal API** and **Angular**.

---

## Backend

```bash
dotnet new web -n backend
cd backend
dotnet add package MediatR.Extensions.Microsoft.DependencyInjection
dotnet add package Swashbuckle.AspNetCore
dotnet run

dotnet new xunit -n Backend.Tests
dotnet add Backend.Tests reference backend
dotnet add package xunit
dotnet add package xunit.runner.visualstudio
dotnet add package Microsoft.NET.Test.Sdk
dotnet test .\Backend.Tests


ng new frontend --standalone --style=scss --routing
cd frontend
ng g s services/todo
ng g c pages/todos --standalone --flat
npm run start

Run backend: dotnet run (inside backend)
Run frontend: npm run start (inside frontend)  


