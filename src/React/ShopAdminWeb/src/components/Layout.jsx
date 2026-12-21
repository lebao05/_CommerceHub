import { NavLink, useLocation } from 'react-router-dom';
import { useAuth } from '../contexts/AuthContext.jsx';

const links = [
  { section: 'Overview' },
  { to: '/', label: 'Dashboard' },
  { section: 'Catalog' },
  { to: '/products', label: 'Products' },
  { to: '/categories', label: 'Categories' },
  { to: '/brands', label: 'Brands' },
  { section: 'Sales' },
  { to: '/orders', label: 'Orders' },
  { to: '/promotions', label: 'Promotions' },
  { to: '/banners', label: 'Banners' },
];

const icons = {
  Dashboard: <><rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="5" rx="1"/><rect x="14" y="12" width="7" height="9" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/></>,
  Products: <><path d="m12 3 9 5-9 5-9-5 9-5Z"/><path d="m3 12 9 5 9-5M3 16l9 5 9-5"/></>,
  Categories: <><rect x="3" y="4" width="8" height="7" rx="1"/><rect x="13" y="4" width="8" height="7" rx="1"/><rect x="3" y="13" width="8" height="7" rx="1"/><rect x="13" y="13" width="8" height="7" rx="1"/></>,
  Brands: <><path d="M20 13 13 20 3 10V4h6l11 9Z"/><circle cx="7.5" cy="7.5" r="1"/></>,
  Orders: <><path d="M8 4h8M8 2h8v4H8z"/><rect x="5" y="4" width="14" height="18" rx="2"/><path d="M9 11h6M9 15h6"/></>,
  Promotions: <><path d="M4 7h16v10H4z"/><path d="m8 15 8-6M8 10h.01M16 14h.01"/></>,
  Banners: <><rect x="3" y="4" width="18" height="16" rx="2"/><circle cx="8.5" cy="9" r="1.5"/><path d="m21 15-5-5L6 19"/></>,
};

const titles = {
  '/': 'Admin Dashboard',
  '/products': 'All Products',
  '/products/new': 'Create Product',
  '/categories': 'Category Management',
  '/brands': 'Brand Management',
  '/orders': 'Orders Management',
  '/users': 'Users Management',
  '/promotions': 'Promotions Management',
  '/banners': 'Banners Management',
  '/settings': 'System Settings',
  '/audit-logs': 'Audit Logs',
  '/health': 'Health Monitor',
};

export default function Layout({ children }) {
  const { pathname } = useLocation();
  const { user, logout } = useAuth();
  const title = titles[pathname]
    ?? (pathname.startsWith('/products/') ? 'Product Details'
      : pathname.startsWith('/users/') ? 'User Details' : 'ShopAdmin');
  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-mark">CH</div>
          <div><h1>CommerceHub</h1><p>STORE ADMIN</p></div>
        </div>
        <nav className="nav">
          {links.map((l, i) =>
            l.section ? (
              <div key={i} className="nav-section">{l.section}</div>
            ) : (
              <NavLink key={l.to} to={l.to} end={l.to === '/'} className={({ isActive }) => (isActive ? 'active' : '')}>
                <svg className="nav-icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">{icons[l.label]}</svg>
                <span>{l.label}</span>
              </NavLink>
            )
          )}
          <div className="sidebar-note"><span className="sidebar-note-dot"/> Storefront workspace</div>
        </nav>
      </aside>
      <div className="main">
        <header className="topbar">
          <div className="topbar-copy"><span className="topbar-eyebrow">COMMERCEHUB / ADMIN</span><h2>{title}</h2></div>
          <div className="account">
            <div className="account-avatar" aria-hidden="true">{(user?.name || user?.email || 'A').slice(0,1).toUpperCase()}</div>
            <div className="account-identity"><span className="user">{user?.name || user?.email}</span><span className="account-role">Administrator</span></div>
            <button type="button" className="btn secondary small" onClick={logout}>Sign out</button>
          </div>
        </header>
        <div className="content">{children}</div>
      </div>
    </div>
  );
}
