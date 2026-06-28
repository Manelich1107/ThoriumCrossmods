//Creates pixelated waves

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
static const float displacementAnount = 0.001;

float random(float seed)
{
    return frac(543.2543 * sin(dot(float2(seed, seed), float2(3525.46, -54.3415))));
}

float4 main(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float time = uTime;
    float2 fixedUV = uv;
    
    float4 pixelColor = tex2D(uImage0, fixedUV);
   
    //"shrinks" the coordinates to encompass just a single frame on the spritesheet
    float2 imageSize = uImageSize0;
    float2 frameSize = uImageSize1;
    float squashAmount = 0.1;
    frameSize.y *= squashAmount; //Squash it
    float2 framePos = uSourceRect.xy;
    float2 noiseCoords = (uv * imageSize - framePos) / frameSize;
    float aspectRatio = uSourceRect.z / uSourceRect.w;
    noiseCoords.x += time / 8; //Shift noise map continuously
    noiseCoords.y += time / 50;
    
    float2 brickSize = uImageSize1.y / 2;
    brickSize.y *= aspectRatio * squashAmount;
    noiseCoords = floor(noiseCoords * brickSize) / brickSize;
    
    //Pass through a fixed wave distortion (Important that this is after noise gets pixelated)
    noiseCoords.y += 5 * sin(10 * uv + time) / frameSize.y;
   
    float4 noiseColor = tex2D(uImage1, noiseCoords);
    //Grab a color level from the noise map
    float noiseLevel = noiseColor.r; //b/w noise, uniform colors
    //return noiseColor;
    
    //Overwrite noise
    noiseColor.rgb *= 2 * uColor; //uColor
    
    //This creates white blotches
    //float isCorruptPixel = step(noiseLevel, 0.2);
    //if (isCorruptPixel)
    //{
        //noiseColor.rgb = 1.2;
    //}
    
    float4 finalColor = lerp(pixelColor, noiseColor, 0.4);
    finalColor.rgb *= uSaturation;
    return finalColor * sampleColor * pixelColor.a;
}

technique Technique0
{
    pass CelestialDistortion
    {
        PixelShader = compile ps_2_0 main();
    }
};
