(function () {
  var TOKEN_KEY = 'storeadmin_token';

  function applyToken() {
    try {
      var token = window.localStorage.getItem(TOKEN_KEY);
      if (!token) return false;
      if (window.ui && typeof window.ui.preauthorizeApiKey === 'function') {
        window.ui.preauthorizeApiKey('Bearer', token);
        return true;
      }
    } catch (e) {
      /* ignore */
    }
    return false;
  }

  var attempts = 0;
  var timer = setInterval(function () {
    attempts += 1;
    if (applyToken() || attempts > 40) {
      clearInterval(timer);
    }
  }, 250);

  window.addEventListener('load', function () {
    applyToken();
  });
})();
