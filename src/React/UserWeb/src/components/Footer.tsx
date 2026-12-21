import { Link } from 'react-router-dom';
export default function Footer() {
  return <footer className="ch-footer"><strong>COMMERCEHUB.</strong><nav><Link to="/products">Explore the collection</Link> · <Link to="/cart">Cart</Link> · <Link to="/my-account">Your account</Link></nav></footer>;
}
