//Water ripple (taken from Shazzam), with added parameter for ripple height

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

//custom
//Good ones aswell
//static const float amplitude = 0.02;
//static const float frequency = 20;
//static const float rippleHeight = 0.7;
//static const float2 center = float2(0.587, 0.60);

static const float amplitude = 0.017; //Values too low make it not do anything if fully zoomed out
static const float frequency = 10;
static const float rippleHeight = 0.7;
static const float2 center = float2(0.587, 0.60); //Centered on a pixel in the chestplate area

float4 main(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    //"shrinks" the coordinates to encompass just a single frame on the spritesheet
    float2 imageSize = uImageSize0;
    float2 frameSize = uSourceRect.zw;
    float2 framePos = uSourceRect.xy;
    float2 effectUV = (uv * imageSize - framePos) / frameSize;
    float aspectRatio = 1; //uSourceRect.z / uSourceRect.w;
    
    //The effect operates on "by frame" coords to generate the waves (to get the size ratio correct). These have to be remapped to full texture coords
    //BEGIN effect
    float2 dir = effectUV - center;
    dir.y /= aspectRatio; //Makes it a circle instead of a potential ellipse
    float dist = length(dir);
    dir.y *= aspectRatio;
    dir /= dist;

    float phase = -uTime * 8;
    float2 wave;
    sincos(frequency * dist + phase, wave.x, wave.y);
	
    wave.x = clamp(wave.x, -rippleHeight, rippleHeight);
    float falloff = saturate(1 - dist);
    //falloff *= falloff;
	
    dist += amplitude * wave.x * falloff;
    float2 samplePoint = center + dist * dir;
    //END effect
    
    //Reverse calculation from effectUV
    samplePoint = (samplePoint * frameSize + framePos) / imageSize;
    
    float4 color = tex2D(uImage0, samplePoint);

    float lighting = 1 - amplitude * 0.2 * (1 - saturate(wave.y * falloff));
    color.rgb *= uColor;
    color.rgb *= lighting;
    return color * sampleColor * sampleColor.a;
}

technique Technique0
{
    pass WaterRippleBend
    {
        PixelShader = compile ps_2_0 main();
    }
};
