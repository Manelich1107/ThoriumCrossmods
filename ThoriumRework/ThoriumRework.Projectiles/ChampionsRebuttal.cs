using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;

namespace ThoriumRework.Projectiles;

public class ChampionsRebuttal : EnergyExplosion
{
	public override bool IsLoadingEnabled(Mod mod)
	{
		if (ModContent.GetInstance<CompatConfig>().itemReworks)
		{
			return ModContent.GetInstance<ItemReworksConfig>().ChampionsRebuttal;
		}
		return false;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 8;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				8,
				((ModProjectile)this).Projectile.type
			});
			mor.Call(new object[3]
			{
				"addElementProj",
				15,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override bool? CanHitNPC(NPC target)
	{
		if ((float)((Entity)target).whoAmI != ((ModProjectile)this).Projectile.ai[0])
		{
			return null;
		}
		return false;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[1] = Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().championDamage;
		ref AddableFloat flatBonusDamage = ref modifiers.FlatBonusDamage;
		flatBonusDamage += 0f - ((ModProjectile)this).Projectile.ai[1];
		((HitModifiers)(ref modifiers)).DisableCrit();
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		Main.player[((ModProjectile)this).Projectile.owner].GetModPlayer<ThoriumPlayer>().championDamage = (int)((ModProjectile)this).Projectile.ai[1];
	}
}
