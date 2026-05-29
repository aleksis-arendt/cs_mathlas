(() => {
  const cookieTheme = decodeURIComponent(document.cookie
    .split('; ')
    .find((part) => part.startsWith('mathlas-theme='))
    ?.split('=')[1] || '');
  const savedTheme = localStorage.getItem('mathlas-theme') || cookieTheme;
  const systemTheme = window.matchMedia?.('(prefers-color-scheme: light)').matches ? 'light' : 'dark';
  const theme = savedTheme === 'light' || savedTheme === 'dark' ? savedTheme : systemTheme;

  document.documentElement.dataset.theme = theme;
})();
