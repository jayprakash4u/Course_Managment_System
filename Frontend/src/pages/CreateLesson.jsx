import React, { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { lessonsAPI } from '../services/api.jsx';
import { toast } from 'react-toastify';

const CreateLesson = () => {
  const { courseId, moduleId } = useParams();
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    videoUrl: '',
    durationMinutes: ''
  });
  const [loading, setLoading] = useState(false);

  const handleChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);

    try {
      await lessonsAPI.create(courseId, moduleId, {
        videoUrl: formData.videoUrl,
        durationMinutes: parseInt(formData.durationMinutes),
        moduleId: parseInt(moduleId)
      });
      toast.success('Lesson created successfully');
      navigate(`/admin/courses/${courseId}/edit`);
    } catch (error) {
      toast.error(error.response?.data?.message || 'Failed to create lesson');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container" style={{ padding: '40px 20px', maxWidth: '600px' }}>
      <div className="card">
        <div className="card-header">
          <h2>Create New Lesson</h2>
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
              placeholder="Enter video URL (YouTube, Vimeo, etc.)"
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
            disabled={loading}
          >
            {loading ? 'Creating...' : 'Create Lesson'}
          </button>
        </form>
      </div>
    </div>
  );
};

export default CreateLesson;
