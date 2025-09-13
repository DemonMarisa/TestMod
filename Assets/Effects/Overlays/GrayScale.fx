sampler uImage0 : register(s0);

float4 PixelShaderFunction(float2 coords : TEXCOORD0) : COLOR0
{
    float4 color = tex2D(uImage0, coords);
    // any也是一个内置函数，如果这个参数有任何一个位置不为0（比如颜色不为 0,0,0,0 )就返回true，否则就是false。
    if (!any(color))
        return color;
        // 灰度 = r*0.3 + g*0.59 + b*0.11
    float gs = dot(float3(0.3, 0.59, 0.11), color.rgb);
    
    if (gs > 0.5)
        return float4(1, 1, 1, 1);
    else
        return float4(0, 0, 0, 1);
    
    // return float4(gs, gs, gs, color.a);
}

technique Technique1
{
    pass Test
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}