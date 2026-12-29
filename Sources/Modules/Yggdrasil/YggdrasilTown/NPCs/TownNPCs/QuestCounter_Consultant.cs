using Everglow.Commons.Mechanics.Quest.Core.Dialogue;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Items.Armors.Valiant;
using Everglow.Yggdrasil.YggdrasilTown.Items.Miscs;
using Everglow.Yggdrasil.YggdrasilTown.Items.PermanentBoosters;
using Everglow.Yggdrasil.YggdrasilTown.Items.Tools;
using Terraria.Localization;

namespace Everglow.Yggdrasil.YggdrasilTown.NPCs.TownNPCs;

[AutoloadHead]
public class QuestCounter_Consultant : ModNPC
{
	public Point TilePos;

	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.TownNPCs;

	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 1;
	}

	public override void SetDefaults()
	{
		SpawnModBiomes = [ModContent.GetInstance<YggdrasilTownBiome>().Type];
		NPC.width = 38;
		NPC.height = 32;
		NPC.townNPC = true;
		NPC.defense = 100;
		NPC.lifeMax = 250;
		NPC.aiStyle = NPCAIStyleID.Passive;
		NPC.noTileCollide = true;
	}

	public override void AI()
	{
		if (TilePos == default)
		{
			NPC.active = false;
		}
		NPC.Center = TilePos.ToWorldCoordinates() + new Vector2(170, 66);
		NPC.velocity *= 0;
		NPC.noTileCollide = true;
		NPC.noGravity = true;
		int playerIndex = Player.FindClosest(NPC.position, NPC.width, NPC.height);
		if (playerIndex >= 0)
		{
			Player player = Main.player[playerIndex];
			if (player.Center.X < NPC.Center.X)
			{
				NPC.spriteDirection = -1;
			}
			if (player.Center.X > NPC.Center.X)
			{
				NPC.spriteDirection = 1;
			}
		}
	}

	public override void ChatBubblePosition(ref Vector2 position, ref SpriteEffects spriteEffects)
	{
		position.Y += 16;
	}

	public override void EmoteBubblePosition(ref Vector2 position, ref SpriteEffects spriteEffects)
	{
		position.Y += 16;
	}

	public override string GetChat() => this.GetLocalizedValue("Greeting");

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		if (QuestChat.OnChatButtonClicked(NPC, firstButton))
		{
			return;
		}
		if (firstButton)
		{
			shopName = "Yggdrasil Town Union Shop";
		}
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = Language.GetTextValue("LegacyInterface.28");
		QuestChat.SetChatButton(NPC, ref button2);
	}

	public override void AddShops()
	{
		NPCShop shop = new NPCShop(Type, "Yggdrasil Town Union Shop");
		shop.Add<AntiHeavenSicknessPill>();
		shop.Add<YggdrasilTownAccessCard>();
		shop.Add<YggdrasilPlayerRoomDoorKey>();
		shop.Add(new Item(ModContent.ItemType<ClimbingPickaxe>()) { shopCustomPrice = Item.buyPrice(gold: 2) });
		shop.Add(new Item(ModContent.ItemType<ValiantHelmet>()) { shopCustomPrice = Item.buyPrice(gold: 5) });
		shop.Add(new Item(ModContent.ItemType<ValiantBreastplate>()) { shopCustomPrice = Item.buyPrice(gold: 10) });
		shop.Add(new Item(ModContent.ItemType<ValiantLeggings>()) { shopCustomPrice = Item.buyPrice(gold: 5) });
		shop.Register();
	}
}
