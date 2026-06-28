using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;

namespace RagnarokMod.Projectiles.HealerPro.Other;

public class VerdurantBloomPro2 : ModProjectile, ILocalizedModType, IModType
{
	public int timer = 0;

	public int dustTimer = 0;

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance;
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 250;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150) * (1f * ((ModProjectile)this).Projectile.Opacity);
	}

	public override void AI()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		timer++;
		dustTimer++;
		if (dustTimer == 3)
		{
			dustTimer = 0;
			Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 0, 0, 56, 0f, 0f, 0, default(Color), 1f);
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		NPC npc = ((ModProjectile)this).Projectile.FindNearestNPC(500f);
		if (npc != null)
		{
			timer = 0;
			((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)npc, 15f, 0.15f);
		}
		if (timer >= 100 && npc == null)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int index1 = 0; index1 < 5; index1++)
		{
			int index2 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 54, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, new Color(80, 160, 80), 1f);
			Main.dust[index2].noGravity = true;
		}
	}
}
