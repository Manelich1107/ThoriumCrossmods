using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using RagnarokMod.Utils;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Wind;

public class InfectedOcarinaPro : ForestOcarinaPro2
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static Action<Projectile> _003C0_003E__HomeInHelper;

		public static TileActionAttempt _003C1_003E__CastLightOpen;
	}

	public override void AI()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected O, but got Unknown
		((ModProjectile)this).Projectile.SineWaveMovement(((ModProjectile)this).Projectile.ai[0], 6f, (float)Math.PI / 15f, ((ModProjectile)this).Projectile.ai[0] == 0f, (Action<Projectile>)BardProjectile.HomeInHelper, false);
		((ModProjectile)this).Projectile.ai[0] += 1f;
		Vector2 forward = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.Zero);
		Vector2 perp = default(Vector2);
		((Vector2)(ref perp))._002Ector(0f - forward.Y, forward.X);
		for (int i = 0; i < 2; i++)
		{
			float offset = ((i == 0) ? 1f : (-1f)) * 4f;
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center + perp * offset;
			Dust dust = Dust.NewDustPerfect(pos, 75, (Vector2?)(forward * 2f + perp * offset * 0.1f), 0, default(Color), 1f);
			dust.noGravity = true;
			dust.fadeIn = 1.4f;
			dust.scale = Utils.NextFloat(Main.rand, 1.1f, 1.5f);
		}
		Dust core = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 75, (Vector2?)(forward * 1.5f), 0, default(Color), 1f);
		core.noGravity = true;
		core.scale = Utils.NextFloat(Main.rand, 1.4f, 1.8f);
		if (Utils.NextBool(Main.rand, 3))
		{
			Vector2 trailPos = ((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).velocity * Utils.NextFloat(Main.rand, 0.3f, 0.8f);
			trailPos += perp * Utils.NextFloat(Main.rand, -6f, 6f);
			Dust corruption = Dust.NewDustPerfect(trailPos, 24, (Vector2?)(-forward * Utils.NextFloat(Main.rand, 0.5f, 1.5f) + Utils.NextVector2Circular(Main.rand, 0.5f, 0.5f)), 100, default(Color), Utils.NextFloat(Main.rand, 0.8f, 1.3f));
			corruption.noGravity = true;
		}
		if (Utils.NextBool(Main.rand, 5))
		{
			Dust drip = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + perp * Utils.NextFloat(Main.rand, -8f, 8f), 75, (Vector2?)new Vector2(Utils.NextFloat(Main.rand, -0.5f, 0.5f), Utils.NextFloat(Main.rand, 1f, 2.5f)), 0, default(Color), Utils.NextFloat(Main.rand, 0.6f, 1f));
			drip.noGravity = false;
		}
		DelegateMethods.v3_1 = new Vector3(0.15f, 0.6f, 0.2f);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 4f;
		object obj = _003C_003EO._003C1_003E__CastLightOpen;
		if (obj == null)
		{
			TileActionAttempt val2 = DelegateMethods.CastLightOpen;
			_003C_003EO._003C1_003E__CastLightOpen = val2;
			obj = (object)val2;
		}
		Utils.PlotTileLine(center, val, 40f, (TileActionAttempt)obj);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 12; i++)
		{
			float angle = (float)Math.PI * 2f * (float)i / 12f;
			Vector2 vel = Utils.ToRotationVector2(angle) * Utils.NextFloat(Main.rand, 2f, 6f);
			Dust burst = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 75, (Vector2?)vel, 0, default(Color), Utils.NextFloat(Main.rand, 1.2f, 2f));
			burst.noGravity = true;
		}
		for (int j = 0; j < 6; j++)
		{
			Dust gunk = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 24, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 0, default(Color), 1f);
			gunk.noGravity = true;
			gunk.scale = Utils.NextFloat(Main.rand, 1f, 1.6f);
		}
	}
}
