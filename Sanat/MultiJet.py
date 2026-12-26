"""Atolye.py ile çalışır. Konumlar Unity metre, geometri kendi pivotuna göre yerel."""
import json

def multijet():
    parts = {}
    station = ''
    alloy, iron, rubber, coal = '99ACB4+', '4B6570+', '18232C', '2B3946'
    silver, brass, copper = 'DBE8E9+', 'EAB459+', 'C5713B+'
    ice, lime, pink = 'C1F4F4+', '66E1B6', 'F4457E'
    deep, mint = '104552', '3CB9AB'
    def part(name, p, grey=.52, parent='', hidden=False, tactile=False):
        assert name not in parts and name.isascii() and (not parent or parent in parts)
        parts[name] = dict(name=name, station=station, parent=parent,
                           pos=dict(zip('xyz', p)), grey=grey, hidden=hidden, tactile=tactile)
        group('MJ_'+name, p)

    def disk(c,p,r,h,axis=Y,n=16,d=0,top=None):
        # Round the rims, not the longitudinal edges of an already round cylinder.
        if d and n>=12:
            b=bmesh.new()
            bmesh.ops.create_cone(b,cap_ends=True,segments=n,radius1=r,radius2=r if top is None else top,depth=h)
            rims=[e for e in b.edges if abs(e.verts[0].co.z-e.verts[1].co.z)<1e-6]
            bmesh.ops.bevel(b,geom=rims,offset=d,segments=3,affect='EDGES',clamp_overlap=True)
            return obj(b,c,p,V((0,0,1)).rotation_difference(P(axis).normalized()),True)
        return cyl(c,p,r,h,axis,d,n,top)
    def bolt(p,r=.013,c=silver,axis=Y):
        disk(c,p,r,.014,axis,6,.0016)
    def hoop(c,p,r,w,axis=Y,n=16):
        ring(c,p,r,w,axis,n)
    def text3(s,p,size,c=cream,ang=0):
        o=label(s,p,size,c,'up',ang)
        o.data.resolution_u=2
    def bar(c,a,b,r,n=10):
        v=V(b)-V(a)
        disk(c,(V(a)+V(b))*.5,r,v.length,v,n)
    def hose(c,points,r,n=10):
        # Corner cutting followed by parallel transport keeps elbows round.
        pts=list(map(V,points))
        for _ in range(2):
            pts=[pts[0]]+[a.lerp(b,u) for a,b in zip(pts,pts[1:]) for u in (.25,.75)]+[pts[-1]]
        b=bmesh.new()
        axis=None
        for i,p in enumerate(pts):
            t=P(pts[min(i+1,len(pts)-1)]-pts[max(0,i-1)]).normalized()
            axis=(axis-t*axis.dot(t)).normalized() if axis else t.orthogonal().normalized()
            row=[b.verts.new(P(p)+Quaternion(t,j*2*pi/n)@axis*r) for j in range(n)]
            if i:
                for j in range(n): b.faces.new([prev[j-1],prev[j],row[j],row[j-1]])
            else: b.faces.new(row)
            prev=row
        b.faces.new(row)
        bmesh.ops.recalc_face_normals(b,faces=list(b.faces))
        obj(b,c,(0,0,0))
    def knurl(c,r,h,count=12):
        disk(c,(0,h/2,0),r,h,Y,24,.004)
        for a in range(count):
            t=2*pi*a/count
            box(c,(r*sin(t),h/2,r*cos(t)),(.012,h*.76,.008),0,rot(Y,t*180/pi))
    def arrow(x,y,z,c=cream):
        box(c,(x,y,z),(.008,.003,.045),0)
        for s in (-1,1):
            box(c,(x+s*.008,y,z+.015),(.007,.003,.025),0,rot(Y,-s*45))
    def fuse(i):
        color=(red,blue,yellow,'43C986')[i]
        box(color,(0,0,0),(.042,.036,.029),.004)
        for s in (-1,1): box(silver,(s*.011,-.026,0),(.008,.020,.007),0)
        for j in range(i+1): disk(cream,((j-i*.5)*.009,.019,0),.0034,.004,Y,8)
    def washer(i):
        hoop(copper,(0,0,0),.023,.004+i*.0013)
        for j in range(i+1):
            a=(j-i*.5)*.82
            box(brass,(.029*sin(a),0,.029*cos(a)),(.009,.012,.013),0,rot(Y,a*180/pi))
    def injector():
        disk(iron,(0,.015,0),.012,.060)
        disk(silver,(0,.065,0),.022,.084,Y,12,.003)
        disk(iron,(0,.094,0),.028,.023,Y,6)
        disk(rubber,(0,.117,0),.024,.026)
        box(coal,(0,.136,0),(.052,.034,.045),.007)
    def plug(color):
        disk(iron,(0,.003,0),.008,.064)
        disk(alloy,(0,.044,0),.014,.044)
        disk(silver,(0,.065,0),.021,.024,Y,6,.002)
        disk(color,(0,.083,0),.017,.015)
        disk(brass,(0,.099,0),.009,.021)
    def cartridge(color):
        disk(color,(0,0,0),.048,.094)
        for i in range(18):
            t=2*pi*i/18
            box(color,(.049*sin(t),0,.049*cos(t)),(.009,.091,.012),0,rot(Y,i*20))
        for s in (-1,1): disk(coal,(0,s*.049,0),.056,.009)
        disk(iron,(0,.055,0),.023,.006)
        disk(rubber,(0,.059,0),.014,.005)
    def panel(color,scale):
        box(rubber,(0,0,0),(.31*scale,.036,.304*scale),.009)
        for i in range(16):
            box(color,((i-7.5)*.017*scale,.020,0),(.014*scale,.022,.252*scale),.002)
        box(coal,(0,.033,0),(.046,.006,.075),.002)
        arrow(0,.037,0)
    def valve():
        box(alloy,(0,.014,0),(.206,.03,.106),.014)
        disk(silver,(0,.049,0),.066,.065,Y,16,.006)
        disk(iron,(0,.082,0),.071,.018)
        disk(coal,(0,.125,0),.054,.072,Y,16,.007)
        disk(rubber,(0,.158,0),.041,.012)
        disk(iron,(0,.045,-.062),.037,.054,Z)
        hoop(silver,(0,.045,-.09),.036,.006,Z)
    def gasket():
        hoop(silver,(0,0,0),.055,.006)
        for s in (-1,1):
            box(alloy,(s*.066,0,0),(.032,.009,.022),0)
            hoop(silver,(s*.086,0,0),.014,.005,Y,10)

    station='ENG-01'
    part('MotorGovde',(0,.56,.06),.37)
    box(iron,(0,-.12,0),(.62,.28,.41),.024)
    box(alloy,(0,.068,0),(.706,.286,.46),.025)
    for j in range(4):
        box(iron,(0,j*.047-.037,0),(.72,.022,.474),.005)
    box(rubber,(0,.216,0),(.71,.026,.47),.01)
    box(iron,(0,.241,0),(.696,.046,.464),.016)
    box(coal,(-.063,.267,.08),(.525,.032,.187),.012)
    for x in (-.319,.319):
        for z in (-.189,.19): bolt((x,.27,z))
    for i in range(4):
        x=-.24+i*.12
        disk(alloy,(x,.276,.08),.045,.046)
        disk(iron,(x,.267,-.127),.036,.042)
        hose(iron,[(x,.165,-.201),(x,.175,-.256),(x,.109,-.324),(x,0,-.33)],.042)
    box(iron,(0,.11,.342),(.64,.155,.195),.024)
    for j in range(5):
        box(alloy,(.10+j*.039,.189,.337),(.015,.014,.165),.003)
    # Bridged acoustic cover leaves the injector row visible through the cutout.
    part('MotorUstKapak',(0,.86,.06),.43)
    box(coal,(0,.047,.195),(.678,.114,.146),.024)
    box(rubber,(-.059,.006,-.025),(.516,.036,.027),.009)
    for x in (-.315,.19):
        box(coal,(x,.021,.056),(.05,.07,.187),.016)
    box(rubber,(0,.102,.196),(.63,.012,.096),.006)
    box(red,(-.244,.11,.196),(.012,.005,.077),.001)
    for i in range(4):
        box(iron,(.19+.026*i,.111,.196),(.012,.008,.069),.002,rot(Y,15))
    for x,z,h in [(-.304,.213,.106),(.30,.213,.106),(-.314,.015,.057)]:
        disk(rubber,(x,h,z),.021,.015)
        bolt((x,h+.008,z),.011,alloy)
    text3('1.3 D-Jet',(-.050,.11,.194),.066,silver)
    text3('16V',(.116,.11,.194),.034,red)

    station='ENG-02'
    part('EgrTaban',(-.18,.81,.456),.46)
    disk(iron,(0,-.034,0),.083,.145)
    box(iron,(0,.026,0),(.218,.036,.122),.012)
    hose(alloy,[(.038,0,0),(.15,0,0),(.19,0,-.044),(.19,-.10,-.09)],.033)
    part('EgrConta',(-.18,.858,.456),.78)
    gasket()
    part('EgrValf',(-.18,.864,.456),.67)
    valve()
    part('EgrKurum',(-.18,.909,.365),.33,'EgrValf')
    disk('453C38',(0,0,0),.029,.004,Z)
    for i in range(2):
        part('EgrCivata'+str(i+1),(-.266+.172*i,.904,.456),.9)
        bolt((0,0,0),.019)
        disk(steel,(0,-.038,0),.011,.064)
    part('EgrSoket',(-.128,.99,.456),.79)
    box(rubber,(.019,0,0),(.058,.05,.063),.007)
    box(orange,(.02,.027,0),(.025,.009,.045),.002)
    hose(rubber,[(.04,0,0),(.097,0,0),(.145,-.04,.064),(.29,-.116,.052),(.29,-.25,-.002)],.012)

    station='ENG-03'
    part('CommonRail',(-.06,.907,.063),.61)
    disk(silver,(0,0,0),.018,.464,X,16,.003)
    for s in (-1,1): disk(brass,(s*.223,0,0),.023,.025,X,6)
    box(iron,(0,-.002,.115),(.447,.038,.028),.006)
    for i in range(4):
        x=-.24+i*.12
        hose(alloy,[(x+.025,0,0),(x+.025,.048,0),(x+.06,.048,.026),(x+.06,.012,.075)],.009)
    for i in range(4):
        x=-.24+i*.12
        k=str(i+1)
        part('BakirPul'+k,(x,.862,.14),.8)
        washer(0)
        part('Enjektor'+k,(x,.863,.14),.65)
        injector()
        part('DonusKlips'+k,(x,1.015,.14),.89)
        box(mint,(0,0,0),(.04,.01,.031),.003)
        part('YakitRekor'+k,(x-.035,.911,.064),.88)
        disk(brass,(0,0,0),.022,.03,Y,6,.003)
        part('TestTup'+k,(x+.046,.908,.169),.65)
        for y in (.012,.093): hoop(ice,(0,y,0),.016,.003)
        for s in (-1,1): bar(ice,(s*.016,.012,0),(s*.016,.093,0),.002,6)
        part('YakitSeviye'+k,(x+.046,.918,.169),.42,'TestTup'+k)
        disk('FFA41D+',(0,.027,0),.013,.054)

    station='ENG-04'
    part('BujiHat',(-.06,.907,-.055),.4)
    bar(rubber,(-.205,0,0),(.23,0,0),.01)
    for i in range(4):
        x=-.24+i*.12
        part('KizdirmaBuji'+str(i+1),(x,.831,-.066),.79)
        plug(red)
        part('KizdirmaSapka'+str(i+1),(x,.926,-.066),.55)
        disk(rubber,(0,.011,0),.023,.032,Y,12,.004)
        box(coal,(.016,.016,0),(.062,.025,.031),.005)
        bar(rubber,(.043,.018,0),(.046,-.02,.011),.01)

    station='ENG-05'
    part('YagBogaz',(.275,.92,.126),.39)
    disk(coal,(0,-.025,0),.066,.15)
    disk(rubber,(0,.05,0),.046,.004)
    disk(iron,(0,-.044,-.148),.017,.204)
    part('YagKapak',(.275,.97,.126),.76)
    knurl(rubber,.064,.049)
    box(yellow,(0,.05,0),(.048,.004,.026),.002)
    box(yellow,(0,.05,.019),(.029,.004,.007),0)
    box(yellow,(0,.05,.014),(.006,.004,.012),0)
    box(yellow,(.033,.05,.008),(.03,.004,.008),0,rot(Y,-32))
    hoop(yellow,(-.027,.05,0),.011,.003,Y,10)
    disk(yellow,(.045,.05,-.004),.005,.005)
    part('YagCubuk',(.275,.98,-.022),.92)
    box(silver,(0,-.13,0),(.012,.253,.004),0)
    for y in (-.238,-.204): box(iron,(0,y,0),(.016,.004,.006),0)
    disk(yellow,(0,.004,0),.019,.046)
    hoop(yellow,(0,.05,0),.035,.011,Z,22)
    part('YagFilm',(.275,.76,-.022),.34,'YagCubuk')
    box(brown,(0,-.018,0),(.013,.036,.005),0)

    station='ENG-06'
    part('FiltreGovde',(.259,.76,-.165),.46)
    disk(alloy,(0,-.052,0),.081,.19,Y,18,.009)
    disk(iron,(0,.027,0),.086,.024)
    label('KRS',(0,-.028,-.082),.041,cream).data.resolution_u=2
    part('FiltreKartus',(.259,.844,-.165),.68)
    cartridge('695347')
    part('FiltreOring',(.259,.813,-.165),.87)
    hoop(orange,(0,0,0),.075,.007)
    part('FiltreKapak',(.259,.824,-.165),.58)
    knurl(coal,.077,.083,16)
    disk(rubber,(0,.091,0),.039,.032,Y,6,.004)
    arrow(.05,.085,0)
    text3('27',(0,.108,0),.031,alloy)


    station='ENG-07'
    part('HavaKutuAlt',(-.549,.744,-.074),.39)
    box(coal,(0,-.094,0),(.324,.314,.342),.023)
    box(rubber,(0,.073,0),(.338,.028,.358),.011)
    hose(rubber,[(0,0,-.126),(0,0,-.32),(.12,0,-.352),(.24,0,-.352)],.063)
    part('HavaFiltre',(-.549,.844,-.074),.72)
    panel('736555',1)
    part('HavaKutuKapak',(-.549,.881,.102),.47)
    box(rubber,(0,.012,-.176),(.335,.048,.35),.018)
    box(coal,(0,.039,-.176),(.294,.048,.3),.022)
    for i in range(8):
        box(iron if i==0 else rubber,(-.11+i*.031,.066,-.166),(.014,.017,.194),.005,rot(Y,12))
    for i in range(4):
        x=-.549+(.10 if i%2 else -.10)
        z=-.074+(.17 if i>1 else -.17)
        part('HavaKlips'+str(i+1),(x,.851,z),.88)
        box(alloy,(0,.015,0),(.039,.08,.018),.005)
        box(silver,(0,.054,0),(.042,.012,.051),.004)
    part('MafSensor',(-.55,.747,-.339),.69)
    disk(iron,(0,0,0),.076,.094,Z,20,.005)
    for s in (-1,1): disk(alloy,(0,0,s*.045),.079,.012,Z)
    part('MafFis',(-.55,.813,-.339),.85,'MafSensor')
    box(coal,(0,.017,0),(.106,.05,.062),.008)
    box(mint,(0,.043,0),(.05,.008,.036),.002)
    for s in (-1,1): bolt((s*.043,.044,0),.009)

    station='ENG-08'
    part('AkuGovde',(-.541,.742,.404),.43)
    box(rubber,(0,-.05,0),(.334,.358,.268),.018)
    box(coal,(0,.132,0),(.346,.041,.28),.009)
    box(deep,(0,.155,.049),(.283,.006,.099),.003)
    text3('12V   /   60 Ah',(0,.159,.049),.04,cream)
    for s in (-1,1): disk(alloy,(s*.112,.165,-.059),.023,.045)
    for s in (-1,1):
        x=-.541+s*.112
        part('KutupArti' if s==1 else 'KutupEksi',(x,.91,.345),.8)
        c=red if s==1 else rubber
        box(c,(0,.014,0),(.091,.055,.08),.012)
        bolt((0,.042,.014),.014)
        box(cream,(0,.043,-.018),(.034,.003,.007),0)
        if s==1: box(cream,(0,.043,-.018),(.007,.003,.031),0)
        hose(c,[(s*.032,0,0),(s*.067,0,-.015),(s*.067,-.09,-.13),(s*.048,-.113,-.14)],.012)
    part('Oksit',(-.653,.946,.36),.93)
    for i in range(5):
        ball('A8D7B8',(.019*sin(i*1.4),0,.018*cos(i*1.4)),(.012,.018,.014),n=8)
    part('SigortaKutu',(-.54,.83,.193),.45)
    box(rubber,(0,-.065,0),(.335,.144,.119),.012)
    box(iron,(0,.004,0),(.313,.034,.094),.007)
    for i in range(6):
        part('Sigorta'+str(i+1),(-.665+.05*i,.864,.174),.77,tactile=True)
        fuse(i%4)
    part('SigortaKapak',(-.54,.859,.24),.51)
    box(coal,(0,.057,.019),(.325,.12,.014),.005,rot(X,18))
    box(iron,(0,.096,.022),(.278,.011,.01),.002)

    station='ENG-09'
    part('TurboGovde',(-.065,.687,-.353),.55)
    disk(copper,(.102,0,0),.105,.158,X,18,.01)
    disk(alloy,(-.045,0,0),.116,.138,X,20,.014)
    hoop(silver,(-.102,0,0),.083,.033,X,22)
    disk(iron,(-.155,0,0),.062,.112,X)
    box(alloy,(.125,.115,-.003),(.207,.055,.22),.021)
    for i in range(6):
        for j in range(3):
            disk(iron,(.054+.028*i,.143,-.079+j*.022),.006,.003,Y,8)
    disk(gold,(.123,.144,.032),.049,.003,Y,3)
    text3('!',(.123,.146,.025),.047,rubber)
    part('TurboHortum',(-.263,.74,-.42),.44)
    hose(rubber,[(-.083,0,0),(-.018,0,0),(.003,0,.067),(.083,-.053,.067)],.055,16)
    hose(rubber,[(.146,.034,.046),(.153,.11,.012),(.116,.122,-.068),(-.034,.122,-.068),(-.102,.086,-.048),(-.102,.018,0)],.048,16)
    for i,(x,y,z) in enumerate([(-.118,.832,-.453),(-.317,.86,-.488)]):
        axis=Z if i==0 else X
        part('Kelepce'+str(i+1),(x,y,z),.84)
        disk(alloy,(0,0,0),.052,.029,axis)
        box(silver,(0,.052,0),(.034,.016,.026),.003)
        bolt((0,.062,0),.01,iron)
    part('Yirtik',(-.23,.91,-.488),.85,hidden=True)
    hose(orange,[(-.026,0,.002),(0,0,-.009),(.01,0,.01),(.025,0,0)],.004)

    station='ENG-10'
    part('GenlesmeKap',(.569,.858,.402),.59)
    # A cutaway at the equator lets the liquid show in the opaque game shader.
    disk('E8EBDD',(0,.068,0),.128,.096,Y,24,.009,.069)
    disk('E8EBDD',(0,-.088,0),.079,.065,Y,24,.009,.119)
    for y in (-.055,.02): hoop(cream,(0,y,0),.124,.007,Y,22)
    disk(rubber,(0,.112,0),.056,.026)
    hose(rubber,[(0,-.094,0),(0,-.232,0),(-.13,-.232,-.104),(-.23,-.232,-.104)],.024)
    hose(rubber,[(-.063,.066,0),(-.188,.066,0),(-.236,-.076,.056),(-.339,-.102,.002)],.018)
    part('AntifrizSivi',(.569,.8,.402),.43,'GenlesmeKap')
    disk(pink,(0,.04,0),.122,.084,Y,24,.006,.128)
    for i in range(4):
        ball('FFA4BA',(.055-i*.023,.025+.025*(i%2),-.119),(.012,)*3,n=8)
    part('GenlesmeKapak',(.569,.981,.402),.91)
    knurl(fiat_red,.054,.048)
    disk(yellow,(0,.049,0),.038,.005,Y,3)
    text3('!',(0,.052,0),.036,rubber)
    part('BasincSaat',(.569,.922,.289),.52)
    disk(coal,(0,0,0),.054,.048)
    disk(cream,(0,.026,0),.044,.005)
    for i in range(-3,4):
        disk(red if i>=2 else iron,(.033*sin(i*.5),.03,.033*cos(i*.5)),.003,.003,Y,8)
    part('BasincGosterge',(.569,.954,.289),.84)
    box(red,(0,0,.016),(.006,.004,.04),0)
    disk(rubber,(0,.002,0),.008,.006)

    station='ENG-11'
    part('Radyator',(0,.625,-.677),.4)
    box(rubber,(0,0,0),(1.324,.412,.07),.018)
    for j in range(45):
        box(iron,((j-22)*.028,0,.04),(.012,.35,.012),0)
    box(iron,(0,.203,0),(1.266,.03,.083),.01)
    # Fan faces the service opening at a slight angle.
    q=rot(X,55)
    center=V((.416,.733,-.42))
    axis=P(q@P(Y))
    part('FanCerceve',center,.4,'Radyator')
    hoop(coal,(0,0,0),.154,.014,axis,32)
    for s in (-1,1):
        bar(iron,(0,-.032,-.033),(s*.17,-.062,-.232),.01)
    part('FanPervane',center,.64,'FanCerceve')
    disk(iron,(0,0,0),.041,.042,Y,16,.005)
    for a in range(0,360,60):
        turn=rot(Y,a)
        box(alloy,P(turn@P((0,0,.09))),(.06,.014,.109),.006,turn@rot(Z,23))
    part('Alternator',(.517,.648,-.064),.52)
    disk(alloy,(0,0,0),.118,.232,Z,20,.009)
    for i in range(12):
        t=i*pi/6
        box(iron,(.116*sin(t),.116*cos(t),0),(.027,.009,.134),.002,rot(Z,-30*i))
    wheels=[(.421,.04),(.61,-.124),(.637,.144)]
    part('VKayis',(.53,.809,0),.37)
    # Wrap an equal-radius belt along the outer tangents of the three pulleys.
    belt=[]
    for i,(x,z) in enumerate(wheels):
        a,b=wheels[i-1],wheels[(i+1)%3]
        u=math.atan2(z-a[1],x-a[0])-pi/2
        v=math.atan2(b[1]-z,b[0]-x)-pi/2
        for j in range(9):
            t=u+(v-u)%(2*pi)*j/8
            belt.append((x-.53+.079*cos(t),0,z+.079*sin(t)))
    for a,b in zip(belt,belt[1:]+belt[:1]):
        dx,dz=b[0]-a[0],b[2]-a[2]
        box(rubber,(V(a)+V(b))*.5,(.014,.054,math.hypot(dx,dz)+.003),0,rot(Y,math.degrees(math.atan2(dx,dz))))
    for i,(x,z) in enumerate(wheels):
        part('Kasnak'+str(i+1),(x,.809,z),.63)
        disk(iron,(0,-.064,0),.03,.148)
        disk(alloy,(0,0,0),.075,.063,Y,20,.005)
        disk(coal,(0,.033,0),.061,.009)
        bolt((0,.042,0),.021)
        for j in range(5):
            t=j*pi*.4
            disk(iron,(.044*sin(t),.038,.044*cos(t)),.01,.004,Y,8)


    station='TOOL-01'
    def tray(w,d):
        box(deep,(0,-.022,0),(w,.043,d),.016)
        box('213340',(0,-.002,0),(w-.018,.008,d-.018),.004)
        for s in (-1,1):
            box(mint,(0,.009,s*(d/2-.008)),(w-.012,.023,.014),.005)
            box(mint,(s*(w/2-.008),.009,0),(.014,.023,d-.018),.005)
    part('Tezgah',(0,1.044,-.776),.28)
    tray(1.22,.36)
    for x in (-.389,-.266,-.062,.162,.457):
        box(iron,(x,.004,0),(.006,.011,.298),.002)
    part('Lokma',(-.541,1.073,-.827),.83)
    box(yellow,(0,0,0),(.048,.042,.172),.016)
    box(coal,(0,.016,0),(.035,.014,.123),.006)
    bar(silver,(0,0,.07),(0,0,.16),.015)
    disk(silver,(0,0,.169),.04,.034,Y,16,.006)
    box(iron,(0,.019,.157),(.022,.012,.023),.004,rot(Y,24))
    for i,(mm,r,h) in enumerate([(8,.014,.1),(10,.021,.064),(27,.034,.045)]):
        part('Lokma'+str(mm),(-.446,1.047,-.672-i*.098),.72)
        disk(alloy,(0,h/2,0),r,h,Y,14,.003)
        disk(rubber,(0,h,0),r*.65,.004,Y,6)
        hoop(silver,(0,h*.36,0),r,.002,Y,12)

    station='TOOL-02'
    part('Anahtar17',(-.328,1.058,-.786),.87)
    box(alloy,(0,0,0),(.032,.019,.195),.008)
    hoop(silver,(0,0,-.107),.026,.01)
    hose(silver,[(-.033,0,.128),(-.034,0,.087),(0,0,.067),(.034,0,.087),(.032,0,.128)],.012)
    text3('17',(0,.01,0),.024,rubber,90)
    part('Tornavida',(-.213,1.072,-.838),.68)
    disk(red,(0,0,0),.027,.122,Z,12,.008)
    disk(rubber,(0,0,.06),.021,.02,Z)
    bar(silver,(0,0,.06),(0,0,.178),.008)
    box(alloy,(0,0,.19),(.021,.007,.034),.002)
    part('TelFirca',(-.119,1.061,-.815),.83)
    box(wood,(0,0,0),(.034,.026,.191),.009)
    box('D99858',(0,0,.114),(.063,.026,.105),.007)
    for i in range(8):
        box(brass,(0,.029,.074+.011*i),(.054,.032,.007),0)

    station='TOOL-03'
    part('Avometre',(.021,1.071,-.769),.73)
    box(orange,(0,0,0),(.126,.054,.215),.016)
    box(coal,(0,.024,0),(.11,.016,.189),.008)
    box('BAF2BA!',(0,.034,.056),(.088,.007,.042),.003)
    text3('0.00',(0,.039,.056),.03,deep)
    disk(iron,(0,.039,-.019),.032,.019)
    box(cream,(0,.052,-.019),(.012,.012,.047),.005,rot(Y,32))
    for i,c in enumerate((red,rubber)):
        x=.08+.035*i
        hose(c,[(-.025+i*.05,.03,-.075),(-.025+i*.05,.029,-.142),(x,.005,-.142),(x,0,-.02)],.006)
        disk(c,(x,0,0),.012,.096,Z)
        disk(silver,(x,0,.077),.006,.06,Z,8,0,.001)

    station='TOOL-04'
    part('Stetoskop',(.04,1.045,-1.098),.73)
    disk(mint,(0,0,0),.033,.026)
    bar(silver,(0,0,0),(.198,0,0),.005)
    hose(rubber,[(0,0,0),(-.102,0,0),(-.115,0,.063),(-.164,0,.064)],.009)
    for s in (-1,1):
        hose(alloy,[(-.164,0,.064),(-.22,0,.064+s*.069),(-.28,0,.064+s*.069),(-.28,0,.064+s*.026)],.006)
        disk(rubber,(-.28,0,.064+s*.026),.011,.02,Z)
    part('StetoskopAskisi',(0,1.022,-1.04),.29)
    box(deep,(0,0,0),(.542,.022,.167),.01)
    for x in (-.21,.21):
        box(iron,(x,-.076,.011),(.027,.144,.036),.006)

    station='TOOL-05'
    part('VakumPompa',(.25,1.204,-.713),.69)
    disk(ice,(0,-.092,0),.068,.141,Y,18,.009)
    for y in (-.154,-.028): disk(deep,(0,y,0),.07,.017)
    bar(iron,(0,-.037,0),(0,0,0),.012)
    box(mint,(0,.009,0),(.118,.025,.034),.01)
    hose(alloy,[(.049,-.024,0),(.104,-.017,0),(.114,-.15,-.092),(.124,-.15,-.177),(-.022,-.15,-.17)],.008)
    part('Huni',(.397,1.11,-.704),.89)
    disk(orange,(0,-.028,0),.014,.069)
    disk(orange,(0,.023,0),.014,.066,Y,18,0,.057)
    disk('BF4520',(0,.056,0),.05,.002)
    hoop(orange,(0,.057,0),.057,.005)
    box(orange,(0,.05,-.065),(.029,.011,.043),.004)

    station='TOOL-06'
    part('SpreyKutu',(.528,1.137,-.805),.8)
    disk(mint,(0,0,0),.042,.18,Y,18,.007)
    disk(cream,(0,.014,0),.043,.067)
    disk(alloy,(0,.092,0),.035,.017)
    disk(red,(0,.112,0),.019,.031)
    bar(red,(0,.114,0),(0,.114,.136),.004)
    part('ObdTablet',(.926,1.141,.069),.61)
    box(yellow,(0,0,0),(.221,.064,.322),.022)
    box(rubber,(0,.025,0),(.21,.034,.3),.015)
    box(deep,(0,.043,0),(.168,.006,.257),.003)
    text3('OBD-II',(-.032,.047,0),.047,lime,-90)
    text3('1.3 DJT',(.017,.047,0),.026,cream,-90)
    for i in range(4): box(lime,(.056,.047,-.06+.04*i),(.01,.003,.026),0)
    hose(rubber,[(0,-.006,.141),(0,-.006,.237),(-.096,-.074,.263),(-.19,-.24,.2)],.013)
    part('Mars',(.927,1.179,.306),.88)
    disk(coal,(0,-.006,0),.086,.064,Y,20,.01)
    disk(red,(0,.037,0),.068,.044,Y,20,.008)
    text3('MARŞ',(0,.06,0),.034,cream,-90)

    station='PART-01'
    part('YagTepsi',(.825,1.061,-.565),.31)
    tray(.405,.574)
    for i,(c,grade) in enumerate([(gold,'5W-30'),('2964CA','5W-40'),('21AD75','0W-30')]):
        part('Bidon'+str(i+1),(.859,1.25,-.738+.172*i),.75)
        box(c,(-.04,-.092,0),(.216,.19,.125),.021)
        box(c,(-.097,.003,0),(.101,.066,.124),.014)
        hose(c,[(-.065,.005,0),(-.034,.04,0),(.047,.04,0),(.047,-.026,0)],.019)
        disk(coal,(-.105,.05,0),.035,.034,Y,12,.004)
        box(cream,(-.06,-.09,-.063),(.132,.106,.005),.002)
        label(grade,(-.06,-.09,-.067),.034,deep).data.resolution_u=2
        for j in range(4): box(iron,(.034,-.056-j*.025,-.061),(.023,.009,.006),0)

    station='PART-02'
    part('ParcaTepsi',(-.879,1.069,-.722),.29)
    tray(.526,.459)
    for i in range(3):
        part('YedekPul'+str(i+1),(-1.07+i*.076,1.08,-.887),.8,tactile=True)
        washer(i)
    part('YedekConta',(-.774,1.08,-.871),.84)
    gasket()
    part('YedekEgr',(-.763,1.074,-.568),.66)
    valve()

    station='PART-03'
    for i,c in enumerate([orange,lime]):
        part('YedekKartus'+str(i+1),(-1.062+.128*i,1.13,-.578),.72)
        cartridge(gold)
        part('YedekOring'+str(i+1),(-1.062+.128*i,1.157,-.578),.91,'YedekKartus'+str(i+1))
        hoop(c,(0,0,0),.055,.006)
    part('YedekRaf',(-.94,1.139,.029),.31)
    tray(.38,.423)
    part('YedekHava',(-.94,1.163,.075),.74)
    panel(gold,.88)

    station='PART-04'
    part('YedekKutu',(-1.024,1.074,-.749),.42)
    box(wood,(0,.014,0),(.194,.029,.143),.006)
    for s in (-1,1): box('EDBD79',(s*.088,.04,0),(.009,.061,.14),.003)
    for i,c in enumerate((red,blue)):
        part('YedekBuji'+str(i+1),(-1.076+i*.052,1.126,-.749),.81)
        plug(c)
    part('RevizyonluEnjektor',(-.973,1.118,-.749),.68)
    injector()
    disk(yellow,(0,.152,0),.016,.019)

    station='PART-05'
    part('SilikonDirsek',(-.784,1.119,-.744),.66)
    hose('2273DA',[(-.114,0,-.054),(-.111,0,.04),(-.053,0,.04),(.116,0,.04)],.037,14)
    disk(silver,(-.114,0,-.036),.041,.019,Z)
    disk(silver,(.091,0,.04),.041,.019,X)
    for i in range(4):
        part('YedekSigorta'+str(i+1),(-1.051+i*.071,1.174,-.127),.84,tactile=True)
        fuse(i)

    assert set(v['station'] for v in parts.values()) == {
        f'{s}-{i:02}' for s,n in [('ENG',11),('TOOL',6),('PART',5)] for i in range(1,n+1)}
    # Keep labels out of the monochrome view, even on removable parts.
    for name,info in list(parts.items()):
        key='MJ_'+name
        fonts=[o for o in groups[key] if o.type=='FONT']
        if fonts:
            station=info['station']
            part(name+'Yazi',tuple(info['pos'].values()),parent=name)
            groups['MJ_'+name+'Yazi']=fonts
            groups[key]=[o for o in groups[key] if o.type!='FONT']
    layer=bpy.data.collections.new('MultiJet • Servis')
    bpy.context.scene.collection.children.link(layer)
    stations={}
    pivots={}
    for name,info in parts.items():
        key='MJ_'+name
        assert groups[key], key
        tag=info['station']
        if tag not in stations:
            stations[tag]=bpy.data.collections.new(tag)
            layer.children.link(stations[tag])
        coll=stations[tag]
        pivot=bpy.data.objects.new(name,None)
        pivot.empty_display_size=.028
        coll.objects.link(pivot)
        pivots[name]=pivot
        pivot.location=offsets[key]
        if info['parent']:
            pivot.parent=pivots[info['parent']]
            pivot.location-=offsets['MJ_'+info['parent']]
        if name=='FanPervane': pivot.rotation_euler.x=math.radians(-55)
        for o in groups[key]:
            for collection in list(o.users_collection): collection.objects.unlink(o)
            coll.objects.link(o)
            o.parent=pivot
            if info['hidden']: o.hide_render=True; o.hide_set(True)
    with open(root+'/Usta/Assets/Resources/MultiJet.json','w',encoding='utf8') as f:
        json.dump({'parts':list(parts.values())},f,indent=2)
multijet()

