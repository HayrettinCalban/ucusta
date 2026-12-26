
# Stüdyo
studio=group('09   Stüdyo   /   Işık ve kameralar')
world=bpy.data.worlds.new('Çelik mavisi')
S.world=world;world.use_nodes=True
bg=world.node_tree.nodes.get('Background')
bg.inputs[0].default_value=(.37,.445,.56,1)
bg.inputs[1].default_value=.49
floor=mesh('Sonsuz fon',floorMat,[(-2500,-2500,-.0006),(2500,-2500,-.0006),(2500,2500,-.0006),(-2500,2500,-.0006)],[(0,1,2,3)],False)
def point(ob,p,t):
    ob.location=p
    ob.rotation_euler=(V(t)-V(p)).to_track_quat('-Z','Y').to_euler()
    return ob
def area(name,p,t,w,h,power,c):
    data=bpy.data.lights.new(name,'AREA')
    data.shape='RECTANGLE';data.size=w;data.size_y=h;data.energy=power;data.color=c
    return point(link(name,data),p,t)
area('01 • Ana ışık',(-3.6,-3.5,5.8),(0,-.5,.8),4.5,2.5,670,(1,.935,.856))
area('02 • Sağ şerit',(4.3,.7,3.3),(0,0,.8),5.2,1.21,610,(.75,.86,1))
area('03 • Tavan',(-.4,1.66,6.3),(0,.3,0),3.1,4.5,650,(.91,.95,1))
area('04 • Arka kontur',(-1.1,5,3.7),(0,1,1),4.2,1.35,850,(.694,.866,1))
area('05 • Ön dolgu',(.4,-5.4,2.4),(0,-1,.39),3.4,1.1,248,(1,.965,.909))
area('06 • Eşik',(-4.7,1.7,2.3),(0,.4,.5),4,.64,335,(.72,.856,1))
def camera(name,p,t,lens):
    data=bpy.data.cameras.new(name)
    data.lens=lens;data.clip_start=.02;data.clip_end=4000
    return point(link(name,data),p,t)
cams={
    'Acik':(camera('01   Servis',(-4.9,-7.14,3.88),(0,-.208,.86),56),1),
    'Kapali':(camera('02   Ön çapraz',(-4.96,-6.4,2.76),(0,-.14,.696),55),60),
    'MotorBolmesi':(camera('03   Kaput içi',(-.962,-3.87,3.17),(0,-1.474,.75),52),1),
    'Arka':(camera('04   Arka çapraz',(4.74,6.49,2.83),(0,.15,.712),55),60),
    'Yan':(camera('05   Profil',(-10.25,-.02,3.08),(0,0,.72),68),60)}
S.render.engine='CYCLES'
try:
    prefs=bpy.context.preferences.addons['cycles'].preferences
    prefs.compute_device_type='OPTIX'
    prefs.refresh_devices()
    for device in prefs.devices: device.use=(device.type=='OPTIX')
    if any(d.use for d in prefs.devices):S.cycles.device='GPU'
except Exception:pass
S.render.image_settings.file_format='PNG'
S.render.resolution_percentage=100
S.view_settings.view_transform='AgX'
S.view_settings.look='AgX - Medium High Contrast'
S.view_settings.exposure=-.42
S.cycles.max_bounces=7
S.cycles.use_denoising=True
S.cycles.samples=56
S.render.resolution_x=1920;S.render.resolution_y=1280
def show(k):
    cam,f=cams[k]
    S.frame_set(f)
    S.camera=cam
show('Acik')
bpy.context.view_layer.update()
# Grupları araca bağla. Yerel düzenleme için parça merkezlerini geometrinin içine al.
group('00   Araç kontrolü')
car=pivot('ARAÇ   |   Vora Sena',(0,0,0),.29)
car['Yön']='Ön −Y, yukarı +Z. Boyutlar metre cinsindendir.'
car['Kaput']='1. kare açık, 60. kare kapalı.'
car['Motor bölmesi']='Merkezdeki boş hacim 1,06 × 1,00 × 0,49 m.'
for ob in list(S.objects):
    if ob.name in studio.objects or ob==car:continue
    if ob.type in {'MESH','CURVE'} and ob.location.length<1e-6:
        center=sum((V(q) for q in ob.bound_box),V((0,0,0)))/8
        ob.data.transform(Matrix.Translation(-center))
        ob.location=center
    if not ob.parent:ob.parent=car
for ob in studio.objects:ob.hide_set(True)
bpy.context.view_layer.update()
bpy.ops.object.select_all(action='DESELECT')
bpy.context.view_layer.objects.active=hood
hood.select_set(True)
for screen in bpy.data.screens:
    for area in screen.areas:
        if area.type=='VIEW_3D':
            space=area.spaces.active
            space.overlay.show_relationship_lines=False
            space.overlay.show_floor=False
            space.overlay.show_axis_x=False;space.overlay.show_axis_y=False
            space.overlay.show_cursor=False
            space.overlay.show_object_origins=False
            space.overlay.show_extras=False
            space.shading.type='SOLID'
            space.shading.light='STUDIO'
            space.shading.studio_light='paint.sl'
            space.shading.color_type='MATERIAL'
            space.shading.show_cavity=True
            space.shading.cavity_type='WORLD'
            space.shading.curvature_ridge_factor=.72
            space.shading.curvature_valley_factor=.85
            space.shading.show_specular_highlight=True
            space.clip_start=.01;space.clip_end=5000
            region=space.region_3d
            space.lens=77
            region.view_location=(.049,-.356,.68)
            region.view_rotation=S.camera.rotation_euler.to_quaternion()
            region.view_distance=7.28
            region.view_perspective='PERSP'
        if area.type=='PROPERTIES':
            area.spaces.active.context='OBJECT'
# Set useful names for internal data blocks and embed the brief.
S.render.filepath='//Cikti/Egea_'
txt=bpy.data.texts.new('01  •  TALİMATLAR.md')
txt.write((HERE/'TALIMATLAR.md').read_text(encoding='utf-8-sig'))
for area in bpy.context.screen.areas:
    if area.type=='TEXT_EDITOR':area.spaces.active.text=txt
if '--kaydet' in args:
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(HERE/'Egea.blend'),compress=True)
if '--taslak' in args:
    S.cycles.samples=6
    S.render.resolution_x=1050;S.render.resolution_y=700
for k in args:
    if k in cams:
        show(k)
        S.render.filepath=str((TEMP if '--taslak' in args else IMAGES)/(k+'.png'))
        bpy.ops.render.render(write_still=True)
