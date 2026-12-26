# Three mechanics, metre units. Authoring axes X right, Y up, Z towards the viewer.
import bpy,bmesh,math,struct,random,os,sys
from math import sin,cos,pi,sqrt
from mathutils import Vector as V, Quaternion as Q,Matrix
import numpy as np
root=os.path.abspath(os.path.join(os.path.dirname(__file__),'..'))
dst=root+'/Sanat/FBX/'
res=root+'/Usta/Assets/Resources/'
bpy.ops.wm.read_factory_settings(use_empty=True)
sc=bpy.context.scene
sc.render.engine='CYCLES'
sc.cycles.samples=6;sc.cycles.use_denoising=True
sc.render.resolution_percentage=100
sc.view_settings.view_transform='AgX';sc.view_settings.look='AgX - Medium High Contrast'
random.seed(786)
Y=V((0,1,0));X=V((1,0,0));Z=V((0,0,1))
def P(p):return V((p[0],p[2],p[1]))
def sp(t,k):return math.copysign(abs(t)**k,t)
def R(a,axis=Z):return Q(axis,math.radians(a))
def part(n,p=None,parent='Root'):
 global active
 active=n
 if p is not None:bones[n]=(V(p),parent)
def mesh(c,pts,faces):
 if c not in cols:cols.append(c)
 assert active in bones
 geo.append((active,c,[V(p) for p in pts],faces))
def rows(c,rr,close=True):
 w=len(rr[1]);f=[];vs=[]
 for j,row in enumerate(rr):
  n=len(vs)
  if j:
   for k in range(w if close else w-1):
    a=(k+1)%w
    if len(rr[j-1])==1:f.append((n-1,n+k,n+a))
    elif len(row)==1:f.append((n-w+k,n,n-w+a))
    else:f.append((n-w+k,n+k,n+a,n-w+a))
  vs.extend(row)
 mesh(c,vs,f)
def blob(c,p,d,q=None,n=12,b=7,k=1,taper=0):
 rr=[];p=V(p);q=q or Q()
 for j in range(b+1):
  t=j*pi/b-pi*.5;h=sp(sin(t),k)
  m=sp(cos(t),k)*(1-taper*h)
  rr.append([p+q@V((d[0]*.5*m*sp(sin(i*2*pi/n),k),d[1]*.5*h,d[2]*.5*m*sp(cos(i*2*pi/n),k))) for i in range(1 if j in (0,b) else n)])
 rows(c,rr)
def pad(c,p,d,q=None,n=12):blob(c,p,d,q,n,6,.43)
def dot(c,p,d,q=None):blob(c,p,d,q,8,5)
def pipe(c,points,r,n=7,smooth=1,loop=False):
 pp=list(map(V,points));rs=[r]*len(pp) if type(r) in (float,int) else r
 p=[];rd=[]
 for i in range(len(pp)-1):
  a,b,e,h=pp[max(0,i-1)],pp[i],pp[i+1],pp[min(i+2,len(pp)-1)]
  for j in range(smooth):
   t=j/smooth;p.append(b+.5*t*((e-a)+t*((2*a-5*b+4*e-h)+t*(-a+3*b-3*e+h))))
   rd.append(rs[i]*(1-t)+rs[i+1]*t)
 p.append(pp[-1]);rd.append(rs[-1])
 rr=[];up=None
 for j,v in enumerate(p):
  axis=(p[min(len(p)-1,j+1)]-p[max(0,j-1)]).normalized()
  if up is None:up=axis.orthogonal().normalized()
  side=axis.cross(up).normalized();up=side.cross(axis).normalized()
  rr.append([v+rd[j]*(cos(a*2*pi/n)*up+sin(a*2*pi/n)*side) for a in range(n)])
 if loop:rr[-1]=rr[0]
 rows(c,rr if loop else [[p[0]]]+rr+[[p[-1]]])
def hoop(c,p,r,w,axis=Z,n=20):
 u=V(axis).orthogonal().normalized()
 pipe(c,[V(p)+Q(axis,2*pi*i/n)@u*r for i in range(n+1)],w,6,1,True)
def dash(c,a,b,r): pipe(c,[a,b],r,6)
def seg(c,a,b,w,k=.64,n=12):
 v=V(b)-V(a);blob(c,(V(a)+V(b))*.5,(w,v.length+w*.55,w),Y.rotation_difference(v.normalized()),n,7,k)
def screw(p):
 x,y,z=p
 blob('AD632F',(x,y,z),(.093,.093,.04),n=12,b=5)
 blob('FFD465',(x,y,z+.014),(.078,.078,.048),n=12,b=5)
 dot('FFF0AE',(x-.01,y+.016,z+.036),(.022,.014,.006))
def front_surface():
 # Fit embroidery to the actual faceted garment instead of a flat plane.
 from mathutils.bvhtree import BVHTree
 _,_,verts,faces=geo[-1]
 tree=BVHTree.FromPolygons(verts,faces)
 def at(p,offset=0):
  hit=tree.ray_cast(V((p[0],p[1],1)),-Z)[0]
  assert hit is not None,p
  return hit+Z*offset
 return at
def head(i):
 global active
 part('Head',(0,H+.068,0),'Chest')
 def v(x,y,z):return V((x,H+.068+y,z))
 blob(skin,v(0,.005,0),(.813 if i==0 else .763,.698,.703),n=24,b=16,k=.88,taper=.11)
 face=front_surface()
 for s in [-1,1]:
  blob(skin,v(s*.378,-.053,.012),(.147,.181,.118))
  dot('E6846B',v(.409*s,-.05,.058),(.061,.097,.05))
  blob('F39481',v(s*.239,-.089,.275),(.154,.073,.025),R(s*36,Y),n=14,b=6)
  cheek=front_surface()
  for j in [-1,0,1]:
   dot('C96853',cheek(v(s*(.23+.016*j),-.088+(.009 if j==0 else 0),0),.001),(.01,.012,.01))
 part('Hair',v(0,.15,0),'Head')
 blob(hair,v(0,.091,-.092),(.824,.67,.629),n=18,b=10,k=.9)
 for s in [-1,1]:
  blob(hair,v(s*.345,.076,.093),(.114,.232,.162),R(-s*10),10)
  for j in range(3):blob(hair,v(s*(.383-j*.017),.09+j*.073,-.053),(.139,.164,.227),R(-s*10),10,6)
 for j in range(10 if i==1 else 8):
  t=j*2*pi/(10 if i==1 else 8)
  p=v(sin(t)*.29,.267+.016*sin(t*3),cos(t)*.197-.014)
  blob(hair,p,(.239,.212,.244),R(25*sin(t)),12,7)
 if i==1:
  for j in range(7):
   x=(j-3)*.093
   blob([hair,'352328'][j%2],v(x,.258+.024*sin(j*2),.25-x*x*1.09),(.168,.175,.158),n=12,b=7)
 else:
  for j in range(5):
   x=(j-2)*.122
   blob(hair,v(x,.286+.024*sin(j*2),.244-x*x),(.204,.235 if j==2 else .178,.166),R(-38 if i==0 else 36),12,7)
   if j==2:fringe=front_surface()
  for j in [0,1]:
   blob(hair,v(-.067+.153*j,.381,.047),(.225,.189,.179),R(-32 if j else 33))
  for j in range(3):
   blob('926049' if i==0 else 'D68A50',fringe(v(-.059+j*.03,.335,0),.001),(.014,.049,.009),R(-37 if i==0 else 37),7,5)
 if i==0:
  part('Blindfold',v(0,.02,0),'Head')
  # rounded woven blindfold, stitched top seam
  blob('202F4A',v(0,.029,-.026),(.906,.149,.819),n=28,b=9,k=.58)
  pad('263B59',v(0,.019,.329),(.612,.172,.138),None,16)
  seam=front_surface()
  for j in range(14):
   x=-.243+.037*j
   dash('7288A1',seam(v(x,.076,0),.001),seam(v(x+.016,.076,0),.001),.0028)
  part('Knot',v(0,.033,-.358),'Head')
  blob('263B59',v(0,.033,-.423),(.149,.134,.12))
  for s in [-1,1]:
   part('Tie'+str(s),v(0,0,-.39),'Knot')
   pad('263B59',v(.076*s,-.055,-.443),(.086,.219,.063),R(s*41))
 for s in [-1,1]:
  part('Eye'+str(s),v(.142*s,.013,.347),'Head')
  if i==0:
   pp=[v(s*(.147+.068*j),.012+.019*(1-j*j),.402-.003*j) for j in [-1,-.5,0,.5,1]]
   pipe('A9C8CC',pp,[.003,.009,.009,.009,.003])
  else:
   blob('482B28',v(.142*s,.015,.333),(.106,.137,.066),R(s*19,Y),16,9)
   blob('201C25',v(.14*s,.024,.355),(.078,.102,.042),R(s*19,Y),12,7)
   eye=front_surface()
   dot('FFF9E3',eye(v(.139*s-.014,.052,0),.002),(.032,.035,.014))
   dot('FFE4BF',eye(v(.139*s+.014,.004,0),.001),(.014,.014,.008))
  part('Brow'+str(s),v(.145*s,.148,.322),'Head')
  pipe(hair,[v(s*.065,.137,.329),v(s*.107,.151,.319),v(s*.169,.161,.296),v(s*.237,.135,.261)],[.013,.031,.027,.008],9,3)
 part('Head')
 blob(['F1867B','F49372','F49D7C'][i],v(0,-.064,.367),(.207,.164,.19) if i==0 else (.172,.14,.165),n=18,b=11)
 dot('FFC5A0',v(-.028,-.019,.435 if i==0 else .421),(.05,.021,.016),R(-16))
 if i!=2:
  part('Mouth',v(0,-.23,.287),'Head')
  blob('612C2D',v(0,-.217,.292),(.143,.063,.059),n=14,b=7)
  blob('ED826D',v(0,-.232,.321),(.072,.029,.013),n=10,b=5)
  for side in [-1,1]:pipe('612C2D',[v(side*.024,-.217,.321),v(side*.058,-.208,.315),v(side*.075,-.195,.305)],[.011,.009,.003])
  part('Moustache',v(0,-.154,.354),'Head')
  for s in [-1,1]:
   ps=[(.002,-.14,.378),(.065,-.14,.37),(.144,-.148,.344),(.212,-.198,.299),(.23,-.241,.271)] if i==0 else [(.0,-.132,.358),(.071,-.133,.353),(.142,-.145,.333),(.22,-.132,.301),(.257,-.098,.296),(.247,-.077,.302)]
   pipe(hair,[v(s*x,y,z) for x,y,z in ps],[.021,.061,.055,.031,.004] if i==0 else [.025,.051,.042,.026,.012,.002],10,3)
 if i==0:
  part('Head')
  for j in range(3):dot('815345',face(v(-.296+j*.021,-.127-.018*j,0),.002),(.026,.012,.02),R(37))
 if i==1:
  part('Phones',v(0,.27,0),'Head')
  points=[v(.454*cos(pi*j/18),.008+.53*sin(pi*j/18),-.035) for j in range(19)]
  pipe('472F30',points,.061,10)
  pipe('F4C852',[p+V((0,.034,.028)) for p in points],.047,9)
  for s in [-1,1]:
   def side(x,y,z):return v(x*s,y,z)
   blob('49302A',side(.394,-.032,.018),(.18,.432,.372),n=16,b=10,k=.64)
   blob('F3BA43',side(.492,-.032,.018),(.19,.392,.35),n=16,b=10,k=.65)
   blob('FFDC79',side(.558,-.03,.018),(.106,.326,.303),n=14,b=9,k=.76)
   for j in [-1,1]:
    dot('96A6A3',side(.593,.094*j,.094),(.036,.037,.037))
    dash('52505A',side(.611,.094*j-.008,.088),side(.611,.094*j+.008,.1),.003)
   for j in [-1,1]:dash('FFE6A9',side(.492+j*.015,-.06,.193),side(.518+j*.013,-.012,.194),.005)
   blob('FFFCDB',side(.61,-.033,.01),(.019,.171,.171),n=12,b=8)
   if s==1:
    for j in [-1,1]:dot(hair,side(.621,-.006,.01+.029*j),(.011,.027,.016))
    pipe(hair,[side(.622,-.047,-.032),side(.622,-.074,.01),side(.622,-.047,.052)],.006,6,3)
   else:
    pad('40585A',side(.621,-.032,-.024),(.012,.057,.035))
    for j in [-1,1]:dash('C65439',side(.619,-.054,.048+j*.021),side(.619,-.009,.048-j*.021),.007)
    blob('40585A',side(.624,-.032,.001),(.016,.089,.022),n=8,b=5)
 if i==2:
  part('Glasses',v(0,.018,.365),'Head')
  for s in [-1,1]:
   hoop('633E35',v(s*.146,.017,.396),.106,.012,Z,26)
   pipe('774937',[v(s*.252,.02,.395),v(s*.313,.034,.318),v(s*.384,.036,.086),v(s*.398,-.018,-.02)],.009)
  pipe('633E35',[v(-.044,.019,.398),v(0,.037,.407),v(.044,.019,.398)],.009,7,3)
  part('Pencil',v(-.391,0,0),'Head')
  seg('F4B044',v(-.459,.071,-.184),v(-.427,.091,.191),.035)
  seg('FF9686',v(-.462,.069,-.215),v(-.459,.071,-.179),.035)
  pipe('F3D6A0',[v(-.427,.091,.191),v(-.422,.094,.241)],[.02,.003])
  for z in (-.083,.092):seg('774937',v(-.39,.063,z),v(-.443+.085*z,.074,z),.025)
  part('Mask',v(0,-.18,.314),'Head')
  for s in [-1,1]:
   for j in [-1,1]:
    pipe('EBD9B4',[v(s*.19,-.185+j*.06,.317),v(s*.331,-.124+j*.041,.235),v(s*.415,-.052+.070*j,.092),v(s*.449,-.052+.068*j,.019),v(s*.454,-.052,.001)],.01,7,2)
  blob('F5E8CD',v(0,-.188,.285),(.509,.259,.229),n=22,b=12,k=.63)
  seam=front_surface()
  for j in range(26):
   a=j*2*pi/26
   def st(t):return seam(v(.206*sp(cos(t),.64),-.188+.098*sp(sin(t),.64),0),.0015)
   dash('BC936B',st(a),st(a+.119),.004)
  for s in [-1,1]:seg('895139',v(-.046,-.19+.041*s,.402),v(.046,-.19-.041*s,.402),.022,n=8)

def body(i):
 w=[.93,.797,.763][i];h=H-.33
 z=[.375,.322,.319][i]
 piping=['497CA8','C88228','AB5044'][i]
 part('Root',(0,0,0),None)
 part('Chest',(0,.696,0))
 blob(skin,(0,h+.055,0),(.354,.301,.334),k=.65)
 blob(shirt,(0,h-.178,0),(w*.928,.451,.547),n=18,b=10,k=.77)
 from mathutils.bvhtree import BVHTree
 torso=BVHTree.FromPolygons(geo[-1][2],geo[-1][3])
 hoop('DBAD7D' if i!=1 else 'B5512E',(0,h+.034,0),.182,.026,Y,16)
 mid=(h+.286)*.5
 blob(suit,(0,mid,.025),(w,h-.36,(z-.014)*2),n=22,b=14,k=.79,taper=[.108,.073,.214][i])
 # Narrow the lower bib where it meets the separate trouser legs.
 for p in geo[-1][2]:
  blend=max(0,min(1,(.61-p.y)/.21))
  p.z*=1-.29*blend
  p.x*=1-.084*blend
 for s in [-1,1]:
  # broad straps and their brass fasteners
  # Sample the shoulder all the way round, so the strap stays above the shirt.
  strap=[V((s*.162,mid+.063,z+.004)),V((s*.195,h-.21,z+.007))]
  for j in range(15):
   t=pi*j/14
   x=s*(.211+.036*sin(t)-.032*(j/14)**2)
   axis=V((0,sin(t),cos(t)))
   hit=torso.ray_cast(V((x,h-.178,0)),axis)[0]
   strap.append(hit+axis*.009)
  strap.append(V((s*.096,h-.24,-.267)))
  strap.append(V((0,mid+.085,-z+.058)))
  rr=[]
  for j,pt in enumerate(strap):
   tangent=(strap[min(j+1,len(strap)-1)]-strap[max(0,j-1)]).normalized()
   normal=X.cross(tangent).normalized()
   across=tangent.cross(normal).normalized()
   rr.append([pt+across*(.052*sp(cos(t*pi/6),.57))+normal*(.028*sp(sin(t*pi/6),.57)) for t in range(12)])
  rows(suit,[[strap[0]]]+rr+[[strap[-1]]])
  screw((s*.195,h-.21,z+.035))
  part('Leg'+str(s),(s*.188,.582,0))
  pad(suit,(s*.192,.47,0),(.361,.464,.452),n=12)
  pad(piping,(s*.192,.315,0),(.373,.089,.448))
  if i==0:
   pad('537BA4',(s*.197,.416,.222),(.185,.125,.036),R(s*7))
   for m in range(3):dash('D1DBD8',(s*.19-.061+m*.042,.382,.239),(s*.19-.039+m*.042,.382,.239),.004)
  part('Boot'+str(s),(s*.192,.241,.009),'Leg'+str(s))
  blob('432F30',(s*.205,.071,.055),(.393,.132,.539),n=14,b=7,k=.54)
  blob('744734',(s*.205,.157,.053),(.39,.237,.541),n=16,b=8,k=.66)
  boot=front_surface()
  pad('58392D',(s*.201,.225,-.035),(.387,.13,.377))
  for j in [0,1]:
   pipe('DDA562',[boot((s*.204+x,.247-j*.032),.004) for x in (-.083,0,.083)],.011,7)
  part('Chest')
 pocketY=mid+.094
 part('Kit',(0,pocketY,z),'Chest')
 if i==0:
  seg('96A6A3',(-.123,pocketY,.421),(-.142,pocketY+.18,.411),.022)
  seg('BE4A30',(-.137,pocketY+.137,.413),(-.159,pocketY+.244,.405),.055)
  pad('CF423C',(.096,pocketY+.119,z+.043),(.128,.13,.041),R(-17))
  dash('FFD6A0',(.046,pocketY+.178,z+.064),(.151,pocketY+.148,z+.064),.006)
 if i==1:
  seg('FF7F58',(.084,pocketY+.185,.362),(.092,pocketY+.218,.362),.033)
  seg('FFDB7C',(.065,pocketY,.362),(.084,pocketY+.184,.362),.033)
  pad('73412F',(-.379,.738,.131),(.216,.249,.259))
  pad('946747',(-.379,.799,.152),(.229,.115,.254))
  dot('F8C354',(-.369,.786,.284),(.04,.042,.022))
  for j in range(2):seg(['815C42','96A6A3'][j],(-.422+j*.07,.817,.196),(-.438+j*.088,.948,.222),.052,n=8)
 if i==2:
  pad('376A64',(.02,pocketY+.065,z+.006),(.205,.168,.051),R(9))
  pad('F9E7BD',(.016,pocketY+.066,z+.022),(.176,.157,.029),R(9))
  for j in range(4):seg('855F42',(-.057+.041*j,pocketY+.124+.006*j,z+.033),(-.057+.041*j,pocketY+.154+.007*j,z+.034),.014,n=7)
  pad('946747',(.363,.755,.181),(.071,.139,.084))
  hoop('F5C967',(.369,.674,.238),.055,.011,Z,16)
  seg('946747',(.363,.746,.184),(.369,.727,.248),.033)
  for j in range(2):seg('96A6A3',(.356+j*.027,.625,.239),(.336+j*.076,.527,.24),.022,n=7)
 pad(piping,(0,pocketY,z+.047),(.37,.208,.06))
 pad(suit,(0,pocketY+.009,z+.064),(.354,.194,.052))
 seam=front_surface()
 for j in range(6):
  x=-.143+j*.054
  dash('FFE5BD',seam((x,pocketY+.069),.001),seam((x+.027,pocketY+.069),.001),.0036)
 # embroidered three-bar shop badge
 pad('F5E8CD',(0,pocketY-.005,z+.092),(.141,.075,.018))
 for j in [-1,0,1]:pad('35484A',(j*.031,pocketY-.006,z+.101),(.018,.042,.009),R(16),8)
 if i!=2:
  for x,h,d in [(.109,-.146,.04),(.135,-.183,.027),(.16,-.147,.017)]:
   dot(['516877','AD7633'][i],(x,pocketY+h,z+.004), (d,d*.81,.028))
def arms(i):
 for s in [-1,1]:
  S=str(s);q=R(-s*126)
  a=V((s*[.373,.369,.316][i],H-.455,0));b=a+q@(Y*.313);w=a+q@(Y*.613)
  part('Upper'+S,a,'Chest')
  seg(shirt,a,b,.229)
  blob(shirt,a+q@(Y*.09),(.276,.329,.28),q,12,7,.63)
  pad(['EEDBB5','CA532C','EBD8B5'][i],a+q@(Y*.23),(.268,.085,.262),q)
  part('Fore'+S,b,'Upper'+S)
  seg(skin,b-q@(Y*.044),w,.176)
  blob(skin,b,(.187,.193,.192))
  part('Hand'+S,w,'Fore'+S)
  def pt(x,y,z):return w+q@V((s*x,y,z))
  pad([leather,'CE903F','B35044'][i],pt(0,.005,0),(.215,.092,.174),q)
  pad(glove,pt(0,.034,0),(.223,.054,.187),q)
  blob(glove,pt(0,.118,0),(.234,.217,.145),q,12,8,.66)
  pad(['B78256','E3C99F','E3C99F'][i],pt(0,.115,-.071),(.134,.089,.02),q)
  for j in range(5):
   x=(j-1.5)*.054
   base=pt(x,.186-.012*abs(1.5-j),.009) if j!=4 else pt(-.085,.079,.028)
   length=[.145,.159,.143,.118,.129][j]
   direct=q@R(s*((1.5-j)*6 if j!=4 else 49))@Y
   mid=base+direct*length*.47
   part('F'+str(j)+'a'+S,base,'Hand'+S)
   seg(glove,base,mid,.057 if j!=4 else .082,.72,8)
   part('F'+str(j)+'b'+S,mid,'F'+str(j)+'a'+S)
   seg(glove,mid,base+direct*length,.055 if j!=4 else .069,.78,8)
cols=[]
people=[]
for i,name in enumerate(['Riza','Sevket','Nuri']):
 geo=[];bones={}
 H=[1.709,1.815,1.614][i]
 suit=['729FC8','E9B84F','D77865'][i]
 shirt=['F5E8CD','D86634','F5E8CD'][i];skin=['FAB387','E79A69','F2AE7E'][i]
 hair=['683D2F','2E2326','A25A32'][i]
 leather='946747';glove=['C89263','FFF1D3','F5E8CD'][i]
 body(i);head(i);arms(i)
 people.append((name,geo,bones))
 print('RAW',name,len(bones),sum(len(f)-2 for _,_,_,ff in geo for f in ff),flush=True)
exec(compile(open(root+'/Sanat/Rig.py',encoding='utf-8-sig').read(),'Rig.py','exec'))




