# -*- coding: utf-8 -*-
# 1.0.3：修反编译产物里 csc 过不去的少数写法（语义等价改写）。
import io, os

BASE = r'D:\世界盒子\模组\氏族\源码'

FIX = [
    ('界面.cs', 'object.DontDestroyOnLoad((object)(object)根);',
     'UnityEngine.Object.DontDestroyOnLoad(根);'),
    ('界面.cs', '缩.uiScaleMode = (ScaleMode)0;',
     '缩.uiScaleMode = (CanvasScaler.ScaleMode)0;'),
    ('界面.cs', 'Vector2 鼠 = Vector2.op_Implicit(Input.mousePosition);',
     'Vector2 鼠 = Input.mousePosition;'),
    ('界面.cs', 'object.Destroy((object)(object)物);',
     'UnityEngine.Object.Destroy(物);'),
    ('界面.cs', '\t\t\t_003F val;',
     '\t\t\tColor val;'),
    ('界面.cs', '图.type = (Type)1;',
     '图.type = (Image.Type)1;'),
    ('圆角.cs', '((Vector4)(ref 九宫))._002Ector(角, 角, 角, 角);',
     '九宫 = new Vector4(角, 角, 角, 角);'),
    ('圆角.cs', '((object)有).name = "shiclan_round_" + 半径;',
     '有.name = "shiclan_round_" + 半径;'),
]

for name, old, new in FIX:
    p = os.path.join(BASE, name)
    s = io.open(p, encoding='utf-8').read()
    if new in s and old not in s:
        print('%s：已是目标写法，跳过' % name)
        continue
    n = s.count(old)
    if n != 1:
        raise SystemExit('%s 命中 %d 次（期望 1）：%r' % (name, n, old))
    s = s.replace(old, new)
    io.open(p, 'w', encoding='utf-8', newline='\n').write(s)
    print('%s：已修 %r' % (name, old[:58]))
print('完成')
