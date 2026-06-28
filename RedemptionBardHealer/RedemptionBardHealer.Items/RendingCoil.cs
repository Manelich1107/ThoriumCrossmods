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
using ThoriumMod.Items.HealerItems;

namespace RedemptionBardHealer.Items;

public class RendingCoil : ScytheItem
{
	private int swingDirection;

	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
		Sets.SkipsInitialUseSound[((ModItem)this).Item.type] = true;
		ElementID.ItemThunder[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((ModItem)this).Item.damage = 69;
		base.scytheSoulCharge = 3;
		((Entity)((ModItem)this).Item).width = 58;
		((Entity)((ModItem)this).Item).height = 98;
		((ModItem)this).Item.value = Item.sellPrice(0, 15, 0, 0);
		((ModItem)this).Item.rare = 6;
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.useStyle = 100;
		((ModItem)this).Item.noUseGraphic = false;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.knockBack = 4f;
		((ModItem)this).Item.shootSpeed = 1f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.RendingCoil>();
		((ModItem)this).Item.scale = 1.1f;
		if (!Main.dedServ)
		{
			((ModItem)this).Item.GetGlobalItem<ItemUseGlow>().glowTexture = (Texture2D)ModContent.Request<Texture2D>(((ModItem)this).Texture + "_Glow", (AssetRequestMode)2);
		}
		if (ModContent.GetInstance<BalanceConfig>().radiant != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().radiant * (float)((ModItem)this).Item.damage, 1f);
		}
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (swingDirection != -1 && swingDirection != 1)
		{
			swingDirection = 1;
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			float attackTime = ((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax));
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Normalize(Main.MouseWorld - player.MountedCenter), type, damage, knockback, ((Entity)player).whoAmI, attackTime, attackTime, player.GetAdjustedItemScale(((ModItem)this).Item));
			((Entity)Main.projectile[z]).direction = swingDirection;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		swingDirection = -swingDirection;
		if (player.GetModPlayer<EnergyPlayer>().statEnergy >= base.scytheSoulCharge)
		{
			EnergyPlayer modPlayer = player.GetModPlayer<EnergyPlayer>();
			modPlayer.statEnergy -= base.scytheSoulCharge;
		}
		return false;
	}

	public override void HoldStyle(Player player, Rectangle itemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation += new Vector2(-12f, 20f) * player.Directions;
	}

	public override void UseStyle(Player player, Rectangle itemFrame)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation = Vector2.Zero;
	}

	public override bool MeleePrefix()
	{
		return true;
	}
}
