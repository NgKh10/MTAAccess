/* MTA Access - Một số truy vấn kiểm tra nhanh sau khi tạo CSDL (ERD 18 bảng) và nạp dữ liệu mẫu. */
USE [MTAAccess];
GO

-- Số dòng từng bảng
SELECT t.name AS bang, SUM(p.rows) AS so_dong
FROM sys.tables t JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
GROUP BY t.name ORDER BY t.name;

-- Người dùng theo nhóm (không chọn cột mật khẩu)
SELECT nd.tendangnhap, nd.ten_nd, nn.ten_nhom, nd.donvi, nd.tinhtrang
FROM NGUOIDUNG nd JOIN NHOMND nn ON nn.ma_nhom = nd.ma_nhom
ORDER BY nd.ma_nhom, nd.tendangnhap;

-- Quyền của từng nhóm ("Mxx" xem, "MxxC" cập nhật)
SELECT nn.ten_nhom, pq.ma_quyen, q.ten_quyen
FROM PHANQUYEN pq JOIN NHOMND nn ON nn.ma_nhom = pq.ma_nhom JOIN QUYEN q ON q.ma_quyen = pq.ma_quyen
ORDER BY pq.ma_nhom, pq.ma_quyen;

-- Đơn ra ngoài, tranh thủ và người ký từng cấp
SELECT 'RANGOAI' AS bang, CAST(ma_rangoai AS varchar(15)) AS ma_don, ma_hv, thoigian_ra AS di, thoigian_vao AS ve, ch_c AS dai_doi, ch_tieudoan AS tieu_doan, NULL AS hoc_vien, trangthai_duyet
FROM RANGOAI
UNION ALL
SELECT 'TRANHTHU', so_giaynp, ma_hv, thoigian_nghi, thoigian_traphep, ch_pheduyet, ch_d, thutruong_hv, trangthai_duyet
FROM TRANHTHU
ORDER BY di DESC;

-- Lý do không duyệt (lưu trong nhật ký hoạt động)
SELECT thoigian, ten_bang, ma_banghi, giatri_moi
FROM NHATKYHD WHERE hanhdong = N'Không duyệt' ORDER BY thoigian DESC;

-- Học viên đang ở ngoài: lần cấp vé có lượt ra (1) mà chưa có lượt vào (2)
SELECT cp.ma_lancap, cp.so_giay, r.ma_hv, r.thoigian_ghi AS gio_ra
FROM CAPPHATGIAY cp
JOIN LUOTRAVAO r ON r.ma_lancap = cp.ma_lancap AND r.huongdi = 1
WHERE NOT EXISTS (SELECT 1 FROM LUOTRAVAO v WHERE v.ma_lancap = cp.ma_lancap AND v.huongdi = 2);

-- Vé trong tủ của từng đại đội
SELECT donvi, trangthai_giay, COUNT(*) AS so_ve FROM GIAYRAVAO GROUP BY donvi, trangthai_giay ORDER BY donvi, trangthai_giay;
