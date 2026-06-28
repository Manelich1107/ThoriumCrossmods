using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class DistressCallerProBeam : ModProjectile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static TileActionAttempt _003C0_003E__CutTiles;
	}

	public const int MaxTimeLeft = 36000;

	internal const float charge = 60f;

	public const float LaserLengthMax = 1000f;

	public int ParentIdentity
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public int ChargeTimer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public float LaserLength
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public int ParentIndex
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value + 1;
		}
	}

	public override void SetStaticDefaults()
	{
		Sets.SentryShot[((ModProjectile)this).Projectile.type] = true;
		Sets.DrawScreenCheckFluff[((ModProjectile)this).Projectile.type] = 1000;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 18;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.netImportant = true;
		((ModProjectile)this).Projectile.ContinuouslyUpdateDamageStats = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 30;
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void OnSpawn(IEntitySource source)
	{
		EntitySource_Parent parentSource = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parentSource != null)
		{
			Entity entity = parentSource.Entity;
			Projectile parent = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parent != null)
			{
				ParentIdentity = parent.identity;
			}
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		float chargeRatio = Math.Min(ChargeTimer, 60f) / 60f;
		chargeRatio = Math.Max(chargeRatio, 0.2f);
		if (chargeRatio < 1f)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= chargeRatio;
		}
	}

	public override void AI()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		if (ParentIdentity <= -1 || ParentIdentity > Main.maxProjectiles)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Projectile parent = null;
		if (ParentIndex <= -1 && ProjectileHelper.NetGetProjectile(((ModProjectile)this).Projectile.owner, ParentIdentity, ModContent.ProjectileType<DistressCallerPro>(), out var index) != null)
		{
			ParentIndex = index;
		}
		if (ParentIndex > -1 && ParentIndex <= Main.maxProjectiles)
		{
			parent = Main.projectile[ParentIndex];
		}
		if (parent == null)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		parent = Main.projectile[ParentIndex];
		if (!((Entity)parent).active || parent.type != ModContent.ProjectileType<DistressCallerPro>())
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		ChargeTimer++;
		if (ChargeTimer == 2)
		{
			((ModProjectile)this).Projectile.friendly = true;
		}
		if (((ModProjectile)this).Projectile.timeLeft <= 10)
		{
			((ModProjectile)this).Projectile.timeLeft = 36000;
		}
		if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
		{
			((Entity)((ModProjectile)this).Projectile).velocity = Vector2.UnitY;
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Normalize(((Entity)((ModProjectile)this).Projectile).velocity);
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) - (float)Math.PI / 2f;
		float[] sampleArray = new float[2];
		Collision.LaserScan(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity, 0f, 1000f, sampleArray);
		float sampledLength = 0f;
		for (int i = 0; i < sampleArray.Length; i++)
		{
			sampledLength += sampleArray[i];
		}
		sampledLength /= (float)sampleArray.Length;
		float amount = 0.75f;
		LaserLength = MathHelper.Lerp(LaserLength, sampledLength, amount);
		Vector2 endPoint = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * (LaserLength - 14f);
		Vector2 vector79 = default(Vector2);
		for (int j = 0; j < 2; j++)
		{
			float num809 = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (Utils.NextBool(Main.rand, 2) ? (-1f) : 1f) * ((float)Math.PI / 2f);
			float num810 = (float)Main.rand.NextDouble() * 2f + 2f;
			((Vector2)(ref vector79))._002Ector((float)Math.Cos(num809) * num810, (float)Math.Sin(num809) * num810);
			int num811 = Dust.NewDust(endPoint, 0, 0, 89, vector79.X, vector79.Y, 0, default(Color), 1f);
			Main.dust[num811].noGravity = true;
			Main.dust[num811].scale = 1.7f;
		}
		if (Utils.NextBool(Main.rand, 5))
		{
			Vector2 value29 = Utils.RotatedBy(((Entity)((ModProjectile)this).Projectile).velocity, 1.5707963705062866, default(Vector2)) * ((float)Main.rand.NextDouble() - 0.5f) * (float)((Entity)((ModProjectile)this).Projectile).width;
			int num812 = Dust.NewDust(endPoint + value29 - Vector2.One * 4f, 8, 8, 31, 0f, 0f, 100, default(Color), 1.5f);
			Dust obj = Main.dust[num812];
			obj.velocity *= 0.5f;
			Main.dust[num812].velocity.Y = 0f - Math.Abs(Main.dust[num812].velocity.Y);
		}
	}

	public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		float collisionPoint = 0f;
		return Collision.CheckAABBvLineCollision(Utils.TopLeft(targetHitbox), Utils.Size(targetHitbox), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * LaserLength, (float)projHitbox.Width, ref collisionPoint);
	}

	public override bool? CanCutTiles()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		DelegateMethods.tilecut_0 = (TileCuttingContext)2;
		Vector2 center = ((Entity)((ModProjectile)this).Projectile).Center;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center + ((Entity)((ModProjectile)this).Projectile).velocity * LaserLength;
		float num = (float)((Entity)((ModProjectile)this).Projectile).width * ((ModProjectile)this).Projectile.scale * 2f;
		object obj = _003C_003EO._003C0_003E__CutTiles;
		if (obj == null)
		{
			TileActionAttempt val2 = DelegateMethods.CutTiles;
			_003C_003EO._003C0_003E__CutTiles = val2;
			obj = (object)val2;
		}
		Utils.PlotTileLine(center, val, num, (TileActionAttempt)obj);
		return true;
	}

	private static float easeInOutQuad(float x)
	{
		if (!(x < 0.5f))
		{
			return 1f - (float)Math.Pow(-2f * x + 2f, 2.0) / 2f;
		}
		return 2f * x * x;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModProjectile)this).Projectile).velocity == Vector2.Zero)
		{
			return false;
		}
		Texture2D texture = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
		Texture2D textureBeam = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Beam", (AssetRequestMode)2).Value;
		Texture2D textureEnd = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_End", (AssetRequestMode)2).Value;
		float length = LaserLength;
		Color color = Color.White * 0.8f;
		Vector2 startPosition = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
		Rectangle? sourceRect = null;
		float chargeRatio = Math.Min(ChargeTimer, 60f) / 60f;
		chargeRatio = easeInOutQuad(chargeRatio);
		chargeRatio = Utils.Remap(chargeRatio, 0f, 1f, 0f, 0.8f, true);
		Main.EntitySpriteDraw(texture, startPosition, sourceRect, color, ((ModProjectile)this).Projectile.rotation, Utils.Size(texture) / 2f, new Vector2(chargeRatio / 60f, 1f), (SpriteEffects)0, 0f);
		length -= (float)(texture.Height / 2 + textureEnd.Height) * ((ModProjectile)this).Projectile.scale;
		Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
		position += ((Entity)((ModProjectile)this).Projectile).velocity * ((ModProjectile)this).Projectile.scale * (float)texture.Height / 2f;
		if (length > 0f)
		{
			float step = 0f;
			Rectangle frame = default(Rectangle);
			((Rectangle)(ref frame))._002Ector(0, 16 * (((ModProjectile)this).Projectile.timeLeft / 3 % 5), textureBeam.Width, 16);
			while (step + 1f < length)
			{
				if (length - step < (float)frame.Height)
				{
					frame.Height = (int)(length - step);
				}
				Main.EntitySpriteDraw(textureBeam, position - Main.screenPosition, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, new Vector2((float)(frame.Width / 2), 0f), new Vector2(chargeRatio, 1f), (SpriteEffects)0, 0f);
				step += (float)frame.Height * ((ModProjectile)this).Projectile.scale;
				position += ((Entity)((ModProjectile)this).Projectile).velocity * (float)frame.Height * ((ModProjectile)this).Projectile.scale;
				frame.Y += 16;
				if (frame.Y + frame.Height > textureBeam.Height)
				{
					frame.Y = 0;
				}
			}
		}
		Main.EntitySpriteDraw(textureEnd, position - Main.screenPosition, (Rectangle?)null, color, ((ModProjectile)this).Projectile.rotation, Utils.Top(Utils.Frame(textureEnd, 1, 1, 0, 0, 0, 0)), new Vector2(chargeRatio, 1f), (SpriteEffects)0, 0f);
		return false;
	}
}
