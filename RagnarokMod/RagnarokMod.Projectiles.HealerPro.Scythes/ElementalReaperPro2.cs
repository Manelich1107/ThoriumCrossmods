using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class ElementalReaperPro2 : ModProjectile, ILocalizedModType, IModType
{
	public int dustTimer = 0;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 26;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 250;
		((ModProjectile)this).Projectile.ignoreWater = true;
	}

	public override void AI()
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		dustTimer++;
		if (dustTimer == 1)
		{
			dustTimer = 0;
			int rainbow = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center - new Vector2(5f, 5f), 0, 0, 66, 0f, 0f, 150, new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB), 1.3f);
			Main.dust[rainbow].noGravity = true;
			Dust obj = Main.dust[rainbow];
			obj.velocity *= 0f;
		}
		float direction = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		direction += (float)Math.PI / 2f;
		((ModProjectile)this).Projectile.rotation = direction;
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPCIgnoreTiles(1200f);
		if (npc != null)
		{
			((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)npc, 15f, 0.12f);
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier finalDamage = ref modifiers.FinalDamage;
		finalDamage *= 0.8f;
		target.AddBuff(ModContent.BuffType<ElementalMix>(), 180, false);
	}
}
