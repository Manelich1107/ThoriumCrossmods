using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Pet;
using ThoriumMod.Core.Handlers.PetPreviewHandler;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Pets;
using ThoriumMod.Rarities;

namespace ThoriumMod.Items.Donate;

public class SimpleBroom : PetItemBase
{
	public override void SetStaticDefaults()
	{
		PetPreviewSystem.ForceProjs(((ModItem)this).Item.type, Gen);
	}

	private static int[] Gen(Player player, Item item)
	{
		int maid1 = ModContent.ProjectileType<Maid1>();
		int maid2 = ModContent.ProjectileType<Maid2>();
		return new int[1] { Utils.NextBool(Main.rand) ? maid1 : maid2 };
	}

	public override void SetDefaults()
	{
		((ModItem)this).Item.DefaultToVanitypet(ModContent.ProjectileType<DummyDamage>(), ModContent.BuffType<MaidBuff>());
		((ModItem)this).Item.rare = DonatorRarity.Get(3);
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 10, 0);
	}

	public override void AddRecipes()
	{
		Recipe donatorRecipe = ThoriumItem.GetDonatorRecipe(() => ThoriumConfigServer.Instance.donatorOther.toggleSimpleBroom, ((ModItem)this).Type);
		donatorRecipe.AddRecipeGroup(RecipeGroupID.Wood, 10);
		donatorRecipe.AddIngredient(1727, 15);
		donatorRecipe.AddTile(16);
		donatorRecipe.Register();
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		int maid1 = ModContent.ProjectileType<Maid1>();
		int maid2 = ModContent.ProjectileType<Maid2>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile proj = Main.projectile[i];
			if (((Entity)proj).active && proj.owner == ((Entity)player).whoAmI && (proj.type == maid1 || proj.type == maid2))
			{
				proj.Kill();
			}
		}
		return base.Shoot(player, source, position, velocity, type, damage, knockback);
	}
}
