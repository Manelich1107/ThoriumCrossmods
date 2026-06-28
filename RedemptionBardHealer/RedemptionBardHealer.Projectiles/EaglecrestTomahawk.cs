using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace RedemptionBardHealer.Projectiles;

public class EaglecrestTomahawk : ModProjectile
{
	public override string Texture => "RedemptionBardHealer/Items/EaglecrestTomahawk";

	public override void SetStaticDefaults()
	{
		Mod mor = default(Mod);
		if (ModLoader.TryGetMod("Redemption", ref mor))
		{
			mor.Call(new object[3]
			{
				"addElementProj",
				5,
				((ModProjectile)this).Projectile.type
			});
		}
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Throwing;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		Dust obj = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 20f * ((ModProjectile)this).Projectile.scale, 1, (Vector2?)Vector2.Zero, 0, Color.Brown, ((ModProjectile)this).Projectile.scale);
		obj.noGravity = true;
		obj.scale = Utils.NextFloat(Main.rand, 0.6f, 0.9f) * ((ModProjectile)this).Projectile.scale;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && ((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			if (player.itemAnimation < player.itemAnimationMax / 4)
			{
				((ModProjectile)this).Projectile.ai[0] += 1f;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center) * ((Vector2)(ref ((Entity)((ModProjectile)this).Projectile).velocity)).Length();
			NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModProjectile)this).Projectile.ai[0] > 0f)
		{
			((ModProjectile)this).Projectile.extraUpdates = 1;
			((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.rotation += (float)Math.PI / 10f * (float)((ModProjectile)this).Projectile.spriteDirection;
			if ((((ModProjectile)this).Projectile.ai[0] += 1f) > 30f)
			{
				((Entity)((ModProjectile)this).Projectile).velocity.Y += 0.21f;
				Projectile projectile2 = ((ModProjectile)this).Projectile;
				((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 0.99f;
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 2f)
			{
				SoundEngine.PlaySound(ref SoundID.Item1, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			return;
		}
		float animationTime = MathHelper.SmoothStep(1f, 0f, (float)player.itemAnimation / (float)player.itemAnimationMax);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		((ModProjectile)this).Projectile.spriteDirection = (((Entity)((ModProjectile)this).Projectile).direction = ((Entity)player).direction);
		animationTime *= 2f;
		bool halfSwing = false;
		if (animationTime > 1f)
		{
			animationTime = MathHelper.SmoothStep(1f, 0f, animationTime - 1f);
			halfSwing = true;
		}
		player.compositeFrontArm.enabled = true;
		player.compositeFrontArm.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - MathHelper.Lerp((float)Math.PI / 2f, 3.926991f, animationTime) * (float)((Entity)player).direction;
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI * 3f / 4f * animationTime * (float)((Entity)player).direction;
		if ((float)((Entity)player).direction < 0f)
		{
			player.compositeFrontArm.rotation -= (float)Math.PI;
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.rotation -= (float)Math.PI;
		}
		if (halfSwing)
		{
			Projectile projectile4 = ((ModProjectile)this).Projectile;
			projectile4.rotation += (float)Math.PI / 2f * MathHelper.Lerp(1f, 0f, animationTime * 2f - 1f) * (float)((Entity)player).direction;
		}
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) - Utils.RotatedBy(Vector2.UnitY, (double)((ModProjectile)this).Projectile.rotation, default(Vector2)) * 16f * ((ModProjectile)this).Projectile.scale;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Bottom, Vector2.Zero, ModContent.ProjectileType<EaglecrestTomahawkBlast>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			((Entity)Main.projectile[p]).Bottom = ((Entity)Main.projectile[p]).Center;
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return true;
		}
		int p = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_Death((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<EaglecrestTomahawkBlast>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		if (((Entity)((ModProjectile)this).Projectile).velocity.X != oldVelocity.X)
		{
			if (oldVelocity.X > 0f)
			{
				((Entity)Main.projectile[p]).Right = ((Entity)((ModProjectile)this).Projectile).Right;
				Main.projectile[p].ai[2] = -(float)Math.PI / 2f;
			}
			else if (oldVelocity.X < 0f)
			{
				((Entity)Main.projectile[p]).Left = ((Entity)((ModProjectile)this).Projectile).Left;
				Main.projectile[p].ai[2] = (float)Math.PI / 2f;
			}
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y != oldVelocity.Y)
		{
			if (oldVelocity.Y < 0f)
			{
				((Entity)Main.projectile[p]).Top = ((Entity)((ModProjectile)this).Projectile).Top;
				Main.projectile[p].ai[2] = (float)Math.PI;
			}
			else if (oldVelocity.Y > 0f)
			{
				((Entity)Main.projectile[p]).Bottom = ((Entity)((ModProjectile)this).Projectile).Bottom;
			}
		}
		Projectile obj = Main.projectile[p];
		((Entity)obj).Center = ((Entity)obj).Center + oldVelocity;
		NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		return true;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		for (int i = 0; i < Main.rand.Next(7, 11); i++)
		{
			Dust dust = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 1, (Vector2?)(Utils.NextVector2Circular(Main.rand, 2f, 2f) - ((Entity)((ModProjectile)this).Projectile).velocity * 0.3f), 0, Color.Brown, ((ModProjectile)this).Projectile.scale);
			dust.position += Vector2.Normalize(dust.velocity) * Utils.NextVector2Circular(Main.rand, (float)((Entity)((ModProjectile)this).Projectile).width, (float)((Entity)((ModProjectile)this).Projectile).height) * 0.5f;
			dust.scale = Utils.NextFloat(Main.rand, 1.2f, 1.4f) * ((ModProjectile)this).Projectile.scale;
		}
		if (((ModProjectile)this).Projectile.ai[0] > 30f)
		{
			SoundEngine.PlaySound(ref SoundID.DeerclopsRubbleAttack, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)Main.player[((ModProjectile)this).Projectile.owner]).Center, Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).oldVelocity), MathHelper.Clamp(((ModProjectile)this).Projectile.ai[0] - 30f, 0f, 100f) * 0.05f, 12f, 60, MathHelper.Clamp(((ModProjectile)this).Projectile.ai[0] - 30f, 0f, 100f) * 0.016f, "Eaglecrest Tomahawk"));
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, lightColor, ((ModProjectile)this).Projectile.rotation - (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI / 4f), Utils.Size(texture) * 0.5f - Vector2.UnitY * 6f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, new Color(250, 250, 250, 0), ((ModProjectile)this).Projectile.rotation - (float)((ModProjectile)this).Projectile.spriteDirection * ((float)Math.PI / 4f), Utils.Size(texture) * 0.5f - Vector2.UnitY * 6f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage *= 1f + MathHelper.Clamp(((ModProjectile)this).Projectile.ai[0] - 30f, 0f, 100f) * 0.05f;
	}

	public override bool ShouldUpdatePosition()
	{
		return ((ModProjectile)this).Projectile.ai[0] > 0f;
	}

	public override bool? CanDamage()
	{
		if (!(((ModProjectile)this).Projectile.ai[0] > 0f))
		{
			return false;
		}
		return null;
	}
}
