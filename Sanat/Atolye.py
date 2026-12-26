# Blender 5.2. Atlas of locally authored parts. Inputs in Unity world metres.
# Egea body and service assemblies share the same world coordinates.
import bpy, bmesh, math, os, struct, random
from math import sin,cos,pi
from mathutils import Vector,Matrix,Quaternion
bpy.ops.wm.read_factory_settings(use_empty=True)
root=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
random.seed(42)
V=Vector
def P(p): return V((p[0],p[2],p[1]))
mats={}; groups={}; offsets={}
def group(k,o=(0,0,0)):
 global g
 g=k;groups[k]=[];offsets[k]=P(o)
def mat(k):
 if k in mats:return mats[k]
 m=bpy.data.materials.new(k); m.use_nodes=True
 col=[(int(k[i:i+2],16)/255)**2.2 for i in (0,2,4)]+[1]
 bs=m.node_tree.nodes.get('Principled BSDF')
 bs.inputs['Base Color'].default_value=col; m.diffuse_color=col
 bs.inputs['Roughness'].default_value=.34 if k.endswith('+') else .62
 if k.endswith('!'):
  bs.inputs['Emission Color'].default_value=col;bs.inputs['Emission Strength'].default_value=1.6
 mats[k]=m
 return m
def obj(b,c,p,r=None,flat=False):
 mesh=bpy.data.meshes.new(g)
 if not flat:
  for f in b.faces:f.smooth=True
 b.normal_update();b.to_mesh(mesh);b.free()
 return link(mesh,c,p,r)
def link(mesh,c,p,r):
 o=bpy.data.objects.new(g,mesh);bpy.context.collection.objects.link(o);o.location=P(p)
 if r is not None:
  o.rotation_mode='QUATERNION';o.rotation_quaternion=r
 o.data.materials.append(mat(c));groups[g].append(o);return o
def rot(ax,a):return Quaternion(P(ax),-a*pi/180)
X=(1,0,0);Y=(0,1,0);Z=(0,0,1)
def bevel(b,d):
 if d:
  bmesh.ops.bevel(b,geom=list(b.edges),offset=d,segments=3,affect='EDGES',clamp_overlap=True,profile=.5)
def box(c,p,size,d=.01,r=None):
 b=bmesh.new();bmesh.ops.create_cube(b,size=1);bmesh.ops.scale(b,vec=P(size),verts=list(b.verts));bevel(b,d)
 return obj(b,c,p,r,True)
def ball(c,p,size,r=None,n=20):
 b=bmesh.new();bmesh.ops.create_uvsphere(b,u_segments=n,v_segments=max(8,n//2+2),radius=.5)
 bmesh.ops.scale(b,vec=P(size),verts=list(b.verts));return obj(b,c,p,r)
def cyl(c,p,rad,h,axis=Y,d=.004,n=32,top=None):
 b=bmesh.new();bmesh.ops.create_cone(b,cap_ends=True,cap_tris=False,segments=n,radius1=rad,radius2=rad if top==None else top,depth=h)
 bevel(b,d);return obj(b,c,p,V((0,0,1)).rotation_difference(P(axis).normalized()),True)
def line(c,a,b,d,n=12):
 v=V(b)-V(a);return cyl(c,(V(a)+V(b))/2,d,v.length,v,min(.003,d*.2),n)
def tube(c,ps,d):
 for a,b in zip(ps,ps[1:]):line(c,a,b,d)
 for p in ps[1:-1]:ball(c,p,(d*2,)*3,n=12)
def ring(c,p,rad,w,axis=Y,n=36):
 a=P(axis).normalized();u=a.orthogonal().normalized()*rad;vs=[P(p)+Quaternion(a,i*2*pi/n)@u for i in range(n)]
 b=bmesh.new();last=None
 for i in range(n+1):
  v=vs[i%n];l=[b.verts.new(v-P(p)+w*(a*sin(j*pi/5)+(v-P(p)).normalized()*cos(j*pi/5))) for j in range(10)]
  if last:
   for j in range(10):b.faces.new([last[j-1],last[j],l[j],l[j-1]])
  last=l
 bmesh.ops.recalc_face_normals(b,faces=list(b.faces))
 return obj(b,c,p)
font=bpy.data.fonts.load('C:/Windows/Fonts/arialbd.ttf')
def label(t,p,size,c,side='front',ang=0):
 f=bpy.data.curves.new(t,'FONT');f.body=t;f.size=size;f.align_x='CENTER';f.align_y='CENTER';f.extrude=.0008;f.font=font;f.resolution_u=5
 r={'front':rot(X,-90),'up':rot(Y,ang),'left':rot(Y,90)@rot(X,-90),'right':rot(Y,-90)@rot(X,-90),'back':rot(Y,180)@rot(X,-90)}[side]
 o=link(f,c,p,r)
 return o

# Shared palette (workshop & stylized Fiat Egea 1.3 MultiJet Pearl White)
paint='EAEFE9+'; egea_s='D2DCD8+'; dark='192734'; ink='101926'; piano='121B23+'
rim='97AFAD+'; chrome='DCE6E8+'; cream='FFF0CB'; gold='FFB537'; teal='286064'
lt='56B5AB'; red='FC4538'; fiat_red='C8222B+'; blue='29A1F3'; tr_blue='1A52B8'
yellow='FFCD25'; steel='567179+'; orange='F88438'; white='FFFCED!'; brown='703C37'
bay='18232B'; bay_rib='243440'; glass='2A4756+'

# Tek araç kaynağı, Egea.blend'in servis konumu
exec(compile(open(root+'/Sanat/Egea/OyunaAktar.py',encoding='utf-8-sig').read(),'OyunaAktar.py','exec'))

# ═════════════════════════════════════════════════════════════════════════════
# PRESERVED INTERACTIVE TURKISH TEA SET (Cleanly on Egea left fender lip!)
# ═════════════════════════════════════════════════════════════════════════════
cx,cy,cz=-.967,1.061,-.340
group('CayTabak')
cyl(cream,(cx,cy,cz),.130,.018,Y,.004,32)
ring(red,(cx,cy+.010,cz),.100,.004,Y,32)

def cay_r(u):
 pts=[(0.0,.053),(0.22,.062),(0.56,.039),(1.0,.058)]
 for (u0,r0),(u1,r1) in zip(pts,pts[1:]):
  if u<=u1+1e-6:
   t=(u-u0)/(u1-u0); s=.5-.5*cos(t*pi)
   return r0+(r1-r0)*s
 return pts[-1][1]

def lathe(col,lx,lz,profile,segs=32):
 b=bmesh.new(); rings=[]
 for y,r in profile:
  if r<=1e-5:
   v=b.verts.new(P((lx,y,lz))); rings.append([v])
  else:
   rings.append([b.verts.new(P((lx+r*sin(2*pi*i/segs),y,lz+r*cos(2*pi*i/segs)))) for i in range(segs)])
 for a,c in zip(rings,rings[1:]):
  if len(a)==1 and len(c)==1: continue
  elif len(a)==1:
   for i in range(segs): b.faces.new([a[0],c[(i+1)%segs],c[i]])
  elif len(c)==1:
   for i in range(segs): b.faces.new([a[i],a[(i+1)%segs],c[0]])
  else:
   for i in range(segs): b.faces.new([a[i],a[(i+1)%segs],c[(i+1)%segs],c[i]])
 bmesh.ops.recalc_face_normals(b,faces=list(b.faces))
 return obj(b,col,(0,0,0),None,False)

# Hollow thin-walled ince belli glass
y0,yh=cy+.014,.182
group('CayBardak',(cx,cy+.009,cz))
prof=[(y0,0.0)]
for k in range(19):
 u=k/18; prof.append((y0+u*yh,cay_r(u)))
prof.append((y0+yh+.003,cay_r(1.0)-.0025))
for k in range(18,0,-1):
 u=k/18; prof.append((y0+u*yh,max(.012,cay_r(u)-.0055)))
prof.append((y0+.014,0.0))
lathe('D4EAE7+',cx,cz,prof,32)
ring('F7E7C2',(cx,y0+yh+.001,cz),cay_r(1.0)-.002,.0042,Y,32)

# 5 exact-contour hourglass tea liquid levels
for lvl in range(1,6):
 group('CaySivi'+str(lvl),(cx,cy+.009,cz))
 u_top=0.18+(lvl-1)*0.19
 steps=max(4,int(u_top*18))
 lp=[(y0+.013,0.0)]
 for k in range(steps+1):
  u=0.07+(u_top-0.07)*(k/steps)
  lp.append((y0+u*yh,cay_r(u)+.0012))
 lp.append((y0+u_top*yh,max(.010,cay_r(u_top)-.0055)))
 lp.append((y0+u_top*yh,0.0))
 lathe('993220+',cx,cz,lp,32)
 cyl('5D2015+',(cx,y0+u_top*yh+.001,cz),max(.010,cay_r(u_top)-.0045),.003,Y,.001,28)

group('CayKasik',(cx,y0+yh,cz))
line(rim,(cx,y0+.030,cz),(cx+.040,y0+yh+.060,cz-.022),.0044)
ball(rim,(cx-.004,y0+.024,cz+.004),(.022,.032,.012),rot(X,12),14)
ball(rim,(cx+.042,y0+yh+.065,cz-.024),(.014,.016,.006),rot(X,-25),12)

group('CaySeker',(0,0,0))
box('FFFDF8',(0,0,0),(.022,.022,.022),.0035)

# ═════════════════════════════════════════════════════════════════════════════
# PRESERVED CAT & SPANNER MODELS (100% SAFE & INTACT!)
# ═════════════════════════════════════════════════════════════════════════════
group('Cat')
ginger='EE9239';gingerd='B15127'
ball(ginger,(0,.154,0),(.29,.314,.345))
for s in (-1,1):
 ball(cream,(s*.089,.049,-.134),(.102,.094,.123))
 ball(ginger,(s*.086,.135,-.124),(.089,.196,.087))
 cyl(ginger,(s*.129,.439,-.095),.089,.179,(s*.26,1,0),.007,3,.012)
 ball('F78F82',(s*.127,.441,-.148),(.068,.097,.019),rot(Z,-s*18))
ball(ginger,(0,.324,-.093),(.376,.318,.313))
for s in (-1,1):
 ball(cream,(s*.048,.28,-.227),(.127,.084,.048))
 ball(dark,(s*.087,.344,-.228),(.048,.059,.031))
 ball(white,(s*.081,.355,-.246),(.014,.016,.01))
 for j in (-1,1):line(brown,(s*.09,.284+j*.009,-.246),(s*.20,.284+j*.022,-.251),.0024)
for j in (-1,0,1):ball(gingerd,(j*.041,.431,-.194),(.021,.081,.023),rot(X,39))
ball('B03E33',(0,.309,-.256),(.031,.026,.021))
tube(ginger,[(.095,.175,.093),(.204,.232,.126),(.256,.362,.12),(.238,.42,.109)],.034)
ball(cream,(.236,.425,.111),(.073,.09,.073))
group('Spanner')
box(rim,(0,0,0),(.051,.022,.212))
ring(rim,(0,0,.116),.041,.014)
tube(rim,[(-.046,0,-.155),(-.043,0,-.119),(0,0,-.092),(.043,0,-.119),(.046,0,-.155)],.017)

exec(compile(open(root+'/Sanat/Kedi.py',encoding='utf-8-sig').read(),'Kedi.py','exec'))
exec(compile(open(root+'/Sanat/Garaj.py',encoding='utf-8-sig').read(),'Garaj.py','exec'))
exec(compile(open(root+'/Sanat/Dekor.py',encoding='utf-8-sig').read(),'Dekor.py','exec'))
exec(compile(open(root+'/Sanat/MultiJet.py',encoding='utf-8-sig').read(),'MultiJet.py','exec'))
exec(compile(open(root+'/Sanat/Export.py',encoding='utf-8-sig').read(),'Export.py','exec'))
