const CATALOG_API_BASE_URL = (
  import.meta.env.VITE_CATALOG_API_BASE_URL || 'http://localhost:5108/api'
).replace(/\/$/, '');

export interface CatalogBrand {
  id: string;
  name: string;
  description: string | null;
}

export async function getCatalogBrands(signal?: AbortSignal): Promise<CatalogBrand[]> {
  const response = await fetch(`${CATALOG_API_BASE_URL}/brands`, {
    headers: { Accept: 'application/json' },
    signal,
  });

  if (!response.ok) {
    throw new Error(`Catalog API returned ${response.status} while loading brands.`);
  }

  return response.json() as Promise<CatalogBrand[]>;
}
