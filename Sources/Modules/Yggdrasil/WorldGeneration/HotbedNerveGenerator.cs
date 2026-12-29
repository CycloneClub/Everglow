using Cell = (int X, int Y);
using Vec = System.Numerics.Vector2;

namespace Everglow.Yggdrasil.WorldGeneration;

internal sealed partial class HotbedNerveGenerator
{
	private const float Degrees = MathF.PI / 180;
	// 修边补出的格子也属于主脉，但不参与分支选根。
	private const int TrunkBridge = int.MaxValue;
	private readonly byte[,] layout;
	private readonly int width;
	private readonly int height;
	private readonly int surface;
	private readonly float scale;
	private readonly int[,] owner;
	private readonly List<List<Cell>> trunks = [];
	private readonly List<Cell> forks = [];
	private readonly int[] density = new int[3];
	private readonly bool hasTissue;
	private readonly float tissueCenter;
	private readonly int seed;
	private long trunkMoment;
	private Random random;
	private bool mirror;

	public HotbedNerveGenerator(byte[,] layout, int seed)
	{
		ArgumentNullException.ThrowIfNull(layout);
		this.layout = layout;
		this.seed = seed;
		random = new Random(seed);
		width = layout.GetLength(0);
		height = layout.GetLength(1);
		scale = width / 330f;
		owner = new int[width, height];
		surface = height;
		for (int y = 4; y < height - 4 && y < surface; y++)
		{
			for (int x = 4; x < width - 4; x++)
			{
				if (layout[x, y] == JellyBallHotbedLayout.Nutrition)
				{
					surface = y;
					break;
				}
			}
		}
		if (surface == height)
		{
			surface = (int)(height * 0.85f);
		}
		long sumX = 0;
		int count = 0;
		for (int y = Math.Max(4, surface - (int)(150 * scale)); y < height - 4; y++)
		{
			for (int x = 4; x < width - 4; x++)
			{
				if (layout[x, y] == JellyBallHotbedLayout.Jelly)
				{
					sumX += x;
					count++;
				}
			}
		}
		hasTissue = count > 0;
		tissueCenter = hasTissue ? (float)sumX / count : 0;
	}

	public byte[,] Generate()
	{
		var overlay = new byte[width, height];
		if (width < 12 || height < 12 || !hasTissue)
		{
			return overlay;
		}
		for (int attempt = 0; attempt < 4; attempt++)
		{
			Array.Clear(owner);
			Array.Clear(density);
			trunkMoment = 0;
			trunks.Clear();
			forks.Clear();
			mirror = random.Next(2) == 0;
			PlaceTrunk(1, false);
			PlaceTrunk(0, false);
			PlaceTrunk(2, false);
			PlaceTrunk(0, true);
			PlaceTrunk(2, true);
			AddFork(0);
			AddFork(2);
			if (density[0] < (int)(535 * scale) * 0.72f)
			{
				PlaceTrunk(0, true);
			}
			if (density[2] < (int)(420 * scale) * 0.72f)
			{
				PlaceTrunk(2, true);
			}
			if (JoinTrunks(attempt == 3))
			{
				break;
			}
		}
		ConnectTrunkEdges();
		random = new Random(seed ^ 0x73824bf1);
		GrowBranches();
		for (int x = 4; x < width - 4; x++)
		{
			for (int y = 4; y < height - 4; y++)
			{
				overlay[x, y] = owner[x, y] switch { > 0 => 1, < 0 => 2, _ => 0 };
			}
		}
		return overlay;
	}

	private static Vec Position(Cell p) => new(p.X, p.Y);

	private static Cell Rounded(Vec p) => ((int)MathF.Round(p.X), (int)MathF.Round(p.Y));

	private static Vec Direction(float angle) => new(MathF.Cos(angle), MathF.Sin(angle));

	private float Range(float min, float max) => min + random.NextSingle() * (max - min);

	private int Sign() => random.Next(2) == 0 ? -1 : 1;

	private int Zone(int y) => y < surface - 15 * scale ? 0 : y < surface + (height - 10 - surface) * 0.25f ? 1 : 2;

	private bool Jelly(Cell p) => p.X >= 4 && p.X < width - 4 && p.Y >= 4 && p.Y < height - 4 && layout[p.X, p.Y] == JellyBallHotbedLayout.Jelly;

	private bool Near(Cell p, int radius, int except = 0)
	{
		for (int x = p.X - radius; x <= p.X + radius; x++)
		{
			for (int y = p.Y - radius; y <= p.Y + radius; y++)
			{
				if (owner[x, y] != 0 && owner[x, y] != except)
				{
					return true;
				}
			}
		}
		return false;
	}

	private List<Vec> Extend(Vec start, float angle, int steps)
	{
		List<Vec> knots = [start];
		float turn = 0;
		for (int i = 0; i < steps; i++)
		{
			knots.Add(knots[^1] + Direction(angle + turn) * (Range(7, 18) * scale));
			int sign = Math.Abs(turn) > 0.9f ? -Math.Sign(turn) : Sign();
			turn = Math.Clamp(turn + sign * Range(0.38f, 1.08f), -1.28f, 1.28f);
		}
		return knots;
	}

	// 对角步按穿越格边的先后顺序落格，弯头也只有一格宽。
	private static List<Cell> Rasterize(List<Vec> knots)
	{
		List<Cell> cells = [Rounded(knots[0])];
		var previous = knots[0];
		for (int i = 0; i + 1 < knots.Count; i++)
		{
			var a = knots[Math.Max(0, i - 1)];
			var b = knots[i];
			var c = knots[i + 1];
			var d = knots[Math.Min(knots.Count - 1, i + 2)];
			int steps = Math.Max(4, (int)MathF.Ceiling(Vec.Distance(b, c) * 5));
			for (int j = 1; j <= steps; j++)
			{
				float t = j / (float)steps;
				var point = b + 0.5f * t * ((c - a) + t * ((2 * a - 5 * b + 4 * c - d) + t * (3 * (b - c) + d - a)));
				var next = Rounded(point);
				var last = cells[^1];
				if (next != last)
				{
					if (next.X != last.X && next.Y != last.Y)
					{
						float tx = ((next.X + last.X) * 0.5f - previous.X) / (point.X - previous.X);
						float ty = ((next.Y + last.Y) * 0.5f - previous.Y) / (point.Y - previous.Y);
						cells.Add(tx < ty ? (next.X, last.Y) : (last.X, next.Y));
					}
					cells.Add(next);
				}
				previous = point;
			}
		}
		return cells;
	}

	private void PlaceTrunk(int zone, bool far)
	{
		TrunkCandidate best = null;
		for (int attempt = 0; attempt < 180; attempt++)
		{
			float x = zone switch
			{
				1 => Range(42, 80),
				0 => far ? Range(153, 226) : Range(99, 144),
				_ => far ? Range(159, 231) : Range(82, 150),
			};
			float y = zone switch
			{
				0 => surface + (far ? Range(-74, -30) : Range(-105, -51)) * scale,
				1 => surface + Range(-21, 16) * scale,
				_ => surface + Range(0.40f, 0.84f) * (height - 10 - surface),
			};
			var anchor = new Vec((mirror ? 330 - x : x) * scale, y);
			float angle = zone == 2 ? Range(0.2f, 1.75f) : Range(0.80f, 2.25f);
			if (Sign() < 0)
			{
				angle = MathF.PI - angle;
			}
			var knots = Extend(anchor, angle + MathF.PI, 5);
			knots.Reverse();
			knots.AddRange(Extend(anchor, angle, 6).Skip(1));
			Evaluate(Rasterize(knots), zone, 0, anchor, ref best);
		}
		if (best != null)
		{
			PaintCandidate(best);
		}
	}

	private void AddFork(int zone)
	{
		var roots = trunks.SelectMany(line => Anchors(line, zone)).ToArray();
		if (roots.Length == 0)
		{
			return;
		}
		TrunkCandidate best = null;
		for (int i = 0; i < 150; i++)
		{
			var root = roots[random.Next(roots.Length)];
			float angle = root.Angle + (Sign() < 0 ? MathF.PI : 0) + Sign() * Range(0.52f, 1.10f);
			Evaluate(Rasterize(Extend(Position(root.Cell), angle, 6)), zone, root.Owner, Position(root.Cell), ref best);
		}
		if (best != null)
		{
			forks.Add(best.Line[best.Start]);
			PaintCandidate(best);
		}
	}

	private readonly record struct Anchor(Cell Cell, float Angle, int Owner);

	private IEnumerable<Anchor> Anchors(List<Cell> stroke, int zone = -1)
	{
		for (int j = 6; j < stroke.Count - 6; j += 3)
		{
			var p = stroke[j];
			if (!Jelly(p) || owner[p.X, p.Y] is 0 or TrunkBridge || (zone >= 0 && Zone(p.Y) != zone))
			{
				continue;
			}
			int id = owner[p.X, p.Y];
			var a = stroke[j - 4];
			var b = stroke[j + 4];
			if (!Jelly(a) || !Jelly(b) || owner[a.X, a.Y] != id || owner[b.X, b.Y] != id || a == b)
			{
				continue;
			}
			if (!forks.Any(f => Vec.DistanceSquared(Position(f), Position(p)) < 36))
			{
				yield return new(p, MathF.Atan2(b.Y - a.Y, b.X - a.X), id);
			}
		}
	}

	private bool[] Visibility(List<Cell> line, int parent)
	{
		var visible = new bool[line.Count];
		for (int i = 0; i < line.Count; i++)
		{
			var p = line[i];
			visible[i] = p.Y >= surface - 166 * scale && Jelly(p) && !Near(p, 1, i < 7 ? parent : 0);
		}
		for (int i = 0; i < line.Count;)
		{
			int j = i + 1;
			while (j < line.Count && visible[j] == visible[i])
			{
				j++;
			}
			if (visible[i] && j - i < 3)
			{
				Array.Fill(visible, false, i, j - i);
			}
			i = j;
		}
		return visible;
	}

	private static float Alignment(Vec a, Vec b) => Vec.Dot(a, b) / Math.Max(0.01f, a.Length() * b.Length());

	private sealed record TrunkCandidate(List<Cell> Line, bool[] Visible, int Start, int End, float Score);

	// 先生成整笔，短缺口两端切线与缺口方向相符时才保留对岸的延续段。
	private void Evaluate(List<Cell> line, int zone, int parent, Vec anchor, ref TrunkCandidate best)
	{
		var visible = Visibility(line, parent);
		int start = -1, previous = -1, gaps = 0, inZone = 0, length = 0;
		long moment = 0;
		float anchorDistance = float.MaxValue;
		for (int i = 0; i <= line.Count; i++)
		{
			if (i < line.Count && !visible[i])
			{
				continue;
			}
			bool split = i == line.Count;
			if (!split && previous >= 0 && i > previous + 1)
			{
				var gap = Position(line[i]) - Position(line[previous]);
				var into = Position(line[previous]) - Position(line[Math.Max(start, previous - 5)]);
				var away = Position(line[Math.Min(i + 5, line.Count - 1)]) - Position(line[i]);
				split = i - previous > 10 * scale || Alignment(into, gap) < 0.76f || Alignment(away, gap) < 0.76f;
				gaps++;
			}
			if (split && start >= 0)
			{
				var span = Vec.Abs(Position(line[previous]) - Position(line[start]));
				bool oriented = zone == 2 || parent != 0 || (span.Y >= 28 * scale && span.X < 1.6f * span.Y);
				if (oriented && length >= (parent == 0 ? 38 : 24) * scale && inZone > length * 0.43f
					&& anchorDistance < 19 * scale && (parent == 0 || start == 0))
				{
					float score = (Math.Min(154 * scale, length) + Math.Min(2, gaps) * 12) * Range(0.8f, 1.12f);
					int total = density[0] + density[1] + density[2];
					if (total > 0 && Math.Abs((float)trunkMoment / total - tissueCenter) > width * 0.038f)
					{
						float offset = Math.Abs((float)(trunkMoment + moment) / (total + length) - tissueCenter);
						score *= 1 - Math.Min(0.24f, offset / width);
					}
					if (best == null || score > best.Score)
					{
						best = new(line, visible, start, previous, score);
					}
				}
				if (parent != 0)
				{
					break;
				}
				start = -1;
			}
			if (i == line.Count)
			{
				break;
			}
			if (start < 0)
			{
				start = i;
				gaps = inZone = length = 0;
				moment = 0;
				anchorDistance = float.MaxValue;
			}
			previous = i;
			length++;
			moment += line[i].X;
			inZone += Zone(line[i].Y) == zone ? 1 : 0;
			anchorDistance = Math.Min(anchorDistance, Vec.Distance(anchor, Position(line[i])));
		}
	}

	private void PaintCandidate(TrunkCandidate candidate)
	{
		var line = candidate.Line.GetRange(candidate.Start, candidate.End - candidate.Start + 1);
		var visible = candidate.Visible.AsSpan(candidate.Start, line.Count);
		// 进入已接受的短缺口：旁边有一条线本身不构成遮挡，只有实际交叉时才藏起后方笔画。
		for (int i = 0; i < line.Count;)
		{
			if (visible[i])
			{
				i++;
				continue;
			}
			int end = i;
			bool crossed = false;
			while (end < line.Count && !visible[end])
			{
				var p = line[end++];
				crossed |= Jelly(p) && owner[p.X, p.Y] != 0;
			}
			if (!crossed)
			{
				visible[i..end].Fill(true);
			}
			i = end;
		}
		PaintTrunk(line, visible);
	}

	private void PaintTrunk(List<Cell> line, ReadOnlySpan<bool> visible = default)
	{
		trunks.Add(line);
		for (int i = 0; i < line.Count; i++)
		{
			var p = line[i];
			if ((visible.IsEmpty || visible[i]) && Jelly(p) && owner[p.X, p.Y] == 0)
			{
				owner[p.X, p.Y] = trunks.Count;
				density[Zone(p.Y)]++;
				trunkMoment += p.X;
			}
		}
	}

	private readonly record struct Contact(Cell Cell, Vec Tangent, int Stroke, bool End);

	private bool JoinTrunks(bool keepLargest)
	{
		if (trunks.Count == 0)
		{
			return keepLargest;
		}
		var group = Enumerable.Range(0, trunks.Count + 1).ToArray();
		int Root(int i)
		{
			while (group[i] != i)
			{
				i = group[i];
			}
			return i;
		}
		var contacts = new List<Contact>();
		for (int id = 1; id < group.Length; id++)
		{
			var line = trunks[id - 1];
			var first = line[0];
			int parent = owner[first.X, first.Y];
			if (parent > 0 && parent != id)
			{
				group[id] = Root(parent);
			}
			for (int j = 0; j < line.Count; j++)
			{
				bool end = j == 0 || j == line.Count - 1;
				if (!end && (j % 5 != 0 || j < 8 || j > line.Count - 9))
				{
					continue;
				}
				var p = line[j];
				int lo = Math.Max(0, j - 5), hi = Math.Min(line.Count - 1, j + 5);
				var tangent = Position(line[hi]) - Position(line[lo]);
				if (tangent.LengthSquared() < 4 || !Jelly(p) || owner[p.X, p.Y] != id
					|| !Jelly(line[lo]) || !Jelly(line[hi]))
				{
					continue;
				}
				contacts.Add(new(p, Vec.Normalize(tangent) * (j == 0 ? -1 : 1), id, end));
			}
		}
		var pairs = new List<(float Cost, Contact A, Contact B)>();
		for (int j = 1; j < contacts.Count; j++)
		{
			var b = contacts[j];
			for (int i = 0; i < j; i++)
			{
				var a = contacts[i];
				if (Root(a.Stroke) == Root(b.Stroke))
				{
					continue;
				}
				var delta = Position(b.Cell) - Position(a.Cell);
				float d = delta.Length();
				if (d < 3 || d > 95 * scale)
				{
					continue;
				}
				float da = Vec.Dot(a.Tangent, delta / d), db = Vec.Dot(b.Tangent, -delta / d);
				if ((a.End && da < -0.32f) || (b.End && db < -0.32f)
					|| (!a.End && !b.End && (d < 10 || Math.Abs(da) > 0.95f || Math.Abs(db) > 0.95f)))
				{
					continue;
				}
				pairs.Add((d + (a.End ? 9 * (1 - da) : 22) + (b.End ? 9 * (1 - db) : 22), a, b));
			}
		}
		var used = new List<Cell>();
		foreach (var (_, a, b) in pairs.OrderBy(pair => pair.Cost))
		{
			if (Root(a.Stroke) == Root(b.Stroke) || used.Any(p => Vec.Distance(Position(p), Position(a.Cell)) < 9 || Vec.Distance(Position(p), Position(b.Cell)) < 9))
			{
				continue;
			}
			var line = MakeJoin(a, b);
			if (line == null)
			{
				continue;
			}
			PaintTrunk(line);
			used.Add(a.Cell);
			used.Add(b.Cell);
			group[Root(b.Stroke)] = Root(a.Stroke);
		}
		var groups = Enumerable.Range(1, group.Length - 1).GroupBy(Root).ToArray();
		if (groups.Length == 1)
		{
			return true;
		}
		if (!keepLargest)
		{
			return false;
		}
		// 极碎地形仅保留面积最大的已接续骨架；连接段也随两端所属的组一起裁撤。
		var keep = groups.MaxBy(g => g.Sum(id => trunks[id - 1].Count)).Key;
		var retained = new List<List<Cell>>();
		for (int i = 0; i < trunks.Count; i++)
		{
			var p = trunks[i][0];
			int id = i + 1 < group.Length ? i + 1 : owner[p.X, p.Y];
			if (id > 0 && id < group.Length && Root(id) == keep)
			{
				retained.Add(trunks[i]);
			}
			else
			{
				foreach (var cell in trunks[i])
				{
					if (Jelly(cell) && owner[cell.X, cell.Y] == i + 1)
					{
						owner[cell.X, cell.Y] = 0;
					}
				}
			}
		}
		trunks.Clear();
		trunks.AddRange(retained);
		return true;
	}

	private List<Cell> MakeJoin(Contact a, Contact b)
	{
		var from = Position(a.Cell);
		var to = Position(b.Cell);
		float d = Vec.Distance(from, to);
		var chord = (to - from) / d;
		float da = Vec.Dot(a.Tangent, chord), db = Vec.Dot(b.Tangent, -chord);
		bool fork = a.End && b.End && d > 14 * scale && Math.Min(da, db) < 0.56f;
		bool atA = fork && da < db;
		Vec Tangent(Contact c, Vec toward, float dot) => c.End ? c.Tangent : Vec.Normalize(0.55f * toward + 0.45f * c.Tangent * (dot < 0 ? -1 : 1));
		float reach = Math.Min(14 * scale, 0.3f * d);
		var p1 = from + reach * (atA ? chord : Tangent(a, chord, da));
		var p2 = to + reach * (fork && !atA ? -chord : Tangent(b, -chord, db));
		var controls = new List<Vec>();
		int steps = Math.Max(4, (int)MathF.Ceiling(d / 5));
		for (int i = 0; i <= steps; i++)
		{
			float t = i / (float)steps, s = 1 - t;
			controls.Add(s * s * s * from + 3 * s * s * t * p1 + 3 * s * t * t * p2 + t * t * t * to);
		}
		var line = Rasterize(controls);
		foreach (var p in line)
		{
			if (!Jelly(p) || (Vec.Distance(Position(p), from) > 4 && Vec.Distance(Position(p), to) > 4 && Near(p, 1)))
			{
				return null;
			}
		}
		if (fork)
		{
			if (atA)
			{
				line.Reverse();
			}
			var node = Position(line[^1]);
			float heading = MathF.Atan2(chord.Y, chord.X) + (atA ? MathF.PI : 0);
			foreach (float curl in new[] { -0.5f, 0.5f, -0.9f, 0.9f })
			{
				var middle = node + 11 * scale * Direction(heading);
				var end = middle + 15 * scale * Direction(heading + curl);
				var arm = Rasterize([node, middle, end]);
				if (arm.All(p => Jelly(p) && (Vec.Distance(Position(p), node) <= 4 || !Near(p, 1))))
				{
					forks.Add(line[^1]);
					line.AddRange(arm.Skip(1));
					return line;
				}
			}
			return null;
		}
		return line;
	}

	private sealed record Branch(List<Cell> Cells, Cell Root, float Length);

	private Branch TraceBranch(Anchor anchor, float length, bool secondary)
	{
		float angle = anchor.Angle + (secondary || Sign() > 0 ? 0 : MathF.PI) + Sign() * BranchAngles[random.Next(BranchAngles.Length)] * Degrees;
		float size = length * Range(0.90f, 1.16f);
		int curl = Sign();
		List<Vec> controls = [Position(anchor.Cell)];
		foreach (var (fraction, turn) in BranchShapes[random.Next(BranchShapes.Length)])
		{
			angle += curl * turn * Degrees * Range(0.88f, 1.12f);
			controls.Add(controls[^1] + size * fraction * 0.01f * Range(0.88f, 1.12f) * Direction(angle));
		}
		var root = anchor.Cell;
		var cells = new List<Cell>();
		foreach (var p in Rasterize(controls).Skip(1))
		{
			if (!Jelly(p))
			{
				break;
			}
			if (cells.Count == 0 && owner[p.X, p.Y] == anchor.Owner && Vec.Distance(Position(p), Position(anchor.Cell)) <= 3)
			{
				root = p;
				continue;
			}
			int except = Vec.Distance(Position(p), Position(root)) <= 5 ? anchor.Owner : 0;
			if (owner[p.X, p.Y] != 0 || cells.Contains(p) || Near(p, 2, except))
			{
				break;
			}
			cells.Add(p);
		}
		if (cells.Count < Math.Max(8, 11 * scale))
		{
			return null;
		}
		float arc = 0;
		var previous = root;
		for (int i = 3; i < cells.Count; i += 4)
		{
			arc += Vec.Distance(Position(previous), Position(cells[i]));
			previous = cells[i];
		}
		arc += Vec.Distance(Position(previous), Position(cells[^1]));
		return arc >= length * 0.66f ? new(cells, root, arc) : null;
	}

	private void GrowBranches()
	{
		var anchors = trunks.SelectMany(line => Anchors(line)).ToArray();
		if (anchors.Length == 0)
		{
			return;
		}
		const int pitch = 4;
		var directions = new ushort[(width + pitch - 1) / pitch, (height + pitch - 1) / pitch];
		var branches = new List<Branch>();
		var quadrants = new int[4];
		var target = new float[4];
		int Quadrant(Cell p) => (p.X < tissueCenter ? 0 : 1) + (Zone(p.Y) == 2 ? 2 : 0);
		int mainCount = 0;
		foreach (var line in trunks)
		{
			MarkDirections(line, 12);
		}
		for (int x = 4; x < width - 4; x++)
		{
			for (int y = 4; y < height - 4; y++)
			{
				if (owner[x, y] > 0)
				{
					target[Quadrant((x, y))]++;
					mainCount++;
				}
			}
		}
		for (int q = 0; q < 4; q += 2)
		{
			float mean = (target[q] + target[q + 1]) / 2;
			target[q] = 0.75f * target[q] + 0.25f * mean;
			target[q + 1] = 0.75f * target[q + 1] + 0.25f * mean;
		}

		static int Bin(Cell a, Cell b) => ((int)MathF.Round(MathF.Atan2(b.Y - a.Y, b.X - a.X) * 12 / MathF.PI) + 24) % 12;

		void MarkDirections(List<Cell> cells, int radius)
		{
			for (int i = 3; i < cells.Count - 3; i += 3)
			{
				var p = cells[i];
				if (!Jelly(p) || owner[p.X, p.Y] == 0)
				{
					continue;
				}
				int bin = Bin(cells[i - 3], cells[i + 3]);
				ushort mask = (ushort)((1 << bin) | (1 << ((bin + 1) % 12)) | (1 << ((bin + 11) % 12)));
				for (int x = Math.Max(0, (p.X - radius) / pitch); x <= Math.Min(directions.GetLength(0) - 1, (p.X + radius) / pitch); x++)
				{
					for (int y = Math.Max(0, (p.Y - radius) / pitch); y <= Math.Min(directions.GetLength(1) - 1, (p.Y + radius) / pitch); y++)
					{
						float dx = x * pitch + 2 - p.X, dy = y * pitch + 2 - p.Y;
						if (dx * dx + dy * dy <= radius * radius)
						{
							directions[x, y] |= mask;
						}
					}
				}
			}
		}

		bool TracksNeighbor(List<Cell> cells)
		{
			int run = 0, aligned = 0, samples = 0;
			for (int j = 8; j < cells.Count - 4; j += 3)
			{
				var p = cells[j];
				int mask = 1 << Bin(cells[j - 4], cells[j + 4]);
				bool parallel = (directions[p.X / pitch, p.Y / pitch] & mask) != 0;
				run = parallel ? run + 1 : 0;
				aligned += parallel ? 1 : 0;
				samples++;
				if (run >= 4)
				{
					return true;
				}
			}
			return aligned > samples * 0.40f;
		}

		Branch GrowOne(IEnumerable<Anchor> pool, float length, bool secondary)
		{
			float spacing = (secondary ? 8 : 13) * scale;
			var available = pool.Where(a => !branches.Any(b => Vec.DistanceSquared(Position(a.Cell), Position(b.Root)) < spacing * spacing)).ToArray();
			if (available.Length == 0)
			{
				return null;
			}
			Branch best = null;
			float bestScore = 0;
			for (int attempt = 0; attempt < (secondary ? 130 : 270); attempt++)
			{
				var anchor = available[random.Next(available.Length)];
				var candidate = TraceBranch(anchor, length, secondary);
				if (candidate == null)
				{
					continue;
				}
				var (cells, root, arc) = candidate;
				var chord = Position(cells[^1]) - Position(root);
				float span = chord.Length();
				if (span < Math.Max(6, length * 0.43f) || TracksNeighbor(cells))
				{
					continue;
				}
				if (branches.Any(b => Vec.Distance(Position(b.Root), Position(root)) < 40 * scale && !b.Cells.Contains(root)
					&& Math.Abs(Alignment(chord, Position(b.Cells[^1]) - Position(b.Root))) > 0.92f))
				{
					continue;
				}
				float bow = 0, need = 0;
				if (Zone(root.Y) == 2 && Math.Abs(chord.Y) < Math.Abs(chord.X) * 0.62f && !TurnsIntoBasin(cells, Math.Min(16 * scale, length * 0.55f)))
				{
					continue;
				}
				foreach (var p in cells)
				{
					var v = Position(p) - Position(root);
					bow = Math.Max(bow, Math.Abs(chord.X * v.Y - chord.Y * v.X) / span);
					int q = Quadrant(p);
					need += Math.Clamp((target[q] - quadrants[q]) / Math.Max(65, target[q]), -0.8f, 1);
				}
				float fit = 1 - Math.Min(1, Math.Abs(arc - length) / length);
				float score = (24 * fit + Math.Min(6, bow) * 1.2f) * (1 + 0.43f * need / cells.Count) * Range(0.9f, 1.1f);
				if (score > bestScore && HasCleanContact(cells))
				{
					best = candidate;
					bestScore = score;
				}
			}
			if (best != null)
			{
				branches.Add(best);
				foreach (var p in best.Cells)
				{
					owner[p.X, p.Y] = -branches.Count;
					quadrants[Quadrant(p)]++;
				}
				MarkDirections(best.Cells, 20);
			}
			return best;
		}

		static bool TurnsIntoBasin(List<Cell> cells, float minimumRun)
		{
			int steep = 0;
			for (int j = 0; j + 6 < cells.Count; j += 4)
			{
				var delta = Vec.Abs(Position(cells[j + 6]) - Position(cells[j]));
				steep = delta.Y >= delta.X ? steep + 4 : 0;
				if (steep >= minimumRun)
				{
					return true;
				}
			}
			return false;
		}

		bool HasCleanContact(List<Cell> cells)
		{
			var added = cells.ToHashSet();
			bool Occupied(int x, int y) => owner[x, y] != 0 || added.Contains((x, y));
			foreach (var (x, y) in cells)
			{
				for (int dx = -1; dx <= 1; dx += 2)
				{
					for (int dy = -1; dy <= 1; dy += 2)
					{
						if (Occupied(x + dx, y + dy) && !Occupied(x + dx, y) && !Occupied(x, y + dy))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		bool hasDaughter = false;
		var mothers = new List<Branch>();
		for (int round = 0; round < 9 && quadrants.Sum() < mainCount; round++)
		{
			float[] lengths = [Range(13, 24), Range(25, 44), Range(46, 70)];
			random.Shuffle(lengths);
			foreach (float length in lengths)
			{
				var mother = GrowOne(anchors, length * scale, false);
				if (mother != null && mother.Length > 31 * scale && mothers.Count < 7)
				{
					mothers.Add(mother);
					if (random.NextSingle() < 0.8f && GrowOne(Anchors(mother.Cells), Math.Clamp(mother.Length * Range(0.28f, 0.57f), 10 * scale, 33 * scale), true) != null)
					{
						hasDaughter = true;
					}
				}
			}
		}
		if (!hasDaughter)
		{
			foreach (var mother in mothers.OrderByDescending(b => b.Length))
			{
				if (GrowOne(Anchors(mother.Cells), Range(13, 20) * scale, true) != null)
				{
					break;
				}
			}
		}
	}
}
