using System;
using System.IO;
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

public class GuiltyPleasurePro : BardProjectile
{
	public int offsetX;

	public int counter;

	public int empower;

	public int empowerTimer;

	private float pitch;

	private bool syncSound;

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
			Texture2D value = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Wheel", (AssetRequestMode)2).Value;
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
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0495: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner && (player.dead || !((Entity)player).active))
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Vector2 center = player.RotatedRelativePoint(player.MountedCenter, true, true);
		if (player.TryGetMousePosition(out var mousePosition))
		{
			float speed = player.HeldItem.shootSpeed * ((ModProjectile)this).Projectile.scale;
			Vector2 toMouse = mousePosition - center;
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
				if (empowerTimer > 30 && empower < 5)
				{
					empower++;
					empowerTimer = 0;
					SoundEngine.PlaySound(ref SoundID.Item166, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
					if (!modPlayer.accPitchHelper && empower > 0)
					{
						int cost = 5;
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
			((ModProjectile)this).Projectile.rotation = -(float)Math.PI / 4f;
			((Entity)((ModProjectile)this).Projectile).position.X = center.X + 6f - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		}
		else
		{
			((ModProjectile)this).Projectile.rotation = (float)Math.PI / 4f;
			((Entity)((ModProjectile)this).Projectile).position.X = center.X - 36f - (float)(((Entity)((ModProjectile)this).Projectile).width / 2);
		}
		((Entity)((ModProjectile)this).Projectile).position.Y = center.Y - 4f - (float)(((Entity)((ModProjectile)this).Projectile).height / 2);
		((Entity)((ModProjectile)this).Projectile).velocity.X = ((Entity)((ModProjectile)this).Projectile).velocity.X * (1f + (float)Main.rand.Next(-3, 4) * 0.01f);
		float baseArmRotation = (float)Math.PI * -5f / 8f;
		player.SetCompositeArmFront(true, (CompositeArmStretchAmount)0, baseArmRotation * (float)((Entity)player).direction);
		if (((ModProjectile)this).Projectile.ai[0] != 1f)
		{
			return;
		}
		float strumTime = 9f;
		int timeBetweenShots = 9;
		float timer = strumTime - ((ModProjectile)this).Projectile.ai[1];
		PlayerGuitarAnimation(player, strumTime, timer, baseArmRotation, 0.3f);
		((ModProjectile)this).Projectile.ai[1] += 1f;
		if ((int)((ModProjectile)this).Projectile.ai[1] % timeBetweenShots != 0)
		{
			return;
		}
		if (((ModProjectile)this).Projectile.ai[1] >= strumTime)
		{
			((ModProjectile)this).Projectile.ai[1] = 0f;
		}
		if (Main.myPlayer != ((ModProjectile)this).Projectile.owner)
		{
			return;
		}
		BardItem.ModifyPitch(player.RotatedRelativePoint(player.MountedCenter, false, true), Main.MouseWorld, ref pitch);
		syncSound = true;
		((ModProjectile)this).Projectile.netUpdate = true;
		PlayGuitar();
		(player.HeldItem.ModItem as GuiltyPleasure)?.NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null);
		Vector2 pos = ((Entity)player).Center;
		Vector2 vector = Main.MouseWorld - pos;
		float speed2 = 3f;
		float mag = ((Vector2)(ref vector)).Length();
		if (mag > speed2)
		{
			mag = speed2 / mag;
			vector *= mag;
		}
		for (int k = 0; k < 1 + Main.rand.Next(3); k++)
		{
			vector = Utils.RotatedByRandom(vector, (double)MathHelper.ToRadians(25f));
			Vector2 muzzleOffset = Vector2.Normalize(vector) * 20f;
			if (MiscHelper.CanHitLine(pos, pos + muzzleOffset * 1.5f))
			{
				pos += muzzleOffset;
			}
			Projectile.NewProjectile(source, pos, vector, ModContent.ProjectileType<GuiltyPleasurePro2>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			for (int i = 0; i < 5; i++)
			{
				Dust.NewDustDirect(pos, 20, 20, 174, (float)Main.rand.Next(-1, 2) * vector.X, (float)Main.rand.Next(-1, 2) * vector.Y, 0, default(Color), 1.35f).noGravity = true;
			}
		}
	}

	private static void PlayerGuitarAnimation(Player player, float animationTime, float timer, float baseArmRotation = -(float)Math.PI / 4f, float waveIntensity = 0.2f)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		float timeLeft = 1f - timer / animationTime;
		timeLeft *= 2f;
		CompositeArmStretchAmount stretch = (CompositeArmStretchAmount)0;
		if (timeLeft > 0.25f && timeLeft <= 0.5f)
		{
			stretch = (CompositeArmStretchAmount)3;
		}
		else if (timeLeft > 0.5f && timeLeft <= 0.75f)
		{
			stretch = (CompositeArmStretchAmount)2;
		}
		else if (timeLeft > 0.75f && timeLeft <= 1.25f)
		{
			stretch = (CompositeArmStretchAmount)1;
		}
		else if (timeLeft > 1.25f && timeLeft <= 1.5f)
		{
			stretch = (CompositeArmStretchAmount)2;
		}
		else if (timeLeft > 1.5f && timeLeft <= 1.75f)
		{
			stretch = (CompositeArmStretchAmount)3;
		}
		else if (timeLeft > 1.75f && timeLeft <= 2f)
		{
			stretch = (CompositeArmStretchAmount)0;
		}
		float moveRotation = (float)Math.Cos(timeLeft * (float)Math.PI) * waveIntensity;
		player.SetCompositeArmFront(true, stretch, (baseArmRotation + moveRotation) * (float)((Entity)player).direction);
	}

	private void PlayGuitar()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!Main.dedServ)
		{
			BardItem.PlaySound(Main.player[((ModProjectile)this).Projectile.owner], ThoriumSounds.SunflareString_Sound, pitch);
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(syncSound);
		if (syncSound)
		{
			writer.Write(pitch);
			syncSound = false;
			pitch = 0f;
		}
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		syncSound = reader.ReadBoolean();
		if (syncSound)
		{
			pitch = reader.ReadSingle();
			PlayGuitar();
			syncSound = false;
		}
	}
}
