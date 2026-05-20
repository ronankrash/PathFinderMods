using UnityEngine;

namespace DG.Tweening
{
    public enum RotateMode
    {
        Fast = 0,
        FastBeyond360 = 1,
        WorldAxisAdd = 2,
        LocalAxisAdd = 3
    }

    public abstract class Tween { }
    public class Tweener : Tween { }

    public static class ShortcutExtensions
    {
        public static void DOKill(this Component target, bool complete = false) { }
        public static Tweener DOLocalRotate(this Transform target, Vector3 endValue, float duration, RotateMode mode = RotateMode.Fast) { return null; }
    }

    public static class TweenSettingsExtensions
    {
        public static T SetUpdate<T>(this T t, bool isIndependentUpdate) where T : Tween { return t; }
    }
}
