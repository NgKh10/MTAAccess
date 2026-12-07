// Trang in: tự mở hộp thoại in sau khi tải xong.
(function () {
  'use strict';
  document.querySelector('[data-in]')?.addEventListener('click', function () { window.print(); });
  document.querySelector('[data-dong]')?.addEventListener('click', function () { window.close(); });
  window.addEventListener('load', function () { setTimeout(function () { window.print(); }, 200); });
})();
