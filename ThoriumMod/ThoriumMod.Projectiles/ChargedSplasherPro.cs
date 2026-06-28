using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ChargedSplasherPro : ModProjectile
{
	public int offsetX;

	public int counter;

	public int empower;

	public int empowerTimer;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 6;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 54;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).DrawOriginOffsetY = -18;
	}

	public override void PostDraw(Color lightColor)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		int offsetX = ((((Entity)player).direction > 0) ? 37 : (-21));
		Vector2 wheelPos = ((Entity)player).Center - Main.screenPosition + new Vector2(0f, player.gfxOffY);
		int frameNum = ((((ModProjectile)this).Projectile.ai[0] != 0f) ? (1 + ((ModProjectile)this).Projectile.timeLeft / 60) : empower);
		if (frameNum > -1)
		{
			Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Wheel", (AssetRequestMode)2).Value;
			Rectangle frame = Utils.Frame(value, 1, 6, 0, frameNum, 0, 0);
			Main.EntitySpriteDraw(value, wheelPos, (Rectangle?)frame, Color.White, 0f, new Vector2((float)offsetX, 9f), 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void AI()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && (player.dead || !((Entity)player).active))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Vector2 vector24 = player.RotatedRelativePoint(player.MountedCenter, true, true);
		if (player.TryGetMousePosition(out var mousePosition))
		{
			float speed = player.HeldItem.shootSpeed * ((ModProjectile)this).Projectile.scale;
			Vector2 toMouse = mousePosition - vector24;
			if (((Vector2)(ref toMouse)).Length() > speed)
			{
				((Vector2)(ref toMouse)).Normalize();
				toMouse *= speed;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = toMouse;
			if (player.channel && !player.noItems && !player.CCed)
			{
				empowerTimer++;
				if (empowerTimer > 30 && empower < 5)
				{
					empower++;
					empowerTimer = 0;
					SoundEngine.PlaySound(ref SoundID.Item85, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				((ModProjectile)this).Projectile.timeLeft = empower * 60;
				((ModProjectile)this).Projectile.ai[0] = 1f;
			}
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = 2;
		player.itemAnimation = 2;
		if (((Entity)player).direction == 1)
		{
			((Entity)((ModProjectile)this).Projectile).position.X = vector24.X - 4f - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		}
		else
		{
			((Entity)((ModProjectile)this).Projectile).position.X = vector24.X - 12f - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		}
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction);
		((Entity)((ModProjectile)this).Projectile).position.Y = vector24.Y + 8f - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((ModProjectile)this).Projectile.rotation = (float)(Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y, ((Entity)((ModProjectile)this).Projectile).velocity.X) + 1.5700000524520874);
		player.itemRotation = (float)Math.Atan2(((Entity)((ModProjectile)this).Projectile).velocity.Y * (float)((Entity)((ModProjectile)this).Projectile).direction, ((Entity)((ModProjectile)this).Projectile).velocity.X * (float)((Entity)((ModProjectile)this).Projectile).direction);
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * (1f + (float)Main.rand.Next(-3, 4) * 0.01f);
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if (!(((ModProjectile)this).Projectile.ai[1] > 4f))
		{
			return;
		}
		((ModProjectile)this).Projectile.ai[1] = 0f;
		SoundEngine.PlaySound(ref SoundID.Item118, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			Vector2 pos = ((Entity)((ModProjectile)this).Projectile).Center;
			Vector2 vector25 = Main.MouseWorld - pos;
			float speed2 = 13f;
			float mag = ((Vector2)(ref vector25)).Length();
			if (mag > speed2)
			{
				mag = speed2 / mag;
				vector25 *= mag;
			}
			vector25 = Utils.RotatedByRandom(vector25, (double)MathHelper.ToRadians(8f));
			Vector2 muzzleOffset = Vector2.Normalize(vector25) * 28f;
			if (Collision.CanHit(pos, 1, 1, pos + muzzleOffset, 1, 1))
			{
				pos += muzzleOffset;
			}
			Projectile.NewProjectile(source_FromThis, pos, vector25, 587, (int)((float)((ModProjectile)this).Projectile.damage * (1f + (float)empower * 0.05f)), 3f, ((ModProjectile)this).Projectile.owner, 0f, Utils.NextFloat(Main.rand, 0f, 1f), 0f);
		}
	}

	public override void PostAI()
	{
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			((ModProjectile)this).Projectile.frame = 0;
			return;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		projectile.frameCounter++;
		if (((ModProjectile)this).Projectile.frameCounter > 2)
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
