//Recolors random pixels into a color specified by a noise map

sampler uImage0 : register(s0);
sampler uImage1 : register(s1); //Used as noise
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

//custom
static const float pixelRate = 0.9990;

float random(float seed)
{
    return frac(543.2543 * sin(dot(float2(seed, seed), float2(3525.46, -54.3415))));
}

float4 main(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float time = uTime % 457; //We are using time for just randomness, and to make the random method not brick at high times, modulo it with some arbitrary number
    float2 fixedUV = uv;

    float4 pixelColor = tex2D(uImage0, fixedUV);
   
    //Random pixel corruption
    float2 noiseCoords = (fixedUV * uImageSize0 - uSourceRect.xy) / uImageSize1;
    noiseCoords.x += time; //Shift noise map continuously so it hits different colors per pixel
    float2 brickSize = uImageSize1.y / 2;
    float2 brickNum = floor(noiseCoords * brickSize) / brickSize;
   
    float4 noiseColor = tex2D(uImage1, brickNum);
    float noiseLevel = noiseColor.r; //b/w noise, uniform colors
    float isCorruptPixel = step(pixelRate, random(frac(time * noiseLevel * 100)));
    //isCorruptPixel = 1;
    
    if (isCorruptPixel)
    {
        //Generate pixel of random color (r g or b)
        float3 corruptColor = float3(2, 0, 0); //Needs amplified colors due to mult
        corruptColor = lerp(corruptColor, float3(0, 2, 0), step(0.32, noiseLevel));
        corruptColor = lerp(corruptColor, float3(0, 0, 2), step(0.48, noiseLevel)); //These numbers come from experimenting with isCorruptPixel = 1
        
        //Multiply existing color with corrupted color alpha
        return 0.75 * pixelColor + 0.25 * float4(corruptColor.r, corruptColor.g, corruptColor.b, 1) * pixelColor.a; //sampleColor here wouldn't ignore alpha
        //either use * pixelColor.a for an "override" meaning it draws over black,
        //or use * pixelColor for overlay, black dominating
    }
    
    return pixelColor * sampleColor;
}

technique Technique0
{
    pass GlitchRandomPixel
    {
        PixelShader = compile ps_2_0 main();
    }
};
