#ifndef GRASS_LIGHTING_INCLUDED
#define GRASS_LIGHTING_INCLUDED

#ifndef SHADERGRAPH_PREVIEW
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#endif

void GetMainLightDirection_float(out float3 Direction)
{
#ifdef SHADERGRAPH_PREVIEW
        Direction = normalize(float3(0, 1, 0));
#else
    Light mainLight = GetMainLight();
    Direction = mainLight.direction;
#endif
}

#endif