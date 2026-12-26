# Local axes: +Z nose, +Y up. All articulated parts have their own pivots.
fur='EE913D'; stripe='BE592A'; milk='FFEDC6'; iris='487769'
group('TekirGovde')
ball(fur,(0,0,0),(.302,.29,.52),n=28)
ball(milk,(0,-.04,.154),(.217,.237,.235))
# Tapered stripes follow the surface of the body rather than protruding.
for j in (-1,0,1):
 b=bmesh.new()
 prev=None
 for i in range(29):
  a=(i-14)*.083
  row=[]
  for edge in (-1,1):
   z=.091*j+edge*.021*(1-(abs(i-14)/14)**2*.94)
   r=math.sqrt(1-(z/.26)**2)
   row.append(b.verts.new(P((.152*r*sin(a),.146*r*cos(a),z))))
  if prev:b.faces.new([prev[0],row[0],row[1],prev[1]])
  prev=row
 obj(b,stripe,(0,0,0))
group('TekirBas')
ball(fur,(0,0,0),(.354,.289,.296),n=32)
for s in (-1,1):
 ball(milk,(s*.044,-.048,.133),(.114,.084,.058))
 for j in (-1,1):
  line('824736',(s*.079,-.041+j*.008,.153),(s*.194,-.041+j*.027,.14),.0023,7)
 for j in range(2):
  ball(stripe,(s*.15,-.022+j*.036,.056),(.038,.018,.079),rot(Y,-s*36))
for j in (-1,0,1):
 ball(stripe,(j*.037,.109,.086),(.019,.076,.022),rot(X,-43))
ball('924137',(0,-.022,.162),(.038,.024,.022))
line(brown,(0,-.03,.16),(0,-.051,.16),.003)
for s in (-1,1):
 tube(brown,[(0,-.051,.16),(s*.017,-.061,.16),(s*.032,-.055,.16)],.003)
group('TekirKulak')
cyl(fur,(0,.05,0),.085,.146,(0,1,0),.008,3,.008)
ball('F58678',(0,.044,.032),(.057,.083,.017),rot(X,-14))
group('TekirGoz')
ball(iris,(0,0,0),(.064,.075,.037))
ball('241E24',(0,0,.012),(.046,.064,.029))
ball(white,(-.01,.016,.025),(.017,.019,.011))
group('TekirUyku')
tube(brown,[(-.031,.006,0),(-.015,-.004,.005),(0,-.006,.006),(.015,-.004,.005),(.031,.006,0)],.0045)
group('TekirBut')
ball(fur,(0,-.018,0),(.131,.173,.147))
group('TekirBacak')
ball(fur,(0,.5,0),(.094,1.42,.096))
group('TekirPati')
ball(milk,(0,0,.012),(.096,.071,.126))
for x in (-.018,.018):line('DAA572',(x,.013,.068),(x,-.006,.074),.0017,6)
for j,c in enumerate([fur,stripe,milk]):
 group('TekirKuyruk'+str(j))
 ball(c,(0,0,0),(.076,.076,.106),n=12)

