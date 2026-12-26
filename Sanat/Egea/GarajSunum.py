# Garajın içinden, tavan ve duvarların önünden çekim yap.
import bpy
from pathlib import Path
from mathutils import Vector
def sunum(proje):
    sc=bpy.context.scene
    cam=sc.camera
    def aci(p,aim,mm):
        cam.location=p
        cam.rotation_euler=(Vector(aim)-cam.location).to_track_quat('-Z','Y').to_euler()
        cam.data.type='PERSP'
        cam.data.lens=mm
        cam.data.clip_start=.03
    for o in sc.objects:
        grup=o.name.partition('.')[0]
        if grup=='Nap':o.location+=Vector((-1.55,.72,0))
        if grup=='Kettle':o.location+=Vector((3.67,-.19,1.07))
        if grup in ('Cat','Spanner','CaySeker','Tea','Book','Leaf','Diagram'):
            o.hide_render=True
            o.hide_set(True)
    for ob in sc.objects:
        if ob.type=='LIGHT':ob.data.energy=1000
    for i,(pos,power,size) in enumerate([((1.8,-2.45,3.55),360,2.55),((-.82,-1.1,3.4),124,1.65)]):
        light=bpy.data.lights.new('Servis',type='AREA')
        light.energy=power
        light.size=size
        obj=bpy.data.objects.new('Servis',light)
        sc.collection.objects.link(obj)
        obj.location=pos
        obj.rotation_euler=(Vector((0,-.13,.73))-obj.location).to_track_quat('-Z','Y').to_euler()
    aci((3.09,-3.6,3.15),(0,.78,1.14),29)
    sc.render.filepath=str(proje/'Gorseller/Garaj.png')
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(proje/'Sanat/Ucler.blend'),compress=True)
    if '--hizli' not in __import__('sys').argv:
        bpy.ops.render.render(write_still=True)
        aci((.84,-2.98,3.43),(0,-.13,1.19),37)
        sc.render.filepath=str(proje/'Gorseller/Motor.png')
        bpy.ops.render.render(write_still=True)
if __name__=='__main__':
    sunum(Path(bpy.data.filepath).resolve().parents[1])
