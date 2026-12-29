texture uNoise;
sampler2D noiseSampler : register(s1) = sampler_state
{
	Texture = <uNoise>;
	MinFilter = LINEAR;
	MagFilter = LINEAR;
	MipFilter = LINEAR;
	AddressU = WRAP;
	AddressV = WRAP;
};

float4x4 uTransform;
float uTime;
float uHeight;

struct VSInput
{
	float2 position : POSITION0;
	float4 color : COLOR0;
	float3 coord : TEXCOORD0;
};

struct PSInput
{
	float4 position : SV_POSITION;
	float4 color : COLOR0;
	float3 coord : TEXCOORD0;
};

PSInput Transform(VSInput input)
{
	PSInput output;
	output.position = mul(float4(input.position, 0, 1), uTransform);
	output.coord = input.coord;
	output.color = input.color;
	return output;
}

float4 DrawCloud(PSInput input) : COLOR0
{
	// Fog uses local pixel coordinates.
	float2 p = input.coord.xy;
	float width = max(1.0, input.coord.z);
	float2 wind = float2(-0.003, 0.005) * uTime;
	float3 broad = tex2D(noiseSampler, p / 6500.0 + wind).rgb;
	// Counterflow curls the smaller lobes back into the slowly rising cloud bank.
	float3 flow = tex2D(noiseSampler, p / 3600.0 - wind * 1.35).rgb;
	float2 q = p + (broad.rg - 0.5) * 126.0 + (flow.gb - 0.5) * 68.0;
	float2 rollUV = q / 2150.0 + wind.yx * 1.45;
	float3 rolls = tex2D(noiseSampler, rollUV).rgb;
	float3 detail = tex2D(noiseSampler, (q + rolls.gb * 32.0) / 760.0 + wind * 2.6).rgb;
	float body = broad.b * 0.40 + flow.r * 0.20 + rolls.r * 0.30 + detail.g * 0.10;

	// Round the corners before displacing the silhouette. Limit the door side
	// to 24 pixels of displacement so the fog always fades out behind the gate.
	float2 d = max(float2(27.0, 0.0) - p, p - float2(width, uHeight)) + 72.0;
	float edge = 72.0 - length(max(d, 0.0)) - min(max(d.x, d.y), 0.0);
	float lobes = smoothstep(0.32, 0.68, broad.b * 0.56 + flow.r * 0.44);
	float curls = smoothstep(0.28, 0.72, rolls.r);
	float billow = (lobes - 0.5) * 80.0 + (curls - 0.5) * 36.0 + (detail.g - 0.5) * 12.0;
	edge += billow * lerp(0.375, 1.0, smoothstep(0.0, 112.0, p.x));
	float mask = smoothstep(0.0, 24.0 + detail.b * 18.0, edge);
	float progress = input.color.a * 1.65 - (1.0 - saturate(p.x / width)) * 0.65;
	float fade = smoothstep(0.0, 1.0, progress + (body - 0.5) * 0.4 * sin(input.color.a * 3.14159));
	float opacity = mask * fade * (0.73 + 0.26 * smoothstep(0.15, 0.65, body));

	// Neutral grey shadows and white highlights follow the same rolling lobes.
	float shade = smoothstep(0.29, 0.71, body + 0.08 * (0.5 - p.y / uHeight));
	float light = tex2D(noiseSampler, rollUV - float2(0.005, 0.011)).r;
	float grey = lerp(0.47, 0.91, shade) + 0.09 * saturate((rolls.r - light) * 2.1);
	return float4(input.color.rgb * grey * opacity, opacity);
}

technique GateFog
{
	pass Draw
	{
		VertexShader = compile vs_3_0 Transform();
		PixelShader = compile ps_3_0 DrawCloud();
	}
}
