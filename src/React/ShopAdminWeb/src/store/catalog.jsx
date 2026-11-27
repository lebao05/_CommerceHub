import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react';
import { useAuth } from '../contexts/AuthContext.jsx';
import { catalogService } from '../services/catalog.service.js';

const CatalogContext = createContext(null);

export function slugify(name) {
  return name.toLowerCase().trim().replace(/[^a-z0-9]+/g, '-').replace(/(^-|-$)/g, '');
}

function normalizeProduct(product) {
  const categoryIds = Array.isArray(product.categoryIds) && product.categoryIds.length
    ? product.categoryIds
    : product.categoryId
      ? [product.categoryId]
      : [];

  return {
    ...product,
    brandId: product.brandId ?? null,
    categoryId: product.categoryId ?? categoryIds[0] ?? null,
    categoryIds,
    featured: product.isFeatured,
    options: product.options ?? [],
  };
}

function buildCategoryTree(records, products) {
  const nodes = records.map((category) => ({
    ...category,
    slug: slugify(category.name),
    count: products.filter((product) => product.categoryIds.includes(category.id)).length,
    active: category.isActive,
    children: [],
  }));
  const byId = new Map(nodes.map((node) => [node.id, node]));
  const roots = [];

  for (const node of nodes) {
    const parent = node.parentId ? byId.get(node.parentId) : null;
    if (parent) parent.children.push(node);
    else roots.push(node);
  }

  return roots;
}

function flattenCategories(nodes, prefix = '') {
  const result = [];
  for (const node of nodes) {
    const label = prefix ? `${prefix} / ${node.name}` : node.name;
    result.push({ id: node.id, label, slug: node.slug });
    result.push(...flattenCategories(node.children, label));
  }
  return result;
}

export function CatalogProvider({ children }) {
  const {
    isAuthenticated,
    hasAdminAccess,
    isLoading: isAuthLoading,
  } = useAuth();
  const [products, setProducts] = useState([]);
  const [brands, setBrands] = useState([]);
  const [categoryRecords, setCategoryRecords] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [loadError, setLoadError] = useState('');

  const refreshCatalog = useCallback(async (showLoading = true) => {
    if (showLoading) setIsLoading(true);
    try {
      const [productRecords, categories, brandRecords] = await Promise.all([
        catalogService.getProducts(),
        catalogService.getCategories(),
        catalogService.getBrands(),
      ]);
      setProducts(productRecords.map(normalizeProduct));
      setCategoryRecords(categories);
      setBrands(brandRecords);
      setLoadError('');
    } catch (error) {
      const message = error instanceof Error ? error.message : 'Could not load catalog data.';
      setLoadError(message);
      throw error;
    } finally {
      if (showLoading) setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    if (isAuthLoading) return;
    if (!isAuthenticated || !hasAdminAccess) {
      setIsLoading(false);
      return;
    }
    refreshCatalog().catch(() => {});
  }, [hasAdminAccess, isAuthLoading, isAuthenticated, refreshCatalog]);

  const categories = useMemo(
    () => buildCategoryTree(categoryRecords, products),
    [categoryRecords, products],
  );
  const flatCategories = useMemo(() => flattenCategories(categories), [categories]);
  const categoryName = useCallback(
    (id) => flatCategories.find((category) => category.id === id)?.label ?? id,
    [flatCategories],
  );
  const brandName = useCallback(
    (id) => brands.find((brand) => brand.id === id)?.name ?? '',
    [brands],
  );
  const slugExists = useCallback(
    (slug, ignoreId) => products.some((product) => product.slug === slug && product.id !== ignoreId),
    [products],
  );
  const getProduct = useCallback(
    (id) => products.find((product) => product.id === id),
    [products],
  );
  const loadProductById = useCallback(async (id) => {
    const product = normalizeProduct(await catalogService.getProduct(id));
    setProducts((current) => [
      product,
      ...current.filter((item) => item.id !== product.id),
    ]);
    return product;
  }, []);

  const addProductWithOptions = async ({ name, slug, categoryId, categoryIds, brandId, description, options }) => {
    const cleanName = name.trim();
    const cleanSlug = (slug || '').trim() || slugify(cleanName);
    const selectedCategoryIds = [...new Set(categoryIds?.length ? categoryIds : categoryId ? [categoryId] : [])];
    if (categoryId && !selectedCategoryIds.includes(categoryId)) {
      selectedCategoryIds.unshift(categoryId);
    }

    if (!cleanName) throw new Error('Product name is required.');
    if (!cleanSlug) throw new Error('Product slug is required.');
    if (slugExists(cleanSlug)) throw new Error('A product with the same slug already exists.');
    if (!selectedCategoryIds.length) throw new Error('Select at least one category.');
    if (selectedCategoryIds.some((id) => !flatCategories.some((category) => category.id === id))) {
      throw new Error('The specified category was not found.');
    }

    const requestedOptions = options.filter((option) => option.name.trim());
    if (requestedOptions.length > 3) {
      throw new Error('A product can have at most three options.');
    }

    const createdProduct = await catalogService.createProduct({
      name: cleanName,
      slug: cleanSlug,
      categoryId: selectedCategoryIds[0],
      categoryIds: selectedCategoryIds,
      brandId: brandId || null,
      description: description.trim() || null,
    });
    const productId = createdProduct?.id;
    if (!productId) {
      throw new Error('The product was created, but the API did not return its ID.');
    }

    try {
      for (const option of requestedOptions) {
        const createdOption = await catalogService.createProductOption(productId, {
          name: option.name.trim(),
        });
        for (const value of option.values.filter((item) => item.value.trim())) {
          await catalogService.createProductOptionValue(productId, createdOption.id, {
            value: value.value.trim(),
          });
        }
      }
    } catch (error) {
      await refreshCatalog(false).catch(() => {});
      const detail = error instanceof Error ? error.message : 'Unknown API error.';
      throw new Error(`Product ${productId} was created, but saving its options failed: ${detail}`);
    }

    await refreshCatalog(false);
    return { id: productId };
  };

  const updateProduct = async (id, body) => {
    const categoryIds = [...new Set(
      body.categoryIds?.length ? body.categoryIds : body.categoryId ? [body.categoryId] : [],
    )];
    const categoryId = body.categoryId ?? categoryIds[0] ?? null;
    await catalogService.updateProduct(id, { ...body, categoryId, categoryIds });
    await refreshCatalog(false);
  };

  const addOption = async (productId, name) => {
    const option = await catalogService.createProductOption(productId, { name: name.trim() });
    await refreshCatalog(false);
    return option;
  };

  const updateOption = async (productId, optionId, name) => {
    await catalogService.updateProductOption(productId, optionId, { name: name.trim() });
    await refreshCatalog(false);
  };

  const removeOption = async (productId, optionId) => {
    await catalogService.deleteProductOption(productId, optionId);
    await refreshCatalog(false);
  };

  const addOptionValue = async (productId, optionId, value) => {
    const created = await catalogService.createProductOptionValue(productId, optionId, {
      value: value.trim(),
    });
    await refreshCatalog(false);
    return created;
  };

  const updateOptionValue = async (productId, optionId, valueId, value) => {
    await catalogService.updateProductOptionValue(productId, optionId, valueId, {
      value: value.trim(),
    });
    await refreshCatalog(false);
  };

  const removeOptionValue = async (productId, optionId, valueId) => {
    await catalogService.deleteProductOptionValue(productId, optionId, valueId);
    await refreshCatalog(false);
  };

  const addCategory = async ({ name, parentId, description, active }) => {
    await catalogService.createCategory({
      name: name.trim(),
      parentId: parentId || null,
      description: description.trim() || null,
      isActive: active,
    });
    await refreshCatalog(false);
  };

  const addBrand = async ({ name, description }) => {
    await catalogService.createBrand({
      name: name.trim(),
      description: description.trim() || null,
    });
    await refreshCatalog(false);
  };

  const updateCategory = async (id, { name, description, active }) => {
    await catalogService.updateCategory(id, {
      name: name.trim(),
      description: description.trim() || null,
      isActive: active,
    });
    await refreshCatalog(false);
  };

  const removeCategory = async (id) => {
    await catalogService.deleteCategory(id);
    await refreshCatalog(false);
  };

  const value = {
    products,
    brands,
    categories,
    flatCategories,
    categoryName,
    brandName,
    slugExists,
    isLoading,
    loadError,
    refreshCatalog,
    addProductWithOptions,
    updateProduct,
    addOption,
    updateOption,
    removeOption,
    addOptionValue,
    updateOptionValue,
    removeOptionValue,
    addCategory,
    addBrand,
    updateCategory,
    removeCategory,
    getProduct,
    loadProductById,
  };

  return <CatalogContext.Provider value={value}>{children}</CatalogContext.Provider>;
}

export function useCatalog() {
  const context = useContext(CatalogContext);
  if (!context) throw new Error('useCatalog must be used inside CatalogProvider');
  return context;
}
