import React, { createContext, useState, useEffect, useContext } from 'react';
import { jwtDecode } from 'jwt-decode';
import api from '../services/api.jsx';

const AuthContext = createContext(null);

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
};

export const AuthProvider = ({ children }) => {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const token = localStorage.getItem('token');
    if (token) {
      try {
        const decoded = jwtDecode(token);
        console.log('JWT Decoded:', decoded); // Debug log
        
        // JWT standard claims: sub, email, role, name, exp, iat, jti
        // Extract role from the 'role' claim
        const userRole = decoded.role || decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
        
        // Check if token is expired
        if (decoded.exp * 1000 < Date.now()) {
          localStorage.removeItem('token');
          setUser(null);
        } else {
          setUser({
            id: decoded.sub || decoded.nameid,
            email: decoded.email,
            role: userRole,
            name: decoded.name || decoded.unique_name || decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name']
          });
          
          console.log('User set with role:', userRole); // Debug log
        }
      } catch (error) {
        console.error('JWT decode error:', error);
        localStorage.removeItem('token');
        setUser(null);
      }
    }
    setLoading(false);
  }, []);

  const login = async (email, password) => {
    try {
      const response = await api.post('/auth/login', { email, password });
      const { token } = response.data;
      localStorage.setItem('token', token);
      
      const decoded = jwtDecode(token);
      console.log('Login JWT Decoded:', decoded); // Debug log
      
      const userRole = decoded.role || decoded['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
      
      setUser({
        id: decoded.sub || decoded.nameid,
        email: decoded.email,
        role: userRole,
        name: decoded.name || decoded.unique_name || decoded['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name']
      });
      
      console.log('User logged in with role:', userRole); // Debug log
      
      return { success: true };
    } catch (error) {
      console.error('Login error:', error.response?.data || error.message);
      return {
        success: false,
        message: error.response?.data?.message || 'Login failed'
      };
    }
  };

  const register = async (userData) => {
    try {
      const response = await api.post('/auth/register', {
        fullName: userData.fullName,
        email: userData.email,
        password: userData.password,
        role: userData.role || 'Student'
      });
      return { success: true, message: 'Registration successful!' };
    } catch (error) {
      console.error('Register error:', error.response?.data || error.message);
      return {
        success: false,
        message: error.response?.data?.message || 'Registration failed'
      };
    }
  };

  const logout = () => {
    localStorage.removeItem('token');
    setUser(null);
  };

  const isAdmin = () => {
    console.log('isAdmin check - user role:', user?.role); // Debug log
    return user?.role === 'Admin';
  };

  const isStudent = () => {
    return user?.role === 'Student';
  };

  const isInstructor = () => {
    return user?.role === 'Instructor';
  };

  const value = {
    user,
    loading,
    login,
    register,
    logout,
    isAdmin,
    isStudent,
    isInstructor,
    isAuthenticated: !!user
  };

  return (
    <AuthContext.Provider value={value}>
      {!loading && children}
    </AuthContext.Provider>
  );
};
