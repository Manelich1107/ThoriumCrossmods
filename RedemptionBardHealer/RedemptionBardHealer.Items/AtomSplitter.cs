using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Redemption.Globals;
using RedemptionBardHealer.Projectiles;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items;

namespace RedemptionBardHealer.Items;

public class AtomSplitter : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		ElementID.ItemPoison[((ModItem)this).Item.type] = true;
		ElementID.ItemExplosive[((ModItem)this).Item.type] = true;
	}

	public override void SetDefaults()
	{
		base.isThrower = true;
		base.isThrowerNon = true;
		((ModItem)this).Item.damage = 230;
		((ModItem)this).Item.DamageType = DamageClass.Throwing;
		((Entity)((ModItem)this).Item).width = 54;
		((Entity)((ModItem)this).Item).height = 46;
		((ModItem)this).Item.value = Item.sellPrice(0, 20, 0, 0);
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			((ModItem)this).Item.rare = mor.Find<ModRarity>("TurquoiseRarity").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.knockBack = 8.5f;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::RedemptionBardHealer.Projectiles.AtomSplitter>();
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
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			if (player.altFunctionUse == 2)
			{
				int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, ModContent.ProjectileType<UnstableNucleus>(), damage, knockback, ((Entity)player).whoAmI, 0f, Main.MouseWorld.X, Main.MouseWorld.Y);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			}
			else
			{
				int z2 = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}

	public override bool AltFunctionUse(Player player)
	{
		return player.ownedProjectileCounts[ModContent.ProjectileType<UnstableNucleus>()] % 2 == 0;
	}
}
