using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumRework.Projectiles;

public class ThoriumWhistle : BardProjectile
{
	public override string Texture => "ThoriumMod/Projectiles/Boss/ThunderSpark";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				7,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ThoriumProjectile)this).fadeOutTime = 30;
		((ThoriumProjectile)this).fadeOutSpeed = 4;
	}

	public override void AI()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		((BardProjectile)this).WindHomingCommon((NPC)null, 384f, (float?)null, (float?)null, false);
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		if (++projectile2.frameCounter > 3)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			if (++projectile3.frame >= 6)
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		int num235 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 226, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 150, default(Color), 0.6f);
		Dust obj = Main.dust[num235];
		obj.velocity *= 0.4f;
		obj.noGravity = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 150);
	}
}
