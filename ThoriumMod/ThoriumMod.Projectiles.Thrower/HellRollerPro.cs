using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles.Thrower;

public class HellRollerPro : ModProjectile
{
	public bool rotate = true;

	public bool reverse;

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 40;
		((Entity)((ModProjectile)this).Projectile).height = 40;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 260;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 20;
		height = 20;
		return true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, color * 0.35f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection <= 0), 0f);
		}
		return true;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		((HitModifiers)(ref modifiers)).HideCombatText();
		((ModProjectile)this).Projectile.ai[1] = ((ModProjectile)this).Projectile.damage;
		ref StatModifier finalDamage = ref modifiers.FinalDamage;
		finalDamage *= 0f;
		((HitModifiers)(ref modifiers)).DisableCrit();
		((ModProjectile)this).Projectile.Kill();
	}

	public override void AI()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		_ = Main.player[((ModProjectile)this).Projectile.owner];
		if (((ModProjectile)this).Projectile.timeLeft == 260 && ((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			rotate = false;
		}
		((ModProjectile)this).Projectile.spriteDirection = (rotate ? 1 : (-1));
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += (rotate ? 0.5f : (-0.5f));
		Projectile projectile2 = ((ModProjectile)this).Projectile;
		((Entity)projectile2).velocity = ((Entity)projectile2).velocity * ((!reverse) ? 0.95f : 1.15f);
		float magnitude = (float)Math.Sqrt(((Entity)((ModProjectile)this).Projectile).velocity.X * ((Entity)((ModProjectile)this).Projectile).velocity.X + ((Entity)((ModProjectile)this).Projectile).velocity.Y * ((Entity)((ModProjectile)this).Projectile).velocity.Y);
		if (magnitude < 0.2f && !reverse)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			((Entity)projectile3).velocity = ((Entity)projectile3).velocity * -1f;
			reverse = true;
			for (int i = 0; i < 4; i++)
			{
				int num6 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 6, 0f, 0f, 100, default(Color), 1.15f);
				Main.dust[num6].noGravity = true;
				Dust obj = Main.dust[num6];
				obj.velocity *= 0.75f;
				int num7 = Main.rand.Next(-55, 56);
				int num8 = Main.rand.Next(-55, 56);
				Main.dust[num6].position.X += num7;
				Main.dust[num6].position.Y += num8;
				Main.dust[num6].velocity.X = (0f - (float)num7) * 0.075f;
				Main.dust[num6].velocity.Y = (0f - (float)num8) * 0.075f;
			}
		}
		if (magnitude > 16f)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			((Entity)projectile4).velocity = ((Entity)projectile4).velocity * (16f / magnitude);
		}
		int hellRollerDustTrail = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 6, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 0, default(Color), 1.25f);
		Dust obj2 = Main.dust[hellRollerDustTrail];
		obj2.velocity *= -1.5f;
		Main.dust[hellRollerDustTrail].noGravity = true;
		if (reverse && ((ModProjectile)this).Projectile.timeLeft < 180 && ((ModProjectile)this).Projectile.timeLeft % 30 == 0)
		{
			((ModProjectile)this).Projectile.ai[0] += 1f;
			if (((ModProjectile)this).Projectile.ai[0] > 5f)
			{
				((ModProjectile)this).Projectile.ai[0] = 5f;
			}
			for (int j = 0; j < 16; j++)
			{
				int num9 = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 6, 0f, 0f, 100, default(Color), 1.35f);
				Main.dust[num9].noGravity = true;
				Dust obj3 = Main.dust[num9];
				obj3.velocity *= 0.75f;
				int num10 = Main.rand.Next(-55, 56);
				int num11 = Main.rand.Next(-55, 56);
				Main.dust[num9].position.X += num10;
				Main.dust[num9].position.Y += num11;
				Main.dust[num9].velocity.X = (0f - (float)num10) * 0.075f;
				Main.dust[num9].velocity.Y = (0f - (float)num11) * 0.075f;
			}
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.DD2_ExplosiveTrapExplode, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 16; k++)
		{
			int hellRollerDustBurst = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 6, (float)Main.rand.Next(-8, 10), (float)Main.rand.Next(-8, 10), 0, default(Color), 1f);
			Dust obj = Main.dust[hellRollerDustBurst];
			obj.velocity *= 4f;
			Main.dust[hellRollerDustBurst].noGravity = true;
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		int spawn = 0;
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		for (int i = 0; i < 1 + (int)((ModProjectile)this).Projectile.ai[0]; i++)
		{
			if (spawn == 0)
			{
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<HellRollerPro2>(), (int)((ModProjectile)this).Projectile.ai[1], ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)spawn, 0f, 0f);
			}
			else
			{
				float xPos = Utils.NextFloat(Main.rand, -1f, 1f);
				float yPos = Utils.NextFloat(Main.rand, -1f, 1f);
				while (xPos * xPos + yPos * yPos >= 1f)
				{
					xPos = Utils.NextFloat(Main.rand, -1f, 1f);
					yPos = Utils.NextFloat(Main.rand, -1f, 1f);
				}
				Projectile.NewProjectile(source, ((Entity)((ModProjectile)this).Projectile).Center.X + (float)(int)(xPos * 25f), ((Entity)((ModProjectile)this).Projectile).Center.Y + (float)(int)(yPos * 25f), 0f, 0f, ModContent.ProjectileType<HellRollerPro2>(), (int)((double)((ModProjectile)this).Projectile.ai[1] * (1.0 + (double)spawn * 0.1)), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)spawn, 0f, 0f);
			}
			spawn++;
		}
	}
}
