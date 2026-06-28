using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class AntlionStaffPro : ModProjectile
{
	public float effectRotation;

	public const int effectFrameCount = 4;

	public int currentFrame;

	public bool attackAnimation;

	public override void SetStaticDefaults()
	{
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 36;
		((Entity)((ModProjectile)this).Projectile).height = 12;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.sentry = true;
		((ModProjectile)this).Projectile.tileCollide = true;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 36000;
		((ModProjectile)this).Projectile.netImportant = true;
	}

	public override void DrawBehind(int index, List<int> behindNPCsAndTiles, List<int> behindNPCs, List<int> behindProjectiles, List<int> overPlayers, List<int> overWiresUI)
	{
		behindNPCsAndTiles.Add(index);
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Minions/AntlionStaffPro_Effect", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(value, 1, 4, 0, currentFrame, 0, 0);
		Main.EntitySpriteDraw(value, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)frame, ((ModProjectile)this).Projectile.GetAlpha(lightColor), effectRotation, new Vector2(16f, 38f), ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		return Lighting.GetColor((int)(((Entity)((ModProjectile)this).Projectile).Center.X / 16f), (int)((((Entity)((ModProjectile)this).Projectile).Center.Y - 38f) / 16f));
	}

	public override void AI()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModProjectile)this).Projectile).velocity.Y += 1f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.Y > 16f)
		{
			((Entity)((ModProjectile)this).Projectile).velocity.Y = 16f;
		}
		Vector2 position = default(Vector2);
		((Vector2)(ref position))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X, ((Entity)((ModProjectile)this).Projectile).Center.Y - 26f);
		float maxDistSQ = 160000f;
		int index = -1;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (npc.CanBeChasedBy((object)null, false))
			{
				float distSQ = ((Entity)npc).DistanceSQ(position);
				if (distSQ < maxDistSQ && (Collision.CanHit(position, 1, 1, ((Entity)npc).Center, 1, 1) || Collision.CanHitLine(position, 1, 1, ((Entity)npc).Center, 1, 1)))
				{
					maxDistSQ = distSQ;
					index = i;
				}
			}
		}
		if (index != -1)
		{
			NPC npc2 = Main.npc[index];
			float rotationSpeed = 0.0075f;
			float rotationCap = 0.14f;
			int rotationDir = Utils.ToDirectionInt(((Entity)((ModProjectile)this).Projectile).Center.X < ((Entity)npc2).Center.X);
			effectRotation += rotationSpeed * (float)rotationDir;
			if (Math.Abs(effectRotation) > rotationCap)
			{
				effectRotation = (float)rotationDir * rotationCap;
			}
			((ModProjectile)this).Projectile.ai[1] += 1f;
			if (((ModProjectile)this).Projectile.ai[1] >= 70f)
			{
				attackAnimation = true;
			}
			if (((ModProjectile)this).Projectile.ai[1] >= 80f)
			{
				((ModProjectile)this).Projectile.ai[1] = 0f;
				if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
				{
					IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
					Vector2 targetPos = ((Entity)npc2).Center + ((Entity)npc2).velocity * 0.7f;
					Vector2 vector = targetPos - position;
					float speed = 12f;
					float mag = ((Vector2)(ref vector)).Length();
					if (mag > speed)
					{
						mag = speed / mag;
						vector *= mag;
					}
					MiscHelper.ModifyVelocityForGravity(position, targetPos, 0.1f, ref vector);
					Projectile.NewProjectile(source_FromThis, position, vector, ModContent.ProjectileType<AntlionStaffPro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
				}
			}
		}
		else
		{
			effectRotation = 0f;
			currentFrame = 0;
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
		if (!attackAnimation)
		{
			return;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 6)
		{
			currentFrame++;
			if (currentFrame >= 3)
			{
				attackAnimation = false;
				currentFrame = 0;
			}
			((ModProjectile)this).Projectile.frameCounter = 0;
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = false;
		return true;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Projectile projectile = ((ModProjectile)this).Projectile;
		((Entity)projectile).position = ((Entity)projectile).position + ((Entity)((ModProjectile)this).Projectile).velocity;
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		return false;
	}
}
