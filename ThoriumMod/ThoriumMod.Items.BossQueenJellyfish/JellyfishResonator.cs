using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossQueenJellyfish;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossQueenJellyfish;

public class JellyfishResonator : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 3;
		Sets.SortingPriorityBossSpawns[((ModItem)this).Item.type] = 3;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 1;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.consumable = true;
	}

	public override bool CanUseItem(Player player)
	{
		if ((Main.remixWorld || Main.dayTime) && player.ZoneBeach)
		{
			return !NPC.AnyNPCs(ModContent.NPCType<QueenJellyfish>());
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
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<QueenJellyfish>());
			return true;
		}
		return null;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(275, 4);
		obj.AddIngredient(2626, 1);
		obj.AddIngredient(2625, 1);
		obj.AddTile(26);
		obj.Register();
		Recipe obj2 = ((ModItem)this).CreateRecipe(1);
		obj2.AddIngredient(275, 2);
		obj2.AddIngredient(2438, 1);
		obj2.AddTile(26);
		obj2.Register();
	}
}
