'use strict';

const menuButton = document.querySelector('.menu-toggle');
const navigation = document.querySelector('#navigation');

function setMenu(isOpen) {
  navigation.classList.toggle('is-open', isOpen);
  menuButton.setAttribute('aria-expanded', isOpen);
}

menuButton.addEventListener('click', () => {
  setMenu(menuButton.getAttribute('aria-expanded') !== 'true');
});

document.addEventListener('keydown', (event) => {
  if (event.key === 'Escape' && menuButton.getAttribute('aria-expanded') === 'true') {
    setMenu(false);
    menuButton.focus();
  }
});

const filters = [...document.querySelectorAll('[data-filter]')];
const cards = [...document.querySelectorAll('.product-item')];

function applyFilter(category) {
  for (const button of filters) {
    button.setAttribute('aria-pressed', button.dataset.filter === category);
  }
  for (const card of cards) {
    card.hidden = category !== 'Hamısı' && card.dataset.category !== category;
  }
}

for (const button of filters) {
  button.addEventListener('click', () => applyFilter(button.dataset.filter));
}

const initialFilter = new URLSearchParams(location.search).get('kateqoriya');
if (filters.some((button) => button.dataset.filter === initialFilter)) {
  applyFilter(initialFilter);
}

for (const tablist of document.querySelectorAll('[role="tablist"]')) {
  const tabs = [...tablist.querySelectorAll('[role="tab"]')];
  const vertical = tablist.getAttribute('aria-orientation') === 'vertical';

  function chooseTab(selectedTab) {
    for (const tab of tabs) {
      const isSelected = tab === selectedTab;
      tab.setAttribute('aria-selected', isSelected);
      tab.tabIndex = isSelected ? 0 : -1;
      document.getElementById(tab.getAttribute('aria-controls')).hidden = !isSelected;
    }
  }

  for (const tab of tabs) {
    tab.addEventListener('click', () => chooseTab(tab));
    tab.addEventListener('keydown', (event) => {
      const currentIndex = tabs.indexOf(tab);
      const previousKey = vertical ? 'ArrowUp' : 'ArrowLeft';
      const nextKey = vertical ? 'ArrowDown' : 'ArrowRight';
      const destinations = {
        [previousKey]: (currentIndex + tabs.length - 1) % tabs.length,
        [nextKey]: (currentIndex + 1) % tabs.length,
        Home: 0,
        End: tabs.length - 1,
      };
      if (!Object.hasOwn(destinations, event.key)) return;
      event.preventDefault();
      const target = tabs[destinations[event.key]];
      chooseTab(target);
      target.focus();
    });
  }
}

const config = document.querySelector('#cart-config');
const dialog = document.querySelector('#cart');
const cartItems = document.querySelector('.cart-items');
const siteStatus = document.querySelector('#site-status');

function renderCart(cart) {
  cartItems.replaceChildren();
  for (const item of cart.items) {
    const row = document.createElement('li');
    const label = document.createElement('span');
    label.textContent = item.name + ' × ' + item.quantity;
    const remove = document.createElement('button');
    remove.dataset.remove = item.id;
    remove.textContent = 'Çıxar';
    remove.setAttribute('aria-label', item.name + ' saatını səbətdən çıxar');
    row.append(label, remove);
    cartItems.append(row);
  }
  document.querySelector('.cart-count').textContent = cart.count;
  document.querySelector('.cart-total').textContent = cart.count ? 'Cəmi ' + cart.total + ' ₼' : 'Səbət boşdur.';
}

// Serialize updates so rapid clicks use the cookie returned by the preceding request.
let pending = Promise.resolve();
function updateCart(productId, delta) {
  pending = pending.then(async () => {
    const options = {};
    if (productId) {
      options.method = 'POST';
      options.body = new URLSearchParams({
        productId, delta,
        __RequestVerificationToken: config.querySelector('input').value,
      });
    }
    const response = await fetch(config.dataset.url, options);
    if (!response.ok) throw new Error();
    const cart = await response.json();
    renderCart(cart);
    if (delta === 1) {
      const item = cart.items.find(x => x.id === Number(productId));
      siteStatus.textContent = item.name + ' səbətə əlavə edildi. Say ' + item.quantity + '.';
    } else if (delta === -1) {
      (cartItems.querySelector('[data-remove="' + productId + '"]')
        ?? cartItems.querySelector('button')
        ?? dialog.querySelector('.close-cart')).focus();
    }
  }).catch(() => {
    siteStatus.textContent = 'Səbəti yeniləmək mümkün olmadı.';
    if (dialog.open) document.querySelector('.cart-total').textContent = siteStatus.textContent;
  });
}

document.querySelector('.cart-toggle').addEventListener('click', () => dialog.showModal());
cartItems.addEventListener('click', event => {
  const button = event.target.closest('[data-remove]');
  if (button) updateCart(button.dataset.remove, -1);
});
for (const button of document.querySelectorAll('.add-to-cart')) {
  button.addEventListener('click', () => updateCart(button.dataset.product, 1));
}
window.addEventListener('focus', () => { if (!dialog.open) updateCart(); });
updateCart();

const subscribe = document.querySelector('#subscribe-form');
subscribe?.addEventListener('submit', async event => {
  event.preventDefault();
  const result = document.querySelector('#subscribe-status');
  const button = subscribe.querySelector('button');
  button.disabled = true;
  try {
    const response = await fetch(subscribe.action, { method: 'POST', body: new FormData(subscribe) });
    if (!response.ok) throw new Error();
    subscribe.reset();
    result.textContent = 'Abunəliyiniz təsdiqləndi.';
  } catch {
    result.textContent = 'Abunəlik alınmadı. E-poçt ünvanını yoxlayıb yenidən cəhd edin.';
  } finally {
    button.disabled = false;
  }
});

if (window.jQuery?.fn.owlCarousel) {
  const $ = window.jQuery;
  $('.hero-rotator').addClass('owl-carousel').owlCarousel({
    items: 1, rewind: true, dots: true, autoplay: false,
  });
  $('.reviews').addClass('owl-carousel').owlCarousel({
    items: 1, rewind: true, dots: true, autoHeight: true,
  });
  $('.gallery').addClass('owl-carousel').owlCarousel({
    rewind: true, margin: 2, dots: false,
    responsive: { 0: { items: 2 }, 650: { items: 3 }, 950: { items: 5 } },
  });

  for (const carousel of document.querySelectorAll('.owl-carousel')) {
    const dots = [...carousel.querySelectorAll('.owl-dot')];
    carousel.querySelector('.owl-dots')?.setAttribute('role', 'group');
    dots.forEach((dot, index) => dot.setAttribute('aria-label', 'Slayd ' + (index + 1)));

    function syncCarouselAccessibility() {
      for (const item of carousel.querySelectorAll('.owl-item')) {
        const active = item.classList.contains('active');
        item.inert = !active;
      }
      for (const dot of dots) {
        dot.setAttribute('aria-pressed', dot.classList.contains('active'));
      }
    }

    $(carousel).on('translated.owl.carousel refreshed.owl.carousel', syncCarouselAccessibility);
    syncCarouselAccessibility();
  }
}
