import { useState, useEffect } from 'react';
import { placesApi } from '../api/places';
import { Place } from '../types';
import Modal from '../components/Modal';

export default function Places() {
  const [places, setPlaces] = useState<Place[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [editingPlace, setEditingPlace] = useState<Place | null>(null);
  const [formData, setFormData] = useState<Partial<Place>>({ id: '', name: '' });

  useEffect(() => {
    loadPlaces();
  }, []);

  const loadPlaces = async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await placesApi.getAll();
      setPlaces(data);
    } catch (err: any) {
      if (err.code === 'ERR_NETWORK' || err.message === 'Network Error') {
        setError('Не удалось подключиться к серверу. Убедитесь, что backend запущен на http://localhost:5129');
      } else {
        setError(err.response?.data?.message || 'Ошибка при загрузке пиццерий');
      }
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  const handleCreate = () => {
    setEditingPlace(null);
    setFormData({ id: '', name: '' });
    setIsModalOpen(true);
  };

  const handleEdit = (place: Place) => {
    setEditingPlace(place);
    setFormData(place);
    setIsModalOpen(true);
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Вы уверены, что хотите удалить эту пиццерию?')) return;

    try {
      await placesApi.delete(id);
      await loadPlaces();
    } catch (err) {
      setError('Ошибка при удалении пиццерии');
      console.error(err);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (editingPlace) {
        await placesApi.update(editingPlace.id, formData as Place);
      } else {
        const newPlace: Place = {
          id: formData.id || crypto.randomUUID(),
          name: formData.name || '',
        };
        await placesApi.create(newPlace);
      }
      setIsModalOpen(false);
      await loadPlaces();
    } catch (err) {
      setError('Ошибка при сохранении пиццерии');
      console.error(err);
    }
  };

  if (loading) {
    return <div className="loading">Загрузка...</div>;
  }

  return (
    <div>
      <div className="page-header">
        <h2>Пиццерии</h2>
        <button className="btn btn-primary" onClick={handleCreate}>
          + Добавить пиццерию
        </button>
      </div>

      {error && <div className="error">{error}</div>}

      <div className="table-container">
        {places.length === 0 ? (
          <div className="empty-state">
            <p>Пиццерии не найдены</p>
          </div>
        ) : (
          <table className="table">
            <thead>
              <tr>
                <th>ID</th>
                <th>Название</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              {places.map((place) => (
                <tr key={place.id}>
                  <td>{place.id}</td>
                  <td>{place.name}</td>
                  <td>
                    <button
                      className="btn btn-secondary"
                      onClick={() => handleEdit(place)}
                      style={{ marginRight: '0.5rem' }}
                    >
                      Редактировать
                    </button>
                    <button
                      className="btn btn-danger"
                      onClick={() => handleDelete(place.id)}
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
        title={editingPlace ? 'Редактировать пиццерию' : 'Создать пиццерию'}
      >
        <form onSubmit={handleSubmit}>
          <div className="form-group">
            <label>ID</label>
            <input
              type="text"
              value={formData.id || ''}
              onChange={(e) => setFormData({ ...formData, id: e.target.value })}
              required
              disabled={!!editingPlace}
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
          <div className="form-actions">
            <button type="button" className="btn btn-secondary" onClick={() => setIsModalOpen(false)}>
              Отмена
            </button>
            <button type="submit" className="btn btn-primary">
              {editingPlace ? 'Сохранить' : 'Создать'}
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
}

