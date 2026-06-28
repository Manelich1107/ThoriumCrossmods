//Offsets horizontal lines

sampler uImage0 : register(s0);
sampler uImage1 : register(s1);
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

//custom. Adjust these when you have Modders Toolkits shader tool open and this shader selected, it'll auto-update. But when you are done, recompile it manually
static const float shakePower = 0.21;
static const float enableBlock = 0.93;
static const float shakeBlockSize = 56 / 2; //56 is the height of a frame, 2 is the amount of pixels per real pixel

float random(float seed)
{
    return frac(543.2543 * sin(dot(float2(seed, seed), float2(3525.46, -54.3415))));
}

float4 main(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    float time = uTime % 457; //we are using time for just randomness, and to make the random method not brick at high times, modulo it with some arbitrary number
    
    float2 fixedUV = uv;
    float frameY = (uv.y * uImageSize0.y - uSourceRect.y) / uSourceRect.w; //gets "new" coordinate based on frame (uv is entire image)
    float blockY = (trunc(frameY * shakeBlockSize) / shakeBlockSize); //splits the coordinate into a horizontal strip with fixed height
   
    float canShake = step(enableBlock, random(2 * blockY + time)); //decides if current block can shift
   
    float normY = random(blockY + time) - 0.5; //normalize to 0
    fixedUV.x += normY * canShake * shakePower; //shift left/right

    float4 pixelColor = tex2D(uImage0, fixedUV);
    
    return pixelColor * sampleColor;
}

technique Technique0
{
    pass GlitchLines //Name of the shader referenced in code
    {
        PixelShader = compile ps_2_0 main();
    }
};
