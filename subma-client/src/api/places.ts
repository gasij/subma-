import apiClient from './client';
import { Place } from '../types';

export const placesApi = {
  getAll: async (): Promise<Place[]> => {
    const response = await apiClient.get<Place[]>('/places');
    return response.data;
  },

  getById: async (id: string): Promise<Place> => {
    const response = await apiClient.get<Place>(`/places/${id}`);
    return response.data;
  },

  create: async (place: Place): Promise<Place> => {
    const response = await apiClient.post<Place>('/places', place);
    return response.data;
  },

  update: async (id: string, place: Place): Promise<void> => {
    await apiClient.put(`/places/${id}`, place);
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/places/${id}`);
  },
};

