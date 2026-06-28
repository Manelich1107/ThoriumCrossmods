using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumRework.Buffs;
using ThoriumRework.Projectiles;

namespace ThoriumRework.Items;

public class RepurposedStarCaller : ModItem
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementItem",
				2,
				((ModItem)this).Item.type
			});
			mor.Call(new object[3]
			{
				"addElementItem",
				4,
				((ModItem)this).Item.type
			});
			mor.Call(new object[3]
			{
				"addElementItem",
				11,
				((ModItem)this).Item.type
			});
		}
		Sets.GamepadWholeScreenUseRange[((ModItem)this).Item.type] = true;
		((ModItem)this).Item.ResearchUnlockCount = 1;
	}

	public override void SetDefaults()
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 22;
		((ModItem)this).Item.DamageType = DamageClass.Summon;
		((Entity)((ModItem)this).Item).width = 32;
		((Entity)((ModItem)this).Item).height = 32;
		((ModItem)this).Item.useTime = 12;
		((ModItem)this).Item.useAnimation = 12;
		((ModItem)this).Item.knockBack = 1f;
		((ModItem)this).Item.mana = 10;
		((ModItem)this).Item.useStyle = 14;
		((ModItem)this).Item.holdStyle = 6;
		((ModItem)this).Item.value = Item.buyPrice(0, 5, 0, 0);
		((ModItem)this).Item.rare = 3;
		((ModItem)this).Item.UseSound = SoundID.Item42;
		((ModItem)this).Item.autoReuse = false;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<StarCore>();
		((ModItem)this).Item.shootSpeed = 0f;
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
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			int count;
			for (count = player.ownedProjectileCounts[type]; count > 2; count -= 2)
			{
			}
			int y = Projectile.NewProjectile((IEntitySource)(object)source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, ((Entity)player).whoAmI, 0f, 0f, (float)count);
			Main.projectile[y].originalDamage = ((ModItem)this).Item.damage;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, y, 0f, 0f, 0f, 0, 0, 0);
		}
		player.AddBuff(ModContent.BuffType<StarCalled>(), 2, true, false);
		return false;
	}
}
