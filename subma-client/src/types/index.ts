export interface User {
  id: string;
}

export interface Place {
  id: string;
  name: string;
}

export interface Application {
  id: string;
  name: string;
  price: number;
}

export interface Subscription {
  id: string;
  start: string;
  pausedAt?: string | null; // Дата приостановки
  resumedAt?: string | null; // Дата возобновления
  status: number; // 0 - Активная, 1 - Приостановлена, 2 - Отмененная, 3 - Заблокированная за неуплату
  userId: string;
  applicationId: string;
  user?: User;
  application?: Application;
  subscriptionItems?: SubscriptionItem[];
}

export interface SubscriptionItem {
  id: string;
  placeId: string;
  subscriptionId: string;
  place?: Place;
}

export interface History {
  id: string;
  placeId: string;
  start: string;
  end: string;
  applicationId: string;
  subscriptionId: string;
  place?: Place;
  application?: Application;
  subscription?: Subscription;
}

export interface Invoice {
  id: string;
  userId: string;
  createAt: string;
  year: number;
  month: number;
  user?: User;
  invoiceItems?: InvoiceItem[];
}

export interface InvoiceItem {
  id: string;
  applicationId: string;
  placeId: string;
  invoiceId: string;
  price: number;
  application?: Application;
  place?: Place;
}

