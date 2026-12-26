"""blender -b Sanat/Ucler.blend -P Sanat/MotorGorunum.py"""
import bpy
from pathlib import Path
from mathutils import Vector

sc=bpy.context.scene
cam=sc.camera
out=Path(bpy.data.filepath).resolve().parents[1]/'Gorseller'/'MultiJet'
out.mkdir(parents=True,exist_ok=True)
sc.render.resolution_x=1600
sc.render.resolution_y=1050
sc.cycles.samples=10
cam.data.clip_start=.02
for name,eye,target,lens in [
    ('Motor',(.12,-2.12,3.48),(-.035,-.217,.9),37),
    ('Servis',(-.16,-.68,2.57),(0,-.014,.81),42),
    ('Tezgah',(0,-2.48,2.62),(0,-.599,1.04),34)]:
    cam.location=eye
    cam.rotation_euler=(Vector(target)-cam.location).to_track_quat('-Z','Y').to_euler()
    cam.data.lens=lens
    sc.render.filepath=str(out/(name+'.png'))
    bpy.ops.render.render(write_still=True)
