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
  button.addEventListener('click', () => {
    const category = button.dataset.filter;
    applyFilter(category);
    const url = new URL(location.href);
    if (category === 'Hamısı') url.searchParams.delete('kateqoriya');
    else url.searchParams.set('kateqoriya', category);
    history.replaceState(null, '', url);
    for (const input of document.querySelectorAll('input[name="returnUrl"]')) {
      input.value = url.pathname + url.search;
    }
  });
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

const dialog = document.querySelector('#cart');
document.querySelector('.cart-count').textContent = dialog.dataset.count;
document.querySelector('.cart-toggle').addEventListener('click', () => dialog.showModal());
if (dialog.dataset.open === 'yes') dialog.showModal();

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
