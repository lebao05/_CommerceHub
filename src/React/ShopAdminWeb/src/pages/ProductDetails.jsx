import { lazy, Suspense, useEffect, useState } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import { useCatalog } from '../store/catalog.jsx';
import Badge from '../components/Badge.jsx';
import ProductOperations from '../components/ProductOperations.jsx';
const RichTextEditor = lazy(() => import('../components/RichTextEditor.jsx'));

export default function ProductDetails() {
  const { id } = useParams();
  const navigate = useNavigate();
  const {
    getProduct,
    loadProductById,
    categoryName,
    brandName,
    brands,
    flatCategories,
    updateProduct,
    addOption,
    updateOption,
    removeOption,
    addOptionValue,
    updateOptionValue,
    removeOptionValue,
    isLoading,
    loadError,
  } = useCatalog();
  const product = getProduct(id);
  const [detailLoading, setDetailLoading] = useState(true);
  const [form, setForm] = useState({ name: '', slug: '', categoryIds: [], brandId: '', description: '' });
  const [optionName, setOptionName] = useState('');
  const [firstValue, setFirstValue] = useState('');
  const [firstPrice, setFirstPrice] = useState('');
  const [optionDrafts, setOptionDrafts] = useState({});
  const [valueInputs, setValueInputs] = useState({});
  const [valueDrafts, setValueDrafts] = useState({});
  const [error, setError] = useState('');
  const [isSaving, setIsSaving] = useState(false);

  useEffect(() => {
    if (isLoading) return;
    if (product) {
      setDetailLoading(false);
      return;
    }

    let active = true;
    setDetailLoading(true);
    loadProductById(id)
      .catch((cause) => {
        if (active) {
          setError(cause instanceof Error ? cause.message : 'Could not load product.');
        }
      })
      .finally(() => {
        if (active) setDetailLoading(false);
      });

    return () => { active = false; };
  }, [id, isLoading, loadProductById, product]);

  useEffect(() => {
    if (!product) return;
    setForm({
      name: product.name,
      slug: product.slug,
      categoryIds: product.categoryIds?.length
        ? product.categoryIds
        : product.categoryId
          ? [product.categoryId]
          : [],
      brandId: product.brandId ?? '',
      description: product.description ?? '',
    });
  }, [product?.id, product?.name, product?.slug, product?.categoryId, product?.categoryIds, product?.brandId, product?.description]);

  const runMutation = async (action) => {
    setError('');
    setIsSaving(true);
    try {
      await action();
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'The catalog update failed.');
    } finally {
      setIsSaving(false);
    }
  };

  const saveProduct = () => runMutation(async () => {
    await updateProduct(product.id, {
      name: form.name.trim(),
      slug: form.slug.trim(),
      categoryId: form.categoryIds[0] ?? null,
      categoryIds: form.categoryIds,
      brandId: form.brandId || null,
      clearBrand: !form.brandId,
      description: form.description.trim() || null,
    });
  });

  const createOption = () => runMutation(async () => {
    if (product.status !== 'Draft' && (!firstValue.trim() || firstPrice === ''))
      throw new Error('Provide an initial value and price for the new option.');
    await addOption(product.id, optionName, firstValue.trim()
      ? [{value:firstValue.trim(),price:Number(firstPrice)}] : undefined, firstValue.trim() || undefined);
    setOptionName('');
    setFirstValue('');setFirstPrice('');
  });

  const saveOption = (option) => runMutation(() =>
    updateOption(product.id, option.id, optionDrafts[option.id] ?? option.name));

  const deleteOption = (option) => {
    if (!window.confirm(`Remove option "${option.name}" and its values?`)) return;
    return runMutation(() => removeOption(product.id, option.id));
  };

  const createValue = (optionId) => runMutation(async () => {
    const draft = valueInputs[optionId] ?? { value: '', price: '' };
    if (!draft.value.trim() || draft.price === '' || !Number.isFinite(Number(draft.price)) || Number(draft.price) < 0) {
      throw new Error('Enter an option value and a price of zero or greater.');
    }
    await addOptionValue(product.id, optionId, draft.value, Number(draft.price));
    setValueInputs((state) => ({ ...state, [optionId]: { value: '', price: '' } }));
  });

  const saveValue = (option, value) => runMutation(() => {
    const draft = valueDrafts[value.id] ?? { value: value.value, price: value.price == null ? '' : String(value.price) };
    if (!draft.value.trim() || draft.price === '' || !Number.isFinite(Number(draft.price)) || Number(draft.price) < 0) {
      throw new Error('Enter an option value and a price of zero or greater.');
    }
    return updateOptionValue(product.id, option.id, value.id, draft.value, Number(draft.price));
  });

  const deleteValue = (option, value) => runMutation(() =>
    removeOptionValue(product.id, option.id, value.id));
  const productCategoryNames = (product.categoryIds?.length
    ? product.categoryIds
    : product.categoryId
      ? [product.categoryId]
      : [])
    .map(categoryName)
    .join(', ');

  if (isLoading || detailLoading) {
    return <div className="card" role="status">Loading product…</div>;
  }

  if (!product) {
    return (
      <div className="card" style={{ textAlign: 'center', padding: 48 }}>
        <h2 style={{ margin: 0 }}>{loadError || error ? 'Could not load product' : 'Product not found'}</h2>
        <p role={loadError || error ? 'alert' : undefined} style={{ color: '#64748B' }}>
          {error || loadError || 'It may have been removed.'}
        </p>
        <button className="btn primary" onClick={() => navigate('/products')}>Back to Products</button>
      </div>
    );
  }

  return (
    <>
      <div className="toolbar">
        <button className="btn ghost" onClick={() => navigate('/products')}>← Back to Products</button>
        <span style={{ flex: 1 }} />
        <button className="btn primary" onClick={() => navigate('/products/new')}>+ New Product</button>
      </div>
      {loadError && <div className="card" role="alert" style={{ color: '#991B1B', marginBottom: 12 }}>{loadError}</div>}
      {error && <div className="card" role="alert" style={{ borderColor: '#EF4444', color: '#991B1B', marginBottom: 12 }}>{error}</div>}
      <div className="card" style={{ marginBottom: 16 }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 8 }}>
          <h3 style={{ margin: 0 }}>{product.name}</h3>
          <Badge value={product.status} />
        </div>
        <div style={{ fontSize: 13, color: '#64748B', marginTop: 4 }}>
          <code className="mono">{product.slug}</code> · {productCategoryNames}
          {product.brandId && ` · ${brandName(product.brandId)}`}
          {product.featured ? ' · ★ Featured' : ''}
        </div>
        <p style={{ marginBottom: 0 }}>{product.description || 'No description.'}</p>
      </div>
      <ProductOperations product={product} refresh={()=>loadProductById(product.id)}/>
      <div className="card" style={{ marginBottom: 16 }}>
        <h3>Product information</h3>
        <div className="form-grid">
          <label className="field">Product name*<input value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} /></label>
          <label className="field">Slug*<input value={form.slug} onChange={(event) => setForm({ ...form, slug: event.target.value })} /></label>
          <div className="field" role="group" aria-label="Product categories">
            <span>Categories*</span>
            <div style={{ display: 'flex', flexDirection: 'column', gap: 6, marginTop: 6 }}>
              {flatCategories.map((category) => (
                <label key={category.id} style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
                  <input
                    type="checkbox"
                    checked={form.categoryIds.includes(category.id)}
                    onChange={(event) => setForm((current) => ({
                      ...current,
                      categoryIds: event.target.checked
                        ? [...current.categoryIds, category.id]
                        : current.categoryIds.filter((id) => id !== category.id),
                    }))}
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
            <select
              value={form.brandId}
              onChange={(event) => setForm({ ...form, brandId: event.target.value })}
            >
              <option value="">No brand</option>
              {brands.map((brand) => <option key={brand.id} value={brand.id}>{brand.name}</option>)}
            </select>
          </label>
          <Suspense fallback={<div className="field-hint">Loading rich-text editor…</div>}>
            <RichTextEditor
              value={form.description}
              onChange={(description) => setForm((current) => ({ ...current, description }))}
              disabled={isSaving}
            />
          </Suspense>
        </div>
        <button className="btn primary" onClick={saveProduct} disabled={isSaving || isLoading || !form.categoryIds.length}>
          {isSaving ? 'Saving…' : 'Save Product'}
        </button>
      </div>
      <div className="card" style={{ marginBottom: 16 }}>

        <h3>Create Product Option</h3>
        <p style={{ fontSize: 13, color: '#64748B', marginTop: 0 }}>
          Add up to three options. Values are managed separately for each option.
        </p>
        <div style={{ display: 'flex', gap: 8 }}>
          <input
            style={{ flex: 1 }}
            placeholder="Option name — e.g. Color, Size"
            value={optionName}
            onChange={(event) => setOptionName(event.target.value)}
            disabled={product.options.length >= 3 || isSaving}
          />
          <input placeholder="Initial value" value={firstValue} onChange={e=>setFirstValue(e.target.value)}/>
          <input type="number" min="0" placeholder="Value price" value={firstPrice} onChange={e=>setFirstPrice(e.target.value)}/>
          <button className="btn primary" onClick={createOption} disabled={product.options.length >= 3 || isSaving}>
            Add Option
          </button>
        </div>
        <div style={{ fontSize: 12, color: '#64748B', marginTop: 6 }}>{product.options.length} of 3 options</div>
      </div>
      <h3 style={{ margin: '8px 0 12px' }}>Options ({product.options.length})</h3>
      <div className="grid">
        {product.options.map((option) => (
          <div key={option.id} className="card">
            <div style={{ display: 'flex', gap: 8, alignItems: 'center' }}>
              <input
                style={{ flex: 1 }}
                aria-label={`Option name for ${option.name}`}
                value={optionDrafts[option.id] ?? option.name}
                onChange={(event) => setOptionDrafts((state) => ({ ...state, [option.id]: event.target.value }))}
                disabled={isSaving}
              />
              <button className="btn secondary small" onClick={() => saveOption(option)} disabled={isSaving}>Save name</button>
              <button className="btn ghost small" onClick={() => deleteOption(option)} disabled={isSaving}>Remove</button>
            </div>
            <div style={{ display: 'flex', flexDirection: 'column', gap: 8, margin: '10px 0' }}>
              {option.values.map((value) => (
                <div key={value.id} style={{ display: 'flex', gap: 8 }}>
                  <input
                    style={{ flex: 1 }}
                    aria-label={`Value for ${option.name}`}
                    value={(valueDrafts[value.id] ?? { value: value.value }).value}
                    onChange={(event) => setValueDrafts((state) => ({ ...state, [value.id]: {
                      ...(state[value.id] ?? { value: value.value, price: value.price == null ? '' : String(value.price) }),
                      value: event.target.value,
                    } }))}
                    disabled={isSaving}
                  />
                  <input
                    style={{ width: 150 }}
                    type="number"
                    min="0"
                    step="0.01"
                    aria-label={`Price for ${value.value}`}
                    placeholder="Price (VND)"
                    value={(valueDrafts[value.id] ?? { price: value.price == null ? '' : String(value.price) }).price}
                    onChange={(event) => setValueDrafts((state) => ({ ...state, [value.id]: {
                      ...(state[value.id] ?? { value: value.value, price: value.price == null ? '' : String(value.price) }),
                      price: event.target.value,
                    } }))}
                    disabled={isSaving}
                  />
                  <button className="btn secondary small" onClick={() => saveValue(option, value)} disabled={isSaving}>Save</button>
                  <button className="btn ghost small" onClick={() => deleteValue(option, value)} disabled={isSaving}>Remove</button>
                </div>
              ))}
              {!option.values.length && <span style={{ fontSize: 13, color: '#64748B' }}>No values yet.</span>}
            </div>
            <div style={{ display: 'flex', gap: 8 }}>
              <input
                style={{ flex: 1 }}
                placeholder={`New value for ${option.name}`}
                value={(valueInputs[option.id] ?? { value: '', price: '' }).value}
                onChange={(event) => setValueInputs((state) => ({ ...state, [option.id]: {
                  ...(state[option.id] ?? { value: '', price: '' }),
                  value: event.target.value,
                } }))}
                onKeyDown={(event) => { if (event.key === 'Enter') createValue(option.id); }}
                disabled={isSaving}
              />
              <input
                style={{ width: 150 }}
                type="number"
                min="0"
                step="0.01"
                placeholder="Price (VND)"
                aria-label={`Price for new ${option.name} value`}
                value={(valueInputs[option.id] ?? { value: '', price: '' }).price}
                onChange={(event) => setValueInputs((state) => ({ ...state, [option.id]: {
                  ...(state[option.id] ?? { value: '', price: '' }),
                  price: event.target.value,
                } }))}
                disabled={isSaving}
              />
              <button className="btn secondary small" onClick={() => createValue(option.id)} disabled={isSaving}>Add Value</button>
            </div>
          </div>
        ))}
        {!product.options.length && <div className="card">No options yet. Create the first option above.</div>}
      </div>
    </>
  );
}
