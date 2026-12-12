# -*- coding: utf-8 -*-
# 1.0.3 功能增量：族卡墙排序/筛选、排行三榜、族徽、导出 CSV/MD、复制族谱。
# 每一步都断言命中，命中数不对就停手。
import io, os, re

BASE = r'D:\世界盒子\模组\氏族\源码'


def load(n):
    return io.open(os.path.join(BASE, n), encoding='utf-8').read()


def save(n, s):
    io.open(os.path.join(BASE, n), 'w', encoding='utf-8', newline='\n').write(s)


def 转tab(s):
    def f(m):
        return '\t' * (len(m.group(0)) // 4)
    return re.sub(r'(?m)^(?:    )+', f, s)


def rep(s, old, new, cnt=1, tag=''):
    n = s.count(old)
    if n != cnt:
        raise SystemExit('命中 %d 次（期望 %d）%s\n%r' % (n, cnt, tag, old[:160]))
    return s.replace(old, new)


def cut_keep(s, start, end, new, tag=''):
    i = s.find(start)
    j = s.find(end, i + 1)
    if i < 0 or j < 0:
        raise SystemExit('找不到边界 %s' % tag)
    i = s.rfind('\n', 0, i) + 1
    j = s.rfind('\n', 0, j) + 1
    return s[:i] + 转tab(new).lstrip('\n') + s[j:]


# ─────────────────────── 界面.cs ───────────────────────
s = load('界面.cs')

# 1) 新静态字段
s = rep(s, '        private static bool 已自动开;\n' if False else '\t\tprivate static bool 已自动开;\n',
        '\t\tprivate static bool 已自动开;\n\n'
        '\t\tprivate static int 排法;\n\n'
        '\t\tprivate static bool 只看大宗;\n\n'
        '\t\tprivate static int 排行种;\n\n'
        '\t\tprivate static readonly UnityAction 钮排人数 = new UnityAction(点排人数);\n\n'
        '\t\tprivate static readonly UnityAction 钮排代数 = new UnityAction(点排代数);\n\n'
        '\t\tprivate static readonly UnityAction 钮排新立 = new UnityAction(点排新立);\n\n'
        '\t\tprivate static readonly UnityAction 钮切大宗 = new UnityAction(点切大宗);\n\n'
        '\t\tprivate static readonly UnityAction 钮排族 = new UnityAction(点排族);\n\n'
        '\t\tprivate static readonly UnityAction 钮排大宗 = new UnityAction(点排大宗);\n\n'
        '\t\tprivate static readonly UnityAction 钮排字辈 = new UnityAction(点排字辈);\n\n'
        '\t\tprivate static readonly UnityAction 钮复制谱 = new UnityAction(点复制谱);\n\n'
        '\t\tprivate static readonly UnityAction 钮导CSV = new UnityAction(点导CSV);\n\n'
        '\t\tprivate static readonly UnityAction 钮导MD = new UnityAction(点导MD);\n',
        1, '新字段')

# 2) 族卡墙整体重写
新画列表 = '''
    private static float 画列表()
    {
        List<族行> 全 = 该种();
        List<族行> 册 = 排族(全);
        Text 头 = 字((Transform)(object)内容, "头", 13, 次文, (TextAnchor)3, 0f, 0f, 664f, 22f);
        头.text = "共 " + 全.Count + " 族" + (只看大宗 ? "" : "") + " ｜ " + 排法名() + " ｜ 场上可立 " + 检测.取(false).可立 + " 人";
        排序钮((Transform)(object)内容);
        int 筛 = 0;
        for (int q = 0; q < 册.Count; q++)
        {
            if (!只看大宗 || 册[q].人数 >= 60)
            {
                筛++;
            }
        }
        if (筛 == 0)
        {
            Image 空 = 卡体((Transform)(object)内容, 0f, 66f, 664f, 232f, 28, null);
            RectTransform 圆 = 框(((Component)空).transform, "圆", 298f, 30f, 68f, 68f);
            Image 圆图 = 贴(圆, 34, new Color(主蓝.r, 主蓝.g, 主蓝.b, 0.16f), false);
            ((Graphic)圆图).raycastTarget = false;
            Text 图字 = 字((Transform)(object)圆, "字", 26, 主蓝, (TextAnchor)4, 0f, 0f, 68f, 68f);
            图字.text = "族";
            Text 空题 = 字(((Component)空).transform, "空题", 21, 正文, (TextAnchor)4, 0f, 116f, 664f, 30f);
            空题.text = 只看大宗 ? "还没有够 60 人的大宗" : "此族系还没有氏族";
            Text 空说 = 字(((Component)空).transform, "空说", 13, 次文, (TextAnchor)4, 40f, 154f, 584f, 44f);
            空说.text = 只看大宗
                ? "关掉「只看大宗」，或等某一族人口涨到 60 人以上。"
                : "场上要有「文明里成年、且还没成族」的人，按下面「立族」才会把他们组成本模组管得到的氏族。";
            if (只看大宗)
            {
                钮((Transform)(object)空, "看全部", "看全部氏族", 236f, 194f, 192f, 48f, 条底, 钮切大宗, 正文);
            }
            else
            {
                钮((Transform)(object)空, "立族", "立\\u3000族", 236f, 194f, 192f, 48f, 主蓝, _003C_003EO._003C6_003E__点立族 ?? 抽点立族(), 正文);
            }
            return 66f + 240f;
        }
        int 页数 = (筛 + 3) / 4;
        if (页 > 页数 - 1)
        {
            页 = 页数 - 1;
        }
        if (页 < 0)
        {
            页 = 0;
        }
        int 起 = 页 * 4;
        int 位已 = 0;
        for (int i = 0; i < 4; i++)
        {
            float y = 66f + (float)i * 120f;
            int 找 = 起 + 位已;
            while (找 < 册.Count && 只看大宗 && 册[找].人数 < 60)
            {
                找++;
            }
            if (找 >= 册.Count)
            {
                break;
            }
            族行 行 = 册[找];
            位已++;
            float 全序 = 1f;
            for (int f = 0; f < 册.Count; f++)
            {
                if (册[f] == 行)
                {
                    全序 = f + 1f;
                    break;
                }
            }
            Image 卡 = 卡体((Transform)(object)内容, 0f, y, 664f, 110f, 24, 造进族(行));
            RectTransform 徽 = 框(((Component)卡).transform, "徽", 20f, 32f, 46f, 46f);
            Image 徽图 = 贴(徽, 23, (行.人数 >= 60) ? new Color(金.r, 金.g, 金.b, 0.18f) : new Color(主蓝.r, 主蓝.g, 主蓝.b, 0.16f), false);
            ((Graphic)徽图).raycastTarget = false;
            Text 徽字 = 字((Transform)(object)徽, "字", 22, (行.人数 >= 60) ? 金 : 主蓝, (TextAnchor)4, 0f, 0f, 46f, 46f);
            徽字.text = ((行.名.Length > 0) ? 行.名.Substring(0, 1) : "族");
            Text 名 = 字(((Component)卡).transform, "名", 20, 正文, (TextAnchor)3, 78f, 16f, 400f, 28f);
            名.text = 行.名;
            Text 副 = 字(((Component)卡).transform, "副", 12, 次文, (TextAnchor)3, 78f, 50f, 500f, 22f);
            副.text = 行.人数 + " 人 ｜ 族长 " + 行.族长 + " ｜ 最高第 " + Mathf.Max(1, 行.最高代) + " 代 ｜ 字辈 " + 行.已用辈 + "/18";
            Text 序 = 字(((Component)卡).transform, "序", 12, 三文, (TextAnchor)5, 504f, 16f, 110f, 22f);
            string 印 = ((行.人数 >= 60) ? " 大宗" : "");
            序.text = ((int)全序).ToString("00") + 印;
            Text 箭 = 字(((Component)卡).transform, "箭", 20, ((行.人数 >= 60) ? 金 : 次文), (TextAnchor)4, 620f, 42f, 26f, 26f);
            箭.text = "›";
        }
        float 底y = 66f + 4f * 120f + 8f;
        if (页数 > 1)
        {
            钮((Transform)(object)内容, "上页", "‹ 上一页", 0f, 底y, 150f, 44f, 条底, new UnityAction(上一页), 次文);
            Text 页文 = 字((Transform)(object)内容, "页", 13, 次文, (TextAnchor)4, 170f, 底y, 160f, 44f);
            页文.text = 页 + 1 + " / " + 页数 + " ｜ 每页 4 族";
            钮((Transform)(object)内容, "下页", "下一页 ›", 360f, 底y, 150f, 44f, 条底, new UnityAction(下一页), 次文);
        }
        else
        {
            钮((Transform)(object)内容, "立族", "＋ 立族", 0f, 底y, 176f, 44f, 主蓝, _003C_003EO._003C6_003E__点立族 ?? 抽点立族(), 正文);
        }
        return 底y + 52f;
    }

    private static UnityAction 抽点立族()
    {
        return new UnityAction(点立族);
    }

    private static void 排序钮(Transform 父)
    {
        排序一钮(父, "人数", 0, 0f);
        排序一钮(父, "代数", 1, 84f);
        排序一钮(父, "新立", 2, 168f);
        Color 色 = 只看大宗 ? new Color(金.r, 金.g, 金.b, 0.22f) : 条底;
        钮(父, "筛大宗", "只看大宗", 260f, 30f, 118f, 26f, 色, 钮切大宗, 只看大宗 ? 金 : 次文);
        Text 说 = 字(父, "排说", 11, 三文, (TextAnchor)5, 388f, 30f, 276f, 26f);
        说.text = (排法 == 2) ? "新立的排前" : ((排法 == 1) ? "代数高的排前" : "人多的排前");
    }

    private static void 排序一钮(Transform 父, string 文, int 键, float x)
    {
        bool 中 = (排法 == 键);
        UnityAction 法 = (键 == 0) ? 钮排人数 : ((键 == 1) ? 钮排代数 : 钮排新立);
        钮(父, "排" + 文, 文, x, 30f, 76f, 26f, 中 ? 主蓝 : 条底, 法, 中 ? 正文 : 次文);
    }

    private static string 排法名()
    {
        return (排法 == 1) ? "按代数排" : ((排法 == 2) ? "按新立排" : "按人数排");
    }

    private static long 族号(族行 行)
    {
        return (行 == null || 行.族 == null) ? 0 : ((NanoObject)行.族).id;
    }

    private static List<族行> 排族(List<族行> 源)
    {
        List<族行> 册 = new List<族行>();
        for (int j = 0; j < 源.Count; j++)
        {
            册.Add(源[j]);
        }
        for (int i = 1; i < 册.Count; i++)
        {
            族行 手 = 册[i];
            int k = i - 1;
            while (k >= 0 && 比排(册[k], 手) < 0)
            {
                册[k + 1] = 册[k];
                k--;
            }
            册[k + 1] = 手;
        }
        return 册;
    }

    private static int 比排(族行 a, 族行 b)
    {
        if (排法 == 2)
        {
            long 甲 = 族号(a);
            long 乙 = 族号(b);
            if (甲 != 乙)
            {
                return (甲 >= 乙) ? 1 : (-1);
            }
        }
        if (排法 == 1 && a.最高代 != b.最高代)
        {
            return (a.最高代 >= b.最高代) ? 1 : (-1);
        }
        if (a.人数 != b.人数)
        {
            return (a.人数 >= b.人数) ? 1 : (-1);
        }
        long 甲2 = 族号(a);
        long 乙2 = 族号(b);
        return (甲2 < 乙2) ? 1 : ((甲2 > 乙2) ? (-1) : 0);
    }
'''

s = cut_keep(s, 'private static float 画列表()', 'private static UnityAction 造进族(族行 行)', 新画列表, '画列表')

# 3) 排行页整体重写（含三榜）
新画排行 = '''
    private static float 画排行()
    {
        统计(0f, 0f, "氏族", 读数.族数 + " 族", 主蓝);
        统计(226f, 0f, "在册", 读数.总人 + " 人", 青);
        统计(452f, 0f, "大宗", 检测.大宗数() + " 族", 金);
        榜钮((Transform)(object)内容, "族\\u3000榜", 0, 0f);
        榜钮((Transform)(object)内容, "大宗榜", 1, 172f);
        榜钮((Transform)(object)内容, "字辈榜", 2, 344f);
        Text 说 = 字((Transform)(object)内容, "榜说", 11, 三文, (TextAnchor)5, 516f, 78f, 148f, 32f);
        说.text = (排行种 == 1) ? "只列 ≥60 人" : ((排行种 == 2) ? "按最高代排" : "按在册人数");
        List<族行> 册 = 排好的族();
        Text 族题 = 字((Transform)(object)内容, "族题", 12, 三文, (TextAnchor)3, 0f, 112f, 664f, 22f);
        族题.text = 榜名() + " ｜ 共 " + 册.Count + " 族 ｜ 点一行看族谱";
        if (册.Count == 0)
        {
            Image 空 = 卡体((Transform)(object)内容, 0f, 138f, 664f, 132f, 24, null);
            Text 文 = 字(((Component)空).transform, "文", 15, 次文, (TextAnchor)4, 0f, 52f, 664f, 26f);
            文.text = (排行种 == 1) ? "还没有满 60 人的大宗。" : "还没有氏族上榜。先在族系页按「立族」组出第一族。";
        }
        int 行数 = Mathf.Min(7, 册.Count);
        for (int k = 0; k < 行数; k++)
        {
            排行榜行(册[k], k + 1, 138f + (float)k * 56f);
        }
        return 138f + (float)行数 * 56f + 10f;
    }

    private static void 榜钮(Transform 父, string 文, int 键, float x)
    {
        bool 中 = (排行种 == 键);
        UnityAction 法 = (键 == 0) ? 钮排族 : ((键 == 1) ? 钮排大宗 : 钮排字辈);
        钮(父, "榜" + 键, 文, x, 78f, 160f, 32f, 中 ? 主蓝 : 条底, 法, 中 ? 正文 : 次文);
    }

    private static string 榜名()
    {
        return (排行种 == 1) ? "大宗榜" : ((排行种 == 2) ? "字辈榜" : "族\u3000榜");
    }
'''

s = cut_keep(s, 'private static float 画排行()', 'private static List<族行> 排好的族()', 新画排行, '画排行')

# 4) 排好的族 / 比 → 支持三榜
新排好 = '''
    private static List<族行> 排好的族()
    {
        List<族行> 册 = new List<族行>();
        for (int j = 0; j < 读数.族表.Count; j++)
        {
            族行 行 = 读数.族表[j];
            if (行 == null)
            {
                continue;
            }
            if (排行种 == 1 && 行.人数 < 60)
            {
                continue;
            }
            册.Add(行);
        }
        for (int i = 1; i < 册.Count; i++)
        {
            族行 手 = 册[i];
            int k = i - 1;
            while (k >= 0 && 比(册[k], 手) < 0)
            {
                册[k + 1] = 册[k];
                k--;
            }
            册[k + 1] = 手;
        }
        return 册;
    }

    private static int 比(族行 a, 族行 b)
    {
        if (排行种 == 2 && a.最高代 != b.最高代)
        {
            return (a.最高代 >= b.最高代) ? 1 : (-1);
        }
        if (a.人数 != b.人数)
        {
            return (a.人数 >= b.人数) ? 1 : (-1);
        }
        long 甲 = 族号(a);
        long 乙 = 族号(b);
        return (甲 < 乙) ? 1 : ((甲 > 乙) ? (-1) : 0);
    }
'''

s = cut_keep(s, 'private static List<族行> 排好的族()', 'private static void 排行榜行(', 新排好, '排好的族')

# 5) 排行行右侧：字辈榜显示代数
s = rep(s, '右.text = 行.人数.ToString();',
        '右.text = ((排行种 == 2) ? ("第" + Mathf.Max(1, 行.最高代) + "代") : 行.人数.ToString());',
        1, '排行右值')

# 6) 族谱页按钮区：加 CSV / MD / 复制
新按钮区 = '''
        钮((Transform)(object)内容, "导出", "导出这一族", 0f, 钮y + 56f, 208f, 44f, 条底, 钮导族, 正文);
        钮((Transform)(object)内容, "导全", "导出全族谱", 222f, 钮y + 56f, 208f, 44f, 条底, _003C_003EO._003C12_003E__点导出全 ?? 抽点导出全(), 正文);
        钮((Transform)(object)内容, "复谱", "复制族谱", 444f, 钮y + 56f, 208f, 44f, 条底, 钮复制谱, 次文);
        钮((Transform)(object)内容, "导CSV", "导出 CSV（Excel）", 0f, 钮y + 108f, 320f, 40f, 条底, 钮导CSV, 次文);
        钮((Transform)(object)内容, "导MD", "导出 Markdown", 340f, 钮y + 108f, 312f, 40f, 条底, 钮导MD, 次文);
        Text 脚 = 字((Transform)(object)内容, "脚", 11, 三文, (TextAnchor)3, 0f, 钮y + 160f, 664f, 48f);
        脚.text = "代数：有父链就算真血缘；没父链的按族祖年龄、代距 " + Settings.代距 + " 年估算。名字按族内代数取字辈，新出生的一代自动接在上一代下面。" + ((最后动作.Length > 0) ? ("\\n最近：" + 最后动作) : "");
        return 钮y + 214f;
    }
'''

i = s.find('float y = 钮y + 56f;')
if i < 0:
    raise SystemExit('找不到族谱页按钮区')
i = s.rfind('\n', 0, i) + 1
j = s.find('return 钮y + 158f;', i)
if j < 0:
    raise SystemExit('找不到族谱页返回')
j = s.find('\n', j) + 1
j = s.find('}', j) + 1
s = s[:i] + 转tab(新按钮区).lstrip('\n') + s[j:]

# 7) 新方法块，插在 点导出全 之后
新方法 = '''
    private static readonly UnityAction 钮导族 = new UnityAction(点导出族);

    private static UnityAction 抽点导出全()
    {
        return new UnityAction(点导出全);
    }

    private static void 点排人数()
    {
        设排法(0);
    }

    private static void 点排代数()
    {
        设排法(1);
    }

    private static void 点排新立()
    {
        设排法(2);
    }

    private static void 设排法(int 键)
    {
        排法 = 键;
        页 = 0;
        最后动作 = "排序：" + 排法名();
        重绘();
    }

    private static void 点切大宗()
    {
        只看大宗 = !只看大宗;
        页 = 0;
        最后动作 = 只看大宗 ? "只看大宗（≥60 人）" : "显示全部氏族";
        重绘();
    }

    private static void 点排族()
    {
        设排行(0);
    }

    private static void 点排大宗()
    {
        设排行(1);
    }

    private static void 点排字辈()
    {
        设排行(2);
    }

    private static void 设排行(int 键)
    {
        排行种 = 键;
        最后动作 = "换成" + 榜名();
        重绘();
    }

    private static void 点复制谱()
    {
        try
        {
            string 文 = 导出.文(当前行());
            GUIUtility.systemCopyBuffer = 文;
            最后动作 = "族谱已复制到剪贴板（" + 文.Length + " 字）";
        }
        catch (Exception e)
        {
            最后动作 = "复制失败：" + e.GetType().Name;
        }
        ModEntry.说("复制族谱：" + 最后动作);
        重绘();
    }

    private static void 点导CSV()
    {
        最后动作 = 导出.全族CSV();
        ModEntry.说("导出：" + 最后动作);
        重绘();
    }

    private static void 点导MD()
    {
        最后动作 = 导出.全族MD();
        ModEntry.说("导出：" + 最后动作);
        重绘();
    }
'''

s = rep(s, '''\t\tprivate static void 点导出全()
\t\t{
\t\t\t最后动作 = 导出.全部();
\t\t\t重绘();
\t\t\tModEntry.说("导出：" + 最后动作);
\t\t}
''',
        '''\t\tprivate static void 点导出全()
\t\t{
\t\t\t最后动作 = 导出.全部();
\t\t\t重绘();
\t\t\tModEntry.说("导出：" + 最后动作);
\t\t}
''' + 转tab(新方法),
        1, '新方法块')

save('界面.cs', s)
print('界面.cs：已加排序/筛选/三榜/族徽/复制/导出钮（%d 行）' % s.count('\n'))

# ─────────────────────── 导出.cs ───────────────────────
e = load('导出.cs')

e = rep(e, '氏族模组 v1.0.2 全族谱', '氏族模组 v1.0.3 全族谱', 1, '导出标题')

新导出 = '''
    public static string 文(族行 行)
    {
        return 写(行);
    }

    public static string 全族CSV()
    {
        string 目 = 目录();
        if (目.Length == 0)
        {
            return "拿不到模组目录，导出没落地";
        }
        if (读数.族表.Count == 0)
        {
            return "场上还没有本模组管得到的氏族";
        }
        StringBuilder 表 = new StringBuilder();
        表.Append("族名,在册人数,族长,最高代,字辈已用,字辈");
        for (int 代 = 1; 代 <= 19; 代++)
        {
            表.Append(",第" + 代 + "格");
        }
        表.AppendLine();
        for (int i = 0; i < 读数.族表.Count; i++)
        {
            族行 行 = 读数.族表[i];
            表.Append(引(行.名) + "," + 行.人数 + "," + 引(行.族长) + "," + Math.Max(1, 行.最高代) + "," + 行.已用辈 + "," + 引(行.字辈));
            for (int 代 = 1; 代 <= 19; 代++)
            {
                string 表名 = ((代 - 1 < 行.各代代表.Count) ? 行.各代代表[代 - 1] : "");
                表.Append("," + 引(((行.某代人数(代)) + " 人 " + 表名).Trim()));
            }
            表.AppendLine();
        }
        string 路 = Path.Combine(目, "氏族总表-" + DateTime.Now.ToString("MMdd-HHmm") + ".csv");
        try
        {
            File.WriteAllText(路, 表.ToString(), new UTF8Encoding(true));
            return "已导出 CSV（" + 读数.族表.Count + " 族）：" + Path.GetFileName(路);
        }
        catch (Exception ex)
        {
            return "导出失败：" + ex.GetType().Name;
        }
    }

    public static string 全族MD()
    {
        string 目 = 目录();
        if (目.Length == 0)
        {
            return "拿不到模组目录，导出没落地";
        }
        if (读数.族表.Count == 0)
        {
            return "场上还没有本模组管得到的氏族";
        }
        List<族行> 册 = new List<族行>();
        for (int i = 0; i < 读数.族表.Count; i++)
        {
            册.Add(读数.族表[i]);
        }
        for (int i2 = 1; i2 < 册.Count; i2++)
        {
            族行 手 = 册[i2];
            int k = i2 - 1;
            while (k >= 0 && 册[k].人数 < 手.人数)
            {
                册[k + 1] = 册[k];
                k--;
            }
            册[k + 1] = 手;
        }
        StringBuilder 文 = new StringBuilder();
        文.AppendLine("# 氏族总谱 · v1.0.3");
        文.AppendLine();
        文.AppendLine("导出时间：" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "　｜　共 " + 册.Count + " 族");
        文.AppendLine();
        文.AppendLine("| # | 族名 | 在册 | 族长 | 最高代 | 字辈 |");
        文.AppendLine("| --- | --- | --- | --- | --- | --- |");
        for (int j = 0; j < 册.Count; j++)
        {
            族行 行 = 册[j];
            文.AppendLine("| " + (j + 1) + " | " + 行.名 + " | " + 行.人数 + " | " + 行.族长 + " | 第" + Math.Max(1, 行.最高代) + "代 | " + 行.字辈 + " |");
        }
        文.AppendLine();
        for (int m = 0; m < 册.Count; m++)
        {
            文.AppendLine("## " + 册[m].名);
            文.AppendLine();
            文.AppendLine("```");
            文.Append(写(册[m]));
            文.AppendLine("```");
            文.AppendLine();
        }
        string 路 = Path.Combine(目, "氏族总谱-" + DateTime.Now.ToString("MMdd-HHmm") + ".md");
        try
        {
            File.WriteAllText(路, 文.ToString(), new UTF8Encoding(false));
            return "已导出 Markdown（" + 册.Count + " 族）：" + Path.GetFileName(路);
        }
        catch (Exception ex)
        {
            return "导出失败：" + ex.GetType().Name;
        }
    }

    private static string 引(string 值)
    {
        if (值 == null)
        {
            return "";
        }
        if (值.IndexOf('"') >= 0 || 值.IndexOf(',') >= 0 || 值.IndexOf('\\n') >= 0)
        {
            return "\\"" + 值.Replace("\\"", "\\"\\"") + "\\"";
        }
        return 值;
    }
'''

e = rep(e, '\t\tprivate static string 写(族行 行)', 转tab(新导出) + '\n\t\tprivate static string 写(族行 行)', 1, '新导出方法')
e = rep(e, 'using System.IO;\nusing System.Text;', 'using System.Collections.Generic;\nusing System.IO;\nusing System.Text;', 1, '导出 using')

save('导出.cs', e)
print('导出.cs：已加 CSV / Markdown / 取文（%d 行）' % e.count('\n'))
print('完成')
