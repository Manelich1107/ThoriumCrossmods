using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using RedemptionBardHealer.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace RedemptionBardHealer.Items;

public class NoceboEffect : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		ElementID.ItemPoison[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerNon = true;
		((ModItem)this).Item.damage = 24;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.value = Item.sellPrice(0, 0, 44, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.NoceboEffect>();
		((ModItem)this).Item.UseSound = SoundID.Item1;
		if (!Main.dedServ)
		{
			((ModItem)this).Item.GetGlobalItem<ItemUseGlow>().glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2);
		}
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override void AddRecipes()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(mor.Find<ModItem>("XenomiteShard").Type, 18).AddTile(16)
				.Register();
		}
	}
}
