// MTA Access - các thao tác nhỏ phía trình duyệt. Mọi kiểm tra quyền và dữ liệu đều thực hiện lại ở máy chủ.
(function () {
  'use strict';

  // Hỏi xác nhận trước khi gửi form có thuộc tính data-confirm (xóa, thu hồi, phục hồi...).
  document.addEventListener('submit', function (e) {
    var f = e.target;
    var nut = e.submitter;
    var hoi = (nut && nut.getAttribute('data-confirm')) || f.getAttribute('data-confirm');
    if (hoi && !window.confirm(hoi)) {
      e.preventDefault();
    }
  });

  // Ô "chọn tất cả" trong bảng: data-check-all="ten-nhom" điều khiển các ô data-check="ten-nhom".
  document.addEventListener('change', function (e) {
    var t = e.target;
    var nhom = t.getAttribute && t.getAttribute('data-check-all');
    if (nhom) {
      document.querySelectorAll('input[data-check="' + nhom + '"]').forEach(function (c) {
        if (!c.disabled) { c.checked = t.checked; }
      });
    }
  });

  // Ô chọn tự gửi form (lọc theo đơn vị, theo loại...).
  document.addEventListener('change', function (e) {
    var t = e.target;
    if (t.hasAttribute && t.hasAttribute('data-auto-submit') && t.form) {
      t.form.submit();
    }
  });

  // Thông báo thành công tự ẩn sau vài giây.
  var toast = document.querySelector('.toast[data-tu-an="1"]');
  if (toast) {
    setTimeout(function () { toast.remove(); }, 3500);
  }

  // Trang ra vào cổng: luôn đặt con trỏ vào ô nhập mã để quét/nhập liên tục.
  var oMa = document.querySelector('[data-autofocus]');
  if (oMa) {
    oMa.focus();
    if (oMa.select) { oMa.select(); }
  }

})();

// Dòng gợi ý trên form đơn: cấp duyệt, khung giờ, giới hạn; tranh thủ xác định miền theo tỉnh về.
(function () {
  'use strict';
  var nguon = document.getElementById('goi-y-du-lieu');
  var oLoai = document.getElementById('LoaiChon');
  var oTinh = document.getElementById('MaTinh');
  var hangTinh = document.getElementById('hang-tinh');
  var dong = document.getElementById('goi-y-loai');
  if (!nguon || !oLoai || !dong) { return; }
  var d = JSON.parse(nguon.textContent || '{}');
  var loaiThucTe = function () {
    var v = oLoai.value;
    if (v !== 'TT') { return v; }
    var t = oTinh && oTinh.options[oTinh.selectedIndex];
    return t && /miền nam/.test(t.text) ? 'TT_NAM' : 'TT_BAC';
  };
  var capNhat = function () {
    if (hangTinh) { hangTinh.hidden = oLoai.value !== 'TT'; }
    var l = d.loai && d.loai[loaiThucTe()];
    if (!l) { dong.textContent = ''; return; }
    var t = l.ten + ': cấp duyệt ' + l.cap;
    if (l.khungGio) { t += ', ' + l.khungGio; }
    if (l.gioiHan) { t += ', tối đa ' + l.gioiHan + ' lần/tháng'; }
    dong.textContent = t + '.';
  };
  oLoai.addEventListener('change', capNhat);
  if (oTinh) { oTinh.addEventListener('change', capNhat); }
  capNhat();
})();

// Xét duyệt Đại đội: chọn các đăng ký hệ thống đề nghị duyệt (mức 0).
document.querySelector('[data-chon-de-xuat]')?.addEventListener('click', function () {
  document.querySelectorAll('input[data-de-xuat]').forEach(function (c) { c.checked = c.getAttribute('data-de-xuat') === '0'; });
});
