"""Atolye.py için Egea.blend'in açık kaputlu oyun kopyasını oluştur."""
def egea_ekle():
    sahne=bpy.context.scene
    with bpy.data.libraries.load(root+'/Sanat/Egea/Egea.blend', link=False) as (kaynak,hedef):
        # Mine gölgelendiricisi opak. Cam gerisindeki kabin ve stüdyo pakete girmez.
        hedef.collections=sorted(n for n in kaynak.collections if n[:2] in {'00','01','02','03','04','06','07','08'})
    katman=bpy.data.collections.new('Egea • Servis')
    sahne.collection.children.link(katman)
    for koleksiyon in hedef.collections:katman.children.link(koleksiyon)
    arac=next(o for o in katman.all_objects if o.name.startswith('ARAÇ '))
    kaput=next(o for o in katman.all_objects if o.name.startswith('KAPUT '))
    sahne.frame_set(1)
    assert abs(kaput.rotation_euler.x+math.radians(68))<.0001
    kaput.animation_data_clear()
    kaput.rotation_euler.x=math.radians(-68)
    arac.scale=(1.23,)*3
    arac.location=(0,1.752,.001)
    for o in katman.all_objects:
        if o.type not in {'FONT','MESH','CURVE'}:continue
        if o.type=='CURVE':o.data.bevel_resolution=0
        if o.type=='FONT':o.data.resolution_u=3;o.data.bevel_resolution=0
        for md in o.modifiers:
            if md.type=='BEVEL':md.segments=2 if md.width>.005 else 1
        groups['Sedan'].append(o)
    bpy.context.view_layer.update()

def egea_renk(m):
    # Atölye'nin RGBA formatında alfa son kanalda parlaklık veya ışık kodudur.
    rgb=bytes(round(max(0,min(1,v))**(1/2.2)*255) for v in m.diffuse_color[:3])
    kod=255 if m.name[:2] in ('15','16','18') else (158 if m.roughness<.33 else 38)
    return rgb+bytes([kod])

group('Sedan')
egea_ekle()
