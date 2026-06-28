using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class HoneyRecorderPro : BardProjectile
{
	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 22;
		((Entity)((ModProjectile)this).Projectile).height = 22;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 1;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 8;
		height = 8;
		return true;
	}

	public override void AI()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		bool homingIn = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().accWindHoming;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false))
			{
				Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
				if (((Rectangle)(ref hitbox)).Intersects(((Entity)npc).Hitbox) && (homingIn || !npc.GetThoriumGlobalNPC().debuffHoneyRecorder))
				{
					npc.AddBuff(ModContent.BuffType<HoneyRecorderDebuff>(), 600, false);
					((ModProjectile)this).Projectile.Kill();
					return;
				}
			}
		}
		((ModProjectile)this).Projectile.SineWaveMovement(((ModProjectile)this).Projectile.ai[1], 10f, (float)Math.PI / 15f, ((ModProjectile)this).Projectile.ai[1] == 0f, BardProjectile.HomeInHelper);
		((ModProjectile)this).Projectile.ai[1] += 1f;
		Vector2 dustVel = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.Zero) * 2f;
		Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 153, (Vector2?)dustVel, 0, default(Color), 1f);
		obj.noGravity = true;
		obj.scale = 1f;
		obj.fadeIn = 1.25f;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 153, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 150, default(Color), 1.25f).noGravity = true;
		}
	}
}
