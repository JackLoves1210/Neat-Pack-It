#!/bin/bash
# step.sh <batch_index>: lưu ảnh ChatGPT mới nhất cho lô i, cắt, rồi in danh sách món của lô i+1.
i=$1
read first n < <(py -P -c "import json;b=json.load(open('thumbs/batches.json',encoding='utf-8'))[$i];print(b['first'],b['n'])")
src=$(printf 'thumbs/src/b%03d.png' $first)
bash grab.sh "$src" >/dev/null; h=$(md5sum "$src" | cut -c1-32); if md5sum thumbs/src/*.png | grep -v "$src" | grep -q "$h"; then echo "DUPLICATE of earlier sheet"; rm "$src"; exit 1; fi; py -P thumbs/cut_batch.py "$src" $first $n
py -P -c "
import json,re;b=json.load(open('thumbs/batches.json',encoding='utf-8'))
j=$i+1
if j<len(b): print('NEXT',j,b[j]['n'],json.dumps(b[j]['prompt'].split('NO badges: ')[1].rstrip('.')))"
