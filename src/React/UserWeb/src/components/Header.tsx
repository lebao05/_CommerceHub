import { useEffect, useRef, useState, type FormEvent } from 'react';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { Menu, Search, ShoppingBag, UserRound, X } from 'lucide-react';
import { useAuthContext } from '../contexts/AuthContext';
import { request } from '../services/commerce';
import './Header.css';

type Category = { id: string; parentId: string | null; name: string; isActive: boolean };
type CategoryGroup = Category & { children: Category[] };
const categoryLink = (id: string) => '/products?category=' + encodeURIComponent(id);

export default function Header() {
  const auth = useAuthContext();
  const location = useLocation();
  const navigate = useNavigate();
  const header = useRef<HTMLElement>(null);
  const [categories, setCategories] = useState<Category[]>([]);
  const [categoryError, setCategoryError] = useState(false);
  const [open, setOpen] = useState(false);
  const [highlight, setHighlight] = useState('');
  const [mobileOpen, setMobileOpen] = useState(false);
  const [expanded, setExpanded] = useState('');
  const [search, setSearch] = useState('');
  const [accountOpen, setAccountOpen] = useState(false);

  useEffect(() => {
    let active = true;
    request<Category[]>('/categories').then(data => {
      if (active) { setCategories(data.filter(c => c.isActive)); setCategoryError(false); }
    }).catch(() => { if (active) setCategoryError(true); });
    return () => { active = false; };
  }, []);

  const groups: CategoryGroup[] = categories.filter(c => !c.parentId)
    .sort((a, b) => a.name.localeCompare(b.name))
    .map(parent => ({ ...parent, children: categories.filter(c => c.parentId === parent.id)
      .sort((a, b) => a.name.localeCompare(b.name)) }));

  const close = () => { setOpen(false); setMobileOpen(false); setExpanded(''); setHighlight(''); setAccountOpen(false); };
  useEffect(() => {
    setOpen(false); setMobileOpen(false); setExpanded(''); setHighlight('');
    setSearch(new URLSearchParams(location.search).get('search') || '');
  }, [location.pathname, location.search]);
  useEffect(() => {
    if (!open && !mobileOpen && !accountOpen) return;
    const onPointer = (event: PointerEvent) => {
      if (!header.current?.contains(event.target as Node)) close();
    };
    const onKey = (event: KeyboardEvent) => {
      if (event.key === 'Escape') {
        setAccountOpen(false);
        close();
        header.current?.querySelector<HTMLButtonElement>('[data-menu-trigger]')?.focus();
      }
    };
    document.addEventListener('pointerdown', onPointer);
    document.addEventListener('keydown', onKey);
    return () => {
      document.removeEventListener('pointerdown', onPointer);
      document.removeEventListener('keydown', onKey);
    };
  }, [open, mobileOpen, accountOpen]);

  const submitSearch = (event: FormEvent) => {
    event.preventDefault();
    const term = search.trim();
    navigate(term ? '/products?search=' + encodeURIComponent(term) : '/products');
    close();
  };
  const searchForm = <form className="ch-header-search" role="search" onSubmit={submitSearch}>
    <button type="submit" aria-label="Search products"><Search size={18}/></button>
    <input aria-label="Search products" placeholder="Search" value={search}
      onChange={e => setSearch(e.target.value)} />
  </form>;

  return <header className="ch-site-header" ref={header}
    onMouseLeave={() => { if (!header.current?.querySelector('.ch-mega-panel:focus-within')) setOpen(false); }}
    onBlur={e => { if (!e.currentTarget.contains(e.relatedTarget as Node | null)) close(); }}>
    <div className="ch-header-main">
      <Link to="/" className="ch-header-logo" onClick={close} aria-label="CommerceHub home">COMMERCE<br/>HUB.</Link>
      <nav className="ch-desktop-nav" aria-label="Shop categories">
        <Link to="/products" onClick={close} onMouseEnter={() => setOpen(false)}>Shop all</Link>
        {groups.map(group => <button key={group.id} type="button" data-menu-trigger
          aria-expanded={open} aria-controls="category-mega-menu"
          className={open && highlight === group.id ? 'is-active' : ''}
          onMouseEnter={() => { setHighlight(group.id); setOpen(true); }}
          onClick={() => { setHighlight(group.id); setOpen(true); }}>
          {group.name}
        </button>)}
        {categoryError && <span className="ch-nav-note">Categories unavailable</span>}
      </nav>
      <div className="ch-header-actions">
        <Link className="ch-stories-link" to="/news" onClick={close}>Stories</Link>
        {searchForm}
        {auth.user ? <div className="ch-account-menu"
          onMouseEnter={()=>setAccountOpen(true)}
          onMouseLeave={()=>setAccountOpen(false)}>
          <button type="button" className="ch-header-icon ch-account-trigger" aria-label="Account menu"
            aria-expanded={accountOpen} aria-haspopup="true" onFocus={()=>setAccountOpen(true)}
            onClick={()=>setAccountOpen(!accountOpen)}><UserRound size={21}/></button>
          {accountOpen&&<div className="ch-account-dropdown">
            <Link to="/my-orders" onClick={close}>My purchases</Link>
            <Link to="/my-account" onClick={close}>My Account</Link>
            <button onClick={auth.logout}>Sign Out</button>
          </div>}
        </div> : <div className="ch-auth-buttons">
          <button className="ch-sign-in" onClick={auth.login}>Sign in</button>
          <Link className="ch-sign-up" to="/register" onClick={close}>Sign up</Link>
        </div>}
        <Link className="ch-header-icon ch-cart-icon" to="/cart" aria-label="Cart" onClick={close}><ShoppingBag size={22}/><span>Cart</span></Link>
        <button type="button" className="ch-mobile-toggle ch-header-icon" data-menu-trigger
          aria-label={mobileOpen ? 'Close navigation' : 'Open navigation'} aria-expanded={mobileOpen}
          aria-controls="mobile-shop-menu" onClick={() => { setMobileOpen(!mobileOpen); setOpen(false); }}>
          {mobileOpen ? <X size={24}/> : <Menu size={24}/>}
        </button>
      </div>
    </div>
    {open && groups.length > 0 && <div className="ch-mega-wrap">
      <nav className="ch-mega-panel" id="category-mega-menu" aria-label="Category links">
        {groups.filter(group => group.id === highlight).map(group => <section className="ch-mega-content" key={group.id}>
          <Link className="ch-mega-heading" to={categoryLink(group.id)} onClick={close}>Shop all {group.name}</Link>
          {group.children.length > 0
            ? <div className="ch-mega-grid">{group.children.map(child =>
              <Link className="ch-mega-child" key={child.id} to={categoryLink(child.id)} onClick={close}>{child.name}</Link>)}</div>
            : <p className="ch-mega-empty">More {group.name} coming soon.</p>}
        </section>)}
      </nav>
    </div>}
    {mobileOpen && <nav className="ch-mobile-panel" id="mobile-shop-menu" aria-label="Mobile shop navigation">
      {searchForm}
      <Link to="/products" onClick={close}>Shop all</Link>
      {groups.map(group => <div className="ch-mobile-group" key={group.id}>
        <button type="button" aria-expanded={expanded === group.id}
          onClick={() => setExpanded(expanded === group.id ? '' : group.id)}>
          {group.name}<span aria-hidden="true">{expanded === group.id ? '−' : '+'}</span>
        </button>
        {expanded === group.id && <div className="ch-mobile-children">
          <Link to={categoryLink(group.id)} onClick={close}>Shop all {group.name}</Link>
          {group.children.map(child => <Link key={child.id} to={categoryLink(child.id)} onClick={close}>{child.name}</Link>)}
        </div>}
      </div>)}
      {categoryError && <p>Categories unavailable.</p>}
      <Link to="/news" onClick={close}>Stories</Link>
      {auth.user ? <><Link to="/my-orders" onClick={close}>My purchases</Link>
        <Link to="/my-account" onClick={close}>My Account</Link>
        <button className="ch-mobile-sign-out" onClick={auth.logout}>Sign Out</button></> : <div className="ch-mobile-auth">
          <button className="ch-sign-in" onClick={auth.login}>Sign in</button>
          <Link className="ch-sign-up" to="/register" onClick={close}>Sign up</Link>
        </div>}
    </nav>}
  </header>;
}
