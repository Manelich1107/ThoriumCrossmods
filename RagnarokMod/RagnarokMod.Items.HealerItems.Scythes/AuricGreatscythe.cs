using CalamityMod;
using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Tracker;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class AuricGreatscythe : ScytheItem, ILocalizedModType, IModType
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 600;
		base.scytheSoulCharge = 1;
		((Entity)((ModItem)this).Item).width = 52;
		((Entity)((ModItem)this).Item).height = 48;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityPureGreenBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<BurnishedAuric>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<AuricGreatscythePro>();
		((ModItem)this).Item.reuseDelay = 8;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.noUseGraphic = true;
		Sets.ItemsThatAllowRepeatedRightClick[((ModItem)this).Type] = true;
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}

	public override void HoldItem(Player player)
	{
		CalamityUtils.Calamity(player).rightClickListener = true;
	}

	public override bool CanUseItem(Player player)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (player.altFunctionUse == 2)
		{
			((ModItem)this).Item.channel = false;
			((ModItem)this).Item.useTime = 40;
			((ModItem)this).Item.useAnimation = 40;
			((ModItem)this).Item.reuseDelay = 20;
			((ModItem)this).Item.UseSound = SoundID.Item71;
		}
		else
		{
			((ModItem)this).Item.channel = true;
			((ModItem)this).Item.useTime = 20;
			((ModItem)this).Item.useAnimation = 20;
			((ModItem)this).Item.reuseDelay = 8;
			((ModItem)this).Item.UseSound = null;
		}
		return ((ThoriumItem)this).CanUseItem(player);
	}

	public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		type = ModContent.ProjectileType<AuricGreatscythePro>();
		if (player.altFunctionUse == 2)
		{
			type = ModContent.ProjectileType<AuricGreatscytheSwing>();
			damage = (int)((float)damage * 1f);
			knockback *= 2f;
			velocity = Utils.SafeNormalize(velocity, Vector2.UnitX);
		}
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return DrawHelper.DrawItemInWorldScaled(((ModItem)this).Item, spriteBatch, lightColor, ref rotation, ref scale, 0.75f);
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<MarbleScythe>(1).AddIngredient<TheBlackScythe>(1)
			.AddIngredient<AuricBar>(5)
			.AddTile<CosmicAnvil>()
			.Register();
	}
}
