using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossForgottenOne;

public class AbyssalShadow2 : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		Sets.SortingPriorityBossSpawns[((ModItem)this).Item.type] = 11;
		Sets.ItemNoGravity[((ModItem)this).Item.type] = true;
		Sets.AnimatesAsSoul[((ModItem)this).Item.type] = true;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(6, 4, false));
		((ModItem)this).Item.ResearchUnlockCount = 3;
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.alpha = 100;
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.consumable = true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.InModBiome<DepthsBiome>())
		{
			return !ForgottenOne.AnyForgottenOneAlive(sameTickIgnore: false);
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
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<ForgottenOne>());
			return true;
		}
		return null;
	}
}
