using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace 氏族
{
	public static class 界面
	{
		private class 热区
		{
			public RectTransform 矩;

			public Image 图;

			public Color 常色;

			public Color 悬色;

			public UnityAction 法;
		}

		[CompilerGenerated]
		private static class _003C_003EO
		{
			public static UnityAction _003C0_003E__退一层;

			public static UnityAction _003C1_003E__关闭;

			public static UnityAction _003C2_003E__强刷;

			public static UnityAction _003C3_003E__进设置;

			public static UnityAction _003C4_003E__进排行;


			public static UnityAction _003C6_003E__点立族;

			public static UnityAction _003C7_003E__上一页;

			public static UnityAction _003C8_003E__下一页;

			public static UnityAction _003C9_003E__点续辈;

			public static UnityAction _003C10_003E__点还原;

			public static UnityAction _003C11_003E__点导出族;

			public static UnityAction _003C12_003E__点导出全;

			public static UnityAction _003C13_003E__换批;

			public static UnityAction _003C14_003E__换姓;

			public static UnityAction _003C15_003E__风格0;

			public static UnityAction _003C16_003E__风格1;

			public static UnityAction _003C17_003E__风格2;

			public static UnityAction _003C18_003E__点名框;

			public static UnityAction _003C19_003E__复原名;

			public static UnityAction _003C20_003E__换首;

			public static UnityAction _003C21_003E__格18;

			public static UnityAction _003C22_003E__格19;

			public static UnityAction _003C23_003E__点确认立族;

			public static UnityAction _003C24_003E__点批量立族;

			public static UnityAction _003C25_003E__反接管;

			public static UnityAction _003C26_003E__反实时;

			public static UnityAction _003C27_003E__反循环;

			public static UnityAction _003C28_003E__反女子;

			public static UnityAction _003C29_003E__反他族;

			public static UnityAction _003C30_003E__反热键;

			public static UnityAction _003C31_003E__点重扫;

			public static UnityAction _003C32_003E__减代距;

			public static UnityAction _003C33_003E__加代距;

			public static UnityAction _003C34_003E__反风格0;

			public static UnityAction _003C35_003E__反风格1;

			public static UnityAction _003C36_003E__反风格2;

		}

		public const float 板宽 = 720f;

		public const float 板高 = 820f;

		private const float 边 = 28f;

		private const float 列宽 = 664f;

		private static readonly Color 底 = new Color(0.055f, 0.067f, 0.086f, 0.98f);

		private static readonly Color 卡底 = new Color(0.098f, 0.115f, 0.148f, 1f);

		private static readonly Color 卡悬 = new Color(0.145f, 0.168f, 0.208f, 1f);

		private static readonly Color 条底 = new Color(0.078f, 0.092f, 0.12f, 1f);

		private static readonly Color 主蓝 = new Color(0.231f, 0.42f, 0.961f, 1f);

		private static readonly Color 青 = new Color(0.235f, 0.788f, 0.902f, 1f);

		private static readonly Color 金 = new Color(0.902f, 0.745f, 0.451f, 1f);

		private static readonly Color 正文 = new Color(0.929f, 0.945f, 0.969f, 1f);

		private static readonly Color 次文 = new Color(0.557f, 0.596f, 0.651f, 1f);

		private static readonly Color 三文 = new Color(0.373f, 0.408f, 0.459f, 1f);

		public static readonly string[][] 四族 = new string[4][]
		{
			new string[4] { "human", "人类", "人", "郡望为姓，宗族相承" },
			new string[4] { "orc", "兽人", "兽", "黑石血牙，部族为氏" },
			new string[4] { "elf", "精灵", "精", "风华银月，雅姓为族" },
			new string[4] { "dwarf", "矮人", "矮", "铁炉深岩，锻造为氏" }
		};

		private static readonly Vector3[] 角点 = (Vector3[])(object)new Vector3[4];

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

		private static Actor 族主人;

		private static int 候选起;

		private static int 姓位;

		private static string 立族地名 = "";

		private static string 立族名 = "";

		private static string 立族首 = "";

		private static int 立族格 = 19;

		private static int 立族风格;

		private static bool 名手改;

		private static bool 姓手改;

		private static string 姓存 = "";

		private static bool 输名中;

		private static int 首序;

		private static int 立族来层;

		private static Text 名字文;

		private static bool 已自动开;

		private static int 排法;

		private static bool 只看大宗;

		private static int 排行种;

		private static readonly UnityAction 钮排人数 = new UnityAction(点排人数);

		private static readonly UnityAction 钮排代数 = new UnityAction(点排代数);

		private static readonly UnityAction 钮排新立 = new UnityAction(点排新立);

		private static readonly UnityAction 钮切大宗 = new UnityAction(点切大宗);

		private static readonly UnityAction 钮排族 = new UnityAction(点排族);

		private static readonly UnityAction 钮排大宗 = new UnityAction(点排大宗);

		private static readonly UnityAction 钮排字辈 = new UnityAction(点排字辈);

		private static readonly UnityAction 钮复制谱 = new UnityAction(点复制谱);

		private static readonly UnityAction 钮导CSV = new UnityAction(点导CSV);

		private static readonly UnityAction 钮导MD = new UnityAction(点导MD);

		public static bool 已建
		{
			get
			{
				return (object)(object)板 != (object)null;
			}
		}

		public static bool 建(out string 读数)
		{
			if ((object)(object)板 != (object)null)
			{
				读数 = "面板已在场上";
				return true;
			}
			if ((object)(object)CanvasMain.instance == (object)null)
			{
				读数 = "CanvasMain 还没起来";
				return false;
			}
			try
			{
				根 = new GameObject("shiclan_ui", new Type[1] { typeof(RectTransform) });
				UnityEngine.Object.DontDestroyOnLoad(根);
				Canvas 画 = 根.AddComponent<Canvas>();
				画.renderMode = (RenderMode)0;
				画.sortingOrder = 9100;
				画.pixelPerfect = true;
				CanvasScaler 缩 = 根.AddComponent<CanvasScaler>();
				缩.uiScaleMode = (CanvasScaler.ScaleMode)0;
				缩.scaleFactor = 1f;
				缩.referencePixelsPerUnit = 100f;
				根.AddComponent<GraphicRaycaster>();
				板 = 框(根.transform, "板", 0f, 0f, 720f, 820f);
				板.anchorMin = new Vector2(0.5f, 0.5f);
				板.anchorMax = new Vector2(0.5f, 0.5f);
				板.pivot = new Vector2(0.5f, 0.5f);
				板.anchoredPosition = new Vector2(0f, 4f);
				Image 板图 = 贴(板, 32, 底, false);
				((Graphic)板图).raycastTarget = true;
				描((Transform)(object)板, new Color(0f, 0f, 0f, 0.55f), 8f);
				描((Transform)(object)板, new Color(1f, 1f, 1f, 0.045f), 1f);
				拖区 = 框((Transform)(object)板, "拖区", 0f, 0f, 720f, 96f);
				标题文 = 字((Transform)(object)板, "标题", 30, 正文, (TextAnchor)3, 28f, 16f, 520f, 40f);
				副标文 = 字((Transform)(object)板, "副标", 13, 次文, (TextAnchor)3, 28f, 56f, 480f, 24f);
				RectTransform 父 = 板;
				Color 色 = 条底;
				object obj = _003C_003EO._003C0_003E__退一层;
				if (obj == null)
				{
					UnityAction val = 退一层;
					_003C_003EO._003C0_003E__退一层 = val;
					obj = (object)val;
				}
				返回钮 = 常钮((Transform)(object)父, "返回", "‹", 22f, 22f, 44f, 44f, 色, (UnityAction)obj, 金, 24);
				RectTransform 父2 = 板;
				Color 色2 = 条底;
				object obj2 = _003C_003EO._003C1_003E__关闭;
				if (obj2 == null)
				{
					UnityAction val2 = 关闭;
					_003C_003EO._003C1_003E__关闭 = val2;
					obj2 = (object)val2;
				}
				关闭钮 = 常钮((Transform)(object)父2, "关闭", "×", 654f, 22f, 44f, 44f, 色2, (UnityAction)obj2, 次文, 24);
				RectTransform 父3 = 板;
				Color 色3 = 条底;
				object obj3 = _003C_003EO._003C2_003E__强刷;
				if (obj3 == null)
				{
					UnityAction val3 = 强刷;
					_003C_003EO._003C2_003E__强刷 = val3;
					obj3 = (object)val3;
				}
				常钮((Transform)(object)父3, "刷新", "刷", 602f, 22f, 44f, 44f, 色3, (UnityAction)obj3, 次文, 24);
				RectTransform 父4 = 板;
				Color 色4 = 条底;
				object obj4 = _003C_003EO._003C3_003E__进设置;
				if (obj4 == null)
				{
					UnityAction val4 = 进设置;
					_003C_003EO._003C3_003E__进设置 = val4;
					obj4 = (object)val4;
				}
				常钮((Transform)(object)父4, "设置", "设", 550f, 22f, 44f, 44f, 色4, (UnityAction)obj4, 次文, 24);
				RectTransform 父5 = 板;
				Color 色5 = 条底;
				object obj5 = _003C_003EO._003C4_003E__进排行;
				if (obj5 == null)
				{
					UnityAction val5 = 进排行;
					_003C_003EO._003C4_003E__进排行 = val5;
					obj5 = (object)val5;
				}
				常钮((Transform)(object)父5, "排行", "榜", 498f, 22f, 44f, 44f, 色5, (UnityAction)obj5, 次文, 24);
				内容 = 框((Transform)(object)板, "内容", 28f, 108f, 664f, 688f);
				内容原位 = 内容.anchoredPosition;
				((Component)板).gameObject.SetActive(false);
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

		public static void 打开()
		{
			if ((object)(object)板 == (object)null)
			{
				最近 = "界面还没建，开这一下没落下";
				return;
			}
			((Component)板).gameObject.SetActive(true);
			((Transform)板).SetAsLastSibling();
			开着 = true;
			签 = "?";
			读数.采集();
			重绘();
		}

		public static void 关闭()
		{
			if (!((object)(object)板 == (object)null))
			{
				((Component)板).gameObject.SetActive(false);
				开着 = false;
				最近 = "已收起";
			}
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
			if (层 == 5)
			{
				层 = 立族来层;
				输名中 = false;
			}
			else
			{
				层--;
			}
			页 = 0;
			最后动作 = "返回上一层";
			重绘();
		}

		public static void 心跳()
		{
			if (!((object)(object)板 == (object)null) && 开着)
			{
			}
		}

		public static void 自检开窗()
		{
			if (!((object)(object)板 != (object)null))
			{
				string 读;
				建(out 读);
				if (Settings.进世界开窗 && !已自动开)
				{
					已自动开 = true;
					打开();
				}
			}
		}

		public static void 强刷()
		{
			检测.作废();
			读数.采集();
			重绘();
			最后动作 = "已重读场上数据 ｜ " + 检测.一句话();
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
				CanvasGroup 组 = ((Component)内容).GetComponent<CanvasGroup>();
				if ((object)(object)组 == (object)null)
				{
					组 = ((Component)内容).gameObject.AddComponent<CanvasGroup>();
				}
				组.alpha = e;
				内容.anchoredPosition = 内容原位 + new Vector2(0f, -16f * (1f - e));
			}
			if ((object)(object)板 == (object)null || !开着)
			{
				上帧按住 = false;
				return;
			}
			if (Input.GetKeyDown((KeyCode)27))
			{
				if (层 == 5 && 输名中)
				{
					输名中 = false;
					if ((object)(object)名字文 != (object)null)
					{
						名字文.text = ((立族名.Length > 0) ? 立族名 : "输字…");
					}
				}
				else
				{
					退一层();
				}
				return;
			}
			if (层 == 5 && 输名中)
			{
				string 打 = Input.inputString;
				if (!string.IsNullOrEmpty(打))
				{
					for (int i = 0; i < 打.Length; i++)
					{
						char 码 = 打[i];
						if (码 == '\b')
						{
							立族名 = ((立族名.Length > 0) ? 立族名.Substring(0, 立族名.Length - 1) : "");
						}
						else if (码 >= ' ' && 码 != '\n' && 码 != '\r' && 立族名.Length < 12)
						{
							立族名 += 码;
						}
					}
					名手改 = 立族名.Length > 0;
					if ((object)(object)名字文 != (object)null)
					{
						名字文.text = ((立族名.Length > 0) ? 立族名 : "输字…") + "｜";
					}
				}
			}
			Vector2 鼠 = Input.mousePosition;
			bool 按 = Input.GetMouseButton(0);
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
			for (int j = 0; j < 热.Count; j++)
			{
				命中 = 试(热[j], 鼠, 按, j, 命中);
			}
			for (int k = 0; k < 页热.Count; k++)
			{
				命中 = 试(页热[k], 鼠, 按, 热.Count + k, 命中);
			}
			if (按 && !上帧按住 && 命中 < 0 && 层 == 5 && 输名中 && !落在内(拖区, 鼠))
			{
				输名中 = false;
				if ((object)(object)名字文 != (object)null)
				{
					名字文.text = ((立族名.Length > 0) ? 立族名 : "输字…");
				}
			}
			if (按 && !上帧按住 && 命中 >= 0)
			{
				UnityAction 法 = ((命中 < 热.Count) ? 热[命中].法 : 页热[命中 - 热.Count].法);
				if (法 != null)
				{
					try
					{
						法.Invoke();
					}
					catch (Exception e2)
					{
						ModEntry.说("界面动作抛了：" + e2.GetType().Name + " " + e2.Message + " @@ " + e2.StackTrace);
					}
				}
				上帧按住 = true;
				return;
			}
			if (按 && !上帧按住 && 命中 < 0 && 落在内(拖区, 鼠))
			{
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

		private static Vector2 收边(Vector2 位)
		{
			float 半x = Mathf.Max(0f, (float)Screen.width / 2f - 120f);
			float 半y = Mathf.Max(0f, (float)Screen.height / 2f - 80f);
			return new Vector2(Mathf.Clamp(位.x, 0f - 半x, 半x), Mathf.Clamp(位.y, 0f - 半y, 半y));
		}

		private static int 试(热区 区, Vector2 鼠, bool 按, int 位, int 命中)
		{
			if (落在内(区.矩, 鼠))
			{
				if ((object)(object)区.图 != (object)null && ((Graphic)区.图).color != 区.悬色)
				{
					((Graphic)区.图).color = 区.悬色;
				}
				((Transform)区.矩).localScale = (Vector3)(按 ? new Vector3(0.96f, 0.96f, 1f) : Vector3.one);
				if (命中 < 0)
				{
					命中 = 位;
				}
			}
			else
			{
				if ((object)(object)区.图 != (object)null && ((Graphic)区.图).color != 区.常色)
				{
					((Graphic)区.图).color = 区.常色;
				}
				if ((object)(object)区.矩 != (object)null && ((Transform)区.矩).localScale.x != 1f)
				{
					((Transform)区.矩).localScale = Vector3.one;
				}
			}
			return 命中;
		}

		private static bool 落在内(RectTransform 矩, Vector2 鼠)
		{
			if ((object)(object)矩 == (object)null || !((Component)矩).gameObject.activeInHierarchy)
			{
				return false;
			}
			矩.GetWorldCorners(角点);
			Vector2 左 = RectTransformUtility.WorldToScreenPoint((Camera)null, 角点[0]);
			Vector2 右 = RectTransformUtility.WorldToScreenPoint((Camera)null, 角点[2]);
			return 鼠.x >= 左.x - 4f && 鼠.x <= 右.x + 4f && 鼠.y >= 左.y - 4f && 鼠.y <= 右.y + 4f;
		}

		private static Color 悬(Color 常)
		{
			float 亮 = 0.12f;
			return new Color(Mathf.Lerp(常.r, 1f, 亮), Mathf.Lerp(常.g, 1f, 亮), Mathf.Lerp(常.b, 1f, 亮), 常.a);
		}

		public static void 重绘()
		{
			if (!((object)(object)内容 == (object)null))
			{
				清空(内容);
				页热.Clear();
				上次重绘 = Time.unscaledTime;
				CanvasGroup 组 = ((Component)内容).GetComponent<CanvasGroup>();
				if ((object)(object)组 == (object)null)
				{
					组 = ((Component)内容).gameObject.AddComponent<CanvasGroup>();
				}
				组.alpha = 0f;
				动画 = 0f;
				bool 有返回 = 层 > 0;
				if ((object)(object)返回钮 != (object)null)
				{
					((Component)返回钮).gameObject.SetActive(有返回);
				}
				float 题x = (有返回 ? 78f : 28f);
				((Graphic)标题文).rectTransform.anchoredPosition = new Vector2(题x, -16f);
				((Graphic)副标文).rectTransform.anchoredPosition = new Vector2(题x, -56f);
				((Graphic)副标文).rectTransform.sizeDelta = new Vector2(438f - 题x, 24f);
				if (层 == 0)
				{
					标题文.text = "氏族";
					副标文.text = "四大族系 ｜ " + 读数.族数 + " 族 ｜ 在册 " + 读数.总人 + " 人 ｜ v1.0.3";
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
					标题文.text = "立族";
					副标文.text = "自定义 ｜ 族长、族名、姓、聚落、字辈、格数 ｜ v1.0.3";
					定高(画立族());
				}
				else if (层 == 4)
				{
					标题文.text = "排行";
					副标文.text = "族榜 ｜ 按在册人数 ｜ 点一行看族谱";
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
					标题文.text = ((行 == null) ? "族谱" : 行.名);
					副标文.text = ((行 == null) ? "还没有选中氏族" : ("在册 " + 行.人数 + " 人 ｜ 族长 " + 行.族长 + " ｜ 最高第 " + Mathf.Max(1, 行.最高代) + " 代"));
					定高(画详情(行));
				}
			}
		}

		private static void 清空(RectTransform 父)
		{
			for (int i = ((Transform)父).childCount - 1; i >= 0; i--)
			{
				GameObject 物 = ((Component)((Transform)父).GetChild(i)).gameObject;
				物.SetActive(false);
				UnityEngine.Object.Destroy(物);
			}
		}

		private static void 定高(float 用高)
		{
			用高 = Mathf.Clamp(用高, 360f, 820f);
			if ((object)(object)板 != (object)null && Mathf.Abs(板.sizeDelta.y - (用高 + 132f)) > 0.5f)
			{
				板.sizeDelta = new Vector2(720f, 用高 + 132f);
			}
			内容.sizeDelta = new Vector2(664f, 用高);
		}

		private static float 画板块()
		{
			Text 引 = 字((Transform)(object)内容, "引", 13, 次文, (TextAnchor)3, 0f, 0f, 664f, 22f);
			引.text = "先选族系，进去看这一族系的氏族。";
			for (int i = 0; i < 四族.Length; i++)
			{
				float x = (float)(i % 2) * 336f;
				float y = 34f + (float)(i / 2) * 172f;
				板块卡(x, y, 四族[i][1], 四族[i][2], 四族[i][3], 数族(四族[i][0]), 数人(四族[i][0]), i, 328f, 156f);
			}
			int 他 = 数族("其他");
			if (他 > 0)
			{
				板块卡(0f, 380f, "其他族", "他", "四家之外的族系", 他, 数人("其他"), 4, 664f, 104f);
			}
			float 注y = ((他 > 0) ? 496f : 396f);
			Text 注 = 字((Transform)(object)内容, "注", 12, 三文, (TextAnchor)3, 0f, 注y, 664f, 44f);
			检测.快照 读 = 检测.取(false);
			注.text = 读.一句 + ((读.可立 > 0) ? " ｜ 点「立族」把他们组出来" : "");
			return 注y + 54f;
		}

		private static void 板块卡(float x, float y, string 名, string 单字, string 说, int 族数, int 人数, int 色号, float 宽, float 高)
		{
			Color val;
			switch (色号)
			{
			default:
				val = new Color(0.663f, 0.588f, 0.945f, 1f);
				break;
			case 3:
				val = 金;
				break;
			case 2:
				val = 青;
				break;
			case 1:
				val = new Color(0.914f, 0.478f, 0.373f, 1f);
				break;
			case 0:
				val = 主蓝;
				break;
			}
			Color 主色 = (Color)val;
			string 键 = ((色号 >= 4) ? "其他" : 四族[色号][0]);
			Image 卡 = 卡体((Transform)(object)内容, x, y, 宽, 高, 26, (UnityAction)delegate
			{
				进板块(键);
			});
			RectTransform 圆 = 框(((Component)卡).transform, "圆", 20f, 22f, 60f, 60f);
			Image 圆图 = 贴(圆, 30, new Color(主色.r, 主色.g, 主色.b, 0.18f), false);
			((Graphic)圆图).raycastTarget = false;
			Text 字文 = 字((Transform)(object)圆, "字", 24, 主色, (TextAnchor)4, 0f, 0f, 60f, 60f);
			字文.text = 单字;
			Text 名文 = 字(((Component)卡).transform, "名", 22, 正文, (TextAnchor)3, 96f, 26f, 190f, 32f);
			名文.text = 名;
			Text 数文 = 字(((Component)卡).transform, "数", 13, 次文, (TextAnchor)3, 96f, 62f, 190f, 22f);
			数文.text = ((族数 == 0) ? "暂无氏族" : (族数 + " 族 ｜ " + 人数 + " 人"));
			Text 说文 = 字(((Component)卡).transform, "说明", 11, 三文, (TextAnchor)3, 96f, 88f, 190f, 18f);
			说文.text = 说;
			Text 箭 = 字(((Component)卡).transform, "箭", 20, 三文, (TextAnchor)4, 宽 - 42f, 高 / 2f - 12f, 26f, 26f);
			箭.text = "›";
		}

		private static void 进板块(string 键)
		{
			读数.采集();
			选中种 = 键;
			页 = 0;
			层 = 1;
			最后动作 = "进入 " + 种名(键);
			重绘();
		}

	private static float 画列表()
	{
		List<族行> 全 = 该种();
		List<族行> 册 = 排族(全);
		Text 头 = 字((Transform)(object)内容, "头", 13, 次文, (TextAnchor)3, 0f, 0f, 664f, 22f);
		头.text = "共 " + 全.Count + " 族" + (只看大宗 ? "" : "") + " ｜ " + 排法名() + " ｜ 场上可立 " + 检测.取(false).可立 + " 人";
		排序钮((Transform)(object)内容);
		List<族行> 显 = new List<族行>();
		for (int q = 0; q < 册.Count; q++)
		{
			if (!只看大宗 || 册[q].人数 >= 60)
			{
				显.Add(册[q]);
			}
		}
		int 筛 = 显.Count;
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
				钮(((Component)空).transform, "看全部", "看全部氏族", 236f, 194f, 192f, 48f, 条底, 钮切大宗, 正文);
			}
			else
			{
				钮(((Component)空).transform, "立族", "立\u3000族", 236f, 194f, 192f, 48f, 主蓝, _003C_003EO._003C6_003E__点立族 ?? 抽点立族(), 正文);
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
		for (int i = 0; i < 4; i++)
		{
			float y = 66f + (float)i * 120f;
			int 找 = 起 + i;
			if (找 >= 筛)
			{
				break;
			}
			族行 行 = 显[找];
			float 全序 = 找 + 1f;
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
		private static UnityAction 造进族(族行 行)
		{
			long id = ((行.族 == null) ? 0 : ((NanoObject)行.族).id);
			string 名 = 行.名;
			return (UnityAction)delegate
			{
				进族(id, 名);
			};
		}

		private static void 进族(long id, string 名)
		{
			选中族ID = id;
			读数.选中ID = id;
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

		private static float 画详情(族行 行)
		{
			if (行 == null)
			{
				Image 空 = 卡体((Transform)(object)内容, 0f, 40f, 664f, 180f, 28, null);
				Text 题 = 字(((Component)空).transform, "题", 19, 正文, (TextAnchor)4, 0f, 70f, 664f, 30f);
				题.text = "这一族已经不在场上了";
				return 220f;
			}
			Text 号 = 字((Transform)(object)内容, "号", 12, 金, (TextAnchor)3, 0f, 0f, 664f, 22f);
			号.text = "第 " + Mathf.Max(1, 行.已用辈) + " 代当家";
			统计(0f, 28f, "在册", 行.人数.ToString(), 主蓝);
			统计(166f, 28f, "族长", 行.族长, 金);
			统计(332f, 28f, "最高代", "第 " + Mathf.Max(1, 行.最高代) + " 代", 青);
			统计(498f, 28f, "字辈已用", 行.已用辈 + " / 18", 次文);
			Text 辈标 = 字((Transform)(object)内容, "辈标", 12, 三文, (TextAnchor)3, 0f, 104f, 664f, 22f);
			辈标.text = "字\u3000辈 ｜ 第 " + Mathf.Max(1, 行.已用辈) + " 字为今辈 ｜ 已用 " + 行.已用辈 + " / 18";
			string 诗 = ((行.字辈 == null) ? "" : 行.字辈);
			int 今 = Mathf.Max(1, 行.已用辈);
			for (int i = 0; i < 18; i++)
			{
				RectTransform 块 = 框((Transform)(object)内容, "辈" + i, (float)i * 36f, 128f, 34f, 34f);
				Image 块图 = 贴(块, 10, (i + 1 == 今) ? 主蓝 : 条底, false);
				((Graphic)块图).raycastTarget = false;
				Text 块文 = 字((Transform)(object)块, "字", 16, (i + 1 == 今) ? 正文 : ((i + 1 < 今) ? 金 : 三文), (TextAnchor)4, 0f, 0f, 34f, 34f);
				块文.text = ((i < 诗.Length) ? 诗.Substring(i, 1) : "·");
			}
			Text 世标 = 字((Transform)(object)内容, "世标", 12, 三文, (TextAnchor)3, 0f, 176f, 664f, 22f);
			世标.text = "祖宗十八代 ｜ " + 行.格数 + " 格（" + ((行.格数 == 18) ? "上九代 → 子（不含己）" : "上九代 → 己 → 下九代") + "）";
			for (int 代 = 1; 代 <= 行.格数; 代++)
			{
				int 位 = 代 - 1;
				格(代, (float)(位 % 4) * 166f, 200f + (float)(位 / 4) * 66f, 行);
			}
			float 钮y = 552f;
			RectTransform 父 = 内容;
			Color 色 = 主蓝;
			object obj = _003C_003EO._003C9_003E__点续辈;
			if (obj == null)
			{
				UnityAction val = 点续辈;
				_003C_003EO._003C9_003E__点续辈 = val;
				obj = (object)val;
			}
			钮((Transform)(object)父, "续辈", "续辈起名", 0f, 钮y, 208f, 48f, 色, (UnityAction)obj, 正文);
			RectTransform 父2 = 内容;
			Color 色2 = 条底;
			object obj2 = _003C_003EO._003C6_003E__点立族;
			if (obj2 == null)
			{
				UnityAction val2 = 点立族;
				_003C_003EO._003C6_003E__点立族 = val2;
				obj2 = (object)val2;
			}
			钮((Transform)(object)父2, "立族", "再立一族", 222f, 钮y, 208f, 48f, 色2, (UnityAction)obj2, 正文);
			RectTransform 父3 = 内容;
			Color 色3 = 条底;
			object obj3 = _003C_003EO._003C10_003E__点还原;
			if (obj3 == null)
			{
				UnityAction val3 = 点还原;
				_003C_003EO._003C10_003E__点还原 = val3;
				obj3 = (object)val3;
			}
			钮((Transform)(object)父3, "还原", "还原原名", 444f, 钮y, 208f, 48f, 色3, (UnityAction)obj3, 次文);
			RectTransform 父4 = 内容;
		钮((Transform)(object)内容, "导出", "导出这一族", 0f, 钮y + 56f, 208f, 44f, 条底, 钮导族, 正文);
		钮((Transform)(object)内容, "导全", "导出全族谱", 222f, 钮y + 56f, 208f, 44f, 条底, _003C_003EO._003C12_003E__点导出全 ?? 抽点导出全(), 正文);
		钮((Transform)(object)内容, "复谱", "复制族谱", 444f, 钮y + 56f, 208f, 44f, 条底, 钮复制谱, 次文);
		钮((Transform)(object)内容, "导CSV", "导出 CSV（Excel）", 0f, 钮y + 108f, 320f, 40f, 条底, 钮导CSV, 次文);
		钮((Transform)(object)内容, "导MD", "导出 Markdown", 340f, 钮y + 108f, 312f, 40f, 条底, 钮导MD, 次文);
		Text 脚 = 字((Transform)(object)内容, "脚", 11, 三文, (TextAnchor)3, 0f, 钮y + 160f, 664f, 48f);
		脚.text = "代数：有父链就算真血缘；没父链的按族祖年龄、代距 " + Settings.代距 + " 年估算。名字按族内代数取字辈，新出生的一代自动接在上一代下面。" + ((最后动作.Length > 0) ? ("\n最近：" + 最后动作) : "");
		return 钮y + 214f;
	}


		private static void 格(int 代, float x, float y, 族行 行)
		{
			int 人 = 行.某代人数(代);
			string 表 = ((代 - 1 < 行.各代代表.Count) ? 行.各代代表[代 - 1] : "");
			RectTransform 格矩 = 框((Transform)(object)内容, "格" + 代, x, y, 158f, 58f);
			Image 格图 = 贴(格矩, 14, (人 > 0) ? 卡底 : 条底, false);
			((Graphic)格图).raycastTarget = false;
			Color 称色 = ((代 == 10) ? 金 : ((人 > 0) ? 正文 : 三文));
			Text 称 = 字((Transform)(object)格矩, "称", 12, 称色, (TextAnchor)3, 12f, 6f, 130f, 18f);
			称.text = 世代.称谓(代, 行.格数) + " ｜ " + 人 + " 人";
			Text 代文 = 字((Transform)(object)格矩, "代", 10, 三文, (TextAnchor)5, 12f, 6f, 130f, 18f);
			代文.text = "第" + 代 + "格";
			Text 表文 = 字((Transform)(object)格矩, "代表", 13, (人 > 0) ? 次文 : 三文, (TextAnchor)3, 12f, 28f, 130f, 22f);
			string 名带境 = 表;
			表文.text = ((名带境.Length == 0) ? "—" : ((名带境.Length > 9) ? (名带境.Substring(0, 8) + "…") : 名带境));
		}

		private static void 统计(float x, float y, string 标, string 值, Color 色)
		{
			RectTransform 块 = 框((Transform)(object)内容, "统" + 标, x, y, 158f, 68f);
			Image 块图 = 贴(块, 16, 条底, false);
			((Graphic)块图).raycastTarget = false;
			Text 值文 = 字((Transform)(object)块, "值", 20, 色, (TextAnchor)3, 14f, 10f, 130f, 30f);
			值文.text = 值;
			Text 标文 = 字((Transform)(object)块, "标", 11, 三文, (TextAnchor)3, 14f, 42f, 130f, 18f);
			标文.text = 标;
		}

		private static void 进立族页()
		{
			立族来层 = 层;
			层 = 5;
			候选起 = 0;
			名手改 = false;
			姓手改 = false;
			姓存 = "";
			输名中 = false;
			族主人 = null;
			立族风格 = Settings.族名风格;
			try
			{
				List<Actor> 候 = 动作.候选人(0, 4);
				if (候.Count > 0)
				{
					族主人 = 候[0];
				}
				刷立族默认();
			}
			catch (Exception e)
			{
				最后动作 = "立族页默认值没算出来：" + e.GetType().Name + " " + e.Message;
				ModEntry.说("界面立族页：" + 最后动作);
			}
			重绘();
		}

		private static void 刷立族默认()
		{
			string 望 = "";
			string 姓 = "李";
			bool 有品 = false;
			姓位 = 0;
			if (族主人 != null)
			{
				姓 = ((姓手改 && 姓存.Length > 0) ? 姓存 : 命名.取立族姓(族主人));
				for (int i = 0; i < 命名.姓数(); i++)
				{
					string 望试2;
					if (命名.姓取(i, out 望试2) == 姓)
					{
						姓位 = i;
						望 = 望试2;
						有品 = true;
						break;
					}
				}
				立族地名 = 命名.取聚落名(族主人);
			}
			else if (姓手改 && 姓存.Length > 0)
			{
				姓 = 姓存;
				string 望试;
				命名.姓取(姓位, out 望试);
				望 = 望试;
			}
			if (!有品 && 族主人 != null)
			{
				望 = "";
			}
			if (!名手改)
			{
				立族名 = 拼族名(姓, 望, 立族地名, 立族风格);
			}
			if (立族首 == null || 立族首.Length != 18)
			{
				立族首 = 字辈.取((族主人 == null) ? 7 : ((NanoObject)族主人).id);
			}
		}

		private static string 当前姓()
		{
			if (姓手改 && 姓存.Length > 0)
			{
				return 姓存;
			}
			if (族主人 != null)
			{
				return 命名.取立族姓(族主人);
			}
			string 望;
			return 命名.姓取(姓位, out 望);
		}

		private static string 拼族名(string 姓, string 望, string 聚落, int 风格)
		{
			if (风格 == 1 && 聚落.Length > 0)
			{
				return 聚落 + 姓 + "氏";
			}
			if (风格 == 2 && 望.Length > 0)
			{
				return 望 + 姓 + "氏";
			}
			return 姓 + "氏";
		}

		private static void 选族主(Actor a)
		{
			if (a != null)
			{
				族主人 = a;
				名手改 = false;
				姓手改 = false;
				姓存 = "";
				输名中 = false;
				刷立族默认();
				重绘();
			}
		}

		private static void 换批()
		{
			候选起 += 4;
			List<Actor> 候 = 动作.候选人(候选起, 4);
			if (候.Count == 0)
			{
				候选起 = 0;
				候 = 动作.候选人(0, 4);
			}
			if (候.Count > 0)
			{
				族主人 = 候[0];
			}
			名手改 = false;
			姓手改 = false;
			姓存 = "";
			输名中 = false;
			刷立族默认();
			重绘();
		}

		private static void 换姓()
		{
			姓位 = (姓位 + 1) % Mathf.Max(1, 命名.姓数());
			string 望;
			姓存 = 命名.姓取(姓位, out 望);
			姓手改 = true;
			名手改 = false;
			刷立族默认();
			重绘();
		}

		private static void 设风格(int 风)
		{
			立族风格 = 风;
			名手改 = false;
			刷立族默认();
			重绘();
		}

		private static void 换首()
		{
			首序++;
			立族首 = 字辈.取((long)首序 * 31L + ((族主人 == null) ? 3 : ((NanoObject)族主人).id));
			重绘();
		}

		private static void 复原名()
		{
			名手改 = false;
			输名中 = false;
			刷立族默认();
			重绘();
		}

		private static void 点名框()
		{
			输名中 = true;
			if ((object)(object)名字文 != (object)null)
			{
				名字文.text = ((立族名.Length > 0) ? 立族名 : "输字…") + "｜";
			}
		}

		private static void 点格数(int 格)
		{
			立族格 = 格;
			重绘();
		}

		private static void 点确认立族()
		{
			if (族主人 == null)
			{
				最后动作 = "立族失败：先在候选里点一个人当族长";
				重绘();
				return;
			}
			string 姓 = 当前姓();
			最后动作 = 动作.立族(族主人, 立族名, 姓, 立族地名, 立族首, 立族格);
			最近 = 最后动作;
			检测.作废();
			long 号 = 动作.最近族ID;
			if (号 > 0)
			{
				选中族ID = 号;
				读数.选中ID = 号;
				读数.采集();
				读数.采族谱();
				族行 行 = 当前行();
				if (行 != null && 行.族 != null)
				{
					object obj;
					switch (命名.取族档(行.族).类)
					{
					default:
						obj = "其他";
						break;
					case "人类":
						obj = "人类";
						break;
					case "矮人":
						obj = "矮人";
						break;
					case "兽人":
						obj = "兽人";
						break;
					case "精灵":
						obj = "精灵";
						break;
					}
					选中种 = (string)obj;
				}
				层 = 2;
				输名中 = false;
				重绘();
			}
			else
			{
				重绘();
			}
			ModEntry.说("界面立族：" + 最后动作);
		}

		private static void 点批量立族()
		{
			最后动作 = 动作.立族();
			检测.作废();
			最近 = 最后动作;
			重绘();
			ModEntry.说("界面批量立族：" + 最后动作);
		}

		private static float 画立族()
		{
			string 望;
			string 姓 = 命名.姓取(姓位, out 望);
			Text 引 = 字((Transform)(object)内容, "引", 12, 三文, (TextAnchor)3, 0f, 0f, 664f, 20f);
			引.text = "① 点族长 ② 定族名与姓 ③ 定字辈 ④ 定格数 ⑤ 确认立族";
			List<Actor> 候 = 动作.候选人(候选起, 4);
			if (候.Count == 0 && 候选起 > 0)
			{
				候选起 = 0;
				候 = 动作.候选人(0, 4);
			}
			Text 候标 = 字((Transform)(object)内容, "候标", 12, 次文, (TextAnchor)3, 0f, 26f, 552f, 20f);
			候标.text = "① 族长候选 ｜ 无族的文明成年" + ((族主人 == null) ? " ｜ 还没人选" : (" ｜ 已选 " + 动作.名(族主人)));
			RectTransform 父 = 内容;
			Color 色 = 条底;
			object obj = _003C_003EO._003C13_003E__换批;
			if (obj == null)
			{
				UnityAction val = 换批;
				_003C_003EO._003C13_003E__换批 = val;
				obj = (object)val;
			}
			钮((Transform)(object)父, "换批", "换一批", 560f, 22f, 100f, 28f, 色, (UnityAction)obj, 次文);
			for (int i = 0; i < 4; i++)
			{
				float y = 50f + (float)i * 54f;
				if (i >= 候.Count)
				{
					Image 空 = 卡体((Transform)(object)内容, 0f, y, 664f, 48f, 20, null);
					Text 空文 = 字(((Component)空).transform, "文", 12, 三文, (TextAnchor)3, 18f, 0f, 628f, 48f);
					空文.text = ((i == 0) ? "场上暂时没有可立族的人" : "—");
					continue;
				}
				Actor a = 候[i];
				bool 是 = a == 族主人;
				Image 卡 = 卡体((Transform)(object)内容, 0f, y, 664f, 48f, 20, 造选人(a));
				Text 名文 = 字(((Component)卡).transform, "名", 15, 是 ? 金 : 正文, (TextAnchor)3, 18f, 8f, 240f, 30f);
				名文.text = 动作.名(a) + (是 ? " ｜ 已选" : "");
				Text 副文 = 字(((Component)卡).transform, "副", 11, 三文, (TextAnchor)3, 268f, 14f, 344f, 20f);
				副文.text = Mathf.RoundToInt((float)a.age) + " 岁 ｜ " + 年龄带地(a);
			}
			Text 名标 = 字((Transform)(object)内容, "名标", 12, 次文, (TextAnchor)3, 0f, 232f, 664f, 20f);
			名标.text = "② 族名 ｜ 默认「姓＋氏」；要「镇/村＋姓」就切成聚落式，也可以键盘直接改";
			Text 姓标 = 字((Transform)(object)内容, "姓标", 11, 三文, (TextAnchor)3, 0f, 256f, 260f, 20f);
			姓标.text = "姓：" + 姓 + ((族主人 != null && !姓手改 && 命名.名首字(族主人) == 姓) ? "（取自族长名首字）" : "") + ((望.Length > 0) ? (" ｜ 郡望 " + 望) : "");
			Text 地标 = 字((Transform)(object)内容, "地标", 11, (立族地名.Length > 0) ? 青 : 三文, (TextAnchor)3, 268f, 256f, 284f, 20f);
			地标.text = ((立族地名.Length > 0) ? ("聚落：" + 立族地名) : "聚落：未取到（族长不在城里）");
			RectTransform 父2 = 内容;
			Color 色2 = 条底;
			object obj2 = _003C_003EO._003C14_003E__换姓;
			if (obj2 == null)
			{
				UnityAction val2 = 换姓;
				_003C_003EO._003C14_003E__换姓 = val2;
				obj2 = (object)val2;
			}
			钮((Transform)(object)父2, "换姓", "换姓 ›", 560f, 254f, 100f, 28f, 色2, (UnityAction)obj2, 正文);
			RectTransform 父3 = 内容;
			string 文 = 拼族名(姓, 望, 立族地名, 0);
			Color 色3 = ((立族风格 == 0) ? 主蓝 : 条底);
			object obj3 = _003C_003EO._003C15_003E__风格0;
			if (obj3 == null)
			{
				UnityAction val3 = 风格0;
				_003C_003EO._003C15_003E__风格0 = val3;
				obj3 = (object)val3;
			}
			钮((Transform)(object)父3, "风0", 文, 0f, 292f, 150f, 30f, 色3, (UnityAction)obj3, (立族风格 == 0) ? 正文 : 次文);
			RectTransform 父4 = 内容;
			string 文2 = ((立族地名.Length > 0) ? 拼族名(姓, 望, 立族地名, 1) : "聚落式（无聚落）");
			Color 色4 = ((立族风格 == 1 && 立族地名.Length > 0) ? 主蓝 : 条底);
			object obj4 = _003C_003EO._003C16_003E__风格1;
			if (obj4 == null)
			{
				UnityAction val4 = 风格1;
				_003C_003EO._003C16_003E__风格1 = val4;
				obj4 = (object)val4;
			}
			钮((Transform)(object)父4, "风1", 文2, 162f, 292f, 196f, 30f, 色4, (UnityAction)obj4, (立族风格 == 1 && 立族地名.Length > 0) ? 正文 : 三文);
			RectTransform 父5 = 内容;
			string 文3 = 拼族名(姓, 望, 立族地名, 2);
			Color 色5 = ((立族风格 == 2) ? 主蓝 : 条底);
			object obj5 = _003C_003EO._003C17_003E__风格2;
			if (obj5 == null)
			{
				UnityAction val5 = 风格2;
				_003C_003EO._003C17_003E__风格2 = val5;
				obj5 = (object)val5;
			}
			钮((Transform)(object)父5, "风2", 文3, 370f, 292f, 196f, 30f, 色5, (UnityAction)obj5, (立族风格 == 2) ? 正文 : 次文);
			RectTransform 父6 = 内容;
			object obj6 = _003C_003EO._003C18_003E__点名框;
			if (obj6 == null)
			{
				UnityAction val6 = 点名框;
				_003C_003EO._003C18_003E__点名框 = val6;
				obj6 = (object)val6;
			}
			Image 名卡 = 卡体((Transform)(object)父6, 0f, 330f, 524f, 58f, 20, (UnityAction)obj6);
			Text 框标 = 字(((Component)名卡).transform, "标", 10, 三文, (TextAnchor)3, 18f, 6f, 混宽(488f), 16f);
			框标.text = "族名（键盘可改；中文要靠输入法，打不进来就用上面三个候选）";
			名字文 = 字(((Component)名卡).transform, "名", 19, (立族名.Length > 0) ? 正文 : 三文, (TextAnchor)3, 18f, 24f, 混宽(488f), 30f);
			名字文.text = ((立族名.Length > 0) ? 立族名 : "输字…") + (输名中 ? "｜" : "");
			RectTransform 父7 = 内容;
			Color 色6 = 条底;
			object obj7 = _003C_003EO._003C19_003E__复原名;
			if (obj7 == null)
			{
				UnityAction val7 = 复原名;
				_003C_003EO._003C19_003E__复原名 = val7;
				obj7 = (object)val7;
			}
			钮((Transform)(object)父7, "复原", "按姓氏复原", 532f, 338f, 128f, 40f, 色6, (UnityAction)obj7, 次文);
			Text 辈标 = 字((Transform)(object)内容, "辈标", 12, 次文, (TextAnchor)3, 0f, 398f, 552f, 20f);
			辈标.text = "③ 字辈 ｜ 18 字，按族内世代取字" + ((首序 > 0) ? (" ｜ 已换 " + 首序 + " 首") : "");
			RectTransform 父8 = 内容;
			Color 色7 = 条底;
			object obj8 = _003C_003EO._003C20_003E__换首;
			if (obj8 == null)
			{
				UnityAction val8 = 换首;
				_003C_003EO._003C20_003E__换首 = val8;
				obj8 = (object)val8;
			}
			钮((Transform)(object)父8, "换首", "换一首", 560f, 394f, 100f, 28f, 色7, (UnityAction)obj8, 次文);
			Text 诗 = 字((Transform)(object)内容, "诗", 16, 金, (TextAnchor)3, 0f, 420f, 664f, 28f);
			诗.text = 字辈.排版(立族首);
			Text 格标 = 字((Transform)(object)内容, "格标", 12, 次文, (TextAnchor)3, 0f, 458f, 424f, 20f);
			格标.text = "④ 族谱格数 ｜ 19 格含「己」，18 格去掉「己」";
			RectTransform 父9 = 内容;
			Color 色8 = ((立族格 == 18) ? 主蓝 : 条底);
			object obj9 = _003C_003EO._003C21_003E__格18;
			if (obj9 == null)
			{
				UnityAction val9 = 格18;
				_003C_003EO._003C21_003E__格18 = val9;
				obj9 = (object)val9;
			}
			钮((Transform)(object)父9, "格18", "18 格", 280f, 452f, 92f, 32f, 色8, (UnityAction)obj9, (立族格 == 18) ? 正文 : 次文);
			RectTransform 父10 = 内容;
			Color 色9 = ((立族格 == 19) ? 主蓝 : 条底);
			object obj10 = _003C_003EO._003C22_003E__格19;
			if (obj10 == null)
			{
				UnityAction val10 = 格19;
				_003C_003EO._003C22_003E__格19 = val10;
				obj10 = (object)val10;
			}
			钮((Transform)(object)父10, "格19", "19 格", 382f, 452f, 92f, 32f, 色9, (UnityAction)obj10, (立族格 == 19) ? 正文 : 次文);
			string 口径 = ((立族风格 == 1) ? "聚落＋姓＋氏" : ((立族风格 == 2) ? "郡望＋姓＋氏" : "姓＋氏"));
			Text 摘 = 字((Transform)(object)内容, "摘", 12, 三文, (TextAnchor)3, 0f, 500f, 664f, 22f);
			摘.text = ((族主人 == null) ? "还没选族长：先在上面点一个人" : ("将立：「" + 立族名 + "」 ｜ 口径 " + 口径 + " ｜ 族长 " + 动作.名(族主人) + " ｜ 姓 " + 姓 + " ｜ 聚落 " + ((立族地名.Length > 0) ? 立族地名 : "未定") + " ｜ " + 立族格 + " 格"));
			RectTransform 父11 = 内容;
			string 文4 = "确认立族" + ((族主人 == null) ? "（先选族长）" : "");
			Color 色10 = ((族主人 == null) ? 条底 : 主蓝);
			object obj11 = _003C_003EO._003C23_003E__点确认立族;
			if (obj11 == null)
			{
				UnityAction val11 = 点确认立族;
				_003C_003EO._003C23_003E__点确认立族 = val11;
				obj11 = (object)val11;
			}
			钮((Transform)(object)父11, "确认", 文4, 0f, 530f, 250f, 48f, 色10, (UnityAction)obj11, (族主人 == null) ? 三文 : 正文);
			RectTransform 父12 = 内容;
			Color 色11 = 条底;
			object obj12 = _003C_003EO._003C0_003E__退一层;
			if (obj12 == null)
			{
				UnityAction val12 = 退一层;
				_003C_003EO._003C0_003E__退一层 = val12;
				obj12 = (object)val12;
			}
			钮((Transform)(object)父12, "取消", "取消", 262f, 530f, 132f, 48f, 色11, (UnityAction)obj12, 次文);
			RectTransform 父13 = 内容;
			Color 色12 = 条底;
			object obj13 = _003C_003EO._003C24_003E__点批量立族;
			if (obj13 == null)
			{
				UnityAction val13 = 点批量立族;
				_003C_003EO._003C24_003E__点批量立族 = val13;
				obj13 = (object)val13;
			}
			钮((Transform)(object)父13, "批量", "批量立族（旧）", 406f, 530f, 258f, 48f, 色12, (UnityAction)obj13, 次文);
			Text 脚 = 字((Transform)(object)内容, "脚", 11, 三文, (TextAnchor)3, 0f, 588f, 664f, 44f);
			脚.text = "立族只动这一人：newClan 之后立刻把族名、姓、聚落、字辈、格数写进族档，并清空旧名册，让族里人按新姓重新取名。批量立族是旧的随机路子，留着兜底。\n" + ((最后动作.Length > 0) ? ("最近：" + 最后动作) : "");
			return 632f;
		}

		private static UnityAction 造选人(Actor a)
		{
			return (UnityAction)delegate
			{
				选族主(a);
			};
		}

		private static string 年龄带地(Actor a)
		{
			string 地 = 命名.取聚落名(a);
			string 国 = "";
			try
			{
				国 = ((((BaseSimObject)a).kingdom == null) ? "" : ((NanoObject)((BaseSimObject)a).kingdom).name);
			}
			catch (Exception)
			{
			}
			return ((国.Length > 0) ? (国 + " · ") : "") + ((地.Length > 0) ? 地 : "无聚落");
		}

		private static float 混宽(float 宽)
		{
			return Mathf.Max(80f, 宽);
		}

		private static void 风格0()
		{
			设风格(0);
		}

		private static void 风格1()
		{
			设风格(1);
		}

		private static void 风格2()
		{
			设风格(2);
		}

		private static void 格18()
		{
			点格数(18);
		}

		private static void 格19()
		{
			点格数(19);
		}

		private static void 点立族()
		{
			try
			{
				进立族页();
				ModEntry.说("界面立族：进入立族页");
			}
			catch (Exception e)
			{
				最后动作 = "立族页没开成：" + e.GetType().Name + " " + e.Message;
				ModEntry.说("界面立族：" + 最后动作);
				重绘();
			}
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
		族行 行 = 当前行();
		if (行 == null)
		{
			最后动作 = "还没有可复制的氏族";
			ModEntry.说("复制族谱：" + 最后动作);
			重绘();
			return;
		}
		try
		{
			string 文 = 导出.文(行);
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
		榜钮((Transform)(object)内容, "族\u3000榜", 0, 0f);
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
		return (排行种 == 1) ? "大宗榜" : ((排行种 == 2) ? "字辈榜" : "族　榜");
	}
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
		private static void 排行榜行(族行 行, int 位, float y)
		{
			Image 条 = 卡体((Transform)(object)内容, 0f, y, 664f, 52f, 20, 造进族(行));
			Text 序 = 字(((Component)条).transform, "序", 14, (位 <= 3) ? 金 : 三文, (TextAnchor)3, 16f, 4f, 34f, 24f);
			序.text = 位.ToString("00");
			Text 名 = 字(((Component)条).transform, "名", 17, 正文, (TextAnchor)3, 56f, 4f, 300f, 24f);
			名.text = 行.名;
			Text 副 = 字(((Component)条).transform, "副", 11, 次文, (TextAnchor)3, 56f, 28f, 320f, 18f);
			副.text = 行.人数 + " 人 ｜ 第 " + Mathf.Max(1, 行.最高代) + " 代";
			Text 右 = 字(((Component)条).transform, "右", 15, (行.人数 >= 60) ? 金 : 次文, (TextAnchor)5, 544f, 14f, 96f, 24f);
			右.text = ((排行种 == 2) ? ("第" + Mathf.Max(1, 行.最高代) + "代") : 行.人数.ToString());
		}

		private static void 进设置()
		{
			层 = 3;
			最后动作 = "打开设置";
			重绘();
		}

		private static float 画设置()
		{
			bool 接管名牌 = Settings.接管名牌;
			object obj = _003C_003EO._003C25_003E__反接管;
			if (obj == null)
			{
				UnityAction val = 反接管;
				_003C_003EO._003C25_003E__反接管 = val;
				obj = (object)val;
			}
			开关行(0f, "接管场上所有名字", "王国、城市、家族、文明、语言、宗教、联盟、亚种一次改完", 接管名牌, (UnityAction)obj);
			bool 实时补名 = Settings.实时补名;
			object obj2 = _003C_003EO._003C26_003E__反实时;
			if (obj2 == null)
			{
				UnityAction val2 = 反实时;
				_003C_003EO._003C26_003E__反实时 = val2;
				obj2 = (object)val2;
			}
			开关行(68f, "实时补名", "新生的人、新立的族在 0.3 秒内换成中文名", 实时补名, (UnityAction)obj2);
			bool 字辈循环 = Settings.字辈循环;
			object obj3 = _003C_003EO._003C27_003E__反循环;
			if (obj3 == null)
			{
				UnityAction val3 = 反循环;
				_003C_003EO._003C27_003E__反循环 = val3;
				obj3 = (object)val3;
			}
			开关行(136f, "字辈循环", "十八字用完之后从头再转，族再大也不会没字可用", 字辈循环, (UnityAction)obj3);
			bool 女子用辈 = Settings.女子用辈;
			object obj4 = _003C_003EO._003C28_003E__反女子;
			if (obj4 == null)
			{
				UnityAction val4 = 反女子;
				_003C_003EO._003C28_003E__反女子 = val4;
				obj4 = (object)val4;
			}
			开关行(204f, "女子也取字辈", "关掉后女性只取单字名，不占辈字", 女子用辈, (UnityAction)obj4);
			bool 非人族中式 = Settings.非人族中式;
			object obj5 = _003C_003EO._003C29_003E__反他族;
			if (obj5 == null)
			{
				UnityAction val5 = 反他族;
				_003C_003EO._003C29_003E__反他族 = val5;
				obj5 = (object)val5;
			}
			开关行(340f, "他族也走中式", "精灵、兽人、矮人也用「姓＋氏」的句式", 非人族中式, (UnityAction)obj5);
			bool 热键开窗 = Settings.热键开窗;
			object obj6 = _003C_003EO._003C30_003E__反热键;
			if (obj6 == null)
			{
				UnityAction val6 = 反热键;
				_003C_003EO._003C30_003E__反热键 = val6;
				obj6 = (object)val6;
			}
			开关行(408f, "F8 热键", "关掉后只能用页签钮（点氏族页签再点入口）进出面板", 热键开窗, (UnityAction)obj6);
			检测.快照 读 = 检测.取(false);
			Image 快 = 卡体((Transform)(object)内容, 0f, 476f, 664f, 60f, 22, null);
			Text 快名 = 字(((Component)快).transform, "名", 15, 正文, (TextAnchor)3, 20f, 8f, 320f, 24f);
			快名.text = "检测快照";
			Text 快说 = 字(((Component)快).transform, "说", 11, 三文, (TextAnchor)3, 20f, 34f, 380f, 18f);
			快说.text = (读.有效 ? ("已扫 " + Mathf.Max(0f, Time.unscaledTime - 读.时刻).ToString("0.0") + " 秒") : "还没扫") + " ｜ " + 读.一句;
			Transform transform = ((Component)快).transform;
			Color 色 = 条底;
			object obj7 = _003C_003EO._003C31_003E__点重扫;
			if (obj7 == null)
			{
				UnityAction val7 = 点重扫;
				_003C_003EO._003C31_003E__点重扫 = val7;
				obj7 = (object)val7;
			}
			钮(transform, "重扫", "立即重扫", 528f, 14f, 116f, 32f, 色, (UnityAction)obj7, 正文);
			Image 距 = 卡体((Transform)(object)内容, 0f, 544f, 664f, 60f, 22, null);
			Text 距名 = 字(((Component)距).transform, "名", 15, 正文, (TextAnchor)3, 20f, 8f, 300f, 24f);
			距名.text = "代距（估算无父链时一代多少年）";
			Text 距值 = 字(((Component)距).transform, "值", 18, 主蓝, (TextAnchor)4, 474f, 8f, 80f, 40f);
			距值.text = Settings.代距 + " 年";
			Transform transform2 = ((Component)距).transform;
			Color 色2 = 条底;
			object obj8 = _003C_003EO._003C32_003E__减代距;
			if (obj8 == null)
			{
				UnityAction val8 = 减代距;
				_003C_003EO._003C32_003E__减代距 = val8;
				obj8 = (object)val8;
			}
			钮(transform2, "减", "－", 556f, 12f, 36f, 36f, 色2, (UnityAction)obj8, 正文);
			Transform transform3 = ((Component)距).transform;
			Color 色3 = 主蓝;
			object obj9 = _003C_003EO._003C33_003E__加代距;
			if (obj9 == null)
			{
				UnityAction val9 = 加代距;
				_003C_003EO._003C33_003E__加代距 = val9;
				obj9 = (object)val9;
			}
			钮(transform3, "加", "＋", 600f, 12f, 36f, 36f, 色3, (UnityAction)obj9, 正文);
			Image 风 = 卡体((Transform)(object)内容, 0f, 612f, 664f, 60f, 22, null);
			Text 风名 = 字(((Component)风).transform, "名", 15, 正文, (TextAnchor)3, 20f, 8f, 320f, 24f);
			风名.text = "族名口径";
			Text 风说 = 字(((Component)风).transform, "说", 11, 三文, (TextAnchor)3, 20f, 34f, 330f, 18f);
			风说.text = "立族页的默认：姓＋氏 / 聚落＋姓＋氏 / 郡望＋姓＋氏";
			Transform transform4 = ((Component)风).transform;
			Color 色4 = ((Settings.族名风格 == 0) ? 主蓝 : 条底);
			object obj10 = _003C_003EO._003C34_003E__反风格0;
			if (obj10 == null)
			{
				UnityAction val10 = 反风格0;
				_003C_003EO._003C34_003E__反风格0 = val10;
				obj10 = (object)val10;
			}
			钮(transform4, "s0", "姓＋氏", 356f, 14f, 92f, 32f, 色4, (UnityAction)obj10, (Settings.族名风格 == 0) ? 正文 : 次文);
			Transform transform5 = ((Component)风).transform;
			Color 色5 = ((Settings.族名风格 == 1) ? 主蓝 : 条底);
			object obj11 = _003C_003EO._003C35_003E__反风格1;
			if (obj11 == null)
			{
				UnityAction val11 = 反风格1;
				_003C_003EO._003C35_003E__反风格1 = val11;
				obj11 = (object)val11;
			}
			钮(transform5, "s1", "聚落＋姓", 456f, 14f, 92f, 32f, 色5, (UnityAction)obj11, (Settings.族名风格 == 1) ? 正文 : 次文);
			Transform transform6 = ((Component)风).transform;
			Color 色6 = ((Settings.族名风格 == 2) ? 主蓝 : 条底);
			object obj12 = _003C_003EO._003C36_003E__反风格2;
			if (obj12 == null)
			{
				UnityAction val12 = 反风格2;
				_003C_003EO._003C36_003E__反风格2 = val12;
				obj12 = (object)val12;
			}
			钮(transform6, "s2", "郡望＋姓", 556f, 14f, 92f, 32f, 色6, (UnityAction)obj12, (Settings.族名风格 == 2) ? 正文 : 次文);
			Text 脚 = 字((Transform)(object)内容, "脚", 11, 三文, (TextAnchor)3, 0f, 680f, 664f, 44f);
			脚.text = "这些开关只改内存里的这一局；要长期生效请改 default_config.json。\n当前：" + Settings.摘要();
			return 732f;
		}

		private static void 点重扫()
		{
			检测.作废();
			读数.采集();
			检测.取(true);
			最后动作 = "检测已重算 ｜ " + 检测.一句话();
			重绘();
		}

		private static void 开关行(float y, string 名, string 说明, bool 值, UnityAction 法)
		{
			Image 行 = 卡体((Transform)(object)内容, 0f, y, 664f, 60f, 22, 法);
			Text 名文 = 字(((Component)行).transform, "名", 15, 正文, (TextAnchor)3, 20f, 8f, 400f, 24f);
			名文.text = 名;
			Text 说 = 字(((Component)行).transform, "说", 11, 三文, (TextAnchor)3, 20f, 34f, 470f, 18f);
			说.text = 说明;
			RectTransform 泡 = 框(((Component)行).transform, "泡", 568f, 16f, 72f, 28f);
			Image 泡图 = 贴(泡, 14, (Color)(值 ? new Color(主蓝.r, 主蓝.g, 主蓝.b, 0.22f) : 条底), false);
			((Graphic)泡图).raycastTarget = false;
			Text 泡文 = 字((Transform)(object)泡, "文", 12, 值 ? 主蓝 : 三文, (TextAnchor)4, 0f, 0f, 72f, 28f);
			泡文.text = (值 ? "已开" : "已关");
		}

		private static void 反风格0()
		{
			Settings.族名风格 = 0;
			重绘();
		}

		private static void 反风格1()
		{
			Settings.族名风格 = 1;
			重绘();
		}

		private static void 反风格2()
		{
			Settings.族名风格 = 2;
			重绘();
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

		private static 族行 当前行()
		{
			for (int i = 0; i < 读数.族表.Count; i++)
			{
				if (读数.族表[i].族 != null && ((NanoObject)读数.族表[i].族).id == 选中族ID)
				{
					return 读数.族表[i];
				}
			}
			return (读数.族表.Count > 0) ? 读数.族表[0] : null;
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

		private static string 种(族行 行)
		{
			if (行 == null || 行.族 == null)
			{
				return "其他";
			}
			string 键 = "";
			try
			{
				键 = ((MetaObjectWithTraits<ClanData, ClanTrait>)(object)行.族).species_id;
			}
			catch (Exception)
			{
				键 = "";
			}
			if (string.IsNullOrEmpty(键))
			{
				try
				{
					Actor 长 = (行.族.hasChief() ? 行.族.getChief() : null);
					if (长 != null && 长.subspecies != null)
					{
						键 = ((MetaObjectWithTraits<SubspeciesData, SubspeciesTrait>)(object)长.subspecies).species_id;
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

		private static RectTransform 框(Transform 父, string 名, float x, float y, float 宽, float 高)
		{
			GameObject 物 = new GameObject(名, new Type[1] { typeof(RectTransform) });
			物.transform.SetParent(父, false);
			RectTransform 矩 = 物.GetComponent<RectTransform>();
			矩.anchorMin = new Vector2(0f, 1f);
			矩.anchorMax = new Vector2(0f, 1f);
			矩.pivot = new Vector2(0f, 1f);
			矩.sizeDelta = new Vector2(宽, 高);
			矩.anchoredPosition = new Vector2(x, 0f - y);
			return 矩;
		}

		private static Image 贴(RectTransform 矩, int 角, Color 色, bool 可点)
		{
			Image 图 = ((Component)矩).gameObject.AddComponent<Image>();
			图.sprite = 圆角.取(角);
			图.type = (Image.Type)1;
			((Graphic)图).color = 色;
			((Graphic)图).raycastTarget = 可点;
			return 图;
		}

		private static Text 字(Transform 父, string 名, int 号, Color 色, TextAnchor 齐, float x, float y, float 宽, float 高)
		{
			RectTransform 矩 = 框(父, "字_" + 名, x, y, 宽, 高);
			Text 文 = ((Component)矩).gameObject.AddComponent<Text>();
			文.font = 中文.字体();
			文.fontSize = 号;
			((Graphic)文).color = 色;
			文.alignment = 齐;
			文.supportRichText = true;
			文.horizontalOverflow = (HorizontalWrapMode)0;
			文.verticalOverflow = (VerticalWrapMode)1;
			((Graphic)文).raycastTarget = false;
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

		private static RectTransform 钮(Transform 父, string 名, string 文, float x, float y, float 宽, float 高, Color 色, UnityAction 法)
		{
			return 钮(父, 名, 文, x, y, 宽, 高, 色, 法, 正文);
		}

		private static RectTransform 钮(Transform 父, string 名, string 文, float x, float y, float 宽, float 高, Color 色, UnityAction 法, Color 字色)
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
			Text 文文 = 字((Transform)(object)矩, "文", 15, 字色, (TextAnchor)4, 0f, 0f, 宽, 高);
			文文.text = 文;
			return 矩;
		}

		private static RectTransform 常钮(Transform 父, string 名, string 文, float x, float y, float 宽, float 高, Color 色, UnityAction 法, Color 字色, int 角)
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
			Text 文文 = 字((Transform)(object)矩, "文", 20, 字色, (TextAnchor)4, 0f, 0f, 宽, 高);
			文文.text = 文;
			return 矩;
		}

		private static void 描(Transform 父, Color 色, float 距)
		{
			Outline 描边 = ((Component)父).gameObject.AddComponent<Outline>();
			((Shadow)描边).effectColor = 色;
			((Shadow)描边).effectDistance = new Vector2(距, 0f - 距);
		}
	}
}
