import React, { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { enrollmentsAPI, coursesAPI } from '../services/api.jsx';
import { useAuth } from '../context/AuthContext.jsx';
import { toast } from 'react-toastify';

const MyEnrollments = () => {
  const [enrollments, setEnrollments] = useState([]);
  const [courses, setCourses] = useState({});
  const [loading, setLoading] = useState(true);
  const { user } = useAuth();

  useEffect(() => {
    fetchEnrollments();
  }, [user]);

  const fetchEnrollments = async () => {
    if (!user?.id) {
      setLoading(false);
      return;
    }
    
    try {
      // Get enrollments by student ID
      const response = await enrollmentsAPI.getByStudentId(user.id);
      setEnrollments(response.data);
      
      // Also fetch all courses to display course names
      const coursesResponse = await coursesAPI.getAll();
      const coursesMap = {};
      coursesResponse.data.forEach(course => {
        coursesMap[course.id] = course;
      });
      setCourses(coursesMap);
    } catch (error) {
      console.error('Failed to load enrollments:', error);
      toast.error('Failed to load enrollments');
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
    <div style={{ padding: '40px 20px', backgroundColor: 'var(--gray-100)', minHeight: 'calc(100vh - 64px)' }}>
      <div className="container">
        <h1 style={{ color: 'var(--gray-900)', marginBottom: '30px' }}>
          📚 My Enrollments
        </h1>

        {enrollments.length === 0 ? (
          <div className="card" style={{ textAlign: 'center', padding: '40px' }}>
            <div style={{ fontSize: '4rem', marginBottom: '15px' }}>📭</div>
            <h3 style={{ color: 'var(--gray-700)', marginBottom: '10px' }}>
              You haven't enrolled in any courses yet
            </h3>
            <p style={{ color: 'var(--gray-500)', marginBottom: '20px' }}>
              Browse our courses and start learning today!
            </p>
            <Link to="/courses" className="btn btn-primary" style={{ display: 'inline-block' }}>
              Browse Courses
            </Link>
          </div>
        ) : (
          <div style={{ display: 'grid', gap: '20px' }}>
            {enrollments.map((enrollment) => (
              <div key={enrollment.id} className="card" style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '20px' }}>
                <div>
                  <h3 style={{ marginBottom: '5px', color: 'var(--gray-900)' }}>
                    {courses[enrollment.courseId]?.title || `Course #${enrollment.courseId}`}
                  </h3>
                  <p style={{ color: 'var(--gray-500)', margin: 0 }}>
                    Enrolled on: {enrollment.enrolledAt ? new Date(enrollment.enrolledAt).toLocaleDateString() : 'N/A'}
                  </p>
                </div>
                <div style={{ display: 'flex', alignItems: 'center', gap: '15px' }}>
                  <span style={{ 
                    padding: '6px 12px', 
                    borderRadius: '20px',
                    backgroundColor: enrollment.paymentStatus === 'Paid' ? '#d1fae5' : '#fef3c7',
                    color: enrollment.paymentStatus === 'Paid' ? '#065f46' : '#92400e',
                    fontWeight: 500,
                    fontSize: '0.875rem'
                  }}>
                    {enrollment.paymentStatus || 'Pending'}
                  </span>
                  <Link to={`/courses/${enrollment.courseId}`} className="btn btn-primary">
                    Continue Learning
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

export default MyEnrollments;
