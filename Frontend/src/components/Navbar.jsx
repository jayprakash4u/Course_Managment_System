import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext.jsx';

const Navbar = () => {
  const { user, logout, isAuthenticated, isAdmin, isInstructor, isStudent } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  // Get user initial for avatar
  const getUserInitial = () => {
    if (user?.name) {
      return user.name.charAt(0).toUpperCase();
    }
    if (user?.email) {
      return user.email.charAt(0).toUpperCase();
    }
    return 'U';
  };

  return (
    <nav className="navbar">
      <div className="container">
        <Link to="/" className="navbar-brand">
          CourseHub
        </Link>
        
        <div className="navbar-links">
          <Link to="/courses">Browse Courses</Link>
          
          {isAuthenticated ? (
            <>
              {/* Student Links */}
              {isStudent() && (
                <Link to="/my-enrollments">My Enrollments</Link>
              )}
              
              {/* Admin Links */}
              {isAdmin() && (
                <Link to="/admin" className="nav-admin-link">
                  ⚙️ Admin
                </Link>
              )}
              
              {/* Instructor Links */}
              {(isInstructor() || isAdmin()) && (
                <Link to="/instructor" className="nav-admin-link">
                  📚 Instructor
                </Link>
              )}
              
              <div style={{ display: 'flex', alignItems: 'center', marginLeft: '15px' }}>
                {/* User Avatar */}
                <div 
                  style={{
                    width: '36px',
                    height: '36px',
                    borderRadius: '50%',
                    backgroundColor: isAdmin() ? '#dc2626' : isInstructor() ? '#7c3aed' : 'var(--primary)',
                    color: 'white',
                    display: 'flex',
                    alignItems: 'center',
                    justifyContent: 'center',
                    fontWeight: 600,
                    fontSize: '14px',
                    marginRight: '10px'
                  }}
                  title={`${user?.name || user?.email} (${user?.role})`}
                >
                  {getUserInitial()}
                </div>
                
                {/* User Name */}
                <span style={{ color: 'var(--gray-700)', marginRight: '10px', fontWeight: 500 }}>
                  {user?.name || user?.email?.split('@')[0]}
                </span>
                
                <button onClick={handleLogout} className="btn btn-secondary" style={{ padding: '6px 14px', fontSize: '13px' }}>
                  Logout
                </button>
              </div>
            </>
          ) : (
            <>
              <Link to="/login">Login</Link>
              <Link to="/register" className="btn btn-primary" style={{ padding: '8px 20px' }}>
                Register
              </Link>
            </>
          )}
        </div>
      </div>
    </nav>
  );
};

export default Navbar;
