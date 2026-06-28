using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class ChronoOcarinaPro2 : BardProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static Action<Projectile> _003C0_003E__HomeInHelper;

		public static TileActionAttempt _003C1_003E__CastLightOpen;
	}

	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Wind;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 90;
	}

	public override void AI()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected O, but got Unknown
		((ModProjectile)this).Projectile.SineWaveMovement(((ModProjectile)this).Projectile.ai[0], 16f, (float)Math.PI / 15f, ((ModProjectile)this).Projectile.ai[0] == 0f, BardProjectile.HomeInHelper);
		((ModProjectile)this).Projectile.ai[0] += 1f;
		Vector2 dustVelocity = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.Zero) * 2f;
		Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 156, (Vector2?)dustVelocity, 0, default(Color), 1f);
		obj.noGravity = true;
		obj.fadeIn = 1.4f;
		obj.scale = 1.15f;
		Dust obj2 = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, 156, (Vector2?)dustVelocity, 0, default(Color), 1f);
		obj2.noGravity = true;
		obj2.fadeIn = 1.4f;
		obj2.scale = 1.15f;
		DelegateMethods.v3_1 = new Vector3(0.1f, 0.15f, 0.5f);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 4f;
		object obj3 = _003C_003EO._003C1_003E__CastLightOpen;
		if (obj3 == null)
		{
			TileActionAttempt val2 = DelegateMethods.CastLightOpen;
			_003C_003EO._003C1_003E__CastLightOpen = val2;
			obj3 = (object)val2;
		}
		Utils.PlotTileLine(center, val, 40f, (TileActionAttempt)obj3);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 6; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 156, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1.2f).noGravity = true;
		}
	}
}
