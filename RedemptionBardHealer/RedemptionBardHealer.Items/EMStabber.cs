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

public class EMStabber : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		ElementID.ItemThunder[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		base.isThrower = true;
		base.isThrowerNon = true;
		((ModItem)this).Item.damage = 38;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.value = Item.sellPrice(0, 15, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.useTime = 32;
		((ModItem)this).Item.useAnimation = 32;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 12f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.EMStabber>();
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
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		bool stillHasEnergy = player.GetModPlayer<EnergyPlayer>().statEnergy >= 6;
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, stillHasEnergy ? 1f : 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		if (stillHasEnergy)
		{
			EnergyPlayer modPlayer = player.GetModPlayer<EnergyPlayer>();
			modPlayer.statEnergy -= 6;
		}
		return false;
	}
}
