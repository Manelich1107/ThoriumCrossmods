using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class GeomancersBrushPro : ThoriumProjectile
{
	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 28;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 68;
		((Entity)((ModProjectile)this).Projectile).height = 64;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Color color = Main.DiscoColor;
		((Color)(ref color)).A = 50;
		return color * 0.75f;
	}

	public override void AI()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 vector = player.RotatedRelativePoint(player.MountedCenter, true, true);
		float num = 0f;
		if (((ModProjectile)this).Projectile.spriteDirection == -1)
		{
			num = (float)Math.PI;
		}
		int num29 = ((ModProjectile)this).Projectile.frame + 1;
		((ModProjectile)this).Projectile.frame = num29;
		if (num29 >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.soundDelay--;
		if (((ModProjectile)this).Projectile.soundDelay <= 0)
		{
			SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			((ModProjectile)this).Projectile.soundDelay = 12;
		}
		if (player.channel && !player.noItems && !player.CCed)
		{
			if (player.TryGetMousePosition(out var mousePosition))
			{
				float scaleFactor6 = 1f;
				Item heldItem = player.HeldItem;
				if (heldItem.shoot == ((ModProjectile)this).Projectile.type)
				{
					scaleFactor6 = heldItem.shootSpeed * ((ModProjectile)this).Projectile.scale;
				}
				Vector2 vector20 = mousePosition - vector;
				((Vector2)(ref vector20)).Normalize();
				if (Utils.HasNaNs(vector20))
				{
					vector20 = Vector2.UnitX * (float)((Entity)player).direction;
				}
				vector20 *= scaleFactor6;
				((Entity)((ModProjectile)this).Projectile).velocity = vector20;
				if (Collision.CanHit(((Entity)player).Center, 1, 1, mousePosition, 1, 1))
				{
					ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
					int alpha = ((thoriumPlayer.itemGeomancersBrushStage == GeomancersBrushStage.Wind) ? 255 : 0);
					int dustType = thoriumPlayer.itemGeomancersBrushStage switch
					{
						GeomancersBrushStage.Earth => 157, 
						GeomancersBrushStage.Wind => 15, 
						_ => 259, 
					};
					Vector2 offset = default(Vector2);
					((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-25, 26), (float)Main.rand.Next(-25, 26));
					Dust obj = Dust.NewDustDirect(mousePosition + offset, 10, 10, dustType, 0f, 0f, alpha, default(Color), 0.75f);
					obj.noGravity = true;
					obj.velocity = -offset * 0.05f;
					((ModProjectile)this).Projectile.ai[1] += 1f;
					if (((ModProjectile)this).Projectile.ai[1] > 45f)
					{
						((ModProjectile)this).Projectile.ai[1] = 0f;
						if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
						{
							Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), mousePosition, Vector2.Zero, ModContent.ProjectileType<GeomancersBrushPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)thoriumPlayer.itemGeomancersBrushStage, 0f, 0f);
							((ModProjectile)this).Projectile.Kill();
						}
					}
				}
			}
		}
		else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Vector2 vector21 = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * 3f;
		if (Utils.NextBool(Main.rand, 3))
		{
			int num31 = Dust.NewDust(vector21 - ((Entity)((ModProjectile)this).Projectile).Size / 2f, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 16, ((Entity)((ModProjectile)this).Projectile).velocity.X, ((Entity)((ModProjectile)this).Projectile).velocity.Y, 150, default(Color), 1.35f);
			Main.dust[num31].noGravity = true;
			Dust obj2 = Main.dust[num31];
			obj2.position -= ((Entity)((ModProjectile)this).Projectile).velocity;
			Main.dust[num31].shader = GameShaders.Armor.GetSecondaryShader(75, Main.LocalPlayer);
		}
		((Entity)((ModProjectile)this).Projectile).position = player.RotatedRelativePoint(player.MountedCenter, true, true) - ((Entity)((ModProjectile)this).Projectile).Size / 2f;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + num;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		((ModProjectile)this).Projectile.timeLeft = 2;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		player.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)((Entity)((ModProjectile)this).Projectile).direction);
	}
}
