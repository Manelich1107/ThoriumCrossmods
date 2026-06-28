using CalamityMod.Items;
using CalamityMod.Rarities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Projectiles.HealerPro.Scythes;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Items.HealerItems;

namespace RagnarokMod.Items.HealerItems.Scythes;

public class ExecutionerMark05 : ScytheItem
{
	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 100;
		base.scytheSoulCharge = 4;
		((ModItem)this).Item.useTime = 100;
		((ModItem)this).Item.useAnimation = 100;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.reuseDelay = 50;
		((Entity)((ModItem)this).Item).width = 47;
		((Entity)((ModItem)this).Item).height = 53;
		((ModItem)this).Item.value = CalamityGlobalItem.RarityVioletBuyPrice;
		((ModItem)this).Item.rare = ModContent.RarityType<ExoticRainbow>();
		((ModItem)this).Item.shoot = ModContent.ProjectileType<ExecutionerMark05Pro>();
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return DrawHelper.DrawItemInWorldScaled(((ModItem)this).Item, spriteBatch, lightColor, ref rotation, ref scale, 0.75f);
	}
}
