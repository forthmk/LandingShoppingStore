import React, { useState, useMemo, useEffect, useRef } from 'react';
import {
  ShoppingBag,
  Search,
  X,
  Plus,
  Minus,
  Trash2,
  Check,
  ShieldCheck,
  Truck,
  RefreshCw,
  Sparkles,
  CreditCard,
  Wallet,
  Lock,
  ArrowRight,
  ChevronLeft,
  ChevronRight,
  Star,
  Eye,
  Heart,
  SlidersHorizontal,
  CheckCircle2,
  Menu,
  Tag,
  Ruler,
  Award,
  Crown,
  Pause,
  Play
} from 'lucide-react';
import EditorialImage from './components/EditorialImage';
import { getProducts } from './services/catalog';
import {
  getCart,
  addCartItem,
  updateCartItem,
  removeCartItem,
  applyPromo,
  toUiCart,
  toUiPromo
} from './services/cart';
import { getWishlist, toggleWishlistItem } from './services/wishlist';
import { checkout } from './services/order';

// The 12-piece catalog now lives in the database (seeded by the EF Core migration)
// and is loaded from AureliaAtelier.Api: GET /api/product/getAll


const DEPARTMENTS = ['All', 'Women', 'Men', 'Children'];
const SUB_FILTERS = [
  'All Items',
  'Pants & Trousers',
  'Tops & Shirts',
  'Outerwear & Knitwear'
];
const FREE_SHIPPING_THRESHOLD = 150;

// Sale prices can have cents (e.g. 20% off $142 = $113.60); whole prices stay as "$185".
const formatPrice = (value) => (Number.isInteger(value) ? value : Number(value).toFixed(2));

export default function App() {
  // Catalog (loaded from the API)
  const [products, setProducts] = useState([]);
  const [catalogStatus, setCatalogStatus] = useState('loading'); // 'loading' | 'ready' | 'error'
  const [catalogError, setCatalogError] = useState('');
  const [catalogReloadKey, setCatalogReloadKey] = useState(0);
  const productsById = useMemo(
    () => Object.fromEntries(products.map((p) => [p.id, p])),
    [products]
  );

  // Navigation & Filtering State
  const [selectedDepartment, setSelectedDepartment] = useState('All');
  const [selectedSubFilter, setSelectedSubFilter] = useState('All Items');
  const [sortBy, setSortBy] = useState('featured');
  const [searchQuery, setSearchQuery] = useState('');
  const [isSearchOpen, setIsSearchOpen] = useState(false);
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);

  // Best Sellers Carousel State (Multi-Column Track + Autoplay + Touch/Mouse Drag)
  const [carouselFilter, setCarouselFilter] = useState('All');
  const [activeSlideIndex, setActiveSlideIndex] = useState(0);
  const [visibleColumns, setVisibleColumns] = useState(3);
  const [isAutoPlaying, setIsAutoPlaying] = useState(true);
  const [isCarouselHovered, setIsCarouselHovered] = useState(false);
  const [hoveredCarouselCardId, setHoveredCarouselCardId] = useState(null);
  const [dragOffsetPx, setDragOffsetPx] = useState(0);
  const dragStartXRef = useRef(null);
  const isDraggingRef = useRef(false);

  // Product Variant Selection State (Size & Color per product)
  // Starts empty: product cards fall back to the second size and first colour until the shopper picks.
  const [selectedOptions, setSelectedOptions] = useState({});

  // Temporary "Added ✓" Button Feedback State
  const [justAddedMap, setJustAddedMap] = useState({});

  // Wishlist State
  const [wishlist, setWishlist] = useState([]); // product ids, stored in WishlistItems

  // Shopping Bag State (stored server-side in Carts / CartItems, keyed by the visitor token)
  const [cartDto, setCartDto] = useState(null);
  const cart = useMemo(() => toUiCart(cartDto, productsById), [cartDto, productsById]);
  const [isCartOpen, setIsCartOpen] = useState(false);

  // Promo Code State
  const [promoInput, setPromoInput] = useState('');
  const appliedPromo = useMemo(() => toUiPromo(cartDto), [cartDto]); // { code: 'AURELIA15', rate: 0.15 }
  const [promoMessage, setPromoMessage] = useState(null);

  // Quick View Modal State
  const [quickViewProduct, setQuickViewProduct] = useState(null);
  const [quickViewTab, setQuickViewTab] = useState('details'); // 'details' | 'size-guide'

  // Enterprise 3-Step Payment Gateway Modal State
  const [isCheckoutOpen, setIsCheckoutOpen] = useState(false);
  const [checkoutStep, setCheckoutStep] = useState('shipping'); // 'shipping' | 'payment' | 'processing' | 'confirmation'
  const [deliverySpeed, setDeliverySpeed] = useState('standard'); // 'standard' | 'express'
  const [paymentMethod, setPaymentMethod] = useState('card'); // 'card' | 'applepay' | 'gcash' | 'klarna'
  const [orderNumber, setOrderNumber] = useState('');
  const [lastOrderSummary, setLastOrderSummary] = useState(null);

  // Shipping Form State
  const [shippingInfo, setShippingInfo] = useState({
    fullName: '',
    email: '',
    address: '',
    city: '',
    postalCode: '',
    country: 'United States'
  });

  // Card Form State
  const [cardInfo, setCardInfo] = useState({
    cardNumber: '',
    cardName: '',
    expiry: '',
    cvc: ''
  });
  const [walletHandle, setWalletHandle] = useState('');
  const [formErrors, setFormErrors] = useState({});

  // Toast Banner State
  const [toast, setToast] = useState(null);
  const showError = (err) =>
    setToast({ message: 'Something went wrong', subtext: err?.message || String(err), isError: true });

  // Load catalog, then the visitor's bag and wishlist
  useEffect(() => {
    let cancelled = false;
    setCatalogStatus('loading');
    getProducts()
      .then((list) => {
        if (cancelled) return;
        setProducts(list);
        setCatalogStatus('ready');
      })
      .catch((err) => {
        if (cancelled) return;
        setCatalogError(err.message);
        setCatalogStatus('error');
      });
    getCart()
      .then((c) => !cancelled && setCartDto(c))
      .catch(() => {});
    getWishlist()
      .then((ids) => !cancelled && setWishlist(ids))
      .catch(() => {});
    return () => {
      cancelled = true;
    };
  }, [catalogReloadKey]);
  useEffect(() => {
    if (!toast) return;
    const timer = setTimeout(() => setToast(null), 3200);
    return () => clearTimeout(timer);
  }, [toast]);

  // Best Sellers List
  const bestSellers = useMemo(() => {
    return products.filter((p) => p.isBestSeller)
      .sort((a, b) => (a.bestSellerRank || 99) - (b.bestSellerRank || 99))
      .filter((p) => carouselFilter === 'All' || p.department === carouselFilter);
  }, [products, carouselFilter]);

  // Responsive Carousel Viewport Columns (3 desktop, 2 tablet, 1 mobile)
  useEffect(() => {
    const handleResize = () => {
      if (window.innerWidth >= 1024) {
        setVisibleColumns(3);
      } else if (window.innerWidth >= 640) {
        setVisibleColumns(2);
      } else {
        setVisibleColumns(1);
      }
    };
    handleResize();
    window.addEventListener('resize', handleResize);
    return () => window.removeEventListener('resize', handleResize);
  }, []);

  const maxSlideIndex = Math.max(0, bestSellers.length - visibleColumns);

  useEffect(() => {
    setActiveSlideIndex(0);
    setDragOffsetPx(0);
  }, [carouselFilter]);

  useEffect(() => {
    setActiveSlideIndex((prev) => Math.min(prev, maxSlideIndex));
  }, [maxSlideIndex]);

  // Auto-Play Interval
  useEffect(() => {
    if (!isAutoPlaying || isCarouselHovered || maxSlideIndex === 0) return;
    const timer = setInterval(() => {
      setActiveSlideIndex((prev) => (prev >= maxSlideIndex ? 0 : prev + 1));
    }, 4500);
    return () => clearInterval(timer);
  }, [isAutoPlaying, isCarouselHovered, maxSlideIndex]);

  // Full Catalog Filtering & Sorting
  const filteredProducts = useMemo(() => {
    return products.filter((product) => {
      const matchesDept =
        selectedDepartment === 'All' || product.department === selectedDepartment;
      const matchesSub =
        selectedSubFilter === 'All Items' || product.category === selectedSubFilter;
      const q = searchQuery.trim().toLowerCase();
      const matchesQuery =
        !q ||
        product.title.toLowerCase().includes(q) ||
        product.department.toLowerCase().includes(q) ||
        product.category.toLowerCase().includes(q) ||
        product.sku.toLowerCase().includes(q) ||
        product.description.toLowerCase().includes(q);
      return matchesDept && matchesSub && matchesQuery;
    }).sort((a, b) => {
      if (sortBy === 'price-asc') return a.price - b.price;
      if (sortBy === 'price-desc') return b.price - a.price;
      if (sortBy === 'rating') return b.rating - a.rating;
      return 0;
    });
  }, [products, selectedDepartment, selectedSubFilter, searchQuery, sortBy]);

  // Cart Financial Totals
  const totalCartItems = useMemo(
    () => cart.reduce((sum, item) => sum + item.quantity, 0),
    [cart]
  );

  const subtotal = useMemo(
    () => cart.reduce((sum, item) => sum + item.product.price * item.quantity, 0),
    [cart]
  );

  const discountAmount = useMemo(() => {
    if (!appliedPromo) return 0;
    return +(subtotal * appliedPromo.rate).toFixed(2);
  }, [subtotal, appliedPromo]);

  const netSubtotal = Math.max(0, subtotal - discountAmount);

  const shippingCost = useMemo(() => {
    if (netSubtotal === 0) return 0;
    if (deliverySpeed === 'express') return 22;
    return netSubtotal >= FREE_SHIPPING_THRESHOLD ? 0 : 14;
  }, [netSubtotal, deliverySpeed]);

  const estimatedTax = +(netSubtotal * 0.08).toFixed(2);
  const grandTotal = +(netSubtotal + shippingCost + estimatedTax).toFixed(2);
  const amountToFreeShipping = Math.max(0, FREE_SHIPPING_THRESHOLD - netSubtotal);
  const freeShippingProgress = Math.min(100, (netSubtotal / FREE_SHIPPING_THRESHOLD) * 100);

  // Automatic Card Brand Detection
  const cardBrand = useMemo(() => {
    const clean = cardInfo.cardNumber.replace(/\s/g, '');
    if (clean.startsWith('4')) return 'VISA';
    if (/^5[1-5]/.test(clean) || /^2[2-7]/.test(clean)) return 'MASTERCARD';
    if (/^3[47]/.test(clean)) return 'AMEX';
    return 'AURELIA PAY';
  }, [cardInfo.cardNumber]);

  // Carousel Controls & Touch/Mouse Drag Handlers
  const goToSlide = (index) => {
    if (bestSellers.length === 0) return;
    if (index < 0) {
      setActiveSlideIndex(maxSlideIndex);
    } else if (index > maxSlideIndex) {
      setActiveSlideIndex(0);
    } else {
      setActiveSlideIndex(index);
    }
  };

  const handlePointerDown = (e) => {
    if (e.target.closest('button')) return;
    dragStartXRef.current = e.clientX ?? e.touches?.[0]?.clientX ?? 0;
    isDraggingRef.current = true;
  };

  const handlePointerMove = (e) => {
    if (!isDraggingRef.current || dragStartXRef.current === null) return;
    const currentX = e.clientX ?? e.touches?.[0]?.clientX ?? dragStartXRef.current;
    setDragOffsetPx(currentX - dragStartXRef.current);
  };

  const handlePointerUp = () => {
    if (!isDraggingRef.current) return;
    if (dragOffsetPx <= -50) {
      goToSlide(activeSlideIndex + 1);
    } else if (dragOffsetPx >= 50) {
      goToSlide(activeSlideIndex - 1);
    }
    dragStartXRef.current = null;
    isDraggingRef.current = false;
    setDragOffsetPx(0);
  };

  // Option & Cart Handlers
  const handleSelectOption = (productId, key, value) => {
    setSelectedOptions((prev) => ({
      ...prev,
      [productId]: {
        ...prev[productId],
        [key]: value
      }
    }));
  };

  const handleAddToCart = (product, customSize = null, customColor = null, openDrawer = false) => {
    const chosenSize = customSize || selectedOptions[product.id]?.size || product.sizes[0];
    const chosenColor = customColor || selectedOptions[product.id]?.color || product.colors[0];

    // POST /api/cart/{token}/items  (merges with an existing line of the same size and colour)
    addCartItem(product.id, chosenSize, chosenColor.name, 1)
      .then(setCartDto)
      .catch(showError);

    setJustAddedMap((prev) => ({ ...prev, [product.id]: true }));
    setTimeout(() => {
      setJustAddedMap((prev) => ({ ...prev, [product.id]: false }));
    }, 1400);

    setToast({
      message: `Added to Bag — ${product.title}`,
      subtext: `${product.department} • Size ${chosenSize} • ${chosenColor.name}`
    });

    if (openDrawer) setIsCartOpen(true);
  };

  const updateCartQuantity = (cartItemId, delta) => {
    const item = cart.find((i) => i.cartItemId === cartItemId);
    if (!item) return;
    // PUT /api/cart/{token}/items/{id}  (quantity 0 removes the line)
    updateCartItem(cartItemId, Math.max(0, item.quantity + delta))
      .then(setCartDto)
      .catch(showError);
  };

  const removeFromCart = (cartItemId) => {
    removeCartItem(cartItemId).then(setCartDto).catch(showError);
  };

  const toggleWishlist = (productId) => {
    // Optimistic update, then trust the server's list
    setWishlist((prev) =>
      prev.includes(productId)
        ? prev.filter((id) => id !== productId)
        : [...prev, productId]
    );
    toggleWishlistItem(productId)
      .then(setWishlist)
      .catch((err) => {
        showError(err);
        getWishlist().then(setWishlist).catch(() => {});
      });
  };

  const handleApplyPromo = (e) => {
    e.preventDefault();
    const clean = promoInput.trim().toUpperCase();
    if (!clean) return;
    // POST /api/cart/{token}/promo  (validated against the PromoCodes table)
    applyPromo(clean)
      .then((c) => {
        setCartDto(c);
        setPromoMessage({ ok: true, text: `${c.promo?.description || 'Privilege'} applied.` });
      })
      .catch((err) => setPromoMessage({ ok: false, text: err.message }));
  };

  const scrollToSection = (sectionId, dept = null) => {
    if (dept) {
      setSelectedDepartment(dept);
      setSelectedSubFilter('All Items');
    }
    setMobileMenuOpen(false);
    const el = document.getElementById(sectionId);
    if (el) el.scrollIntoView({ behavior: 'smooth' });
  };

  // Checkout Helpers
  const formatCardNumber = (value) => {
    const digits = value.replace(/\D/g, '').slice(0, 16);
    return digits.replace(/(\d{4})(?=\d)/g, '$1 ');
  };

  const formatExpiry = (value) => {
    const digits = value.replace(/\D/g, '').slice(0, 4);
    if (digits.length >= 3) return `${digits.slice(0, 2)}/${digits.slice(2)}`;
    return digits;
  };

  const fillSampleShipping = () => {
    setShippingInfo({
      fullName: 'Camille Laurent',
      email: 'camille.laurent@aurelia-atelier.com',
      address: '428 Mercer Street, Penthouse Suite',
      city: 'New York',
      postalCode: '10013',
      country: 'United States'
    });
    setFormErrors({});
  };

  const openCheckoutGateway = () => {
    setIsCartOpen(false);
    setCheckoutStep('shipping');
    setFormErrors({});
    setIsCheckoutOpen(true);
  };

  const validateShippingAndProceed = (e) => {
    e.preventDefault();
    const errors = {};
    if (!shippingInfo.fullName.trim()) errors.fullName = 'Full name is required';
    if (!shippingInfo.email.trim() || !shippingInfo.email.includes('@'))
      errors.email = 'Valid email address is required';
    if (!shippingInfo.address.trim()) errors.address = 'Street address is required';
    if (!shippingInfo.city.trim()) errors.city = 'City is required';
    if (!shippingInfo.postalCode.trim()) errors.postalCode = 'Postal code is required';

    if (Object.keys(errors).length > 0) {
      setFormErrors(errors);
      return;
    }
    setFormErrors({});
    setCheckoutStep('payment');
  };

  const handleProcessPayment = (e) => {
    e.preventDefault();
    const errors = {};

    if (paymentMethod === 'card') {
      const cleanCard = cardInfo.cardNumber.replace(/\s/g, '');
      if (cleanCard.length < 15) errors.cardNumber = 'Enter a valid 15 or 16-digit card number';
      if (!cardInfo.cardName.trim()) errors.cardName = 'Cardholder name is required';
      if (cardInfo.expiry.length < 5) errors.expiry = 'Enter valid MM/YY expiry';
      if (cardInfo.cvc.length < 3) errors.cvc = 'Enter 3 or 4 digit CVC';
    } else if (paymentMethod === 'gcash') {
      if (!walletHandle.trim()) {
        errors.walletHandle = 'Enter your registered GCash mobile number';
      }
    }

    if (Object.keys(errors).length > 0) {
      setFormErrors(errors);
      return;
    }

    setFormErrors({});
    setCheckoutStep('processing');

    const itemsSnapshot = [...cart];
    // POST /api/order/checkout: the API recalculates totals, saves Orders/OrderItems and empties the bag.
    // Only the card brand and last 4 digits leave the browser.
    checkout({
      shippingInfo,
      deliverySpeed,
      paymentMethod,
      cardBrand: paymentMethod === 'card' ? cardBrand : undefined,
      cardLast4: paymentMethod === 'card' ? cardInfo.cardNumber.replace(/\s/g, '').slice(-4) : undefined,
      walletHandle: paymentMethod === 'gcash' ? walletHandle : undefined
    })
      .then((order) => {
        setOrderNumber(order.orderNumber);
        setLastOrderSummary({
          items: itemsSnapshot,
          subtotal: order.subtotal,
          discountAmount: order.discountAmount,
          shippingCost: order.shippingCost,
          estimatedTax: order.estimatedTax,
          grandTotal: order.grandTotal,
          shippingInfo: order.shippingInfo,
          deliveryLabel: order.deliveryLabel,
          paymentLabel: order.paymentLabel,
          confirmationEmailSent: order.confirmationEmailSent
        });
        setCardInfo({ cardNumber: '', cardName: '', expiry: '', cvc: '' });
        setPromoInput('');
        setPromoMessage(null);
        return getCart().then(setCartDto);
      })
      .then(() => setCheckoutStep('confirmation'))
      .catch((err) => {
        setFormErrors({ payment: err.message });
        setCheckoutStep('payment');
      });
  };

  return (
    <div className="min-h-screen bg-[#FAF9F6] text-[#141414] font-sans antialiased selection:bg-[#141414] selection:text-[#FAF9F6]">
      {/* =====================================================================
          1. TOP UTILITY ANNOUNCEMENT BAR (#141414 OBSIDIAN + #C8A97E GOLD)
      ===================================================================== */}
      <div className="bg-[#141414] text-[#C8A97E] border-b border-stone-800">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 h-9 flex items-center justify-center text-center">
          <p className="text-[10px] sm:text-[11px] font-semibold tracking-[0.22em] uppercase truncate">
            COMPLIMENTARY EXPRESS SHIPPING ON ORDERS OVER $150 · USE CODE{' '}
            <span className="text-[#FAF9F6] underline decoration-[#C8A97E] underline-offset-4">
              AURELIA15
            </span>{' '}
            FOR 15% OFF
          </p>
        </div>
      </div>

      {/* =====================================================================
          2. STICKY GLASSMORPHIC NAVIGATION HEADER
      ===================================================================== */}
      <header className="sticky top-0 z-40 bg-[#FAF9F6]/92 backdrop-blur-md border-b border-[#E7E2D8]">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 h-16 sm:h-20 flex items-center justify-between gap-4">
          {/* Left: Mobile Trigger + Brand Wordmark */}
          <div className="flex items-center gap-3">
            <button
              type="button"
              onClick={() => setMobileMenuOpen((prev) => !prev)}
              className="lg:hidden p-2 -ml-2 rounded-lg text-[#141414] hover:bg-[#F3EFEA]"
              aria-label="Toggle Menu"
            >
              {mobileMenuOpen ? <X className="w-5 h-5" /> : <Menu className="w-5 h-5" />}
            </button>

            <a
              href="#hero"
              onClick={(e) => {
                e.preventDefault();
                scrollToSection('hero');
              }}
              className="font-serif text-2xl sm:text-[26px] tracking-[0.28em] font-semibold text-[#141414] uppercase"
            >
              AURELIA
            </a>
          </div>

          {/* Center: Primary Navigation Links */}
          <nav className="hidden lg:flex items-center gap-8 text-xs font-semibold uppercase tracking-[0.16em]">
            <button
              type="button"
              onClick={() => scrollToSection('best-sellers-carousel')}
              className="text-[#9B7B4F] hover:text-[#141414] transition-colors inline-flex items-center gap-1.5"
            >
              <Crown className="w-3.5 h-3.5 text-[#C8A97E]" />
              <span>Best Sellers</span>
            </button>
            <button
              type="button"
              onClick={() => scrollToSection('complete-wardrobe', 'Women')}
              className="text-stone-700 hover:text-[#141414] transition-colors"
            >
              Women
            </button>
            <button
              type="button"
              onClick={() => scrollToSection('complete-wardrobe', 'Men')}
              className="text-stone-700 hover:text-[#141414] transition-colors"
            >
              Men
            </button>
            <button
              type="button"
              onClick={() => scrollToSection('complete-wardrobe', 'Children')}
              className="text-stone-700 hover:text-[#141414] transition-colors"
            >
              Children
            </button>
            <button
              type="button"
              onClick={() => scrollToSection('atelier-editorial')}
              className="text-stone-700 hover:text-[#141414] transition-colors"
            >
              Editorial
            </button>
          </nav>

          {/* Right: Live Search, Wishlist Counter & Shopping Bag */}
          <div className="flex items-center gap-2 sm:gap-3">
            {isSearchOpen ? (
              <div className="flex items-center bg-[#F3EFEA] border border-[#C8A97E] rounded-full px-3 py-1.5">
                <Search className="w-3.5 h-3.5 text-[#9B7B4F] mr-2" />
                <input
                  type="text"
                  autoFocus
                  value={searchQuery}
                  onChange={(e) => {
                    setSearchQuery(e.target.value);
                    const el = document.getElementById('complete-wardrobe');
                    if (el && e.target.value.trim().length === 1) {
                      el.scrollIntoView({ behavior: 'smooth' });
                    }
                  }}
                  placeholder="Search trousers, silk, wool..."
                  className="bg-transparent text-xs text-[#141414] w-32 sm:w-48 focus:outline-none"
                />
                <button
                  type="button"
                  onClick={() => {
                    setSearchQuery('');
                    setIsSearchOpen(false);
                  }}
                  className="text-stone-500 hover:text-[#141414]"
                >
                  <X className="w-3.5 h-3.5" />
                </button>
              </div>
            ) : (
              <button
                type="button"
                onClick={() => setIsSearchOpen(true)}
                className="p-2.5 rounded-full hover:bg-[#F3EFEA] text-[#141414] transition-colors"
                aria-label="Search Catalog"
              >
                <Search className="w-4 h-4" />
              </button>
            )}

            <button
              type="button"
              onClick={() => scrollToSection('complete-wardrobe', 'All')}
              className="relative p-2.5 rounded-full hover:bg-[#F3EFEA] text-[#141414] transition-colors"
              aria-label="Saved Wishlist"
              title={`${wishlist.length} Saved Pieces`}
            >
              <Heart className="w-4 h-4" />
              {wishlist.length > 0 && (
                <span className="absolute top-1.5 right-1.5 w-4 h-4 rounded-full bg-[#C8A97E] text-[#141414] text-[10px] font-bold flex items-center justify-center">
                  {wishlist.length}
                </span>
              )}
            </button>

            <button
              type="button"
              onClick={() => setIsCartOpen(true)}
              className="inline-flex items-center gap-2 px-4 py-2.5 rounded-full bg-[#141414] hover:bg-[#292622] text-[#FAF9F6] text-xs font-semibold uppercase tracking-wider transition-all shadow-xs"
              aria-label="Open Shopping Bag"
            >
              <ShoppingBag className="w-4 h-4 text-[#C8A97E]" />
              <span className="hidden sm:inline">Bag</span>
              <span className="px-1.5 py-0.5 rounded-full bg-[#C8A97E] text-[#141414] text-[11px] font-bold leading-none">
                {totalCartItems}
              </span>
            </button>
          </div>
        </div>

        {/* Mobile Dropdown Menu */}
        {mobileMenuOpen && (
          <div className="lg:hidden bg-[#FAF9F6] border-t border-[#E7E2D8] px-4 py-4 space-y-2">
            {[
              { label: 'Curated Best Sellers', target: 'best-sellers-carousel', dept: null },
              { label: "Women's Collection", target: 'complete-wardrobe', dept: 'Women' },
              { label: "Men's Collection", target: 'complete-wardrobe', dept: 'Men' },
              { label: "Children's Edit", target: 'complete-wardrobe', dept: 'Children' },
              { label: 'Atelier Editorial', target: 'atelier-editorial', dept: null }
            ].map((item) => (
              <button
                key={item.label}
                type="button"
                onClick={() => scrollToSection(item.target, item.dept)}
                className="block w-full text-left px-3 py-2.5 rounded-xl text-xs font-semibold uppercase tracking-wider text-[#141414] hover:bg-[#F3EFEA]"
              >
                {item.label}
              </button>
            ))}
          </div>
        )}
      </header>

      {/* =====================================================================
          3. EDITORIAL SPLIT HERO SECTION (#1C1917 ESPRESSO + LOOKBOOK PHOTO)
      ===================================================================== */}
      <section
        id="hero"
        className="bg-[#1C1917] text-[#FAF9F6] border-b border-stone-800 overflow-hidden"
      >
        <div className="max-w-7xl mx-auto grid grid-cols-1 lg:grid-cols-12">
          {/* Left Rich Dark Espresso Editorial Panel */}
          <div className="lg:col-span-6 px-6 sm:px-10 lg:px-12 py-16 sm:py-24 flex flex-col justify-between">
            <div className="space-y-6">
              <div className="inline-flex items-center gap-2 px-3.5 py-1.5 rounded-full bg-white/5 border border-[#C8A97E]/40 text-[#C8A97E] text-[11px] font-semibold uppercase tracking-[0.22em]">
                <Sparkles className="w-3.5 h-3.5" />
                <span>Autumn / Winter 2026 Capsule</span>
              </div>

              <h1 className="font-serif text-4xl sm:text-5xl lg:text-[56px] font-medium tracking-tight text-[#FAF9F6] leading-[1.08]">
                Architectural Tailoring for Every Generation.
              </h1>

              <p className="text-sm sm:text-base text-stone-300 max-w-lg leading-relaxed font-light">
                Discover precision-pleated silk-wool trousers, Japanese selvedge chinos, and GOTS-certified organic essentials crafted for Women, Men, and Children.
              </p>

              {/* Dual Luxury CTAs */}
              <div className="pt-2 flex flex-wrap items-center gap-3.5">
                <button
                  type="button"
                  onClick={() => scrollToSection('best-sellers-carousel')}
                  className="px-7 py-4 rounded-full bg-[#C8A97E] hover:bg-[#d6ba92] text-[#141414] text-xs font-bold uppercase tracking-[0.18em] transition-all inline-flex items-center gap-2 shadow-lg"
                >
                  <span>Explore Best Sellers</span>
                  <ArrowRight className="w-4 h-4" />
                </button>

                <button
                  type="button"
                  onClick={() => scrollToSection('complete-wardrobe', 'All')}
                  className="px-7 py-4 rounded-full bg-transparent hover:bg-white/10 text-[#FAF9F6] border border-[#C8A97E]/60 text-xs font-semibold uppercase tracking-[0.18em] transition-all"
                >
                  Shop Full Collection
                </button>
              </div>
            </div>

            {/* Bottom Atelier Highlights */}
            <div className="grid grid-cols-3 gap-4 pt-12 mt-12 border-t border-stone-800 text-xs">
              <div>
                <span className="block font-serif text-lg text-[#C8A97E]">Italian Wool</span>
                <span className="text-stone-400 text-[11px]">Traceable heritage mills</span>
              </div>
              <div>
                <span className="block font-serif text-lg text-[#C8A97E]">3 Generations</span>
                <span className="text-stone-400 text-[11px]">Women, Men &amp; Children</span>
              </div>
              <div>
                <span className="block font-serif text-lg text-[#C8A97E]">256-Bit SSL</span>
                <span className="text-stone-400 text-[11px]">Instant global checkout</span>
              </div>
            </div>
          </div>

          {/* Right Full-Bleed Editorial Lookbook Panel */}
          <div className="lg:col-span-6 relative min-h-[380px] sm:min-h-[500px] bg-[#292524] border-t lg:border-t-0 lg:border-l border-stone-800">
            <EditorialImage
              src="https://images.unsplash.com/photo-1483985988355-763728e1935b?auto=format&fit=crop&w=1400&q=85"
              alt="AURELIA Autumn Winter 2026 Editorial Campaign"
              accentHex="#C8A97E"
              className="w-full h-full object-cover object-center"
            />
            <div className="absolute inset-0 bg-gradient-to-t from-[#1C1917]/75 via-transparent to-transparent pointer-events-none" />

            {/* Floating Lookbook Spec Card */}
            <div className="absolute bottom-6 left-6 right-6 sm:left-8 sm:right-auto sm:max-w-xs bg-[#FAF9F6]/95 backdrop-blur-md text-[#141414] p-4 rounded-2xl border border-[#C8A97E] shadow-xl">
              <div className="flex items-center justify-between text-[10px] font-bold uppercase tracking-widest text-[#9B7B4F] mb-1">
                <span>LOOK 01 // #01 BEST SELLER</span>
                <span>$185</span>
              </div>
              <p className="font-serif text-base font-medium text-[#141414]">
                Silk-Blend Wide-Leg Tailored Trousers
              </p>
              <button
                type="button"
                disabled={!productsById['aur-w-01']}
                onClick={() => {
                  const featured = productsById['aur-w-01'];
                  if (featured) handleAddToCart(featured, 'S', featured.colors[0], true);
                }}
                className="mt-2.5 text-[11px] font-bold uppercase tracking-wider text-[#141414] underline decoration-[#C8A97E] underline-offset-4 hover:text-[#9B7B4F]"
              >
                + Quick Add Size S to Bag →
              </button>
            </div>
          </div>
        </div>
      </section>

      {/* =====================================================================
          4. INTERACTIVE BEST SELLERS CAROUSEL CARDS UI (DIRECTLY BELOW HERO)
      ===================================================================== */}
      <section
        id="best-sellers-carousel"
        onMouseEnter={() => setIsCarouselHovered(true)}
        onMouseLeave={() => {
          setIsCarouselHovered(false);
          handlePointerUp();
        }}
        className="relative bg-gradient-to-b from-[#F3EFEA] via-[#F7F4EE] to-[#FAF9F6] border-b border-[#E7E2D8] py-16 sm:py-24 overflow-hidden select-none"
      >
        {/* Top Animated Champagne-Gold Progress Bar */}
        <div className="absolute top-0 left-0 right-0 h-[3px] bg-[#E7E2D8]">
          <div
            className="h-full bg-gradient-to-r from-[#C8A97E] via-[#E2C69C] to-[#9B7B4F] transition-all duration-500"
            style={{
              width: `${
                maxSlideIndex === 0
                  ? 100
                  : ((activeSlideIndex + 1) / (maxSlideIndex + 1)) * 100
              }%`
            }}
          />
        </div>

        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          {/* Carousel Header, Department Filter Tabs, Auto-Play & Circular Arrows */}
          <div className="flex flex-col lg:flex-row lg:items-end justify-between gap-6 mb-10">
            <div>
              <div className="inline-flex items-center gap-2 text-xs uppercase tracking-[0.24em] text-[#9B7B4F] font-semibold mb-2">
                <Crown className="w-3.5 h-3.5 text-[#C8A97E]" />
                <span>Atelier Icons • Drag or Slide</span>
              </div>
              <h2 className="font-serif text-3xl sm:text-4xl lg:text-[44px] font-medium text-[#141414] leading-tight">
                Curated Best Sellers
              </h2>
            </div>

            <div className="flex flex-wrap items-center justify-between sm:justify-end gap-3">
              {/* Department Filter Tabs */}
              <div className="flex flex-wrap items-center gap-1 bg-white p-1.5 rounded-full border border-[#E7E2D8] shadow-xs">
                {['All', 'Women', 'Men', 'Children'].map((dept) => {
                  const active = carouselFilter === dept;
                  return (
                    <button
                      key={dept}
                      type="button"
                      onClick={() => setCarouselFilter(dept)}
                      className={`px-4 py-1.5 rounded-full text-xs font-semibold transition-all ${
                        active
                          ? 'bg-[#141414] text-[#FAF9F6] shadow-xs'
                          : 'text-stone-600 hover:text-[#141414]'
                      }`}
                    >
                      {dept}
                    </button>
                  );
                })}
              </div>

              {/* Auto-Play Toggle */}
              <button
                type="button"
                onClick={() => setIsAutoPlaying((prev) => !prev)}
                className="inline-flex items-center gap-1.5 px-3.5 py-2.5 rounded-full bg-white border border-[#E7E2D8] hover:border-[#C8A97E] text-[11px] font-semibold uppercase tracking-wider text-[#141414] transition-colors shadow-xs"
              >
                {isAutoPlaying ? (
                  <>
                    <Pause className="w-3 h-3 text-[#9B7B4F]" />
                    <span>Auto</span>
                  </>
                ) : (
                  <>
                    <Play className="w-3 h-3 text-[#9B7B4F]" />
                    <span>Paused</span>
                  </>
                )}
              </button>

              {/* Circular Prev / Next Arrow Controls */}
              <div className="flex items-center gap-2">
                <button
                  type="button"
                  onClick={() => goToSlide(activeSlideIndex - 1)}
                  aria-label="Previous Best Seller"
                  className="w-11 h-11 rounded-full bg-white border border-[#141414]/20 hover:border-[#141414] hover:bg-[#141414] hover:text-white text-[#141414] flex items-center justify-center transition-all shadow-xs active:scale-95"
                >
                  <ChevronLeft className="w-5 h-5" />
                </button>
                <button
                  type="button"
                  onClick={() => goToSlide(activeSlideIndex + 1)}
                  aria-label="Next Best Seller"
                  className="w-11 h-11 rounded-full bg-white border border-[#141414]/20 hover:border-[#141414] hover:bg-[#141414] hover:text-white text-[#141414] flex items-center justify-center transition-all shadow-xs active:scale-95"
                >
                  <ChevronRight className="w-5 h-5" />
                </button>
              </div>
            </div>
          </div>

          {/* Horizontal Sliding Carousel Track (Mouse Drag & Touch Swipe Enabled) */}
          <div
            onMouseDown={handlePointerDown}
            onMouseMove={handlePointerMove}
            onMouseUp={handlePointerUp}
            onTouchStart={handlePointerDown}
            onTouchMove={handlePointerMove}
            onTouchEnd={handlePointerUp}
            className="overflow-hidden cursor-grab active:cursor-grabbing py-2 -mx-3 px-3"
          >
            <div
              className="flex transition-transform duration-500 ease-[cubic-bezier(0.22,1,0.36,1)]"
              style={{
                transform: `translateX(calc(-${
                  activeSlideIndex * (100 / visibleColumns)
                }% + ${dragOffsetPx}px))`
              }}
            >
              {bestSellers.map((product, idx) => {
                const currentSelection = selectedOptions[product.id] || {
                  size: product.sizes[0],
                  color: product.colors[0]
                };
                const isWishlisted = wishlist.includes(product.id);
                const isCardHovered = hoveredCarouselCardId === product.id;
                const isLeadCard = idx === activeSlideIndex;
                const isJustAdded = !!justAddedMap[product.id];

                const displayImage =
                  isCardHovered && product.hoverImage
                    ? product.hoverImage
                    : currentSelection.color?.image || product.image;

                return (
                  <div
                    key={product.id}
                    style={{ flex: `0 0 ${100 / visibleColumns}%` }}
                    className="px-3 min-w-0"
                  >
                    <article
                      onMouseEnter={() => setHoveredCarouselCardId(product.id)}
                      onMouseLeave={() => setHoveredCarouselCardId(null)}
                      className={`h-full bg-white rounded-2xl border transition-all duration-300 overflow-hidden flex flex-col justify-between group ${
                        isLeadCard
                          ? 'border-[#C8A97E] shadow-[0_18px_40px_-15px_rgba(20,20,20,0.14)]'
                          : 'border-[#E7E2D8] hover:border-[#C8A97E] shadow-sm hover:shadow-xl'
                      }`}
                    >
                      <div>
                        {/* Tall 3:4 Lookbook Image Frame */}
                        <div className="relative aspect-[3/4] bg-[#F3EFEA] overflow-hidden">
                          <EditorialImage
                            src={displayImage}
                            alt={product.title}
                            accentHex={currentSelection.color?.hex || '#C8A97E'}
                            className="w-full h-full object-cover object-center transition-transform duration-700 group-hover:scale-105 pointer-events-none"
                          />

                          {/* Top-Left Gold-Bordered #01 BEST SELLER Rank Badge */}
                          <div className="absolute top-3.5 left-3.5 flex flex-col gap-1.5">
                            <span className="px-3 py-1 rounded-full bg-[#141414]/95 border border-[#C8A97E] text-[#E6CFA8] text-[10px] font-bold uppercase tracking-[0.18em] shadow-sm">
                              #0{product.bestSellerRank} BEST SELLER
                            </span>
                            <span className="self-start px-2.5 py-0.5 rounded-full bg-white/95 text-[#141414] text-[10px] font-semibold uppercase tracking-wider">
                              {product.department}
                            </span>
                          </div>

                          {/* Top-Right Wishlist Heart Button */}
                          <button
                            type="button"
                            onClick={() => toggleWishlist(product.id)}
                            aria-label="Toggle Wishlist"
                            className="absolute top-3.5 right-3.5 p-2.5 rounded-full bg-white/95 hover:bg-white text-[#141414] shadow-sm transition-transform active:scale-95"
                          >
                            <Heart
                              className={`w-4 h-4 ${
                                isWishlisted ? 'fill-rose-500 text-rose-500' : 'text-stone-700'
                              }`}
                            />
                          </button>

                          {/* Quick View Trigger Pill */}
                          <button
                            type="button"
                            onClick={() => {
                              setQuickViewProduct(product);
                              setQuickViewTab('details');
                            }}
                            className="absolute bottom-3 left-3.5 right-3.5 py-2.5 bg-white/95 hover:bg-white backdrop-blur-md text-[#141414] text-[11px] font-semibold uppercase tracking-widest rounded-xl opacity-0 translate-y-2 group-hover:opacity-100 group-hover:translate-y-0 transition-all duration-200 flex items-center justify-center gap-1.5 shadow-md"
                          >
                            <Eye className="w-3.5 h-3.5 text-[#9B7B4F]" />
                            <span>Quick View &amp; Size Chart</span>
                          </button>
                        </div>

                        {/* Card Details */}
                        <div className="p-5 pb-3">
                          <div className="flex items-center justify-between text-[11px] text-stone-500 mb-1">
                            <span>{product.category}</span>
                            <span className="inline-flex items-center gap-1 font-semibold text-[#141414]">
                              <Star className="w-3.5 h-3.5 fill-[#C8A97E] text-[#C8A97E]" />
                              {product.rating} ({product.reviews})
                            </span>
                          </div>

                          <h3
                            onClick={() => {
                              setQuickViewProduct(product);
                              setQuickViewTab('details');
                            }}
                            className="font-serif text-lg sm:text-xl font-medium text-[#141414] leading-snug cursor-pointer hover:text-[#9B7B4F] transition-colors line-clamp-1"
                          >
                            {product.title}
                          </h3>

                          <div className="flex items-baseline gap-2 mt-1.5">
                            <span className="text-base font-bold text-[#141414]">
                              ${formatPrice(product.price)}
                            </span>
                            {product.originalPrice && (
                              <span className="text-xs text-stone-400 line-through">
                                ${formatPrice(product.originalPrice)}
                              </span>
                            )}
                            {product.saleRate && (
                              <span
                                title={product.saleName}
                                className="text-[10px] font-semibold uppercase tracking-[0.2em] text-[#9B7B4F]"
                              >
                                {Math.round(product.saleRate * 100)}% off
                              </span>
                            )}
                          </div>

                          {/* Interactive Color Swatch Dots */}
                          <div className="mt-3.5 pt-3 border-t border-[#E7E2D8]/60">
                            <span className="block text-[11px] text-stone-500 mb-1.5">
                              Shade:{' '}
                              <strong className="text-[#141414]">
                                {currentSelection.color.name}
                              </strong>
                            </span>
                            <div className="flex items-center gap-2">
                              {product.colors.map((c) => {
                                const selected = currentSelection.color.name === c.name;
                                return (
                                  <button
                                    key={c.name}
                                    type="button"
                                    onClick={() => handleSelectOption(product.id, 'color', c)}
                                    title={c.name}
                                    className={`w-5 h-5 rounded-full border transition-all ${
                                      selected
                                        ? 'ring-2 ring-offset-2 ring-[#C8A97E] border-[#141414] scale-110'
                                        : 'border-stone-300 hover:scale-105'
                                    }`}
                                    style={{ backgroundColor: c.hex }}
                                  />
                                );
                              })}
                            </div>
                          </div>

                          {/* Interactive Size Selector Pills */}
                          <div className="mt-3.5">
                            <div className="flex flex-wrap gap-1.5">
                              {product.sizes.map((size) => {
                                const selected = currentSelection.size === size;
                                return (
                                  <button
                                    key={size}
                                    type="button"
                                    onClick={() => handleSelectOption(product.id, 'size', size)}
                                    className={`min-w-[32px] px-2 py-1 text-[11px] font-semibold rounded-md border transition-colors ${
                                      selected
                                        ? 'bg-[#141414] text-[#FAF9F6] border-[#141414]'
                                        : 'bg-[#FAF9F6] text-stone-700 border-[#E7E2D8] hover:border-[#C8A97E]'
                                    }`}
                                  >
                                    {size}
                                  </button>
                                );
                              })}
                            </div>
                          </div>
                        </div>
                      </div>

                      {/* Full-Width Obsidian + Add to Bag CTA with Instant Visual Confirmation */}
                      <div className="p-5 pt-2">
                        <button
                          type="button"
                          onClick={() => handleAddToCart(product)}
                          className={`w-full py-3.5 px-4 text-xs uppercase tracking-[0.16em] font-semibold rounded-xl transition-all flex items-center justify-center gap-2 shadow-xs ${
                            isJustAdded
                              ? 'bg-emerald-800 text-white'
                              : 'bg-[#141414] hover:bg-[#292622] active:scale-[0.99] text-[#FAF9F6]'
                          }`}
                        >
                          {isJustAdded ? (
                            <>
                              <Check className="w-4 h-4 text-[#C8A97E]" />
                              <span>Added ✓</span>
                            </>
                          ) : (
                            <>
                              <Plus className="w-3.5 h-3.5 text-[#C8A97E]" />
                              <span>Add to Bag — ${product.price}</span>
                            </>
                          )}
                        </button>
                      </div>
                    </article>
                  </div>
                );
              })}
            </div>
          </div>

          {/* Bottom Carousel Navigation Bar: 01 / 04 Numeric Counter + Progress Pills */}
          <div className="mt-8 flex flex-col sm:flex-row items-center justify-between gap-4">
            <div className="flex items-center gap-3.5">
              <span className="font-mono text-xs font-bold tracking-widest text-[#141414]">
                {String(activeSlideIndex + 1).padStart(2, '0')} /{' '}
                {String(maxSlideIndex + 1).padStart(2, '0')}
              </span>
              <div className="flex items-center gap-2">
                {Array.from({ length: maxSlideIndex + 1 }).map((_, idx) => {
                  const isActive = idx === activeSlideIndex;
                  return (
                    <button
                      key={idx}
                      type="button"
                      onClick={() => goToSlide(idx)}
                      aria-label={`Go to slide ${idx + 1}`}
                      className={`h-2 rounded-full transition-all duration-300 ${
                        isActive
                          ? 'w-9 bg-[#C8A97E]'
                          : 'w-2.5 bg-stone-300 hover:bg-stone-400'
                      }`}
                    />
                  );
                })}
              </div>
            </div>

            <button
              type="button"
              onClick={() => scrollToSection('complete-wardrobe', 'All')}
              className="text-xs font-semibold uppercase tracking-wider text-[#141414] underline underline-offset-4 decoration-[#C8A97E] hover:text-[#9B7B4F] transition-colors"
            >
              Explore Full 12-Piece Wardrobe ↓
            </button>
          </div>
        </div>
      </section>

      {/* =====================================================================
          5. ATELIER TRUST & ENTERPRISE STANDARDS STRIP
      ===================================================================== */}
      <section className="bg-[#F3EFEA] border-b border-[#E7E2D8]">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-6 lg:gap-8">
            <div className="flex items-start gap-3.5">
              <div className="p-2.5 rounded-xl bg-white border border-[#E7E2D8] text-[#9B7B4F] shrink-0">
                <Truck className="w-5 h-5" />
              </div>
              <div>
                <h3 className="text-sm font-semibold text-[#141414]">
                  Complimentary Express Delivery
                </h3>
                <p className="text-xs text-stone-600 mt-0.5 leading-relaxed">
                  Free insured courier shipping on all orders over $150.
                </p>
              </div>
            </div>

            <div className="flex items-start gap-3.5">
              <div className="p-2.5 rounded-xl bg-white border border-[#E7E2D8] text-[#9B7B4F] shrink-0">
                <Award className="w-5 h-5" />
              </div>
              <div>
                <h3 className="text-sm font-semibold text-[#141414]">
                  Certified Luxury Textiles
                </h3>
                <p className="text-xs text-stone-600 mt-0.5 leading-relaxed">
                  Traceable Italian virgin wool, Japanese denim &amp; GOTS organic cotton.
                </p>
              </div>
            </div>

            <div className="flex items-start gap-3.5">
              <div className="p-2.5 rounded-xl bg-white border border-[#E7E2D8] text-[#9B7B4F] shrink-0">
                <RefreshCw className="w-5 h-5" />
              </div>
              <div>
                <h3 className="text-sm font-semibold text-[#141414]">
                  30-Day Tailored Exchanges
                </h3>
                <p className="text-xs text-stone-600 mt-0.5 leading-relaxed">
                  Instant size exchanges and complimentary prepaid return labels.
                </p>
              </div>
            </div>

            <div className="flex items-start gap-3.5">
              <div className="p-2.5 rounded-xl bg-white border border-[#E7E2D8] text-[#9B7B4F] shrink-0">
                <ShieldCheck className="w-5 h-5" />
              </div>
              <div>
                <h3 className="text-sm font-semibold text-[#141414]">
                  PCI-DSS Level 1 Checkout
                </h3>
                <p className="text-xs text-stone-600 mt-0.5 leading-relaxed">
                  256-bit SSL encryption supporting cards, Apple Pay, GCash &amp; Klarna 4x.
                </p>
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* =====================================================================
          6. FULL WARDROBE CATALOG (12 GARMENTS: WOMEN, MEN & CHILDREN)
      ===================================================================== */}
      <main
        id="complete-wardrobe"
        className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-16 sm:py-24"
      >
        {/* Header & Sort */}
        <div className="flex flex-col md:flex-row md:items-end justify-between gap-6 mb-10">
          <div>
            <p className="text-xs uppercase tracking-[0.24em] text-[#9B7B4F] font-semibold mb-2">
              The Complete Wardrobe
            </p>
            <h2 className="font-serif text-3xl sm:text-4xl font-medium text-[#141414]">
              {selectedDepartment === 'All'
                ? 'All Clothes & Tailored Trousers'
                : `${selectedDepartment}'s Apparel & Trousers`}
            </h2>
          </div>

          <div className="flex items-center gap-3">
            <SlidersHorizontal className="w-4 h-4 text-[#9B7B4F]" />
            <label htmlFor="catalog-sort" className="text-xs uppercase tracking-wider text-stone-500">
              Sort:
            </label>
            <select
              id="catalog-sort"
              value={sortBy}
              onChange={(e) => setSortBy(e.target.value)}
              className="bg-white border border-[#E7E2D8] rounded-full px-4 py-2 text-xs font-semibold text-[#141414] focus:outline-none focus:border-[#C8A97E]"
            >
              <option value="featured">Featured Edit</option>
              <option value="price-asc">Price: Low to High</option>
              <option value="price-desc">Price: High to Low</option>
              <option value="rating">Highest Rated</option>
            </select>
          </div>
        </div>

        {/* Department Tabs & Category Sub-Filters */}
        <div className="flex flex-col lg:flex-row lg:items-center justify-between gap-4 pb-8 mb-8 border-b border-[#E7E2D8]">
          <div className="flex flex-wrap items-center gap-2">
            {DEPARTMENTS.map((dept) => {
              const active = selectedDepartment === dept;
              return (
                <button
                  key={dept}
                  type="button"
                  onClick={() => setSelectedDepartment(dept)}
                  className={`px-5 py-2.5 rounded-full text-xs uppercase tracking-wider font-semibold transition-all ${
                    active
                      ? 'bg-[#141414] text-[#FAF9F6] shadow-xs'
                      : 'bg-white text-stone-700 border border-[#E7E2D8] hover:border-[#C8A97E] hover:text-[#141414]'
                  }`}
                >
                  {dept}
                </button>
              );
            })}
          </div>

          <div className="flex flex-wrap items-center gap-2">
            {SUB_FILTERS.map((sub) => {
              const active = selectedSubFilter === sub;
              return (
                <button
                  key={sub}
                  type="button"
                  onClick={() => setSelectedSubFilter(sub)}
                  className={`px-4 py-2 rounded-full text-xs uppercase tracking-wider font-semibold transition-all ${
                    active
                      ? 'bg-[#C8A97E]/25 text-[#141414] border border-[#C8A97E]'
                      : 'bg-transparent text-stone-600 hover:text-[#141414]'
                  }`}
                >
                  {sub}
                </button>
              );
            })}
          </div>
        </div>

        {/* Results Summary */}
        <div className="flex items-center justify-between mb-6 text-xs text-stone-500">
          <span>
            Displaying <strong className="text-[#141414]">{filteredProducts.length}</strong>{' '}
            {filteredProducts.length === 1 ? 'garment' : 'garments'}
          </span>

          {(selectedDepartment !== 'All' ||
            selectedSubFilter !== 'All Items' ||
            searchQuery.trim() !== '') && (
            <button
              type="button"
              onClick={() => {
                setSelectedDepartment('All');
                setSelectedSubFilter('All Items');
                setSearchQuery('');
              }}
              className="text-[#141414] underline underline-offset-4 decoration-[#C8A97E] font-semibold"
            >
              Reset All Filters
            </button>
          )}
        </div>

        {/* Product Grid */}
        {catalogStatus === 'loading' ? (
          <div className="bg-white border border-[#E7E2D8] rounded-2xl p-12 text-center max-w-lg mx-auto my-8">
            <p className="font-serif text-2xl text-[#141414] mb-2">Loading the collection…</p>
            <p className="text-xs text-stone-500">Fetching the catalog from the Aurelia API.</p>
          </div>
        ) : catalogStatus === 'error' ? (
          <div className="bg-white border border-rose-200 rounded-2xl p-12 text-center max-w-lg mx-auto my-8">
            <p className="font-serif text-2xl text-[#141414] mb-2">The collection could not be loaded</p>
            <p className="text-xs text-rose-600 mb-6">{catalogError}</p>
            <button
              type="button"
              onClick={() => setCatalogReloadKey((k) => k + 1)}
              className="px-6 py-2.5 bg-[#141414] text-[#FAF9F6] rounded-full text-xs uppercase tracking-wider font-semibold"
            >
              Try Again
            </button>
          </div>
        ) : filteredProducts.length === 0 ? (
          <div className="bg-white border border-[#E7E2D8] rounded-2xl p-12 text-center max-w-lg mx-auto my-8">
            <p className="font-serif text-2xl text-[#141414] mb-2">No matching pieces found</p>
            <p className="text-xs text-stone-500 mb-6">
              Adjust your department filter or search term to explore the full AURELIA collection.
            </p>
            <button
              type="button"
              onClick={() => {
                setSelectedDepartment('All');
                setSelectedSubFilter('All Items');
                setSearchQuery('');
              }}
              className="px-6 py-2.5 bg-[#141414] text-[#FAF9F6] rounded-full text-xs uppercase tracking-wider font-semibold"
            >
              View All Garments
            </button>
          </div>
        ) : (
          <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-x-6 gap-y-10">
            {filteredProducts.map((product) => {
              const currentSelection = selectedOptions[product.id] || {
                size: product.sizes[0],
                color: product.colors[0]
              };
              const isWishlisted = wishlist.includes(product.id);
              const isJustAdded = !!justAddedMap[product.id];

              return (
                <article
                  key={product.id}
                  className="group bg-white rounded-2xl border border-[#E7E2D8] hover:border-[#C8A97E] overflow-hidden flex flex-col justify-between transition-all duration-300 hover:shadow-xl"
                >
                  <div>
                    {/* Image Frame */}
                    <div className="relative aspect-[3/4] bg-[#F3EFEA] overflow-hidden">
                      <EditorialImage
                        src={currentSelection.color?.image || product.image}
                        alt={product.title}
                        accentHex={currentSelection.color?.hex || '#C8A97E'}
                        className="w-full h-full object-cover object-center transition-transform duration-700 group-hover:scale-105"
                      />

                      {/* Top Badges */}
                      <div className="absolute top-3 left-3 flex flex-col gap-1.5">
                        <span className="px-2.5 py-1 rounded-full bg-white/95 text-[10px] font-semibold uppercase tracking-wider text-[#141414] shadow-xs">
                          {product.department}
                        </span>
                        {product.isBestSeller && (
                          <span className="px-2.5 py-1 rounded-full bg-[#141414] border border-[#C8A97E] text-[#E6CFA8] text-[10px] font-semibold uppercase tracking-wider">
                            ★ Best Seller
                          </span>
                        )}
                      </div>

                      {/* Wishlist & Quick View */}
                      <div className="absolute top-3 right-3 flex flex-col gap-2">
                        <button
                          type="button"
                          onClick={() => toggleWishlist(product.id)}
                          aria-label="Toggle Wishlist"
                          className="p-2 rounded-full bg-white/95 hover:bg-white text-[#141414] shadow-xs transition-transform active:scale-95"
                        >
                          <Heart
                            className={`w-4 h-4 ${
                              isWishlisted ? 'fill-rose-500 text-rose-500' : 'text-stone-700'
                            }`}
                          />
                        </button>
                        <button
                          type="button"
                          onClick={() => {
                            setQuickViewProduct(product);
                            setQuickViewTab('details');
                          }}
                          aria-label="Quick View"
                          className="p-2 rounded-full bg-white/95 hover:bg-white text-[#141414] shadow-xs transition-transform active:scale-95"
                        >
                          <Eye className="w-4 h-4" />
                        </button>
                      </div>

                      {/* Hover Quick View Bar */}
                      <button
                        type="button"
                        onClick={() => {
                          setQuickViewProduct(product);
                          setQuickViewTab('details');
                        }}
                        className="absolute bottom-3 left-3 right-3 py-2 bg-white/95 hover:bg-white backdrop-blur-md text-[#141414] text-[11px] font-semibold uppercase tracking-widest rounded-xl opacity-0 translate-y-2 group-hover:opacity-100 group-hover:translate-y-0 transition-all duration-200 shadow-sm"
                      >
                        Fabric &amp; Fit Details
                      </button>
                    </div>

                    {/* Details */}
                    <div className="p-5 pb-3">
                      <div className="flex items-center justify-between text-[11px] text-stone-500 mb-1">
                        <span>{product.category}</span>
                        <span className="inline-flex items-center gap-1 text-[#141414] font-semibold">
                          <Star className="w-3.5 h-3.5 fill-[#C8A97E] text-[#C8A97E]" />
                          {product.rating} ({product.reviews})
                        </span>
                      </div>

                      <h3
                        onClick={() => {
                          setQuickViewProduct(product);
                          setQuickViewTab('details');
                        }}
                        className="font-serif text-lg font-medium text-[#141414] leading-snug cursor-pointer hover:text-[#9B7B4F] transition-colors line-clamp-1"
                      >
                        {product.title}
                      </h3>

                      <div className="flex items-baseline gap-2 mt-1.5">
                        <span className="text-base font-bold text-[#141414]">${formatPrice(product.price)}</span>
                        {product.originalPrice && (
                          <span className="text-xs text-stone-400 line-through">
                            ${formatPrice(product.originalPrice)}
                          </span>
                        )}
                        {product.saleRate && (
                          <span
                            title={product.saleName}
                            className="text-[10px] font-semibold uppercase tracking-[0.2em] text-[#9B7B4F]"
                          >
                            {Math.round(product.saleRate * 100)}% off
                          </span>
                        )}
                      </div>

                      {/* Color Swatches */}
                      <div className="mt-4">
                        <span className="block text-[11px] text-stone-500 mb-1.5">
                          Color:{' '}
                          <strong className="text-[#141414]">
                            {currentSelection.color.name}
                          </strong>
                        </span>
                        <div className="flex items-center gap-2">
                          {product.colors.map((colorObj) => {
                            const selected = currentSelection.color.name === colorObj.name;
                            return (
                              <button
                                key={colorObj.name}
                                type="button"
                                onClick={() =>
                                  handleSelectOption(product.id, 'color', colorObj)
                                }
                                title={colorObj.name}
                                className={`w-5 h-5 rounded-full border transition-all ${
                                  selected
                                    ? 'ring-2 ring-offset-2 ring-[#C8A97E] border-[#141414] scale-105'
                                    : 'border-stone-300 hover:scale-105'
                                }`}
                                style={{ backgroundColor: colorObj.hex }}
                              />
                            );
                          })}
                        </div>
                      </div>

                      {/* Size Pills */}
                      <div className="mt-3.5">
                        <div className="flex items-center justify-between text-[11px] text-stone-500 mb-1.5">
                          <span>Size</span>
                          <button
                            type="button"
                            onClick={() => {
                              setQuickViewProduct(product);
                              setQuickViewTab('size-guide');
                            }}
                            className="underline hover:text-[#141414]"
                          >
                            Size Guide
                          </button>
                        </div>
                        <div className="flex flex-wrap gap-1.5">
                          {product.sizes.map((size) => {
                            const selected = currentSelection.size === size;
                            return (
                              <button
                                key={size}
                                type="button"
                                onClick={() => handleSelectOption(product.id, 'size', size)}
                                className={`min-w-[32px] px-2 py-1 text-[11px] font-semibold rounded-md border transition-colors ${
                                  selected
                                    ? 'bg-[#141414] text-[#FAF9F6] border-[#141414]'
                                    : 'bg-[#FAF9F6] text-stone-700 border-[#E7E2D8] hover:border-[#C8A97E]'
                                }`}
                              >
                                {size}
                              </button>
                            );
                          })}
                        </div>
                      </div>
                    </div>
                  </div>

                  {/* Add to Bag CTA */}
                  <div className="p-5 pt-2">
                    <button
                      type="button"
                      onClick={() => handleAddToCart(product)}
                      className={`w-full py-3 px-4 text-xs uppercase tracking-[0.16em] font-semibold rounded-xl transition-all flex items-center justify-center gap-2 shadow-xs ${
                        isJustAdded
                          ? 'bg-emerald-800 text-white'
                          : 'bg-[#141414] hover:bg-[#292622] active:scale-[0.99] text-[#FAF9F6]'
                      }`}
                    >
                      {isJustAdded ? (
                        <>
                          <Check className="w-4 h-4 text-[#C8A97E]" />
                          <span>Added ✓</span>
                        </>
                      ) : (
                        <>
                          <ShoppingBag className="w-3.5 h-3.5 text-[#C8A97E]" />
                          <span>Add to Bag — ${product.price}</span>
                        </>
                      )}
                    </button>
                  </div>
                </article>
              );
            })}
          </div>
        )}
      </main>

      {/* =====================================================================
          DARK ESPRESSO EDITORIAL BANNER (#1C1917)
      ===================================================================== */}
      <section id="atelier-editorial" className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pb-24">
        <div className="bg-[#1C1917] rounded-3xl overflow-hidden grid grid-cols-1 lg:grid-cols-2 border border-stone-800 shadow-xl">
          <div className="p-8 sm:p-12 lg:p-16 flex flex-col justify-center space-y-6 text-[#FAF9F6]">
            <span className="text-xs uppercase tracking-[0.24em] text-[#C8A97E] font-semibold">
              The Trouser Architecture
            </span>
            <h2 className="font-serif text-3xl sm:text-4xl font-medium text-white leading-tight">
              Precision-Cut Pants &amp; Trousers for Every Generation
            </h2>
            <p className="text-stone-300 text-sm sm:text-base leading-relaxed font-light">
              From Italian silk-wool wide-leg pleats for Women, to Japanese selvedge chinos for Men and reinforced organic cotton joggers for Children—every seam is engineered for enduring grace.
            </p>
            <div className="pt-2">
              <button
                type="button"
                onClick={() => {
                  setSelectedDepartment('All');
                  setSelectedSubFilter('Pants & Trousers');
                  scrollToSection('complete-wardrobe');
                }}
                className="inline-flex items-center gap-2 px-7 py-3.5 bg-[#C8A97E] hover:bg-[#d6ba92] text-[#141414] rounded-full text-xs uppercase tracking-[0.16em] font-bold transition-colors"
              >
                <span>Shop All Pants &amp; Trousers</span>
                <ChevronRight className="w-4 h-4" />
              </button>
            </div>
          </div>
          <div className="relative min-h-[300px] lg:min-h-[420px] bg-[#292524]">
            <EditorialImage
              src="https://images.unsplash.com/photo-1441984904996-e0b6ba687e04?auto=format&fit=crop&w=1200&q=85"
              alt="AURELIA Tailoring Atelier"
              accentHex="#C8A97E"
              className="w-full h-full object-cover"
            />
          </div>
        </div>
      </section>

      {/* =====================================================================
          OBSIDIAN LUXURY FOOTER (#141414)
      ===================================================================== */}
      <footer className="bg-[#141414] text-stone-400 border-t border-stone-800">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-14">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-10 pb-12 border-b border-stone-800">
            <div className="space-y-4">
              <div className="font-serif text-2xl tracking-[0.26em] text-white font-semibold">
                AURELIA
              </div>
              <p className="text-xs leading-relaxed text-stone-400">
                Modern architectural ready-to-wear and tailored trousers crafted responsibly for Women, Men, and Children.
              </p>
            </div>

            <div>
              <h4 className="text-xs font-semibold uppercase tracking-widest text-[#C8A97E] mb-4">
                Collections
              </h4>
              <ul className="space-y-2.5 text-xs">
                <li>
                  <button
                    type="button"
                    onClick={() => scrollToSection('best-sellers-carousel')}
                    className="hover:text-white transition-colors"
                  >
                    Curated Best Sellers
                  </button>
                </li>
                <li>
                  <button
                    type="button"
                    onClick={() => scrollToSection('complete-wardrobe', 'Women')}
                    className="hover:text-white transition-colors"
                  >
                    Women&apos;s Ready-to-Wear
                  </button>
                </li>
                <li>
                  <button
                    type="button"
                    onClick={() => scrollToSection('complete-wardrobe', 'Men')}
                    className="hover:text-white transition-colors"
                  >
                    Men&apos;s Tailoring &amp; Chinos
                  </button>
                </li>
                <li>
                  <button
                    type="button"
                    onClick={() => scrollToSection('complete-wardrobe', 'Children')}
                    className="hover:text-white transition-colors"
                  >
                    Children&apos;s Organic Edit
                  </button>
                </li>
              </ul>
            </div>

            <div>
              <h4 className="text-xs font-semibold uppercase tracking-widest text-[#C8A97E] mb-4">
                Client Concierge
              </h4>
              <ul className="space-y-2.5 text-xs">
                <li>Complimentary Express Shipping ($150+)</li>
                <li>30-Day Tailored Exchanges &amp; Returns</li>
                <li>Use Code AURELIA15 for 15% Privilege</li>
                <li>Certified GOTS &amp; OEKO-TEX® Fabrics</li>
              </ul>
            </div>

            <div>
              <h4 className="text-xs font-semibold uppercase tracking-widest text-[#C8A97E] mb-4">
                Accepted Payment Rails
              </h4>
              <div className="flex flex-wrap gap-2 text-[11px] font-mono">
                {['VISA', 'MASTERCARD', 'AMEX', 'APPLE PAY', 'GCASH', 'KLARNA 4X'].map(
                  (method) => (
                    <span
                      key={method}
                      className="px-3 py-1.5 rounded bg-stone-900 border border-stone-800 text-stone-200"
                    >
                      {method}
                    </span>
                  )
                )}
              </div>
            </div>
          </div>

          <div className="pt-8 flex flex-col sm:flex-row items-center justify-between text-xs text-stone-500 gap-4">
            <p>© 2026 AURELIA ATELIER INC. All rights reserved.</p>
            <div className="flex items-center gap-2">
              <Lock className="w-3.5 h-3.5 text-[#C8A97E]" />
              <span>Enterprise PCI-DSS Level 1 • 256-Bit SSL Encrypted Storefront</span>
            </div>
          </div>
        </div>
      </footer>

      {/* =====================================================================
          QUICK VIEW MODAL (GARMENT SPECS, CARE GUIDE & SIZE CHART)
      ===================================================================== */}
      {quickViewProduct && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-[#141414]/75 backdrop-blur-xs overflow-y-auto"
          onClick={() => setQuickViewProduct(null)}
        >
          <div
            className="bg-white rounded-3xl max-w-3xl w-full overflow-hidden shadow-2xl border border-[#E7E2D8] grid grid-cols-1 md:grid-cols-2 relative my-8"
            onClick={(e) => e.stopPropagation()}
          >
            <button
              type="button"
              onClick={() => setQuickViewProduct(null)}
              className="absolute top-4 right-4 z-10 p-2 rounded-full bg-white/95 hover:bg-stone-100 text-[#141414] shadow-xs"
              aria-label="Close Quick View"
            >
              <X className="w-5 h-5" />
            </button>

            <div className="aspect-[3/4] md:aspect-auto bg-[#F3EFEA]">
              <EditorialImage
                src={
                  (
                    selectedOptions[quickViewProduct.id]?.color ||
                    quickViewProduct.colors[0]
                  ).image || quickViewProduct.image
                }
                alt={quickViewProduct.title}
                accentHex={
                  (
                    selectedOptions[quickViewProduct.id]?.color ||
                    quickViewProduct.colors[0]
                  ).hex
                }
                className="w-full h-full object-cover"
              />
            </div>

            <div className="p-6 sm:p-8 flex flex-col justify-between space-y-5">
              <div>
                <div className="flex items-center justify-between text-[11px] uppercase tracking-widest text-[#9B7B4F] font-semibold mb-1.5">
                  <span>
                    {quickViewProduct.department} • {quickViewProduct.category}
                  </span>
                  <span className="font-mono text-stone-400">{quickViewProduct.sku}</span>
                </div>

                <h3 className="font-serif text-2xl font-medium text-[#141414]">
                  {quickViewProduct.title}
                </h3>

                <div className="flex items-center gap-3 mt-2">
                  <span className="text-xl font-bold text-[#141414]">
                    ${quickViewProduct.price}
                  </span>
                  <span className="inline-flex items-center gap-1 text-xs text-stone-700 bg-[#FAF9F6] border border-[#E7E2D8] px-2.5 py-1 rounded-full">
                    <Star className="w-3.5 h-3.5 fill-[#C8A97E] text-[#C8A97E]" />
                    {quickViewProduct.rating} ({quickViewProduct.reviews})
                  </span>
                </div>

                {/* Tabs: Details vs Size Guide */}
                <div className="flex gap-4 mt-4 border-b border-[#E7E2D8]">
                  <button
                    type="button"
                    onClick={() => setQuickViewTab('details')}
                    className={`pb-2 text-xs font-semibold uppercase tracking-wider border-b-2 transition-colors ${
                      quickViewTab === 'details'
                        ? 'border-[#C8A97E] text-[#141414]'
                        : 'border-transparent text-stone-400 hover:text-[#141414]'
                    }`}
                  >
                    Details &amp; Care
                  </button>
                  <button
                    type="button"
                    onClick={() => setQuickViewTab('size-guide')}
                    className={`pb-2 text-xs font-semibold uppercase tracking-wider border-b-2 transition-colors inline-flex items-center gap-1 ${
                      quickViewTab === 'size-guide'
                        ? 'border-[#C8A97E] text-[#141414]'
                        : 'border-transparent text-stone-400 hover:text-[#141414]'
                    }`}
                  >
                    <Ruler className="w-3.5 h-3.5" />
                    <span>Size Guide</span>
                  </button>
                </div>

                {quickViewTab === 'details' ? (
                  <div className="space-y-3 mt-4">
                    <p className="text-xs sm:text-sm text-stone-600 leading-relaxed">
                      {quickViewProduct.description}
                    </p>
                    <div className="p-3.5 rounded-xl bg-[#FAF9F6] border border-[#E7E2D8] text-xs space-y-1.5 text-stone-600">
                      <div>
                        <strong className="text-[#141414]">Composition:</strong>{' '}
                        {quickViewProduct.fabric}
                      </div>
                      <div>
                        <strong className="text-[#141414]">Care:</strong> {quickViewProduct.care}
                      </div>
                      <div>
                        <strong className="text-[#141414]">Fit Note:</strong>{' '}
                        {quickViewProduct.fitNote}
                      </div>
                    </div>
                  </div>
                ) : (
                  <div className="mt-4 border border-[#E7E2D8] rounded-xl overflow-hidden text-xs">
                    <table className="w-full text-left">
                      <thead className="bg-[#FAF9F6] text-[#141414] font-semibold">
                        <tr>
                          <th className="py-2 px-3 border-b border-[#E7E2D8]">Size</th>
                          <th className="py-2 px-3 border-b border-[#E7E2D8]">Waist</th>
                          <th className="py-2 px-3 border-b border-[#E7E2D8]">Hip / Chest</th>
                        </tr>
                      </thead>
                      <tbody className="divide-y divide-[#E7E2D8] text-stone-600">
                        {quickViewProduct.department === 'Children' ? (
                          <>
                            <tr>
                              <td className="py-2 px-3 font-semibold text-[#141414]">4Y – 6Y</td>
                              <td className="py-2 px-3">53 – 56 cm</td>
                              <td className="py-2 px-3">58 – 62 cm</td>
                            </tr>
                            <tr>
                              <td className="py-2 px-3 font-semibold text-[#141414]">8Y – 10Y</td>
                              <td className="py-2 px-3">59 – 63 cm</td>
                              <td className="py-2 px-3">66 – 72 cm</td>
                            </tr>
                            <tr>
                              <td className="py-2 px-3 font-semibold text-[#141414]">12Y</td>
                              <td className="py-2 px-3">67 cm</td>
                              <td className="py-2 px-3">78 cm</td>
                            </tr>
                          </>
                        ) : (
                          <>
                            <tr>
                              <td className="py-2 px-3 font-semibold text-[#141414]">XS / S</td>
                              <td className="py-2 px-3">64 – 74 cm</td>
                              <td className="py-2 px-3">88 – 96 cm</td>
                            </tr>
                            <tr>
                              <td className="py-2 px-3 font-semibold text-[#141414]">M / L</td>
                              <td className="py-2 px-3">75 – 88 cm</td>
                              <td className="py-2 px-3">97 – 108 cm</td>
                            </tr>
                            <tr>
                              <td className="py-2 px-3 font-semibold text-[#141414]">XL</td>
                              <td className="py-2 px-3">89 – 98 cm</td>
                              <td className="py-2 px-3">109 – 118 cm</td>
                            </tr>
                          </>
                        )}
                      </tbody>
                    </table>
                  </div>
                )}

                {/* Color Selection */}
                <div className="mt-4">
                  <span className="block text-xs font-semibold uppercase tracking-wider text-stone-700 mb-2">
                    Color:{' '}
                    {
                      (
                        selectedOptions[quickViewProduct.id]?.color ||
                        quickViewProduct.colors[0]
                      ).name
                    }
                  </span>
                  <div className="flex items-center gap-2.5">
                    {quickViewProduct.colors.map((c) => {
                      const isSelected =
                        (
                          selectedOptions[quickViewProduct.id]?.color ||
                          quickViewProduct.colors[0]
                        ).name === c.name;
                      return (
                        <button
                          key={c.name}
                          type="button"
                          onClick={() => handleSelectOption(quickViewProduct.id, 'color', c)}
                          className={`w-6 h-6 rounded-full border ${
                            isSelected
                              ? 'ring-2 ring-offset-2 ring-[#C8A97E] border-[#141414]'
                              : 'border-stone-300'
                          }`}
                          style={{ backgroundColor: c.hex }}
                          title={c.name}
                        />
                      );
                    })}
                  </div>
                </div>

                {/* Size Selection */}
                <div className="mt-4">
                  <span className="block text-xs font-semibold uppercase tracking-wider text-stone-700 mb-2">
                    Size
                  </span>
                  <div className="flex flex-wrap gap-2">
                    {quickViewProduct.sizes.map((size) => {
                      const isSelected =
                        (selectedOptions[quickViewProduct.id]?.size ||
                          quickViewProduct.sizes[0]) === size;
                      return (
                        <button
                          key={size}
                          type="button"
                          onClick={() => handleSelectOption(quickViewProduct.id, 'size', size)}
                          className={`px-3.5 py-1.5 text-xs font-semibold rounded-lg border transition-colors ${
                            isSelected
                              ? 'bg-[#141414] text-[#FAF9F6] border-[#141414]'
                              : 'bg-white text-stone-700 border-[#E7E2D8] hover:border-[#C8A97E]'
                          }`}
                        >
                          {size}
                        </button>
                      );
                    })}
                  </div>
                </div>
              </div>

              <button
                type="button"
                onClick={() => {
                  handleAddToCart(quickViewProduct, null, null, true);
                  setQuickViewProduct(null);
                }}
                className="w-full py-3.5 bg-[#141414] hover:bg-[#292622] text-[#FAF9F6] rounded-xl text-xs uppercase tracking-[0.16em] font-semibold transition-colors flex items-center justify-center gap-2"
              >
                <ShoppingBag className="w-4 h-4 text-[#C8A97E]" />
                <span>Add to Shopping Bag — ${quickViewProduct.price}</span>
              </button>
            </div>
          </div>
        </div>
      )}

      {/* =====================================================================
          7. SLIDE-OUT SHOPPING BAG DRAWER
      ===================================================================== */}
      {isCartOpen && (
        <div className="fixed inset-0 z-50 flex justify-end bg-[#141414]/60 backdrop-blur-xs">
          <div
            className="fixed inset-0"
            onClick={() => setIsCartOpen(false)}
            aria-hidden="true"
          />

          <aside className="relative z-10 w-full max-w-md bg-white h-full shadow-2xl flex flex-col justify-between border-l border-[#E7E2D8]">
            {/* Cart Header & Free Shipping Progress */}
            <div className="p-6 border-b border-[#E7E2D8] bg-[#FAF9F6]">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-2.5">
                  <ShoppingBag className="w-5 h-5 text-[#9B7B4F]" />
                  <h2 className="font-serif text-xl font-medium text-[#141414]">
                    Shopping Bag ({totalCartItems})
                  </h2>
                </div>
                <button
                  type="button"
                  onClick={() => setIsCartOpen(false)}
                  className="p-2 rounded-full hover:bg-[#F3EFEA] text-stone-600"
                  aria-label="Close Cart"
                >
                  <X className="w-5 h-5" />
                </button>
              </div>

              {/* Dynamic $150 Free-Shipping Progress Bar */}
              <div className="mt-4 bg-white p-3.5 rounded-xl border border-[#E7E2D8]">
                <p className="text-xs text-stone-700 font-medium mb-2">
                  {amountToFreeShipping === 0 ? (
                    <span className="text-emerald-700 flex items-center gap-1.5 font-semibold">
                      <CheckCircle2 className="w-4 h-4" />
                      Complimentary Express Shipping Unlocked!
                    </span>
                  ) : (
                    <span>
                      Add{' '}
                      <strong className="text-[#141414]">
                        ${amountToFreeShipping.toFixed(2)}
                      </strong>{' '}
                      more for{' '}
                      <strong className="text-[#141414]">Complimentary Shipping</strong>
                    </span>
                  )}
                </p>
                <div className="w-full h-1.5 bg-[#E7E2D8] rounded-full overflow-hidden">
                  <div
                    className="h-full bg-[#C8A97E] transition-all duration-500 rounded-full"
                    style={{ width: `${freeShippingProgress}%` }}
                  />
                </div>
              </div>
            </div>

            {/* Cart Items List */}
            <div className="flex-1 overflow-y-auto p-6 space-y-5">
              {cart.length === 0 ? (
                <div className="h-full flex flex-col items-center justify-center text-center py-12">
                  <div className="w-16 h-16 rounded-full bg-[#FAF9F6] border border-[#E7E2D8] flex items-center justify-center mb-4 text-[#C8A97E]">
                    <ShoppingBag className="w-7 h-7" />
                  </div>
                  <h3 className="font-serif text-xl text-[#141414] mb-1">
                    Your shopping bag is empty
                  </h3>
                  <p className="text-xs text-stone-500 max-w-xs mb-6">
                    Explore our curated best sellers, pleated trousers, and organic essentials for Women, Men, and Children.
                  </p>
                  <button
                    type="button"
                    onClick={() => setIsCartOpen(false)}
                    className="px-6 py-2.5 bg-[#141414] text-[#FAF9F6] rounded-full text-xs uppercase tracking-wider font-semibold"
                  >
                    Continue Exploring
                  </button>
                </div>
              ) : (
                cart.map((item) => (
                  <div
                    key={item.cartItemId}
                    className="flex gap-4 pb-5 border-b border-[#E7E2D8]/60 last:border-b-0"
                  >
                    <EditorialImage
                      src={item.color?.image || item.product.image}
                      alt={item.product.title}
                      accentHex={item.color?.hex || '#C8A97E'}
                      className="w-20 h-24 object-cover rounded-xl bg-[#F3EFEA] shrink-0"
                    />
                    <div className="flex-1 min-w-0 flex flex-col justify-between">
                      <div>
                        <div className="flex items-start justify-between gap-2">
                          <h4 className="font-serif text-sm font-medium text-[#141414] leading-snug">
                            {item.product.title}
                          </h4>
                          <button
                            type="button"
                            onClick={() => removeFromCart(item.cartItemId)}
                            className="text-stone-400 hover:text-rose-600 p-1 transition-colors"
                            aria-label="Remove item"
                          >
                            <Trash2 className="w-4 h-4" />
                          </button>
                        </div>
                        <p className="text-xs text-stone-500 mt-1">
                          {item.product.department} • Size {item.size} • {item.color.name}
                        </p>
                      </div>

                      <div className="flex items-center justify-between mt-3">
                        <div className="inline-flex items-center border border-[#E7E2D8] rounded-lg bg-[#FAF9F6]">
                          <button
                            type="button"
                            onClick={() => updateCartQuantity(item.cartItemId, -1)}
                            className="p-1.5 text-stone-600 hover:text-[#141414]"
                            aria-label="Decrease quantity"
                          >
                            <Minus className="w-3.5 h-3.5" />
                          </button>
                          <span className="px-2.5 text-xs font-semibold text-[#141414]">
                            {item.quantity}
                          </span>
                          <button
                            type="button"
                            onClick={() => updateCartQuantity(item.cartItemId, 1)}
                            className="p-1.5 text-stone-600 hover:text-[#141414]"
                            aria-label="Increase quantity"
                          >
                            <Plus className="w-3.5 h-3.5" />
                          </button>
                        </div>

                        <span className="text-sm font-bold text-[#141414]">
                          ${(item.product.price * item.quantity).toFixed(2)}
                        </span>
                      </div>
                    </div>
                  </div>
                ))
              )}
            </div>

            {/* Promo Code Input & Totals Footer */}
            {cart.length > 0 && (
              <div className="p-6 bg-[#FAF9F6] border-t border-[#E7E2D8] space-y-4">
                <form onSubmit={handleApplyPromo} className="space-y-1.5">
                  <div className="flex gap-2">
                    <div className="relative flex-1">
                      <Tag className="w-3.5 h-3.5 text-[#9B7B4F] absolute left-3 top-1/2 -translate-y-1/2" />
                      <input
                        type="text"
                        value={promoInput}
                        onChange={(e) => setPromoInput(e.target.value)}
                        placeholder="Promo code (AURELIA15)"
                        className="w-full pl-8 pr-3 py-2 bg-white border border-[#E7E2D8] rounded-xl text-xs font-mono uppercase focus:outline-none focus:border-[#C8A97E]"
                      />
                    </div>
                    <button
                      type="submit"
                      className="px-4 py-2 bg-[#141414] hover:bg-stone-800 text-[#FAF9F6] rounded-xl text-xs font-semibold uppercase tracking-wider"
                    >
                      Apply
                    </button>
                  </div>
                  {promoMessage && (
                    <p
                      className={`text-[11px] ${
                        promoMessage.ok ? 'text-emerald-700 font-semibold' : 'text-rose-600'
                      }`}
                    >
                      {promoMessage.text}
                    </p>
                  )}
                </form>

                {/* Subtotal / Tax / Total Breakdown */}
                <div className="space-y-1.5 text-xs pt-2 border-t border-[#E7E2D8]">
                  <div className="flex justify-between text-stone-600">
                    <span>Subtotal</span>
                    <span>${subtotal.toFixed(2)}</span>
                  </div>
                  {discountAmount > 0 && (
                    <div className="flex justify-between text-emerald-700 font-semibold">
                      <span>Privilege ({appliedPromo.code})</span>
                      <span>-${discountAmount.toFixed(2)}</span>
                    </div>
                  )}
                  <div className="flex justify-between text-stone-600">
                    <span>Shipping</span>
                    <span>
                      {shippingCost === 0 ? 'Complimentary' : `$${shippingCost.toFixed(2)}`}
                    </span>
                  </div>
                  <div className="flex justify-between text-stone-600">
                    <span>Estimated Tax (8%)</span>
                    <span>${estimatedTax.toFixed(2)}</span>
                  </div>
                  <div className="flex justify-between text-base font-bold text-[#141414] pt-2 border-t border-[#E7E2D8]">
                    <span>Total</span>
                    <span>${grandTotal.toFixed(2)}</span>
                  </div>
                </div>

                <button
                  type="button"
                  onClick={openCheckoutGateway}
                  className="w-full py-4 bg-[#141414] hover:bg-stone-800 text-[#FAF9F6] rounded-xl text-xs uppercase tracking-[0.18em] font-semibold transition-all flex items-center justify-center gap-2 shadow-md"
                >
                  <Lock className="w-3.5 h-3.5 text-[#C8A97E]" />
                  <span>Proceed to Secure Checkout — ${grandTotal.toFixed(2)}</span>
                </button>
              </div>
            )}
          </aside>
        </div>
      )}

      {/* =====================================================================
          8. ENTERPRISE 3-STEP PAYMENT GATEWAY MODAL
      ===================================================================== */}
      {isCheckoutOpen && (
        <div className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-[#141414]/75 backdrop-blur-xs overflow-y-auto">
          <div className="bg-white rounded-3xl max-w-4xl w-full overflow-hidden shadow-2xl border border-[#E7E2D8] my-8">
            {/* Gateway Header */}
            <div className="px-6 sm:px-8 py-5 bg-[#141414] text-white flex items-center justify-between">
              <div className="flex items-center gap-3">
                <span className="font-serif text-xl tracking-[0.24em] font-semibold">
                  AURELIA
                </span>
                <span className="text-[11px] px-3 py-1 rounded-full bg-white/10 border border-[#C8A97E]/40 text-[#E6CFA8] inline-flex items-center gap-1.5">
                  <Lock className="w-3 h-3 text-[#C8A97E]" /> 256-Bit SSL • PCI-DSS Level 1
                </span>
              </div>
              {checkoutStep !== 'processing' && (
                <button
                  type="button"
                  onClick={() => setIsCheckoutOpen(false)}
                  className="p-1.5 rounded-full hover:bg-white/10 text-stone-300 hover:text-white"
                  aria-label="Close Checkout"
                >
                  <X className="w-5 h-5" />
                </button>
              )}
            </div>

            {/* Step Indicator */}
            {checkoutStep !== 'confirmation' && (
              <div className="px-6 sm:px-8 py-3.5 bg-[#FAF9F6] border-b border-[#E7E2D8] flex items-center justify-center gap-4 text-xs font-semibold uppercase tracking-wider">
                <span
                  className={
                    checkoutStep === 'shipping' ? 'text-[#141414]' : 'text-emerald-700'
                  }
                >
                  1. Shipping &amp; Delivery
                </span>
                <ChevronRight className="w-4 h-4 text-stone-400" />
                <span
                  className={
                    checkoutStep === 'payment' || checkoutStep === 'processing'
                      ? 'text-[#141414]'
                      : 'text-stone-400'
                  }
                >
                  2. Payment Gateway
                </span>
                <ChevronRight className="w-4 h-4 text-stone-400" />
                <span className="text-stone-400">3. Official Receipt</span>
              </div>
            )}

            {/* STEP 1: SHIPPING & DELIVERY */}
            {checkoutStep === 'shipping' && (
              <div className="grid grid-cols-1 lg:grid-cols-5">
                <form
                  onSubmit={validateShippingAndProceed}
                  className="lg:col-span-3 p-6 sm:p-8 space-y-5"
                >
                  <div className="flex items-center justify-between gap-2">
                    <h3 className="font-serif text-2xl text-[#141414]">
                      Shipping &amp; Delivery
                    </h3>
                    <button
                      type="button"
                      onClick={fillSampleShipping}
                      className="text-[11px] font-semibold uppercase tracking-wider px-3 py-1.5 rounded-full bg-[#FAF9F6] border border-[#C8A97E] text-[#141414] hover:bg-[#C8A97E]/20 transition-colors"
                    >
                      Fill Sample Address
                    </button>
                  </div>

                  <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                    <div className="sm:col-span-2">
                      <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                        Full Name *
                      </label>
                      <input
                        type="text"
                        value={shippingInfo.fullName}
                        onChange={(e) =>
                          setShippingInfo({ ...shippingInfo, fullName: e.target.value })
                        }
                        placeholder="Camille Laurent"
                        className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] text-sm focus:outline-none focus:border-[#141414]"
                      />
                      {formErrors.fullName && (
                        <p className="text-xs text-rose-600 mt-1">{formErrors.fullName}</p>
                      )}
                    </div>

                    <div className="sm:col-span-2">
                      <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                        Email for Receipt &amp; Tracking *
                      </label>
                      <input
                        type="email"
                        value={shippingInfo.email}
                        onChange={(e) =>
                          setShippingInfo({ ...shippingInfo, email: e.target.value })
                        }
                        placeholder="camille.laurent@aurelia-atelier.com"
                        className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] text-sm focus:outline-none focus:border-[#141414]"
                      />
                      {formErrors.email && (
                        <p className="text-xs text-rose-600 mt-1">{formErrors.email}</p>
                      )}
                    </div>

                    <div className="sm:col-span-2">
                      <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                        Street Address *
                      </label>
                      <input
                        type="text"
                        value={shippingInfo.address}
                        onChange={(e) =>
                          setShippingInfo({ ...shippingInfo, address: e.target.value })
                        }
                        placeholder="428 Mercer Street, Penthouse Suite"
                        className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] text-sm focus:outline-none focus:border-[#141414]"
                      />
                      {formErrors.address && (
                        <p className="text-xs text-rose-600 mt-1">{formErrors.address}</p>
                      )}
                    </div>

                    <div>
                      <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                        City *
                      </label>
                      <input
                        type="text"
                        value={shippingInfo.city}
                        onChange={(e) =>
                          setShippingInfo({ ...shippingInfo, city: e.target.value })
                        }
                        placeholder="New York"
                        className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] text-sm focus:outline-none focus:border-[#141414]"
                      />
                      {formErrors.city && (
                        <p className="text-xs text-rose-600 mt-1">{formErrors.city}</p>
                      )}
                    </div>

                    <div>
                      <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                        Postal / ZIP Code *
                      </label>
                      <input
                        type="text"
                        value={shippingInfo.postalCode}
                        onChange={(e) =>
                          setShippingInfo({ ...shippingInfo, postalCode: e.target.value })
                        }
                        placeholder="10013"
                        className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] text-sm focus:outline-none focus:border-[#141414]"
                      />
                      {formErrors.postalCode && (
                        <p className="text-xs text-rose-600 mt-1">{formErrors.postalCode}</p>
                      )}
                    </div>
                  </div>

                  {/* Standard / Express Delivery Toggle */}
                  <div className="pt-1 space-y-2">
                    <span className="block text-xs font-semibold uppercase tracking-wider text-stone-600">
                      Courier Service
                    </span>
                    <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 text-xs">
                      <button
                        type="button"
                        onClick={() => setDeliverySpeed('standard')}
                        className={`p-3.5 rounded-xl border text-left transition-all ${
                          deliverySpeed === 'standard'
                            ? 'border-[#141414] bg-[#FAF9F6] shadow-xs'
                            : 'border-[#E7E2D8] hover:border-[#C8A97E]'
                        }`}
                      >
                        <div className="flex justify-between font-bold text-[#141414]">
                          <span>Standard Insured</span>
                          <span>
                            {netSubtotal >= FREE_SHIPPING_THRESHOLD ? 'FREE' : '$14.00'}
                          </span>
                        </div>
                        <p className="text-stone-500 mt-1">3–4 Business Days</p>
                      </button>

                      <button
                        type="button"
                        onClick={() => setDeliverySpeed('express')}
                        className={`p-3.5 rounded-xl border text-left transition-all ${
                          deliverySpeed === 'express'
                            ? 'border-[#141414] bg-[#FAF9F6] shadow-xs'
                            : 'border-[#E7E2D8] hover:border-[#C8A97E]'
                        }`}
                      >
                        <div className="flex justify-between font-bold text-[#141414]">
                          <span>Priority Express</span>
                          <span>$22.00</span>
                        </div>
                        <p className="text-stone-500 mt-1">1–2 Business Days</p>
                      </button>
                    </div>
                  </div>

                  <div className="pt-3 flex items-center justify-between gap-4">
                    <button
                      type="button"
                      onClick={() => {
                        setIsCheckoutOpen(false);
                        setIsCartOpen(true);
                      }}
                      className="text-xs uppercase tracking-wider font-semibold text-stone-500 hover:text-[#141414]"
                    >
                      ← Back to Bag
                    </button>
                    <button
                      type="submit"
                      className="px-7 py-3.5 bg-[#141414] hover:bg-stone-800 text-[#FAF9F6] rounded-xl text-xs uppercase tracking-[0.16em] font-semibold flex items-center gap-2"
                    >
                      <span>Continue to Payment</span>
                      <ArrowRight className="w-4 h-4 text-[#C8A97E]" />
                    </button>
                  </div>
                </form>

                {/* Order Summary Sidebar */}
                <div className="lg:col-span-2 bg-[#FAF9F6] p-6 sm:p-8 border-t lg:border-t-0 lg:border-l border-[#E7E2D8] flex flex-col justify-between">
                  <div>
                    <h4 className="font-serif text-lg font-medium text-[#141414] mb-4">
                      Order Summary ({totalCartItems})
                    </h4>
                    <div className="space-y-3 max-h-60 overflow-y-auto pr-1">
                      {cart.map((item) => (
                        <div key={item.cartItemId} className="flex items-center gap-3 text-xs">
                          <EditorialImage
                            src={item.color?.image || item.product.image}
                            alt={item.product.title}
                            accentHex={item.color?.hex || '#C8A97E'}
                            className="w-12 h-14 object-cover rounded-lg bg-[#F3EFEA]"
                          />
                          <div className="flex-1 min-w-0">
                            <p className="font-semibold text-[#141414] truncate">
                              {item.product.title}
                            </p>
                            <p className="text-stone-500">
                              Size {item.size} • Qty {item.quantity}
                            </p>
                          </div>
                          <span className="font-bold text-[#141414]">
                            ${(item.product.price * item.quantity).toFixed(2)}
                          </span>
                        </div>
                      ))}
                    </div>
                  </div>

                  <div className="mt-6 pt-4 border-t border-[#E7E2D8] space-y-2 text-xs">
                    <div className="flex justify-between text-stone-600">
                      <span>Subtotal</span>
                      <span>${subtotal.toFixed(2)}</span>
                    </div>
                    {discountAmount > 0 && (
                      <div className="flex justify-between text-emerald-700 font-semibold">
                        <span>Discount ({appliedPromo.code})</span>
                        <span>-${discountAmount.toFixed(2)}</span>
                      </div>
                    )}
                    <div className="flex justify-between text-stone-600">
                      <span>Shipping</span>
                      <span>
                        {shippingCost === 0 ? 'Complimentary' : `$${shippingCost.toFixed(2)}`}
                      </span>
                    </div>
                    <div className="flex justify-between text-stone-600">
                      <span>Estimated Tax</span>
                      <span>${estimatedTax.toFixed(2)}</span>
                    </div>
                    <div className="flex justify-between text-base font-bold text-[#141414] pt-2 border-t border-[#E7E2D8]">
                      <span>Total Due</span>
                      <span>${grandTotal.toFixed(2)}</span>
                    </div>
                  </div>
                </div>
              </div>
            )}

            {/* STEP 2: ENTERPRISE PAYMENT GATEWAY */}
            {checkoutStep === 'payment' && (
              <div className="grid grid-cols-1 lg:grid-cols-5">
                <form
                  onSubmit={handleProcessPayment}
                  className="lg:col-span-3 p-6 sm:p-8 space-y-6"
                >
                  <div className="flex items-center justify-between">
                    <h3 className="font-serif text-2xl text-[#141414]">Payment Gateway</h3>
                    <button
                      type="button"
                      onClick={() => setCheckoutStep('shipping')}
                      className="text-xs text-stone-500 underline hover:text-[#141414]"
                    >
                      Edit Shipping
                    </button>
                  </div>

                  {/* 4 Payment Gateway Tabs */}
                  <div className="grid grid-cols-2 sm:grid-cols-4 gap-2.5">
                    {[
                      { id: 'card', label: 'Credit Card', icon: CreditCard },
                      { id: 'applepay', label: 'Apple Pay', icon: Wallet },
                      { id: 'gcash', label: 'GCash', icon: Wallet },
                      { id: 'klarna', label: 'Klarna 4x', icon: Sparkles }
                    ].map((tab) => {
                      const Icon = tab.icon;
                      const active = paymentMethod === tab.id;
                      return (
                        <button
                          key={tab.id}
                          type="button"
                          onClick={() => {
                            setPaymentMethod(tab.id);
                            setFormErrors({});
                          }}
                          className={`p-3 rounded-xl border text-xs font-semibold flex flex-col items-center justify-center gap-1.5 transition-all ${
                            active
                              ? 'bg-[#141414] text-[#FAF9F6] border-[#141414] shadow-xs'
                              : 'bg-white text-stone-700 border-[#E7E2D8] hover:border-[#C8A97E]'
                          }`}
                        >
                          <Icon className={`w-4 h-4 ${active ? 'text-[#C8A97E]' : ''}`} />
                          <span>{tab.label}</span>
                        </button>
                      );
                    })}
                  </div>

                  {/* CREDIT / DEBIT CARD + LIVE 3D OBSIDIAN & GOLD CARD PREVIEW */}
                  {paymentMethod === 'card' && (
                    <div className="space-y-5">
                      <div className="bg-gradient-to-br from-[#141414] via-[#26231F] to-[#141414] text-white p-5 rounded-2xl shadow-lg border border-[#C8A97E]/50 max-w-sm transition-all">
                        <div className="flex items-center justify-between mb-6">
                          <span className="font-serif text-sm tracking-[0.26em] text-[#E6CFA8]">
                            AURELIA PRIVÉ
                          </span>
                          <span className="px-2.5 py-0.5 rounded bg-white/10 text-[10px] font-mono font-bold text-[#C8A97E]">
                            {cardBrand}
                          </span>
                        </div>
                        <div className="font-mono text-lg tracking-widest mb-5">
                          {cardInfo.cardNumber || '•••• •••• •••• ••••'}
                        </div>
                        <div className="flex items-center justify-between text-xs text-stone-300 uppercase">
                          <div>
                            <span className="block text-[9px] text-stone-400">Cardholder</span>
                            <span>{cardInfo.cardName || shippingInfo.fullName || 'YOUR NAME'}</span>
                          </div>
                          <div>
                            <span className="block text-[9px] text-stone-400">Expires</span>
                            <span>{cardInfo.expiry || 'MM/YY'}</span>
                          </div>
                        </div>
                      </div>

                      <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
                        <div className="sm:col-span-2">
                          <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                            Card Number *
                          </label>
                          <input
                            type="text"
                            inputMode="numeric"
                            value={cardInfo.cardNumber}
                            onChange={(e) =>
                              setCardInfo({
                                ...cardInfo,
                                cardNumber: formatCardNumber(e.target.value)
                              })
                            }
                            placeholder="4532 0151 1283 0366"
                            className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] font-mono text-sm focus:outline-none focus:border-[#141414]"
                          />
                          {formErrors.cardNumber && (
                            <p className="text-xs text-rose-600 mt-1">{formErrors.cardNumber}</p>
                          )}
                        </div>

                        <div className="sm:col-span-2">
                          <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                            Cardholder Name *
                          </label>
                          <input
                            type="text"
                            value={cardInfo.cardName}
                            onChange={(e) =>
                              setCardInfo({ ...cardInfo, cardName: e.target.value })
                            }
                            placeholder="Camille Laurent"
                            className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] text-sm focus:outline-none focus:border-[#141414]"
                          />
                          {formErrors.cardName && (
                            <p className="text-xs text-rose-600 mt-1">{formErrors.cardName}</p>
                          )}
                        </div>

                        <div>
                          <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                            Expiry (MM/YY) *
                          </label>
                          <input
                            type="text"
                            inputMode="numeric"
                            value={cardInfo.expiry}
                            onChange={(e) =>
                              setCardInfo({
                                ...cardInfo,
                                expiry: formatExpiry(e.target.value)
                              })
                            }
                            placeholder="09/29"
                            className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] font-mono text-sm focus:outline-none focus:border-[#141414]"
                          />
                          {formErrors.expiry && (
                            <p className="text-xs text-rose-600 mt-1">{formErrors.expiry}</p>
                          )}
                        </div>

                        <div>
                          <label className="block text-xs font-semibold uppercase tracking-wider text-stone-600 mb-1.5">
                            Security Code (CVC) *
                          </label>
                          <input
                            type="password"
                            inputMode="numeric"
                            maxLength={4}
                            value={cardInfo.cvc}
                            onChange={(e) =>
                              setCardInfo({
                                ...cardInfo,
                                cvc: e.target.value.replace(/\D/g, '').slice(0, 4)
                              })
                            }
                            placeholder="•••"
                            className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] font-mono text-sm focus:outline-none focus:border-[#141414]"
                          />
                          {formErrors.cvc && (
                            <p className="text-xs text-rose-600 mt-1">{formErrors.cvc}</p>
                          )}
                        </div>
                      </div>
                    </div>
                  )}

                  {/* APPLE PAY EXPRESS */}
                  {paymentMethod === 'applepay' && (
                    <div className="p-6 rounded-2xl bg-[#FAF9F6] border border-[#E7E2D8] text-center space-y-2.5">
                      <p className="text-sm font-semibold text-[#141414]">
                        Express Biometric Checkout with Apple Pay
                      </p>
                      <p className="text-xs text-stone-500 max-w-sm mx-auto">
                        Authorize instantly via Touch ID or Face ID with tokenized card protection.
                      </p>
                    </div>
                  )}

                  {/* GCASH DIGITAL WALLET */}
                  {paymentMethod === 'gcash' && (
                    <div className="p-6 rounded-2xl bg-[#FAF9F6] border border-[#E7E2D8] space-y-3">
                      <label className="block text-xs font-semibold uppercase tracking-wider text-stone-700">
                        GCash Registered Mobile Number *
                      </label>
                      <input
                        type="tel"
                        value={walletHandle}
                        onChange={(e) => setWalletHandle(e.target.value)}
                        placeholder="+63 917 555 0199"
                        className="w-full px-4 py-2.5 rounded-xl border border-[#E7E2D8] bg-white text-sm focus:outline-none focus:border-[#141414]"
                      />
                      {formErrors.walletHandle && (
                        <p className="text-xs text-rose-600">{formErrors.walletHandle}</p>
                      )}
                      <p className="text-xs text-stone-500">
                        Instant GCash QR &amp; OTP verification will complete upon authorization.
                      </p>
                    </div>
                  )}

                  {/* KLARNA 4x INSTALLMENTS */}
                  {paymentMethod === 'klarna' && (
                    <div className="p-5 rounded-2xl bg-[#FAF9F6] border border-[#E7E2D8] space-y-3 text-xs">
                      <div className="flex items-center justify-between font-semibold text-[#141414]">
                        <span>4 Interest-Free Payments (0% APR)</span>
                        <span>${(grandTotal / 4).toFixed(2)} / installment</span>
                      </div>
                      <div className="grid grid-cols-4 gap-2 text-center font-mono text-[11px]">
                        {['Today', '2 Wks', '4 Wks', '6 Wks'].map((label, idx) => (
                          <div
                            key={label}
                            className={`p-2 rounded-lg border ${
                              idx === 0
                                ? 'bg-[#141414] text-white border-[#141414]'
                                : 'bg-white text-stone-700 border-[#E7E2D8]'
                            }`}
                          >
                            <div className="font-bold">${(grandTotal / 4).toFixed(2)}</div>
                            <div className="text-[10px] opacity-75">{label}</div>
                          </div>
                        ))}
                      </div>
                    </div>
                  )}

                  {formErrors.payment && (
                    <p className="text-xs text-rose-600 bg-rose-50 border border-rose-200 rounded-lg px-3 py-2">
                      {formErrors.payment}
                    </p>
                  )}

                  <button
                    type="submit"
                    className="w-full py-4 bg-[#141414] hover:bg-stone-800 text-[#FAF9F6] rounded-xl text-xs uppercase tracking-[0.18em] font-semibold transition-all flex items-center justify-center gap-2 shadow-lg"
                  >
                    <Lock className="w-4 h-4 text-[#C8A97E]" />
                    <span>Authorize &amp; Pay ${grandTotal.toFixed(2)}</span>
                  </button>
                </form>

                {/* Delivery & Total Recap */}
                <div className="lg:col-span-2 bg-[#FAF9F6] p-6 sm:p-8 border-t lg:border-t-0 lg:border-l border-[#E7E2D8] flex flex-col justify-between space-y-6">
                  <div className="space-y-4">
                    <h4 className="font-serif text-lg font-medium text-[#141414]">
                      Delivery &amp; Total
                    </h4>
                    <div className="p-4 rounded-xl bg-white border border-[#E7E2D8] text-xs space-y-1">
                      <p className="font-bold text-[#141414]">{shippingInfo.fullName}</p>
                      <p className="text-stone-600">{shippingInfo.address}</p>
                      <p className="text-stone-600">
                        {shippingInfo.city}, {shippingInfo.postalCode} ({shippingInfo.country})
                      </p>
                      <p className="text-stone-400 pt-1">{shippingInfo.email}</p>
                    </div>
                  </div>

                  <div className="space-y-2 text-xs pt-4 border-t border-[#E7E2D8]">
                    <div className="flex justify-between text-stone-600">
                      <span>Subtotal</span>
                      <span>${subtotal.toFixed(2)}</span>
                    </div>
                    {discountAmount > 0 && (
                      <div className="flex justify-between text-emerald-700 font-semibold">
                        <span>Privilege ({appliedPromo.code})</span>
                        <span>-${discountAmount.toFixed(2)}</span>
                      </div>
                    )}
                    <div className="flex justify-between text-stone-600">
                      <span>Courier</span>
                      <span>
                        {shippingCost === 0 ? 'Complimentary' : `$${shippingCost.toFixed(2)}`}
                      </span>
                    </div>
                    <div className="flex justify-between text-stone-600">
                      <span>Tax</span>
                      <span>${estimatedTax.toFixed(2)}</span>
                    </div>
                    <div className="flex justify-between text-base font-bold text-[#141414] pt-2 border-t border-[#E7E2D8]">
                      <span>Total Charge</span>
                      <span>${grandTotal.toFixed(2)}</span>
                    </div>
                  </div>
                </div>
              </div>
            )}

            {/* STEP 3: PROCESSING SETTLEMENT */}
            {checkoutStep === 'processing' && (
              <div className="p-16 text-center space-y-4">
                <div className="w-12 h-12 border-4 border-[#E7E2D8] border-t-[#C8A97E] rounded-full animate-spin mx-auto" />
                <h3 className="font-serif text-2xl text-[#141414]">
                  Authorizing Encrypted Settlement...
                </h3>
                <p className="text-xs text-stone-500 max-w-md mx-auto">
                  Securing 256-bit TLS verification with your acquiring bank. Please do not close this window.
                </p>
              </div>
            )}

            {/* STEP 4: ITEMIZED ORDER CONFIRMATION RECEIPT */}
            {checkoutStep === 'confirmation' && lastOrderSummary && (
              <div className="p-8 sm:p-12 max-w-2xl mx-auto text-center space-y-6">
                <div className="w-16 h-16 rounded-full bg-[#FAF9F6] border-2 border-[#C8A97E] text-[#141414] flex items-center justify-center mx-auto">
                  <CheckCircle2 className="w-8 h-8 text-[#9B7B4F]" />
                </div>

                <div>
                  <span className="text-xs uppercase tracking-[0.24em] text-[#9B7B4F] font-semibold">
                    Payment Confirmed
                  </span>
                  <h3 className="font-serif text-3xl text-[#141414] mt-1">
                    Thank You, {lastOrderSummary.shippingInfo.fullName}
                  </h3>
                  <p className="text-xs sm:text-sm text-stone-500 mt-2">
                    Order <strong className="text-[#141414]">{orderNumber}</strong> is confirmed for{' '}
                    <strong className="text-[#141414]">
                      {lastOrderSummary.deliveryLabel}
                    </strong>
                    .{' '}
                    {lastOrderSummary.confirmationEmailSent ? (
                      <>
                        A confirmation has been emailed to{' '}
                        <strong className="text-[#141414]">{lastOrderSummary.shippingInfo.email}</strong>.
                      </>
                    ) : (
                      'We could not email your confirmation, so please save your order number.'
                    )}
                  </p>
                </div>

                {/* Official Receipt Box */}
                <div className="bg-[#FAF9F6] border border-[#E7E2D8] rounded-2xl p-6 text-left space-y-4">
                  <div className="flex flex-wrap items-center justify-between gap-2 text-[11px] font-mono text-stone-500 pb-3 border-b border-[#E7E2D8]">
                    <span>ORDER REF: {orderNumber}</span>
                    <span>SETTLED VIA {lastOrderSummary.paymentLabel}</span>
                  </div>

                  <div className="space-y-3">
                    {lastOrderSummary.items.map((item) => (
                      <div
                        key={item.cartItemId}
                        className="flex items-center justify-between text-sm"
                      >
                        <div>
                          <span className="font-medium text-[#141414]">
                            {item.product.title}
                          </span>
                          <span className="text-xs text-stone-500 block">
                            {item.product.department} • Size {item.size} • {item.color.name} ×{' '}
                            {item.quantity}
                          </span>
                        </div>
                        <span className="font-bold text-[#141414]">
                          ${(item.product.price * item.quantity).toFixed(2)}
                        </span>
                      </div>
                    ))}
                  </div>

                  <div className="pt-3 border-t border-[#E7E2D8] space-y-1.5 text-xs">
                    <div className="flex justify-between text-stone-600">
                      <span>Subtotal</span>
                      <span>${lastOrderSummary.subtotal.toFixed(2)}</span>
                    </div>
                    {lastOrderSummary.discountAmount > 0 && (
                      <div className="flex justify-between text-emerald-700 font-semibold">
                        <span>Discount</span>
                        <span>-${lastOrderSummary.discountAmount.toFixed(2)}</span>
                      </div>
                    )}
                    <div className="flex justify-between text-stone-600">
                      <span>Shipping</span>
                      <span>
                        {lastOrderSummary.shippingCost === 0
                          ? 'Complimentary'
                          : `$${lastOrderSummary.shippingCost.toFixed(2)}`}
                      </span>
                    </div>
                    <div className="flex justify-between text-stone-600">
                      <span>Tax</span>
                      <span>${lastOrderSummary.estimatedTax.toFixed(2)}</span>
                    </div>
                    <div className="flex justify-between text-base font-bold text-[#141414] pt-2 border-t border-[#E7E2D8]">
                      <span>Total Paid</span>
                      <span>${lastOrderSummary.grandTotal.toFixed(2)}</span>
                    </div>
                  </div>
                </div>

                <button
                  type="button"
                  onClick={() => setIsCheckoutOpen(false)}
                  className="px-8 py-3.5 bg-[#141414] hover:bg-stone-800 text-[#FAF9F6] rounded-full text-xs uppercase tracking-[0.18em] font-semibold transition-all"
                >
                  Continue Shopping
                </button>
              </div>
            )}
          </div>
        </div>
      )}

      {/* =====================================================================
          TOAST CONFIRMATION NOTIFICATION
      ===================================================================== */}
      {toast && (
        <div className="fixed bottom-5 right-5 z-50 bg-[#141414] text-[#FAF9F6] px-5 py-3.5 rounded-2xl shadow-2xl border border-[#C8A97E]/40 flex items-center gap-3.5 max-w-sm">
          <div className="w-7 h-7 rounded-full bg-[#C8A97E]/20 text-[#C8A97E] flex items-center justify-center shrink-0">
            {toast.isError ? <X className="w-4 h-4" /> : <Check className="w-4 h-4" />}
          </div>
          <div className="min-w-0 flex-1">
            <p className="text-xs font-semibold text-white truncate">{toast.message}</p>
            {toast.subtext && (
              <p className="text-[11px] text-stone-400 truncate">{toast.subtext}</p>
            )}
          </div>
          <button
            type="button"
            onClick={() => {
              setToast(null);
              setIsCartOpen(true);
            }}
            className="text-xs font-semibold text-[#C8A97E] hover:underline shrink-0"
          >
            View Bag
          </button>
        </div>
      )}
    </div>
  );
}
