using System;
using CalamityMod.NPCs.TownNPCs;
using RagnarokMod.Items.HealerItems.Scythes;
using Terraria;
using Terraria.ModLoader;

namespace RagnarokMod.Common.GlobalNPCs;

public class NPCShops : GlobalNPC
{
	public override void ModifyShop(NPCShop shop)
	{
		if (((AbstractNPCShop)shop).NpcType == ModContent.NPCType<Archmage>())
		{
			shop.Add<GlacialHarvester>(Array.Empty<Condition>());
		}
	}
}
