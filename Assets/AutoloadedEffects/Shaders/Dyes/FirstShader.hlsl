sampler uImage0 : register(s0); // The base texture (the armor piece's texture)
sampler uImage1 : register(s1); // The noise texture (a procedural noise texture that will be used to create the noise effect on the armor)
float3 uColor;
float3 uSecondaryColor;
float uOpacity;
float uSaturation;
float uRotation;
float uTime;
float4 uSourceRect;
float2 uWorldPosition;
float uDirection;
float3 uLightSource;
float2 uImageSize0;
float2 uImageSize1;
float2 uTargetPosition;
float4 uLegacyArmorSourceRect;
float2 uLegacyArmorSheetSize;

float4 ArmorNoise(float4 sampleColor : COLOR0, float2 coords : TEXCOORD0) : COLOR0
{
    float4 myColor = tex2D(uImage0, coords);
    float4 myTexture = tex2D(uImage1, coords + (uTime/100));
    float4 color = myColor * myTexture;
    return color * sampleColor;
}

technique Technique1
{
    pass ArmorNoise
    {
        PixelShader = compile ps_2_0 ArmorNoise();
    }
}