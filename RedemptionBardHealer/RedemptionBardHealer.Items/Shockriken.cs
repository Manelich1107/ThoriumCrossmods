using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using Redemption.Globals.Players;
using RedemptionBardHealer.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace RedemptionBardHealer.Items;

public class Shockriken : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		ElementID.ItemThunder[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		base.isThrower = true;
		base.isThrowerNon = true;
		((ModItem)this).Item.damage = 56;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 38;
		((Entity)((ModItem)this).Item).height = 38;
		((ModItem)this).Item.value = Item.sellPrice(0, 11, 0, 0);
		((ModItem)this).Item.rare = 8;
		((ModItem)this).Item.knockBack = 0.5f;
		((ModItem)this).Item.useTime = 42;
		((ModItem)this).Item.useAnimation = 42;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 14f;
		((ModItem)this).Item.UseSound = SoundID.Item1;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.Shockriken>();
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
				int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (player.GetModPlayer<EnergyPlayer>().statEnergy >= 2)
		{
			EnergyPlayer modPlayer = player.GetModPlayer<EnergyPlayer>();
			modPlayer.statEnergy -= 2;
		}
		return false;
	}

	public override void AddRecipes()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			((ModItem)this).CreateRecipe(1).AddIngredient(mor.Find<ModItem>("OmegaPowerCell").Type, 2).AddIngredient(mor.Find<ModItem>("CorruptedXenomite").Type, 8)
				.AddIngredient(mor.Find<ModItem>("CarbonMyofibre").Type, 6)
				.AddIngredient(mor.Find<ModItem>("Plating").Type, 4)
				.AddTile(134)
				.Register();
		}
	}

	public override bool CanUseItem(Player player)
	{
		return player.GetModPlayer<EnergyPlayer>().statEnergy >= 2;
	}
}
