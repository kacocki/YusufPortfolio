/* ============================================================
   YUSUF PORTFOLIO — site.js
   ============================================================ */

(function () {
  'use strict';

  /* ----------------------------------------------------------
     THEME TOGGLE
     ---------------------------------------------------------- */
  const html = document.documentElement;
  const themeToggle = document.getElementById('theme-toggle');
  const THEME_KEY = 'yh-portfolio-theme';

  function getStoredTheme() {
    return localStorage.getItem(THEME_KEY) || 'dark';
  }

  function setTheme(theme) {
    html.setAttribute('data-theme', theme);
    localStorage.setItem(THEME_KEY, theme);
  }

  // Init theme
  setTheme(getStoredTheme());

  if (themeToggle) {
    themeToggle.addEventListener('click', () => {
      const current = html.getAttribute('data-theme') || 'dark';
      setTheme(current === 'dark' ? 'light' : 'dark');
    });
  }

  /* ----------------------------------------------------------
     NAVIGATION — scroll shadow + active link
     ---------------------------------------------------------- */
  const nav = document.getElementById('main-nav');

  function handleNavScroll() {
    if (window.scrollY > 20) {
      nav?.classList.add('scrolled');
    } else {
      nav?.classList.remove('scrolled');
    }
  }

  window.addEventListener('scroll', handleNavScroll, { passive: true });
  handleNavScroll();

  // Active nav link on scroll (Intersection Observer)
  const sections = document.querySelectorAll('section[id]');
  const navLinks = document.querySelectorAll('.nav-link');

  if (sections.length && navLinks.length) {
    const sectionObserver = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            navLinks.forEach((link) => {
              link.classList.remove('active');
              if (link.getAttribute('href') === `#${entry.target.id}`) {
                link.classList.add('active');
              }
            });
          }
        });
      },
      { rootMargin: '-40% 0px -55% 0px' }
    );

    sections.forEach((s) => sectionObserver.observe(s));
  }

  /* ----------------------------------------------------------
     MOBILE HAMBURGER MENU
     ---------------------------------------------------------- */
  const hamburger = document.getElementById('nav-hamburger');

  // Create mobile nav overlay dynamically
  const mobileOverlay = document.createElement('div');
  mobileOverlay.className = 'mobile-nav-overlay';
  mobileOverlay.setAttribute('role', 'dialog');
  mobileOverlay.setAttribute('aria-modal', 'true');
  mobileOverlay.setAttribute('aria-label', 'Mobile navigation');

  const mobileLinks = [
    { href: '#about', label: 'About' },
    { href: '#skills', label: 'Skills' },
    { href: '#experience', label: 'Experience' },
    { href: '#projects', label: 'Projects' },
    { href: '#contact', label: 'Contact' },
  ];

  mobileLinks.forEach(({ href, label }) => {
    const a = document.createElement('a');
    a.href = href;
    a.textContent = label;
    a.addEventListener('click', closeMobileMenu);
    mobileOverlay.appendChild(a);
  });

  document.body.appendChild(mobileOverlay);

  function openMobileMenu() {
    mobileOverlay.classList.add('open');
    document.body.style.overflow = 'hidden';
    hamburger?.setAttribute('aria-expanded', 'true');
  }

  function closeMobileMenu() {
    mobileOverlay.classList.remove('open');
    document.body.style.overflow = '';
    hamburger?.setAttribute('aria-expanded', 'false');
  }

  hamburger?.addEventListener('click', () => {
    const isOpen = mobileOverlay.classList.contains('open');
    isOpen ? closeMobileMenu() : openMobileMenu();
  });

  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') closeMobileMenu();
  });

  /* ----------------------------------------------------------
     SCROLL-REVEAL (Intersection Observer)
     ---------------------------------------------------------- */
  const revealEls = document.querySelectorAll('.reveal-on-scroll');

  if (revealEls.length) {
    const revealObserver = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add('revealed');
            revealObserver.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.1, rootMargin: '0px 0px -60px 0px' }
    );

    revealEls.forEach((el) => revealObserver.observe(el));
  }

  /* ----------------------------------------------------------
     SKILL BAR ANIMATION
     ---------------------------------------------------------- */
  const skillBars = document.querySelectorAll('.skill-bar-fill');

  if (skillBars.length) {
    const barObserver = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            // Small delay for visual effect
            setTimeout(() => {
              entry.target.classList.add('animated');
            }, 150);
            barObserver.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.3 }
    );

    skillBars.forEach((bar) => barObserver.observe(bar));
  }

  /* ----------------------------------------------------------
     FEATHER ICONS
     ---------------------------------------------------------- */
  // Load Feather Icons from CDN and replace placeholders
  function loadFeatherIcons() {
    const script = document.createElement('script');
    script.src = 'https://unpkg.com/feather-icons/dist/feather.min.js';
    script.onload = () => {
      if (window.feather) {
        window.feather.replace({ 'stroke-width': 1.75 });
      }
    };
    document.head.appendChild(script);
  }

  loadFeatherIcons();

  /* ----------------------------------------------------------
     SMOOTH ANCHOR SCROLL (extra polish for Safari)
     ---------------------------------------------------------- */
  document.querySelectorAll('a[href^="#"]').forEach((anchor) => {
    anchor.addEventListener('click', function (e) {
      const id = this.getAttribute('href').slice(1);
      const target = document.getElementById(id);
      if (target) {
        e.preventDefault();
        target.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }
    });
  });

  /* ----------------------------------------------------------
     ACTIVE NAV LINK STYLES (injected)
     ---------------------------------------------------------- */
  const style = document.createElement('style');
  style.textContent = `
    .nav-link.active {
      color: var(--text-primary) !important;
    }
    .nav-link.active::after {
      width: 100% !important;
    }
  `;
  document.head.appendChild(style);

  /* ----------------------------------------------------------
     COPY EMAIL ON CLICK (contact link UX)
     ---------------------------------------------------------- */
  const emailLink = document.querySelector('.contact-link--email');
  if (emailLink) {
    emailLink.addEventListener('click', (e) => {
      const email = emailLink.querySelector('span')?.textContent?.trim();
      if (email && navigator.clipboard) {
        e.preventDefault();
        navigator.clipboard.writeText(email).then(() => {
          const span = emailLink.querySelector('span');
          if (span) {
            const original = span.textContent;
            span.textContent = 'Copied to clipboard!';
            setTimeout(() => { span.textContent = original; }, 2000);
          }
        }).catch(() => {
          // Fallback: open mailto
          window.location.href = `mailto:${email}`;
        });
      }
    });
  }

})();
