import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { lessonsAPI } from '../services/api.jsx';
import { toast } from 'react-toastify';

const EditLesson = () => {
  const { courseId, moduleId, lessonId } = useParams();
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    videoUrl: '',
    durationMinutes: ''
  });
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    fetchLesson();
  }, [courseId, moduleId, lessonId]);

  const fetchLesson = async () => {
    try {
      const response = await lessonsAPI.getById(courseId, moduleId, lessonId);
      const lesson = response.data;
      setFormData({
        videoUrl: lesson.videoUrl || '',
        durationMinutes: lesson.durationMinutes || ''
      });
    } catch (error) {
      toast.error('Failed to load lesson');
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
      await lessonsAPI.update(courseId, moduleId, lessonId, {
        videoUrl: formData.videoUrl,
        durationMinutes: parseInt(formData.durationMinutes)
      });
      toast.success('Lesson updated successfully');
      navigate(`/admin/courses/${courseId}/edit`);
    } catch (error) {
      toast.error(error.response?.data?.message || 'Failed to update lesson');
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async () => {
    if (!window.confirm('Are you sure you want to delete this lesson?')) return;

    try {
      await lessonsAPI.delete(courseId, moduleId, lessonId);
      toast.success('Lesson deleted successfully');
      navigate(`/admin/courses/${courseId}/edit`);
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
    <div className="container" style={{ padding: '40px 20px', maxWidth: '600px' }}>
      <div className="card">
        <div className="card-header">
          <h2>Edit Lesson</h2>
        </div>

        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="videoUrl">Video URL</label>
            <input
              type="text"
              id="videoUrl"
              name="videoUrl"
              className="form-control"
              value={formData.videoUrl}
              onChange={handleChange}
              placeholder="Enter video URL"
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="durationMinutes">Duration (minutes)</label>
            <input
              type="number"
              id="durationMinutes"
              name="durationMinutes"
              className="form-control"
              value={formData.durationMinutes}
              onChange={handleChange}
              min="1"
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

        <button
          onClick={handleDelete}
          className="btn btn-danger"
          style={{ marginTop: '15px' }}
        >
          Delete Lesson
        </button>
      </div>
    </div>
  );
};

export default EditLesson;
