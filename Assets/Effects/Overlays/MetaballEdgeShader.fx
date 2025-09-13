sampler metaballContents : register(s0);
sampler overlayTexture : register(s1);

float2 screenSize;
float2 layerSize;
float2 layerOffset;
float4 edgeColor;
float2 singleFrameScreenOffset;

// The usage of these two methods seemingly prevents imprecision problems for some reason.
// 出于某种原因，这两种方法的使用似乎能够防止不精确的问题。
float2 convertToScreenCoords(float2 coords)// 转换为屏幕坐标
{
    return coords * screenSize;
}

float2 convertFromScreenCoords(float2 coords)// 从屏幕坐标转换
{
    return coords / screenSize;
}

float4 PixelShaderFunction(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR0
{
    // Calculate the base color. This is the calculated from the raw objects in the metaball render target.
    // 计算基础颜色。这是从元球渲染目标中的原始对象计算得出的。
    float4 baseColor = tex2D(metaballContents, coords);
    
    // Used to negate the need for an inverted if (baseColor.a > 0) by ensuring all of the edge checks fail.
    // 用于通过确保所有边缘检查失败，消除对反向 if (baseColor.a > 0) 的需要。
    float alphaOffset = (1 - any(baseColor.a));
    
    // Check if there are any empty pixels nearby. If there are, that means this pixel is at an edge, and should be colored accordingly.
    // 检查附近是否有空像素。如果有，这意味着该像素位于边缘，应相应地着色。
    float left = tex2D(metaballContents, convertFromScreenCoords(convertToScreenCoords(coords) + float2(-2, 0))).a + alphaOffset;
    float right = tex2D(metaballContents, convertFromScreenCoords(convertToScreenCoords(coords) + float2(2, 0))).a + alphaOffset;
    float top = tex2D(metaballContents, convertFromScreenCoords(convertToScreenCoords(coords) + float2(0, -2))).a + alphaOffset;
    float bottom = tex2D(metaballContents, convertFromScreenCoords(convertToScreenCoords(coords) + float2(0, 2))).a + alphaOffset;
    
    // Use step instead of branching in order to determine whether neighboring pixels are invisible.
    // 使用步进而不是分支来确定相邻像素是否不可见.
    float leftHasNoAlpha = step(left, 0);
    float rightHasNoAlpha = step(right, 0);
    float topHasNoAlpha = step(top, 0);
    float bottomHasNoAlpha = step(bottom, 0);
    
    // Use addition instead of the OR boolean operator to get a 0-1 value for whether an edge is invisible.
    // 使用加法而不是OR布尔运算符来获取边是否不可见的0-1值。
    // The equivalent for AND would be multiplication.
    // AND的等价物将是乘法。
    float conditionOpacityFactor = 1 - saturate(leftHasNoAlpha + rightHasNoAlpha + topHasNoAlpha + bottomHasNoAlpha);
    
    // Calculate layer colors.
    // 计算层颜色。
    float4 layerColor = tex2D(overlayTexture, (coords + layerOffset + singleFrameScreenOffset) * screenSize / layerSize);
    float4 defaultColor = layerColor * tex2D(metaballContents, coords) * sampleColor;
    
    // Lastly, use the aforementioned condition to switch between the colors. If conditionOpacityFactor is 1, the default color is
    // zeroed out and the edge is toggled, and vice versa.
    // 最后，使用上述条件在颜色之间切换。如果 conditionOpacityFactor 为 1，则默认颜色是零并切换边缘，反之亦然。
    return (defaultColor * conditionOpacityFactor) + (edgeColor * sampleColor * (1 - conditionOpacityFactor));
}
technique Technique1
{
    pass ParticlePass
    {
        PixelShader = compile ps_2_0 PixelShaderFunction();
    }
}