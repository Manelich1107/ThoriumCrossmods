using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;

namespace ThoriumMod.NPCs;

public class CoinBagGold : CoinBagCopper
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModNPC)this).NPC.defense = 40;
		((ModNPC)this).NPC.lifeMax = 1500;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 10, 0, 0);
		dustType = 10;
		addSpeed = 3f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Caverns });
	}

	protected override void DropCoins()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Item.NewItem(((Entity)((ModNPC)this).NPC).GetSource_FromThis((string)null), ((Entity)((ModNPC)this).NPC).Hitbox, 73, 1, false, 0, false, false);
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		spawnMult = (Main.hardMode ? 0.1f : 0f);
		return base.SpawnChance(spawnInfo);
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AncientDrachma>(), 4, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3102, 2, 1, 1));
	}
}
