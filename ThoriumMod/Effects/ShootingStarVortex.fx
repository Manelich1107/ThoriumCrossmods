//Makes white blotches appear from the center of the player, flying outwards (Similar to vortex dye, but reversed)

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
static const float zoom = 3;
static const float cutoff = 0.2;

#define PI 3.1415926538

float4 main(float4 sampleColor : COLOR0, float2 uv : TEXCOORD0) : COLOR0
{
    //"shrinks" the coordinates to encompass just a single frame on the spritesheet
    float2 noiseCoords = (uv * uImageSize0 - uSourceRect.xy) / uSourceRect.zw;
    
    //Pixelate noise coords
    float2 brickSize = uImageSize1.y / 12000;
    float2 brickNum = floor(noiseCoords / brickSize);
    noiseCoords = brickNum * brickSize + brickSize / 2;
    
    //"Bend" the image so that the top line connects together in the middle, and the bottom line turns into a circle edge
    //noiseCoords.y == 0 -> center
    //noiseCoords.y == 1 -> circle edge
   
    //If we could "move" pixels from noiseCoords to where we want to draw, we would do this, then calculate the position using sin/cos
	//float radius = noiseCoords.y;
	//float angle = (noiseCoords.x - 0.5) * 2 * PI;
	//However, we want to draw AT noiseCoords, so we have to calculate where it should take the color from, effectively inversing the calculation
    float2 center = float2(0.5, 0.5);
    float2 dir = noiseCoords - center;
    dir.y /= 1; //AspectRatio
    float dist = length(dir);
    float angle = atan2(dir.y, dir.x) - 0.02; //Extra offset because there's a thin line in the middle left that it doesn't properly cover
	
	//Remap coordinates:
	//Remap angle
    float newX = angle / (2 * PI) + 0.5;
    float newY = dist / zoom;
    
    float verticalOffset = -uTime / 2;
    float horizontalOffset = frac(uTime / 15); //Slow moving so that the pattern doesn't keep repeating every second
    
    float2 samplePoint = float2(frac(newX + horizontalOffset), frac(newY + verticalOffset));
    float4 noiseColor = tex2D(uImage1, samplePoint);
	
	//use R for comparison
    float cutoffValue = noiseColor.r * step(noiseColor.r, cutoff);
    float colorMult = lerp(0.3, 1, dist) * 4;
    noiseColor.rgb = uColor;
    noiseColor.a = uOpacity;
    if (cutoffValue)
    {
        noiseColor.rgb = noiseColor.rgb + float3(cutoffValue, cutoffValue, cutoffValue) * colorMult;
    }
    
    noiseColor *= uSaturation;
    
    float4 color = tex2D(uImage0, uv);
    return color * sampleColor * sampleColor.a * noiseColor/** color * color.a*/;
}

technique Technique0
{
    pass ShootingStarVortex
    {
        PixelShader = compile ps_2_0 main();
    }
};
