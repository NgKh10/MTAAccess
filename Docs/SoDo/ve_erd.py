# Vẽ ERD 18 bảng của MTA Access (draw.io + SVG). Chạy: python3 ve_erd.py, kết quả ở /tmp/erd; PNG xuất từ SVG.
import html, json
W=180; HDR=26; LH=15; PAD=6; OY=40
# kind: P=PK, F=FK, PF=PK+FK, R=ma_nd FK->NGUOIDUNG (red), S=status (blue), A=added column (grey), ''=plain
T={
'CAPBAC':('w',[('ma_capbac','P'),('ten_capbac','')]),
'DONVI':('w',[('ma_donvi','P'),('ten_donvi',''),('cap_donvi',''),('donvi_captren','F')]),
'CHUCVU':('w',[('ma_chucvu','P'),('ten_chucvu','')]),
'HOCVIEN':('w',[('ma_hv','P'),('ma_capbac','F'),('ma_chucvu','F'),('ma_donvi','F'),('ten_hv','')]),
'RANGOAI':('g',[('ma_rangoai','P'),('ma_hv','F'),('loai_rangoai',''),('ngay_dk',''),('thoigian_ra',''),('thoigian_vao',''),('diadiem_rn',''),('lydo_rn',''),('ch_c',''),('ch_tieudoan',''),('trangthai_duyet','S'),('ma_nd','R'),('ten_nd','')]),
'TRANHTHU':('g',[('so_giaynp','P'),('ma_hv','F'),('ngaylap',''),('thoigian_nghi',''),('thoigian_traphep',''),('diadiem_tt',''),('lydo_tt',''),('ch_pheduyet',''),('ch_d',''),('thutruong_hv',''),('trangthai_duyet','S'),('ma_nd','R'),('ten_nd','')]),
'CT_THINGOAINGU':('g',[('so_congvan','PF'),('ma_hv','PF'),('thoigian_di',''),('thoigian_ve',''),('diadiem','')]),
'THINGOAINGU':('g',[('so_congvan','P'),('ngay_qd',''),('donvi_denghi','F'),('chihuy_d',''),('thutruong_hocvien',''),('trangthai_duyet','S'),('ma_nd','R'),('ten_nd','')]),
'GIAYRAVAO':('r',[('so_giay','P'),('loaigiay',''),('donvi','F'),('trangthai_giay','S'),('trangthai_tichke','S')]),
'CAPPHATGIAY':('r',[('ma_lancap','P'),('so_giay','F'),('so_giaynp','F'),('ma_rangoai','F'),('nguoicap',''),('thoigian_cap',''),('thoigian_thu','')]),
'LUOTRAVAO':('r',[('ma_luot','P'),('ma_lancap','F'),('so_congvan','F'),('ma_hv','F'),('huongdi',''),('thoigian_ghi',''),('nguoi_ghi',''),('so_phutmuon','')]),
'VIPHAM':('r',[('ma_vipham','P'),('ma_hv','F'),('ma_luotravao','F'),('ten_vipham',''),('mucdo',''),('ngay_ghinhan',''),('ma_nd','R'),('ten_nd','')]),
'NGUOIDUNG':('o',[('ma_nd','P'),('tendangnhap',''),('matkhau',''),('ten_nd',''),('capbac',''),('chucvu',''),('donvi','F'),('tinhtrang','S'),('ma_nhom','FA'),
  ('tendangnhap_chuanhoa','A'),('tem_baomat','A'),('tem_dongbo','A'),('so_lan_sai','A'),('khoa_den','A'),('cho_phep_khoa','A')]),
'NHOMND':('o',[('ma_nhom','P'),('ten_nhom',''),('mota','')]),
'PHANQUYEN':('o',[('ma_quyen','PF'),('ma_nhom','PF')]),
'QUYEN':('o',[('ma_quyen','P'),('ten_quyen',''),('mota','')]),
'LSDANGNHAP':('o',[('ma_lsdn','P'),('thoigiandangnhap',''),('thoigiandangxuat',''),('ma_nd','F')]),
'NHATKYHD':('o',[('ma_nk','P'),('ma_nd','F'),('thoigian',''),('hanhdong',''),('ten_bang',''),('ma_banghi',''),('giatri_cu',''),('giatri_moi',''),('ma_kiemtra','')]),
}
A,B,C,D,E=20,290,560,830,1100
POS={'CAPBAC':(B,20),'DONVI':(C,20),'CHUCVU':(D,20),'HOCVIEN':(C,200),
'RANGOAI':(A,420),'TRANHTHU':(B,420),'CT_THINGOAINGU':(D,420),'THINGOAINGU':(E,420),
'GIAYRAVAO':(A,760),'CAPPHATGIAY':(B,760),'LUOTRAVAO':(C,760),'VIPHAM':(D,760),
'NHOMND':(1450,200),'NGUOIDUNG':(1720,200),'PHANQUYEN':(1450,420),'QUYEN':(1450,600),'LSDANGNHAP':(1990,200),'NHATKYHD':(1990,420)}
COL={'w':('#ffffff','#ffffff','#000000'),'g':('#d5e8d4','#ffffff','#82b366'),'r':('#f8cecc','#ffffff','#b85450'),'o':('#fff2cc','#ffe6cc','#d6b656')}
def H(n): return HDR+PAD+n*LH+PAD
BOX={k:(POS[k][0],POS[k][1]+OY,W,H(len(v[1]))) for k,v in T.items()}
def y(v): return v+OY
EDG=[
('DONVI','DONVI',[(600,y(118)),(600,y(140)),(540,y(140)),(540,y(70)),(560,y(70))]),
('DONVI','HOCVIEN',[(650,y(118)),(650,y(200))]),
('CAPBAC','HOCVIEN',[(380,y(88)),(380,y(240)),(560,y(240))]),
('CHUCVU','HOCVIEN',[(920,y(88)),(920,y(230)),(740,y(230))]),
('DONVI','GIAYRAVAO',[(600,y(20)),(600,y(0)),(8,y(0)),(8,y(800)),(20,y(800))]),
('DONVI','THINGOAINGU',[(700,y(20)),(700,y(-10)),(1300,y(-10)),(1300,y(480)),(1280,y(480))]),
('DONVI','NGUOIDUNG',[(680,y(20)),(680,y(-20)),(1810,y(-20)),(1810,y(200))]),
('HOCVIEN','RANGOAI',[(560,y(290)),(110,y(290)),(110,y(420))]),
('HOCVIEN','TRANHTHU',[(600,y(313)),(600,y(370)),(380,y(370)),(380,y(420))]),
('HOCVIEN','CT_THINGOAINGU',[(700,y(313)),(700,y(370)),(920,y(370)),(920,y(420))]),
('HOCVIEN','LUOTRAVAO',[(650,y(313)),(650,y(760))]),
('HOCVIEN','VIPHAM',[(740,y(250)),(1050,y(250)),(1050,y(800)),(1010,y(800))]),
('THINGOAINGU','CT_THINGOAINGU',[(1100,y(470)),(1010,y(470))]),
('RANGOAI','CAPPHATGIAY',[(110,y(653)),(110,y(720)),(330,y(720)),(330,y(760))]),
('TRANHTHU','CAPPHATGIAY',[(400,y(653)),(400,y(760))]),
('GIAYRAVAO','CAPPHATGIAY',[(200,y(820)),(290,y(820))]),
('CAPPHATGIAY','LUOTRAVAO',[(470,y(820)),(560,y(820))]),
('CT_THINGOAINGU','LUOTRAVAO',[(880,y(533)),(880,y(600)),(700,y(600)),(700,y(760))]),
('LUOTRAVAO','VIPHAM',[(740,y(860)),(830,y(860))]),
('NHOMND','NGUOIDUNG',[(1630,y(240)),(1720,y(240))]),
('NHOMND','PHANQUYEN',[(1540,y(283)),(1540,y(420))]),
('QUYEN','PHANQUYEN',[(1540,y(600)),(1540,y(488))]),
('NGUOIDUNG','LSDANGNHAP',[(1900,y(240)),(1990,y(240))]),
('NGUOIDUNG','NHATKYHD',[(1900,y(450)),(1990,y(450))]),
]
def snap(k,pts,idx,nb):
    x0,y0,w,h=BOX[k];x,yy=pts[idx]
    if abs(yy-(y0+h))<=8 and not (abs(x-x0)<.1 or abs(x-x0-w)<.1):
        ny=y0+h
        if abs(pts[nb][1]-yy)<.1: pts[nb]=(pts[nb][0],ny)
        pts[idx]=(x,ny)
for a,b,pts in EDG:
    snap(a,pts,0,1); snap(b,pts,-1,-2)
# sanity: endpoints on borders
def onb(k,p):
    x0,y0,w,h=BOX[k];x,yy=p
    return (abs(x-x0)<.1 or abs(x-x0-w)<.1) and y0<=yy<=y0+h or (abs(yy-y0)<.1 or abs(yy-y0-h)<.1) and x0<=x<=x0+w
for a,b,pts in EDG:
    assert onb(a,pts[0]),(a,b,'start',BOX[a]); assert onb(b,pts[-1]),(a,b,'end',BOX[b])
LEG=(1450,700+OY)
FW,FH=2200,1000
def fieldhtml(n,k):
    s=html.escape(n)
    if 'P' in k: s='<b>'+s+'</b>'
    if 'F' in k: s='<i>'+s+'</i>'
    if k=='R': s='<i><font color="#cc0000">'+html.escape(n)+'</font></i>'
    if 'A' in k: s='<font color="#8a8a8a">'+s+'</font>'
    if k=='S': s='<font color="#1f7fc4">'+s+'</font>'
    return s
# ---------- drawio
cells=[]; i=2
ids={}
for k,(c,f) in T.items():
    x,yy,w,h=BOX[k]; hf,bf,st=COL[c]; ids[k]=f't_{k}'
    cells.append(f'<mxCell id="t_{k}" value="{k}" style="swimlane;fontStyle=1;align=center;startSize={HDR};html=1;fillColor={hf};swimlaneFillColor={bf};strokeColor={st};fontSize=12;fontFamily=Helvetica;collapsible=0;" vertex="1" parent="1"><mxGeometry x="{x}" y="{yy}" width="{w}" height="{h}" as="geometry"/></mxCell>')
    lab='<br>'.join(fieldhtml(n,kk) for n,kk in f)
    cells.append(f'<mxCell id="f_{k}" value="{html.escape(lab)}" style="text;html=1;align=left;verticalAlign=top;spacingLeft=6;spacingTop=2;fontSize=11;fontFamily=Helvetica;whiteSpace=wrap;overflow=hidden;" vertex="1" parent="t_{k}"><mxGeometry y="{HDR}" width="{w}" height="{h-HDR}" as="geometry"/></mxCell>')
for n,(a,b,pts) in enumerate(EDG):
    xa,ya,wa,ha=BOX[a]; xb,yb,wb,hb=BOX[b]
    s,e=pts[0],pts[-1]
    ex,ey=(s[0]-xa)/wa,(s[1]-ya)/ha; nx,ny=(e[0]-xb)/wb,(e[1]-yb)/hb
    stc='#d6b656' if T[a][0]=='o' and T[b][0]=='o' else '#000000'
    mids=''.join(f'<mxPoint x="{p[0]}" y="{p[1]}"/>' for p in pts[1:-1])
    arr=f'<Array as="points">{mids}</Array>' if mids else ''
    cells.append(f'<mxCell id="e{n}" style="edgeStyle=orthogonalEdgeStyle;rounded=0;html=1;startArrow=none;endArrow=ERmany;endFill=0;strokeColor={stc};exitX={ex:.4f};exitY={ey:.4f};exitDx=0;exitDy=0;entryX={nx:.4f};entryY={ny:.4f};entryDx=0;entryDy=0;" edge="1" parent="1" source="t_{a}" target="t_{b}"><mxGeometry relative="1" as="geometry">{arr}</mxGeometry></mxCell>')
legtxt=('<b>Ký hiệu</b><br><b>in đậm</b>: khóa chính (PK)<br><i>in nghiêng</i>: khóa ngoại (FK)<br><b><i>đậm nghiêng</i></b>: vừa PK vừa FK<br>'
 '<i><font color="#cc0000">đỏ nghiêng</font></i>: ma_nd, FK tới NGUOIDUNG (không vẽ đường để đỡ rối)<br><font color="#1f7fc4">xanh dương</font>: trường trạng thái<br><font color="#8a8a8a">xám</font>: cột thêm vào ERD (ma_nhom và cột kỹ thuật của ASP.NET Core Identity)<br>'
 'Đường nối: đầu chân chim là phía “nhiều”, đầu thẳng là phía “một”.<br>Trắng: danh mục, học viên · Xanh lá: đơn, công văn · Đỏ: giấy, cấp phát, ra vào, vi phạm · Cam: hệ thống')
cells.append(f'<mxCell id="leg" value="{html.escape(legtxt)}" style="text;html=1;align=left;verticalAlign=top;spacing=8;fontSize=11;strokeColor=#999999;fillColor=#ffffff;whiteSpace=wrap;" vertex="1" parent="1"><mxGeometry x="{LEG[0]}" y="{LEG[1]}" width="700" height="170" as="geometry"/></mxCell>')
xml=f'<mxfile host="app.diagrams.net"><diagram id="erd" name="ERD MTA Access"><mxGraphModel dx="1400" dy="900" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="{FW}" pageHeight="{FH}" math="0" shadow="0"><root><mxCell id="0"/><mxCell id="1" parent="0"/>'+''.join(cells)+'</root></mxGraphModel></diagram></mxfile>'
open('/tmp/erd/ERD.drawio','w').write(xml)
# ---------- svg
o=[f'<svg xmlns="http://www.w3.org/2000/svg" width="{FW}" height="{FH}" font-family="Arial,Helvetica,sans-serif"><rect width="100%" height="100%" fill="#fff"/>']
def crow(p,q,col):
    # p=end point on border, q=previous point; foot opens toward the table
    dx,dy=p[0]-q[0],p[1]-q[1]; L=(dx*dx+dy*dy)**.5; dx/=L; dy/=L
    bx,by=p[0]-dx*10,p[1]-dy*10; px,py=-dy,dx
    return ''.join(f'<line x1="{bx}" y1="{by}" x2="{p[0]+px*s*6}" y2="{p[1]+py*s*6}" stroke="{col}" stroke-width="1"/>' for s in (-1,0,1))
for a,b,pts in EDG:
    col='#d6b656' if T[a][0]=='o' and T[b][0]=='o' else '#000'
    o.append(f'<polyline points="{" ".join(f"{x},{yy}" for x,yy in pts)}" fill="none" stroke="{col}" stroke-width="1"/>')
    o.append(crow(pts[-1],pts[-2],col))
for k,(c,f) in T.items():
    x,yy,w,h=BOX[k]; hf,bf,st=COL[c]
    o.append(f'<rect x="{x}" y="{yy}" width="{w}" height="{h}" fill="{bf}" stroke="{st}"/><rect x="{x}" y="{yy}" width="{w}" height="{HDR}" fill="{hf}" stroke="{st}"/>')
    o.append(f'<text x="{x+w/2}" y="{yy+17}" text-anchor="middle" font-size="12" font-weight="bold">{k}</text>')
    for j,(n,kk) in enumerate(f):
        fw=' font-weight="bold"' if 'P' in kk else ''
        fs=' font-style="italic"' if 'F' in kk or kk=='R' else ''
        fc='#cc0000' if kk=='R' else '#1f7fc4' if kk=='S' else '#8a8a8a' if 'A' in kk else '#000'
        o.append(f'<text x="{x+6}" y="{yy+HDR+PAD+11+j*LH}" font-size="11"{fw}{fs} fill="{fc}">{n}</text>')
lx,ly=LEG
o.append(f'<rect x="{lx}" y="{ly}" width="700" height="170" fill="#fff" stroke="#999"/>')
leg=[('Ký hiệu','b','#000'),('in đậm: khóa chính (PK)','b','#000'),('in nghiêng: khóa ngoại (FK)','i','#000'),('đậm nghiêng: vừa PK vừa FK','bi','#000'),
('đỏ nghiêng: ma_nd, FK tới NGUOIDUNG (không vẽ đường để đỡ rối)','i','#cc0000'),('xanh dương: trường trạng thái','','#1f7fc4'),('xám: cột thêm vào ERD (ma_nhom và cột kỹ thuật của ASP.NET Core Identity)','','#8a8a8a'),
('Đường nối: đầu chân chim là phía “nhiều”, đầu thẳng là phía “một”.','','#000'),
('Trắng: danh mục, học viên · Xanh lá: đơn, công văn · Đỏ: giấy, cấp phát, ra vào, vi phạm · Cam: hệ thống','','#000')]
for j,(t,s,cl) in enumerate(leg):
    o.append(f'<text x="{lx+8}" y="{ly+20+j*16}" font-size="11"{" font-weight=\"bold\"" if "b" in s else ""}{" font-style=\"italic\"" if "i" in s else ""} fill="{cl}">{html.escape(t)}</text>')
o.append('</svg>')
open('/tmp/erd/ERD.svg','w').write(''.join(o))
open('/tmp/erd/erd.html','w').write('<html><body style="margin:0">'+''.join(o)+'</body></html>')
print(FW,FH)
