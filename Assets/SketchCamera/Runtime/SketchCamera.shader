Shader "SketchCamera/SketchCamera"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Stencil { Ref [_Stencil] Comp [_StencilComp] Pass [_StencilOp] ReadMask [_StencilReadMask] WriteMask [_StencilWriteMask] }
        Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha ColorMask [_ColorMask]
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #include "Fx.cginc"
            sampler2D _MainTex; float4 _MainTex_TexelSize;
            half4 Tap(float2 uv) { return tex2Dlod(_MainTex, float4(uv, 0, 0)); }
            float Lum(half4 c) { return sqrt(saturate(dot(c.rgb, half3(0.3, 0.55, 0.15)))) * c.a; }
            // a: drawn so far, style (0 pen, 1 pencil, 2 crayon, 3 blueprint, 4 manga), redraws a second, hatch lines.
            half4 frag(V i) : SV_Target
            {
                float style = i.a.y, frame = floor(_FxTime * i.a.z), wide = i.b.x; float2 uv = i.uv.xy, sq = uv * float2(wide, 1);
                float2 wob = float2(Noise(sq * 15 + frame * 3.7), Noise(sq * 15 + 40 + frame * 2.3)) - 0.5; if (style == 3) wob *= 0.25; uv += wob * 0.008;
                float2 e = _MainTex_TexelSize.xy * _MainTex_TexelSize.w / 520; if (style == 1) e *= 0.8; if (style == 4) e *= 1.5;
                half4 c = Tap(uv), l = Tap(uv - float2(e.x, 0)), r = Tap(uv + float2(e.x, 0)), u = Tap(uv + float2(0, e.y)), d = Tap(uv - float2(0, e.y));
                float mask = c.a, lum = Lum(c), outline = max(max(abs(l.a - r.a), abs(u.a - d.a)), 0);
                float3 gx = (r.rgb - l.rgb), gy = (u.rgb - d.rgb); float inner = mask * smoothstep(0.07, 0.24, sqrt(dot(gx, gx) + dot(gy, gy))), pen = saturate(max(outline * 1.4, inner));
                float2 h = sq * i.a.w; float a1 = frac(h.x + h.y + wob.x), a2 = frac(h.x - h.y + wob.y), tooth = Noise(sq * 330 + frame);
                float shade = 1 - lum; half3 col = i.color.rgb; float alpha;
                if (style < 0.5) alpha = max(pen, mask * 0.85 * max(step(0.62, a1) * step(0.48, shade), step(0.62, a2) * step(0.68, shade)));
                else if (style < 1.5) { float stroke = 0.6 + 0.4 * Noise(float2((h.x + h.y) * 1.3, (h.x - h.y) * 0.12)); alpha = max(pen * 0.8, mask * saturate(shade * 1.15 - 0.12) * stroke) * smoothstep(0.05, 0.75, tooth + pen * 0.35 + shade * 0.35); }
                else if (style < 2.5) { float wax = smoothstep(0.18, 0.55, tooth * 0.6 + Noise(float2((h.x + h.y) * 0.8, (h.x - h.y) * 0.1)) * 0.7); half3 bright = saturate(lerp(lum.xxx * lum, c.rgb, 1.5) * 1.15 + 0.04); alpha = max(mask * wax * 0.95, pen * smoothstep(0.1, 0.5, tooth)); col = lerp(bright, col, pen * 0.8); }
                else if (style < 3.5) { float dash = step(0.25, frac((sq.x + sq.y) * 26)); alpha = max(outline * 1.4, inner * 0.75 * dash); alpha = max(alpha, mask * 0.10); alpha = max(alpha, mask * step(0.86, a1) * step(0.6, shade) * 0.35); }
                else { float2 dots = frac(float2(h.x + h.y, h.x - h.y) * 0.85) - 0.5; float tone = Edge(saturate((shade - 0.28) * 0.95) * 0.75 - length(dots)); alpha = max(mask * max(tone, step(0.80, shade)), pen); float white = mask * (1 - alpha); col = lerp(col, 1, white); alpha = max(alpha, mask); }
                float order = uv.x * 0.45 + (1 - uv.y) * 0.35 + Noise(sq * 6) * 0.25; alpha *= smoothstep(0, 0.12, i.a.x * 1.25 - order);
                return Finish(col, alpha, i);
            }
            ENDCG
        }
    }
}
