"""Check the generated MultiJet asset pair without needing Blender or Unity."""
import json, struct
from collections import Counter
from pathlib import Path

base=Path(__file__).resolve().parents[1]/'Usta/Assets/Resources'
parts=json.loads((base/'MultiJet.json').read_text(encoding='utf8'))['parts']
names=set()
tags=Counter()
counts={}
layout={'MJ_'+part['name']:part for part in parts}
with (base/'Atolye.bytes').open('rb') as f:
    while length:=f.read(1):
        key=f.read(length[0]).decode()
        n,m=struct.unpack('<ii',f.read(8))
        assert n>0 and m>0 and m%3==0 and key not in counts,key
        if key in layout:
            part=layout[key]
            x,y,z=(part['pos'][a] for a in 'xyz')
            if part['station'].startswith('ENG'):
                # Allow for the lower sump and mounting flanges at the edges of the well.
                bounds=(.84,.29,1.10,-.80,.82)
            else:
                # Include the bracket by the grille and OBD lead dropping into the bay.
                bounds=(1.18,.85,1.40,-1.20,.65)
            xmax,ymin,ymax,zmin,zmax=bounds
            for dx,dy,dz in struct.iter_unpack('<3f16x',f.read(28*n)):
                assert abs(x+dx)<=xmax and ymin<=y+dy<=ymax and zmin<=z+dz<=zmax, (key,x+dx,y+dy,z+dz)
        else:
            f.seek(28*n,1)
        data=f.read(4*m)
        assert len(data)==4*m and max(memoryview(data).cast('I'))<n,key
        counts[key]=m//3
for p in parts:
    key=p['name']
    assert key not in names and (not p['parent'] or p['parent'] in names),key
    names.add(key)
    tags[p['station']]+=counts.pop('MJ_'+key)
assert not any(k.startswith('MJ_') for k in counts)
assert sum(tags.values())<=120000
assert set(tags)=={f'{s}-{i:02}' for s,n in [('ENG',11),('TOOL',6),('PART',5)] for i in range(1,n+1)}
for k in sorted(tags): print(k,tags[k])
print(len(names),'pivots,',sum(v for k,v in tags.items() if k.startswith('ENG')),'engine triangles,',sum(tags.values()),'total new triangles')
