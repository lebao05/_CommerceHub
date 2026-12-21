export const gateway = (import.meta.env.VITE_GATEWAY_BASE_URL || 'http://localhost:5108').replace(/\/$/, '');
export async function request<T>(path: string, method = 'GET', body?: unknown): Promise<T> {
  const headers: Record<string, string> = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  if (method !== 'GET') {
    const cookie = document.cookie.split(';').map(v => v.trim()).find(v => v.startsWith('XSRF-TOKEN='));
    if (cookie) headers['X-XSRF-TOKEN'] = decodeURIComponent(cookie.substring(11));
  }
  const response = await fetch(gateway + '/api' + path, { method, headers, credentials: 'include',
    body: body === undefined ? undefined : JSON.stringify(body) });
  if (response.status === 204) return undefined as T;
  const text = await response.text();
  let data; try { data = JSON.parse(text); } catch { data = { detail: text }; }
  if (!response.ok) throw new Error(response.status === 401 ? 'Please sign in to continue.' :
    data.detail || data.error || data.title || 'Unable to complete this request.');
  return data as T;
}
export type Product = { id: string; name: string; slug: string; description: string; status: string; brandId: string|null; categoryIds: string[]; isFeatured: boolean;
  media: {id: string; mediaType: string}[];
  options: {id: string; name: string; values: {id: string; value: string; price: number}[]}[];
  variants: {id: string; price: number; isActive: boolean; optionValueIds: string[]}[] };
export type Cart = { items: {variantId: string; productId: string; productName: string; quantity: number;
  unitPrice: number; subtotal: number; isAvailable: boolean; options: {name: string; value: string}[]}[];
  subtotal: number | null };
export type Campaign = { id: string; kind: string; title: string; description: string; imageUrl: string;
  linkUrl: string; linkLabel: string };
export type Order = {id: string; status: string; grandTotal: number; discountAmount: number;
  placedAt: string; cancelReason?: string; items: {id: string; productId: string; variantId: string;
    productName: string; quantity: number; unitPrice: number}[]};
export const money = (value: number) => new Intl.NumberFormat('vi-VN', {style:'currency', currency:'VND'}).format(value);
export const productImage = (p: Product) => {
  const media = p.media.find(m => m.mediaType === 'Image');
  return media ? gateway + '/api/catalog/products/' + p.id + '/media/' + media.id : undefined;
};
