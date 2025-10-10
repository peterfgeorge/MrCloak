#ifndef COMBINED_SHAPE_LIGHT_PASS
#define COMBINED_SHAPE_LIGHT_PASS

#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/SurfaceData2D.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Debug/Debugging2D.hlsl"

#include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightVariables.hlsl"

float2 gridify(float2 uv)
{
    float gridSize = 1.0 / 16.0;
    float2 ws = half2(mul(unity_MatrixInvVP, float4(uv.xy, 0.0, 1.0)).xy);
    
    float2 snappedWS = floor(ws / gridSize) * gridSize;
    return snappedWS;
}
float easeInOutExpo(float t)
{
    return t == 0.0 ? 0.0 : t == 1.0 ? 1.0 : t < 0.5 ? pow(2.0, 20.0 * t - 10.0) / 2.0 : (2.0 - pow(2.0, -20.0 * t + 10.0)) / 2.0;
}

float dither(float2 uv, float input)
{
    input = saturate(input);
    uv.x = fmod(abs(uv.x), 2);
    uv.y = fmod(abs(uv.y), 2);
    if (uv.x < 1 && uv.y < 1)
    {
        return input > 0;
    }
    if (uv.x > 1 && uv.y > 1)
    {
        return input > 0.25;
    }
    if (uv.y > 1 && uv.x < 1)
    {
        return input > 0.5;
    }
    return input > 0.75;
}
float dither4x4(float2 uv, float input)
{
    uv *= 16;
    input = saturate(input * 2 - 0.4);

    const float4x4 bayerMatrix = float4x4(
         0.0/16.0,  8.0/16.0,  2.0/16.0, 10.0/16.0,
        12.0/16.0,  4.0/16.0, 14.0/16.0,  6.0/16.0,
         3.0/16.0, 11.0/16.0,  1.0/16.0,  9.0/16.0,
        15.0/16.0,  7.0/16.0, 13.0/16.0,  5.0/16.0
    );
    
    int2 pixelPos = int2(fmod(abs(uv), 4));
    
    float threshold = bayerMatrix[pixelPos.y][pixelPos.x];
    
    return input > threshold ? 1.0 : 0.0;
}


float4 ProcessLight(float4 light, float2 uv)
{
    float4 sum = 0;
    for (int i = 0; i < 8; i++)
    {
        sum.r += dither4x4(uv, (light.r * 2) - i) / 2;
        sum.g += dither4x4(uv, (light.g * 2) - i) / 2;
        sum.b += dither4x4(uv, (light.b * 2) - i) / 2;
        sum.a += dither4x4(uv, (light.a * 2) - i) / 2;
    }
    return sum;
    // return lerp(sum, floor(light.r), 0);
}

half4 CombinedShapeLightShared(in SurfaceData2D surfaceData, in InputData2D inputData, in float3 ws)
{
    #if defined(DEBUG_DISPLAY)
    half4 debugColor = 0;

    if (CanDebugOverrideOutputColor(surfaceData, inputData, debugColor))
    {
        return debugColor;
    }
    #endif

    half alpha = surfaceData.alpha;
    half4 color = half4(surfaceData.albedo, alpha);
    const half4 mask = surfaceData.mask;
    half2 lightingUV = inputData.lightingUV;

    lightingUV -= 0.5;
    lightingUV *= 2;
    lightingUV.y = lightingUV.y * -1;

    lightingUV = gridify(lightingUV);
    half2 wsUv = lightingUV;
    lightingUV = mul(UNITY_MATRIX_MVP, float4(lightingUV, 0.0, 1.0)).xy;

    lightingUV.y = lightingUV.y * -1;
    lightingUV *= 0.5;
    lightingUV += 0.5;
    
    if (alpha == 0.0)
        discard;

#if USE_SHAPE_LIGHT_TYPE_0
    half4 shapeLight0 = ProcessLight(SAMPLE_TEXTURE2D(_ShapeLightTexture0, sampler_ShapeLightTexture0, lightingUV), wsUv);

    if (any(_ShapeLightMaskFilter0))
    {
        half4 processedMask = (1 - _ShapeLightInvertedFilter0) * mask + _ShapeLightInvertedFilter0 * (1 - mask);
        shapeLight0 *= dot(processedMask, _ShapeLightMaskFilter0);
    }

    half4 shapeLight0Modulate = shapeLight0 * _ShapeLightBlendFactors0.x;
    half4 shapeLight0Additive = shapeLight0 * _ShapeLightBlendFactors0.y;
#else
    half4 shapeLight0Modulate = 0;
    half4 shapeLight0Additive = 0;
#endif

#if USE_SHAPE_LIGHT_TYPE_1
    half4 shapeLight1 = ProcessLight(SAMPLE_TEXTURE2D(_ShapeLightTexture1, sampler_ShapeLightTexture1, lightingUV), wsUv);

    if (any(_ShapeLightMaskFilter1))
    {
        half4 processedMask = (1 - _ShapeLightInvertedFilter1) * mask + _ShapeLightInvertedFilter1 * (1 - mask);
        shapeLight1 *= dot(processedMask, _ShapeLightMaskFilter1);
    }

    half4 shapeLight1Modulate = shapeLight1 * _ShapeLightBlendFactors1.x;
    half4 shapeLight1Additive = shapeLight1 * _ShapeLightBlendFactors1.y;
#else
    half4 shapeLight1Modulate = 0;
    half4 shapeLight1Additive = 0;
#endif

#if USE_SHAPE_LIGHT_TYPE_2
    half4 shapeLight2 = ProcessLight(SAMPLE_TEXTURE2D(_ShapeLightTexture2, sampler_ShapeLightTexture2, lightingUV), wsUv);

    if (any(_ShapeLightMaskFilter2))
    {
        half4 processedMask = (1 - _ShapeLightInvertedFilter2) * mask + _ShapeLightInvertedFilter2 * (1 - mask);
        shapeLight2 *= dot(processedMask, _ShapeLightMaskFilter2);
    }

    half4 shapeLight2Modulate = shapeLight2 * _ShapeLightBlendFactors2.x;
    half4 shapeLight2Additive = shapeLight2 * _ShapeLightBlendFactors2.y;
#else
    half4 shapeLight2Modulate = 0;
    half4 shapeLight2Additive = 0;
#endif

#if USE_SHAPE_LIGHT_TYPE_3
    half4 shapeLight3 = ProcessLight(SAMPLE_TEXTURE2D(_ShapeLightTexture3, sampler_ShapeLightTexture3, lightingUV), wsUv);

    if (any(_ShapeLightMaskFilter3))
    {
        half4 processedMask = (1 - _ShapeLightInvertedFilter3) * mask + _ShapeLightInvertedFilter3 * (1 - mask);
        shapeLight3 *= dot(processedMask, _ShapeLightMaskFilter3);
    }

    half4 shapeLight3Modulate = shapeLight3 * _ShapeLightBlendFactors3.x;
    half4 shapeLight3Additive = shapeLight3 * _ShapeLightBlendFactors3.y;
#else
    half4 shapeLight3Modulate = 0;
    half4 shapeLight3Additive = 0;
#endif

    half4 finalOutput;
#if !USE_SHAPE_LIGHT_TYPE_0 && !USE_SHAPE_LIGHT_TYPE_1 && !USE_SHAPE_LIGHT_TYPE_2 && ! USE_SHAPE_LIGHT_TYPE_3
    finalOutput = color;
#else
    half4 finalModulate = shapeLight0Modulate + shapeLight1Modulate + shapeLight2Modulate + shapeLight3Modulate;
    half4 finalAdditve = shapeLight0Additive + shapeLight1Additive + shapeLight2Additive + shapeLight3Additive;
    finalOutput = _HDREmulationScale * (color * finalModulate + finalAdditve);
#endif

    finalOutput.a = alpha;

    return max(0, finalOutput);
}
#endif
