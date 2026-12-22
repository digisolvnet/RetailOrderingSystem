export enum OrderStatus {
  Pending = 0,
  Preparing = 1,
  OutForDelivery = 2,
  Delivered = 3,
  Cancelled = 4
}

export interface OrderItem {
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
}

export interface Order {
  id: number;
  tokenNumber: number;
  userId: number;
  orderDate: Date;
  totalAmount: number;
  status: OrderStatus;
  items: OrderItem[];
}

export interface CreateOrderItem {
  productId: number;
  quantity: number;
}

export interface CreateOrder {
  userId: number;
  items: CreateOrderItem[];
}
