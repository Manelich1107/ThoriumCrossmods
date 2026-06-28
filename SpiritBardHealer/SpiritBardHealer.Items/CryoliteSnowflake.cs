using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpiritBardHealer.Projectiles;
using SpiritMod;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace SpiritBardHealer.Items;

public class CryoliteSnowflake : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		SpiritGlowmask.AddGlowMask(((ModItem)this).Item.type, ((ModItem)this).Texture + "_Glow");
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerNon = true;
		((ModItem)this).Item.damage = 25;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 70, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.knockBack = 3.5f;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.CryoliteSnowflake>();
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void AddRecipes()
	{
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spirit.Find<ModItem>("CryoliteBar").Type, 14).AddTile(16)
				.Register();
		}
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModItem)this).Item).position, 0.06f, 0.16f, 0.22f);
		GlowmaskUtils.DrawItemGlowMaskWorld(spriteBatch, ((ModItem)this).Item, ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2).Value, rotation, scale);
	}
}
