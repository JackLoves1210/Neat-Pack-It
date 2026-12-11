"""install_map.py <map.txt> <outroot>
Cài mọi file trong map: với mỗi dòng "<eNN> <rel> ..." gọi install.py <outroot>/<rel> <rel>.
Env giống install.py (ART_SUB, ART_BACKUP_TAG)."""
import sys, os, subprocess
S = os.path.dirname(os.path.abspath(__file__))
mp, outroot = sys.argv[1], sys.argv[2]
for line in open(mp, encoding='utf-8'):
    p = line.split()
    if len(p) < 2 or p[0].startswith('#'): continue
    subprocess.run([sys.executable, '-I', os.path.join(S, 'install.py'), os.path.join(outroot, p[1]), p[1]], check=True)
