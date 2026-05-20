using System;
using System.Reflection;

namespace HarmonyLib
{
    public class Harmony
    {
        public Harmony(string id) { }
        public void PatchAll(Assembly assembly) { }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class HarmonyPatch : Attribute
    {
        public HarmonyPatch() { }
        public HarmonyPatch(Type declaringType, string methodName) { }
        public HarmonyPatch(Type declaringType) { }
    }

    public static class AccessTools
    {
        public static MethodInfo Method(Type type, string name) { return null; }
        public static MethodInfo Method(Type type, string name, Type[] parameters) { return null; }
        public static FieldInfo Field(Type type, string name) { return null; }
        public static PropertyInfo Property(Type type, string name) { return null; }
    }
}
