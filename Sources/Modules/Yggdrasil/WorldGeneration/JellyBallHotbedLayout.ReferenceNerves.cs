namespace Everglow.Yggdrasil.WorldGeneration;

internal sealed partial class JellyBallHotbedLayout
{
	/// <summary>
	/// 在既有材料布局上生成独立的神经层。1 为主脉，2 为支脉；0 表示保留原物块。
	/// </summary>
	public static byte[,] GenerateNerves(byte[,] layout, int seed) => new HotbedNerveGenerator(layout, seed).Generate();
}

internal sealed partial class HotbedNerveGenerator
{
	// 参考支脉的相对段长（百分比）与转向角（度）。只记录笔势，起点、尺度、镜像和分生位置由种子决定。
	private static readonly (int Length, int Turn)[][] BranchShapes =
	[
		[(34, 0), (42, 8), (25, 14)],
		[(41, 0), (40, 11), (19, 19)],
		[(38, 0), (62, -42)],
		[(21, 0), (21, -46), (25, -16), (33, -45)],
		[(52, 0), (48, -28)],
		[(52, 0), (48, -36)],
		[(37, 0), (37, -47), (26, 43)],
		[(40, 0), (33, -10), (27, -19)],
		[(31, 0), (38, 32), (31, 30)],
		[(21, 0), (21, -15), (23, -13), (21, -15), (14, 15)],
		[(29, 0), (35, 18), (36, 18)],
		[(13, 0), (18, 43), (33, 26), (19, -27), (11, -19), (7, -39)],
		[(40, 0), (40, 5), (20, 46)],
		[(47, 0), (53, -47)],
		[(38, 0), (38, -48), (24, -42)],
		[(42, 0), (58, 36)],
		[(29, 0), (31, 36), (40, 27)],
		[(28, 0), (33, -12), (39, -15)],
		[(48, 0), (31, -10), (21, -37)],
		[(43, 0), (57, 35)],
		[(42, 0), (58, -29)],
		[(46, 0), (54, -22)],
		[(15, 0), (19, 27), (24, 0), (19, 37), (24, 11)],
		[(30, 0), (32, -7), (18, -17), (20, -13)],
		[(33, 0), (38, -16), (30, 21)],
		[(30, 0), (49, -27), (21, -8)],
		[(39, 0), (61, 30)],
		[(19, 0), (9, 9), (12, 53), (27, -26), (33, -31)],
		[(55, 0), (16, 41), (28, -41)],
		[(38, 0), (35, 14), (26, 7)],
		[(50, 0), (50, -23)],
		[(35, 0), (65, 28)],
		[(30, 0), (5, -9), (13, 22), (12, 23), (10, 0), (13, 16), (17, -25)],
		[(79, 0), (21, 37)],
		[(41, 0), (28, 7), (30, 17)],
	];

	private static readonly int[] BranchAngles = [31, 34, 64, 39, 74, 27, 75, 84, 43, 57, 45, 69, 48, 73, 72, 25, 79, 50, 74, 80, 77];

	private static void ConnectNerveEdges(byte[,] nerves, byte[,] layout)
	{
		int width = nerves.GetLength(0);
		int height = nerves.GetLength(1);
		int Neighbors(int x, int y) => Math.Sign(nerves[x - 1, y]) + Math.Sign(nerves[x + 1, y])
			+ Math.Sign(nerves[x, y - 1]) + Math.Sign(nerves[x, y + 1]);

		// 被膜或空洞夹住的对角无法补格，截短一端并保留断口。
		var trimmed = new HashSet<(int X, int Y)>();
		bool CanBridge(int x, int y) => layout[x, y] == JellyBallHotbedLayout.Jelly && !trimmed.Contains((x, y));
		bool changed;
		do
		{
			changed = false;
			for (int y = 4; y < height - 5; y++)
			{
				for (int x = 4; x < width - 5; x++)
				{
					// 在 2×2 格中只处理恰好互为对角的两个神经格。
					int top = nerves[x, y] != 0 ? x : x + 1;
					int bottom = top == x ? x + 1 : x;
					if (nerves[top, y] == 0 || nerves[bottom, y + 1] == 0 || nerves[bottom, y] != 0 || nerves[top, y + 1] != 0)
					{
						continue;
					}

					bool upperBend = CanBridge(bottom, y);
					bool lowerBend = CanBridge(top, y + 1);
					if (upperBend || lowerBend)
					{
						// 选邻格更少的一侧，避免转角扩成双线；粗细交会处用支脉补格。
						bool useUpper = upperBend && (!lowerBend || Neighbors(bottom, y) < Neighbors(top, y + 1));
						nerves[useUpper ? bottom : top, useUpper ? y : y + 1] = Math.Max(nerves[top, y], nerves[bottom, y + 1]);
					}
					else
					{
						(int X, int Y) end = Neighbors(top, y) < Neighbors(bottom, y + 1) ? (top, y) : (bottom, y + 1);
						nerves[end.X, end.Y] = 0;
						trimmed.Add(end);
					}
					changed = true;
				}
			}
		}
		while (changed);

		for (int x = 4; x < width - 4; x++)
		{
			for (int y = 4; y < height - 4; y++)
			{
				if (nerves[x, y] != 0 && Neighbors(x, y) == 0)
				{
					nerves[x, y] = 0;
				}
			}
		}
	}
}
