using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public abstract class StellarRodProBase : ModProjectile
{
	public float intValue;

	public float intValue2;

	public bool flyingBack;

	public float followFloat;

	public float orbScale;

	public bool shift;

	public Vector2 oldLocation = Vector2.Zero;

	public Vector2 Location
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			return new Vector2(((ModProjectile)this).Projectile.ai[0], ((ModProjectile)this).Projectile.ai[1]);
		}
		set
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			((ModProjectile)this).Projectile.ai[0] = value.X;
			((ModProjectile)this).Projectile.ai[1] = value.Y;
		}
	}

	public bool HasLocation => Location != Vector2.Zero;

	public void SetLocation(Vector2 location)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Location = location;
		((ModProjectile)this).Projectile.NetSync();
	}

	public override void SetStaticDefaults()
	{
		Sets.MinionShot[((ModProjectile)this).Projectile.type] = true;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 32;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ContinuouslyUpdateDamageStats = true;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public sealed override bool PreDraw(ref Color lightColor)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		if (HasLocation && !flyingBack)
		{
			Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
			{
				Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)null, Color.White * 0.25f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		Main.EntitySpriteDraw(ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_0", (AssetRequestMode)2).Value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, Color.White * (0.25f + orbScale), 0f, ((Entity)((ModProjectile)this).Projectile).Size / 2f, 1f + orbScale, (SpriteEffects)0, 0f);
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		flyingBack = true;
		return false;
	}

	public override void AI()
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_093b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0940: Unknown result type (might be due to invalid IL or missing references)
		//IL_0944: Unknown result type (might be due to invalid IL or missing references)
		//IL_0950: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Unknown result type (might be due to invalid IL or missing references)
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_0756: Unknown result type (might be due to invalid IL or missing references)
		//IL_075a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0766: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X <= 0f);
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.rotation += 0.05f;
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) > 22500f)
		{
			followFloat = 10f;
		}
		else
		{
			followFloat = 0f;
		}
		orbScale += ((!shift) ? 0.025f : (-0.025f));
		if (orbScale > 0.25f && !shift)
		{
			shift = true;
		}
		if (orbScale <= 0f)
		{
			shift = false;
		}
		if (HasLocation && oldLocation != Location)
		{
			Vector2 vector = Location - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed = 15f;
			float mag = ((Vector2)(ref vector)).Length();
			if (mag > speed)
			{
				mag = speed / mag;
				vector *= mag;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = vector;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.friendly = true;
			for (int k = 0; k < 5; k++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 87, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 150, default(Color), 0.75f);
				Main.dust[dust].noGravity = true;
				Main.dust[dust].noLight = true;
			}
			float num102 = 25f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(4f, 4f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				int num104 = Dust.NewDust(Location, 0, 0, 87, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.15f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = Location + vector12;
				Main.dust[num104].velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
			SoundEngine.PlaySound(ref SoundID.Item32, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(Location) <= 100f)
		{
			Vector2 vector13 = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed2 = 12f;
			float mag2 = ((Vector2)(ref vector13)).Length();
			if (mag2 > speed2)
			{
				mag2 = speed2 / mag2;
				vector13 *= mag2;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = vector13;
			if (!flyingBack)
			{
				flyingBack = true;
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Vector2.Zero, ModContent.ProjectileType<StellarRodPro4>(), (int)((float)((ModProjectile)this).Projectile.damage * 1.5f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
			}
		}
		if (!HasLocation && !flyingBack)
		{
			float num533 = ((Entity)((ModProjectile)this).Projectile).position.X;
			float num534 = ((Entity)((ModProjectile)this).Projectile).position.Y;
			int num536 = 500;
			if (intValue != 0f || ((ModProjectile)this).Projectile.friendly)
			{
				num536 = 1400;
			}
			if (Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - ((Entity)player).Center.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - ((Entity)player).Center.Y) > (float)num536)
			{
				intValue2 = 1f;
			}
			((ModProjectile)this).Projectile.tileCollide = false;
			if (0 == 0)
			{
				((ModProjectile)this).Projectile.friendly = true;
				float num544 = 8f;
				if (intValue2 == 1f)
				{
					num544 = 12f;
				}
				Vector2 vector41 = ((Entity)((ModProjectile)this).Projectile).Center;
				float num545 = ((Entity)player).Center.X - vector41.X;
				float num546 = ((Entity)player).Center.Y - vector41.Y - 60f;
				float num547 = (float)Math.Sqrt(num545 * num545 + num546 * num546);
				if (num547 < 100f && intValue2 == 1f && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
				{
					intValue2 = 0f;
				}
				if (num547 > 2000f)
				{
					((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
				}
				if (num547 > 70f)
				{
					num547 = num544 / num547;
					num545 *= num547;
					num546 *= num547;
					((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * (10f + followFloat) + num545) / 21f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * (10f + followFloat) + num546) / 21f;
				}
				else
				{
					if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = -0.15f;
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -0.05f;
					}
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 1.01f;
				}
				((ModProjectile)this).Projectile.friendly = false;
				if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2f)
				{
					((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
					return;
				}
			}
			else
			{
				if (intValue == -1f)
				{
					intValue = 17f;
				}
				if (intValue > 0f)
				{
					intValue -= 1f;
				}
				if (intValue == 0f)
				{
					((ModProjectile)this).Projectile.friendly = true;
					float num548 = 8f;
					Vector2 vector42 = ((Entity)((ModProjectile)this).Projectile).Center;
					float num549 = num533 - vector42.X;
					float num550 = num534 - vector42.Y;
					float num551 = (float)Math.Sqrt(num549 * num549 + num550 * num550);
					if (num551 < 100f)
					{
						num548 = 10f;
					}
					num551 = num548 / num551;
					num549 *= num551;
					num550 *= num551;
					((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 14f + num549) / 15f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 14f + num550) / 15f;
				}
				else
				{
					((ModProjectile)this).Projectile.friendly = false;
					if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.Y) < 10f)
					{
						Projectile projectile3 = ((ModProjectile)this).Projectile;
						((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 1.05f;
					}
				}
				if (Math.Abs(((Entity)((ModProjectile)this).Projectile).velocity.X) > 0.2f)
				{
					((ModProjectile)this).Projectile.spriteDirection = -((Entity)((ModProjectile)this).Projectile).direction;
					return;
				}
			}
		}
		else if (flyingBack)
		{
			((ModProjectile)this).Projectile.tileCollide = false;
			float playerX = ((Entity)((ModProjectile)this).Projectile).Center.X;
			float playerY = ((Entity)((ModProjectile)this).Projectile).Center.Y;
			float dist = 750f;
			bool hasPlayerToFlyBackTo = false;
			if (((Entity)player).active && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) < dist * dist)
			{
				playerX = ((Entity)player).Center.X;
				playerY = ((Entity)player).Center.Y;
				hasPlayerToFlyBackTo = true;
			}
			if (hasPlayerToFlyBackTo)
			{
				float num552 = 10f;
				((ModProjectile)this).Projectile.extraUpdates = 1;
				Vector2 vector43 = ((Entity)((ModProjectile)this).Projectile).Center;
				float num553 = playerX - vector43.X;
				float num554 = playerY - vector43.Y;
				float num555 = (float)Math.Sqrt(num553 * num553 + num554 * num554);
				if (num555 > 0f)
				{
					num555 = num552 / num555;
				}
				num553 *= num555;
				num554 *= num555;
				((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num553) / 21f;
				((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num554) / 21f;
			}
			else
			{
				((ModProjectile)this).Projectile.extraUpdates = 0;
			}
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) <= 1225f)
			{
				flyingBack = false;
				Location = Vector2.Zero;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		oldLocation = Location;
	}
}
