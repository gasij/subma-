import apiClient from './client';
import { Invoice } from '../types';

export const invoicesApi = {
  getAll: async (): Promise<Invoice[]> => {
    const response = await apiClient.get<Invoice[]>('/invoices');
    return response.data;
  },

  getById: async (id: string): Promise<Invoice> => {
    const response = await apiClient.get<Invoice>(`/invoices/${id}`);
    return response.data;
  },

  getWithItems: async (id: string): Promise<Invoice> => {
    const response = await apiClient.get<Invoice>(`/invoices/${id}/with-items`);
    return response.data;
  },

  getByUserId: async (userId: string): Promise<Invoice[]> => {
    const response = await apiClient.get<Invoice[]>(`/invoices/user/${userId}`);
    return response.data;
  },

  create: async (invoice: Invoice): Promise<Invoice> => {
    const response = await apiClient.post<Invoice>('/invoices', invoice);
    return response.data;
  },

  update: async (id: string, invoice: Invoice): Promise<void> => {
    await apiClient.put(`/invoices/${id}`, invoice);
  },

  delete: async (id: string): Promise<void> => {
    await apiClient.delete(`/invoices/${id}`);
  },
};

