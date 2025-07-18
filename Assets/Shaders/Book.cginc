#ifndef BOOK_CGINC
#define BOOK_CGINC

float4 SamplePageColor(UnityTexture2D book, UnityTexture2D page, UnitySamplerState samplerState, float2 uv)
{
    float4 bookColor = SAMPLE_TEXTURE2D(book, samplerState, uv);
    float4 pageColor = SAMPLE_TEXTURE2D(page, samplerState, uv);
    return lerp(bookColor, pageColor, pageColor.a);
} 

void Book_float(UnityTexture2D book, UnityTexture2D page, UnityTexture2D nextPage, UnitySamplerState samplerState, float2 uv, float turn, float cylinderRadius, float4 bookBounds, out float4 output) {
    float4 baseColor = SAMPLE_TEXTURE2D(book, samplerState, uv);
    float4 prevPageColor = SamplePageColor(book, page, samplerState, uv);
    float4 nextPageColor = SamplePageColor(book, nextPage, samplerState, uv);
    output = baseColor;
}
#endif