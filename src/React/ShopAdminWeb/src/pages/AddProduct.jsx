import { lazy, Suspense, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useCatalog, slugify } from '../store/catalog.jsx';
const RichTextEditor = lazy(() => import('../components/RichTextEditor.jsx'));

export default function AddProduct() {
  const { brands, flatCategories, slugExists, addProduct, isLoading, loadError } = useCatalog();
  const navigate = useNavigate();
  const [name, setName] = useState('');
  const [slug, setSlug] = useState('');
  const [slugTouched, setSlugTouched] = useState(false);
  const [categoryIds, setCategoryIds] = useState([]);
  const [brandId, setBrandId] = useState('');
  const [description, setDescription] = useState('');
  const [error, setError] = useState('');
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    setCategoryIds((current) => (
      current.length || !flatCategories.length ? current : [flatCategories[0].id]
    ));
  }, [flatCategories]);

  const onName = (v) => {
    setName(v);
    if (!slugTouched) setSlug(slugify(v));
  };

  const submit = async () => {
    setError('');
    setIsSaving(true);
    try {
      const created = await addProduct({ name, slug: slug.trim(), categoryIds, brandId, description });
      navigate(`/products/${created.id}`, { replace: false });
    } catch (e) {
      setError(e.message);
    } finally {
      setIsSaving(false);
    }
  };

  const duplicateSlug = slug.trim() !== '' && slugExists(slug.trim());

  return (
    <>
      <div className="toolbar">
        <button className="btn ghost" onClick={() => navigate('/products')}>← Back to Products</button>
      </div>
      {loadError && <div className="card" role="alert" style={{ color: '#991B1B', marginBottom: 12 }}>{loadError}</div>}
      {error && <div className="card" style={{ borderColor: '#EF4444', color: '#991B1B', marginBottom: 12 }}>{error}</div>}
      <div className="card">
        <h3>Basic information</h3>
        <div className="form-grid">
          <label className="field">Product name*<input value={name} onChange={(e) => onName(e.target.value)} placeholder="Aurora Wireless Headphones" /></label>
          <label className="field">Slug*<input value={slug} onChange={(e) => { setSlug(e.target.value); setSlugTouched(true); }} placeholder="aurora-wireless-headphones" />
            <span style={{ fontSize: 12, color: duplicateSlug ? '#991B1B' : '#64748B' }}>
              {duplicateSlug ? 'This slug already exists.' : 'URL-friendly identifier, must be unique.'}
            </span>
          </label>
          <div className="field" role="group" aria-labelledby="product-categories-label">
            <span id="product-categories-label">Categories*</span>
            <div style={{ display: 'flex', flexDirection: 'column', gap: 6, marginTop: 6 }}>
              {flatCategories.map((category) => (
                <label key={category.id} style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                  <input
                    type="checkbox"
                    checked={categoryIds.includes(category.id)}
                    onChange={(event) => setCategoryIds((current) => (
                      event.target.checked
                        ? [...current, category.id]
                        : current.filter((id) => id !== category.id)
                    ))}
                    style={{ width: 'auto' }}
                  />
                  {category.label}
                </label>
              ))}
            </div>
            <span style={{ fontSize: 12, color: '#64748B' }}>Select one or more categories.</span>
          </div>
          <label className="field">
            Brand
            <select value={brandId} onChange={(event) => setBrandId(event.target.value)}>
              <option value="">No brand</option>
              {brands.map((brand) => <option key={brand.id} value={brand.id}>{brand.name}</option>)}
            </select>
          </label>
          <Suspense fallback={<div className="field-hint">Loading rich-text editor…</div>}>
            <RichTextEditor value={description} onChange={setDescription} disabled={isSaving} />
          </Suspense>
          <div style={{ fontSize: 13, color: '#64748B' }}>
            Products are created in <strong>Draft</strong> status.
          </div>
        </div>
        <div className="form-row">
          <button className="btn ghost" onClick={() => navigate('/products')}>Cancel</button>
          <button className="btn primary" onClick={submit} disabled={isSaving || isLoading || !categoryIds.length}>
            {isSaving ? 'Creating…' : 'Create Product'}
          </button>
        </div>
      </div>
    </>
  );
}
