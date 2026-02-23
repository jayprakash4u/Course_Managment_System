import React, { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { coursesAPI, enrollmentsAPI } from '../services/api.jsx';
import { useAuth } from '../context/AuthContext.jsx';
import { toast } from 'react-toastify';

const CourseDetail = () => {
  const { id } = useParams();
  const { isAuthenticated, isStudent, user } = useAuth();
  const [course, setCourse] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [enrolling, setEnrolling] = useState(false);
  const [isEnrolled, setIsEnrolled] = useState(false);

  useEffect(() => {
    fetchCourse();
  }, [id, user]);

  const fetchCourse = async () => {
    try {
      setLoading(true);
      setError(null);
      const response = await coursesAPI.getById(id);
      setCourse(response.data);
      
      // Check if user is enrolled
      if (isAuthenticated && user?.id) {
        try {
          const enrollmentResponse = await enrollmentsAPI.getByStudentId(user.id);
          const studentEnrollments = enrollmentResponse.data;
          const enrolled = studentEnrollments.some(e => e.courseId === parseInt(id));
          setIsEnrolled(enrolled);
        } catch (err) {
          // If error, user is not enrolled
          setIsEnrolled(false);
        }
      }
    } catch (err) {
      console.error('Error fetching course:', err);
      setError('Failed to load course');
      toast.error('Failed to load course');
    } finally {
      setLoading(false);
    }
  };

  const handleEnroll = async () => {
    if (!isAuthenticated) {
      toast.error('Please login to enroll');
      return;
    }

    if (!user?.id) {
      toast.error('User ID not found. Please logout and login again.');
      return;
    }

    setEnrolling(true);
    try {
      await enrollmentsAPI.enroll(user.id, parseInt(id));
      toast.success('Successfully enrolled!');
      setIsEnrolled(true);
    } catch (error) {
      console.error('Enrollment error:', error);
      if (error.response?.status === 400 && error.response?.data?.message?.includes('duplicate')) {
        toast.info('You are already enrolled in this course');
        setIsEnrolled(true);
      } else {
        toast.error(error.response?.data?.message || 'Failed to enroll');
      }
    } finally {
      setEnrolling(false);
    }
  };

  if (loading) {
    return (
      <div className="loading">
        <div className="spinner"></div>
      </div>
    );
  }

  if (error || !course) {
    return (
      <div className="container" style={{ padding: '40px 20px' }}>
        <div className="alert alert-error">{error || 'Course not found'}</div>
        <Link to="/courses" className="btn btn-primary">Back to Courses</Link>
      </div>
    );
  }

  return (
    <div>
      {/* Course Header */}
      <div style={{
        background: 'linear-gradient(135deg, var(--primary) 0%, var(--primary-dark) 100%)',
        color: 'white',
        padding: '50px 0'
      }}>
        <div className="container">
          <span className="badge" style={{ backgroundColor: 'rgba(255,255,255,0.2)', marginBottom: '15px' }}>
            {course.level || 'All Levels'}
          </span>
          <h1 style={{ fontSize: '2.2rem', fontWeight: 700, marginBottom: '15px' }}>
            {course.title}
          </h1>
          <p style={{ fontSize: '1.1rem', opacity: 0.9, maxWidth: '700px' }}>
            {course.description}
          </p>
        </div>
      </div>

      <div className="container" style={{ padding: '40px 20px' }}>
        <div style={{ display: 'grid', gridTemplateColumns: '2fr 1fr', gap: '30px' }}>
          {/* Main Content */}
          <div>
            {/* Course Info Cards */}
            <div className="card">
              <div className="card-header">Course Information</div>
              
              {course.modules && course.modules.length > 0 && (
                <div>
                  <h4 style={{ marginBottom: '15px', color: 'var(--gray-700)' }}>
                    Course Content ({course.modules.length} Modules)
                  </h4>
                  <div>
                    {course.modules.map((module, index) => (
                      <div 
                        key={module.id}
                        style={{
                          display: 'flex',
                          alignItems: 'center',
                          padding: '15px',
                          backgroundColor: 'var(--gray-50)',
                          borderRadius: 'var(--radius-md)',
                          marginBottom: '10px'
                        }}
                      >
                        <div style={{
                          width: '32px',
                          height: '32px',
                          borderRadius: 'var(--radius-full)',
                          backgroundColor: 'var(--primary)',
                          color: 'white',
                          display: 'flex',
                          alignItems: 'center',
                          justifyContent: 'center',
                          fontWeight: 600,
                          marginRight: '15px',
                          flexShrink: 0
                        }}>
                          {index + 1}
                        </div>
                        <span style={{ fontWeight: 500, color: 'var(--gray-800)' }}>
                          {module.title}
                        </span>
                      </div>
                    ))}
                  </div>
                </div>
              )}

              {(!course.modules || course.modules.length === 0) && (
                <p style={{ color: 'var(--gray-500)' }}>
                  No course content available yet
                </p>
              )}
            </div>
          </div>

          {/* Sidebar */}
          <div>
            <div className="card" style={{ position: 'sticky', top: '100px' }}>
              <div style={{ textAlign: 'center', marginBottom: '20px' }}>
                <div style={{ 
                  fontSize: '2.5rem', 
                  fontWeight: 700, 
                  color: 'var(--primary)' 
                }}>
                  ${course.price || 0}
                </div>
                <p style={{ color: 'var(--gray-500)', fontSize: '0.9rem' }}>
                  One-time payment
                </p>
              </div>

              {isAuthenticated && isStudent() && !isEnrolled && (
                <button
                  onClick={handleEnroll}
                  className="btn btn-primary"
                  disabled={enrolling}
                  style={{ width: '100%', marginBottom: '15px', padding: '14px' }}
                >
                  {enrolling ? 'Enrolling...' : 'Enroll Now'}
                </button>
              )}

              {isEnrolled && (
                <div style={{ 
                  backgroundColor: '#d1fae5', 
                  color: '#065f46', 
                  padding: '12px', 
                  borderRadius: '8px',
                  textAlign: 'center',
                  marginBottom: '15px'
                }}>
                  ✓ You are enrolled in this course
                </div>
              )}

              {!isAuthenticated && (
                <div style={{ textAlign: 'center' }}>
                  <p style={{ marginBottom: '15px', color: 'var(--gray-600)' }}>
                    Login to enroll in this course
                  </p>
                  <Link to="/login" className="btn btn-primary" style={{ width: '100%', marginBottom: '10px' }}>
                    Login
                  </Link>
                  <Link to="/register" className="btn btn-secondary" style={{ width: '100%' }}>
                    Register
                  </Link>
                </div>
              )}

              <div style={{ 
                borderTop: '1px solid var(--gray-200)', 
                paddingTop: '20px',
                marginTop: '20px'
              }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '10px' }}>
                  <span style={{ color: 'var(--gray-600)' }}>Modules</span>
                  <span style={{ fontWeight: 600 }}>{course.modules?.length || 0}</span>
                </div>
                <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                  <span style={{ color: 'var(--gray-600)' }}>Created</span>
                  <span style={{ fontWeight: 600 }}>
                    {course.createdAt ? new Date(course.createdAt).toLocaleDateString() : 'N/A'}
                  </span>
                </div>
              </div>
            </div>

            <Link 
              to="/courses" 
              className="btn btn-secondary" 
              style={{ width: '100%', marginTop: '15px' }}
            >
              ← Back to Courses
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
};

export default CourseDetail;
