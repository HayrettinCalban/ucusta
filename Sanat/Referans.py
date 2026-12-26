# Neutrally lit turnarounds. Left to right: front, 3/4, side, back.
sc.render.resolution_x=2000;sc.render.resolution_y=760
sc.cycles.samples=6
camera((0,1.27,10),(0,1.103,0),7.16)
bpy.context.view_layer.update();deps=bpy.context.evaluated_depsgraph_get()
for rig,ob in rigs:ob.hide_render=True
for i,(arm,ob) in enumerate(rigs):
 objs=[]
 for j,angle in enumerate([0,38,90,180]):
  m=bpy.data.meshes.new_from_object(ob.evaluated_get(deps))
  a=bpy.data.objects.new('View',m);sc.collection.objects.link(a)
  a.rotation_euler[2]=math.radians(angle if i!=2 else -angle)
  a.location=P(((1.5-j)*1.751,0,.01));objs.append(a)
 snap('Referans/'+people[i][0])
 for o in objs:o.hide_render=True

