"""Üçler Oto · sıfırdan parametrik sedan, Blender 5.2. Metre, +Z yukarı, -Y ön."""
import os, sys, math, bpy, bmesh
from math import sin, cos, pi, sqrt, exp, radians, atan2
from mathutils import Vector as V, Matrix, Quaternion
from pathlib import Path

HERE=Path(__file__).resolve().parent
ROOT=HERE.parents[1]
IMAGES=ROOT/'Gorseller'/'Egea'
TEMP=ROOT/'tmp'/'Egea'
for d in (IMAGES,TEMP): d.mkdir(exist_ok=True,parents=True)
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
bpy.ops.wm.read_factory_settings(use_empty=True)
S=bpy.context.scene
S.name='Üçler Oto  •  Vora Sena Sedan'
S.unit_settings.system='METRIC'
S.frame_start=1
S.frame_end=60
S.render.fps=30
Z=V((0,0,1)); X=V((1,0,0)); Y=V((0,1,0))
O=V((0,0,0))
TAU=2*pi
sides=(-1,1)
def span(a,b,n):
    return [a+(b-a)*i/n for i in range(n+1)]
def mix(a,b,t): return a+(b-a)*t
def sat(x):return min(1,max(0,x))
def ease(t):
    t=sat(t)
    return t*t*(3-2*t)
def profile(t,ps):
    if t<=ps[0][0]:return ps[0][1]
    if t>=ps[-1][0]:return ps[-1][1]
    for k in range(len(ps)-1):
        x,y=ps[k]
        xx,yy=ps[k+1]
        if t<=xx:
            a,b=ps[max(0,k-1)]
            c,d=ps[min(len(ps)-1,k+2)]
            u=(t-x)/(xx-x)
            return mix(y,yy,ease(u))+(xx-x)*u*(1-u)*((yy-b)/(xx-a)*(1-u)-(d-y)/(c-x)*u)
def spline(pts,n=5,loop=False):
    pts=[V(p) for p in pts]
    N=len(pts)
    def at(i):return pts[i%N if loop else max(0,min(i,N-1))]
    out=[]
    for i in range(N if loop else N-1):
        a,b,c,d=[at(i+j) for j in (-1,0,1,2)]
        for t in span(0,1,n)[:-1]:
            out.append(b+(c-a)*(.5*t)+(2*a-5*b+4*c-d)*(.5*t*t)+(3*(b-c)+d-a)*(.5*t*t*t))
    if not loop:out.append(pts[-1])
    return out
def linear(c):
    return tuple((int(c[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,)
def finish(name,c,r=.32,m=0,coat=0,glow=0,trans=0):
    a=bpy.data.materials.new(name)
    a.use_nodes=True
    p=a.node_tree.nodes.get('Principled BSDF')
    a.diffuse_color=linear(c)
    a.metallic=m
    a.roughness=r
    for k,v in [('Base Color',linear(c)),('Metallic',m),('Roughness',r),('Coat Weight',coat),('Coat Roughness',.13),('Emission Strength',glow),('Emission Color',linear(c)),('Transmission Weight',trans)]:
        p.inputs[k].default_value=v
    return a
white=finish('01   Sedef  /  Alpin beyazı','EDF1F0',.245,.24,.46)
inner=finish('02   İç sac  /  Sedef','C8D2D5',.36,.27,.2)
shadow=finish('03   Panel aralığı','10161B',.44,.14)
black=finish('04   Vulkanize conta','181D23',.47)
piano=finish('05   Piyano siyahı','10151B',.22,.32,.34)
tub=finish('06   Koyu grafit  /  Elektrostatik','36424C',.39,.34)
tub2=finish('07   Antrasit  /  Şasi','222D36',.43,.29)
polish=finish('08   Krom','D7DFE2',.17,.91,.23)
silver=finish('09   Tornalanmış alüminyum','BBC5CD',.235,.78,.2)
steel=finish('10   Titanyum','616D76',.265,.74,.13)
tire=finish('11   Lastik','17191C',.58)
felt=finish('12   Davlumbaz','11151B',.73)
glass=finish('13   Füme lamine cam','243948',.085,.21,.28,trans=.26)
lens=finish('14   Optik cam','203243',.135,.5,.4)
lamp=finish('15   Gün ışığı','E1F6FF',.16,.23,.36,2.8)
amber=finish('16   Sinyal','FFA126',.19,.35,.4,.42)
red=finish('17   Yakut','A80918',.16,.32,.48,.11)
led=finish('18   Işık kılavuzu','F41B29',.18,.18,.3,1.6)
ruby=finish('19   Stop  /  Bordo','961121',.195,.42,.56)
plate=finish('20   Reflektif','FCFDFA',.32,.18)
blue=finish('21   TR','1149AA',.29,.15)
seat=finish('22   Nappa','282C31',.54)
inlay=finish('23   Mikrofiber','414850',.65)
thread=finish('24   Dikiş','9C9F9C',.54)
badge=finish('25   Arma  /  Lacivert','102B54',.18,.52,.62)
floorMat=finish('Stüdyo  /  Bazalt','384854',.57,.15)
def group(name):
    global col
    col=bpy.data.collections.new(name)
    S.collection.children.link(col)
    return col
def link(name,data=None,mat=None,loc=O):
    ob=bpy.data.objects.new(name,data)
    col.objects.link(ob)
    ob.location=loc
    if mat: data.materials.append(mat)
    return ob
def pivot(name,p,size=.14):
    ob=link(name,loc=p)
    ob.empty_display_type='PLAIN_AXES'
    ob.empty_display_size=size
    return ob
def attach(ob,p):
    ob.parent=p
    ob.matrix_parent_inverse=Matrix.Translation(-p.location)
def bevel(ob,r,seg=3):
    if r:
        mod=ob.modifiers.new('Kenar radyüsü','BEVEL')
        mod.width=r;mod.segments=seg;mod.limit_method='ANGLE';mod.angle_limit=.56
        mod.harden_normals=True
        mod=ob.modifiers.new('Yüzey normalleri','WEIGHTED_NORMAL')
        mod.keep_sharp=True
    return ob
def shell(ob,th):
    if th:
        md=ob.modifiers.new('Sac kalınlığı','SOLIDIFY')
        md.thickness=th;md.offset=-1
    return ob
def mesh(name,m,pts,faces,smooth=True,orient=None,closed=False):
    d=bpy.data.meshes.new(name)
    d.from_pydata(pts,[],faces)
    d.update()
    if closed:
        bm=bmesh.new();bm.from_mesh(d)
        bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces))
        bm.to_mesh(d); bm.free()
    if orient is not None and sum(p.normal.dot(V(orient))*p.area for p in d.polygons)<0:d.flip_normals()
    if smooth:d.polygons.foreach_set("use_smooth",[True]*len(d.polygons))
    return link(name,d,m)
def grid(name,m,rows,orient=None,th=0,cyclic=False):
    n=len(rows[0])
    fs=[]
    for i in range(len(rows)-1):
        for j in range(n if cyclic else n-1):
            a=i*n+j;b=i*n+(j+1)%n
            fs.append((a,b,b+n,a+n))
    return shell(mesh(name,m,[p for r in rows for p in r],fs,orient=orient),th)
def chunk(name,m,a,b,r=0,smooth=False):
    n=len(a)
    fs=[tuple(range(n)),tuple(range(n,2*n))]+[(j,(j+1)%n,(j+1)%n+n,j+n) for j in range(n)]
    return bevel(mesh(name,m,a+b,fs,smooth,closed=True),r)
def box(name,m,p,size,r=0,ang=None):
    x,y,z=[v/2 for v in size]
    ob=chunk(name,m,*[[(u*x,v*y,w*z) for u,v in [(-1,-1),(1,-1),(1,1),(-1,1)]] for w in sides],r)
    ob.location=p
    if ang:ob.rotation_euler=ang
    return ob
def cyl(name,m,p,rad,depth,axis=Z,r=0,n=32,top=None):
    a,b=[[(rr*cos(t),rr*sin(t),z) for t in span(0,TAU,n)[:-1]] for z,rr in [(-depth/2,rad),(depth/2,top if top is not None else rad)]]
    ob=chunk(name,m,a,b,r,True)
    ob.data.polygons[0].use_smooth=ob.data.polygons[1].use_smooth=False
    ob.location=p;ob.rotation_euler=V(axis).to_track_quat('Z','Y').to_euler()
    return ob
def ball(name,m,p,scale,ang=None,n=28):
    bm=bmesh.new();bmesh.ops.create_uvsphere(bm,u_segments=n,v_segments=n//2,radius=1)
    bmesh.ops.scale(bm,vec=scale,verts=list(bm.verts))
    d=bpy.data.meshes.new(name);bm.to_mesh(d);bm.free()
    for f in d.polygons:f.use_smooth=True
    ob=link(name,d,m,p)
    if ang:ob.rotation_euler=ang
    return ob
def tube(name,m,pts,r=.004,loop=False,seg=1):
    cr=bpy.data.curves.new(name,'CURVE');cr.dimensions='3D';cr.resolution_u=1;cr.bevel_depth=r;cr.bevel_resolution=seg;cr.use_fill_caps=True
    sp=cr.splines.new('POLY');sp.points.add(len(pts)-1)
    sp.points.foreach_set('co',[v for p in pts for v in (*p,1)])
    sp.use_cyclic_u=loop
    return link(name,cr,m)
def ring(name,m,p,rad,w,axis=Z,n=56):
    q=Z.rotation_difference(V(axis).normalized())
    return tube(name,m,[V(p)+q@V((rad*cos(t),rad*sin(t),0)) for t in span(0,TAU,n)[:-1]],w,True)
def text(name,body,p,h,m,back=False,w=None,italic=0):
    cr=bpy.data.curves.new(name,'FONT');cr.body=body;cr.align_x=cr.align_y='CENTER';cr.resolution_u=6
    cr.font=font;cr.extrude=.00085;cr.bevel_depth=.00024;cr.bevel_resolution=2;cr.shear=italic
    ob=link(name,cr,m,p)
    bpy.context.view_layer.update()
    sy=h/max(.001,ob.dimensions.y)
    ob.scale=(w/max(.001,ob.dimensions.x) if w else sy,sy,1)
    ob.rotation_euler=(pi/2,0,pi if back else 0)
    return ob
font=bpy.data.fonts.load('C:/Windows/Fonts/arialbd.ttf')
font.pack()
def sheet(name,m,outline,fn,orient,center=None,n=6):
    # Mapping a 2D outline onto a curved support
    pp=[V(p) for p in outline]
    c=V(center) if center else sum(pp,V((0,0)))/len(pp)
    pts=[fn(*c)]
    fs=[]
    k=len(pp)
    for i in range(1,n+1):
        pts.extend(fn(*mix(c,p,i/n)) for p in pp)
        for j in range(k):
            a=1+(i-1)*k+j;b=1+(i-1)*k+(j+1)%k
            fs.append((0,a,b) if i==1 else (a-k,a,b,b-k))
    return mesh(name,m,pts,fs,orient=orient)


# Kaporta kesitleri
group('01   Karoser   /   Yan saclar ve tamponlar')
AXLE=1.319
R=.325
ARCH=.372
COR=.72
CEND=COR+.212*pi/2
END=1.920
HINGE=-.851
def crown(x,y):
    h=profile(y,[(-2.27,.772),(-2.00,.812),(-1.47,.905),(-.86,.965),(-.43,.973),(.55,1.009),(1.38,1.056),(1.78,1.055),(2.12,1.037),(2.26,1.017)])
    t=abs(x)/.86
    bulge=.016*exp(-((abs(x)-(.385+.165*(y+2.25)))/.075)**2)*ease((-y-.62)/.44)*ease((y+2.27)/.3)
    return h-.021*t*t-.028*t**10+bulge
def endxy(a,k):
    if a<=COR:return V((a,k*(2.254-.084*(a/COR)**2),0))
    f=(a-COR)/.212
    return V((COR+.14*sin(f),k*(2.17-.032*sin(f)-.218*(1-cos(f))),0))
def side0(y):return V((.86,y,0))
def normal(a,k):
    if a<COR:return V((.168*a/COR**2,k,0)).normalized()
    f=(a-COR)/.212
    return V((.032*cos(f)+.218*sin(f),k*.14*cos(f),0)).normalized()
def archdist(y,z):
    return math.hypot(abs(y)-AXLE,max(0,z-R))-ARCH
def surf(p,N,z,s=1,d=0):
    x,y,_=p
    h=crown(x,y)
    b=h-z
    side=N.x
    # Fold below the shoulder, then a subtle concavity before the sill.
    base=profile(b,[(0,0),(.011,.014),(.031,.024),(.066,.031),(.079,.0315),(.09,.026),(.112,.024),(.22,.024),(.40,.012),(.58,.003),(.88,.004)])
    lower=profile(z,[(.168,-.026),(.20,-.012),(.232,.001),(.248,.005),(.27,.006),(.31,-.002),(.48,0),(.61,0),(.74,0),(1.1,0)])
    flare=.019*ease((.063-archdist(y,z))/.056)*ease((b-.04)/.085)
    tuck=.027*ease((abs(y)-1.75)/.32)*ease((.42-z)/.25)
    nose=profile(z,[(.16,-.016),(.20,.009),(.26,.018),(.36,.014),(.465,.011),(.52,.017),(.59,.013),(.74,.012),(1.06,.018)])*ease(b/.047)
    taper=ease((abs(y)-1.76)/.37)
    offset=mix(nose,base+lower+flare-tuck,side*side)+d
    offset+=taper*(-.029*ease((.405-z)/.254)+.016*exp(-((z-.493)/.082)**2))*ease(b/.055)
    q=p+N*offset+Z*z
    q.x*=s
    return q
def endpt(a,z,k=-1,d=0):
    d*=1-.31*ease((abs(a)-.41)/.21)
    return surf(endxy(abs(a),k),normal(abs(a),k),z,1 if a>=0 else -1,d)
def sidept(s,y,z,d=0):
    return surf(side0(y),X,z,s,d)
def bands(p,n,s,bottom=.17):
    h=crown(p.x,p.y)
    low=h-.114
    zs=[mix(bottom,low,u) for u in [0,.022,.054,.089,.12,.155,.19,.245,.32,.41,.5,.59,.68,.77,.85,.92,1]]
    zs.extend(h-u for u in [.09,.081,.077,.066,.048,.031,.02,.011,.005,0])
    return [surf(p,n,z,s) for z in zs]
for k in sides:
    vals=span(0,COR,37)+span(COR,CEND,28)[1:]
    rr=[bands(endxy(a,k),normal(a,k),1) for a in vals]
    rows=[[V((-p.x,p.y,p.z)) for p in row] for row in rr[:0:-1]]+rr
    grid('Ön tampon' if k==-1 else 'Arka tampon',white,rows,Y*k,.005)
    grid('Tampon  •  Alt dönüş',black,[[p[0], V((p[0].x*.925,p[0].y*.926,.154))] for p in rows],-Z,.008)
for s in sides:
    for a,b in [(-END,-AXLE-ARCH),(-AXLE+ARCH,AXLE-ARCH),(AXLE+ARCH,END)]:
        ys=sorted(set(span(a,b,math.ceil((b-a)/.037))+[t for t in (a+.008,a+.017,a+.024,b-.024,b-.017,b-.008) if a<t<b]))
        grid('Yan panel',white,[bands(side0(y),X,s) for y in ys],s*X,.006)
    for yc in (-AXLE,AXLE):
        yz=[(yc-ARCH,.17),(yc-ARCH,R)]
        yz.extend((yc-ARCH*cos(t),R+ARCH*sin(t)) for t in span(0,pi,64)[1:])
        yz.append((yc+ARCH,.17))
        grid('Çamurluk kemeri',white,[bands(side0(y),X,s,z) for y,z in yz[1:-1]],s*X,.006)
        lip=[sidept(s,y,z) for y,z in yz]
        grid('Çamurluk ağzı',white,[[p,p-X*s*.012-Z*.003,p-X*s*.019-Z*.004] for p in lip],-Z,.003)
        liner=[V((s*.604,p.y,p.z-.003)) for p in lip]
        grid('Davlumbaz  •  İç yüz',felt,[[p-X*s*.016,pp] for p,pp in zip(lip,liner)],-Z,.004)
        mesh('Davlumbaz  •  Arkalık',felt,liner,[list(range(len(liner)))],False,X*s)
        paths=[]
        for g in [0,.008,.016,.029,.04,.057,.073]:
            row=[]
            for a in span(0,pi,64):
                row.append(sidept(s,yc-(ARCH+g)*cos(a),R+(ARCH+g)*sin(a),.0015))
            paths.append(row)
        grid('Çamurluk  •  Kavis',white,paths,s*X)
    box('Marşpiyel',white,(s*.829,0,.189),(.097,1.88,.086),.032)
    box('Marşpiyel  •  Gölge',black,(s*.816,0,.153),(.104,1.89,.033),.014)
    tube('Eşik kıvrımı',inner,[sidept(s,y,.232+.021*(y/1.0)**2,.001) for y in span(-.927,.927,54)],.004)
box('Alt muhafaza',felt,(0,0,.184),(1.19,4.22,.069),.029)
for y,l in [(0,1.87),(-1.924,.454),(1.924,.454)]:
    box('Taban eşiği',tub2,(0,y,.186),(1.652 if not y else 1.491,l if not y else .343,.056),.023)

# Üst sac ve kaputun açıklığı
def edgeX(y):
    if abs(y)<=END:return .86
    a=0;b=pi/2
    for i in range(25):
        t=(a+b)/2
        if abs(y)>2.17-.032*sin(t)-.218*(1-cos(t)):b=t
        else:a=t
    return .72+.14*sin((a+b)/2)
def hoodW(y):
    t=sat((y+2.23)/(HINGE+2.23))
    return .535+.144*t+.046*sin(pi*t)
def skin(x,y,dh=0):return V((x,y,crown(x,y)+dh))
def yfront(x):return endxy(abs(x),-1).y
def hood_p(u,v,d=0):
    y=mix(yfront(u*.535),HINGE,v)
    for i in range(4):
        x=u*hoodW(y)
        y=mix(yfront(x),HINGE,v)
    return skin(x,y,d)
def fender(s,y,t):
    x=mix(hoodW(y)+.004,edgeX(y),t)
    return skin(s*x,y)
hf=yfront(.535)
for i in range(6):hf=yfront(hoodW(hf)+.004)
for s in sides:
    rows=[]
    for y in span(hf+.00001,-2.17,10):
        rows.append([skin(s*mix(hoodW(y)+.004,.72*sqrt((2.254+y)/.084),u),y) for u in span(0,1,13)])
    for y in span(-2.17,-END,34)[1:]+span(-END,HINGE,56)[1:]:
        rows.append([fender(s,y,u) for u in span(0,1,13)])
    grid('Ön çamurluk  •  Başlık',white,rows,Z,.009)
    tube('Kaput yan fitili',shadow,[skin(s*(hoodW(y)+.001),y,-.004) for y in span(hf,HINGE,80)],.004)
# Deck behind the hood
def belt_inner(y):
    if y<-.70:return .775*sqrt(sat((y+.835)/.135))
    if y>1.66:return .77*sqrt(sat((1.79-y)/.13))
    return .777
for s in sides:
    yy=span(HINGE+.004,-.835,3)+span(-.835,-.70,26)[1:]+span(-.7,1.66,88)[1:]+span(1.66,1.79,26)[1:]+span(1.79,END,10)[1:]+span(END,2.17,32)[1:]
    grid('Kemer ve bagaj sacı',white,[[skin(s*mix(belt_inner(y),edgeX(y),t),y) for t in span(0,1,32)] for y in yy],Z,.012)
grid('Bagaj uç dönüşü',white,[[skin(x,mix(2.17,-yfront(x),v)) for x in span(-.71999,.71999,68)] for v in span(0,1,9)],Z,.008)
tube('Kaput  •  Arka derz',shadow,[skin(x,HINGE+.002,-.003) for x in span(-.69,.69,50)],.004)


group('02   Motor bölmesi   /   Boş')
# Ruled surfaces around a clear central volume
box('Tek parça taban sacı',tub,(0,-1.482,.224),(1.245,1.166,.036),.016)
for s in sides:
    rows=[]
    for y in span(-2.054,-.911,65):
        w=hoodW(y)
        h=crown(w,y)
        path=[(.566,.241),(.583,.245),(.592,.255),(.594,.274),(.594,h-.136),(w-.035,h-.075),(w-.03,h-.04),(w-.008,h-.02),(w+.015,h-.012)]
        rows.append([V((x*s,y,z)) for x,z in path])
    grid('İç çamurluk paneli',tub,rows,-X*s,.007)
    ys=span(-2.09,-.91,48)
    grid('Boyanmış montaj dudağı',inner,[[skin(s*(hoodW(y)+v),y,z) for v,z in [(-.049,-.041),(-.046,-.022),(-.038,-.017),(.003,-.014),(.015,-.025)]] for y in ys],Z,.005)
    tube('Toz fitili',black,[skin(s*(hoodW(y)-.012),y,-.012) for y in ys],.0075)
    for y in [-1.977,-1.64,-1.25,-1.021]:
        p=skin(s*(hoodW(y)-.03),y,-.014)
        cyl('Pul',steel,p,.011,.003,n=20)
        cyl('Altıgen bağlantı',silver,p+Z*.0035,.0067,.006,n=6)
    tube('Taban  •  Pres dönüşü',tub2,[(s*.578,y,.245) for y in [-2.01,-.944]],.006)
    for y in [-1.93,-1.02]:
        cyl('Tahliye tapası',black,(s*.552,y,.242),.016,.003,n=24)
box('Yangın duvarı',tub2,(0,-.885,.574),(1.348,.092,.706),.023)
box('Ön iç panel',tub2,(0,-2.073,.486),(1.284,.088,.527),.019)
for i in range(-4,5):
    box('Arka duvar presi',tub,(i*.128,-.932,.55),(.062,.012,.465),.005)
for k in sides:
    y=-2.029 if k==-1 else -.931
    half=.612 if k==-1 else .69
    def sill(x,t):
        yy=mix(y,yfront(x)+.002 if k==-1 else HINGE,t)
        return skin(x,yy,-.018-.007*ease((t-.73)*4))
    grid('Ön kilit traversi' if k==-1 else 'Cam altı su kanalı',tub2,[[sill(x,t) for x in span(-half,half,50)] for t in span(0,1,12)],Z,.034)
    tube('Çevre contası',black,[sill(x,.36)+Z*.004 for x in span(-half,half,62)],.008)
    for x in [-.47,-.268,.268,.47]:
        p=sill(x,.68)
        cyl('Bağlantı rondelası',black,p,.014,.004)
        cyl('Galvaniz cıvata',silver,p+Z*.0045,.008,.006,n=6)
box('Kilit yuvası',black,(0,-2.134,.768),(.154,.076,.012),.005)
box('Kilit dili',steel,(0,-2.131,.774),(.082,.035,.005),.002)
box('Kilit kanalı',shadow,(0,-2.13,.777),(.056,.017,.004),.001)
for s in sides:
    box('Menteşe yatağı',steel,(s*.604,-.899,.907),(.039,.13,.043),.009)
    cyl('Menteşe pimi',silver,(s*.61,HINGE,.936),.014,.067,X,.002)
# Opening hood assembly
hoodcol=group('03   KAPUT   /   01 açık  •  60 kapalı')
hood=pivot('KAPUT   |   Menteşe X   |   1 → 60',(0,HINGE,.946),.21)
hood['Kullanım']='Kare 1 açık, 60 kapalı. X dönüşü, derece olarak −68 … 0.'
us=span(-1,1,72);vs=span(0,1,58)
shellTop=grid('Kaput  •  Dış sac',white,[[hood_p(u,v) for u in us] for v in vs],Z,.008)
for u in sides:
    grid('Kenar kıvırma',inner,[[hood_p(u*t,v,z) for t,z in [(1,-.005),(.995,-.014),(.969,-.019),(.917,-.02),(.896,-.011)]] for v in vs],-Z,.003)
    grid('Menteşe kolu',steel,[[hood_p(u*t,v,z) for t,z in [(.868,-.014),(.868,-.028),(.92,-.028),(.92,-.015)]] for v in span(.864,.999,15)],-Z,.004)
    for v in [.883,.941]:cyl('Menteşe vidası',silver,hood_p(u*.89,v,-.032),.009,.008,n=6)
for v in [0,1]:
    grid('Kaput dönüşü',inner,[[hood_p(u,abs(v-t),z) for t,z in [(0,-.006),(.003,-.015),(.018,-.021),(.048,-.018),(.052,-.011)]] for u in us],-Z,.003)
# One shallow pressed inner skin with a continuous rounded reveal
def inset(u,v):
    bound=max(abs(u)/.846,abs(v-.505)/.40)
    return hood_p(u,v,-.009-.009*ease((1-bound)/.08))
def fillet_rect(x0,x1,y0,y1,r,n=7):
    return [(x+r*cos(a),y+r*sin(a)) for x,y,start in [(x1-r,y1-r,0),(x0+r,y1-r,1),(x0+r,y0+r,2),(x1-r,y0+r,3)] for a in span(start*pi/2,(start+1)*pi/2,n)]
rr=fillet_rect(-.842,.842,.102,.91,.085)
def refine(poly,step=.05):
    return [mix(V(p),V(q),u) for p,q in zip(poly,poly[1:]+poly[:1]) for u in span(0,1,math.ceil((V(p)-V(q)).length/step))[:-1]]
rr=refine(rr)
sheet('Kaput iç sacı',inner,rr,inset,-Z,n=15)
tube('Pres bordürü',inner,[hood_p(u,v,-.019) for u,v in rr],.006,True)
# Shallow painted stiffening contours, no equipment on the inner skin
for s in sides:
    q=spline([(s*.748,.817),(s*.766,.728),(s*.687,.256),(s*.585,.194),(s*.205,.207),(s*.184,.29),(s*.497,.723),(s*.625,.814)],8,True)
    tube('İç sac  •  Pres izi',inner,[hood_p(u,v,-.0185) for u,v in q],.008,True)
    for v in [.148,.79]:
        cyl('İmalat deliği',black,hood_p(s*.878,v,-.012),.012,.003,n=24)
tube('Kilit karşılığı',steel,[hood_p(u,v,z) for u,v,z in [(-.039,.083,-.01),(-.039,.083,-.037),(-.028,.083,-.044),(.028,.083,-.044),(.039,.083,-.037),(.039,.083,-.01)]],.0045)
for ob in hoodcol.objects:
    if ob!=hood:attach(ob,hood)
for f,a in [(1,-68),(60,0)]:
    hood.rotation_euler.x=radians(a)
    hood.keyframe_insert(data_path='rotation_euler',index=0,frame=f)
    S.timeline_markers.new('AÇIK' if f==1 else 'KAPALI',frame=f)
S.frame_set(1)


group('04   Tavan   /   Sütunlar ve camlar')
# Thin laminated automotive glass
nt=glass.node_tree
transparent=nt.nodes.new('ShaderNodeBsdfTransparent')
mixGlass=nt.nodes.new('ShaderNodeMixShader')
mixGlass.inputs[0].default_value=.36
nt.links.new(nt.nodes.get('Principled BSDF').outputs[0],mixGlass.inputs[1])
nt.links.new(transparent.outputs[0],mixGlass.inputs[2])
nt.links.new(mixGlass.outputs[0],nt.nodes.get('Material Output').inputs[0])
A=-.691; D=1.666
def belt(y): return crown(.804,y)-.007
def roofz(y):
    return profile(y,[(A,belt(A)),(-.603,.999),(-.388,1.174),(-.13,1.355),(.024,1.418),(.245,1.444),(.56,1.447),(.82,1.425),(1.043,1.374),(1.237,1.29),(1.46,1.162),(D,belt(D))])
def doorpt(s,y,z,d=0):
    a=z-belt(y)
    return V((s*(.804-.229*a-.205*a*a+d),y,z))
def cap(u,y,d=0):
    z=roofz(y);x=doorpt(1,y,z).x
    q=1-u*u
    af=ease((.18-y)/.932)
    ab=ease((y-.77)/.985)
    dy=(-.148*af+.135*ab)*q
    rise=(.045-.015*af-.02*ab)*q+.004*(1-u**12)
    return V((x*u,y+dy,z+rise+d))
def roofpanel(name,mat,y0,y1,u0,u1,d=0,ny=24,nu=26,th=.007):
    return grid(name,mat,[[cap(u,y,d) for u in span(u0,u1,nu)] for y in span(y0,y1,ny)],Z,th)
for y0,y1,front in [(A,-.008,True),(1.006,D,False)]:
    bottom=.045 if front else .017
    top=.023 if front else .049
    x=.897 if front else .84
    roofpanel('Cam alt kaydı',piano,y0,y0+bottom,-1,1,ny=5,nu=52)
    roofpanel('Cam üst kaydı',piano,y1-top,y1,-1,1,ny=5,nu=52)
    roofpanel('Lamine ön cam' if front else 'Isıtmalı arka cam',glass,y0+bottom,y1-top,-x,x,ny=38,nu=52,th=.004)
    for s in sides:
        roofpanel('Cam serigrafisi',piano,y0+bottom,y1-top,s*x,s*(x+.028),ny=38,nu=5)
        roofpanel('A sütunu' if front else 'C sütunu',white,y0,y1,s*(x+.028),s, .001,ny=44,nu=8,th=.013)
        tube('Ön cam fitili' if front else 'Arka cam fitili',black,[cap(s*(x+.028),y,.002) for y in span(y0,y1,46)],.0048)
    tube('Tavan  •  Cam kenarı',black,[cap(u,y1 if front else y0,.002) for u in span(-.92,.92,52)],.005)
roofpanel('Tavan sacı',white,-.008,1.006,-1,1,ny=55,nu=60,th=.012)
for s in sides:
    tube('Yağmur oluğu',shadow,[cap(.897*s,y,.002) for y in span(-.009,1.009,58)],.0038)
    tube('Tavan kenar radyüsü',white,[cap(.995*s,y,-.004) for y in span(A,D,107)],.009)
def lowg(y):return belt(y)+.036+.019*ease((y-.63)/.72)
def highg(y):return roofz(y)-.051-.111*ease((y-.921)/.55)
ga=-.564;gb=1.355
for s in sides:
    def sideglass(name,m,y0,y1,flo,fhi,d=0,ny=45,nz=8):
        rows=[]
        for y in span(y0,y1,ny):
            rows.append([doorpt(s,y,mix(flo(y),fhi(y),t),d) for t in span(0,1,nz)])
        return grid(name,m,rows,s*X,.006)
    for a,b in [(A+.00001,ga),(gb,D-.00001)]:
        sideglass('Sütun sacı',white,a,b,belt,roofz,ny=27)
    sideglass('Üst kapı çerçevesi',white,ga,gb,highg,roofz,ny=102)
    sideglass('Kemer paneli',white,ga,gb,belt,lowg,ny=85)
    for a,b,m,name in [(ga,-.504,piano,'A direği'),(-.504,.252,glass,'Ön yan cam'),(.252,.371,piano,'B direği'),(.371,1.053,glass,'Arka yan cam'),(1.053,1.087,piano,'Kelebek cam çıtası'),(1.087,gb,glass,'Kelebek cam')]:
        sideglass(name,m,a,b,lowg,highg,0,ny=max(4,math.ceil((b-a)*55)),nz=11)
    for fun in [lowg,highg]:
        tube('Cam lastiği',piano,[doorpt(s,y,fun(y),.003) for y in span(ga,gb,108)],.013)
        tube('Krom cam çıtası',polish,[doorpt(s,y,fun(y)+(.009 if fun==highg else -.009),.012) for y in span(ga,gb,108)],.0048)
    for y in [ga,gb]:
        tube('Cam bitimi',black,[doorpt(s,y,z,.002) for z in span(lowg(y),highg(y),9)],.009)
    for y in [.313,1.071]:
        tube('Kapı  •  Cam kesiti',shadow,[doorpt(s,y,z,.003) for z in span(belt(y),roofz(y),23)],.0027)
    tube('Omuz  •  Kapı kıvrımı',white,[skin(.804*s,y,-.006) for y in span(A,D,101)],.008)
    # Shut lines wrapping from the rocker to the roof
    for y,points in [(-.647,[(-.736,.247),(-.753,.27),(-.742,.411),(-.699,.708)]),(.313,[(.237,.247),(.241,.321),(.282,.617)]),(1.071,[(.735,.247),(.795,.29),(.855,.431),(.946,.627),(1.072,.787)])]:
        h=crown(.86,y)
        yz=spline(points+[(y,h-.059),(y,h)],9)
        pts=[sidept(s,v,z,.0018) for v,z in yz]+[skin(s*x,y,.0015) for x in span(.859,.804,14)]
        tube('Kapı aralığı',shadow,pts,.0029)
    tube('Kapı altı',shadow,[sidept(s,y,.247,.002) for y in span(-.736,.735,58)],.0028)
    for y in [.126,.898]:
        z=crown(.86,y)-.129;p=sidept(s,y,z)
        ball('Tutamak yuvası',steel,p-X*s*.003,(.009,.088,.024))
        ball('Kapı kolu',white,p+X*s*.018,(.017,.088,.016))
        tube('Krom kapı kolu',polish,[p+V((s*(.033-.013*(t/.077)**2),t,.004)) for t in span(-.077,.077,19)],.0038)
        for u in sides:ball('Kol bağlantısı',white,p+V((s*.008,u*.068,0)),(.012,.017,.013))
    p=V((s*.943,-.501,1.029))
    ball('Ayna ayağı',black,(s*.802,-.482,1.007),(.045,.094,.055))
    tube('Ayna desteği',piano,[(s*.79,-.512,1.011),(s*.868,-.491,.998),(s*.929,-.488,1.026)],.022)
    ball('Ayna  •  Alt kasa',piano,p,(.133,.075,.061),(0,-s*.115,0))
    ball('Ayna  •  Kapak',white,p+V((0,-.008,.016)),(.132,.072,.052),(0,-s*.115,0))
    ball('Ayna  •  Cam',steel,p+Y*.063,(.102,.019,.042),(0,-s*.115,0))
    tube('Ayna sinyal şeridi',plate,[p+V((s*.131*sin(t),-.081*cos(t),.001+.012*sin(t))) for t in span(-.23,1.49,32)],.0044)
tube('Depo kapağı',shadow,[sidept(1,1.507+.075*cos(i),.835+.075*sin(i),.001) for i in span(0,TAU,56)[:-1]],.0026,True)
# Cowl, wipers, roof aerial, trunk outline
for a in [-.75,.042]:
    tube('Silecek lastiği',black,[cap(a+t*.69,-.607+.018*t,.011) for t in span(0,1,23)],.0056)
    tube('Silecek kolu',piano,[cap(a+.587,-.665,.01),cap(a+.48,-.63,.014),cap(a+.331,-.599,.018)],.0065)
p=cap(0,.844)
ball('Anten tabanı',black,p,(.036,.079,.012),(-.159,0,0))
chunk('Tavan anteni',white,*[[(s*.016,p.y+y,p.z+z) for y,z in [(-.076,.016),(.04,.071),(.059,.062),(.07,-.009)]] for s in sides],.01)
for s in sides:
    tube('Bagaj kesimi',shadow,[skin(s*mix(.694,.612,t),mix(1.595,2.17,t),.0015) for t in span(0,1,42)]+[skin(s*.612,mix(2.17,-yfront(.612),t),.0015) for t in span(0,1,8)],.003)
group('05   Kabin   /   İç donanım')
box('Halı',seat,(0,.388,.277),(1.48,2.152,.078),.031)
box('Konsol',seat,(0,-.487,.837),(1.57,.386,.196),.072)
box('Ön göğüs  •  Saten şerit',steel,(0,-.297,.834),(1.444,.025,.02),.009)
box('Orta tünel',seat,(0,.178,.503),(.238,.953,.282),.059)
box('Ekran',piano,(0,-.262,.91),(.271,.039,.149),.014,(-.14,0,0))
for y in [.156,.962]:
    for s in sides:
        x=s*.38
        box('Minder',seat,(x,y,.48),(.526,.501,.154),.066)
        box('Sırtlık',seat,(x,y+.178,.766),(.509,.157,.596),.074,(-.182,0,0))
        box('Sırtlık orta yüz',inlay,(x,y+.109,.759),(.334,.054,.457),.027,(-.182,0,0))
        for a in sides:
            cyl('Başlık mili',steel,(x+a*.076,y+.234,1.065),.009,.118)
            tube('Dikiş',thread,[(x+a*.177,y+.088+t*.067,.581+t*.36) for t in [0,1]],.0016)
        box('Baş dayanağı',seat,(x,y+.245,1.159 if y<.5 else 1.113),(.263,.138,.197),.056,(-.159,0,0))
wheelP=V((-.389,-.14,.835))
ring('Direksiyon',black,wheelP,.171,.017,(0,1,.39))
cyl('Direksiyon göbeği',seat,wheelP,.071,.088,(0,1,.39),.011)
for t in [0,pi,pi*1.5]:
    tube('Direksiyon kolu',steel,[wheelP,wheelP+V((.16*cos(t),-.059*sin(t),.151*sin(t)))],.023)
box('İç dikiz',black,(0,-.172,1.29),(.249,.031,.066),.014)
tube('Dikiz ayağı',piano,[(0,-.167,1.293),(0,-.224,1.346)],.009)

for dosya in ['Detaylar.py','Studyo.py']:
    exec(compile((HERE/dosya).read_text(encoding='utf-8-sig'),dosya,'exec'))
