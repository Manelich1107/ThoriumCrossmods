using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.NPCs.BossTheGrandThunderBird;
using ThoriumMod.Projectiles;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossTheGrandThunderBird;

[LegacyName(new string[] { "StrongFlareGun" })]
public class GrandFlareGun : ModItem
{
	public override void SetStaticDefaults()
	{
		Sets.SortingPriorityBossSpawns[((ModItem)this).Item.type] = 0;
	}

	public override void SetDefaults()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
		((ModItem)this).Item.rare = 0;
		((ModItem)this).Item.useAnimation = 30;
		((ModItem)this).Item.useTime = 30;
		((ModItem)this).Item.UseSound = SoundID.Item11;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumMod.Projectiles.StormFlare>();
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.useAmmo = ModContent.ItemType<StormFlare>();
	}

	public override Vector2? HoldoutOffset()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Zero;
	}

	public override bool CanUseItem(Player player)
	{
		if ((Main.remixWorld || Main.dayTime) && player.ZoneOverworldHeight && player.ZoneDesert)
		{
			return !NPC.AnyNPCs(ModContent.NPCType<TheGrandThunderBird>());
		}
		return false;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<TheGrandThunderBird>());
		SoundEngine.PlaySound(ref SoundID.Roar, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		return true;
	}

	public override void AddRecipes()
	{
		Recipe obj = ((ModItem)this).CreateRecipe(1);
		obj.AddRecipeGroup(RecipeGroupID.IronBar, 5);
		obj.AddIngredient(ModContent.ItemType<Talon>(), 2);
		obj.AddTile(16);
		obj.Register();
	}
}
