using Microsoft.Xna.Framework;
using SpookyBardHealer.Projectiles;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Sounds;

namespace SpookyBardHealer.Items;

public class Pumpkaracas : BardItem
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 1;
		base.Empowerments.AddInfo<JumpHeight>((byte)2, 0);
		base.Empowerments.AddInfo<MovementSpeed>((byte)1, 0);
	}

	public override void SetBardDefaults()
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 50;
		((Entity)((ModItem)this).Item).height = 50;
		((ModItem)this).Item.useStyle = 100;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.damage = 18;
		if (ModContent.GetInstance<BalanceConfig>().bard != 1f)
		{
			((ModItem)this).Item.damage = (int)MathHelper.Max(ModContent.GetInstance<BalanceConfig>().bard * (float)((ModItem)this).Item.damage, 1f);
		}
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.knockBack = 2.5f;
		((ModItem)this).Item.value = Item.buyPrice(0, 15, 0, 0);
		((ModItem)this).Item.rare = 2;
		((ModItem)this).Item.noMelee = true;
		((ModItem)this).Item.noUseGraphic = true;
		((ModItem)this).Item.shootSpeed = 8f;
		((ModItem)this).Item.shoot = ModContent.ProjectileType<global::SpookyBardHealer.Projectiles.Pumpkaracas>();
		((ModItem)this).Item.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		((ModItem)this).Item.UseSound = ThoriumSounds.Maraca_Sound;
		((BardItem)this).InspirationCost = 2;
	}

	public override bool BardShoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI && player.ownedProjectileCounts[type] == 0)
		{
			for (int i = 0; i < 2; i++)
			{
				int p = Projectile.NewProjectile((IEntitySource)(object)source, position, Vector2.Zero, type, 0, 0f, ((Entity)player).whoAmI, (float)i, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			for (int j = 0; j < 3; j++)
			{
				int p2 = Projectile.NewProjectile((IEntitySource)(object)source, position + Utils.NextVector2CircularEdge(Main.rand, (float)(j * 3), (float)(j * 3)), velocity + Utils.NextVector2CircularEdge(Main.rand, (float)j, (float)j), ModContent.ProjectileType<PumpkaracasFly>(), damage, knockback, ((Entity)player).whoAmI, 0f, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p2, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		return false;
	}
}
