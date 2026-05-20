using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Object
    {
        public string name;
        public static T[] FindObjectsOfType<T>() where T : Object { return null; }
        public static void Destroy(Object obj) { }
    }
    public class Component : Object
    {
        public Transform transform { get { return null; } }
        public T GetComponent<T>() { return default; }
        public T[] GetComponents<T>() where T : Component { return null; }
        public GameObject gameObject { get { return null; } }
    }
    public class Behaviour : Component
    {
        public bool enabled { get; set; }
    }
    public class MonoBehaviour : Behaviour { }
    public class GameObject : Object
    {
        public int layer;
        public new T GetComponent<T>() { return default; }
        public new T[] GetComponents<T>() where T : Component { return null; }
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 one { get { return new Vector3(1, 1, 1); } }
        public static Vector3 zero { get { return new Vector3(0, 0, 0); } }
        public static Vector3 operator +(Vector3 a, Vector3 b) { return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z); }
        public static Vector3 operator -(Vector3 a, Vector3 b) { return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z); }
        public static Vector3 operator *(Vector3 a, float d) { return new Vector3(a.x * d, a.y * d, a.z * d); }
        public static Vector3 operator -(Vector3 a) { return new Vector3(-a.x, -a.y, -a.z); }
        public static bool operator ==(Vector3 a, Vector3 b) { return a.x == b.x && a.y == b.y && a.z == b.z; }
        public static bool operator !=(Vector3 a, Vector3 b) { return !(a == b); }
        public override bool Equals(object obj) { return base.Equals(obj); }
        public override int GetHashCode() { return base.GetHashCode(); }
    }
    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
        public static Vector2 zero { get { return new Vector2(0, 0); } }
    }
    public struct Quaternion
    {
        public float x, y, z, w;
        public Vector3 eulerAngles { get; set; }
        public static Quaternion identity { get { return new Quaternion(); } }
    }
    public class Transform : Component
    {
        public Quaternion rotation { get; set; }
        public Vector3 eulerAngles { get; set; }
        public Vector3 position { get; set; }
        public Vector3 localPosition { get; set; }
        public Transform parent { get { return null; } }
        public new string name { get; set; }
        public static implicit operator bool(Transform t) { return t != null; }
    }
    public class Camera : Behaviour
    {
        public float fieldOfView { get; set; }
        public static Camera main { get { return null; } }
    }
    public static class Time
    {
        public static float unscaledDeltaTime { get { return 0.016f; } }
        public static float deltaTime { get { return 0.016f; } }
    }
    public struct Mathf
    {
        public static float Lerp(float a, float b, float t) { return a + (b - a) * t; }
        public static float Clamp(float value, float min, float max) { return value; }
        public static float Abs(float f) { return f >= 0 ? f : -f; }
        public static float Sign(float f) { return f > 0 ? 1f : f < 0 ? -1f : 0f; }
    }
    public static class Input
    {
        public static float GetAxis(string axisName) { return 0f; }
        public static bool GetKey(string name) { return false; }
        public static bool GetKeyDown(string name) { return false; }
        public static bool GetKeyUp(string name) { return false; }
        public static bool GetButton(string buttonName) { return false; }
        public static bool GetButtonDown(string buttonName) { return false; }
        public static bool GetButtonUp(string buttonName) { return false; }
        public static bool GetMouseButton(int button) { return false; }
        public static Vector3 mousePosition { get { return Vector3.zero; } }
    }
    public static class Debug
    {
        public static void Log(object message) { }
        public static void LogWarning(object message) { }
        public static void LogError(object message) { }
    }
    public static class Random
    {
        public static int Range(int min, int max) { return min; }
        public static float Range(float min, float max) { return min; }
    }
    public class Coroutine : YieldInstruction { }
    public class YieldInstruction { }
    public struct Rect
    {
        public float x, y, width, height;
        public Rect(float x, float y, float width, float height) { this.x = x; this.y = y; this.width = width; this.height = height; }
    }
    public struct LayerMask
    {
        public static string LayerToName(int layer) { return ""; }
    }
    public class Texture : Object { }
    public class Texture2D : Texture
    {
        public int width { get; }
        public int height { get; }
        public Texture2D(int width, int height) { }
        public Texture2D(int width, int height, TextureFormat textureFormat, bool mipChain, bool linear) { }
        public Color[] GetPixels() { return null; }
        public void SetPixels(Color[] colors) { }
        public void Apply() { }
        public void ReadPixels(Rect source, int destX, int destY) { }
        public byte[] EncodeToPNG() { return null; }
    }
    public enum TextureFormat { RGBA32 = 4 }
    public enum RenderTextureFormat { Default = 0 }
    public enum RenderTextureReadWrite { Default = 0 }
    public class RenderTexture : Texture
    {
        public new int width { get; }
        public new int height { get; }
        public static RenderTexture active { get; set; }
        public static RenderTexture GetTemporary(int width, int height, int depthBuffer, RenderTextureFormat format, RenderTextureReadWrite readWrite) { return null; }
        public static void ReleaseTemporary(RenderTexture temp) { }
    }
    public static class Graphics
    {
        public static void Blit(Texture source, RenderTexture dest) { }
    }
    public class Canvas : Behaviour { }
    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a) { this.r = r; this.g = g; this.b = b; this.a = a; }
    }
    public class GUILayoutOption { }
    public class GUILayout
    {
        public static void Label(string text, params GUILayoutOption[] options) { }
        public static string TextField(string text, params GUILayoutOption[] options) { return text; }
        public static float HorizontalSlider(float value, float leftValue, float rightValue, params GUILayoutOption[] options) { return value; }
        public static void BeginHorizontal(params GUILayoutOption[] options) { }
        public static void EndHorizontal() { }
        public static void Space(float pixels) { }
        public static bool Toggle(bool value, string text, params GUILayoutOption[] options) { return value; }
        public static GUILayoutOption Width(float width) { return null; }
    }
}
