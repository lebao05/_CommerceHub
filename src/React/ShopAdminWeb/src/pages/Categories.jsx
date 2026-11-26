import { useState } from 'react';
import Badge from '../components/Badge.jsx';
import Modal from '../components/Modal.jsx';
import { useCatalog, slugify } from '../store/catalog.jsx';

// Categories are limited to max depth 2:
// depth 1 = root category, depth 2 = subcategory. No deeper nesting.
const MAX_DEPTH = 2;

function Node({ node, depth, onAdd, onEdit, onDelete, isSaving }) {
  const canAddSub = depth < MAX_DEPTH;
  return (
    <div className="tree-node">
      <div className="row">
        <div>
          <span style={{ fontSize: 11, color: '#64748B', marginRight: 6 }}>L{depth}</span>
          <strong>{node.name}</strong>{' '}
          <code className="mono">{node.slug}</code>{' '}
          <span style={{ color: '#64748B', fontSize: 12 }}>{node.count} products</span>{' '}
          <Badge value={node.active ? 'Active' : 'Inactive'} />
        </div>
        <div style={{ display: 'flex', gap: 6 }}>
          {canAddSub && (
            <button className="btn secondary small" onClick={() => onAdd(node, depth)} disabled={isSaving}>Add sub</button>
          )}
          <button className="btn ghost small" onClick={() => onEdit(node)} disabled={isSaving}>Edit</button>
          <button className="btn ghost small" onClick={() => onDelete(node)} disabled={isSaving}>Delete</button>
        </div>
      </div>
      {node.children?.length > 0 && (
        <div className="tree-children">
          {node.children.map((c) => (
            <Node key={c.id} node={c} depth={depth + 1} onAdd={onAdd} onEdit={onEdit} onDelete={onDelete} isSaving={isSaving} />
          ))}
        </div>
      )}
    </div>
  );
}

export default function Categories() {
  const { categories, addCategory, updateCategory, removeCategory, isLoading, loadError } = useCatalog();
  const [modal, setModal] = useState(null); // {mode:'add-root'|'add-sub'|'edit', parent?, parentDepth?, node?}
  const [form, setForm] = useState({ name: '', description: '', active: true });
  const [error, setError] = useState('');
  const [isSaving, setIsSaving] = useState(false);

  const openAddRoot = () => { setError(''); setForm({ name: '', description: '', active: true }); setModal({ mode: 'add-root' }); };
  const openAddSub = (parent, parentDepth) => {
    if (parentDepth >= MAX_DEPTH) return;
    setError('');
    setForm({ name: '', description: '', active: true });
    setModal({ mode: 'add-sub', parent });
  };
  const openEdit = (node) => {
    setError('');
    setForm({
      name: node.name,
      description: node.description ?? '',
      active: node.active,
    });
    setModal({ mode: 'edit', node });
  };

  const save = async () => {
    if (!form.name.trim()) return;
    setError('');
    setIsSaving(true);
    try {
      if (modal.mode === 'edit') {
        await updateCategory(modal.node.id, form);
      } else {
        await addCategory({
          ...form,
          parentId: modal.mode === 'add-sub' ? modal.parent.id : null,
        });
      }
      setModal(null);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Could not save the category.');
    } finally {
      setIsSaving(false);
    }
  };

  const removeNode = async (target) => {
    if (!window.confirm(`Delete category "${target.name}"?`)) return;
    setError('');
    setIsSaving(true);
    try {
      await removeCategory(target.id);
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'Could not delete the category.');
    } finally {
      setIsSaving(false);
    }
  };

  return (
    <>
      <div className="toolbar">
        <button className="btn primary" onClick={openAddRoot} disabled={isSaving}>Add Category</button>
        <span style={{ fontSize: 13, color: '#64748B' }}>Max depth: 2 levels (category → subcategory). “Add sub” is hidden on level-2 nodes.</span>
      </div>
      {loadError && <div className="card" role="alert" style={{ color: '#991B1B', marginBottom: 12 }}>{loadError}</div>}
      {error && <div className="card" role="alert" style={{ color: '#991B1B', marginBottom: 12 }}>{error}</div>}
      <div className="tree">
        {isLoading && <div className="card">Loading categories…</div>}
        {!isLoading && categories.map((n) => (
          <Node key={n.id} node={n} depth={1} onAdd={openAddSub} onEdit={openEdit} onDelete={removeNode} isSaving={isSaving} />
        ))}
        {!isLoading && !loadError && !categories.length && <div className="card">No categories have been created.</div>}
      </div>
      {modal && (
        <Modal title={modal.mode === 'edit' ? 'Edit Category' : modal.mode === 'add-sub' ? `Add Subcategory to ${modal.parent.name} (level 2 of 2)` : 'Add Category (level 1)'} onClose={() => setModal(null)}>
          <div className="form-grid">
            <label className="field">Name*<input value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} /></label>
            <div style={{ fontSize: 13, color: '#64748B' }}>Generated slug: <code className="mono">{slugify(form.name)}</code></div>
            <label className="field">Description<textarea value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} /></label>
            <label style={{ fontSize: 13 }}><input type="checkbox" checked={form.active} onChange={(e) => setForm({ ...form, active: e.target.checked })} /> Active</label>
            <div className="form-row">
              <button className="btn ghost" onClick={() => setModal(null)} disabled={isSaving}>Cancel</button>
              <button className="btn primary" onClick={save} disabled={isSaving}>{isSaving ? 'Saving…' : 'Save'}</button>
            </div>
          </div>
        </Modal>
      )}
    </>
  );
}
