import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext.jsx';

const Home = () => {
  const { isAuthenticated, isAdmin, isStudent, isInstructor, user } = useAuth();
  const navigate = useNavigate();

  return (
    <div>
      {/* Hero Section */}
      <section style={{
        background: 'linear-gradient(135deg, var(--primary) 0%, #1e3a5f 100%)',
        color: 'white',
        padding: '80px 20px',
        textAlign: 'center'
      }}>
        <div className="container">
          <h1 style={{ fontSize: '3rem', marginBottom: '20px', fontWeight: 700 }}>
            Welcome to CourseHub
          </h1>
          <p style={{ fontSize: '1.25rem', marginBottom: '30px', opacity: 0.9 }}>
            Learn from the best instructors and advance your career
          </p>
          <div style={{ display: 'flex', gap: '15px', justifyContent: 'center' }}>
            <Link to="/courses" className="btn" style={{
              backgroundColor: 'white',
              color: 'var(--primary)',
              padding: '14px 32px',
              fontWeight: 600
            }}>
              Browse Courses
            </Link>
            {!isAuthenticated && (
              <Link to="/register" className="btn" style={{
                backgroundColor: 'transparent',
                border: '2px solid white',
                color: 'white',
                padding: '14px 32px',
                fontWeight: 600
              }}>
                Get Started
              </Link>
            )}
          </div>
        </div>
      </section>

      {/* User-specific Dashboard Section */}
      {isAuthenticated && (
        <section style={{ padding: '40px 20px', backgroundColor: 'var(--gray-100)' }}>
          <div className="container">
            {/* Quick Links Cards */}
            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(280px, 1fr))', gap: '20px' }}>
              
              {/* Admin Card */}
              {(isAdmin() || isInstructor()) && (
                <div className="card" style={{ textAlign: 'center', padding: '25px' }}>
                  <div style={{ fontSize: '2.5rem', marginBottom: '10px' }}>📚</div>
                  <h3 style={{ color: 'var(--gray-900)', marginBottom: '10px', fontSize: '1.2rem' }}>
                    Teaching
                  </h3>
                  <p style={{ color: 'var(--gray-600)', marginBottom: '15px', fontSize: '0.9rem' }}>
                    Create and manage your courses
                  </p>
                  <Link to="/instructor" className="btn btn-primary" style={{ padding: '10px 24px' }}>
                    Go to Dashboard
                  </Link>
                </div>
              )}

              {/* Student Card */}
              {isStudent() && (
                <div className="card" style={{ textAlign: 'center', padding: '25px' }}>
                  <div style={{ fontSize: '2.5rem', marginBottom: '10px' }}>🎓</div>
                  <h3 style={{ color: 'var(--gray-900)', marginBottom: '10px', fontSize: '1.2rem' }}>
                    My Learning
                  </h3>
                  <p style={{ color: 'var(--gray-600)', marginBottom: '15px', fontSize: '0.9rem' }}>
                    Continue your learning journey
                  </p>
                  <Link to="/my-enrollments" className="btn btn-primary" style={{ padding: '10px 24px' }}>
                    My Courses
                  </Link>
                </div>
              )}

              {/* Browse Card */}
              <div className="card" style={{ textAlign: 'center', padding: '25px' }}>
                <div style={{ fontSize: '2.5rem', marginBottom: '10px' }}>🔍</div>
                <h3 style={{ color: 'var(--gray-900)', marginBottom: '10px', fontSize: '1.2rem' }}>
                  Explore
                </h3>
                <p style={{ color: 'var(--gray-600)', marginBottom: '15px', fontSize: '0.9rem' }}>
                  Discover new courses
                </p>
                <Link to="/courses" className="btn btn-secondary" style={{ padding: '10px 24px' }}>
                  Browse All
                </Link>
              </div>
            </div>
          </div>
        </section>
      )}

      {/* Features Section */}
      <section style={{ padding: '80px 20px' }}>
        <div className="container">
          <h2 style={{ textAlign: 'center', marginBottom: '50px', color: 'var(--gray-900)' }}>
            Why Choose CourseHub?
          </h2>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(280px, 1fr))', gap: '30px' }}>
            <div className="card" style={{ textAlign: 'center', padding: '30px' }}>
              <div style={{ fontSize: '3rem', marginBottom: '15px' }}>🎓</div>
              <h3 style={{ marginBottom: '10px', color: 'var(--gray-900)' }}>Expert Instructors</h3>
              <p style={{ color: 'var(--gray-600)' }}>
                Learn from industry professionals with years of experience
              </p>
            </div>
            <div className="card" style={{ textAlign: 'center', padding: '30px' }}>
              <div style={{ fontSize: '3rem', marginBottom: '15px' }}>⏰</div>
              <h3 style={{ marginBottom: '10px', color: 'var(--gray-900)' }}>Learn Anytime</h3>
              <p style={{ color: 'var(--gray-600)' }}>
                Access courses 24/7 from any device, at your own pace
              </p>
            </div>
            <div className="card" style={{ textAlign: 'center', padding: '30px' }}>
              <div style={{ fontSize: '3rem', marginBottom: '15px' }}>📜</div>
              <h3 style={{ marginBottom: '10px', color: 'var(--gray-900)' }}>Certificates</h3>
              <p style={{ color: 'var(--gray-600)' }}>
                Earn certificates upon completion to showcase your skills
              </p>
            </div>
          </div>
        </div>
      </section>

      {/* CTA Section */}
      {!isAuthenticated && (
        <section style={{
          padding: '80px 20px',
          backgroundColor: 'var(--gray-100)',
          textAlign: 'center'
        }}>
          <div className="container">
            <h2 style={{ color: 'var(--gray-900)', marginBottom: '15px' }}>
              Ready to Start Learning?
            </h2>
            <p style={{ color: 'var(--gray-600)', marginBottom: '30px', fontSize: '1.1rem' }}>
              Join thousands of students already learning on CourseHub
            </p>
            <Link to="/register" className="btn btn-primary" style={{ padding: '14px 40px' }}>
              Create Free Account
            </Link>
          </div>
        </section>
      )}
    </div>
  );
};

export default Home;
