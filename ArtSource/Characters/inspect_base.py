import json
from pathlib import Path
root=Path(__file__).parent
verts=[]; groups={}; group=''
for line in (root/'ThirdParty/MakeHuman/base.obj').read_text().splitlines():
    parts=line.split()
    if not parts: continue
    if parts[0]=='v': verts.append(tuple(map(float,parts[1:4])))
    elif parts[0]=='g': group=parts[1]; groups.setdefault(group,set())
    elif parts[0]=='f': groups[group].update(int(p.split('/')[0])-1 for p in parts[1:])
for group,indices in groups.items():
    if group=='body': print('BODY_BOUNDS',[[min(verts[i][d] for i in indices),max(verts[i][d] for i in indices)] for d in range(3)])
    if group.startswith('joint-') and any(k in group for k in ['finger','hand','wrist','elbow','shoulder','head','neck','pelvis','spine','eye','jaw','ankle','knee','upper-leg']):
        print(group, [round(sum(verts[i][d] for i in indices)/len(indices),4) for d in range(3)])
