using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Dusts;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class CadaverCornetPro2 : BardProjectile
{
	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 4;
		((Entity)((ModProjectile)this).Projectile).height = 4;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.extraUpdates = 7;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)target).active)
		{
			return;
		}
		ThoriumPlayer thoriumPlayer = Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer();
		if (thoriumPlayer.bardResource < thoriumPlayer.bardResourceMax2)
		{
			SoundStyle item = SoundID.Item154;
			((SoundStyle)(ref item)).PitchVariance = 0.15f;
			SoundEngine.PlaySound(ref item, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			int insp = 4;
			if (thoriumPlayer.bardResource + insp > thoriumPlayer.bardResourceMax2)
			{
				insp = thoriumPlayer.bardResourceMax2 - thoriumPlayer.bardResource;
			}
			thoriumPlayer.bardResource += insp;
			HitInfo = BitsByte.op_Implicit((byte)insp);
		}
	}

	public override void BardHitNPCEffect(NPC target, BitsByte hitInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (BitsByte.op_Implicit(hitInfo) > 0)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			CombatText.NewText(((Entity)player).Hitbox, new Color(165, 255, 185), (int)BitsByte.op_Implicit(hitInfo), false, false);
			for (int u = 0; u < 5; u++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, ModContent.DustType<HarbingerDust>(), (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1f).noGravity = true;
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 55, (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 1f).noGravity = true;
			}
		}
	}

	public override void AI()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		int maxDusts = 2;
		for (int i = 0; i < maxDusts; i++)
		{
			Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - ((Entity)((ModProjectile)this).Projectile).velocity / (float)maxDusts * (float)i, ModContent.DustType<HarbingerDust>(), (Vector2?)Vector2.Zero, 0, default(Color), 0.75f).noGravity = true;
		}
		NPC target = ((ModProjectile)this).Projectile.FindNearestNPC(500f);
		if (target != null)
		{
			((ModProjectile)this).Projectile.HomeInOnTarget((Entity)(object)target, 10f);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		for (int k = 0; k < 5; k++)
		{
			Dust.NewDustDirect(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ModContent.DustType<HarbingerDust>(), (float)Main.rand.Next(-4, 5), (float)Main.rand.Next(-4, 5), 0, default(Color), 0.75f).noGravity = true;
		}
	}
}
