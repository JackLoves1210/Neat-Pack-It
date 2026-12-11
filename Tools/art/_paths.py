"""Đường dẫn chung cho Tools/art: gốc project = 2 cấp trên file này."""
import os
ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ART_SUB = os.environ.get('ART_SUB', 'Ingame')            # 'Ingame' hoặc 'UI'
ART = os.path.join(ROOT, 'Assets', '_Game', 'Art', ART_SUB)
BACKUP_TAG = os.environ.get('ART_BACKUP_TAG', '2026-12-10')   # thư mục _art_backup/<ART_SUB>_<tag>
BACKUP = os.path.join(ROOT, '_art_backup', f'{ART_SUB}_{BACKUP_TAG}')
