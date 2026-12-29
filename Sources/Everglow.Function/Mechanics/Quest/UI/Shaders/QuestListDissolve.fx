sampler2D uImage0 : register(s0);
texture uNoise;
sampler uNoiseSampler =
sampler_state
{
	Texture = <uNoise>;
	MipFilter = LINEAR;
	MinFilter = LINEAR;
	MagFilter = LINEAR;
	AddressU = WRAP;
	AddressV = WRAP;
};
float2 uNoiseScale;
float2 uNoiseOrigin;
float uProgress;
float uEdgeWidth;

struct PSInput
{
	float4 Pos : SV_POSITION;
	float4 Color : COLOR0;
	float2 Texcoord : TEXCOORD0;
};

float4 PixelShaderFunction(PSInput input) : COLOR0
{
	float2 uv = input.Texcoord;
	float4 marble = tex2D(uImage0, uv);
	float noise = tex2D(uNoiseSampler, uv * uNoiseScale + uNoiseOrigin).r;
	float4 color = marble * input.Color;
	if (noise < uProgress)
	{
		return float4(0, 0, 0, 0);
	}
	return color;
}

technique Technique1
{
	pass Dissolve
	{
		PixelShader = compile ps_3_0 PixelShaderFunction();
	}
}
