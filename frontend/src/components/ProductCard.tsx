import type { ProductDto } from '../api/types';
import { formatPrice, stockLabel } from '../utils/format';

interface ProductCardProps {
  product: ProductDto;
  onOpen: (product: ProductDto) => void;
  onAdd: (product: ProductDto) => void;
  cartQuantity?: number;
}

export function ProductCard({ product, onOpen, onAdd, cartQuantity = 0 }: ProductCardProps) {
  const specs = (product.specifications ?? '')
    .split('\n')
    .map((line) => line.trim())
    .filter(Boolean);
  const visibleSpecs = specs.slice(0, 2);

  return (
    <article
      className="product-card"
      role="button"
      tabIndex={0}
      onClick={() => onOpen(product)}
      onKeyDown={(e) => {
        if (e.target !== e.currentTarget) return;
        if (e.key === 'Enter' || e.key === ' ') {
          e.preventDefault();
          onOpen(product);
        }
      }}
    >
      <div className="product-image">
        {product.imagePath ? (
          <img src={`/${product.imagePath}`} alt={product.name} loading="lazy" />
        ) : (
          <div className="product-image-placeholder" aria-hidden="true">
            {product.name.slice(0, 1).toUpperCase()}
          </div>
        )}
        {product.stock <= 0 && <div className="out-of-stock-overlay">Нет в наличии</div>}
      </div>
      <div className="product-body">
        {product.categoryName && <span className="product-category">{product.categoryName}</span>}
        <h3 className="product-title">{product.name}</h3>
        {product.description && <p className="product-desc">{product.description}</p>}
        {visibleSpecs.length > 0 && (
          <ul className="product-specs">
            {visibleSpecs.map((line) => (
              <li key={line}>{line}</li>
            ))}
            {specs.length > visibleSpecs.length && <li className="specs-more">и ещё {specs.length - visibleSpecs.length}…</li>}
          </ul>
        )}
        <div className="product-footer">
          <div className="product-price-row">
            <span className="product-price">{formatPrice(product.price)}</span>
            <span className={`product-stock ${product.stock > 0 ? 'in-stock' : 'out-of-stock'}`}>
              {stockLabel(product.stock)}
            </span>
          </div>
          <button
            type="button"
            className="btn btn-primary btn-add"
            disabled={product.stock <= 0}
            onClick={(e) => {
              e.stopPropagation();
              onAdd(product);
            }}
          >
            {product.stock > 0 ? 'В корзину' : 'Нет в наличии'}
          </button>
          {cartQuantity > 0 && <span className="in-cart-note">В корзине: {cartQuantity}</span>}
        </div>
      </div>
    </article>
  );
}
