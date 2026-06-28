using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Biomes.Depths;
using ThoriumMod.Buffs;
using ThoriumMod.NPCs.BossForgottenOne;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossForgottenOne;

public class AbyssalShadow : ModItem
{
	public override void SetStaticDefaults()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		Sets.AnimatesAsSoul[((ModItem)this).Item.type] = true;
		Main.RegisterItemAnimation(((ModItem)this).Item.type, (DrawAnimation)new DrawAnimationVertical(6, 4, false));
		((ModItem)this).Item.ResearchUnlockCount = 0;
		Sets.ItemNoGravity[((ModItem)this).Item.type] = true;
		Sets.IsAPickup[((ModItem)this).Item.type] = true;
		Sets.ItemsThatShouldNotBeInInventory[((ModItem)this).Item.type] = true;
		Sets.ItemSpawnDecaySpeed[((ModItem)this).Item.type] = 4;
		Sets.IgnoresEncumberingStone[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.alpha = 100;
	}

	public override bool ItemSpace(Player player)
	{
		return true;
	}

	public override bool CanPickup(Player player)
	{
		return true;
	}

	public override bool OnPickup(Player player)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (ForgottenOne.AnyForgottenOneAlive())
		{
			return false;
		}
		int shadow1 = ModContent.BuffType<AbyssalShadowBuff>();
		int shadow2 = ModContent.BuffType<AbyssalShadowBuff2>();
		if (player.HasBuff(shadow2) && player.InModBiome<DepthsBiome>())
		{
			player.ClearBuff(shadow2);
			player.AddBuff(ModContent.BuffType<AbyssalShadowBuff3>(), 120, true, false);
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<ForgottenOne>());
		}
		else if (player.HasBuff(shadow1))
		{
			player.ClearBuff(shadow1);
			player.AddBuff(shadow2, 9000000, true, false);
		}
		else
		{
			player.AddBuff(shadow1, 9000000, true, false);
		}
		SoundEngine.PlaySound(ref SoundID.NPCDeath6, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
		return false;
	}
}
