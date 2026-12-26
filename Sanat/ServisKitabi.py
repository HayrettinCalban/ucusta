from pathlib import Path
from reportlab.lib.pagesizes import A4
from reportlab.pdfgen import canvas
from reportlab.pdfbase import pdfmetrics as fonts
from reportlab.pdfbase.ttfonts import TTFont
from reportlab.lib.utils import simpleSplit
from reportlab.lib.colors import HexColor
for name,style in [('R','trebuc'),('B','trebucbd')]:
    fonts.registerFont(TTFont(name,'C:/Windows/Fonts/'+style+'.ttf'))
data=[line.split('\t') for line in Path('ServisKitabi.tsv').read_text(encoding='utf-8-sig').splitlines()]
assert len(data)==10
W,H=A4
c=canvas.Canvas('usta.pdf',pagesize=A4)
c.setTitle('USTA! • Vora Sena 1.3 D-Jet • Servis el kitabı')
c.setAuthor('Üçler Oto')
ink='#143937'; green='#1B6559'; red='#AC4225'; pale='#EBF2EF'; white='#FFFFFF'; yellow='#F9CE64'
def box(x,y,w,h,col):
    c.setFillColor(HexColor(col));c.rect(x,H-y-h,w,h,fill=1,stroke=0)
def t(x,y,s,size=11,color=ink,font='R',right=False):
    c.setFont(font,size);c.setFillColor(HexColor(color))
    (c.drawRightString if right else c.drawString)(x,H-y,s)
def para(y,s,w=501,x=46,size=11,color=ink,font='R'):
    for line in simpleSplit(s,font,size,w):
        t(x,y,line,size,color,font);y+=size+4
    return y
def header(page,label):
    box(44,37,53,23,ink);t(51,53,'USTA!',13,yellow,'B')
    t(109,53,'ÜÇLER OTO    /    '+label,10,green,'B')
    t(551,53,'1.3 D-JET     •     SABİT PDF',10,green,'B',True)
    box(44,74,507,1,ink)
    box(44,781,507,1,ink)
    t(44,800,'Yalnızca oyun içindir. Gerçek araçlarda uygulamayın.',10,ink,'B')
    t(551,800,f'{page:02d}    /    06',10,green,'B',True)
def table(y,rows,h=26):
    for j,row in enumerate(rows):
        box(44,y,507,h,green if j==0 else (pale if j%2 else '#F7F8F4'))
        cells=row.split('|');w=507/len(cells)
        for a,s in enumerate(cells):
            font='B' if j==0 or a==0 else 'R'
            size=min(10.7,(w-16)*10/fonts.stringWidth(s,font,10))
            assert size>=9,(s,size)
            t(54+w*a,y+h/2+3.6,s,size,white if j==0 else ink,font)
        y+=h
    return y
def tab(i,y):
    title,code,step,warning,*rows=data[i]
    ident='tab'+str(i)
    c.bookmarkHorizontalAbsolute(ident,H-y+12)
    c.addOutlineEntry(str(i)+'   '+title,ident)
    box(44,y,34,31,yellow);t(54,y+23,str(i),19,ink,'B')
    t(90,y+23,title,21,ink,'B')
    t(551,y+22,code,11,red,'B',True)
    y=para(y+56,step)+6
    y=table(y,rows,23 if len(rows)>5 else 27)
    y=para(y+22,warning,490,58,10.6,red,'B')
    return y
header(1,'OYUN KILAVUZU')
c.bookmarkPage('tab0');c.addOutlineEntry('0   İş emri ve hızlı indeks','tab0')
t(44,121,'Servis el kitabı',33,ink,'B')
t(45,147,'Vora Sena 1.3 D-Jet     /     Dilsiz rolü için servis defteri',14,green,'B')
t(45,184,'0    İş emri ve hızlı indeks',18,ink,'B')
para(211,data[0][2])
rows=['Sekme|İş|OBD / durum|Sayfa']
for i in range(1,10):
    rows.append(str(i)+'|'+data[i][0]+'|'+data[i][1]+'|'+str(2+(i-1)//2))
table(246,rows,25)
for i in range(1,10):
    c.linkRect('', 'tab'+str(i),(44,H-246-25*(i+1),551,H-246-25*i),relative=0,thickness=0)
t(45,531,'İlk tur',16,ink,'B')
y=para(555,'Tek kişilik servis menüsünde Sabit PDF seç. 2 ile Sağır rolüne geç ve E ile OBD’yi aç. 3 ile Dilsiz rolüne geç, E ile kitabı aç. 0–9, A/D veya tekerlekle sekme seç. Rol değiştirmeden önce kitabı E ile kapat.')
y=para(y+9,'1 ile Kör rolüne geç. Sol tıkla aleti al ve hedefe uygula. Sağ tıkla bırak. Tekerlekle lokmayı değiştir. Bir ses 8 mm, iki ses 10 mm, üç ses 27 mm anlamına gelir.')
box(44,662,507,93,'#FBF0D3')
t(58,686,'Sabit PDF ve dinamik kitap',12,ink,'B')
para(708,'Bu tablolar sabit iş emirleri içindir. Dinamik turda pul, IMA, sigorta ve filtre yönünü oyun içindeki kitaptan doğrula.',472,58)
c.showPage()
for page,i in enumerate([1,3,5,7],2):
    header(page,['DİZEL ÇEKİŞ','KIŞ VE YAĞ BAKIMI','FİLTRELER','ELEKTRİK VE TURBO'][page-2])
    y=tab(i,100)
    print(page,i,y)
    assert y<450
    top=max(418,y+28)
    box(44,top-16,507,1,'#A9C0B7')
    y=tab(i+1,top)
    print(page,i+1,y)
    assert y<777
    c.showPage()
header(6,'SON KONTROL')
y=tab(9,100)
t(44,408,'Senaryo seçimi',18,ink,'B')
table(428,['İş emri|Dakika|Sekmeler','Periyodik bakım|6|5, 4, 6','Dizel çekiş arızası|7|1, 2, 8','Kışlık ağır bakım|7|3, 7, 4','Rastgele usta|8|4 farklı iş ve 9'],25)
t(44,589,'Sıra ve ceza',17,ink,'B')
y=para(615,data[0][3])
para(y+7,'Yanlış alet cezasızdır. Yanlış parça, aşırı tork, taşma veya sıra ihlali bir hata ve 15 saniye kaybettirir. Zaman dolarsa tur sona erer.')
box(44,697,507,59,'#FBF0D3')
para(720,'LAN için aynı sürümü kullanın. Oda sahibi iş emrini ve kitap modunu seçsin. Herkes rolünü seçip hazır olduğunda geri sayım başlar.',480,58,10.8,ink,'B')
c.showPage();c.save()
