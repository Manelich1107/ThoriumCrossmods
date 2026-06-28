using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public abstract class RodofFlockingProBase : ModProjectile
{
	public float intValue;

	public float intValue2;

	public bool flyingBack;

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
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Sets.MinionShot[((ModProjectile)this).Projectile.type] = true;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = DamageClass.Magic;
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 10;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ContinuouslyUpdateDamageStats = true;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (HasLocation && !flyingBack)
		{
			Texture2D texture2D = TextureAssets.Projectile[((ModProjectile)this).Projectile.type].Value;
			Rectangle frame = Utils.Frame(texture2D, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
			Vector2 drawOrigin = default(Vector2);
			((Vector2)(ref drawOrigin))._002Ector((float)texture2D.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
			for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
			{
				Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
				Color color = ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
				Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, color * 0.4f, ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		width = 20;
		height = 20;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		flyingBack = true;
		return false;
	}

	public sealed override void ModifyDamageHitbox(ref Rectangle hitbox)
	{
		((Rectangle)(ref hitbox)).Inflate(8, 8);
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((HitModifiers)(ref modifiers)).HitDirectionOverride = ((!(((Entity)target).Center.X < ((Entity)player).Center.X)) ? 1 : (-1));
	}

	public override void AI()
	{
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Unknown result type (might be due to invalid IL or missing references)
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		((ModProjectile)this).Projectile.spriteDirection = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).velocity.X <= 0f);
		for (int j = 0; j < Main.maxItems; j++)
		{
			Item item = Main.item[j];
			if (((Entity)item).active && item.noGrabDelay == 0 && !item.beingGrabbed && item.shimmerTime == 0f && (!item.shimmered || !(((Vector2)(ref ((Entity)item).velocity)).LengthSquared() >= 0.040000003f)) && ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)item).Center) < 2500f && Collision.CanHit(((Entity)player).Center, 1, 1, ((Entity)item).Center, 1, 1))
			{
				((Entity)item).Center = ((Entity)player).Center;
			}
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
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, 132, (float)Main.rand.Next(-3, 3), (float)Main.rand.Next(-3, 3), 150, default(Color), 0.75f);
				Main.dust[dust].noGravity = true;
				Main.dust[dust].noLight = true;
			}
			float num102 = 25f;
			for (int i = 0; (float)i < num102; i++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(4f, 4f);
				vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
				int num104 = Dust.NewDust(Location, 0, 0, 88, 0f, 0f, 0, default(Color), 1f);
				Main.dust[num104].scale = 1.15f;
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = Location + vector12;
				Main.dust[num104].velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 1f;
			}
			SoundEngine.PlaySound(ref SoundID.Item32, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		}
		if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(Location) <= 100f)
		{
			flyingBack = true;
			Vector2 vector13 = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			float speed2 = 12f;
			float mag2 = ((Vector2)(ref vector13)).Length();
			if (mag2 > speed2)
			{
				mag2 = speed2 / mag2;
				vector13 *= mag2;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = vector13;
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
					((Entity)((ModProjectile)this).Projectile).velocity.X = (((Entity)((ModProjectile)this).Projectile).velocity.X * 20f + num545) / 21f;
					((Entity)((ModProjectile)this).Projectile).velocity.Y = (((Entity)((ModProjectile)this).Projectile).velocity.Y * 20f + num546) / 21f;
				}
				else
				{
					if (((Entity)((ModProjectile)this).Projectile).velocity.X == 0f && ((Entity)((ModProjectile)this).Projectile).velocity.Y == 0f)
					{
						((Entity)((ModProjectile)this).Projectile).velocity.X = -0.15f;
						((Entity)((ModProjectile)this).Projectile).velocity.Y = -0.05f;
					}
					Projectile projectile = ((ModProjectile)this).Projectile;
					((Entity)projectile).velocity = ((Entity)projectile).velocity * 1.01f;
				}
				((ModProjectile)this).Projectile.friendly = false;
				((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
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
						Projectile projectile2 = ((ModProjectile)this).Projectile;
						((Entity)projectile2).velocity = ((Entity)projectile2).velocity * 1.05f;
					}
				}
				((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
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
			((ModProjectile)this).Projectile.rotation = ((Entity)((ModProjectile)this).Projectile).velocity.X * 0.05f;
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
				float num552 = 12f;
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
			if (((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)player).Center) <= 1225f)
			{
				flyingBack = false;
				Location = Vector2.Zero;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
		oldLocation = Location;
	}

	public override void PostAI()
	{
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 4)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.frame++;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (((ModProjectile)this).Projectile.frame >= Main.projFrames[((ModProjectile)this).Projectile.type])
		{
			((ModProjectile)this).Projectile.frame = 0;
		}
	}
}
