using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles;
using ThoriumMod.Projectiles.Bard;

namespace ThoriumRework.Projectiles;

public class FluteofCurses : BardProjectile
{
	public override BardInstrumentType InstrumentType => (BardInstrumentType)1;

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().extraItems;
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				12,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 120;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.extraUpdates = 1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
		((ThoriumProjectile)this).fadeOutTime = 30;
		((ThoriumProjectile)this).fadeOutSpeed = 4;
	}

	public override void AI()
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[2] > 0f)
		{
			NPC npc = Main.npc[(int)((ModProjectile)this).Projectile.ai[2] - 1];
			if (((Entity)npc).active)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).position = ((Entity)projectile).position + (((Entity)npc).position - ((Entity)npc).oldPosition) / (float)((ModProjectile)this).Projectile.MaxUpdates;
				Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)npc).Hitbox))
				{
					((ModProjectile)this).Projectile.localAI[2] = 2f;
				}
				else if ((((ModProjectile)this).Projectile.localAI[2] -= 1f) == 0f)
				{
					((ModProjectile)this).Projectile.ai[2] = 0f;
				}
			}
			else
			{
				((ModProjectile)this).Projectile.ai[2] = 0f;
			}
		}
		else
		{
			((BardProjectile)this).WindHomingCommon((NPC)null, 384f, (float?)null, (float?)null, false);
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		if (((ModProjectile)this).Projectile.spriteDirection < 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += (float)Math.PI;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		projectile3.frameCounter++;
		Projectile projectile4 = ((ModProjectile)this).Projectile;
		if (++projectile4.frameCounter > Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			Projectile projectile5 = ((ModProjectile)this).Projectile;
			if (++projectile5.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
			{
				((ModProjectile)this).Projectile.frame = 0;
			}
		}
		Dust obj = Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 4, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 0, default(Color), 0.6f)];
		obj.velocity *= 0.4f;
		obj.noGravity = true;
		Dust obj2 = Main.dust[Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 5, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 0, default(Color), 0.6f)];
		obj2.velocity *= 0.4f;
		obj2.noGravity = true;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (((ModProjectile)this).ShouldUpdatePosition())
		{
			((ModProjectile)this).Projectile.ai[2] = ((Entity)target).whoAmI + 1;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[2] == 0f;
	}
}
