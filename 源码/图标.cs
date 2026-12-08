using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace 氏族
{
    // 自研贴图：图标由本机画的 PNG，落在 图标\*.png，随模组进游戏，运行时读字节注入。
    // 不走游戏自带图标：那一套是别人画的资源，路径散在 ui/Icons 里；
    // 注入键统一带 shiclan/icon/ 前缀，不和游戏任何路径撞名 —— getSprite 读到非 null 只可能来自我们自己。
    public static class 图标
    {
        public const string 前缀 = "shiclan/icon/";

        public static readonly string[] 全部名 =
        {
            "页签", "钮_立族", "钮_续辈", "钮_下一族", "钮_还原"
        };

        public static int 命中数;
        public static string 最近读数 = "还没注入";

        private static readonly List<string> 缺 = new List<string>();

        // getSprite 找不到时会先 Resources.Load，再把结果（可能是 null）用索引器写进 _cached_sprites，
        // 这个动作本身占住了键；随后 addSprite 的 Dictionary.Add 就抛重复键。
        // 所以注入前先把占位键删掉，注入后再回读一次确认真拿到了图。
        private static readonly System.Reflection.FieldInfo 缓存字段 = typeof(SpriteTextureLoader).GetField(
            "_cached_sprites", System.Reflection.BindingFlags.Static
            | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);

        private static void 移键(string 键)
        {
            try
            {
                if (缓存字段 == null)
                {
                    return;
                }
                Dictionary<string, Sprite> 表 = 缓存字段.GetValue(null) as Dictionary<string, Sprite>;
                if (表 != null)
                {
                    表.Remove(键);
                }
            }
            catch (Exception)
            {
            }
        }

        public static void 注入(string 模组目录)
        {
            if (string.IsNullOrEmpty(模组目录))
            {
                最近读数 = "模组目录为空，读不到 图标\\*.png";
                return;
            }
            string 目录 = Path.Combine(模组目录, "图标");
            命中数 = 0;
            缺.Clear();
            for (int i = 0; i < 全部名.Length; i++)
            {
                string 名 = 全部名[i];
                string 文件 = Path.Combine(目录, 名 + ".png");
                try
                {
                    if (!File.Exists(文件))
                    {
                        缺.Add(名 + "(文件不在)");
                        continue;
                    }
                    byte[] 字节 = File.ReadAllBytes(文件);
                    移键(前缀 + 名);
                    SpriteTextureLoader.addSprite(前缀 + 名, 字节);
                    if (取(名) != null)
                    {
                        // 中文名要能在屏上写出来，靠的是字体不是图；这里只确认贴图真进了缓存。
                        命中数++;
                    }
                    else
                    {
                        缺.Add(名 + "(注入后读不到)");
                    }
                }
                catch (Exception e)
                {
                    缺.Add(名 + "(" + e.GetType().Name + ")");
                }
            }
            最近读数 = "自研图标：" + 命中数 + "/" + 全部名.Length + " 张"
                + (缺.Count > 0 ? " ｜ 没成：" + string.Join("、", 缺.ToArray()) : "，全部回读命中")
                + " ｜ 来源 " + 目录;
        }

        public static Sprite 取(string 名)
        {
            try
            {
                return SpriteTextureLoader.getSprite(前缀 + 名);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
