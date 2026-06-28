using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class TerrariumAutoharpPro : BardProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CastLightOpen;
	}

	public override string Texture => "ThoriumMod/Empty";

	public override BardInstrumentType InstrumentType => BardInstrumentType.Electronic;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 14;
		((Entity)((ModProjectile)this).Projectile).height = 14;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.scale = 1.4f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.timeLeft = 120;
	}

	public override void AI()
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		Action<Projectile> homeIn = null;
		NPC target = ((ModProjectile)this).Projectile.FindNearestNPC(500f);
		if (target != null)
		{
			homeIn = delegate(Projectile proj)
			{
				proj.HomeInOnTarget((Entity)(object)target, 8f);
			};
		}
		((ModProjectile)this).Projectile.SineWaveMovement(((ModProjectile)this).Projectile.ai[1], 16f, (float)Math.PI / 20f, ((ModProjectile)this).Projectile.ai[1] == 0f, homeIn);
		((ModProjectile)this).Projectile.ai[1] += 1f;
		int dustID = 90;
		float scale = 1.15f;
		Vector3 lightColor = default(Vector3);
		((Vector3)(ref lightColor))._002Ector(1f, 0.6f, 0.2f);
		switch ((int)((ModProjectile)this).Projectile.ai[0])
		{
		case 1:
			dustID = 6;
			break;
		case 2:
			dustID = 87;
			scale = 1.3f;
			break;
		case 3:
			dustID = 89;
			break;
		case 4:
			dustID = 88;
			break;
		case 5:
			dustID = 173;
			scale = 1.3f;
			break;
		}
		Vector2 dustVelocity = Utils.SafeNormalize(((Entity)((ModProjectile)this).Projectile).velocity, Vector2.Zero) * 2f;
		Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, dustID, (Vector2?)dustVelocity, 0, default(Color), 1f);
		obj.noGravity = true;
		obj.fadeIn = 1.4f;
		obj.scale = scale;
		Dust obj2 = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 0.5f, dustID, (Vector2?)dustVelocity, 0, default(Color), 1f);
		obj2.noGravity = true;
		obj2.fadeIn = 1.4f;
		obj2.scale = scale;
		DelegateMethods.v3_1 = lightColor;
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 4f;
		object obj3 = _003C_003EO._003C0_003E__CastLightOpen;
		if (obj3 == null)
		{
			TileActionAttempt val2 = DelegateMethods.CastLightOpen;
			_003C_003EO._003C0_003E__CastLightOpen = val2;
			obj3 = (object)val2;
		}
		Utils.PlotTileLine(center, val, 40f, (TileActionAttempt)obj3);
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		int dustID = 90;
		float scale = 1.2f;
		switch ((int)((ModProjectile)this).Projectile.ai[0])
		{
		case 1:
			dustID = 6;
			break;
		case 2:
			dustID = 87;
			scale = 1.5f;
			break;
		case 3:
			dustID = 89;
			break;
		case 4:
			dustID = 88;
			break;
		case 5:
			dustID = 173;
			scale = 1.5f;
			break;
		}
		for (int i = 0; i < 5; i++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustID, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), scale).noGravity = true;
		}
	}
}
