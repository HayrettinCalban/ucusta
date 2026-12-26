# Aydınlatma, panjur, amblemler ve yürüyen aksam

group('06   Ön yüz   /   Optikler ve panjur')
def patch(name,m,pts,k=-1,d=.007,r=0,trim=piano,center=None,depth=None,n=12):
    pts=refine(pts,.021)
    ob=sheet(name,m,pts,lambda a,z:endpt(a,z,k,d),k*Y,center,n)
    rim=[endpt(a,z,k,d) for a,z in pts]
    if depth is not None:
        grid(name+'  •  Kenar',trim,[[endpt(a,z,k,depth) for a,z in pts],rim],Z,cyclic=True)
    if r:tube(name+'  •  Çerçeve',trim,rim,r,True)
    return ob
def line2(name,m,xz,w,d=.012,k=-1):
    tube(name,m,[endpt(a,z,k,d) for a,z in xz],w)
def symmetric(half):
    return half+[(-x,z) for x,z in half[::-1] if abs(x)>.00001]
def lens_disk(name,m,s,a,z,rx,rz,d,edge=0,trim=silver,k=-1):
    pts=[(s*(a+rx*cos(t)),z+rz*sin(t)) for t in span(0,TAU,44)[:-1]]
    patch(name,m,pts,k,d,edge,trim,n=4)
def logo(k,z):
    center=endpt(0,z,k,.017 if k<0 else -.011)
    cyl('Arma  •  Zemin',piano,center,.078,.039,Y*k,.007,6)
    cyl('Arma  •  Dış çerçeve',polish,center+Y*k*.021,.074,.009,Y*k,.004,6)
    cyl('Arma  •  İç çerçeve',steel,center+Y*k*.025,.066,.008,Y*k,.003,6)
    cyl('Arma  •  Mine',badge,center+Y*k*.029,.061,.009,Y*k,.0035,6)
    for sz in sides:
        box('Arma  •  Krom şerit',polish,center+Y*k*.0345+Z*(sz*.033),(.044,.003,.0026),.0007)
    text('VORA  •  Logotip','VORA',center+Y*k*.035,.040,plate,k==1,.084)
def license_plate(k,z):
    p=endpt(0,z,k,.011)
    box('Plakalık',black,p,(.55,.037,.134),.014)
    box('Plaka  •  Alüminyum',plate,p+Y*k*.019,(.521,.009,.111),.004)
    box('Plaka  •  Ülke kodu',blue,p+V((k*.236,k*.024,0)),(.044,.003,.105),.0014)
    text('TR','TR',p+V((k*.236,k*.026,-.027)),.017,plate,k==1,.032)
    text('Plaka  •  34 SNA 13','34 SNA 13',p+V((-k*.022,k*.025,.001)),.073,shadow,k==1,.415)
    for s in sides:cyl('Plaka vidası',steel,p+V((s*.182,k*.026,.046)),.0035,.004,k*Y,n=8)
# Chrome-dotted upper grille
grille=spline(symmetric([(0,.750),(.264,.748),(.475,.739),(.497,.719),(.482,.668),(.455,.598),(.401,.56),(.29,.548),(0,.546)]),6,True)
patch('Panjur  •  Ana ağız',shadow,grille,d=.019,r=.012,trim=piano,depth=-.004,n=18)
line2('Üst krom çıta',polish,spline([(-.499,.735),(-.332,.749),(0,.755),(.332,.749),(.499,.735)],12),.006,.029)
line2('Panjur  •  Alt kemer',polish,spline([(-.492,.709),(-.444,.592),(-.333,.554),(0,.549),(.333,.554),(.444,.592),(.492,.709)],11),.008,.028)
for row in range(5):
    z=.576+.035*row
    for ix in range(-8,9):
        a=.057*(ix+(.5 if row%2 else 0))
        if abs(a)>.377+.021*row or math.hypot(a,z-.646)<.081:continue
        p=endpt(a,z,-1,.023)
        angle=math.atan(.324*a)
        box('Panjur  •  Petek',piano,p,(.052,.013,.023),.005,(0,0,angle))
        box('Panjur  •  Krom bakla',silver,p+V((0,-.006,.002)),(.034,.008,.009),.0034,(0,0,angle))
logo(-1,.648)
# Headlight clusters
for s in sides:
    def lr(pts):return [(s*x,z) for x,z in pts]
    def curve(name,m,pts,w,d=.034,k=-1):
        line2(name,m,spline(lr(pts),7),w,d,k)
    surround=lr([(.481,.718),(.528,.738),(.693,.745),(.821,.74),(.985,.763),(1.02,.763),(.972,.711),(.868,.631),(.809,.606),(.643,.602),(.555,.585),(.51,.604),(.488,.651)])
    patch('Far  •  Conta',black,spline(surround,5,True),d=.014,r=.0055,trim=black,depth=-.004,center=(s*.687,.675))
    inside=lr([(.493,.711),(.534,.728),(.697,.734),(.812,.727),(.977,.748),(.951,.715),(.843,.632),(.782,.616),(.653,.615),(.556,.598),(.519,.614)])
    patch('Far  •  Reflektör',lens,spline(inside,6,True),d=.02,r=.0038,trim=steel,center=(s*.686,.677))
    for a,z,rx,rz in [(.572,.661,.063,.052),(.721,.67,.078,.053)]:
        lens_disk('Far  •  Reflektör çanağı',steel,s,a,z,rx,rz,.025,.0048,polish)
        lens_disk('Far  •  Mercek kasası',piano,s,a,z,rx*.807,rz*.84,.028,.0035,black)
        lens_disk('Far  •  Optik',lens,s,a,z,rx*.62,rz*.706,.031,.0027,silver)
        lens_disk('Far  •  Mercek merkezi',steel,s,a,z,rx*.4,rz*.5,.033)
        lens_disk('Far  •  Parıltı',lamp,s,a-.011,z+.013,.011,.005,.035)
    curve('Far  •  Kaş',polish,[(.494,.718),(.618,.733),(.795,.734),(.974,.754)],.0056,.037)
    curve('Gündüz farı',lamp,[(.51,.688),(.536,.623),(.594,.619),(.67,.627),(.778,.627),(.84,.655),(.917,.707)],.0074,.04)
    for i in range(5):
        a=.831+.0168*i
        curve('Sinyal prizması',amber,[(a,.685+.006*i),(a+.016,.71+.003*i)],.004,.036)
    curve('Far  •  Tampon çizgisi',shadow,[(.89,.645),(.968,.608),(1.047,.591)],.0024,.0025)
    tube('Tampon birleşimi',shadow,[sidept(s,y,z,.002) for y,z in [(-1.92,.591),(-1.859,.573),(-1.781,.557),(-1.621,.544)]],.0024)
# Lower opening, grille bars and fog light sockets
lower=spline(symmetric([(0,.397),(.36,.398),(.463,.374),(.53,.29),(.529,.241),(.418,.224),(0,.219)]),6,True)
patch('Alt hava girişi',black,lower,d=.014,r=.01,trim=piano,depth=-.004)
for i in range(5):
    a=.486-.022*i
    line2('Alt panjur lameli',tub2,[(x,.247+i*.029+.006*(x/a)**2) for x in span(-a,a,52)],.007,.023)
for s in sides:
    pts=[(.513,.398),(.565,.42),(.781,.457),(.869,.461),(.868,.411),(.835,.309),(.784,.256),(.633,.251),(.601,.279)]
    patch('Sis farı  •  Yuva',piano,spline([(s*a,z) for a,z in pts],6,True),d=.015,r=.006,trim=black,depth=-.003,center=(s*.695,.354))
    for row in range(3):
        line2('Sis farı  •  Kanat',tub2,[(s*a,.305+.038*row+.022*(a-.71)) for a in span(.615-.022*row,.815,17)],.006,.021)
    lens_disk('Sis farı  •  Kovan',black,s,.715,.344,.069,.066,.029,.004,piano)
    lens_disk('Sis farı  •  Halka',steel,s,.715,.344,.051,.05,.033,.004,polish)
    lens_disk('Sis farı  •  Lens',lens,s,.715,.344,.042,.041,.034,.004,shadow)
    lens_disk('Sis farı  •  Odak',silver,s,.715,.349,.025,.021,.036)
    line2('Sis farı  •  Krom bıçak',polish,spline([(s*a,z) for a,z in [(.541,.392),(.633,.408),(.783,.435),(.849,.441),(.831,.375)]],6),.007,.03)
    line2('Tampon kıvrımı',inner,spline([(s*a,z) for a,z in [(.474,.426),(.727,.491),(.938,.54),(1.046,.552)]],10),.005,.003)
    lens_disk('Park sensörü',inner,s,.397,.458,.018,.018,.004,.001,steel)
license_plate(-1,.467)
for k in sides:
    grid('Ön lip' if k<0 else 'Arka difüzör',piano,[[endpt(a,z+.027*(abs(a)/1.041)**3,k,d) for z,d in [(.214,-.012),(.201,.01),(.178,.026),(.164,.021),(.159,-.032),(.16,-.078)]] for a in span(-1.041,1.041,125)],k*Y,.003)
    line2('Difüzör kenarı',steel,[(a,.184+.027*(abs(a)/1.041)**3) for a in span(-.93,.93,84)],.003,.026,k)

group('07   Arka yüz   /   Stop ve bagaj')
# Sculpted tailgate, lamps and boomerang light guides
bagaj=[(.347,.534),(.552,.54),(.598,.552),(.611,.57),(.618,.62),(.62,.722),(.613,.875),(.611,.977),(.611,crown(.611,-yfront(.611)))]
line2('Bagaj alt aralığı',shadow,spline([(-x,z) for x,z in bagaj[::-1]]+[(0,.527)]+bagaj,7),.0027,.0027,1)
line2('Bagaj çıtası',polish,[(x,.751-.016*(x/.423)**2) for x in span(-.423,.423,52)],.0067,.013,1)
line2('Tampon üstü',inner,[(x,.495+.014*(x/.913)**2) for x in span(-.913,.913,88)],.005,.001,1)
line2('Bagaj  •  Rüzgâr dudağı',white,[(x,crown(x,-yfront(x))-.019) for x in span(-.717,.717,70)],.012,.005,1)
for s in sides:
    def rear(name,m,pts,w,d=.027):
        line2(name,m,spline([(s*x,z) for x,z in pts],9),w,d,1)
    outline=[(.325,.845),(.391,.892),(.691,.941),(.875,.938),(1.032,.918),(1.016,.841),(.933,.753),(.854,.713),(.744,.702),(.696,.734),(.626,.829),(.435,.814)]
    patch('Stop  •  Lens',red,spline([(s*a,z) for a,z in outline],6,True),1,.017,.006,black,(s*.724,.859),-.004,16)
    rear('Stop  •  Üst kılavuz',led,[(.367,.85),(.501,.892),(.701,.916),(.877,.91),(.988,.898),(.944,.817),(.84,.753),(.764,.742),(.72,.771)],.012,.031)
    rear('Stop  •  İç kılavuz',ruby,[(.418,.849),(.682,.877),(.872,.879),(.892,.841),(.843,.794),(.778,.786)],.014,.027)
    rear('Stop  •  Geri vites',plate,[(.444,.844),(.567,.86),(.672,.863),(.771,.85),(.806,.824)],.01,.034)
    rear('Stop  •  Bagaj kesimi',shadow,[(.614,.932),(.618,.872),(.619,.818)],.003,.044)
    rear('Tampon  •  Kedi gözü',ruby,[(.552,.361),(.703,.369),(.822,.388)],.019,.015)
    rear('Reflektör',red,[(.558,.364),(.703,.372),(.816,.39)],.01,.028)
    for a in [.339,.754]:lens_disk('Park sensörü',inner,s,a,.465,.016,.016,.004,.001,steel,1)
patch('Difüzör',black,spline(symmetric([(0,.316),(.648,.312),(.809,.301),(.887,.249),(.813,.204),(.409,.176),(0,.172)]),6,True),1,.016,.006,piano,depth=-.003)
line2('Arka krom eşik',polish,[(x,.295-.023*(x/.81)**6) for x in span(-.807,.807,81)],.005,.027,1)
for s in sides:
    lens_disk('Egzoz  •  Dış çerçeve',steel,s,.585,.236,.089,.038,.025,.0065,polish,1)
    lens_disk('Egzoz  •  İç ağız',shadow,s,.585,.236,.071,.028,.028,.003,tub,1)
logo(1,.87)
license_plate(1,.639)
for s,t,w in [(1,'S E N A',.178),(-1,'1.3 D-Jet',.172)]:
    p=endpt(s*.464,.68,1,.007)
    ob=text('Bagaj yazısı',t,p,.033 if s==1 else .03,steel,True,w,.08)
    ob.rotation_euler.z=pi-math.atan(s*.152)


wheels=group('08   Yürüyen aksam   /   17 inç')
def wheel(s,y):
    prev=set(wheels.objects)
    tag=('Sol ' if s<0 else 'Sağ ')+('ön' if y<0 else 'arka')
    p=V((s*.772,y,R))
    axis=s*X
    root=pivot(tag+'   |   Tekerlek X',p,.092)
    def pos(a,r,t=0):return p+axis*a+V((0,s*r*sin(t),r*cos(t)))
    def lathe(name,m,profile,orientation=Z,n=80):
        rows=[[pos(u,r,t) for t in span(0,TAU,n)[:-1]] for u,r in profile]
        ob=grid(name,m,rows,cyclic=True)
        pick=max(ob.data.polygons,key=lambda f:f.center.z)
        if pick.normal.z<0:ob.data.flip_normals()
        return ob
    tread=[(-.091,.218),(-.101,.225),(-.108,.247),(-.11,.275),(-.106,.296),(-.098,.309),(-.09,.317),(-.076,.322)]
    for a in [-.054,-.018,.018,.054]:
        tread.extend([(a-.008,.3244),(a-.005,.3244),(a-.003,.316),(a+.003,.316),(a+.005,.3244),(a+.008,.3244)])
    tread.extend([(.076,.322),(.09,.317),(.098,.309),(.106,.296),(.11,.275),(.108,.247),(.101,.225),(.091,.218),(-.091,.218)])
    lathe(tag+'  •  215 / 50 R17',tire,tread,n=96)
    for a,r,w in [(.106,.243,.0024),(.108,.251,.0016),(.106,.294,.0016),(.103,.302,.0013)]:
        ring('Yanak kabartması',tire,pos(a,0),r,w,axis,88)
    # Small shoulder sipes merged into one mesh
    pts=[];fs=[]
    for i in range(68):
        for k in sides:
            samples=[(.061,.325),(.077,.3223),(.089,.318),(.098,.309),(.102,.303)]
            for j,(u,r) in enumerate(samples):
                idx=len(pts)
                for a in sides:pts.append(pos(k*u,r,TAU*i/68+.0065*j+.004*a+.009*k))
                if j:fs.append((idx-2,idx-1,idx+1,idx))
    mesh('Lastik  •  Omuz kanalları',felt,pts,fs)
    lathe('Jant  •  İç çember',steel,[(-.092,.223),(-.092,.203),(.082,.199),(.093,.202),(.101,.213),(.103,.224),(-.092,.223)])
    ring('Jant  •  Parlatılmış çeper',silver,pos(.103,0),.218,.005,axis,80)
    ring('Jant  •  İç çeper',piano,pos(.098,0),.207,.0035,axis,80)
    cyl('Fren diski',steel,pos(.031,0),.164,.02,axis,.0035,56)
    cyl('Porya',tub2,pos(.046,0),.085,.038,axis,.005)
    for r in [.104,.155]:ring('Fren izi',silver,pos(.041,0),r,.001,axis)
    for i in range(22):
        cyl('Disk delikleri',black,pos(.041,.14,TAU*i/22),.0048,.002,axis,n=10)
    cal=box('Fren kaliperi  •  Sabit',ruby,pos(.049,.149,1.79),(.068,.067,.151),.022,(-.206*s,0,0))
    # Five asymmetric forked spokes. Outer faces are machined separately.
    for i in range(5):
        a=TAU*i/5+.155
        def point2(x,y,z):
            return pos(z,x,a)+V((0,s*y*cos(a),-y*sin(a)))
        for k in sides:
            outline=[(.052,-.002),(.086,.000),(.171,.028),(.204,.034),(.209,.056),(.168,.058),(.106,.035),(.047,.029)]
            outline=[(x,h*k+.013*(x-.09)/.12) for x,h in outline]
            chunk('Jant  •  Çatal kol',steel,*[[point2(x,h,z) for x,h in outline] for z in [.058,.101]],.004)
            strip=[(.065,.013),(.14,.025),(.205,.039),(.206,.054),(.161,.05),(.099,.03),(.059,.024)]
            chunk('Jant  •  Kesilmiş yüz',silver,*[[point2(x,h*k+.013*(x-.09)/.12,z) for x,h in strip] for z in [.100,.105]],.0019)
        bolt=pos(.103,.052,a+.62)
        cyl('Bijon yatağı',piano,bolt,.012,.008,axis,.001,20)
        cyl('Bijon',silver,bolt+axis*.005,.0075,.009,axis,.0009,6)
    cyl('Jant  •  Göbek',steel,pos(.081,0),.071,.041,axis,.007,48)
    cyl('Jant  •  Arma',badge,pos(.105,0),.032,.012,axis,.002,40)
    ring('Jant  •  Arma halkası',silver,pos(.111,0),.032,.0025,axis,36)
    name=text('Göbek  •  VORA','VORA',pos(.111,0),.016,plate,False,.044)
    name.rotation_euler.z=s*pi/2
    for ob in set(wheels.objects)-prev-{root,cal}:attach(ob,root)
for side in sides:
    for yc in [-AXLE,AXLE]:wheel(side,yc)
