using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using RedemptionBardHealer.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace RedemptionBardHealer.Items;

public class ScorchingScalpel : ThoriumItem
{
	private int throwCounter;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		ElementID.ItemFire[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		base.isThrower = true;
		base.isThrowerNon = true;
		((ModItem)this).Item.damage = 98;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 42;
		((Entity)((ModItem)this).Item).height = 42;
		((ModItem)this).Item.value = Item.sellPrice(0, 11, 0, 0);
		((ModItem)this).Item.rare = 10;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.useTime = 28;
		((ModItem)this).Item.useAnimation = 28;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.ScorchingScalpel>();
		if (!Main.dedServ)
		{
			((ModItem)this).Item.GetGlobalItem<ItemUseGlow>().glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2);
		}
		if (ModContent.GetInstance<BalanceConfig>().thrower != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().thrower * (float)((ModItem)this).Item.damage, 1f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int i = -1; i <= 1; i++)
			{
				int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, (float)i, (float)throwCounter);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (++throwCounter > 1)
		{
			throwCounter = 0;
		}
		if (player.GetModPlayer<EnergyPlayer>().statEnergy >= 4)
		{
			EnergyPlayer modPlayer = player.GetModPlayer<EnergyPlayer>();
			modPlayer.statEnergy -= 4;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod thorium = default(Mod);
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("ThoriumMod", ref thorium) && ModLoader.TryGetMod("Redemption", ref mor))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(thorium.Find<ModItem>("GaussFlinger").Type, 1).AddIngredient(mor.Find<ModItem>("RoboBrain").Type, 1)
				.AddIngredient(mor.Find<ModItem>("OmegaPowerCell").Type, 2)
				.AddIngredient(mor.Find<ModItem>("CorruptedXenomite").Type, 8)
				.AddIngredient(mor.Find<ModItem>("CarbonMyofibre").Type, 6)
				.AddIngredient(mor.Find<ModItem>("Plating").Type, 4)
				.AddTile(134)
				.Register();
		}
	}
}
