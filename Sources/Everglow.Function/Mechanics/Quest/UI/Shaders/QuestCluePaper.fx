// Paper-local coordinates use a 75 x 75 pixel grid. Portrait and stock share the inverse fold.
sampler2D FrameSampler : register(s0);
texture uPortrait;
sampler2D PortraitSampler : register(s1) = sampler_state
{
	Texture = <uPortrait>;
	MinFilter = POINT;
	MagFilter = POINT;
	MipFilter = NONE;
	AddressU = CLAMP;
	AddressV = CLAMP;
};

float2 uPortraitSize;
float2 uImageOrigin;
float4 uSourceUV;

struct PixelInput
{
	float4 Position : SV_POSITION;
	float4 Color : COLOR0;
	float2 UV : TEXCOORD0;
};

float ridge(float distanceToFold, float width)
{
	return saturate(1.0 - abs(distanceToFold) / width);
}

// Two adjacent angular buckles, each planar between the crease and its outer boundary.
float pinch(float2 p)
{
	float2 a = p - float2(52, 12);
	float2 b = p - float2(61, 26);
	float first = 2.4 - max(abs(a.x + 0.35 * a.y) * 0.18, abs(a.y - 0.6 * a.x) * 0.14);
	float second = 1.7 - max(abs(b.x - 0.45 * b.y) * 0.21, abs(b.y + 0.7 * b.x) * 0.13);
	return max(0, max(first, second));
}

float curl(float y)
{
	return 2.5 * saturate((y - 14) / 33) * saturate((74 - y) / 20);
}

static const int AccordionFold = 0;
static const int CornerFold = 1;
static const int CurledEdge = 2;
static const int PinchedFold = 3;
static const int MapFold = 4;

float2 displacement(float2 p, int shape)
{
	if (shape == AccordionFold) // Accordion
	{
		float d = p.x + 0.09 * p.y;
		float height = 2.8 * saturate(d / 23) - 5 * saturate((d - 23) / 32) + 2.2 * saturate((d - 55) / 27);
		return float2(-0.052 * d, -height);
	}
	if (shape == CornerFold) // Turned corner
		return float2(0, -1.3 * ridge(p.x - p.y - 58, 14));
	if (shape == CurledEdge) // Rolled right edge
	{
		float edge = saturate((p.x - 49) / 25);
		return float2(-0.30, -1) * curl(p.y) * edge * edge;
	}
	if (shape == PinchedFold)
		return float2(0.60, -1) * pinch(p);
	float dx = p.x - 26 - 0.055 * p.y;
	float dy = p.y - 44 + 0.037 * p.x;
	return float2(-0.36, -1) * (1.7 * ridge(dx, 20) + 1.6 * ridge(dy, 15));
}

float hashCell(float2 p)
{
	return frac(52.9829189 * frac(dot(p, float2(0.06711056, 0.00583715))));
}

float soot(float2 p)
{
	// Short broken strokes accumulate at the two handling edges.
	float2 a = (p - float2(9, 58)) / float2(9, 16);
	float2 b = (p - float2(66, 9)) / float2(7, 12);
	float density = saturate(1 - min(dot(a, a), dot(b, b)));
	float2 stroke = float2(floor(p.x / 3), floor((p.x + 1.6 * p.y) / 2));
	return floor(3.99 * density * hashCell(stroke)) / 3;
}

float orderedThreshold(float2 cell)
{
	float2 lo = fmod(cell, 2);
	float2 hi = fmod(floor(cell / 2), 2);
	float lowBits = 2 * abs(hi.x - hi.y) + hi.y;
	float highBits = 2 * abs(lo.x - lo.y) + lo.y;
	return (4 * highBits + lowBits + 0.5) / 16;
}

// Map the four-texel rim of the supplied 23 x 23 frame to one paper-grid pixel.
float2 frameUV(float2 p)
{
	return (4 * saturate(p) + 15 * saturate((p - 1) / 73) + 4 * saturate(p - 74)) / 23;
}

struct PaperSurface
{
	float2 p;
	float2 cell;
	float edge;
	float tone;
	float stain;
	bool reverse;
};

PaperSurface unfold(PixelInput input, float shape)
{
	float2 offset = input.UV * 102.5 - float2(60.25, 61.25);
	// Undo the 1.2 degree tilt before sampling the sheet and the portrait.
	float2 projected = float2(0.99978 * offset.x - 0.02094 * offset.y,
		0.02094 * offset.x + 0.99978 * offset.y) + 37.5;
	float2 p = projected - displacement(projected, shape);
	p = projected - displacement(p, shape);
	clip(min(p, 75 - p));

	PaperSurface paper;
	paper.p = p;
	paper.cell = floor(p);
	paper.edge = min(min(p.x, p.y), min(75 - p.x, 75 - p.y));
	paper.tone = 0;
	paper.stain = 0;
	paper.reverse = false;
	return paper;
}

static const float3 Charcoal = float3(49, 46, 54);
static const float3 Mud = float3(85, 66, 57);

float4 printPaper(PixelInput input, PaperSurface paper, bool darkRim, float3 dirt)
{
	float3 stock = tex2D(FrameSampler, frameUV(paper.p)).rgb * float3(0.69, 0.54, 0.44) + float3(65, 61, 62) / 255;
	float2 portraitUV = (paper.p - uImageOrigin) / uPortraitSize;
	float4 ink = tex2D(PortraitSampler, uSourceUV.xy + saturate(portraitUV) * uSourceUV.zw);
	if (paper.edge < 1 || any(portraitUV < 0) || any(portraitUV >= 1))
		ink = 0;
	float3 rgb = ink.rgb + stock * (1 - ink.a);
	if (paper.reverse)
		rgb = float3(130, 126, 141) / 255;
	else if (darkRim && paper.edge < 1)
		rgb = float3(70, 65, 75) / 255;
	rgb = rgb * (1 + 0.05 * paper.tone) + paper.tone * float3(8, 7, 7) / 255 * (0.66 - 0.39 * ink.a);
	return float4(saturate(lerp(rgb, dirt / 255, paper.stain)), 1) * input.Color;
}

void applySoot(inout PaperSurface paper)
{
	float ash = soot(paper.cell);
	paper.tone -= 3 * ash;
	paper.stain = 0.21 * ash;
}

void applyDither(inout PaperSurface paper, float fold)
{
	float density = 0.76 * saturate((fold + 4) / 18) * saturate((24 - fold) / 7);
	paper.tone -= orderedThreshold(paper.cell) < density ? 2 : 0;
}

PaperSurface foldedCorner(PixelInput input)
{
	PaperSurface paper = unfold(input, CornerFold);
	float2 cell = paper.cell;
	float diagonal = cell.x - cell.y - 58;
	clip(-diagonal);
	paper.reverse = cell.x >= 58 + cell.y / 7 && cell.y <= 14 + (cell.x - 60) / 7;
	paper.edge = min(paper.edge, -diagonal);
	paper.tone = paper.reverse ? (diagonal > -2 ? 3 : 2) : 0;
	return paper;
}

PaperSurface mapFold(PixelInput input, out float fold)
{
	PaperSurface paper = unfold(input, MapFold);
	float dx = paper.cell.x - 26 - 0.055 * paper.cell.y;
	float dy = paper.cell.y - 44 + 0.037 * paper.cell.x;
	paper.tone = (dx > 0 ? 0 : -1) + (dy > 0 ? 1 : 0);
	fold = abs(dx) < abs(dy) ? dx : dy;
	return paper;
}

float4 HatchedAccordion(PixelInput input) : COLOR0
{
	PaperSurface paper = unfold(input, AccordionFold);
	float2 cell = paper.cell;
	float across = cell.x + 0.09 * cell.y;
	float fold = across < 39 ? across - 23 : across - 55;
	paper.tone = across < 23 ? 1 : across < 55 ? -1 : 0;
	if (fold > 1 && fold < 12 && (cell.y < 36 || cell.y > 48) && fmod(cell.x + cell.y, 5) < 1)
		paper.tone -= 2;
	return printPaper(input, paper, false, Charcoal);
}

float4 CharcoalFoldedCorner(PixelInput input) : COLOR0
{
	PaperSurface paper = foldedCorner(input);
	applySoot(paper);
	return printPaper(input, paper, true, Charcoal);
}

float4 WaterStainedFoldedCorner(PixelInput input) : COLOR0
{
	PaperSurface paper = foldedCorner(input);
	float tideHeight = 46 + 31 * paper.cell.x / 74 + floor(3 * hashCell(float2(floor(paper.cell.x / 3), 0))) - 1;
	float wet = paper.cell.y - tideHeight;
	paper.stain = abs(wet) < 1.3 ? 0.58 : wet > 0 ? 0.20 : 0;
	return printPaper(input, paper, true, Mud);
}

float4 DitheredCurledEdge(PixelInput input) : COLOR0
{
	PaperSurface paper = unfold(input, CurledEdge);
	float2 cell = paper.cell;
	float bow = curl(cell.y);
	float rim = 74 - round(bow) - cell.x;
	clip(rim);
	float width = round(1.4 * bow);
	paper.reverse = rim < width;
	paper.edge = min(paper.edge, rim);
	paper.tone = paper.reverse ? (rim == 1 ? 3 : -1) : (width > 0 && rim == width ? -3 : 0);
	applyDither(paper, 70 - cell.x + round(1.7 * cos(cell.y / 12)));
	return printPaper(input, paper, true, Charcoal);
}

float4 CharcoalCrumpledPaper(PixelInput input) : COLOR0
{
	PaperSurface paper = unfold(input, PinchedFold);
	float h = pinch(paper.cell);
	paper.tone = clamp(round(5 * (pinch(paper.cell + float2(1, 0)) + pinch(paper.cell + float2(0, 1)) - 2 * h)), -2, 2);
	applySoot(paper);
	return printPaper(input, paper, false, Charcoal);
}

float4 CharcoalMapFold(PixelInput input) : COLOR0
{
	float fold;
	PaperSurface paper = mapFold(input, fold);
	applySoot(paper);
	return printPaper(input, paper, false, Charcoal);
}

float4 DitheredMapFold(PixelInput input) : COLOR0
{
	float fold;
	PaperSurface paper = mapFold(input, fold);
	applyDither(paper, fold);
	return printPaper(input, paper, false, Charcoal);
}

technique DrawHatchedAccordion { pass Paper { PixelShader = compile ps_3_0 HatchedAccordion(); } }
technique DrawCharcoalFoldedCorner { pass Paper { PixelShader = compile ps_3_0 CharcoalFoldedCorner(); } }
technique DrawWaterStainedFoldedCorner { pass Paper { PixelShader = compile ps_3_0 WaterStainedFoldedCorner(); } }
technique DrawDitheredCurledEdge { pass Paper { PixelShader = compile ps_3_0 DitheredCurledEdge(); } }
technique DrawCharcoalCrumpledPaper { pass Paper { PixelShader = compile ps_3_0 CharcoalCrumpledPaper(); } }
technique DrawCharcoalMapFold { pass Paper { PixelShader = compile ps_3_0 CharcoalMapFold(); } }
technique DrawDitheredMapFold { pass Paper { PixelShader = compile ps_3_0 DitheredMapFold(); } }
