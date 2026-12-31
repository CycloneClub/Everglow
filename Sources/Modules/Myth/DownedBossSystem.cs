using SubworldLibrary;
using Terraria.Localization;
using Terraria.ModLoader.IO;

namespace Everglow.Myth;

public class DownedBossSystem : ModSystem, ICopyWorldData
{
	private const string ProgressKey = "EverglowMythBossProgress";

	public static bool downedTusk = false;
	public static bool downedMoth = false;
	public static bool downedAcytaea = false;
	public static bool downedLanternGhostKing = false;
	public static string TuskName;
	public static string MothName;
	public static string AcyName;

	// 仅在单机往返子世界时保留击败记录。
	void ICopyWorldData.CopyMainWorldData()
	{
		if (Main.netMode == NetmodeID.SinglePlayer)
		{
			int progress = (downedTusk ? 1 : 0) | (downedMoth ? 2 : 0) | (downedAcytaea ? 4 : 0) | (downedLanternGhostKing ? 8 : 0);
			SubworldSystem.CopyWorldData(ProgressKey, progress);
		}
	}

	void ICopyWorldData.ReadCopiedMainWorldData()
	{
		if (Main.netMode != NetmodeID.SinglePlayer)
		{
			return;
		}
		int progress = SubworldSystem.ReadCopiedWorldData<int>(ProgressKey);
		downedTusk |= (progress & 1) != 0;
		downedMoth |= (progress & 2) != 0;
		downedAcytaea |= (progress & 4) != 0;
		downedLanternGhostKing |= (progress & 8) != 0;
	}

	public override void OnWorldLoad()
	{
		if (Language.ActiveCulture.Name == "zh-Hans")
		{
			TuskName = "鲜血獠牙";
			MothName = "腐檀巨蛾";
			AcyName = "雅思塔亚";
		}
		else
		{
			TuskName = "Bloody Tusk";
			MothName = "Corrupt Moth";
			AcyName = "Acytaea";
		}
	}

	public override void ClearWorld()
	{
		downedTusk = false;
		downedMoth = false;
		downedAcytaea = false;
		downedLanternGhostKing = false;
	}

	// We save our data sets using TagCompounds.
	// NOTE: The tag instance provided here is always empty by default.
	public override void LoadWorldData(TagCompound tag)
	{
		downedTusk |= tag.ContainsKey("downedTusk");
		downedMoth |= tag.ContainsKey("downedMoth");
		downedAcytaea |= tag.ContainsKey("downedAcytaea");
		downedLanternGhostKing |= tag.ContainsKey("downedLanternGhostKing") || tag.ContainsKey("DownedLanternGhostKing");
	}

	public override void SaveWorldData(TagCompound tag)
	{
		if (downedTusk)
		{
			tag["downedTusk"] = true;
		}

		if (downedMoth)
		{
			tag["downedMoth"] = true;
		}

		if (downedAcytaea)
		{
			tag["downedAcytaea"] = true;
		}

		if (downedLanternGhostKing)
		{
			tag["downedLanternGhostKing"] = true;
		}
	}
}
