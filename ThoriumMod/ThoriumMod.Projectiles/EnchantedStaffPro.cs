using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class EnchantedStaffPro : ThoriumProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CastLightOpen;
	}

	public override string Texture => "ThoriumMod/Empty";

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 24;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((ModProjectile)this).Projectile.penetrate = 3;
		((ModProjectile)this).Projectile.timeLeft = 600;
		((ModProjectile)this).Projectile.extraUpdates = 5;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		if (!((Entity)target).active)
		{
			Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().itemEnchantedStaffTimer += 600;
		}
	}

	public override void AI()
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[1] > 0f)
		{
			((ModProjectile)this).Projectile.SineWaveMovement(((ModProjectile)this).Projectile.ai[0], 3f, (float)Math.PI / 20f, ((ModProjectile)this).Projectile.ai[0] == 0f);
		}
		else
		{
			((ModProjectile)this).Projectile.SineWaveMovement(((ModProjectile)this).Projectile.ai[0], -3f, (float)Math.PI / 20f, ((ModProjectile)this).Projectile.ai[0] == 0f);
		}
		((ModProjectile)this).Projectile.ai[0] += 1f;
		if (((ModProjectile)this).Projectile.ai[0] % 2f == 0f)
		{
			int color = Main.rand.Next(3);
			Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, color switch
			{
				0 => 15, 
				1 => 57, 
				_ => 58, 
			}, (Vector2?)(Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.Zero) * 1f), 0, default(Color), 1f);
			obj.noGravity = true;
			obj.alpha = 100;
			obj.scale = 1.35f;
		}
		DelegateMethods.v3_1 = new Vector3(0.01f, 0.01f, 0.01f);
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 4f;
		object obj2 = _003C_003EO._003C0_003E__CastLightOpen;
		if (obj2 == null)
		{
			TileActionAttempt val2 = DelegateMethods.CastLightOpen;
			_003C_003EO._003C0_003E__CastLightOpen = val2;
			obj2 = (object)val2;
		}
		Utils.PlotTileLine(center, val, 40f, (TileActionAttempt)obj2);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 4; i < 19; i++)
		{
			Vector2 offset = ((Entity)((ModProjectile)this).Projectile).oldVelocity * (20f / (float)i);
			int dustType = Main.rand.Next(3);
			Dust obj = Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position - offset, 8, 8, dustType switch
			{
				0 => 15, 
				1 => 57, 
				_ => 58, 
			}, ((Entity)((ModProjectile)this).Projectile).oldVelocity.X * 0.2f, ((Entity)((ModProjectile)this).Projectile).oldVelocity.Y * 0.2f, 100, default(Color), 1.8f);
			obj.velocity *= 1.5f;
			obj.noGravity = true;
		}
	}
}
