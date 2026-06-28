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

public class Dredgenade : ThoriumItem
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
		((ModItem)this).Item.damage = 22;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 26;
		((Entity)((ModItem)this).Item).height = 34;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 45, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.knockBack = 5.5f;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 9f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpiritBardHealer.Projectiles.Dredgenade>();
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod spirit = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("SpiritMod", ref spirit))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(spirit.Find<ModItem>("DreamstrideEssence").Type, 7).AddIngredient(thorium.Find<ModItem>("UnholyShards").Type, 2)
				.AddTile(16)
				.Register();
		}
	}

	public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModItem)this).Item).position, 0.42f, 0.02f, 0.13f);
		GlowmaskUtils.DrawItemGlowMaskWorld(spriteBatch, ((ModItem)this).Item, ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2).Value, rotation, scale);
	}
}
