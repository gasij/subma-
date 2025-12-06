import { useState, useEffect } from 'react';
import { subscriptionsApi } from '../api/subscriptions';
import { usersApi } from '../api/users';
import { applicationsApi } from '../api/applications';
import { Subscription, User, Application } from '../types';
import Modal from '../components/Modal';

const STATUS_LABELS: Record<number, string> = {
  0: 'Активная',
  1: 'Приостановлена',
  2: 'Отмененная',
  3: 'Заблокированная за неуплату',
};

export default function Subscriptions() {
  const [subscriptions, setSubscriptions] = useState<Subscription[]>([]);
  const [users, setUsers] = useState<User[]>([]);
  const [applications, setApplications] = useState<Application[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingSubscription, setEditingSubscription] = useState<Subscription | null>(null);
  const [formData, setFormData] = useState<Partial<Subscription>>({
    id: '',
    status: 0,
    userId: '',
    applicationId: '',
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);
      const [subsData, usersData, appsData] = await Promise.all([
        subscriptionsApi.getAll(),
        usersApi.getAll(),
        applicationsApi.getAll(),
      ]);
      setSubscriptions(subsData);
      setUsers(usersData);
      setApplications(appsData);
    } catch (err: any) {
      if (err.code === 'ERR_NETWORK' || err.message === 'Network Error') {
        setError('Не удалось подключиться к серверу. Убедитесь, что backend запущен на http://localhost:5129');
      } else {
        setError(err.response?.data?.message || 'Ошибка при загрузке данных');
      }
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingSubscription(null);
    setFormData({
      id: '',
      status: 0,
      userId: '',
      applicationId: '',
    });
    setIsModalOpen(true);
  };

  const handleEdit = (subscription: Subscription) => {
    setEditingSubscription(subscription);
    setFormData({
      id: subscription.id,
      status: subscription.status,
      userId: subscription.userId,
      applicationId: subscription.applicationId,
    });
    setIsModalOpen(true);
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Вы уверены, что хотите удалить эту подписку?')) return;

    try {
      setError(null);
      await subscriptionsApi.delete(id);
      await loadData();
    } catch (err: any) {
      setError(err.response?.data?.message || 'Ошибка при удалении подписки');
      console.error(err);
    }
  };

  const handlePause = async (id: string) => {
    if (!confirm('Приостановить подписку? При возобновлении дата окончания будет сдвинута.')) return;

    try {
      setError(null);
      await subscriptionsApi.pause(id);
      await loadData();
    } catch (err: any) {
      setError(err.response?.data?.message || 'Ошибка при приостановке подписки');
      console.error(err);
    }
  };

  const handleResume = async (id: string) => {
    if (!confirm('Возобновить подписку?')) return;

    try {
      setError(null);
      await subscriptionsApi.resume(id);
      await loadData();
    } catch (err: any) {
      setError(err.response?.data?.message || 'Ошибка при возобновлении подписки');
      console.error(err);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      if (editingSubscription) {
        const updateData: any = {
          id: editingSubscription.id,
          status: formData.status || 0,
          userId: formData.userId || '',
          applicationId: formData.applicationId || '',
          start: editingSubscription.start,
          pausedAt: editingSubscription.pausedAt,
          resumedAt: editingSubscription.resumedAt,
        };
        await subscriptionsApi.update(editingSubscription.id, updateData);
      } else {
        const newSubscription: any = {
          status: 0, // Всегда активная при создании
          userId: formData.userId || '',
          applicationId: formData.applicationId || '',
        };
        if (formData.id && formData.id.trim() !== '') {
          newSubscription.id = formData.id;
        }
        await subscriptionsApi.create(newSubscription);
      }
      setIsModalOpen(false);
      await loadData();
    } catch (err: any) {
      const errorMessage = err.response?.data?.message 
        || err.response?.data 
        || err.message 
        || 'Ошибка при сохранении подписки';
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
        <h2>Подписки</h2>
        <button className="btn btn-primary" onClick={handleCreate}>
          + Добавить подписку
        </button>
      </div>

      {error && <div className="error">{error}</div>}

      <div className="table-container">
        {subscriptions.length === 0 ? (
          <div className="empty-state">
            <p>Подписки не найдены</p>
          </div>
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Дата активации</th>
                <th>Статус</th>
                <th>Пользователь</th>
                <th>Приложение</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              {subscriptions.map((sub) => (
                <tr key={sub.id}>
                  <td style={{ fontSize: '0.85rem' }}>{sub.id.substring(0, 8)}...</td>
                  <td>{new Date(sub.start).toLocaleDateString('ru-RU')}</td>
                  <td>
                    <span style={{
                      padding: '0.25rem 0.5rem',
                      borderRadius: '4px',
                      fontSize: '0.85rem',
                      backgroundColor: sub.status === 0 ? '#d4edda' : sub.status === 1 ? '#fff3cd' : '#f8d7da',
                      color: sub.status === 0 ? '#155724' : sub.status === 1 ? '#856404' : '#721c24',
                    }}>
                      {STATUS_LABELS[sub.status] || 'Неизвестно'}
                    </span>
                  </td>
                  <td>{sub.user?.id || sub.userId}</td>
                  <td>{sub.application?.name || sub.applicationId}</td>
                  <td>
                    <div style={{ display: 'flex', gap: '0.5rem', flexWrap: 'wrap' }}>
                      {sub.status === 0 && (
                        <button
                          className="btn btn-secondary"
                          onClick={() => handlePause(sub.id)}
                          style={{ fontSize: '0.85rem', padding: '0.5rem 0.75rem' }}
                        >
                          Приостановить
                        </button>
                      )}
                      {sub.status === 1 && (
                        <button
                          className="btn btn-success"
                          onClick={() => handleResume(sub.id)}
                          style={{ fontSize: '0.85rem', padding: '0.5rem 0.75rem' }}
                        >
                          Возобновить
                        </button>
                      )}
                      <button
                        className="btn btn-secondary"
                        onClick={() => handleEdit(sub)}
                        style={{ fontSize: '0.85rem', padding: '0.5rem 0.75rem' }}
                      >
                        Редактировать
                      </button>
                      <button
                        className="btn btn-danger"
                        onClick={() => handleDelete(sub.id)}
                        style={{ fontSize: '0.85rem', padding: '0.5rem 0.75rem' }}
                      >
                        Удалить
                      </button>
                    </div>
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
        title={editingSubscription ? 'Редактировать подписку' : 'Создать подписку'}
      >
        <form onSubmit={handleSubmit}>
          {!editingSubscription && (
            <div className="form-group">
              <label>ID {'(необязательно, будет сгенерирован автоматически)'}</label>
              <input
                type="text"
                value={formData.id || ''}
                onChange={(e) => setFormData({ ...formData, id: e.target.value })}
                placeholder="Оставьте пустым для автогенерации"
              />
            </div>
          )}
          <div className="form-group">
            <small style={{ color: '#666', fontSize: '0.85rem', display: 'block', marginBottom: '0.5rem' }}>
              Подписка работает по принципу ежедневного начисления. Каждый день использования добавляется к счету. 
              При приостановке подписки начисления прекращаются. Счет формируется в конце месяца.
            </small>
          </div>
          {editingSubscription && (
            <div className="form-group">
              <label>Статус</label>
              <select
                value={formData.status}
                onChange={(e) => setFormData({ ...formData, status: parseInt(e.target.value) })}
                required
              >
                <option value={0}>Активная</option>
                <option value={1}>Приостановлена</option>
                <option value={2}>Отмененная</option>
                <option value={3}>Заблокированная за неуплату</option>
              </select>
            </div>
          )}
          <div className="form-group">
            <label>Пользователь</label>
            <select
              value={formData.userId || ''}
              onChange={(e) => setFormData({ ...formData, userId: e.target.value })}
              required
            >
              <option value="">Выберите пользователя</option>
              {users.map((user) => (
                <option key={user.id} value={user.id}>
                  {user.id}
                </option>
              ))}
            </select>
          </div>
          <div className="form-group">
            <label>Приложение</label>
            <select
              value={formData.applicationId || ''}
              onChange={(e) => setFormData({ ...formData, applicationId: e.target.value })}
              required
            >
              <option value="">Выберите приложение</option>
              {applications.map((app) => (
                <option key={app.id} value={app.id}>
                  {app.name}
                </option>
              ))}
            </select>
          </div>
          <div className="form-actions">
            <button type="button" className="btn btn-secondary" onClick={() => setIsModalOpen(false)}>
              Отмена
            </button>
            <button type="submit" className="btn btn-primary">
              {editingSubscription ? 'Сохранить' : 'Создать'}
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
