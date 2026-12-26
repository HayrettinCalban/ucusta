"""Blender --background Egea.blend --python-exit-code 1 --python Denetle.py"""
import bpy, math
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
from pathlib import Path
S=bpy.context.scene
D=Path(__file__).resolve().parent
hood=next(x for x in S.objects if x.name.startswith('KAPUT   |'))
skin=next(x for x in hood.children if 'Dış sac' in x.name)
wheels=[o for o in S.objects if o.type=='EMPTY' and 'Tekerlek X' in o.name]
assert len(wheels)==4
assert len(hood.children)>10
assert S.frame_current==1
scenebg=[c for c in S.collection.children if c.name.startswith('09')][0]
report=[]
def log(txt):
    print(txt,flush=True)
    report.append(txt)
def geometry(objects):
    vert=[];tri=[];owner=[]
    deps=bpy.context.evaluated_depsgraph_get()
    for ob in objects:
        if ob.type not in {'MESH','CURVE','FONT'}:continue
        ev=ob.evaluated_get(deps)
        m=ev.to_mesh()
        idx=len(vert)
        vert.extend(ev.matrix_world@x.co for x in m.vertices)
        tri.extend(tuple(i+idx for i in t.vertices) for t in m.loop_triangles)
        owner.extend([ob.name]*len(m.loop_triangles))
        ev.to_mesh_clear()
    return vert,tri,owner
def bvh(v,t):return BVHTree.FromPolygons(v,t,all_triangles=True)
def box_test(v,t,o):
    # Even the triangle bounding boxes must be outside the working space.
    # Same test for moving parts in the closed pose (the lowest position).
    bounds=((-0.53,.53),(-1.99,-.99),(.26,.75))
    def flag(pt):
        val=0
        for j,(lo,hi) in enumerate(bounds):
            if pt[j]<lo:val|=1<<(2*j)
            if pt[j]>hi:val|=2<<(2*j)
        return val
    ids=[flag(p) for p in v]
    return set(o[i] for i,(a,b,c) in enumerate(t) if not (ids[a]&ids[b]&ids[c]))
S.frame_set(60)
assert abs(hood.rotation_euler.x)<1e-5
shell=[ob for ob in S.objects if ob not in hood.children and ob.name not in scenebg.objects]
v,t,o=geometry(shell)
hv,ht,ho=geometry(hood.children)
log(f'Kaput kapalı. Araç toplam {len(t)+len(ht):,} üçgen (değiştiriciler, eğriler ve yazılar dahil).')
log('Kapalı boyutlar, aynalar dahil, X Y Z (m)  '+str([round(max(p[i] for p in v+hv)-min(p[i] for p in v+hv),3) for i in range(3)]))
hits=box_test(v,t,o)|box_test(hv,ht,ho)
log(f'1,06 × 1,00 × 0,49 m merkez hacmine giren parçalar  {list(hits)}')
assert not hits
tree=bvh(v,t)
# Vertical and horizontal samples
checks=0
for i in range(25):
    for j in range(21):
        p=V((-.53+1.06*i/24,-1.99+j/20,.972))
        hit,_,idx,dist=tree.ray_cast(p,(0,0,-1),1)
        assert hit and 'taban sacı' in o[idx] and abs(hit.z-.242)<.001,(hit,o[idx] if hit else '?')
        checks+=1
for z in [.26,.37,.54,.676,.74]:
    for i in range(21):
        for p,d,dist in [((-.53,-1.99+i/20,z),(1,0,0),1.06),((-.53+1.06*i/20,-1.99,z),(0,1,0),1)]:
            assert not tree.ray_cast(p,d,dist)[0]
            checks+=1
log(f'Bölme sınırları içinde {checks} ışın kontrolü geçti. Taban yüksekliği 0,242 m.')
fixed=[ob for ob in shell if ob.name.startswith(('Lamine ön cam','Silecek','A sütunu','Cam alt kaydı','Ön cam fitili'))]
wv,wt,wo=geometry(fixed)
wind=bvh(wv,wt)
# Sample evaluated keyframe transforms in each frame, including the hood liner.
local=[hood.matrix_world.inverted()@p for p in hv]
old=-100
for f in range(1,61):
    S.frame_set(f)
    an=math.degrees(hood.rotation_euler.x)
    assert an>old
    old=an
    pts=[hood.matrix_world@p for p in local]
    collision=bvh(pts,ht).overlap(wind)
    assert not collision,(f,[(ho[i],wo[j]) for i,j in collision[:6]])
S.frame_set(1)
assert abs(math.degrees(hood.rotation_euler.x)+68)<.001
log('60 kare tarandı. Ön cam, cam alt kaydı, ön cam fitili, silecekler ve A sütunları ile kaput arasında kesişme yok.')
log(f'Kaput açıklığı 68°. Kaput grubunda {len(hood.children)} hareketli parça. Dört ayrı tekerlek ekseni.')
assert not [f.name for f in bpy.data.fonts if f.filepath and f.filepath!='<builtin>' and not f.packed_file]
if bpy.data.filepath:
    (D/'Denetim.txt').write_text('\n'.join(report)+'\n',encoding='utf8')

