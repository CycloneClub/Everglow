sampler2D uImage : register(s0);
texture uSpot;
sampler uSpotSampler =
sampler_state
{
    Texture = <uSpot>;
    MipFilter = LINEAR;
    MinFilter = LINEAR;
    MagFilter = LINEAR;
    AddressU = CLAMP;
    AddressV = CLAMP;
};
float scaleFactor;

float4x4 uTransform;

struct VSInput
{
	float2 Pos : POSITION0;
	float4 Color : COLOR0;
	float3 Texcoord : TEXCOORD0;
};

struct PSInput
{
	float4 Pos : SV_POSITION;
	float4 Color : COLOR0;
	float3 Texcoord : TEXCOORD0;
};

PSInput VertexShaderFunction(VSInput input)
{
	PSInput output;
	output.Color = input.Color;
	output.Texcoord = input.Texcoord;
	output.Pos = mul(float4(input.Pos, 0, 1), uTransform);
	return output;
}

float4 PixelShaderFunction(PSInput input) : COLOR0
{
	float4 color = tex2D(uImage, float2(input.Texcoord.xz) * scaleFactor);
	float4 colorSpot = tex2D(uSpotSampler, input.Texcoord.xy);
    float light = color.r * colorSpot.r - input.Color.a;
	light = clamp(light, 0, 1);
	float4 fogColor = float4(float3(light, light, light) * input.Color.rgb, light);
	return fogColor;
}
technique Technique1
{
    pass Test
    {
		VertexShader = compile vs_3_0 VertexShaderFunction();
		PixelShader = compile ps_3_0 PixelShaderFunction();
	}
}
