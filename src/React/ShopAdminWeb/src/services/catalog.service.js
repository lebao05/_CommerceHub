const gatewayBaseUrl = (import.meta.env.VITE_GATEWAY_BASE_URL || 'http://localhost:5108').replace(/\/$/, '');
const apiBaseUrl = `${gatewayBaseUrl}/api`;

function readCookie(name) {
  const prefix = `${name}=`;
  const cookie = document.cookie.split(';').map((item) => item.trim()).find((item) => item.startsWith(prefix));
  return cookie ? decodeURIComponent(cookie.slice(prefix.length)) : null;
}

export async function request(path, { method = 'GET', body } = {}) {
  const headers = { Accept: 'application/json' };
  if (body !== undefined) headers['Content-Type'] = 'application/json';

  if (!['GET', 'HEAD'].includes(method)) {
    const xsrfToken = readCookie('XSRF-TOKEN');
    if (!xsrfToken) {
      throw new Error('The security token is missing. Refresh the page and try again.');
    }
    headers['X-XSRF-TOKEN'] = xsrfToken;
  }

  const response = await fetch(`${apiBaseUrl}${path}`, {
    method,
    credentials: 'include',
    headers,
    ...(body === undefined ? {} : { body: JSON.stringify(body) }),
  });

  if (response.status === 204) return null;

  const contentType = response.headers.get('content-type') || '';
  const payload = contentType.includes('json')
    ? await response.json()
    : await response.text();

  if (!response.ok) {
    const extensionErrors = Array.isArray(payload?.errors)
      ? payload.errors.map((error) => error.message ?? error.Message).filter(Boolean).join('; ')
      : '';
    throw new Error(
      payload?.detail
      || payload?.message
      || payload?.title
      || payload?.error
      || payload?.Error
      || extensionErrors
      || (typeof payload === 'string' ? payload : '')
      || `Request failed (${response.status}).`,
    );
  }

  return payload;
}

function send(method, path, body) {
  return request(path, { method, body });
}

export const catalogService = {
  getBrands: () => request('/brands'),
  createBrand: (body) => send('POST', '/brands', body),

  getCategories: () => request('/categories'),
  createCategory: (body) => send('POST', '/categories', body),
  updateCategory: (id, body) => send('PUT', `/categories/${encodeURIComponent(id)}`, body),
  deleteCategory: (id) => send('DELETE', `/categories/${encodeURIComponent(id)}`),

  getProducts: () => request('/products'),
  getProduct: (id) => request(`/products/${encodeURIComponent(id)}`),
  createProduct: (body) => send('POST', '/products', body),
  updateProduct: (id, body) => send('PUT', `/products/${encodeURIComponent(id)}`, body),

  createProductOption: (productId, body) =>
    send('POST', `/products/${encodeURIComponent(productId)}/options`, body),
  updateProductOption: (productId, optionId, body) =>
    send('PUT', `/products/${encodeURIComponent(productId)}/options/${encodeURIComponent(optionId)}`, body),
  deleteProductOption: (productId, optionId) =>
    send('DELETE', `/products/${encodeURIComponent(productId)}/options/${encodeURIComponent(optionId)}`),

  createProductOptionValue: (productId, optionId, body) =>
    send('POST', `/products/${encodeURIComponent(productId)}/options/${encodeURIComponent(optionId)}/values`, body),
  updateProductOptionValue: (productId, optionId, valueId, body) =>
    send('PUT', `/products/${encodeURIComponent(productId)}/options/${encodeURIComponent(optionId)}/values/${encodeURIComponent(valueId)}`, body),
  deleteProductOptionValue: (productId, optionId, valueId) =>
    send('DELETE', `/products/${encodeURIComponent(productId)}/options/${encodeURIComponent(optionId)}/values/${encodeURIComponent(valueId)}`),
};
