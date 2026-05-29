window.mathlas = {
  preferredTheme: null,
  restoringTheme: false,
  readSavedTheme() {
    const cookieTheme = decodeURIComponent(document.cookie
      .split('; ')
      .find((part) => part.startsWith('mathlas-theme='))
      ?.split('=')[1] || '');
    const savedTheme = this.preferredTheme || localStorage.getItem('mathlas-theme') || cookieTheme;

    if (savedTheme === 'light' || savedTheme === 'dark') {
      return savedTheme;
    }

    return window.matchMedia?.('(prefers-color-scheme: light)').matches ? 'light' : 'dark';
  },
  saveTheme(theme) {
    this.preferredTheme = theme;
    localStorage.setItem('mathlas-theme', theme);
    document.cookie = `mathlas-theme=${encodeURIComponent(theme)}; path=/; max-age=31536000; SameSite=Lax`;
  },
  applySavedTheme() {
    const saved = this.readSavedTheme();
    document.documentElement.dataset.theme = saved;
    this.saveTheme(saved);
    this.syncThemeButton();
    document.documentElement.classList.add('mathlas-theme-ready');
  },
  toggleTheme() {
    document.documentElement.classList.add('mathlas-theme-ready');
    const current = document.documentElement.dataset.theme === 'light' ? 'light' : 'dark';
    const next = current === 'dark' ? 'light' : 'dark';
    document.documentElement.dataset.theme = next;
    this.saveTheme(next);
    this.syncThemeButton();
  },
  restoreThemeIfNeeded() {
    const saved = this.readSavedTheme();
    if (document.documentElement.dataset.theme === saved) {
      return;
    }

    this.restoringTheme = true;
    document.documentElement.dataset.theme = saved;
    this.restoringTheme = false;
    this.syncThemeButton();
    document.documentElement.classList.add('mathlas-theme-ready');
  },
  startThemeObserver() {
    if (this.themeObserver) {
      return;
    }

    this.themeObserver = new MutationObserver(() => {
      if (this.restoringTheme) {
        return;
      }

      this.restoreThemeIfNeeded();
    });

    this.themeObserver.observe(document.documentElement, {
      attributes: true,
      attributeFilter: ['data-theme']
    });
  },
  syncThemeButton() {
    const button = document.querySelector('.mathlas-theme-toggle');
    if (!button) {
      return;
    }

    const theme = document.documentElement.dataset.theme === 'light' ? 'light' : 'dark';
    button.setAttribute('aria-label', theme === 'dark' ? 'Switch to light mode' : 'Switch to dark mode');
  },
  renderLatex(root = document) {
    if (!window.katex) {
      window.setTimeout(() => this.renderLatex(root), 25);
      return;
    }

    const scope = root instanceof Element ? root : document;
    const candidates = [];

    if (scope.matches?.('.math-inline, .math-block, .mathlas-subject-card__formula')) {
      candidates.push(scope);
    }

    scope.querySelectorAll('.math-inline, .math-block, .mathlas-subject-card__formula').forEach((element) => {
      candidates.push(element);
    });

    candidates.forEach((element) => {
      if (element.dataset.katexRendered === 'true') {
        return;
      }

      const expression = element.textContent.trim();
      if (!expression) {
        return;
      }

      window.katex.render(expression, element, {
        displayMode: element.classList.contains('math-block'),
        throwOnError: false,
        strict: false,
        trust: false
      });

      element.dataset.katexRendered = 'true';
    });
  },
  startLatexObserver() {
    if (this.latexObserver) {
      return;
    }

    let queued = false;
    const scheduleRender = () => {
      if (queued) {
        return;
      }

      queued = true;
      requestAnimationFrame(() => {
        queued = false;
        this.renderLatex();
      });
    };

    this.latexObserver = new MutationObserver((mutations) => {
      for (const mutation of mutations) {
        if (mutation.type === 'childList' && mutation.addedNodes.length > 0) {
          scheduleRender();
          return;
        }
      }
    });

    this.latexObserver.observe(document.body, {
      childList: true,
      subtree: true
    });
  }
};

window.mathlas.applySavedTheme();
window.mathlas.startThemeObserver();
window.mathlas.renderLatex();
requestAnimationFrame(() => window.mathlas.renderLatex());
window.addEventListener('DOMContentLoaded', () => {
  window.mathlas.startThemeObserver();
  window.mathlas.applySavedTheme();
  window.mathlas.startLatexObserver();
  window.mathlas.renderLatex();
});
window.addEventListener('load', () => {
  window.mathlas.applySavedTheme();
  window.mathlas.renderLatex();
});
window.addEventListener('pageshow', () => {
  window.mathlas.applySavedTheme();
  window.mathlas.renderLatex();
});
document.addEventListener('click', () => window.mathlas.saveTheme(document.documentElement.dataset.theme === 'light' ? 'light' : 'dark'), true);
document.addEventListener('enhancedload', () => {
  window.mathlas.applySavedTheme();
  window.mathlas.renderLatex();
});
document.addEventListener('enhancednavigationend', () => {
  window.mathlas.applySavedTheme();
  window.mathlas.renderLatex();
});
window.addEventListener('popstate', () => window.mathlas.applySavedTheme());
