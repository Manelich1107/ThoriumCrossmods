using System.IO;
using CalamityBardHealer.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items.HealerItems;

namespace CalamityBardHealer.Items;

public class TimesOldRoman : ScytheItem
{
	internal Vector2? oldVelocity;

	private int comboCounter;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModLoader.HasMod("CalamityHunt");
	}

	public override void SetStaticDefaults()
	{
		((ScytheItem)this).SetStaticDefaultsToScythe();
	}

	public override void SetDefaults()
	{
		((ScytheItem)this).SetDefaultsToScythe();
		((Entity)((ModItem)this).Item).width = 94;
		((Entity)((ModItem)this).Item).height = 94;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 36;
		((ModItem)this).Item.useAnimation = 36;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModItem)this).Item.value = Item.sellPrice(0, 30, 0, 0);
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			((ModItem)this).Item.rare = calamity.Find<ModRarity>("BurnishedAuric").Type;
		}
		else
		{
			((ModItem)this).Item.rare = 11;
		}
		((ModItem)this).Item.damage = 1660;
		((ModItem)this).Item.knockBack = 6.5f;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.crit = 26;
		if (ModLoader.HasMod("CalamityHunt"))
		{
			((ModItem)this).Item.shoot = ModContent.ProjectileType<global::CalamityBardHealer.Projectiles.TimesOldRoman>();
		}
		((ModItem)this).Item.shootSpeed = 1f;
		base.scytheSoulCharge = 5;
		if (ModContent.GetInstance<BalanceConfig>().soulEssence != 1)
		{
			base.scytheSoulCharge = (int)MathHelper.Clamp((float)(ModContent.GetInstance<BalanceConfig>().soulEssence * base.scytheSoulCharge), 0f, 5f);
		}
	}

	public override void UpdateInventory(Player player)
	{
		if (Main.myPlayer == ((Entity)player).whoAmI && player.HeldItem.type != ((ModItem)this).Type)
		{
			comboCounter = 0;
		}
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, oldVelocity ?? velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)comboCounter, (float)((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax)), 0f);
			Main.projectile[z].ai[1] *= 2f;
			Main.projectile[z].originalDamage = damage;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		if (++comboCounter > 1)
		{
			comboCounter = 0;
		}
		oldVelocity = null;
		return false;
	}

	public override bool MeleePrefix()
	{
		return true;
	}

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write(comboCounter);
	}

	public override void NetReceive(BinaryReader reader)
	{
		comboCounter = reader.ReadInt32();
	}
}
