import { useEffect } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext.jsx';

function getReturnPath(from) {
  if (!from?.pathname?.startsWith('/')) {
    return '/';
  }

  return `${from.pathname}${from.search ?? ''}${from.hash ?? ''}`;
}

export default function Login() {
  const { user, hasAdminAccess, isLoading, error, login, logout, refreshUser } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();
  const returnPath = getReturnPath(location.state?.from);

  useEffect(() => {
    if (user && hasAdminAccess) {
      navigate(returnPath, { replace: true });
    }
  }, [hasAdminAccess, navigate, returnPath, user]);

  return (
    <main className="auth-page">
      <section className="card auth-card">
        <h1>ShopAdmin</h1>
        <p>Sign in with your CommerceHub administrator account.</p>

        {error && <div className="auth-error" role="alert">{error}</div>}

        {user && !hasAdminAccess ? (
          <>
            <div className="auth-error" role="alert">
              This account does not have permission to access ShopAdmin.
            </div>
            <button type="button" className="btn secondary" onClick={logout}>Sign out</button>
          </>
        ) : (
          <>
            <button
              type="button"
              className="btn primary"
              disabled={isLoading}
              onClick={() => login(`${window.location.origin}${returnPath}`)}
            >
              {isLoading ? 'Checking sign-in status…' : 'Sign in'}
            </button>
            {error && (
              <button type="button" className="btn secondary" onClick={() => void refreshUser()}>
                Try again
              </button>
            )}
          </>
        )}
      </section>
    </main>
  );
}
