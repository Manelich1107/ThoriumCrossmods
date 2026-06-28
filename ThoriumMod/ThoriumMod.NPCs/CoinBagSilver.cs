using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;

namespace ThoriumMod.NPCs;

public class CoinBagSilver : CoinBagCopper
{
	public override void SetStaticDefaults()
	{
		base.SetStaticDefaults();
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		((ModNPC)this).NPC.defense = 5;
		((ModNPC)this).NPC.lifeMax = 350;
		((ModNPC)this).NPC.value = Item.buyPrice(0, 0, 20, 0);
		dustType = 30;
		addSpeed = 1.5f;
		spawnMult = 0.45f;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Caverns });
	}

	protected override void DropCoins()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Item.NewItem(((Entity)((ModNPC)this).NPC).GetSource_FromThis((string)null), ((Entity)((ModNPC)this).NPC).Hitbox, 72, Main.rand.Next(10, 21), false, 0, false, false);
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<AncientDrachma>(), 10, 1, 1));
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(3102, 4, 1, 1));
	}
}
