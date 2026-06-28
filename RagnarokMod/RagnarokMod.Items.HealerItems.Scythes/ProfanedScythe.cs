using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class ProfanedScythe : ScytheItem
{
	public float ThrowDistance = 250f;

	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void HoldItem(Player player)
	{
		CalamityUtils.Calamity(player).rightClickListener = true;
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 240;
		base.scytheSoulCharge = 3;
		((Entity)((ModItem)this).Item).width = 43;
		((Entity)((ModItem)this).Item).height = 45;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityTurquoiseBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<Turquoise>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ProfanedScythePro>();
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Type] = true;
	}

	public override bool CanUseItem(Player player)
	{
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.useTime = 44;
			((ModItem)this).Item.useAnimation = 44;
		}
		else
		{
			((ModItem)this).Item.useTime = 22;
			((ModItem)this).Item.useAnimation = 22;
		}
		return ((ThoriumItem)this).CanUseItem(player);
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int projIndex = -1;
			if (player.altFunctionUse == 2)
			{
				Vector2 throwVel = Vector2.Normalize(Main.MouseWorld - player.MountedCenter) * (0f - ThrowDistance);
				projIndex = Projectile.NewProjectile((IEntitySource)(object)source, position, throwVel, type, damage + damage / 5, knockback, ((Entity)player).whoAmI, (float)(Main.rand.Next(2, 5) + 1) * 0.1f, (float)player.itemTime, 0f);
				if (projIndex >= 0)
				{
					NetMessage.SendData(27, -1, -1, (NetworkText)null, projIndex, 0f, 0f, 0f, 0, 0, 0);
				}
				return false;
			}
		}
		return ((ModItem)this).Shoot(player, source, position, velocity, type, damage, knockback);
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return DrawHelper.DrawItemInWorldScaled(((ModItem)this).Item, spriteBatch, lightColor, ref rotation, ref scale, 0.5f);
	}

	public override void AddRecipes()
	{
		Recipe recipe = Recipe.Create(((ModItem)this).Item.type, 1);
		recipe.AddIngredient(ModContent.ItemType<UelibloomBar>(), 10);
		recipe.AddIngredient(ModContent.ItemType<DivineGeode>(), 4);
		recipe.AddTile(412);
		recipe.Register();
	}
}
