import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { modulesAPI, lessonsAPI } from '../services/api.jsx';
import { toast } from 'react-toastify';

const EditModule = () => {
  const { courseId, moduleId } = useParams();
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    title: ''
  });
  const [lessons, setLessons] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    fetchModule();
  }, [courseId, moduleId]);

  const fetchModule = async () => {
    try {
      const response = await modulesAPI.getById(courseId, moduleId);
      const module = response.data;
      setFormData({
        title: module.title || ''
      });
      setLessons(module.lessons || []);
    } catch (error) {
      toast.error('Failed to load module');
      navigate(`/admin/courses/${courseId}/edit`);
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setSaving(true);

    try {
      await modulesAPI.update(courseId, moduleId, formData);
      toast.success('Module updated successfully');
      navigate(`/admin/courses/${courseId}/edit`);
    } catch (error) {
      toast.error(error.response?.data?.message || 'Failed to update module');
    } finally {
      setSaving(false);
    }
  };

  const handleDeleteLesson = async (lessonId) => {
    if (!window.confirm('Are you sure you want to delete this lesson?')) return;

    try {
      await lessonsAPI.delete(courseId, moduleId, lessonId);
      toast.success('Lesson deleted successfully');
      setLessons(lessons.filter(l => l.id !== lessonId));
    } catch (error) {
      toast.error('Failed to delete lesson');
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
    <div className="container" style={{ padding: '40px 20px', maxWidth: '800px' }}>
      <div className="card">
        <div className="card-header">
          <h2>Edit Module</h2>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="title">Module Title</label>
            <input
              type="text"
              id="title"
              name="title"
              className="form-control"
              value={formData.title}
              onChange={handleChange}
              required
            />
          </div>

          <button
            type="submit"
            className="btn btn-primary"
            disabled={saving}
          >
            {saving ? 'Saving...' : 'Save Changes'}
          </button>
        </form>
      </div>

      <div className="card" style={{ marginTop: '20px' }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <h3>Module Lessons</h3>
          <button
            onClick={() => navigate(`/admin/courses/${courseId}/modules/${moduleId}/lessons/create`)}
            className="btn btn-primary"
          >
            Add Lesson
          </button>
        </div>
        
        {lessons.length === 0 ? (
          <p style={{ marginTop: '15px' }}>No lessons yet</p>
        ) : (
          <table className="table" style={{ marginTop: '15px' }}>
            <thead>
              <tr>
                <th>ID</th>
                <th>Video URL</th>
                <th>Duration (min)</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              {lessons.map((lesson) => (
                <tr key={lesson.id}>
                  <td>{lesson.id}</td>
                  <td>{lesson.videoUrl?.substring(0, 30)}...</td>
                  <td>{lesson.durationMinutes}</td>
                  <td>
                    <button
                      onClick={() => navigate(`/admin/courses/${courseId}/modules/${moduleId}/lessons/${lesson.id}/edit`)}
                      className="btn btn-secondary"
                      style={{ marginRight: '10px' }}
                    >
                      Edit
                    </button>
                    <button
                      onClick={() => handleDeleteLesson(lesson.id)}
                      className="btn btn-danger"
                    >
                      Delete
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </div>
  );
};

export default EditModule;
