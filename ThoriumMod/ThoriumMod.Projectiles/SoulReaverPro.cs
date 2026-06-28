using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SoulReaverPro : ThoriumProjectile
{
	private const float maxTicks = 25f;

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.penetrate = 3;
		((ModProjectile)this).Projectile.light = 0.25f;
		fadeInSpeed = 25;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return Color.White * 0.7f;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.ai[0] = 1f;
		((ModProjectile)this).Projectile.ai[1] = ((Entity)target).whoAmI;
		((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.75f;
		((ModProjectile)this).Projectile.netUpdate = true;
		((ModProjectile)this).Projectile.friendly = false;
		Point[] stickingJavelins = (Point[])(object)new Point[10];
		int javelinIndex = 0;
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile currentProjectile = Main.projectile[i];
			if (i != ((Entity)((ModProjectile)this).Projectile).whoAmI && ((Entity)currentProjectile).active && currentProjectile.owner == Main.myPlayer && currentProjectile.type == ((ModProjectile)this).Projectile.type && currentProjectile.ai[0] == 1f && currentProjectile.ai[1] == (float)((Entity)target).whoAmI)
			{
				stickingJavelins[javelinIndex++] = new Point(i, currentProjectile.timeLeft);
				if (javelinIndex >= stickingJavelins.Length)
				{
					break;
				}
			}
		}
		Projectile.KillOldestJavelin(((Entity)((ModProjectile)this).Projectile).whoAmI, ((ModProjectile)this).Type, ((Entity)target).whoAmI, stickingJavelins);
	}

	public override void AI()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 25f)
			{
				float velXmult = 0.98f;
				float velYmult = 0.35f;
				((ModProjectile)this).Projectile.ai[1] = 25f;
				((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * velXmult;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + velYmult;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + MathHelper.ToRadians(90f);
		}
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			return;
		}
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		int aiFactor = 10;
		bool killProj = false;
		bool hitEffect = false;
		((ModProjectile)this).Projectile.localAI[0] += 1f;
		hitEffect = ((ModProjectile)this).Projectile.localAI[0] % 30f == 0f;
		int projTargetIndex = (int)((ModProjectile)this).Projectile.ai[1];
		if (((ModProjectile)this).Projectile.localAI[0] >= (float)(60 * aiFactor))
		{
			killProj = true;
		}
		else if (projTargetIndex < 0 || projTargetIndex >= 200)
		{
			killProj = true;
		}
		else if (((Entity)Main.npc[projTargetIndex]).active && !Main.npc[projTargetIndex].dontTakeDamage)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)Main.npc[projTargetIndex]).Center - ((Entity)((ModProjectile)this).Projectile).velocity * 2f;
			((ModProjectile)this).Projectile.gfxOffY = Main.npc[projTargetIndex].gfxOffY;
			if (hitEffect)
			{
				Main.npc[projTargetIndex].HitEffect(0, 1.0, (bool?)null);
			}
		}
		else
		{
			killProj = true;
		}
		if (killProj)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Dig, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		Vector2 usePos = ((Entity)((ModProjectile)this).Projectile).position;
		Vector2 rotVector = Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation - MathHelper.ToRadians(90f));
		usePos += rotVector * 16f;
		for (int k = 0; k < 15; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 150, default(Color), 1.35f);
			Main.dust[dust].noGravity = true;
		}
		for (int i = 0; i < 20; i++)
		{
			int dustIndex = Dust.NewDust(usePos, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 229, 0f, 0f, 100, default(Color), 1.25f);
			Dust obj = Main.dust[dustIndex];
			obj.position = (obj.position + ((Entity)((ModProjectile)this).Projectile).Center) / 2f;
			obj.velocity += rotVector * 2f;
			obj.velocity *= 0.5f;
			obj.noGravity = true;
			usePos -= rotVector * 8f;
		}
	}
}
