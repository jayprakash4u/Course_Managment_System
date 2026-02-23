import axios from 'axios';

const API_BASE_URL = 'https://localhost:44382/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
});

// Add token to requests if it exists
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => {
    return Promise.reject(error);
  }
);

// Handle response errors
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      localStorage.removeItem('token');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

// Auth API
export const authAPI = {
  login: (data) => api.post('/auth/login', data),
  register: (data) => api.post('/auth/register', data),
  getProfile: () => api.get('/auth/profile')
};

// Users API
export const usersAPI = {
  getAll: () => api.get('/users'),
  getById: (id) => api.get(`/users/${id}`),
  create: (data) => api.post('/users', data),
  update: (id, data) => api.put(`/users/${id}`, data),
  delete: (id) => api.delete(`/users/${id}`)
};

// Courses API - Note: Backend uses /api/Course (singular)
export const coursesAPI = {
  getAll: () => api.get('/Course'),
  getById: (id) => api.get(`/Course/${id}/modules`),
  create: (data) => api.post('/Course', data),
  update: (id, data) => api.put(`/Course/${id}`, data),
  delete: (id) => api.delete(`/Course/${id}`)
};

// Modules API - Note: Backend uses /api/Module (singular)
export const modulesAPI = {
  getByCourseId: (courseId) => api.get(`/Module/course/${courseId}`),
  getById: (courseId, moduleId) => api.get(`/Module/${moduleId}`),
  create: (courseId, data) => api.post(`/Module/course/${courseId}`, data),
  update: (courseId, moduleId, data) => api.put(`/Module/${moduleId}`, data),
  delete: (courseId, moduleId) => api.delete(`/Module/${moduleId}`)
};

// Lessons API - Note: Backend uses /api/Lesson (singular)
export const lessonsAPI = {
  getByModuleId: (courseId, moduleId) => api.get(`/Lesson/module/${moduleId}`),
  getById: (moduleId, lessonId) => api.get(`/Lesson/${lessonId}`),
  create: (moduleId, data) => api.post(`/Lesson/module/${moduleId}`, data),
  update: (moduleId, lessonId, data) => api.put(`/Lesson/${lessonId}`, data),
  delete: (moduleId, lessonId) => api.delete(`/Lesson/${lessonId}`)
};

// Enrollments API - Note: Backend uses /api/Enrollment (singular)
export const enrollmentsAPI = {
  // Get enrollments for a specific student
  getByStudentId: (studentId) => api.get(`/Enrollment/student/${studentId}`),
  // Create a new enrollment
  enroll: (studentId, courseId) => api.post('/Enrollment', { studentId, courseId }),
  getById: (id) => api.get(`/Enrollment/${id}`),
  getByCourseId: (courseId) => api.get(`/Enrollment/course/${courseId}`),
  update: (id, data) => api.put(`/Enrollment/${id}`, data),
  delete: (id) => api.delete(`/Enrollment/${id}`)
};

export default api;
