import { Link } from 'react-router-dom';
import { useAuthContext } from '../contexts/AuthContext';
import '../commerce.css';
export default function Header() {
  const auth = useAuthContext();
  return <header><div className="ch-top">Discover your next everyday essential.</div><div className="ch-nav">
    <Link to="/" style={{fontWeight:900,fontSize:24,letterSpacing:'-.06em'}}>COMMERCE<br/>HUB.</Link>
    <nav><Link to="/products">Shop the collection</Link><Link to="/news">Stories</Link></nav>
    <nav><Link to="/cart">Bag</Link>{auth.user ? <><Link to="/my-account">Account</Link><Link to="/my-orders">Orders</Link><button onClick={auth.logout}>Sign out</button></> : <button onClick={auth.login}>Sign in</button>}</nav>
  </div></header>;
}
