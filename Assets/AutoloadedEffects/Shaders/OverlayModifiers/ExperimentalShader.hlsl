sampler uImage0 : register(s0);
sampler uImage1 : register(s1);
sampler uImage2 : register(s2);
sampler uImage3 : register(s3);
float4 uColor;
float3 uSecondaryColor;
float2 uScreenResolution;
float2 uScreenPosition;
float2 uTargetPosition;
float2 uDirection;
float uOpacity;
float uTime;
float uIntensity;
float uProgress;
float2 uImageSize1;
float2 uImageSize2;
float2 uImageSize3;
float2 uImageOffset;
float uSaturation;
float4 uSourceRect;
float2 uZoom;

float2 LucilleComplexSquare(float2 v)
{
    return float2(v.x * v.x - v.y * v.y, v.x * v.y * 2.0);
}

float4 ExperimentalShader(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR
{        
    
    float4 OGcolor = tex2D(uImage0, coords);
    coords = LucilleComplexSquare(coords);
    float4 myTexture = tex2D(uImage1, coords);
    float4 color = OGcolor * myTexture;
    return color * uOpacity;
}

technique Technique1
{
    pass ExperimentalShader
    {
        PixelShader = compile ps_2_0 ExperimentalShader();
    }
}