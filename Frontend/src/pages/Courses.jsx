import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { coursesAPI } from '../services/api.jsx';
import { toast } from 'react-toastify';

const Courses = () => {
  const [courses, setCourses] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetchCourses();
  }, []);

  const fetchCourses = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await coursesAPI.getAll();
      setCourses(response.data || []);
    } catch (err) {
      console.error('Error fetching courses:', err);
      setError('Failed to load courses');
      toast.error('Failed to load courses');
    } finally {
      setLoading(false);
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
    <div>
      <div className="page-header">
        <div className="container">
          <h1>Browse Courses</h1>
          <p style={{ opacity: 0.9, marginTop: '8px' }}>
            Discover courses from expert instructors
          </p>
        </div>
      </div>

      <div className="container" style={{ paddingBottom: '40px' }}>
        {error && (
          <div className="alert alert-error">{error}</div>
        )}

        {courses.length === 0 ? (
          <div className="card" style={{ textAlign: 'center', padding: '60px 40px' }}>
            <div style={{ fontSize: '4rem', marginBottom: '20px' }}>📚</div>
            <h3 style={{ color: 'var(--gray-700)', marginBottom: '10px' }}>
              No courses available yet
            </h3>
            <p style={{ color: 'var(--gray-500)', marginBottom: '20px' }}>
              Check back later for new courses
            </p>
            <Link to="/" className="btn btn-primary">
              Back to Home
            </Link>
          </div>
        ) : (
          <div className="grid grid-3">
            {courses.map((course) => (
              <div 
                key={course.id} 
                className="card"
                style={{ 
                  padding: 0,
                  overflow: 'hidden',
                  transition: 'transform 0.2s, box-shadow 0.2s'
                }}
              >
                <div style={{ 
                  background: 'linear-gradient(135deg, var(--primary) 0%, var(--primary-dark) 100%)',
                  padding: '20px',
                  color: 'white'
                }}>
                  <h3 style={{ fontSize: '1.1rem', fontWeight: 600, lineHeight: 1.4 }}>
                    {course.title}
                  </h3>
                </div>
                
                <div style={{ padding: '20px' }}>
                  <p style={{ 
                    color: 'var(--gray-600)', 
                    fontSize: '0.9rem',
                    marginBottom: '15px',
                    lineHeight: 1.6,
                    minHeight: '50px'
                  }}>
                    {course.description && course.description.length > 100 
                      ? course.description.substring(0, 100) + '...'
                      : course.description
                    }
                  </p>
                  
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '15px' }}>
                    <span className="badge badge-primary">
                      {course.level || 'All Levels'}
                    </span>
                    <span style={{ fontSize: '1.25rem', fontWeight: 700, color: 'var(--primary)' }}>
                      ${course.price || 0}
                    </span>
                  </div>

                  <div style={{ 
                    display: 'flex', 
                    justifyContent: 'space-between',
                    paddingTop: '15px',
                    borderTop: '1px solid var(--gray-200)',
                    fontSize: '0.85rem',
                    color: 'var(--gray-500)'
                  }}>
                    <span>ID: {course.id}</span>
                    <span>{course.createdAt ? new Date(course.createdAt).toLocaleDateString() : 'N/A'}</span>
                  </div>
                </div>

                <div style={{ padding: '0 20px 20px' }}>
                  <Link 
                    to={`/courses/${course.id}`} 
                    className="btn btn-primary" 
                    style={{ width: '100%' }}
                  >
                    View Course
                  </Link>
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  );
};

export default Courses;
