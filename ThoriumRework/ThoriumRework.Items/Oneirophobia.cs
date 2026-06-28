using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class Oneirophobia : ModItem
{
	private int comboCounter;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 36;
		((Entity)((ModItem)this).Item).height = 36;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.useTime = 40;
		((ModItem)this).Item.useAnimation = 40;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<TrueDamage>.Instance;
		((ModItem)this).Item.damage = 666;
		((ModItem)this).Item.knockBack = 6.6f;
		if (!ModLoader.HasMod("FargowiltasSouls") || !ModContent.GetInstance<CompatConfig>().eternityModeOnly)
		{
			if (ModContent.GetInstance<CompatConfig>().masterDropsAreNonExclusive)
			{
				((ModItem)this).Item.expert = true;
			}
			else
			{
				((ModItem)this).Item.master = true;
			}
		}
		((ModItem)this).Item.value = Item.sellPrice(1, 0, 0, 0);
		((ModItem)this).Item.rare = ModLoader.GetMod("ThoriumMod").Find<ModRarity>("BloodOrangeRarity").Type;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::ThoriumRework.Projectiles.Oneirophobia>();
		((ModItem)this).Item.shootSpeed = 1f;
	}

	public override void UpdateInventory(Player player)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && player.HeldItem.type != ((ModItem)this).Type)
		{
			int z = ModContent.ProjectileType<OneirophobiaMinion>();
			if (player.ownedProjectileCounts[z] == 0)
			{
				z = Projectile.NewProjectile(player.GetSource_ItemUse(((ModItem)this).Item, (string)null), player.MountedCenter, Vector2.Zero, z, ((ModItem)this).Item.damage, ((ModItem)this).Item.knockBack, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
			}
			comboCounter = 0;
		}
		player.GetModPlayer<ThoriumPlayer>().oneirophobic = player.HeldItem.type != ((ModItem)this).Type;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int z = Projectile.NewProjectile((IEntitySource)(object)source, position, velocity, type, damage, knockback, ((Entity)player).whoAmI, (float)comboCounter, (float)((player.itemAnimationMax <= 0) ? ((ModItem)this).Item.useAnimation : ((player.itemAnimationMax > player.itemTimeMax) ? player.itemTimeMax : player.itemAnimationMax)), 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, z, 0f, 0f, 0f, 0, 0, 0);
		}
		if (++comboCounter > 5)
		{
			comboCounter = 0;
		}
		return false;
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
