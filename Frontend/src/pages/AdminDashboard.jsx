import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { coursesAPI, usersAPI } from '../services/api.jsx';
import { toast } from 'react-toastify';

const AdminDashboard = () => {
  const [courses, setCourses] = useState([]);
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetchData();
  }, []);

  const fetchData = async () => {
    try {
      const [coursesResponse, usersResponse] = await Promise.all([
        coursesAPI.getAll(),
        usersAPI.getAll()
      ]);
      setCourses(coursesResponse.data);
      setUsers(usersResponse.data);
    } catch (error) {
      toast.error('Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteCourse = async (id) => {
    if (!window.confirm('Are you sure you want to delete this course?')) return;

    try {
      await coursesAPI.delete(id);
      toast.success('Course deleted successfully');
      setCourses(courses.filter(c => c.id !== id));
    } catch (error) {
      toast.error('Failed to delete course');
    }
  };

  if (loading) {
    return (
      <div className="loading">
        <div className="spinner"></div>
      </div>
    );
  }

  return (
    <div style={{ padding: '40px 20px', backgroundColor: 'var(--gray-100)', minHeight: 'calc(100vh - 64px)' }}>
      <div className="container">
        {/* Header */}
        <div style={{ marginBottom: '30px' }}>
          <h1 style={{ color: 'var(--gray-900)', marginBottom: '10px' }}>
            🛠️ Admin Dashboard
          </h1>
          <p style={{ color: 'var(--gray-600)', fontSize: '1.1rem' }}>
            Manage your courses, users, and platform content
          </p>
        </div>

        {/* Quick Actions */}
        <div style={{ 
          display: 'grid', 
          gridTemplateColumns: 'repeat(auto-fit, minmax(250px, 1fr))', 
          gap: '20px',
          marginBottom: '40px'
        }}>
          <div className="card" style={{ textAlign: 'center', padding: '30px' }}>
            <div style={{ fontSize: '3rem', marginBottom: '15px' }}>📚</div>
            <h3 style={{ marginBottom: '10px' }}>Total Courses</h3>
            <p style={{ fontSize: '2.5rem', fontWeight: 700, color: 'var(--primary)', margin: '10px 0' }}>
              {courses.length}
            </p>
          </div>
          <div className="card" style={{ textAlign: 'center', padding: '30px' }}>
            <div style={{ fontSize: '3rem', marginBottom: '15px' }}>👥</div>
            <h3 style={{ marginBottom: '10px' }}>Total Users</h3>
            <p style={{ fontSize: '2.5rem', fontWeight: 700, color: 'var(--primary)', margin: '10px 0' }}>
              {users.length}
            </p>
          </div>
          <div className="card" style={{ textAlign: 'center', padding: '30px', display: 'flex', flexDirection: 'column', justifyContent: 'center' }}>
            <Link 
              to="/admin/courses/create" 
              className="btn btn-primary" 
              style={{ padding: '16px 32px', fontSize: '1.1rem' }}
            >
              ➕ Create New Course
            </Link>
          </div>
        </div>

        {/* Courses Section */}
        <div className="card" style={{ marginBottom: '30px' }}>
          <div style={{ 
            display: 'flex', 
            justifyContent: 'space-between', 
            alignItems: 'center', 
            marginBottom: '20px',
            flexWrap: 'wrap',
            gap: '15px'
          }}>
            <h2 style={{ color: 'var(--gray-900)', margin: 0 }}>📚 Manage Courses</h2>
            <Link to="/admin/courses/create" className="btn btn-primary">
              ➕ Add Course
            </Link>
          </div>

          {courses.length === 0 ? (
            <div style={{ textAlign: 'center', padding: '40px 20px' }}>
              <div style={{ fontSize: '4rem', marginBottom: '15px' }}>📭</div>
              <h3 style={{ color: 'var(--gray-700)', marginBottom: '10px' }}>No courses yet</h3>
              <p style={{ color: 'var(--gray-500)', marginBottom: '20px' }}>
                Create your first course to get started
              </p>
              <Link to="/admin/courses/create" className="btn btn-primary">
                ➕ Create First Course
              </Link>
            </div>
          ) : (
            <div style={{ overflowX: 'auto' }}>
              <table className="table">
                <thead>
                  <tr>
                    <th>ID</th>
                    <th>Title</th>
                    <th>Level</th>
                    <th>Price</th>
                    <th>Created</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  {courses.map((course) => (
                    <tr key={course.id}>
                      <td>{course.id}</td>
                      <td style={{ fontWeight: 500 }}>{course.title}</td>
                      <td>
                        <span style={{ 
                          padding: '4px 10px', 
                          borderRadius: '12px',
                          backgroundColor: 'var(--primary-light)',
                          color: 'var(--primary)',
                          fontSize: '0.85rem',
                          fontWeight: 500
                        }}>
                          {course.level || 'N/A'}
                        </span>
                      </td>
                      <td style={{ fontWeight: 600, color: 'var(--success)' }}>
                        ${course.price || 0}
                      </td>
                      <td>{course.createdAt ? new Date(course.createdAt).toLocaleDateString() : 'N/A'}</td>
                      <td>
                        <div style={{ display: 'flex', gap: '10px' }}>
                          <Link 
                            to={`/admin/courses/${course.id}/edit`}
                            className="btn btn-secondary"
                            style={{ padding: '8px 16px' }}
                          >
                            ✏️ Edit
                          </Link>
                          <button
                            onClick={() => handleDeleteCourse(course.id)}
                            className="btn btn-danger"
                            style={{ padding: '8px 16px' }}
                          >
                            🗑️ Delete
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>

        {/* Users Section */}
        <div className="card">
          <h2 style={{ color: 'var(--gray-900)', marginBottom: '20px' }}>👥 Manage Users</h2>
          
          {users.length === 0 ? (
            <p style={{ color: 'var(--gray-500)' }}>No users registered yet</p>
          ) : (
            <div style={{ overflowX: 'auto' }}>
              <table className="table">
                <thead>
                  <tr>
                    <th>ID</th>
                    <th>Name</th>
                    <th>Email</th>
                    <th>Role</th>
                    <th>Joined</th>
                  </tr>
                </thead>
                <tbody>
                  {users.map((user) => (
                    <tr key={user.id}>
                      <td>{user.id}</td>
                      <td style={{ fontWeight: 500 }}>{user.fullName}</td>
                      <td>{user.email}</td>
                      <td>
                        <span style={{ 
                          padding: '4px 12px', 
                          borderRadius: '12px',
                          backgroundColor: user.role === 'Admin' ? 'var(--primary-light)' : 
                                         user.role === 'Instructor' ? '#fef3c7' : '#d1fae5',
                          color: user.role === 'Admin' ? 'var(--primary)' : 
                                 user.role === 'Instructor' ? '#92400e' : '#065f46',
                          fontSize: '0.85rem',
                          fontWeight: 500
                        }}>
                          {user.role}
                        </span>
                      </td>
                      <td>{user.createdAt ? new Date(user.createdAt).toLocaleDateString() : 'N/A'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default AdminDashboard;
