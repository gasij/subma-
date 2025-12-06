import apiClient from './client';
import { Application } from '../types';

export const applicationsApi = {
  getAll: async (): Promise<Application[]> => {
    const response = await apiClient.get<Application[]>('/applications');
    return response.data;
  },

  getById: async (id: string): Promise<Application> => {
    const response = await apiClient.get<Application>(`/applications/${id}`);
    return response.data;
  },

  create: async (application: Application): Promise<Application> => {
    const response = await apiClient.post<Application>('/applications', application);
    return response.data;
  },

  update: async (id: string, application: Application): Promise<void> => {
    await apiClient.put(`/applications/${id}`, application);
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/applications/${id}`);
  },
};

