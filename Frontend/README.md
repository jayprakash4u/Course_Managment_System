# Online Course Management System - Frontend

This is the frontend part of the Online Course Management System built with React (without Vite).

## Prerequisites

- Node.js (v14 or higher)
- npm (comes with Node.js)

## Installation

1. Navigate to the Frontend directory:

```bash
cd Frontend
```

2. Install the dependencies:

```bash
npm install
```

## Running the Application

Start the development server:

```bash
npm start
```

The application will open at [http://localhost:3000](http://localhost:3000)

## Project Structure

```
Frontend/
├── public/
│   └── index.html
├── src/
│   ├── components/
│   │   ├── AdminRoute.jsx
│   │   ├── Navbar.jsx
│   │   └── PrivateRoute.jsx
│   ├── context/
│   │   └── AuthContext.jsx
│   ├── pages/
│   │   ├── AdminDashboard.jsx
│   │   ├── CourseDetail.jsx
│   │   ├── Courses.jsx
│   │   ├── CreateCourse.jsx
│   │   ├── CreateModule.jsx
│   │   ├── EditCourse.jsx
│   │   ├── EditModule.jsx
│   │   ├── Home.jsx
│   │   ├── Login.jsx
│   │   ├── MyEnrollments.jsx
│   │   └── Register.jsx
│   ├── services/
│   │   └── api.jsx
│   ├── App.js
│   ├── index.css
│   └── index.js
├── package.json
└── README.md
```

## Features

- User Registration and Login
- Browse Courses
- Enroll in Courses (for Students)
- Admin Dashboard (for Administrators)
- Create/Edit/Delete Courses (Admin only)
- Create/Edit/Delete Modules (Admin only)
- JWT Authentication

## API Configuration

The frontend is configured to connect to the backend at `https://localhost:7001/api`.

To change the API URL, edit `src/services/api.jsx`:

```javascript
const API_BASE_URL = "https://your-api-url.com/api";
```

## User Roles

- **Student**: Can browse courses, enroll, and view their enrollments
- **Admin**: Can create, edit, and delete courses and modules

## Getting Started with Backend

Make sure the backend is running before starting the frontend. The backend should be running at `https://localhost:7001`.
