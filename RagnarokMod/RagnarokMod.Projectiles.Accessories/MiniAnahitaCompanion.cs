using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;

namespace RagnarokMod.Projectiles.Accessories;

public class MiniAnahitaCompanion : ModProjectile
{
	private const int FrameCount = 6;

	private const int FrameSpeed = 6;

	private const float OffsetX = 48f;

	private const float FadeSpeed = 0.04f;

	private const int FireCooldown = 30;

	private int frameCounter = 0;

	private int currentFrame = 0;

	public override string Texture => "CalamityMod/NPCs/Leviathan/Anahita";

	private ref float CurrentOffsetX => ref ((ModProjectile)this).Projectile.ai[0];

	private ref float FireTimer => ref ((ModProjectile)this).Projectile.ai[1];

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Type] = 6;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 50;
		((Entity)((ModProjectile)this).Projectile).height = 56;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 9999;
		((ModProjectile)this).Projectile.scale = 0.5f;
		((ModProjectile)this).Projectile.Opacity = 0.8f;
	}

	public override void AI()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		RagnarokModPlayer ragPlayer = player.GetRagnarokModPlayer();
		if (!((Entity)player).active || player.dead || !ragPlayer.sirenScale)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.alpha = ((!ragPlayer.sirenVisualHidden) ? 255 : 0);
		bool isPlayingString = ragPlayer.stringInstrumentUsed;
		float targetOffsetX = (float)(-((Entity)player).direction) * 48f;
		CurrentOffsetX = MathHelper.Lerp(CurrentOffsetX, targetOffsetX, 0.08f);
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + new Vector2(CurrentOffsetX, -20f);
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
		((ModProjectile)this).Projectile.spriteDirection = -((Entity)player).direction;
		frameCounter++;
		if (frameCounter >= 6)
		{
			frameCounter = 0;
			currentFrame = (currentFrame + 1) % 6;
		}
		((ModProjectile)this).Projectile.frame = currentFrame;
		if (FireTimer > 0f)
		{
			FireTimer -= 1f;
		}
		if (isPlayingString && FireTimer <= 0f && ((ModProjectile)this).Projectile.owner == Main.myPlayer)
		{
			Vector2 toMouse = Main.MouseWorld - ((Entity)((ModProjectile)this).Projectile).Center;
			if (!ragPlayer.sirenVisualHidden)
			{
				SoundStyle sound = default(SoundStyle);
				((SoundStyle)(ref sound))._002Ector("CalamityMod/Sounds/Item/HarpEnd", (SoundType)0);
				float pitch = 0f;
				ModifyPitch(((Entity)player).Center, Main.MouseWorld, ref pitch);
				((SoundStyle)(ref sound)).Pitch = pitch;
				((SoundStyle)(ref sound)).Volume = 0.5f;
				((SoundStyle)(ref sound)).MaxInstances = 9;
				SoundEngine.PlaySound(ref sound, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
			}
			FireTimer = 30f;
			ragPlayer.stringInstrumentUsed = false;
			if (toMouse != Vector2.Zero)
			{
				((Vector2)(ref toMouse)).Normalize();
				toMouse *= 8f;
				Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, toMouse, ModContent.ProjectileType<AnahitaWaterNote>(), ((ModProjectile)this).Projectile.damage, 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		int frameHeight = tex.Height / 6;
		Rectangle sourceRect = default(Rectangle);
		((Rectangle)(ref sourceRect))._002Ector(0, currentFrame * frameHeight, tex.Width, frameHeight);
		SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == -1);
		Main.spriteBatch.Draw(tex, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)sourceRect, Color.White * (float)(((ModProjectile)this).Projectile.alpha / 255), ((ModProjectile)this).Projectile.rotation, new Vector2((float)tex.Width / 2f, (float)frameHeight / 2f), ((ModProjectile)this).Projectile.scale, effects, 0f);
		return false;
	}

	internal static void ModifyPitch(Vector2 from, Vector2 to, ref float pitch)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector = to - from;
		Vector2 val = vector / new Vector2((float)Main.screenWidth * 0.4f, (float)Main.screenHeight * 0.4f);
		pitch = ((Vector2)(ref val)).Length();
		if (pitch > 1f)
		{
			pitch = 1f;
		}
		pitch = pitch * 2f - 1f;
	}
}
