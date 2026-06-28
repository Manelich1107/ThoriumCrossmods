using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items;
using ThoriumMod.Items.Donate;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Bard;

public class OnemanQuartetPro : BardProjectile
{
	public int empower;

	public int empowerTimer;

	private float pitch;

	public override string Texture => "ThoriumMod/Empty";

	public override void SetStaticDefaults()
	{
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 24;
		((Entity)((ModProjectile)this).Projectile).height = 54;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.hide = true;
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
			Texture2D value = ((ModType)this).Mod.Assets.Request<Texture2D>("Projectiles/Bard/OnemanQuartetPro_Wheel", (AssetRequestMode)2).Value;
			Rectangle frame = Utils.Frame(value, 1, 6, 0, frameNum, 0, 0);
			Main.EntitySpriteDraw(value, wheelPos, (Rectangle?)frame, Color.White, 0f, new Vector2((float)offsetX, 9f), 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void AI()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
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
				modPlayer.inspirationRegenTimer = -60f;
				modPlayer.inspirationRegenBase = 0f;
				empowerTimer++;
				if (empowerTimer > 20 && empower < 5)
				{
					empower++;
					empowerTimer = 0;
					SoundEngine.PlaySound(ref SoundID.Item64, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					if (!modPlayer.accPitchHelper)
					{
						int cost = 2;
						if (modPlayer.bardResource >= cost)
						{
							modPlayer.bardResource -= cost;
						}
						else
						{
							player.channel = false;
						}
					}
				}
			}
			else if (((ModProjectile)this).Projectile.ai[0] == 0f)
			{
				((ModProjectile)this).Projectile.timeLeft = empower * 45;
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
		SoundEngine.PlaySound(ref SoundID.Item24, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Vector2 pos = default(Vector2);
			((Vector2)(ref pos))._002Ector(((Entity)((ModProjectile)this).Projectile).Center.X + (float)Main.rand.Next(-16, 16), ((Entity)((ModProjectile)this).Projectile).Center.Y + (float)Main.rand.Next(-20, 8));
			Vector2 vector25 = Main.MouseWorld - pos;
			float speed2 = 12f;
			float mag = ((Vector2)(ref vector25)).Length();
			if (mag > speed2)
			{
				mag = speed2 / mag;
				vector25 *= mag;
			}
			vector25 = Utils.RotatedByRandom(vector25, (double)MathHelper.ToRadians(10f));
			IEntitySource source_FromThis = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
			BardItem.ModifyPitch(((Entity)player).Center, Main.MouseWorld, ref pitch);
			PlaySound();
			(player.HeldItem.ModItem as OnemanQuartet)?.NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
			Projectile.NewProjectile(source_FromThis, pos, vector25, ModContent.ProjectileType<OnemanQuartetPro2>(), (int)((float)((ModProjectile)this).Projectile.damage * (1f + (float)empower * 0.05f)), 3f, ((ModProjectile)this).Projectile.owner, 0f, Utils.NextFloat(Main.rand, 0f, 1f), 0f);
		}
	}

	private void PlaySound()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ)
		{
			BardItem.PlaySound(Main.player[((ModProjectile)this).Projectile.owner], ThoriumSounds.Bard_Horn, pitch);
		}
	}
}
