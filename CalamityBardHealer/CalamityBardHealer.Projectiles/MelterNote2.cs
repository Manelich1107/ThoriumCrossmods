using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace CalamityBardHealer.Projectiles;

public class MelterNote2 : BardProjectile
{
	public override string Texture => "CalamityMod/Projectiles/Magic/MelterNote2";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)3;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<BalanceConfig>().convertItems;
	}

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				2,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				14,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(ModLoader.GetMod("CalamityMod").Find<ModProjectile>("MelterNote2").Type);
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.extraUpdates++;
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.99f;
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.scale += 0.02f;
			if (((ModProjectile)this).Projectile.scale >= 1.25f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 1f;
			}
		}
		else if (((ModProjectile)this).Projectile.localAI[0] == 1f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.scale -= 0.02f;
			if (((ModProjectile)this).Projectile.scale <= 0.75f)
			{
				((ModProjectile)this).Projectile.localAI[0] = 0f;
			}
		}
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (target.lifeRegen < 0)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= 2f;
		}
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Mod calamity = default(Mod);
		if (ModLoader.TryGetMod("CalamityMod", ref calamity))
		{
			target.AddBuff(calamity.Find<ModBuff>("Dragonfire").Type, 60, false);
		}
		Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().HealInspiration(2, false);
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}
}
