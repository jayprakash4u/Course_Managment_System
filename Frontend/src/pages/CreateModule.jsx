import React, { useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { modulesAPI } from '../services/api';
import { toast } from 'react-toastify';

const CreateModule = () => {
  const { courseId } = useParams();
  const navigate = useNavigate();
  const [formData, setFormData] = useState({
    title: '',
    description: ''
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
      await modulesAPI.create(courseId, formData);
      toast.success('Module created successfully');
      navigate(`/admin/courses/${courseId}/edit`);
    } catch (error) {
      toast.error(error.response?.data?.message || 'Failed to create module');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="container" style={{ padding: '40px 20px', maxWidth: '600px' }}>
      <div className="card">
        <div className="card-header">
          <h2>Create New Module</h2>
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

          <div className="form-group">
            <label htmlFor="description">Description</label>
            <textarea
              id="description"
              name="description"
              className="form-control"
              value={formData.description}
              onChange={handleChange}
              rows="4"
              required
            />
          </div>

          <button
            type="submit"
            className="btn btn-primary"
            disabled={loading}
          >
            {loading ? 'Creating...' : 'Create Module'}
          </button>
        </form>
      </div>
    </div>
  );
};

export default CreateModule;
