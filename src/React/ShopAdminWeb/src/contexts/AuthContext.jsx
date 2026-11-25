import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import { authService } from '../services/auth.service.js';

const AuthContext = createContext(undefined);
const ADMIN_ROLES = new Set(['Admin', 'SalesAdmin', 'SystemAdmin']);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  const refreshUser = useCallback(async () => {
    setIsLoading(true);
    try {
      setUser(await authService.getCurrentUser());
      setError(null);
    } catch (cause) {
      setUser(null);
      setError(cause instanceof Error ? cause.message : 'Unable to load your account.');
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    void refreshUser();
  }, [refreshUser]);

  const login = useCallback((returnUrl = window.location.href) => {
    setError(null);
    window.location.assign(authService.getLoginUrl(returnUrl));
  }, []);

  const logout = useCallback(() => {
    setUser(null);
    window.location.assign(authService.getLogoutUrl(`${window.location.origin}/login`));
  }, []);

  const hasAdminAccess = user?.roles.some((role) => ADMIN_ROLES.has(role)) ?? false;
  const value = useMemo(() => ({
    user,
    isAuthenticated: user !== null,
    hasAdminAccess,
    isLoading,
    error,
    login,
    logout,
    refreshUser,
  }), [error, hasAdminAccess, isLoading, login, logout, refreshUser, user]);

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const value = useContext(AuthContext);
  if (!value) {
    throw new Error('useAuth must be used within AuthProvider.');
  }
  return value;
}
