sampler s0;

float2 screenSize;

float4 MetaballPS(float2 texCoord : TEXCOORD0) : COLOR0
{
    float2 pixelPos = texCoord * screenSize;
    float4 color = tex2D(s0, texCoord);
    
    // 简单的阈值处理，将alpha低于某个值的像素透明化
    if (color.a < 0.1)
        discard;
    
    // 边缘平滑
    float edge = fwidth(color.a);
    color.a = smoothstep(0.1 - edge, 0.1 + edge, color.a);
    
    return color;
}

technique Metaball
{
    pass P0
    {
        PixelShader = compile ps_2_0 MetaballPS();
    }
}