import { useState } from 'react';
import { useCatalog } from '../store/catalog.jsx';

export default function Brands() {
  const { brands, addBrand, isLoading, loadError } = useCatalog();
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [error, setError] = useState('');
  const [isSaving, setIsSaving] = useState(false);

  const submit = async (event) => {
    event.preventDefault();
    setError('');
    setIsSaving(true);
    try {
      await addBrand({ name, description });
      setName('');
      setDescription('');
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Could not create the brand.');
    } finally {
      setIsSaving(false);
    }
  };

  return (
    <div className="grid two">
      <form className="card" onSubmit={submit}>
        <h3>Create Brand</h3>
        {loadError && <p role="alert" style={{ color: '#991B1B' }}>{loadError}</p>}
        {error && <p role="alert" style={{ color: '#991B1B' }}>{error}</p>}
        <div className="form-grid">
          <label className="field">
            Brand name*
            <input
              value={name}
              onChange={(event) => setName(event.target.value)}
              maxLength={120}
              required
            />
          </label>
          <label className="field">
            Description
            <textarea
              value={description}
              onChange={(event) => setDescription(event.target.value)}
              maxLength={500}
            />
          </label>
          <button className="btn primary" type="submit" disabled={isSaving || isLoading}>
            {isSaving ? 'Creating…' : 'Create Brand'}
          </button>
        </div>
      </form>

      <section className="card">
        <h3>Brands ({brands.length})</h3>
        {isLoading && <p role="status">Loading brands…</p>}
        {!isLoading && !brands.length && !loadError && <p>No brands have been created.</p>}
        {!isLoading && brands.map((brand) => (
          <article key={brand.id} style={{ padding: '12px 0', borderBottom: '1px solid #E2E8F0' }}>
            <strong>{brand.name}</strong>
            {brand.description && <p style={{ margin: '4px 0 0', color: '#64748B' }}>{brand.description}</p>}
          </article>
        ))}
      </section>
    </div>
  );
}
