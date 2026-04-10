# Insurance Claim Management System

Full-stack application for managing insurance policies and claims.

---

## Tech Stack

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- Clean Architecture
- JWT Authentication (Access + Refresh Tokens)

### Frontend
- React (Vite)
- Axios (with interceptors)
- Material UI

---

## Project Structure
InsuranceClaimManagementSystem/
│
├── client/ # React frontend
├── InsuranceClaimManagementSystem.API # API (Controllers)
├── InsuranceClaimManagementSystem.Application
├── InsuranceClaimManagementSystem.Domain
├── InsuranceClaimManagementSystem.Infrastructure

### Backend
cd InsuranceClaimManagementSystem.API
dotnet restore
dotnet run

### Frontend
cd client
npm install
npm run dev

### Environment Variables
See .env.example for reference.