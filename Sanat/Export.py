sc=bpy.context.scene
bpy.context.view_layer.update()
dg=bpy.context.evaluated_depsgraph_get()
with open(root+'/Usta/Assets/Resources/Atolye.bytes','wb') as f:
 for k,objs in groups.items():
  data=bytearray();indices=[];seen={}
  for o in objs:
   ev=o.evaluated_get(dg);me=ev.to_mesh();me.calc_loop_triangles()
   name=o.data.materials[0].name
   color=egea_renk(o.data.materials[0]) if k=='Sedan' else bytes.fromhex(name[:6])+bytes([255 if name.endswith('!') else 154 if name.endswith('+') else 38])
   m=o.matrix_world.copy();m.translation-=offsets[k]
   normal_matrix=m.to_3x3().inverted_safe().transposed()
   vs=[P(m@v.co) for v in me.vertices]; ns=[P((normal_matrix@a.vector).normalized() if k=='Sedan' else m.to_3x3()@a.vector) for a in me.corner_normals]
   for t in me.loop_triangles:
    for a,b in zip(t.vertices,t.loops):
     v=struct.pack('<6f',*vs[a],*ns[b])+color
     if v not in seen:seen[v]=len(seen);data.extend(v)
     indices.append(seen[v])
   ev.to_mesh_clear()
  f.write(bytes([len(k)])+k.encode()+struct.pack('<ii',len(seen),len(indices))+data+struct.pack('<%di'%len(indices),*indices))
  print(k,len(seen),flush=True)
# Articulated cat parts are assembled in the runtime.
for key in groups:
 if key.startswith('Tekir'):
  for o in groups[key]:o.hide_render=True;o.hide_set(True)
# Blender presentation layout
for o in groups['Cat']+groups['Spanner']:o.hide_render=True
sc.world=bpy.data.worlds.new('Sky');sc.world.use_nodes=True;sc.world.node_tree.nodes['Background'].inputs[0].default_value=(.52,.67,.85,1)
def light(p,energy,w,col):
 bpy.ops.object.light_add(type='AREA',location=P(p));o=bpy.context.object;o.rotation_euler=(-o.location).to_track_quat('-Z','Y').to_euler();o.data.energy=energy;o.data.size=w;o.data.color=col
light((4,6,-4),620,4,(1,.78,.59));light((-3,5,3),730,4,(1,.91,.69))
bpy.ops.object.camera_add();cam=bpy.context.object;sc.camera=cam
sc.render.engine='CYCLES';sc.cycles.samples=7;sc.cycles.use_denoising=True
sc.render.resolution_x=1280;sc.render.resolution_y=800;sc.render.resolution_percentage=100
sc.view_settings.view_transform='AgX';sc.view_settings.look='AgX - Medium High Contrast'
from pathlib import Path
import runpy
runpy.run_path(root+'/Sanat/Egea/GarajSunum.py')['sunum'](Path(root))
