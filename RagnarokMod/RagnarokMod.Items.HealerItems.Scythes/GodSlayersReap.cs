using CalamityMod.Items;
using CalamityMod.Items.Materials;
using CalamityMod.Rarities;
using CalamityMod.Tiles.Furniture.CraftingStations;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class GodSlayersReap : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		base.scytheSoulCharge = 5;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.channel = true;
		((ModItem)this).Item.damage = 1500;
		((Entity)((ModItem)this).Item).width = 67;
		((Entity)((ModItem)this).Item).height = 86;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<CosmicPurple>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<GodSlayersReapPro1>();
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return DrawHelper.DrawItemInWorldScaled(((ModItem)this).Item, spriteBatch, lightColor, ref rotation, ref scale, 0.5f);
	}

	public override void AddRecipes()
	{
		((ModItem)this).CreateRecipe(1).AddIngredient<CosmiliteBar>(12).AddTile<CosmicAnvil>()
			.Register();
	}
}
