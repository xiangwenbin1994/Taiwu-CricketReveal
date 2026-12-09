// Minimal UnityEngine.Color/Color32 stubs for the pure-data unit test.
// The real mod compiles against the game's UnityEngine.CoreModule.dll.
namespace UnityEngine
{
    public struct Color
    {
        public float r;
        public float g;
        public float b;
        public float a;

        public Color(float r, float g, float b, float a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }
    }

    public struct Color32
    {
        public byte r;
        public byte g;
        public byte b;
        public byte a;

        public Color32(byte r, byte g, byte b, byte a)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }

        public static implicit operator Color(Color32 value)
        {
            return new Color(value.r / 255f, value.g / 255f, value.b / 255f, value.a / 255f);
        }
    }
}
