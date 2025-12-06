import apiClient from './client';
import { Subscription } from '../types';

export const subscriptionsApi = {
  getAll: async (): Promise<Subscription[]> => {
    const response = await apiClient.get<Subscription[]>('/subscriptions');
    return response.data;
  },

  getById: async (id: string): Promise<Subscription> => {
    const response = await apiClient.get<Subscription>(`/subscriptions/${id}`);
    return response.data;
  },

  getByUserId: async (userId: string): Promise<Subscription[]> => {
    const response = await apiClient.get<Subscription[]>(`/subscriptions/user/${userId}`);
    return response.data;
  },

  getActive: async (): Promise<Subscription[]> => {
    const response = await apiClient.get<Subscription[]>('/subscriptions/active');
    return response.data;
  },

  create: async (subscription: Subscription): Promise<Subscription> => {
    const response = await apiClient.post<Subscription>('/subscriptions', subscription);
    return response.data;
  },

  update: async (id: string, subscription: Subscription): Promise<void> => {
    await apiClient.put(`/subscriptions/${id}`, subscription);
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/subscriptions/${id}`);
  },

  pause: async (id: string): Promise<Subscription> => {
    const response = await apiClient.post<Subscription>(`/subscriptions/${id}/pause`);
    return response.data;
  },

  resume: async (id: string): Promise<Subscription> => {
    const response = await apiClient.post<Subscription>(`/subscriptions/${id}/resume`);
    return response.data;
  },
};

