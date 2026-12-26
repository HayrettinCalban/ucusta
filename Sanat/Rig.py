# Shared sRGB colour atlas and subtle brushed cloth grain.
grid=8 if len(cols)<=64 else 12
print('colors',len(cols),flush=True)
im=bpy.data.images.new('UstaKumas',width=1024,height=1024,alpha=False)
yy,xx=np.indices((1024,1024));atlas=np.ones((1024,1024,4),dtype='f')
swatch=np.array([[int(c[j:j+2],16)/255 for j in (0,2,4)] for c in cols])
tints=swatch[np.minimum(len(cols)-1,(yy*grid//1024)*grid+xx*grid//1024)]
grain=np.random.default_rng(307).normal(0,.019,(1024,1024))+.012*np.sin(xx*2.09+yy*1.33)
atlas[:,:,:3]=np.clip(tints*(1+grain[:,:,None]),0,1)
im.pixels.foreach_set(atlas.ravel());im.filepath_raw=dst+'UstaKumas.png';im.file_format='PNG';im.save()
fabric=bpy.data.materials.new('UstaKumas');fabric.use_nodes=True
nt=fabric.node_tree;tex=nt.nodes.new('ShaderNodeTexImage');tex.image=im
bs=nt.nodes.get('Principled BSDF');bs.inputs['Roughness'].default_value=.79
nt.links.new(tex.outputs['Color'],bs.inputs['Base Color'])
def string(f,k):f.write(bytes([len(k)])+k.encode())
def export(name,geo,bones,hands=False):
 arm=bpy.data.armatures.new(name);rig=bpy.data.objects.new(name,arm)
 sc.collection.objects.link(rig);bpy.context.view_layer.objects.active=rig
 bpy.ops.object.mode_set(mode='EDIT')
 ids=list(bones)
 for k,(p,parent) in bones.items():
  bone=arm.edit_bones.new(k);bone.head=P(p);bone.tail=P(p)+V((0,0,.073))
  if parent:bone.parent=arm.edit_bones[parent]
  if k.startswith('Upper'):bone.tail=P(bones[k.replace('Upper','Fore')][0])
  elif k.startswith('Fore'):bone.tail=P(bones[k.replace('Fore','Hand')][0])
  elif k.startswith('Hand'):bone.tail=P(bones[k.replace('Hand','F1a')][0])
  elif k[0]=='F' and k[1].isdigit():
   if k[2]=='a':bone.tail=P(bones[k.replace('a','b')][0])
   else:bone.tail=bone.head+(bone.head-P(bones[k.replace('b','a')][0]))
  if (bone.tail-bone.head).length<.001:bone.tail=bone.head+V((0,0,.06))
 bpy.ops.object.mode_set(mode='OBJECT')
 verts=[];faces=[];uv=[];owner=[];weights={k:[] for k in ids}
 for k,c,vs,fs in geo:
  if hands and not (k.startswith(('Fore','Hand')) or (k[0]=='F' and k[1].isdigit())):continue
  a=cols.index(c)
  start=len(verts)
  for p in vs:
   owner.append(k);weights[k].append(len(verts));verts.append(P(p))
   uv.append(((a%grid+.5+.376*sin(p.x*17+p.z*13))/grid,(a//grid+.5+.381*sin(p.y*17+p.z*4))/grid))
  faces.extend([[start+j for j in f] for f in fs])
 me=bpy.data.meshes.new(name);me.from_pydata(verts,[],faces);me.update()
 bm=bmesh.new();bm.from_mesh(me);bmesh.ops.recalc_face_normals(bm,faces=list(bm.faces));bm.to_mesh(me);bm.free()
 for p in me.polygons:p.use_smooth=True
 lay=me.uv_layers.new(name='UVMap')
 for l in me.loops:lay.data[l.index].uv=uv[l.vertex_index]
 ob=bpy.data.objects.new(name+'_Skin',me);sc.collection.objects.link(ob)
 me.materials.append(fabric)
 for k,indices in weights.items():
  if indices:ob.vertex_groups.new(name=k).add(indices,1,'REPLACE')
 ob.parent=rig;ob.modifiers.new('Deform','ARMATURE').object=rig
 shapeNames=['Blink','BrowUp','BrowFrown']
 if not name.startswith('Nuri'):shapeNames+=['Talk']
 if name.startswith('Nuri'):shapeNames+=['Breath']
 if not hands:
  ob.shape_key_add(name='Basis')
  for tag in shapeNames:
   sh=ob.shape_key_add(name=tag,from_mix=False);sh.value=0
   for k,indices in weights.items():
    if not ((tag=='Blink' and k.startswith('Eye'))or(tag.startswith('Brow')and k.startswith('Brow'))or(tag=='Talk' and k=='Mouth')or(tag=='Breath' and k=='Mask')):continue
    p=bones[k][0]
    for j in indices:
     v=P(verts[j]);a=v-p
     if tag=='Blink':v.y=p.y+.075*a.y-.007
     if tag=='BrowUp':v.y+=.042
     if tag=='BrowFrown':v.y+=a.x*(1 if p.x>0 else -1)*.41-.024
     if tag=='Talk':v.y=p.y+a.y*1.59-.012;v.x*=1.14;v.z+=.011
     if tag=='Breath':v.z+=.012
     sh.data[j].co=P(v)
 me.calc_loop_triangles()
 print('TRIS',name,len(me.loop_triangles),flush=True)
 if not hands:
  f=out;string(f,name)
  f.write(struct.pack('<iii',len(bones),len(verts),len(me.loop_triangles)))
  for k,(p,parent) in bones.items():
   string(f,k);f.write(struct.pack('<i3f',ids.index(parent) if parent else -1,*p))
  for j,v in enumerate(me.vertices):
   f.write(struct.pack('<8fB',*P(v.co),*P(v.normal),*uv[j],ids.index(owner[j])))
  for a in me.loop_triangles:f.write(struct.pack('<3H',*reversed(a.vertices[:])))
  f.write(bytes([len(shapeNames)]))
  for tag in shapeNames:
   string(f,tag);ds=[]
   for j,v in enumerate(ob.data.shape_keys.key_blocks[tag].data):
    delta=v.co-me.vertices[j].co
    if delta.length>.00001:ds.append(struct.pack('<H3f',j,*P(delta)))
   f.write(struct.pack('<i',len(ds))+b''.join(ds))
 bpy.ops.object.select_all(action='DESELECT');rig.select_set(True);ob.select_set(True)
 bpy.context.view_layer.objects.active=rig
 bpy.ops.export_scene.fbx(filepath=dst+name+'.fbx',use_selection=True,add_leaf_bones=False,use_mesh_modifiers=False,bake_anim=False,path_mode='RELATIVE',axis_forward='-Z',axis_up='Y')
 return rig,ob
rigs=[];gloves=[]
with open(res+'Ustalar.bytes','wb') as out:
 for name,geo,bones in people:
  rigs.append(export(name,geo,bones))
  g=export(name+'_FPS',geo,bones,True);gloves.append(g)
  for o in g:o.hide_render=True;o.hide_set(True)
# studio setup
sc.world=bpy.data.worlds.new('Dawn');sc.world.use_nodes=True
sc.world.node_tree.nodes['Background'].inputs[0].default_value=(.68,.74,.89,1)
def lamp(p,energy,w,col):
 bpy.ops.object.light_add(type='AREA',location=P(p));o=bpy.context.object;o.rotation_euler=(P((0,1,0))-o.location).to_track_quat('-Z','Y').to_euler();o.data.energy=energy;o.data.size=w;o.data.color=col
lamp((-3,5,4),540,4,(1,.81,.65));lamp((3,4,-3),740,3,(1,.86,.69))
bpy.ops.object.camera_add();cam=bpy.context.object;sc.camera=cam
def camera(p,aim,width):
 cam.location=P(p);cam.rotation_euler=(P(aim)-cam.location).to_track_quat('-Z','Y').to_euler();cam.data.type='ORTHO';cam.data.ortho_scale=width
bpy.ops.mesh.primitive_plane_add(size=200,location=(0,0,-.002))
floor=bpy.context.object;mat=bpy.data.materials.new('Studio');mat.use_nodes=True
mat.node_tree.nodes.get('Principled BSDF').inputs['Base Color'].default_value=(.33,.505,.451,1)
floor.data.materials.append(mat)
for i,(arm,ob) in enumerate(rigs):
 arm.location=P(((1-i)*2.37,0,0))
camera((0,1.74,9),(0,1.11,0),7.45)
im.pack()
sc.render.resolution_x=1650;sc.render.resolution_y=650
bpy.ops.wm.save_as_mainfile(filepath=root+'/Sanat/Ustalar.blend')
def snap(k):
 sc.render.filepath=root+'/Gorseller/'+k+'.png';bpy.ops.render.render(write_still=True)
snap('APoz')
for i,(arm,ob) in enumerate(rigs):
 arm.location=P(((1-i)*1.636,0,0))
 arm.rotation_euler[2]=(1-i)*.25
 for s in (-1,1):
  a=arm.pose.bones['Upper'+str(s)]
  a.rotation_mode='QUATERNION'
  a.rotation_quaternion=a.bone.matrix_local.to_quaternion().inverted()@Q((0,1,0),s*.568)@a.bone.matrix_local.to_quaternion()
camera((0,1.89,9),(0,1.1,0),5.18)
sc.render.resolution_x=1580;sc.render.resolution_y=880
snap('Ustalar')
if '--sheets' in sys.argv:exec(compile(open(root+'/Sanat/Referans.py',encoding='utf-8-sig').read(),'Referans.py','exec'))


