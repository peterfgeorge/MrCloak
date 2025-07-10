#ifndef DISTANCE_CGINC
#define DISTANCE_CGINC

void DistanceToLine_float(float2 xy, float2 linePoint, float2 lineDirection, out float output) {
    float2 normalizedDirection = normalize(lineDirection);
    float2 pointToLine = xy - linePoint;
    float projection = dot(pointToLine, normalizedDirection);
    float2 closestPointOnLine = linePoint + projection * normalizedDirection;
    output = xy - closestPointOnLine;
}
#endif