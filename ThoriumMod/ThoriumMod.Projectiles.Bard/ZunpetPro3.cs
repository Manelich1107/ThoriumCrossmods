using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Healer;

namespace ThoriumMod.Projectiles.Bard;

public class ZunpetPro3 : BardProjectile
{
	public bool pulseShift;

	public int colorChoice;

	public int colorChoice2;

	public float pulseAmount;

	public float rot;

	public float rot2;

	public override BardInstrumentType InstrumentType => BardInstrumentType.Brass;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 4;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 64;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 180;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 180;
	}

	public override void BardModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		((HitModifiers)(ref modifiers)).SetCrit();
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		return new Color(255, 255, 255, 100) * (0.2f + (float)((ModProjectile)this).Projectile.timeLeft * 0.01f);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Main.EntitySpriteDraw(texture2D, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, new Color(255, 255, 255, 100) * 0.2f, 0f - ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.1f + pulseAmount, (SpriteEffects)0, 0f);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = ((ModProjectile)this).Projectile.oldPos.Length - 1; k > 0; k--)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 100) * 0.1f, ((ModProjectile)this).Projectile.oldRot[k], drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Rectangle frame = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, colorChoice - 1, 0, 0);
		Rectangle frame2 = Utils.Frame(value, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, colorChoice2 - 1, 0, 0);
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		Vector2 orbitCenter = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(0f, 15f), (double)rot, default(Vector2));
		Main.EntitySpriteDraw(value, orbitCenter - Main.screenPosition, (Rectangle?)frame, new Color(255, 255, 255, 150) * 0.75f, 0f - ((ModProjectile)this).Projectile.rotation, drawOrigin, 0.55f, (SpriteEffects)0, 0f);
		orbitCenter = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(0f, 20f), (double)rot2, default(Vector2));
		Main.EntitySpriteDraw(value, orbitCenter - Main.screenPosition, (Rectangle?)frame2, new Color(255, 255, 255, 150) * 0.75f, 0f - ((ModProjectile)this).Projectile.rotation, drawOrigin, 0.4f, (SpriteEffects)0, 0f);
	}

	public override void AI()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.015f;
		((ModProjectile)this).Projectile.frame = (int)((ModProjectile)this).Projectile.ai[0];
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f) ? 0.1f : (-0.1f));
			rot += 0.1f;
			rot2 += 0.15f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f) ? (-0.1f) : 0.1f);
			rot -= 0.1f;
			rot2 += 0.1f;
		}
		if (((ModProjectile)this).Projectile.ai[0] == 2f)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.rotation += ((((Entity)((ModProjectile)this).Projectile).velocity.X >= 0f) ? 0.12f : (-0.12f));
			rot -= 0.15f;
			rot2 -= 0.05f;
		}
		colorChoice = ((colorChoice == 0) ? (1 + Main.rand.Next(3)) : colorChoice);
		colorChoice2 = ((colorChoice2 == 0) ? (1 + Main.rand.Next(3)) : colorChoice2);
		for (int k = 0; k < 255; k++)
		{
			Player target = Main.player[k];
			if (((Entity)target).active && !target.dead && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center) < 1600f)
			{
				target.AddBuff(ModContent.BuffType<Liberated>(), 30, true, false);
			}
		}
		pulseAmount += ((!pulseShift) ? 0.0025f : (-0.0025f));
		if (pulseAmount >= 0.15f && !pulseShift)
		{
			pulseShift = true;
		}
		if (pulseAmount <= 0f && pulseShift)
		{
			pulseShift = false;
		}
	}
}
