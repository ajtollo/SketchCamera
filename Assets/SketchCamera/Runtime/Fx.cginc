// Shared by this pack's UI shaders: vertex layout, masking and noise.
#include "UnityCG.cginc"
#include "UnityUI.cginc"
struct A { float4 vertex : POSITION; fixed4 color : COLOR; float4 uv : TEXCOORD0; float4 a : TEXCOORD1; float4 b : TEXCOORD2; float4 c : TEXCOORD3; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct V { float4 pos : SV_POSITION; fixed4 color : COLOR; float4 uv : TEXCOORD0; float4 a : TEXCOORD1; float4 b : TEXCOORD2; float4 c : TEXCOORD3; float4 at : TEXCOORD4; UNITY_VERTEX_OUTPUT_STEREO };
float4 _ClipRect; float _FxTime;
V vert(A i) { V o; UNITY_SETUP_INSTANCE_ID(i); UNITY_INITIALIZE_OUTPUT(V, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o); o.at = i.vertex; o.pos = UnityObjectToClipPos(i.vertex); o.color = i.color; o.uv = i.uv; o.a = i.a; o.b = i.b; o.c = i.c; return o; }
half4 Finish(half3 rgb, float alpha, V i)
{
    half4 o = half4(rgb, saturate(alpha) * i.color.a);
    #ifdef UNITY_UI_CLIP_RECT
    o.a *= UnityGet2DClipping(i.at.xy, _ClipRect);
    #endif
    return o;
}
float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
float Noise(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); return lerp(lerp(Hash(i), Hash(i + float2(1,0)), f.x), lerp(Hash(i + float2(0,1)), Hash(i + 1), f.x), f.y); }
float Fbm(float2 p) { return Noise(p) * 0.55 + Noise(p * 2.1 + 7.3) * 0.28 + Noise(p * 4.3 + 3.1) * 0.17; }
// An edge about one pixel wide at any size.
float Edge(float d) { return saturate(d / max(fwidth(d), 1e-5) + 0.5); }
