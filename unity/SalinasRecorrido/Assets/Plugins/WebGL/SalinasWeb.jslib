mergeInto(LibraryManager.library, {
  SalinasNotificar: function (json) {
    if (typeof window.salinasNotificar === 'function') {
      window.salinasNotificar(JSON.parse(UTF8ToString(json)));
    }
  }
});
