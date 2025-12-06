import { useState, useEffect } from 'react';
import { applicationsApi } from '../api/applications';
import { Application } from '../types';
import Modal from '../components/Modal';

export default function Applications() {
  const [applications, setApplications] = useState<Application[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingApplication, setEditingApplication] = useState<Application | null>(null);
  const [formData, setFormData] = useState<Partial<Application>>({ id: '', name: '', price: 0 });

  useEffect(() => {
    loadApplications();
  }, []);

  const loadApplications = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await applicationsApi.getAll();
      setApplications(data);
    } catch (err: any) {
      if (err.code === 'ERR_NETWORK' || err.message === 'Network Error') {
        setError('Не удалось подключиться к серверу. Убедитесь, что backend запущен на http://localhost:5129');
      } else {
        setError(err.response?.data?.message || 'Ошибка при загрузке приложений');
      }
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingApplication(null);
    setFormData({ id: '', name: '', price: 0 });
    setIsModalOpen(true);
  };

  const handleEdit = (application: Application) => {
    setEditingApplication(application);
    setFormData(application);
    setIsModalOpen(true);
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Вы уверены, что хотите удалить это приложение?')) return;

    try {
      await applicationsApi.delete(id);
      await loadApplications();
    } catch (err) {
      setError('Ошибка при удалении приложения');
      console.error(err);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      if (editingApplication) {
        await applicationsApi.update(editingApplication.id, formData as Application);
      } else {
        // При создании не отправляем ID, если он пустой - сервер сгенерирует его сам
        const newApplication: any = {
          name: formData.name || '',
          price: formData.price || 0,
        };
        // Отправляем ID только если он был указан и валиден
        if (formData.id && formData.id.trim() !== '') {
          newApplication.id = formData.id;
        }
        await applicationsApi.create(newApplication);
      }
      setIsModalOpen(false);
      await loadApplications();
    } catch (err: any) {
      const errorMessage = err.response?.data?.message 
        || err.response?.data 
        || err.message 
        || 'Ошибка при сохранении приложения';
      setError(errorMessage);
      console.error('Ошибка при сохранении:', err.response?.data || err);
    }
  };

  if (loading) {
    return <div className="loading">Загрузка...</div>;
  }

  return (
    <div>
      <div className="page-header">
        <h2>Приложения</h2>
        <button className="btn btn-primary" onClick={handleCreate}>
          + Добавить приложение
        </button>
      </div>

      {error && <div className="error">{error}</div>}

      <div className="table-container">
        {applications.length === 0 ? (
          <div className="empty-state">
            <p>Приложения не найдены</p>
          </div>
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Название</th>
                <th>Цена (руб/мес)</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              {applications.map((app) => (
                <tr key={app.id}>
                  <td>{app.id}</td>
                  <td>{app.name}</td>
                  <td>{app.price.toFixed(2)}</td>
                  <td>
                    <button
                      className="btn btn-secondary"
                      onClick={() => handleEdit(app)}
                      style={{ marginRight: '0.5rem' }}
                    >
                      Редактировать
                    </button>
                    <button
                      className="btn btn-danger"
                      onClick={() => handleDelete(app.id)}
                    >
                      Удалить
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      <Modal
        isOpen={isModalOpen}
        onClose={() => setIsModalOpen(false)}
        title={editingApplication ? 'Редактировать приложение' : 'Создать приложение'}
      >
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>ID {!editingApplication && '(необязательно, будет сгенерирован автоматически)'}</label>
            <input
              type="text"
              value={formData.id || ''}
              onChange={(e) => setFormData({ ...formData, id: e.target.value })}
              required={!!editingApplication}
              disabled={!!editingApplication}
              placeholder={editingApplication ? '' : 'Оставьте пустым для автогенерации'}
            />
          </div>
          <div className="form-group">
            <label>Название</label>
            <input
              type="text"
              value={formData.name || ''}
              onChange={(e) => setFormData({ ...formData, name: e.target.value })}
              required
            />
          </div>
          <div className="form-group">
            <label>Цена (руб/мес)</label>
            <input
              type="number"
              step="0.01"
              min="0"
              value={formData.price || 0}
              onChange={(e) => setFormData({ ...formData, price: parseFloat(e.target.value) })}
              required
            />
          </div>
          <div className="form-actions">
            <button type="button" className="btn btn-secondary" onClick={() => setIsModalOpen(false)}>
              Отмена
            </button>
            <button type="submit" className="btn btn-primary">
              {editingApplication ? 'Сохранить' : 'Создать'}
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
}

