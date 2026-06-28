using System;
using System.IO;
using CalamityBardHealer.Items;
using CalamityMod.Enums;
using CalamityMod.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace CalamityBardHealer.Projectiles;

public class BigBangCymbals : BardProjectile
{
	private float pitch;

	private bool syncSound;

	public bool KillProjectile
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[1] != 0f;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = (value ? 1f : 0f);
		}
	}

	public int EmpowerLevel
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public int Timer1
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[0];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[0] = value;
		}
	}

	public int Timer2
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	public int Timer3
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.localAI[2];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[2] = value;
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 3;
		Sets.HeldProjDoesNotUsePlayerGfxOffY[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 44;
		((Entity)((ModProjectile)this).Projectile).height = 48;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.hide = true;
		((ModProjectile)this).Projectile.tileCollide = false;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public override void AI()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Expected O, but got Unknown
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		Vector2 playerCenter = player.RotatedRelativePoint(player.MountedCenter, false, true);
		if (!KillProjectile)
		{
			if (player.channel && !player.noItems && !player.CCed)
			{
				Vector2 mousePosition = default(Vector2);
				if (PlayerHelper.TryGetMousePosition(player, ref mousePosition))
				{
					float offset = 1f;
					Vector2 diff = mousePosition - ((Entity)player).Center;
					diff = Utils.SafeNormalize(diff, -Vector2.UnitY);
					((Entity)((ModProjectile)this).Projectile).velocity = diff * offset;
				}
				((ModProjectile)this).Projectile.frame = ((++Timer3 <= 3) ? 1 : 0);
			}
			else if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				KillProjectile = true;
				((ModProjectile)this).Projectile.netUpdate = true;
				ModifyPitch(playerCenter, Main.MouseWorld, ref pitch);
				syncSound = true;
				PlayCymbals();
				if (player.HeldItem.ModItem is global::CalamityBardHealer.Items.BigBangCymbals bbc)
				{
					((BardItem)bbc).NetApplyEmpowerments(player, BitsByte.op_Implicit((byte)0));
				}
				for (int i = 0; (float)i < MathHelper.Max(2f, (float)(EmpowerLevel * 3)); i++)
				{
					NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromAI((string)null), ((Entity)((ModProjectile)this).Projectile).Center, Utils.NextVector2Circular(Main.rand, 2f, 2f), ModContent.ProjectileType<BigBangStar>(), ((ModProjectile)this).Projectile.damage, ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
				}
			}
		}
		if (KillProjectile)
		{
			((ModProjectile)this).Projectile.frame = ((Timer2 <= 2) ? 1 : 2);
			if (++Timer2 >= 10)
			{
				((ModProjectile)this).Projectile.Kill();
			}
		}
		else if (EmpowerLevel < 5 && ++Timer1 >= 20)
		{
			SoundEngine.PlaySound(ref SoundID.Item35, (Vector2?)((Entity)((ModProjectile)this).Projectile).position, (SoundUpdateCallback)null);
			if (++EmpowerLevel >= 5)
			{
				for (int j = 0; j < 4; j++)
				{
					GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(((Entity)((ModProjectile)this).Projectile).Center, Utils.RotatedBy(Vector2.UnitY, (double)((float)j * ((float)Math.PI / 2f)), default(Vector2)), false, 4, 1.25f, Color.White, false, false), false, (GeneralDrawLayer?)null);
				}
			}
			Timer1 = 0;
		}
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)((ModProjectile)this).Projectile).direction;
		player.ChangeDir(((Entity)((ModProjectile)this).Projectile).direction);
		player.heldProj = ((Entity)((ModProjectile)this).Projectile).whoAmI;
		player.itemTime = (player.itemAnimation = 2);
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity);
		player.itemRotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity * (float)((Entity)((ModProjectile)this).Projectile).direction);
		player.compositeFrontArm.enabled = true;
		player.compositeFrontArm.rotation = ((ModProjectile)this).Projectile.rotation - (float)Math.PI / 2f - (player.gravDir - 1f) * ((float)Math.PI / 2f);
		switch (((ModProjectile)this).Projectile.frame)
		{
		default:
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)2;
			break;
		case 1:
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)3;
			break;
		case 2:
			player.compositeFrontArm.stretch = (CompositeArmStretchAmount)0;
			break;
		}
		((Entity)((ModProjectile)this).Projectile).Center = player.GetFrontHandPosition(player.compositeFrontArm.stretch, player.compositeFrontArm.rotation) + Utils.ToRotationVector2(((ModProjectile)this).Projectile.rotation) * 16f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Unknown result type (might be due to invalid IL or missing references)
		lightColor = Color.White;
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		Texture2D glow = (Texture2D)ModContent.Request<Texture2D>("CalamityBardHealer/Projectiles/Sparkle", (AssetRequestMode)2);
		Texture2D obj = glow;
		Vector2 val = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		Color val2 = lightColor;
		((Color)(ref val2)).A = 0;
		Main.EntitySpriteDraw(obj, val, (Rectangle?)null, val2, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 4f), Utils.Size(glow) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.SmoothStep(0f, 0.675f, MathHelper.Min(100f, (float)Timer3) / 100f) / (float)(((ModProjectile)this).Projectile.frame + 1), (SpriteEffects)0, 0f);
		Texture2D obj2 = glow;
		Vector2 val3 = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		val2 = lightColor;
		((Color)(ref val2)).A = 0;
		Main.EntitySpriteDraw(obj2, val3, (Rectangle?)null, val2, Main.GlobalTimeWrappedHourly * ((float)Math.PI / 2f), Utils.Size(glow) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.SmoothStep(0f, 0.925f, MathHelper.Min(100f, (float)Timer3) / 100f) / (float)(((ModProjectile)this).Projectile.frame + 1), (SpriteEffects)0, 0f);
		Texture2D obj3 = glow;
		Vector2 val4 = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		val2 = lightColor;
		((Color)(ref val2)).A = 0;
		Main.EntitySpriteDraw(obj3, val4, (Rectangle?)null, val2, Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 4f), Utils.Size(glow) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.SmoothStep(0f, 0.675f, MathHelper.Min(100f, (float)Timer3) / 100f) / (float)(((ModProjectile)this).Projectile.frame + 1), (SpriteEffects)0, 0f);
		Texture2D obj4 = glow;
		Vector2 val5 = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		val2 = lightColor;
		((Color)(ref val2)).A = 0;
		Main.EntitySpriteDraw(obj4, val5, (Rectangle?)null, val2, Main.GlobalTimeWrappedHourly * (-(float)Math.PI / 2f), Utils.Size(glow) * 0.5f, ((ModProjectile)this).Projectile.scale * MathHelper.SmoothStep(0f, 0.925f, MathHelper.Min(100f, (float)Timer3) / 100f) / (float)(((ModProjectile)this).Projectile.frame + 1), (SpriteEffects)0, 0f);
		glow = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).GlowTexture, (AssetRequestMode)2);
		Main.EntitySpriteDraw(glow, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)new Rectangle(0, glow.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, glow.Width, glow.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor, ((ModProjectile)this).Projectile.rotation, new Vector2((float)glow.Width, (float)(glow.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale, (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, (float)EmpowerLevel, (float)EmpowerLevel) * 0.4f - Main.screenPosition, (Rectangle?)new Rectangle(0, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type] * ((ModProjectile)this).Projectile.frame, texture.Width, texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type]), lightColor * (KillProjectile ? MathHelper.SmoothStep(0.5f, 0f, (float)Timer2 * 0.1f) : 0.1f), ((ModProjectile)this).Projectile.rotation, new Vector2((float)texture.Width, (float)(texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type])) / 2f, ((ModProjectile)this).Projectile.scale * (KillProjectile ? MathHelper.SmoothStep(1f, 2f, (float)Timer2 * 0.1f) : MathHelper.SmoothStep(1f, 1.25f, MathHelper.Min(100f, (float)Timer3) / 100f)), (SpriteEffects)((((ModProjectile)this).Projectile.spriteDirection < 0) ? 2 : 0), 0f);
		return false;
	}

	private void ModifyPitch(Vector2 from, Vector2 to, ref float pitch)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 toMouse = to - from;
		Vector2 val = toMouse / new Vector2((float)Main.screenWidth * 0.4f, (float)Main.screenHeight * 0.4f);
		pitch = ((Vector2)(ref val)).Length();
		if (pitch > 1f)
		{
			pitch = 1f;
		}
		pitch = pitch * 2f - 1f;
	}

	private void PlaySound(Player player, SoundStyle soundStyle, float pitch)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle soundStyle2 = ((SoundStyle)(ref soundStyle)).WithVolumeScale((((Entity)player).whoAmI == Main.myPlayer) ? ThoriumConfigClient.Instance.InstrumentSoundVolume : ThoriumConfigClient.Instance.OthersInstrumentSoundVolume);
		soundStyle2 = ((SoundStyle)(ref soundStyle2)).WithPitchOffset(pitch);
		SoundEngine.PlaySound(ref soundStyle2, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
	}

	private void PlayCymbals()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected O, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected O, but got Unknown
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		int points = EmpowerLevel;
		if (points < 1)
		{
			points = 1;
		}
		Main.instance.CameraModifiers.Add((ICameraModifier)new PunchCameraModifier(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)((ModProjectile)this).Projectile).velocity, (float)points, 10f, 20, 160f * (float)points, "Big Clang"));
		float radians = (float)Math.PI * 2f / (float)points;
		Vector2 spinningPoint = Vector2.Normalize(new Vector2(-1f, -1f));
		float rotRando = Utils.NextFloat(Main.rand, 0.1f, 2.5f);
		for (int j = 0; j < points; j++)
		{
			Vector2 velocity = Utils.RotatedBy(Utils.RotatedBy(spinningPoint, (double)(radians * (float)j), default(Vector2)), (double)(-0.45f * rotRando), default(Vector2)) * (float)EmpowerLevel / 5f;
			GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(((Entity)((ModProjectile)this).Projectile).Center + velocity * 7.5f, velocity, false, 4, 1.65f, Color.White, false, false), false, (GeneralDrawLayer?)null);
		}
		for (int k = 0; k < points * 6; k++)
		{
			Vector2 randVel = Utils.RotatedByRandom(new Vector2(15f, 15f), 100.0) * Utils.NextFloat(Main.rand, 0.8f, 1.6f) * (float)EmpowerLevel / 5f;
			GeneralParticleHandler.SpawnParticle((Particle)new HeavySmokeParticle(((Entity)((ModProjectile)this).Projectile).Center + randVel, randVel, new Color(57, 46, 115) * 0.9f, Main.rand.Next(25, 36), Utils.NextFloat(Main.rand, 0.9f, 2.3f), 0.4f, 0f, false, 0f, false, false), false, (GeneralDrawLayer?)null);
		}
		float numberOflines = (float)points * 5f;
		float rotFactorlines = 360f / numberOflines;
		for (int e = 0; (float)e < numberOflines; e++)
		{
			Color color = (Color)(Main.rand.Next(4) switch
			{
				0 => Color.OrangeRed, 
				1 => Color.DarkBlue, 
				2 => Color.Orange, 
				_ => Color.DarkOrange, 
			});
			float rot = MathHelper.ToRadians((float)e * rotFactorlines);
			Vector2 offset = Utils.RotatedBy(Vector2.UnitX * Utils.NextFloat(Main.rand, 0.2f, 3.1f), (double)(rot + Utils.NextFloat(Main.rand, 0.1f, 5.1f)), default(Vector2));
			Vector2 velOffset2 = Utils.RotatedBy(Vector2.UnitX * Utils.NextFloat(Main.rand, 0.2f, 3.1f), (double)(rot + Utils.NextFloat(Main.rand, 0.1f, 5.1f)), default(Vector2)) * (float)EmpowerLevel / 5f;
			GeneralParticleHandler.SpawnParticle((Particle)new SparkParticle(((Entity)((ModProjectile)this).Projectile).Center + offset, velOffset2 * Utils.NextFloat(Main.rand, 15.5f, 25.5f), true, 95, Utils.NextFloat(Main.rand, 0.3f, 1.1f), Color.Lerp(Color.White, color, 0.3f), false, false), false, (GeneralDrawLayer?)null);
		}
		if (!Main.dedServ)
		{
			PlaySound(Main.player[((ModProjectile)this).Projectile.owner], ThoriumSounds.Cymbals, pitch);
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
			PlayCymbals();
		}
	}
}
