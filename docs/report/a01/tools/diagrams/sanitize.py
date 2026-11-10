"""Copy a Mermaid file, turning '; ' outside double quotes into ', ' (Mermaid reads a bare ';' as the end
of a statement and silently draws the rest as new nodes). Prints the changed line numbers to stderr."""
import sys
out=[]
for no,line in enumerate(open(sys.argv[1],encoding='utf-8'),1):
    res=[]; inq=False; changed=False; i=0
    while i<len(line):
        c=line[i]
        if c=='"': inq=not inq
        if c==';' and not inq and line[i+1:i+2]==' ': res.append(','); changed=True
        else: res.append(c)
        i+=1
    if changed: print(f"  ';' outside quotes on line {no}", file=sys.stderr)
    out.append(''.join(res))
open(sys.argv[2],'w',encoding='utf-8').write(''.join(out))
