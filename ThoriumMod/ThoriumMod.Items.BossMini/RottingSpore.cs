using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossMini;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossMini;

public class RottingSpore : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 3;
		Sets.SortingPriorityBossSpawns[((ModItem)this).Item.type] = 4;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 50000;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.consumable = true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.ZoneJungle && player.ZoneRockLayerHeight && NPC.downedBoss2)
		{
			return !NPC.AnyNPCs(ModContent.NPCType<CorpseBloom>());
		}
		return false;
	}

	public override bool? UseItem(Player player)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			SoundEngine.PlaySound(ref SoundID.Roar, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<CorpseBloom>());
			return true;
		}
		return null;
	}
}
