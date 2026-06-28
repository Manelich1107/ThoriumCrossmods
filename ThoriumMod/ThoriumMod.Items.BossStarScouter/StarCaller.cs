using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.NPCs.BossStarScouter;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossStarScouter;

public class StarCaller : ModItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 3;
		Sets.SortingPriorityBossSpawns[((ModItem)this).Item.type] = 5;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.maxStack = 9999;
		((ModItem)this).Item.value = 0;
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.useAnimation = 45;
		((ModItem)this).Item.useTime = 45;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.consumable = true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.ZoneSkyHeight)
		{
			return !NPC.AnyNPCs(ModContent.NPCType<StarScouter>());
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
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<StarScouter>());
			return true;
		}
		return null;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddIngredient(117, 10);
		obj.AddIngredient(ModContent.ItemType<StrangeAlienTech>(), 1);
		obj.AddTile(16);
		obj.Register();
	}
}
