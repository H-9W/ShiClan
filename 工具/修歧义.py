# -*- coding: utf-8 -*-
# 1.0.3：修反编译产物在 C#5 下的类型名歧义。
# 裸 Object 在 using System + using UnityEngine 下会 CS0104，统一写成 object。
import io, os, re

BASE = r'D:\世界盒子\模组\氏族\源码'

总量 = 0
for n in sorted(os.listdir(BASE)):
    if not n.endswith('.cs'):
        continue
    p = os.path.join(BASE, n)
    s = io.open(p, encoding='utf-8').read()
    s2, c = re.subn(r'(?<![\w.])Object(?![\w])', 'object', s)
    if s2 != s:
        io.open(p, 'w', encoding='utf-8', newline='\n').write(s2)
        print('%s：Object %d 处' % (n, c))
        总量 += c
print('合计 %d 处' % 总量)
