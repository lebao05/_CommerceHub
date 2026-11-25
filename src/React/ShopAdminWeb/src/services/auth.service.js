const gatewayBaseUrl = (import.meta.env.VITE_GATEWAY_BASE_URL || 'http://localhost:5108').replace(/\/$/, '');

export const authService = {
  async getCurrentUser() {
    const response = await fetch(`${gatewayBaseUrl}/userinfo`, {
      credentials: 'include',
      headers: { Accept: 'application/json' },
    });

    if (response.status === 401) {
      return null;
    }

    if (!response.ok) {
      throw new Error(`Could not load user information (${response.status}).`);
    }

    const claims = await response.json();
    const getClaim = (name) => {
      const value = claims[name];
      return typeof value === 'string' && value.length > 0 ? value : undefined;
    };
    const id = getClaim('sub');

    if (!id) {
      throw new Error('The gateway user-info response is missing the subject claim.');
    }

    const email = getClaim('email') ?? '';
    const rawRoles = claims.role;

    return {
      id,
      email,
      name: getClaim('name') ?? email,
      username: getClaim('preferred_username') ?? email.split('@')[0],
      roles: Array.isArray(rawRoles)
        ? rawRoles.filter((role) => typeof role === 'string')
        : typeof rawRoles === 'string' ? [rawRoles] : [],
    };
  },

  getLoginUrl(returnUrl) {
    return `${gatewayBaseUrl}/login?redirectUrl=${encodeURIComponent(returnUrl)}`;
  },

  getLogoutUrl(returnUrl) {
    return `${gatewayBaseUrl}/logout?redirectUrl=${encodeURIComponent(returnUrl)}`;
  },
};
