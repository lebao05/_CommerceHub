import { gateway, request } from './commerce';

export type ReviewMedia = {
  id: string;
  mediaType: 'Image' | 'Video';
  url: string;
  fileName: string;
  contentType: string;
  sizeBytes: number;
  displayOrder: number;
};

export type OrderReview = {
  id: string;
  productId: string;
  orderItemId: string;
  rating: number;
  content: string;
  createdAt: string;
  updatedAt: string | null;
  media: ReviewMedia[];
};

export type ProductReviews = {
  productId: string;
  page: number;
  pageSize: number;
  totalCount: number;
  averageRating: number | null;
  items: OrderReview[];
};

export const reviewService = {
  getProductReviews: (productId: string, page = 1, pageSize = 50) =>
    request<ProductReviews>(`/reviews/products/${productId}?page=${page}&pageSize=${pageSize}`),

  getMyReviews: (page = 1, pageSize = 50) =>
    request<{ page: number; pageSize: number; totalCount: number; items: OrderReview[] }>(
      `/reviews/me?page=${page}&pageSize=${pageSize}`),

  updateReview: (reviewId: string, rating: number, content: string) =>
    request<OrderReview>(`/reviews/${reviewId}`, 'PUT', { rating, content }),

  deleteReview: (reviewId: string) =>
    request<void>(`/reviews/${reviewId}`, 'DELETE'),

  async createReview(orderItemId: string, rating: number, content: string, files: File[]) {
    const form = new FormData();
    form.set('OrderItemId', orderItemId);
    form.set('Rating', String(rating));
    form.set('Content', content);
    files.forEach(file => form.append('Files', file));
    const headers: Record<string, string> = { Accept: 'application/json' };
    const csrf = document.cookie.split(';').map(item => item.trim()).find(item => item.startsWith('XSRF-TOKEN='));
    if (csrf) headers['X-XSRF-TOKEN'] = decodeURIComponent(csrf.substring(11));
    const response = await fetch(gateway + '/api/reviews', { method: 'POST', credentials: 'include', headers, body: form });
    const text = await response.text();
    let result: { error?: string; detail?: string; title?: string } = {};
    try { result = text ? JSON.parse(text) : {}; } catch { result = { detail: text }; }
    if (!response.ok) throw new Error(result.detail || result.error || result.title || 'Unable to submit this review.');
    return result;
  },

  mediaUrl: (media: ReviewMedia) => gateway + media.url,
};
