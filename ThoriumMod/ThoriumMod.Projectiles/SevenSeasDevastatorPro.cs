using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Projectiles;

public class SevenSeasDevastatorPro : ModProjectile
{
	public override void SetStaticDefaults()
	{
		ThoriumCacheHandler.FlailProjectileIDCache.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 36;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.aiStyle = -1;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 26;
		height = 26;
		return true;
	}

	public override void AI()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_044d: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.dead && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		player.SetDummyItemTime(5);
		if (((ModProjectile)this).Projectile.alpha == 0)
		{
			player.ChangeDir(Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).Center.X > ((Entity)player).Center.X));
		}
		Vector2 vector15 = default(Vector2);
		((Vector2)(ref vector15))._002Ector(((Entity)((ModProjectile)this).Projectile).position.X + (float)((Entity)((ModProjectile)this).Projectile).width * 0.5f, ((Entity)((ModProjectile)this).Projectile).position.Y + (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		float num167 = ((Entity)player).position.X + (float)(((Entity)player).width / 2) - vector15.X;
		float num168 = ((Entity)player).position.Y + (float)(((Entity)player).height / 2) - vector15.Y;
		float num169 = (float)Math.Sqrt(num167 * num167 + num168 * num168);
		if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (num169 > 500f)
			{
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
			((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + 1.57f;
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] > 5f)
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
			if (((ModProjectile)this).Projectile.ai[1] > 8f)
			{
				((ModProjectile)this).Projectile.ai[1] = 8f;
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 10f)
			{
				((ModProjectile)this).Projectile.ai[1] = 15f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = ((Entity)((ModProjectile)this).Projectile).velocity.Y + 0.3f;
			}
			if (((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
			{
				((ModProjectile)this).Projectile.spriteDirection = -1;
			}
			else
			{
				((ModProjectile)this).Projectile.spriteDirection = 1;
			}
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 1f)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.rotation = (float)Math.Atan2(num168, num167) - 1.57f;
			if (num169 < 50f)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			num169 = 20f / num169;
			num167 *= num169;
			num168 *= num169;
			((Entity)((ModProjectile)this).Projectile).velocity.X = num167 * 1.5f;
			((Entity)((ModProjectile)this).Projectile).velocity.Y = num168 * 1.5f;
			((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X < 0f);
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.ai[0] != 1f && ((ModProjectile)this).Projectile.frameCounter >= 4)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
				int damage = (int)((double)((ModProjectile)this).Projectile.damage * 0.35);
				int type = ModContent.ProjectileType<SevenSeasDevastatorBubblePro>();
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), type, damage, 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), type, damage, 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), type, damage, 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				Projectile.NewProjectile(source_FromThis, ((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), type, damage, 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item109, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<AquaBoom>(), 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		((ModProjectile)this).Projectile.ai[0] = 1f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		SoundEngine.PlaySound(ref SoundID.Item10, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		for (int k = 0; k < 10; k++)
		{
			int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 176, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 0, default(Color), 1.2f);
			Main.dust[dust].noGravity = true;
		}
		((ModProjectile)this).Projectile.ai[0] = 1f;
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawChain(((Entity)((ModProjectile)this).Projectile).whoAmI, Main.player[((ModProjectile)this).Projectile.owner].MountedCenter, ((ModProjectile)this).Texture + "_Chain");
		return true;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		ProjectileExtras.DrawLikeVanilla(((ModProjectile)this).Projectile, Color.White * 0.5f * ((ModProjectile)this).Projectile.Opacity, ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Glowmask", (AssetRequestMode)2).Value);
	}
}
