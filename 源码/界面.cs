using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace 氏族
{
    // ColorOS 风格的三层面板：板块 → 氏族 → 族谱。
    //
    // 三条硬底子，缺一条就出「点不动」：
    // ① 自己造 ScreenSpaceOverlay 画布 + ConstantPixelSize，1 单位 = 1 像素，
    //    不再挂到游戏那层被缩放的窗口画布（它的 lossyScale 会吃掉一切坐标）。
    // ② 点击不靠 EventSystem（游戏没装，Unity 的 Button 永远收不到），
    //    每帧自己拿 Input.mousePosition 跟热区矩形比；而且按住也算——合成点击只有 1~2 帧，
    //    只认 GetMouseButtonDown 会漏。
    // ③ 圆角、配色、间距全自己画：圆角.取() 现场生成白色九宫格贴图，颜色由 Image 染。
    public static class 界面
    {
        public const float 板宽 = 720f;
        public const float 板高 = 820f;
        private const float 边 = 28f;
        private const float 列宽 = 板宽 - 边 * 2f;   // 664

        // ColorOS 暗色系：底比卡深两档，卡与卡之间只用留白分隔，不画描边。
        private static readonly Color 底 = new Color(0.055f, 0.067f, 0.086f, 0.98f);
        private static readonly Color 卡底 = new Color(0.098f, 0.115f, 0.148f, 1f);
        private static readonly Color 卡悬 = new Color(0.145f, 0.168f, 0.208f, 1f);
        private static readonly Color 条底 = new Color(0.078f, 0.092f, 0.120f, 1f);
        private static readonly Color 主蓝 = new Color(0.231f, 0.420f, 0.961f, 1f);
        private static readonly Color 青 = new Color(0.235f, 0.788f, 0.902f, 1f);
        private static readonly Color 金 = new Color(0.902f, 0.745f, 0.451f, 1f);
        private static readonly Color 正文 = new Color(0.929f, 0.945f, 0.969f, 1f);
        private static readonly Color 次文 = new Color(0.557f, 0.596f, 0.651f, 1f);
        private static readonly Color 三文 = new Color(0.373f, 0.408f, 0.459f, 1f);

        public static readonly string[][] 四族 = new string[][]
        {
            new string[] { "human", "人类", "人", "郡望为姓，宗族相承" },
            new string[] { "orc", "兽人", "兽", "黑石血牙，部族为氏" },
            new string[] { "elf", "精灵", "精", "风华银月，雅姓为族" },
            new string[] { "dwarf", "矮人", "矮", "铁炉深岩，锻造为氏" }
        };

        private class 热区
        {
            public RectTransform 矩;
            public Image 图;
            public Color 常色;
            public Color 悬色;      // 每颗钮自己的悬停色：蓝钮提亮，不再一律变卡灰
            public UnityAction 法;
        }

        // 命中检测每帧每块热区都调一次，角点数组复用，别每秒造几千个小数组。
        private static readonly Vector3[] 角点 = new Vector3[4];

        private static GameObject 根;
        private static RectTransform 板;
        private static RectTransform 内容;
        private static Text 标题文;
        private static Text 副标文;
        private static RectTransform 返回钮;
        private static RectTransform 关闭钮;
        private static readonly List<热区> 热 = new List<热区>();
        private static readonly List<热区> 页热 = new List<热区>();
        private static bool 上帧按住;
        private static float 动画 = 1f;
        private static Vector2 内容原位;
        private static string 签 = "?";
        private static RectTransform 拖区;
        private static bool 拖中;
        private static Vector2 拖起鼠;
        private static Vector2 拖起板;
        private static float 上次重绘;
        private static float 上次拖点 = -999f;

        public static int 层;
        public static string 选中种 = "human";
        public static long 选中族ID;
        public static int 页;
        public static bool 开着;
        public static string 最近 = "还没建";
        public static string 最后动作 = "";

        public static bool 已建
        {
            get { return 板 != null; }
        }

        // ── 建 ──────────────────────────────────────────────────
        public static bool 建(out string 读数)
        {
            if (板 != null)
            {
                读数 = "面板已在场上";
                return true;
            }
            if (CanvasMain.instance == null)
            {
                读数 = "CanvasMain 还没起来";
                return false;
            }
            try
            {
                根 = new GameObject("shiclan_ui", typeof(RectTransform));
                // 世界重载会换场景，不驻留的画布会跟着消失，面板就「自己关了」。
                UnityEngine.Object.DontDestroyOnLoad(根);
                Canvas 画 = 根.AddComponent<Canvas>();
                画.renderMode = RenderMode.ScreenSpaceOverlay;
                画.sortingOrder = 9100;
                画.pixelPerfect = true;
                CanvasScaler 缩 = 根.AddComponent<CanvasScaler>();
                缩.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                缩.scaleFactor = 1f;
                缩.referencePixelsPerUnit = 100f;
                根.AddComponent<GraphicRaycaster>();

                板 = 框(根.transform, "板", 0f, 0f, 板宽, 板高);
                板.anchorMin = new Vector2(0.5f, 0.5f);
                板.anchorMax = new Vector2(0.5f, 0.5f);
                板.pivot = new Vector2(0.5f, 0.5f);
                板.anchoredPosition = new Vector2(0f, 4f);
                Image 板图 = 贴(板, 32, 底, false);
                板图.raycastTarget = true;
                描(板, new Color(0f, 0f, 0f, 0.55f), 8f);
                描(板, new Color(1f, 1f, 1f, 0.045f), 1f);

                // 标题带就是抓手：按住这里整块面板跟着鼠标走。
                拖区 = 框(板, "拖区", 0f, 0f, 板宽, 96f);

                标题文 = 字(板, "标题", 30, 正文, TextAnchor.MiddleLeft, 28f, 16f, 520f, 40f);                副标文 = 字(板, "副标", 13, 次文, TextAnchor.MiddleLeft, 28f, 56f, 480f, 24f);

                返回钮 = 常钮(板, "返回", "‹", 22f, 22f, 44f, 44f, 条底, 退一层, 金, 24);
                关闭钮 = 常钮(板, "关闭", "×", 板宽 - 66f, 22f, 44f, 44f, 条底, 关闭, 次文, 24);
                常钮(板, "刷新", "刷", 板宽 - 118f, 22f, 44f, 44f, 条底, 强刷, 次文, 24);
                常钮(板, "设置", "设", 板宽 - 170f, 22f, 44f, 44f, 条底, 进设置, 次文, 24);
                常钮(板, "排行", "榜", 板宽 - 222f, 22f, 44f, 44f, 条底, 进排行, 次文, 24);
                常钮(板, "仙门", "仙", 板宽 - 274f, 22f, 44f, 44f, 条底, 进仙门, 次文, 24);

                内容 = 框(板, "内容", 边, 108f, 列宽, 板高 - 132f);
                内容原位 = 内容.anchoredPosition;

                板.gameObject.SetActive(false);
                读数 = "自建画布已建：720x820，三层（板块 / 氏族 / 族谱）";
                最近 = 读数;
                return true;
            }
            catch (Exception e)
            {
                板 = null;
                读数 = "造界面抛了：" + e.GetType().Name + " " + e.Message;
                最近 = 读数;
                return false;
            }
        }

        // ── 显隐 ────────────────────────────────────────────────
        public static void 打开()
        {
            if (板 == null)
            {
                最近 = "界面还没建，开这一下没落下";
                return;
            }
            板.gameObject.SetActive(true);
            板.SetAsLastSibling();
            开着 = true;
            签 = "?";
            读数.采集();
            联动.刷新(false);
            重绘();
        }

        public static void 关闭()
        {
            if (板 == null)
            {
                return;
            }
            板.gameObject.SetActive(false);
            开着 = false;
            最近 = "已收起";
        }

        public static void 切换()
        {
            if (开着)
            {
                关闭();
            }
            else
            {
                打开();
            }
        }

        public static void 退一层()
        {
            if (层 <= 0)
            {
                关闭();
                return;
            }
            层--;
            页 = 0;
            最后动作 = "返回上一层";
            重绘();
        }

        // ── 心跳 / 每帧 ─────────────────────────────────────────
        private static bool 已自动开;

        public static void 心跳()
        {
            // 面板只在开、翻页、点动作时重画；场上每秒都在变，跟着它刷新就是一片闪。
            // 想看最新数据按右上角的 ↻，别让界面替玩家做实时仪表盘。
            if (板 == null || !开着)
            {
                return;
            }
        }

        public static void 自检开窗()
        {
            // 只负责「画布被世界重载清掉了就重新造一颗」。
            // 面板绝不自弹：默认配置 open_on_load=false，只有玩家自己把
            //「进世界自动展开」打开时，才会在这一次装载后展开一次。
            if (板 != null)
            {
                return;
            }
            string 读;
            建(out 读);
            if (Settings.进世界开窗 && !已自动开)
            {
                已自动开 = true;
                打开();
            }
        }

        public static void 强刷()
        {
            检测.作废();
            读数.采集();
            联动.刷新(true);
            联动.升格();
            重绘();
            最后动作 = "已重读场上数据 ｜ " + 联动.最近读数;
        }

        public static void 每帧()
        {
            if (动画 < 1f)
            {
                动画 += Time.unscaledDeltaTime / 0.16f;
                if (动画 > 1f)
                {
                    动画 = 1f;
                }
                float e = 1f - (1f - 动画) * (1f - 动画);
                CanvasGroup 组 = 内容.GetComponent<CanvasGroup>();
                if (组 == null)
                {
                    组 = 内容.gameObject.AddComponent<CanvasGroup>();
                }
                组.alpha = e;
                内容.anchoredPosition = 内容原位 + new Vector2(0f, -16f * (1f - e));
            }

            if (板 == null || !开着)
            {
                上帧按住 = false;
                return;
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                退一层();
                return;
            }
            Vector2 鼠 = Input.mousePosition;
            bool 按 = Input.GetMouseButton(0);
            // 拖拽优先：按住标题带就是在挪面板，这一帧不判点击。
            if (拖中)
            {
                if (按)
                {
                    板.anchoredPosition = 收边(拖起板 + (鼠 - 拖起鼠));
                    上帧按住 = true;
                    return;
                }
                拖中 = false;
            }
            int 命中 = -1;
            for (int i = 0; i < 热.Count; i++)
            {
                命中 = 试(热[i], 鼠, 按, i, 命中);
            }
            for (int i = 0; i < 页热.Count; i++)
            {
                命中 = 试(页热[i], 鼠, 按, 热.Count + i, 命中);
            }
            // 用「这一帧按住了、上一帧没有」判点击：Down 只亮一帧，合成输入很容易漏过去。
            if (按 && !上帧按住 && 命中 >= 0)
            {
                UnityAction 法 = 命中 < 热.Count ? 热[命中].法 : 页热[命中 - 热.Count].法;
                if (法 != null)
                {
                    try
                    {
                        法.Invoke();
                    }
                    catch (Exception e)
                    {
                        ModEntry.说("界面动作抛了：" + e.GetType().Name + " " + e.Message);
                    }
                }
                上帧按住 = true;
                return;
            }
            if (按 && !上帧按住 && 命中 < 0 && 落在内(拖区, 鼠))
            {
                // 标题条双击回中：拖到半屏再想挪回来，比一格一格拖省事。
                if (Time.unscaledTime - 上次拖点 < 0.35f)
                {
                    板.anchoredPosition = new Vector2(0f, 4f);
                    上次拖点 = -999f;
                }
                else
                {
                    上次拖点 = Time.unscaledTime;
                    拖中 = true;
                    拖起鼠 = 鼠;
                    拖起板 = 板.anchoredPosition;
                }
            }
            上帧按住 = 按;
        }

        // 拖拽边界：留一条边在屏内，别让面板整块拖出屏幕捞不回来。
        private static Vector2 收边(Vector2 位)
        {
            float 半x = Mathf.Max(0f, Screen.width / 2f - 120f);
            float 半y = Mathf.Max(0f, Screen.height / 2f - 80f);
            return new Vector2(Mathf.Clamp(位.x, -半x, 半x), Mathf.Clamp(位.y, -半y, 半y));
        }

        private static int 试(热区 区, Vector2 鼠, bool 按, int 位, int 命中)
        {
            bool 在 = 落在内(区.矩, 鼠);
            if (在)
            {
                if (区.图 != null && 区.图.color != 区.悬色)
                {
                    区.图.color = 区.悬色;
                }
                区.矩.localScale = 按 ? new Vector3(0.96f, 0.96f, 1f) : Vector3.one;
                if (命中 < 0)
                {
                    命中 = 位;
                }
            }
            else
            {
                if (区.图 != null && 区.图.color != 区.常色)
                {
                    区.图.color = 区.常色;
                }
                if (区.矩 != null && 区.矩.localScale.x != 1f)
                {
                    区.矩.localScale = Vector3.one;
                }
            }
            return 命中;
        }

        private static bool 落在内(RectTransform 矩, Vector2 鼠)
        {
            if (矩 == null || !矩.gameObject.activeInHierarchy)
            {
                return false;
            }
            矩.GetWorldCorners(角点);
            Vector2 左 = RectTransformUtility.WorldToScreenPoint(null, 角点[0]);
            Vector2 右 = RectTransformUtility.WorldToScreenPoint(null, 角点[2]);
            return 鼠.x >= 左.x - 4f && 鼠.x <= 右.x + 4f
                && 鼠.y >= 左.y - 4f && 鼠.y <= 右.y + 4f;
        }

        // 悬停色：深卡提一档，彩色钮往白里提一点，保住「这是颗蓝钮」的观感。
        private static Color 悬(Color 常)
        {
            float 亮 = 0.12f;
            return new Color(
                Mathf.Lerp(常.r, 1f, 亮), Mathf.Lerp(常.g, 1f, 亮),
                Mathf.Lerp(常.b, 1f, 亮), 常.a);
        }

        // ── 重绘 ────────────────────────────────────────────────
        public static void 重绘()
        {
            if (内容 == null)
            {
                return;
            }
            清空(内容);
            页热.Clear();
            上次重绘 = Time.unscaledTime;
            CanvasGroup 组 = 内容.GetComponent<CanvasGroup>();
            if (组 == null)
            {
                组 = 内容.gameObject.AddComponent<CanvasGroup>();
            }
            组.alpha = 0f;
            动画 = 0f;

            bool 有返回 = 层 > 0;
            if (返回钮 != null)
            {
                返回钮.gameObject.SetActive(有返回);
            }
            // 有返回钮时标题右移，别压在 ‹ 上。
            float 题x = 有返回 ? 78f : 28f;
            标题文.rectTransform.anchoredPosition = new Vector2(题x, -16f);
            副标文.rectTransform.anchoredPosition = new Vector2(题x, -56f);
            副标文.rectTransform.sizeDelta = new Vector2(板宽 - 282f - 题x, 24f);
            if (层 == 0)
            {
                标题文.text = "氏族";
                副标文.text = "四大族系 ｜ " + 读数.族数 + " 族 ｜ 在册 " + 读数.总人 + " 人 ｜ v" + ModEntry.版本;
                定高(画板块());
            }
            else if (层 == 1)
            {
                标题文.text = 种名(选中种);
                副标文.text = "此族系的氏族 ｜ 点族卡进入族谱";
                定高(画列表());
            }
            else if (层 == 5)
            {
                标题文.text = "仙门";
                副标文.text = 联动.有修仙
                    ? ("修士归族 ｜ " + 联动.灵气话() + " ｜ " + 联动.最近读数)
                    : "未检测到修仙模组：装上后这里会列出每族的修士与族运";
                定高(画仙门());
            }
            else if (层 == 4)
            {
                标题文.text = "排行";
                副标文.text = 联动.有修仙
                    ? ("族榜与修士榜 ｜ " + 联动.灵气话())
                    : "族榜 ｜ 未检测到修仙模组";
                定高(画排行());
            }
            else if (层 == 3)
            {
                标题文.text = "设置";
                副标文.text = "改动即时生效，重启游戏后回到配置文件的值";
                定高(画设置());
            }
            else
            {
                族行 行 = 当前行();
                标题文.text = 行 == null ? "族谱" : 行.名;
                副标文.text = 行 == null ? "还没有选中氏族"
                    : ("在册 " + 行.人数 + " 人 ｜ 族长 " + 行.族长 + " ｜ 最高第 " + Mathf.Max(1, 行.最高代) + " 代");
                定高(画详情(行));
            }
        }

        private static void 清空(RectTransform 父)
        {
            for (int i = 父.childCount - 1; i >= 0; i--)
            {
                GameObject 物 = 父.GetChild(i).gameObject;
                物.SetActive(false);
                UnityEngine.Object.Destroy(物);
            }
        }

        // 视口高度跟着内容走：内容少就矮板，别拖着一大片黑。
        private static void 定高(float 用高)
        {
            用高 = Mathf.Clamp(用高, 360f, 板高);
            if (板 != null && Mathf.Abs(板.sizeDelta.y - (用高 + 132f)) > 0.5f)
            {
                板.sizeDelta = new Vector2(板宽, 用高 + 132f);
            }
            内容.sizeDelta = new Vector2(列宽, 用高);
        }

        // ── 第 0 层：四大板块 ───────────────────────────────────
        private static float 画板块()
        {
            Text 引 = 字(内容, "引", 13, 次文, TextAnchor.MiddleLeft, 0f, 0f, 列宽, 22f);
            引.text = "先选族系，进去看这一族系的氏族。";
            for (int i = 0; i < 四族.Length; i++)
            {
                float x = (i % 2) * 336f;
                float y = 34f + (i / 2) * 172f;
                板块卡(x, y, 四族[i][1], 四族[i][2], 四族[i][3], 数族(四族[i][0]), 数人(四族[i][0]),
                    i, 328f, 156f);
            }
            int 他 = 数族("其他");
            if (他 > 0)
            {
                板块卡(0f, 380f, "其他族", "他", "四家之外的族系", 他, 数人("其他"), 4, 664f, 104f);
            }
            // 有「其他族」那一条时，注释要落到它下面，不然会压在这条卡上。
            float 注y = 他 > 0 ? 496f : 396f;
            Text 注 = 字(内容, "注", 12, 三文, TextAnchor.MiddleLeft, 0f, 注y, 列宽, 44f);
            检测.快照 读 = 检测.取(false);
            注.text = 读.一句 + (读.可立 > 0 ? " ｜ 点「立族」把他们组出来" : "")
                + (联动.有修仙 ? "\n" + 联动.灵气话() + "，可在右上「榜 / 仙」看排行与修士"
                    : "\n未装「修仙模组」：装上后这里会多出灵气、修士与仙门读数");
            return 注y + 54f;
        }

        private static void 板块卡(float x, float y, string 名, string 单字, string 说, int 族数, int 人数,
            int 色号, float 宽, float 高)
        {
            Color 主色 = 色号 == 0 ? 主蓝 : (色号 == 1 ? new Color(0.914f, 0.478f, 0.373f, 1f)
                : (色号 == 2 ? 青 : (色号 == 3 ? 金 : new Color(0.663f, 0.588f, 0.945f, 1f))));
            string 键 = 色号 >= 4 ? "其他" : 四族[色号][0];
            Image 卡 = 卡体(内容, x, y, 宽, 高, 26, delegate { 进板块(键); });

            RectTransform 圆 = 框(卡.transform, "圆", 20f, 22f, 60f, 60f);
            Image 圆图 = 贴(圆, 30, new Color(主色.r, 主色.g, 主色.b, 0.18f), false);
            圆图.raycastTarget = false;
            Text 字文 = 字(圆, "字", 24, 主色, TextAnchor.MiddleCenter, 0f, 0f, 60f, 60f);
            字文.text = 单字;

            Text 名文 = 字(卡.transform, "名", 22, 正文, TextAnchor.MiddleLeft, 96f, 26f, 190f, 32f);
            名文.text = 名;
            Text 数文 = 字(卡.transform, "数", 13, 次文, TextAnchor.MiddleLeft, 96f, 62f, 190f, 22f);
            数文.text = 族数 == 0 ? "暂无氏族" : (族数 + " 族 ｜ " + 人数 + " 人");
            Text 说文 = 字(卡.transform, "说明", 11, 三文, TextAnchor.MiddleLeft, 96f, 88f, 190f, 18f);
            说文.text = 说;
            Text 箭 = 字(卡.transform, "箭", 20, 三文, TextAnchor.MiddleCenter, 宽 - 42f, 高 / 2f - 12f, 26f, 26f);
            箭.text = "›";
        }

        private static void 进板块(string 键)
        {
            联动.刷新(false);
            联动.升格();
            读数.采集();
            选中种 = 键;
            页 = 0;
            层 = 1;
            最后动作 = "进入 " + 种名(键);
            重绘();
        }

        // ── 第 1 层：氏族卡片墙 ─────────────────────────────────
        private static float 画列表()
        {
            List<族行> 册 = 该种();
            Text 头 = 字(内容, "头", 13, 次文, TextAnchor.MiddleLeft, 0f, 0f, 列宽, 22f);
            头.text = "共 " + 册.Count + " 族 ｜ 按人数排序 ｜ 场上可立 " + 检测.取(false).可立 + " 人";

            if (册.Count == 0)
            {
                Image 空 = 卡体(内容, 0f, 34f, 列宽, 240f, 28, null);
                RectTransform 圆 = 框(空.transform, "圆", 列宽 / 2f - 34f, 34f, 68f, 68f);
                Image 圆图 = 贴(圆, 34, new Color(主蓝.r, 主蓝.g, 主蓝.b, 0.16f), false);
                圆图.raycastTarget = false;
                Text 图字 = 字(圆, "字", 26, 主蓝, TextAnchor.MiddleCenter, 0f, 0f, 68f, 68f);
                图字.text = "族";
                Text 空题 = 字(空.transform, "空题", 21, 正文, TextAnchor.MiddleCenter, 0f, 118f, 列宽, 30f);
                空题.text = "此族系还没有氏族";
                Text 空说 = 字(空.transform, "空说", 13, 次文, TextAnchor.MiddleCenter, 40f, 156f, 列宽 - 80f, 44f);
                空说.text = "场上要有「文明里成年、且还没成族」的人，按下面「立族」才会把他们组成本模组管得到的氏族。";
                钮(空.transform, "立族", "立　族", 列宽 / 2f - 96f, 196f, 192f, 48f, 主蓝, 点立族, 正文);
                return 34f + 240f;
            }

            int 起 = 页 * 5;
            for (int i = 0; i < 5; i++)
            {
                int 位 = 起 + i;
                if (位 >= 册.Count)
                {
                    break;
                }
                族行 行 = 册[位];
                float y = 30f + i * 122f;
                Image 卡 = 卡体(内容, 0f, y, 列宽, 112f, 24, 造进族(行));
                Color 重 = 行.人数 >= 检测.大宗线 ? 金 : 次文;
                Text 名 = 字(卡.transform, "名", 20, 正文, TextAnchor.MiddleLeft, 24f, 18f, 430f, 28f);
                名.text = 行.名;
                Text 副 = 字(卡.transform, "副", 12, 次文, TextAnchor.MiddleLeft, 24f, 52f, 520f, 22f);
                副.text = 行.人数 + " 人 ｜ 族长 " + 行.族长 + " ｜ 最高第 " + Mathf.Max(1, 行.最高代) + " 代"
                    + (联动.有修仙 ? (" ｜ 修 " + 联动.某族修士(行.族 == null ? 0 : 行.族.id) + " 人") : "");
                Text 序 = 字(卡.transform, "序", 12, 三文, TextAnchor.MiddleRight, 列宽 - 160f, 18f, 110f, 22f);
                序.text = (位 + 1).ToString("00") + (行.人数 >= 检测.大宗线 ? " 大宗" : "");
                Text 箭 = 字(卡.transform, "箭", 20, 重, TextAnchor.MiddleCenter, 列宽 - 44f, 44f, 26f, 26f);
                箭.text = "›";
            }
            float 底y = 640f;
            int 页数 = (册.Count + 4) / 5;
            if (页数 > 1)
            {
                钮(内容, "上页", "‹ 上一页", 0f, 底y, 150f, 44f, 条底, 上一页, 次文);
                Text 页文 = 字(内容, "页", 13, 次文, TextAnchor.MiddleCenter, 170f, 底y, 160f, 44f);
                页文.text = (页 + 1) + " / " + 页数;
                钮(内容, "下页", "下一页 ›", 360f, 底y, 150f, 44f, 条底, 下一页, 次文);
            }
            else
            {
                钮(内容, "立族", "＋ 立族", 0f, 底y, 176f, 44f, 主蓝, 点立族, 正文);
            }
            return 底y + 52f;
        }

        private static UnityAction 造进族(族行 行)
        {
            long id = 行.族 == null ? 0 : 行.族.id;
            string 名 = 行.名;
            return delegate { 进族(id, 名); };
        }

        private static void 进族(long id, string 名)
        {
            选中族ID = id;
            读数.选中ID = id;
            联动.刷新(false);
            读数.采族谱();
            层 = 2;
            最后动作 = "打开族谱：" + 名;
            重绘();
        }

        private static void 上一页()
        {
            if (页 > 0)
            {
                页--;
                重绘();
            }
        }

        private static void 下一页()
        {
            int 页数 = (该种().Count + 4) / 5;
            if (页 + 1 < 页数)
            {
                页++;
                重绘();
            }
        }

        // ── 第 2 层：族谱详情 ───────────────────────────────────
        private static float 画详情(族行 行)
        {
            if (行 == null)
            {
                Image 空 = 卡体(内容, 0f, 40f, 列宽, 180f, 28, null);
                Text 题 = 字(空.transform, "题", 19, 正文, TextAnchor.MiddleCenter, 0f, 70f, 列宽, 30f);
                题.text = "这一族已经不在场上了";
                return 220f;
            }
            Text 号 = 字(内容, "号", 12, 金, TextAnchor.MiddleLeft, 0f, 0f, 列宽, 22f);
            号.text = "第 " + Mathf.Max(1, 行.已用辈) + " 代当家"
                + (联动.有修仙 ? (" ｜ 族运 " + 联动.族运(行.族 == null ? 0 : 行.族.id, 行.人数)
                    + " ｜ 最高 " + 联动.某族最高(行.族 == null ? 0 : 行.族.id)) : "");

            统计(0f, 28f, "在册", 行.人数.ToString(), 主蓝);
            统计(166f, 28f, "族长", 行.族长, 金);
            统计(332f, 28f, "最高代", "第 " + Mathf.Max(1, 行.最高代) + " 代", 青);
            if (联动.有修仙)
            {
                统计(498f, 28f, "修士", 联动.某族修士(行.族 == null ? 0 : 行.族.id) + " 人", 金);
            }
            else
            {
                统计(498f, 28f, "字辈已用", 行.已用辈 + " / 18", 次文);
            }

            Text 辈标 = 字(内容, "辈标", 12, 三文, TextAnchor.MiddleLeft, 0f, 104f, 列宽, 22f);
            辈标.text = "字　辈 ｜ 第 " + Mathf.Max(1, 行.已用辈) + " 字为今辈 ｜ 已用 " + 行.已用辈 + " / 18";
            string 诗 = 行.字辈 == null ? "" : 行.字辈;
            int 今 = Mathf.Max(1, 行.已用辈);
            for (int i = 0; i < 18; i++)
            {
                RectTransform 块 = 框(内容, "辈" + i, i * 36f, 128f, 34f, 34f);
                Image 块图 = 贴(块, 10, i + 1 == 今 ? 主蓝 : 条底, false);
                块图.raycastTarget = false;
                Text 块文 = 字(块, "字", 16, i + 1 == 今 ? 正文 : (i + 1 < 今 ? 金 : 三文),
                    TextAnchor.MiddleCenter, 0f, 0f, 34f, 34f);
                块文.text = i < 诗.Length ? 诗.Substring(i, 1) : "·";
            }

            Text 世标 = 字(内容, "世标", 12, 三文, TextAnchor.MiddleLeft, 0f, 176f, 列宽, 22f);
            世标.text = "祖宗十八代 ｜ 十九格（上九代 → 己 → 下九代）";
            for (int 代 = 1; 代 <= 19; 代++)
            {
                int 位 = 代 - 1;
                格(代, (位 % 4) * 166f, 200f + (位 / 4) * 66f, 行);
            }

            float 钮y = 552f;
            钮(内容, "续辈", "续辈起名", 0f, 钮y, 208f, 48f, 主蓝, 点续辈, 正文);
            钮(内容, "立族", "再立一族", 222f, 钮y, 208f, 48f, 条底, 点立族, 正文);
            钮(内容, "还原", "还原原名", 444f, 钮y, 208f, 48f, 条底, 点还原, 次文);
            钮(内容, "导出", "导出这一族", 0f, 钮y + 56f, 208f, 44f, 条底, 点导出族, 正文);
            钮(内容, "导全", "导出全族谱", 222f, 钮y + 56f, 208f, 44f, 条底, 点导出全, 正文);

            Text 脚 = 字(内容, "脚", 11, 三文, TextAnchor.MiddleLeft, 0f, 钮y + 112f, 列宽, 44f);
            脚.text = "代数：有父链就算真血缘；没父链的按族祖年龄、代距 " + Settings.代距
                + " 年估算。名字按族内代数取字辈，新出生的一代自动接在上一代下面。"
                + (最后动作.Length > 0 ? "\n最近：" + 最后动作 : "");
            return 钮y + 158f;
        }

        private static void 格(int 代, float x, float y, 族行 行)
        {
            int 人 = 行.某代人数(代);
            string 表 = 代 - 1 < 行.各代代表.Count ? 行.各代代表[代 - 1] : "";
            RectTransform 格矩 = 框(内容, "格" + 代, x, y, 158f, 58f);
            Image 格图 = 贴(格矩, 14, 人 > 0 ? 卡底 : 条底, false);
            格图.raycastTarget = false;
            Color 称色 = 代 == 10 ? 金 : (人 > 0 ? 正文 : 三文);
            Text 称 = 字(格矩, "称", 12, 称色, TextAnchor.MiddleLeft, 12f, 6f, 130f, 18f);
            称.text = 世代.称谓(代) + " ｜ " + 人 + " 人";
            Text 代文 = 字(格矩, "代", 10, 三文, TextAnchor.MiddleRight, 12f, 6f, 130f, 18f);
            代文.text = "第" + 代 + "格";
            Text 表文 = 字(格矩, "代表", 13, 人 > 0 ? 次文 : 三文, TextAnchor.MiddleLeft, 12f, 28f, 130f, 22f);
            string 名带境 = string.IsNullOrEmpty(表) ? ""
                : (联动.有修仙 && 联动.人的境界(表).Length > 0 ? 表 + "·" + 联动.人的境界(表) : 表);
            表文.text = 名带境.Length == 0 ? "—" : (名带境.Length > 9 ? 名带境.Substring(0, 8) + "…" : 名带境);
        }

        private static void 统计(float x, float y, string 标, string 值, Color 色)
        {
            RectTransform 块 = 框(内容, "统" + 标, x, y, 158f, 68f);
            Image 块图 = 贴(块, 16, 条底, false);
            块图.raycastTarget = false;
            Text 值文 = 字(块, "值", 20, 色, TextAnchor.MiddleLeft, 14f, 10f, 130f, 30f);
            值文.text = 值;
            Text 标文 = 字(块, "标", 11, 三文, TextAnchor.MiddleLeft, 14f, 42f, 130f, 18f);
            标文.text = 标;
        }

        // ── 功能 ────────────────────────────────────────────────
        private static void 点立族()
        {
            最后动作 = 动作.立族();
            检测.作废();
            最近 = 最后动作;
            重绘();
            ModEntry.说("界面立族：" + 最后动作);
        }

        private static void 点续辈()
        {
            最后动作 = 动作.续辈();
            检测.作废();
            重绘();
            ModEntry.说("界面续辈：" + 最后动作);
        }

        private static void 点还原()
        {
            最后动作 = 动作.还原();
            检测.作废();
            重绘();
            ModEntry.说("界面还原：" + 最后动作);
        }

        private static void 点导出族()
        {
            最后动作 = 导出.一族(当前行());
            重绘();
            ModEntry.说("导出：" + 最后动作);
        }

        private static void 点导出全()
        {
            最后动作 = 导出.全部();
            重绘();
            ModEntry.说("导出：" + 最后动作);
        }

        // ── 第 5 层：仙门（与修仙模组的联合页）───────────────
        private static void 进仙门()
        {
            读数.采集();
            联动.刷新(true);
            联动.升格();
            层 = 5;
            最后动作 = "打开仙门 ｜ " + 联动.最近读数;
            重绘();
        }

        private static float 画仙门()
        {
            if (!联动.有修仙)
            {
                Image 无 = 卡体(内容, 0f, 8f, 列宽, 220f, 28, null);
                Text 题 = 字(无.transform, "题", 19, 正文, TextAnchor.MiddleCenter, 0f, 60f, 列宽, 30f);
                题.text = "未检测到修仙模组";
                Text 说 = 字(无.transform, "说", 13, 次文, TextAnchor.MiddleCenter, 40f, 104f, 列宽 - 80f, 80f);
                说.text = "装上「修仙模组」并至少有一个修士后，这一页会按族列出：修士人数、最高境界、"
                    + "飞升人数、族运；族运到 25 的族会自动升格「仙门」，族名后挂出来。";
                return 240f;
            }

            统计(0f, 0f, "修士", 联动.修士数() + " 人", 主蓝);
            统计(226f, 0f, "飞升", 联动.飞升数() + " 人", 金);
            统计(452f, 0f, "仙门", 仙门族数() + " 族", 青);

            Text 气 = 字(内容, "气", 12, 次文, TextAnchor.MiddleLeft, 0f, 78f, 列宽, 22f);
            气.text = 联动.灵气话() + " ｜ " + 联动.最近读数 + " ｜ 族运 = 修士×2 + 飞升×10 + 大宗+5";
            Text 题2 = 字(内容, "题2", 12, 三文, TextAnchor.MiddleLeft, 0f, 106f, 列宽, 22f);
            题2.text = "有修士的氏族 ｜ 按族运排 ｜ 点一行看族谱";

            List<族行> 册 = 按族运排();
            if (册.Count == 0)
            {
                Text 空 = 字(内容, "空", 13, 次文, TextAnchor.MiddleLeft, 0f, 136f, 列宽, 44f);
                空.text = "本局还没有「有修士的氏族」。先立族，再让修仙模组给这些人授境界；"
                    + "修士一归族，这里就按族运排出来。";
                return 196f;
            }
            int 行数 = Mathf.Min(6, 册.Count);
            for (int i = 0; i < 行数; i++)
            {
                仙门行(册[i], i + 1, 136f + i * 62f);
            }

            float 下 = 136f + 行数 * 62f + 6f;
            Text 事题 = 字(内容, "事题", 11, 三文, TextAnchor.MiddleLeft, 0f, 下, 列宽, 20f);
            事题.text = "近事";
            List<string> 事 = 联动.近事表();
            for (int i = 0; i < 事.Count && i < 3; i++)
            {
                Text 条 = 字(内容, "事" + i, 11, 次文, TextAnchor.MiddleLeft, 0f, 下 + 22f + i * 20f, 列宽, 20f);
                条.text = "· " + 事[i];
            }
            return 下 + 26f + Mathf.Min(事.Count, 3) * 20f;
        }

        private static int 仙门族数()
        {
            int 计 = 0;
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                族行 行 = 读数.族表[i];
                if (行.族 != null && 联动.是仙门(行.族.id, 行.人数))
                {
                    计++;
                }
            }
            return 计;
        }

        private static List<族行> 按族运排()
        {
            List<族行> 册 = new List<族行>();
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                if (读数.族表[i].族 != null && 联动.某族修士(读数.族表[i].族.id) > 0)
                {
                    册.Add(读数.族表[i]);
                }
            }
            for (int i = 1; i < 册.Count; i++)
            {
                族行 手 = 册[i];
                int j = i - 1;
                while (j >= 0 && 运(册[j]) < 运(手))
                {
                    册[j + 1] = 册[j];
                    j--;
                }
                册[j + 1] = 手;
            }
            return 册;
        }

        private static int 运(族行 行)
        {
            return 行.族 == null ? 0 : 联动.族运(行.族.id, 行.人数);
        }

        private static void 仙门行(族行 行, int 位, float y)
        {
            long id = 行.族 == null ? 0 : 行.族.id;
            bool 门 = 联动.是仙门(id, 行.人数);
            Image 条 = 卡体(内容, 0f, y, 列宽, 58f, 22, 造进族(行));
            Text 序 = 字(条.transform, "序", 13, 位 <= 3 ? 金 : 三文, TextAnchor.MiddleLeft, 16f, 4f, 34f, 24f);
            序.text = 位.ToString("00");
            Text 名 = 字(条.transform, "名", 16, 门 ? 金 : 正文, TextAnchor.MiddleLeft, 56f, 4f, 350f, 24f);
            名.text = 行.名 + (门 ? "　仙门" : "");
            Text 副 = 字(条.transform, "副", 11, 次文, TextAnchor.MiddleLeft, 56f, 30f, 400f, 18f);
            副.text = "修士 " + 联动.某族修士(id) + " ｜ 最高 " + 联动.某族最高(id)
                + " ｜ 飞升 " + 联动.某族飞升(id);
            Text 右 = 字(条.transform, "右", 13, 主蓝, TextAnchor.MiddleRight, 列宽 - 120f, 14f, 96f, 24f);
            右.text = "族运 " + 联动.族运(id, 行.人数);
        }

        // ── 第 4 层：排行 ──────────────────────────────────────
        private static void 进排行()
        {
            读数.采集();
            层 = 4;
            最后动作 = "打开排行";
            重绘();
        }

        private static float 画排行()
        {
            统计(0f, 0f, "氏族", 读数.族数 + " 族", 主蓝);
            统计(226f, 0f, "在册", 读数.总人 + " 人", 青);
            统计(452f, 0f, "大宗", 检测.大宗数() + " 族", 金);

            // 族榜：按在册人数排。人数相同按 id 递增，保证每次刷新顺序不乱跳。
            Text 族题 = 字(内容, "族题", 12, 三文, TextAnchor.MiddleLeft, 0f, 76f, 列宽, 22f);
            族题.text = "族　榜 ｜ 按在册人数 ｜ 点一行看族谱";

            List<族行> 册 = 排好的族();
            if (册.Count == 0)
            {
                Image 空 = 卡体(内容, 0f, 102f, 列宽, 132f, 24, null);
                Text 文 = 字(空.transform, "文", 15, 次文, TextAnchor.MiddleCenter, 0f, 52f, 列宽, 26f);
                文.text = "还没有氏族上榜。先在族系页按「立族」组出第一族。";
            }
            HashSet<Actor> 修士 = 联动.有修仙 ? 联动.修士集(600) : new HashSet<Actor>();
            int 行数 = Mathf.Min(7, 册.Count);
            for (int i = 0; i < 行数; i++)
            {
                排行榜行(册[i], i + 1, 102f + i * 56f, 修士);
            }

            // 修士榜：只有装了修仙模组才画，没有就留一句话，不占版面。
            float 下 = 102f + 行数 * 56f + 10f;
            if (!联动.有修仙)
            {
                Text 无 = 字(内容, "无仙", 12, 三文, TextAnchor.MiddleLeft, 0f, 下, 列宽, 22f);
                无.text = "未检测到「修仙模组」：装上后这里会多一列「族内修士」和一页修士榜。";
                return 下 + 28f;
            }
            Text 仙题 = 字(内容, "仙题", 12, 三文, TextAnchor.MiddleLeft, 0f, 下, 列宽, 22f);
            仙题.text = "修士榜 ｜ " + 联动.灵气话() + " ｜ 共 " + 联动.修士数() + " 人 ｜ 前 4 名按境界序";
            List<object[]> 榜 = 联动.榜(6);
            if (榜.Count == 0)
            {
                Text 空仙 = 字(内容, "空仙", 12, 三文, TextAnchor.MiddleLeft, 0f, 下 + 26f, 列宽, 22f);
                空仙.text = "这一局还没有修士。修仙模组的「天道之子」可以点一个出来。";
                return 下 + 56f;
            }
            for (int i = 0; i < 榜.Count && i < 4; i++)
            {
                float y = 下 + 26f + i * 46f;
                Image 条 = 卡体(内容, 0f, y, 列宽, 40f, 18, null);
                Text 名 = 字(条.transform, "名", 14, 正文, TextAnchor.MiddleLeft, 46f, 6f, 260f, 28f);
                string 榜名 = 榜[i][0] == null ? "无名" : 榜[i][0].ToString();
                string 族名 = 联动.人的族名(榜名);
                名.text = 族名.Length > 0 ? 榜名 + "　" + 族名 : 榜名;
                Text 序 = 字(条.transform, "序", 12, 三文, TextAnchor.MiddleLeft, 16f, 6f, 30f, 28f);
                序.text = (i + 1).ToString("00");
                Text 界 = 字(条.transform, "界", 13, 金, TextAnchor.MiddleRight, 列宽 - 240f, 6f, 220f, 28f);
                界.text = 榜[i][1].ToString();
            }
            return 下 + 26f + Mathf.Min(榜.Count, 4) * 46f + 8f;
        }

        private static List<族行> 排好的族()
        {
            List<族行> 册 = new List<族行>();
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                册.Add(读数.族表[i]);
            }
            // 插入排序：族数一般几十，够用且没有闭包开销。
            for (int i = 1; i < 册.Count; i++)
            {
                族行 手 = 册[i];
                int j = i - 1;
                while (j >= 0 && 比(册[j], 手) < 0)
                {
                    册[j + 1] = 册[j];
                    j--;
                }
                册[j + 1] = 手;
            }
            return 册;
        }

        private static int 比(族行 a, 族行 b)
        {
            if (a.人数 != b.人数)
            {
                return a.人数 < b.人数 ? -1 : 1;
            }
            long 甲 = a.族 == null ? 0 : a.族.id;
            long 乙 = b.族 == null ? 0 : b.族.id;
            return 甲 < 乙 ? 1 : (甲 > 乙 ? -1 : 0);
        }

        private static void 排行榜行(族行 行, int 位, float y, HashSet<Actor> 修士)
        {
            Image 条 = 卡体(内容, 0f, y, 列宽, 52f, 20, 造进族(行));
            Text 序 = 字(条.transform, "序", 14, 位 <= 3 ? 金 : 三文, TextAnchor.MiddleLeft, 16f, 4f, 34f, 24f);
            序.text = 位.ToString("00");
            Text 名 = 字(条.transform, "名", 17, 正文, TextAnchor.MiddleLeft, 56f, 4f, 300f, 24f);
            名.text = 行.名;
            int 修 = 联动.族内修士(行.族, 修士);
            Text 副 = 字(条.transform, "副", 11, 次文, TextAnchor.MiddleLeft, 56f, 28f, 320f, 18f);
            副.text = 行.人数 + " 人 ｜ 第 " + Mathf.Max(1, 行.最高代) + " 代"
                + (联动.有修仙 ? (" ｜ 修士 " + 修 + " 人") : "");
            Text 右 = 字(条.transform, "右", 15, 行.人数 >= 60 ? 金 : 次文, TextAnchor.MiddleRight, 列宽 - 120f, 14f, 96f, 24f);
            右.text = 行.人数.ToString();
        }

        // ── 第 3 层：设置 ──────────────────────────────────────
        private static void 进设置()
        {
            层 = 3;
            最后动作 = "打开设置";
            重绘();
        }

        private static float 画设置()
        {
            开关行(0f, "接管场上所有名字", "王国、城市、家族、文明、语言、宗教、联盟、亚种一次改完", Settings.接管名牌, 反接管);
            开关行(68f, "实时补名", "新生的人、新立的族在 0.3 秒内换成中文名", Settings.实时补名, 反实时);
            开关行(136f, "字辈循环", "十八字用完之后从头再转，族再大也不会没字可用", Settings.字辈循环, 反循环);
            开关行(204f, "女子也取字辈", "关掉后女性只取单字名，不占辈字", Settings.女子用辈, 反女子);
            开关行(272f, "长氏族名", "郡望＋姓＋氏三段（陇西李氏），关掉只留姓＋氏", Settings.长氏族名, 反长名);
            开关行(340f, "他族也走中式", "精灵、兽人、矮人也用「姓＋氏」的句式", Settings.非人族中式, 反他族);
            开关行(408f, "F8 热键", "关掉后只能用页签钮（点氏族页签再点入口）进出面板", Settings.热键开窗, 反热键);

            // 检测快照：把「为什么面板不再每秒扫全场」写在面板上，顺便留个手动重扫。
            检测.快照 读 = 检测.取(false);
            Image 快 = 卡体(内容, 0f, 476f, 列宽, 60f, 22, null);
            Text 快名 = 字(快.transform, "名", 15, 正文, TextAnchor.MiddleLeft, 20f, 8f, 320f, 24f);
            快名.text = "检测快照";
            Text 快说 = 字(快.transform, "说", 11, 三文, TextAnchor.MiddleLeft, 20f, 34f, 380f, 18f);
            快说.text = (读.有效 ? "已扫 " + Mathf.Max(0f, Time.unscaledTime - 读.时刻).ToString("0.0") + " 秒"
                    : "还没扫") + " ｜ " + 读.一句;
            钮(快.transform, "重扫", "立即重扫", 列宽 - 136f, 14f, 116f, 32f, 条底, 点重扫, 正文);

            Image 距 = 卡体(内容, 0f, 544f, 列宽, 60f, 22, null);
            Text 距名 = 字(距.transform, "名", 15, 正文, TextAnchor.MiddleLeft, 20f, 8f, 300f, 24f);
            距名.text = "代距（估算无父链时一代多少年）";
            Text 距值 = 字(距.transform, "值", 18, 主蓝, TextAnchor.MiddleCenter, 列宽 - 190f, 8f, 80f, 40f);
            距值.text = Settings.代距 + " 年";
            钮(距.transform, "减", "－", 列宽 - 108f, 12f, 36f, 36f, 条底, 减代距, 正文);
            钮(距.transform, "加", "＋", 列宽 - 64f, 12f, 36f, 36f, 主蓝, 加代距, 正文);

            Text 脚 = 字(内容, "脚", 11, 三文, TextAnchor.MiddleLeft, 0f, 616f, 列宽, 44f);
            脚.text = "这些开关只改内存里的这一局；要长期生效请改 default_config.json。\n"
                + "当前：" + Settings.摘要();
            return 668f;
        }

        private static void 点重扫()
        {
            检测.作废();
            读数.采集();
            联动.刷新(true);
            检测.取(true);
            最后动作 = "检测已重算 ｜ " + 检测.一句话();
            重绘();
        }

        private static void 开关行(float y, string 名, string 说明, bool 值, UnityAction 法)
        {
            Image 行 = 卡体(内容, 0f, y, 列宽, 60f, 22, 法);
            Text 名文 = 字(行.transform, "名", 15, 正文, TextAnchor.MiddleLeft, 20f, 8f, 400f, 24f);
            名文.text = 名;
            Text 说 = 字(行.transform, "说", 11, 三文, TextAnchor.MiddleLeft, 20f, 34f, 470f, 18f);
            说.text = 说明;
            RectTransform 泡 = 框(行.transform, "泡", 列宽 - 96f, 16f, 72f, 28f);
            Image 泡图 = 贴(泡, 14, 值 ? new Color(主蓝.r, 主蓝.g, 主蓝.b, 0.22f) : 条底, false);
            泡图.raycastTarget = false;
            Text 泡文 = 字(泡, "文", 12, 值 ? 主蓝 : 三文, TextAnchor.MiddleCenter, 0f, 0f, 72f, 28f);
            泡文.text = 值 ? "已开" : "已关";
        }

        private static void 反接管()
        {
            Settings.接管名牌 = !Settings.接管名牌;
            重绘();
        }

        private static void 反实时()
        {
            Settings.实时补名 = !Settings.实时补名;
            重绘();
        }

        private static void 反循环()
        {
            Settings.字辈循环 = !Settings.字辈循环;
            重绘();
        }

        private static void 反女子()
        {
            Settings.女子用辈 = !Settings.女子用辈;
            重绘();
        }

        private static void 反长名()
        {
            Settings.长氏族名 = !Settings.长氏族名;
            重绘();
        }

        private static void 反他族()
        {
            Settings.非人族中式 = !Settings.非人族中式;
            重绘();
        }

        private static void 反自动开()
        {
            Settings.进世界开窗 = !Settings.进世界开窗;
            重绘();
        }

        private static void 反热键()
        {
            Settings.热键开窗 = !Settings.热键开窗;
            重绘();
        }

        private static void 减代距()
        {
            Settings.代距 = Mathf.Max(8, Settings.代距 - 1);
            重绘();
        }

        private static void 加代距()
        {
            Settings.代距 = Mathf.Min(30, Settings.代距 + 1);
            重绘();
        }

        // ── 数据 ────────────────────────────────────────────────
        private static 族行 当前行()
        {
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                if (读数.族表[i].族 != null && 读数.族表[i].族.id == 选中族ID)
                {
                    return 读数.族表[i];
                }
            }
            return 读数.族表.Count > 0 ? 读数.族表[0] : null;
        }

        private static List<族行> 该种()
        {
            List<族行> 出 = new List<族行>();
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                if (种(读数.族表[i]) == 选中种)
                {
                    出.Add(读数.族表[i]);
                }
            }
            return 出;
        }

        private static int 数族(string 键)
        {
            int 计 = 0;
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                if (种(读数.族表[i]) == 键)
                {
                    计++;
                }
            }
            return 计;
        }

        private static int 数人(string 键)
        {
            int 计 = 0;
            for (int i = 0; i < 读数.族表.Count; i++)
            {
                if (种(读数.族表[i]) == 键)
                {
                    计 += 读数.族表[i].人数;
                }
            }
            return 计;
        }

        // 族归哪一族系：先问 Clan.species_id，读不到就退族长的亚种。
        private static string 种(族行 行)
        {
            if (行 == null || 行.族 == null)
            {
                return "其他";
            }
            string 键 = "";
            try
            {
                键 = 行.族.species_id;
            }
            catch (Exception)
            {
                键 = "";
            }
            if (string.IsNullOrEmpty(键))
            {
                try
                {
                    Actor 长 = 行.族.hasChief() ? 行.族.getChief() : null;
                    if (长 != null && 长.subspecies != null)
                    {
                        键 = 长.subspecies.species_id;
                    }
                }
                catch (Exception)
                {
                    键 = "";
                }
            }
            for (int i = 0; i < 四族.Length; i++)
            {
                if (四族[i][0] == 键)
                {
                    return 键;
                }
            }
            return "其他";
        }

        public static string 种名(string 键)
        {
            for (int i = 0; i < 四族.Length; i++)
            {
                if (四族[i][0] == 键)
                {
                    return 四族[i][1];
                }
            }
            return "其他族";
        }

        // ── 造件 ────────────────────────────────────────────────
        private static RectTransform 框(Transform 父, string 名, float x, float y, float 宽, float 高)
        {
            GameObject 物 = new GameObject(名, typeof(RectTransform));
            物.transform.SetParent(父, false);
            RectTransform 矩 = 物.GetComponent<RectTransform>();
            矩.anchorMin = new Vector2(0f, 1f);
            矩.anchorMax = new Vector2(0f, 1f);
            矩.pivot = new Vector2(0f, 1f);
            矩.sizeDelta = new Vector2(宽, 高);
            矩.anchoredPosition = new Vector2(x, -y);
            return 矩;
        }

        private static Image 贴(RectTransform 矩, int 角, Color 色, bool 可点)
        {
            Image 图 = 矩.gameObject.AddComponent<Image>();
            图.sprite = 圆角.取(角);
            图.type = Image.Type.Sliced;
            图.color = 色;
            图.raycastTarget = 可点;
            return 图;
        }

        private static Text 字(Transform 父, string 名, int 号, Color 色, TextAnchor 齐,
            float x, float y, float 宽, float 高)
        {
            RectTransform 矩 = 框(父, "字_" + 名, x, y, 宽, 高);
            Text 文 = 矩.gameObject.AddComponent<Text>();
            文.font = 中文.字体();
            文.fontSize = 号;
            文.color = 色;
            文.alignment = 齐;
            文.supportRichText = true;
            文.horizontalOverflow = HorizontalWrapMode.Wrap;
            文.verticalOverflow = VerticalWrapMode.Overflow;
            文.raycastTarget = false;
            return 文;
        }

        private static Image 卡体(Transform 父, float x, float y, float 宽, float 高, int 角, UnityAction 法)
        {
            RectTransform 矩 = 框(父, "卡", x, y, 宽, 高);
            Image 图 = 贴(矩, 角, 卡底, true);
            if (法 != null)
            {
                热区 区 = new 热区();
                区.矩 = 矩;
                区.图 = 图;
                区.常色 = 卡底;
                区.悬色 = 卡悬;
                区.法 = 法;
                页热.Add(区);
            }
            return 图;
        }

        private static RectTransform 钮(Transform 父, string 名, string 文, float x, float y,
            float 宽, float 高, Color 色, UnityAction 法)
        {
            return 钮(父, 名, 文, x, y, 宽, 高, 色, 法, 正文);
        }

        private static RectTransform 钮(Transform 父, string 名, string 文, float x, float y,
            float 宽, float 高, Color 色, UnityAction 法, Color 字色)
        {
            RectTransform 矩 = 框(父, "钮_" + 名, x, y, 宽, 高);
            Image 图 = 贴(矩, Mathf.RoundToInt(高 / 2f), 色, true);
            热区 区 = new 热区();
            区.矩 = 矩;
            区.图 = 图;
            区.常色 = 色;
            区.悬色 = 悬(色);
            区.法 = 法;
            页热.Add(区);
            Text 文文 = 字(矩, "文", 15, 字色, TextAnchor.MiddleCenter, 0f, 0f, 宽, 高);
            文文.text = 文;
            return 矩;
        }

        private static RectTransform 常钮(Transform 父, string 名, string 文, float x, float y,
            float 宽, float 高, Color 色, UnityAction 法, Color 字色, int 角)
        {
            RectTransform 矩 = 框(父, "钮_" + 名, x, y, 宽, 高);
            Image 图 = 贴(矩, 角, 色, true);
            热区 区 = new 热区();
            区.矩 = 矩;
            区.图 = 图;
            区.常色 = 色;
            区.悬色 = 悬(色);
            区.法 = 法;
            热.Add(区);
            Text 文文 = 字(矩, "文", 20, 字色, TextAnchor.MiddleCenter, 0f, 0f, 宽, 高);
            文文.text = 文;
            return 矩;
        }

        private static void 描(Transform 父, Color 色, float 距)
        {
            Outline 描边 = 父.gameObject.AddComponent<Outline>();
            描边.effectColor = 色;
            描边.effectDistance = new Vector2(距, -距);
        }
    }
}



















