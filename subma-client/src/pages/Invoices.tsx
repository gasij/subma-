import { useState, useEffect } from 'react';
import { invoicesApi } from '../api/invoices';
import { usersApi } from '../api/users';
import { Invoice, User } from '../types';
import Modal from '../components/Modal';

export default function Invoices() {
  const [invoices, setInvoices] = useState<Invoice[]>([]);
  const [users, setUsers] = useState<User[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingInvoice, setEditingInvoice] = useState<Invoice | null>(null);
  const [formData, setFormData] = useState<Partial<Invoice>>({
    id: '',
    userId: '',
    year: new Date().getFullYear(),
    month: new Date().getMonth() + 1,
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);
      const [invoicesData, usersData] = await Promise.all([
        invoicesApi.getAll(),
        usersApi.getAll(),
      ]);
      setInvoices(invoicesData);
      setUsers(usersData);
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
    setEditingInvoice(null);
    setFormData({
      id: '',
      userId: '',
      year: new Date().getFullYear(),
      month: new Date().getMonth() + 1,
    });
    setIsModalOpen(true);
  };

  const handleEdit = (invoice: Invoice) => {
    setEditingInvoice(invoice);
    setFormData({
      id: invoice.id,
      userId: invoice.userId,
      year: invoice.year,
      month: invoice.month,
    });
    setIsModalOpen(true);
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Вы уверены, что хотите удалить этот счет?')) return;

    try {
      await invoicesApi.delete(id);
      await loadData();
    } catch (err) {
      setError('Ошибка при удалении счета');
      console.error(err);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editingInvoice) {
        await invoicesApi.update(editingInvoice.id, {
          ...formData,
          createAt: editingInvoice.createAt,
        } as Invoice);
      } else {
        const newInvoice: Invoice = {
          id: formData.id || crypto.randomUUID(),
          userId: formData.userId || '',
          createAt: new Date().toISOString(),
          year: formData.year || new Date().getFullYear(),
          month: formData.month || new Date().getMonth() + 1,
        };
        await invoicesApi.create(newInvoice);
      }
      setIsModalOpen(false);
      await loadData();
    } catch (err) {
      setError('Ошибка при сохранении счета');
      console.error(err);
    }
  };

  if (loading) {
    return <div className="loading">Загрузка...</div>;
  }

  return (
    <div>
      <div className="page-header">
        <h2>Счета</h2>
        <button className="btn btn-primary" onClick={handleCreate}>
          + Добавить счет
        </button>
      </div>

      {error && <div className="error">{error}</div>}

      <div className="table-container">
        {invoices.length === 0 ? (
          <div className="empty-state">
            <p>Счета не найдены</p>
          </div>
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Пользователь</th>
                <th>Год</th>
                <th>Месяц</th>
                <th>Дата создания</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              {invoices.map((invoice) => (
                <tr key={invoice.id}>
                  <td>{invoice.id}</td>
                  <td>{invoice.user?.id || invoice.userId}</td>
                  <td>{invoice.year}</td>
                  <td>{invoice.month}</td>
                  <td>{new Date(invoice.createAt).toLocaleDateString('ru-RU')}</td>
                  <td>
                    <button
                      className="btn btn-secondary"
                      onClick={() => handleEdit(invoice)}
                      style={{ marginRight: '0.5rem' }}
                    >
                      Редактировать
                    </button>
                    <button
                      className="btn btn-danger"
                      onClick={() => handleDelete(invoice.id)}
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
        title={editingInvoice ? 'Редактировать счет' : 'Создать счет'}
      >
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>ID</label>
            <input
              type="text"
              value={formData.id || ''}
              onChange={(e) => setFormData({ ...formData, id: e.target.value })}
              required
              disabled={!!editingInvoice}
            />
          </div>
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
            <label>Год</label>
            <input
              type="number"
              min="2000"
              max="2100"
              value={formData.year || new Date().getFullYear()}
              onChange={(e) => setFormData({ ...formData, year: parseInt(e.target.value) })}
              required
            />
          </div>
          <div className="form-group">
            <label>Месяц</label>
            <select
              value={formData.month || 1}
              onChange={(e) => setFormData({ ...formData, month: parseInt(e.target.value) })}
              required
            >
              {Array.from({ length: 12 }, (_, i) => i + 1).map((month) => (
                <option key={month} value={month}>
                  {month}
                </option>
              ))}
            </select>
          </div>
          <div className="form-actions">
            <button type="button" className="btn btn-secondary" onClick={() => setIsModalOpen(false)}>
              Отмена
            </button>
            <button type="submit" className="btn btn-primary">
              {editingInvoice ? 'Сохранить' : 'Создать'}
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
}

