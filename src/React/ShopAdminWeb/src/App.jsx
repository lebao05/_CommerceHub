import { Routes, Route, Navigate, Outlet, useLocation } from 'react-router-dom';
import Layout from './components/Layout.jsx';
import { useAuth } from './contexts/AuthContext.jsx';
import Dashboard from './pages/Dashboard.jsx';
import Categories from './pages/Categories.jsx';
import Brands from './pages/Brands.jsx';
import Products from './pages/Products.jsx';
import AddProduct from './pages/AddProduct.jsx';
import ProductDetails from './pages/ProductDetails.jsx';
import Orders from './pages/Orders.jsx';
import Users from './pages/Users.jsx';
import UserDetails from './pages/UserDetails.jsx';
import Promotions from './pages/Promotions.jsx';
import Banners from './pages/Banners.jsx';
import Settings from './pages/Settings.jsx';
import AuditLogs from './pages/AuditLogs.jsx';
import Health from './pages/Health.jsx';
import Login from './pages/Login.jsx';
import NotFound from './pages/NotFound.jsx';

function ProtectedLayout() {
  const { user, hasAdminAccess, isLoading, logout } = useAuth();
  const location = useLocation();

  if (isLoading) {
    return <main className="auth-page" aria-live="polite">Checking your sign-in status…</main>;
  }

  if (!user) {
    return <Navigate to="/login" state={{ from: location }} replace />;
  }

  if (!hasAdminAccess) {
    return (
      <main className="auth-page">
        <section className="card auth-card">
          <h1>Access denied</h1>
          <p>Your account does not have permission to access ShopAdmin.</p>
          <button type="button" className="btn secondary" onClick={logout}>Sign out</button>
        </section>
      </main>
    );
  }

  return <Layout><Outlet /></Layout>;
}

export default function App() {
  return (
    <Routes>
      <Route path="/login" element={<Login />} />
      <Route element={<ProtectedLayout />}>
        <Route path="/" element={<Dashboard />} />
        <Route path="/categories" element={<Categories />} />
        <Route path="/brands" element={<Brands />} />
        <Route path="/products" element={<Products />} />
        <Route path="/products/new" element={<AddProduct />} />
        <Route path="/products/:id" element={<ProductDetails />} />
        <Route path="/orders" element={<Orders />} />
        <Route path="/users" element={<Users />} />
        <Route path="/users/:id" element={<UserDetails />} />
        <Route path="/promotions" element={<Promotions />} />
        <Route path="/banners" element={<Banners />} />
        <Route path="/settings" element={<Settings />} />
        <Route path="/audit-logs" element={<AuditLogs />} />
        <Route path="/health" element={<Health />} />
        <Route path="/404" element={<NotFound />} />
        <Route path="*" element={<Navigate to="/404" replace />} />
      </Route>
    </Routes>
  );
}
