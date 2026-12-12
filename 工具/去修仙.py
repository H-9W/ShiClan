# -*- coding: utf-8 -*-
# 1.0.3：把「修仙联动」从氏族模组里整条摘掉。
# 只做文本手术，每一步都断言命中，命中数不对就抛错停手。
import io, os, re, shutil, sys

BASE = r'D:\世界盒子\模组\氏族\源码'
BK = os.path.join(BASE, '_备份1.0.2')
if not os.path.isdir(BK):
    os.makedirs(BK)
    for n in os.listdir(BASE):
        if n.endswith('.cs'):
            shutil.copy2(os.path.join(BASE, n), os.path.join(BK, n))


def load(name):
    return io.open(os.path.join(BASE, name), encoding='utf-8').read()


def save(name, s):
    io.open(os.path.join(BASE, name), 'w', encoding='utf-8', newline='\n').write(s)


def rep(s, old, new, cnt=1, tag=''):
    n = s.count(old)
    if n != cnt:
        raise SystemExit('命中 %d 次（期望 %d）%s\n%r' % (n, cnt, tag, old[:120]))
    return s.replace(old, new)


def cut(s, start, end, tag=''):
    i = s.find(start)
    if i < 0:
        raise SystemExit('找不到起点 %s\n%r' % (tag, start[:120]))
    i = s.rfind('\n', 0, i) + 1
    j = s.find(end, i)
    if j < 0:
        raise SystemExit('找不到终点 %s\n%r' % (tag, end[:120]))
    k = s.find('\n', j + len(end))
    k = len(s) if k < 0 else k + 1
    return s[:i] + s[k:]


def cut_keep(s, start, end, tag=''):
    """删到终点行的行首（终点行本身保留）。"""
    i = s.find(start)
    if i < 0:
        raise SystemExit('找不到起点 %s\n%r' % (tag, start[:120]))
    i = s.rfind('\n', 0, i) + 1
    j = s.find(end, i)
    if j < 0:
        raise SystemExit('找不到终点 %s\n%r' % (tag, end[:120]))
    j = s.rfind('\n', 0, j) + 1
    return s[:i] + s[j:]


def cut_re(s, pat, tag=''):
    s2, n = re.subn(pat, '', s, count=1)
    if n != 1:
        raise SystemExit('正则没命中 %s\n%r' % (tag, pat[:160]))
    return s2


def drop_line(s, line, cnt=None):
    pat = r'^[ \t]*' + re.escape(line) + r'[ \t]*\r?\n'
    s2, n = re.subn(pat, '', s, flags=re.M)
    if cnt is not None and n != cnt:
        raise SystemExit('删行 %r 命中 %d（期望 %d）' % (line, n, cnt))
    return s2


# ─────────────────────────── 界面.cs ───────────────────────────
s = load('界面.cs')

# 1) 标题条上的「仙」钮 + 它的缓存字段
s = drop_line(s, 'public static UnityAction _003C5_003E__进仙门;', 1)
s = cut(s, 'RectTransform 父6 = 板;', '常钮((Transform)(object)父6, "仙门", "仙", 446f, 22f, 44f, 44f, 色6, (UnityAction)obj6, 次文, 24);', '仙钮')
# 设置页「重算族运」钮的缓存字段
s = drop_line(s, 'public static UnityAction _003C37_003E__点重算运;', 1)

# 2) 画层分派：删掉仙门分支（整段）
s = cut_re(s, r'\t*else if \(层 == 5\)\n[ \t]*\{\n(?:[^\n]*\n)*?[ \t]*定高\(画仙门\(\)\);\n[ \t]*\}\n', '仙门分支')
# 立族页从第 6 层挪到第 5 层
s = rep(s, 'else if (层 == 6)', 'else if (层 == 5)', 1, '立族分支')
s = rep(s, 'if (层 == 6)', 'if (层 == 5)', 1, '退一层')
s = rep(s, 'if (层 == 6 && 输名中)', 'if (层 == 5 && 输名中)', 2, '输入态')
s = rep(s, '命中 < 0 && 层 == 6 && 输名中', '命中 < 0 && 层 == 5 && 输名中', 1, '点空白收输入')
s = rep(s, '\t\t\t层 = 6;', '\t\t\t层 = 5;', 1, '进立族页')

# 3) 整块删掉仙门页（进仙门 / 画仙门 / 仙门族数 / 按族运排 / 运 / 仙门行）
s = cut_keep(s, 'private static void 进仙门()', 'private static void 进排行()', '仙门页整块')

# 4) 排行页：去掉修士集与仙道榜、修士榜
s = drop_line(s, 'HashSet<Actor> 修士 = (联动.有修仙 ? 联动.修士集(600) : new HashSet<Actor>());', 1)
s = rep(s, '排行榜行(册[k], k + 1, 102f + (float)k * 56f, 修士);', '排行榜行(册[k], k + 1, 102f + (float)k * 56f);', 1, '排行榜行调用')
s = cut(s, 'if (!联动.有修仙)\n\t\t\t{', 'return 下 + 26f + (float)Mathf.Min(榜.Count, 4) * 46f + 8f;', '修士榜')
s = rep(s, 'float 下 = 102f + (float)行数 * 56f + 10f;', 'return 102f + (float)行数 * 56f + 10f;', 1, '排行返回')

# 5) 排行榜行：不再收修士集
s = rep(s, 'private static void 排行榜行(族行 行, int 位, float y, HashSet<Actor> 修士)', 'private static void 排行榜行(族行 行, int 位, float y)', 1, '排行榜行签名')
s = drop_line(s, 'int 修 = 联动.族内修士(行.族, 修士);', 1)
s = rep(s,
        '副.text = 行.人数 + " 人 ｜ 第 " + Mathf.Max(1, 行.最高代) + " 代" + (联动.有修仙 ? (" ｜ 修士 " + 修 + " 人") : "");',
        '副.text = 行.人数 + " 人 ｜ 第 " + Mathf.Max(1, 行.最高代) + " 代";', 1, '排行榜副行')

# 6) 设置页：撤掉「族运（与修仙模组联动）」卡，页高回到 732
s = cut(s, 'Image 运 = 卡体((Transform)(object)内容, 0f, 680f, 664f, 60f, 22, null);',
        '钮(transform7, "重算", "重算族运", 528f, 14f, 116f, 32f, 色7, (UnityAction)obj13, 正文);', '族运卡')
s = rep(s, '(TextAnchor)3, 0f, 748f, 664f, 44f', '(TextAnchor)3, 0f, 680f, 664f, 44f', 1, '设置脚注')
s = rep(s, 'return 800f;', 'return 732f;', 1, '设置页高')

# 7) 删掉「点重算运」整个方法
s = cut_keep(s, 'private static void 点重算运()', 'private static void 开关行(', '点重算运')

# 8) 所有联动刷新/升格调用
s = drop_line(s, '联动.刷新(false);', 3)
s = drop_line(s, '联动.刷新(true);', 2)
s = drop_line(s, '联动.升格();', 2)

# 9) 各处文案与读数
s = rep(s, '最后动作 = "已重读场上数据 ｜ " + 联动.最近读数;', '最后动作 = "已重读场上数据 ｜ " + 检测.一句话();', 1, '强刷文案')
s = rep(s, '副标文.text = (联动.有修仙 ? ("修士归族 ｜ " + 联动.灵气话() + " ｜ " + 联动.最近读数) : "未检测到修仙模组：装上后这里会列出每族的修士与族运");',
        '', 0, '（仙门副标已随分支删除）') if False else s
s = rep(s, '副标文.text = (联动.有修仙 ? ("族榜与修士榜 ｜ " + 联动.灵气话()) : "族榜 ｜ 未检测到修仙模组");',
        '副标文.text = "族榜 ｜ 按在册人数 ｜ 点一行看族谱";', 1, '排行副标')
s = rep(s, '注.text = 读.一句 + ((读.可立 > 0) ? " ｜ 点「立族」把他们组出来" : "") + (联动.有修仙 ? ("\\n" + 联动.灵气话() + "，可在右上「榜 / 仙」看排行与修士") : "\\n未装「修仙模组」：装上后这里会多出灵气、修士与仙门读数");',
        '注.text = 读.一句 + ((读.可立 > 0) ? " ｜ 点「立族」把他们组出来" : "");', 1, '板块注')
s = rep(s, '副.text = 行.人数 + " 人 ｜ 族长 " + 行.族长 + " ｜ 最高第 " + Mathf.Max(1, 行.最高代) + " 代" + (联动.有修仙 ? (" ｜ 修 " + 联动.某族修士(族id) + " 人 ｜ 族运 " + 联动.族运(族id, 行.人数)) : "");',
        '副.text = 行.人数 + " 人 ｜ 族长 " + 行.族长 + " ｜ 最高第 " + Mathf.Max(1, 行.最高代) + " 代";', 1, '族卡副行')
s = rep(s, '''				string 徽 = "";
				if (联动.有修仙)
				{
					string 级 = 联动.等级(族id, 行.人数);
					徽 = ((级 == "仙族") ? " 仙族" : ((级 == "仙门") ? " 仙门" : ""));
				}
				else if (行.人数 >= 60)
				{
					徽 = " 大宗";
				}''',
        '''				string 徽 = ((行.人数 >= 60) ? " 大宗" : "");''', 1, '族卡徽标')
s = rep(s, '''			string 范围 = "";
			if (联动.有修仙)
			{
				long 族id = ((行.族 == null) ? 0 : ((NanoObject)行.族).id);
				范围 = " ｜ " + 联动.等级(族id, 行.人数) + " 族运 " + 联动.族运(族id, 行.人数) + " ｜ 最高 " + 联动.某族最高(族id);
				string 分布 = 联动.境界话(族id, 3);
				if (分布.Length > 0)
				{
					范围 = 范围 + " ｜ " + 分布;
				}
			}
			号.text = "第 " + Mathf.Max(1, 行.已用辈) + " 代当家" + 范围;''',
        '''			号.text = "第 " + Mathf.Max(1, 行.已用辈) + " 代当家";''', 1, '族谱号行')
s = rep(s, '''			if (联动.有修仙)
			{
				统计(498f, 28f, "修士", 联动.某族修士((行.族 == null) ? 0 : ((NanoObject)行.族).id) + " 人", 金);
			}
			else
			{
				统计(498f, 28f, "字辈已用", 行.已用辈 + " / 18", 次文);
			}''',
        '''			统计(498f, 28f, "字辈已用", 行.已用辈 + " / 18", 次文);''', 1, '族谱统计第四块')
s = rep(s, 'string 名带境 = (string.IsNullOrEmpty(表) ? "" : ((联动.有修仙 && 联动.人的境界(表).Length > 0) ? (表 + "·" + 联动.人的境界(表)) : 表));',
        'string 名带境 = 表;', 1, '十八格代表')

# 10) 版本号
s = rep(s, 'v1.0.2', 'v1.0.3', 2, '界面版本号')

# 11) 清掉反编译留下的 IL 注释噪音
s = re.sub(r'^[ \t]*//IL_[0-9a-fA-F]+:.*\r?\n', '', s, flags=re.M)
save('界面.cs', s)
print('界面.cs 完成：%d 行' % s.count('\n'))

# ─────────────────────────── 检测.cs ───────────────────────────
s = load('检测.cs')
s = rep(s, '			public int 修士;\n\n', '', 1, '快照修士')
s = rep(s, '			public int 仙门;\n\n', '', 1, '快照仙门')
s = rep(s, '			public int 仙族;\n\n', '', 1, '快照仙族')
# 快照里的修士/仙门/仙族三块计数整段去掉（保留后面对「一句」的赋值）
_i = s.find('if (联动.有修仙)')
_j = s.find('新.一句 = "族 "', _i)
if _i < 0 or _j < 0:
    raise SystemExit('检测.cs：找不到修仙计数块')
_i = s.rfind('\n', 0, _i) + 1
s = s[:_i] + s[_j:]
s = rep(s, '新.一句 = "族 " + 新.族 + " ｜ 在册 " + 新.在册 + " 人 ｜ 可立 " + 新.可立 + " 人 ｜ 大宗 " + 新.大宗 + (联动.有修仙 ? (" ｜ 修士 " + 新.修士 + " ｜ 仙门 " + 新.仙门 + "（仙族 " + 新.仙族 + "）") : "");',
        '新.一句 = "族 " + 新.族 + " ｜ 在册 " + 新.在册 + " 人 ｜ 可立 " + 新.可立 + " 人 ｜ 大宗 " + 新.大宗;', 1, '检测一句')
s = re.sub(r'^[ \t]*//IL_[0-9a-fA-F]+:.*\r?\n', '', s, flags=re.M)
save('检测.cs', s)
print('检测.cs 完成')

# ─────────────────────────── 命名.cs ───────────────────────────
s = load('命名.cs')
s = rep(s, '''			if (名.EndsWith("·仙门") || 名.EndsWith("·仙族"))
			{
				return 名.Substring(0, 名.Length - 3);
			}
			return 名;''', '			return 名;', 1, '基名去仙门后缀')
s = re.sub(r'^[ \t]*//IL_[0-9a-fA-F]+:.*\r?\n', '', s, flags=re.M)
save('命名.cs', s)
print('命名.cs 完成')

# ─────────────────────────── 版本号 ───────────────────────────
s = load('ModEntry.cs')
s = rep(s, 'public const string 版本 = "1.0.2";', 'public const string 版本 = "1.0.3";', 1, '版本常量')
s = rep(s, '氏族模组 v1.0.2 进了游戏', '氏族模组 v1.0.3 进了游戏', 1, '启动日志')
s = rep(s, 'return "v1.0.2 ｜ 阶段 "', 'return "v1.0.3 ｜ 阶段 "', 1, '自检串')
s = re.sub(r'^[ \t]*//IL_[0-9a-fA-F]+:.*\r?\n', '', s, flags=re.M)
save('ModEntry.cs', s)
print('ModEntry.cs 完成')

# ─────────────────────────── 其余文件清噪音 ───────────────────────────
for n in os.listdir(BASE):
    if not n.endswith('.cs') or n in ('界面.cs', '检测.cs', '命名.cs', 'ModEntry.cs'):
        continue
    t = io.open(os.path.join(BASE, n), encoding='utf-8').read()
    t2 = re.sub(r'^[ \t]*//IL_[0-9a-fA-F]+:.*\r?\n', '', t, flags=re.M)
    if t2 != t:
        io.open(os.path.join(BASE, n), 'w', encoding='utf-8', newline='\n').write(t2)

# 删掉联动.cs（修仙联动的全部代码都在这里）
p = os.path.join(BASE, '联动.cs')
if os.path.exists(p):
    os.remove(p)
    print('已删除 联动.cs')

# 改名
for old, new in (('ModEntry.cs', '氏族模组.cs'), ('Settings.cs', '配置.cs')):
    po, pn = os.path.join(BASE, old), os.path.join(BASE, new)
    if os.path.exists(po):
        if os.path.exists(pn):
            os.remove(pn)
        os.rename(po, pn)
        print('改名 %s → %s' % (old, new))

print('全部完成')
