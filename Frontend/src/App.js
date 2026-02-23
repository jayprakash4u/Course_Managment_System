import React from "react";
import {
  BrowserRouter as Router,
  Routes,
  Route,
  Navigate,
} from "react-router-dom";
import { ToastContainer } from "react-toastify";
import "react-toastify/dist/ReactToastify.css";

// Pages
import Home from "./pages/Home.jsx";
import Login from "./pages/Login.jsx";
import Register from "./pages/Register.jsx";
import Courses from "./pages/Courses.jsx";
import CourseDetail from "./pages/CourseDetail.jsx";
import MyEnrollments from "./pages/MyEnrollments.jsx";
import AdminDashboard from "./pages/AdminDashboard.jsx";
import InstructorDashboard from "./pages/InstructorDashboard.jsx";
import CreateCourse from "./pages/CreateCourse.jsx";
import EditCourse from "./pages/EditCourse.jsx";
import CreateModule from "./pages/CreateModule.jsx";
import EditModule from "./pages/EditModule.jsx";
import CreateLesson from "./pages/CreateLesson.jsx";
import EditLesson from "./pages/EditLesson.jsx";

// Components
import Navbar from "./components/Navbar.jsx";
import PrivateRoute from "./components/PrivateRoute.jsx";
import AdminRoute from "./components/AdminRoute.jsx";
import InstructorRoute from "./components/InstructorRoute.jsx";

// Context
import { AuthProvider } from "./context/AuthContext.jsx";

function App() {
  return (
    <AuthProvider>
      <Router>
        <div className="App">
          <Navbar />
          <div className="content">
            <Routes>
              {/* Public Routes */}
              <Route path="/" element={<Home />} />
              <Route path="/login" element={<Login />} />
              <Route path="/register" element={<Register />} />
              <Route path="/courses" element={<Courses />} />
              <Route path="/courses/:id" element={<CourseDetail />} />

              {/* Protected Routes - Students */}
              <Route
                path="/my-enrollments"
                element={
                  <PrivateRoute>
                    <MyEnrollments />
                  </PrivateRoute>
                }
              />

              {/* Protected Routes - Admin */}
              <Route
                path="/admin"
                element={
                  <AdminRoute>
                    <AdminDashboard />
                  </AdminRoute>
                }
              />

              {/* Protected Routes - Instructor & Admin */}
              <Route
                path="/instructor"
                element={
                  <InstructorRoute>
                    <InstructorDashboard />
                  </InstructorRoute>
                }
              />
              <Route
                path="/admin/courses/create"
                element={
                  <AdminRoute>
                    <CreateCourse />
                  </AdminRoute>
                }
              />
              <Route
                path="/admin/courses/:id/edit"
                element={
                  <AdminRoute>
                    <EditCourse />
                  </AdminRoute>
                }
              />
              <Route
                path="/admin/courses/:courseId/modules/create"
                element={
                  <AdminRoute>
                    <CreateModule />
                  </AdminRoute>
                }
              />
              <Route
                path="/admin/courses/:courseId/modules/:moduleId/edit"
                element={
                  <AdminRoute>
                    <EditModule />
                  </AdminRoute>
                }
              />
              <Route
                path="/admin/courses/:courseId/modules/:moduleId/lessons/create"
                element={
                  <AdminRoute>
                    <CreateLesson />
                  </AdminRoute>
                }
              />
              <Route
                path="/admin/courses/:courseId/modules/:moduleId/lessons/:lessonId/edit"
                element={
                  <AdminRoute>
                    <EditLesson />
                  </AdminRoute>
                }
              />

              {/* Catch all - redirect to home */}
              <Route path="*" element={<Navigate to="/" />} />
            </Routes>
          </div>
          <ToastContainer position="top-right" autoClose={3000} />
        </div>
      </Router>
    </AuthProvider>
  );
}

export default App;
