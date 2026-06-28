using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;

namespace CalamityBardHealer.Items;

public class DesertedDrugDeal : ThoriumItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("InfernumMode");
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		Sets.gunProj[((ModItem)this).Type] = true;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementItem",
				3,
				((ModItem)this).Item.type
			});
			mor.Call(new object[3]
			{
				"addElementItem",
				5,
				((ModItem)this).Item.type
			});
		}
	}

	public override void SetDefaults()
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 76;
		((ModItem)this).Item.useStyle = 5;
		((ModItem)this).Item.useTime = 60;
		((ModItem)this).Item.useAnimation = 60;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.damage = 88;
		((ModItem)this).Item.knockBack = 3f;
		((ModItem)this).Item.value = Item.sellPrice(0, 16, 0, 0);
		((ModItem)this).Item.useAmmo = AmmoID.Arrow;
		Mod infernum = default(Mod);
		if (ModLoader.TryGetMod("InfernumMode", ref infernum))
		{
			((ModItem)this).Item.rare = infernum.Find<ModRarity>("InfernumVassalRarity").Type;
			((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.DesertedDrugDeal>();
		}
		else
		{
			((ModItem)this).Item.rare = 9;
		}
		((ModItem)this).Item.shootSpeed = 5f;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.channel = true;
		base.isHealer = true;
		base.healType = (HealType)3;
		base.healAmount = 16;
		if (ModContent.GetInstance<BalanceConfig>().healing != 1f)
		{
			base.healAmount = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().healing * (float)base.healAmount, 1f);
		}
		base.healDisplay = true;
	}

	public override void HoldItem(Player player)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[((ModItem)this).Item.shoot] <= 0)
		{
			int z = Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), ((Entity)player).Center, Vector2.Zero, ((ModItem)this).Item.shoot, player.GetWeaponDamage(((ModItem)this).Item, false), ((ModItem)this).Item.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		return false;
	}
}
