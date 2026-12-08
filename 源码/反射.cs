using System;
using System.Reflection;

namespace 氏族
{
    // 反射小路：只在「同装别的模组/版本可能改名」的地方用，编译期不碰这些成员。
    // 全部吞异常：读不到就当没有，绝不把界面或主循环带崩。
    public static class 反射
    {
        public static object 取(object 对象, string 名)
        {
            if (对象 == null || string.IsNullOrEmpty(名))
            {
                return null;
            }
            try
            {
                Type 型 = 对象.GetType();
                PropertyInfo 属 = 型.GetProperty(名, BindingFlags.Public | BindingFlags.Instance);
                if (属 != null)
                {
                    return 属.GetValue(对象, null);
                }
                FieldInfo 段 = 型.GetField(名, BindingFlags.Public | BindingFlags.Instance);
                if (段 != null)
                {
                    return 段.GetValue(对象);
                }
                MethodInfo 法 = 型.GetMethod(名, BindingFlags.Public | BindingFlags.Instance, null, Type.EmptyTypes, null);
                if (法 != null)
                {
                    return 法.Invoke(对象, null);
                }
            }
            catch (Exception)
            {
            }
            return null;
        }

        // 按名字试几个候选，取第一个非 null 的。
        public static object 取(object 对象, params string[] 名)
        {
            for (int i = 0; i < 名.Length; i++)
            {
                object 值 = 取(对象, 名[i]);
                if (值 != null)
                {
                    return 值;
                }
            }
            return null;
        }

        public static long 取长(object 对象, string 名)
        {
            object 值 = 取(对象, 名);
            if (值 == null)
            {
                return -1;
            }
            try
            {
                return Convert.ToInt64(值);
            }
            catch (Exception)
            {
                return -1;
            }
        }
    }
}
