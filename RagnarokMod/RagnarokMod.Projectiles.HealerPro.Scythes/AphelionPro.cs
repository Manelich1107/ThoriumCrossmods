using System;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Core;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Projectiles.Scythe;

namespace RagnarokMod.Projectiles.HealerPro.Scythes;

public class AphelionPro : ScythePro2
{
	public const int MaxChargeFrames = 180;

	private const float VortexThreshold = 0.4f;

	private const float SunsThreshold = 1f;

	private const float MinRotSpeed = 0.08f;

	private const float MaxRotSpeed = 0.35f;

	private const float SpinCurve = 0.55f;

	private int _sun0 = -1;

	private int _sun1 = -1;

	private float _prevRotation;

	private bool _firstFrame = true;

	private bool _collapsing;

	private float ChargeTimer
	{
		get
		{
			return ((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	private float State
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

	private float VortexWhoAmI
	{
		get
		{
			return ((ModProjectile)this).Projectile.localAI[1];
		}
		set
		{
			((ModProjectile)this).Projectile.localAI[1] = value;
		}
	}

	private float ChargeProgress => Math.Min(ChargeTimer / 180f, 1f);

	private float CurrentRotSpeed => MathHelper.Lerp(0.08f, 0.35f, MathF.Pow(ChargeProgress, 0.55f));

	private bool IsVortex => State >= 1f;

	private bool IsSunsUp => State >= 2f;

	private static Effect SmearEffect => RagnarokShaders.AphelionSmear.Value;

	public override void SafeSetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Type] = 4;
		Sets.TrailingMode[((ModProjectile)this).Type] = 2;
	}

	public override void SafeSetDefaults()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.timeLeft = 3;
		((ModProjectile)this).Projectile.usesIDStaticNPCImmunity = false;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 12;
		((Entity)((ModProjectile)this).Projectile).height = 221;
		((Entity)((ModProjectile)this).Projectile).width = 273;
		scytheCount = 2;
		dustCount = 0;
		dustType = 206;
		dustScale = 1.2f;
		dustNoGravity = true;
		dustVel = new Vector2(0f, 0f);
		dustOffset = new Vector2(0f, 80f);
		VortexWhoAmI = -1f;
		rotationSpeed = 0.08f;
	}

	public override void SafeAI()
	{
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		if (!owner.channel)
		{
			OnRelease();
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		((ModProjectile)this).Projectile.timeLeft = 3;
		rotationSpeed = CurrentRotSpeed;
		if (!IsSunsUp && owner.ownedProjectileCounts[ModContent.ProjectileType<AphelionSun>()] < 1)
		{
			ChargeTimer = Math.Min(ChargeTimer + 1f, 180f);
		}
		if (!IsVortex && ChargeProgress >= 0.4f)
		{
			TransitionToVortex(owner);
		}
		if (!IsSunsUp && ChargeProgress >= 1f)
		{
			TransitionToSuns(owner);
		}
		if (IsSunsUp && !_collapsing && ((ModProjectile)this).Projectile.owner == Main.myPlayer && Main.mouseRight)
		{
			SignalCollapse(owner);
		}
		if (IsSunsUp && _collapsing && ((ModProjectile)this).Projectile.localAI[2] >= 2f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	private void SignalCollapse(Player owner)
	{
		if (!_collapsing)
		{
			_collapsing = true;
			SetSunCollapse(_sun0, owner);
			SetSunCollapse(_sun1, owner);
		}
	}

	private static void SetSunCollapse(int whoAmI, Player owner)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (whoAmI >= 0 && whoAmI < Main.maxProjectiles)
		{
			Projectile p = Main.projectile[whoAmI];
			if (((Entity)p).active && p.type == ModContent.ProjectileType<AphelionSun>())
			{
				p.ai[2] = 1f;
			}
			SoundStyle dD2_BetsyFireballShot = SoundID.DD2_BetsyFireballShot;
			((SoundStyle)(ref dD2_BetsyFireballShot)).Pitch = -1f;
			((SoundStyle)(ref dD2_BetsyFireballShot)).Volume = 1.5f;
			SoundEngine.PlaySound(ref dD2_BetsyFireballShot, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
		}
	}

	private void SpawnSupernova(Player owner)
	{
		VortexWhoAmI = -1f;
		ChargeTimer = 0f;
		State = 0f;
		_collapsing = false;
		_sun0 = -1;
		_sun1 = -1;
	}

	public override void OnKill(int timeLeft)
	{
		SpawnSupernova(Main.player[((ModProjectile)this).Projectile.owner]);
	}

	public override void SafeOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<MiracleBlight>(), 300, false);
	}

	private void TransitionToVortex(Player owner)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		State = 1f;
		int vid = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)owner).Center, Vector2.Zero, ModContent.ProjectileType<AphelionVortex>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f);
		VortexWhoAmI = vid;
		SoundStyle item = SoundID.Item84;
		((SoundStyle)(ref item)).Pitch = -0.3f;
		((SoundStyle)(ref item)).Volume = 0.7f;
		SoundEngine.PlaySound(ref item, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
	}

	private void TransitionToSuns(Player owner)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		((ModProjectile)this).Projectile.localAI[2] = 0f;
		State = 2f;
		_sun0 = SpawnSun(owner, 0f);
		_sun1 = SpawnSun(owner, (float)Math.PI);
		SoundStyle item = SoundID.Item84;
		((SoundStyle)(ref item)).Pitch = 0.4f;
		((SoundStyle)(ref item)).Volume = 1f;
		SoundEngine.PlaySound(ref item, (Vector2?)((Entity)owner).Center, (SoundUpdateCallback)null);
		if (((Entity)Main.LocalPlayer).Distance(((Entity)owner).Center) < 1200f)
		{
			CalamityUtils.Calamity(Main.LocalPlayer).GeneralScreenShakePower = 7f;
		}
	}

	private int SpawnSun(Player owner, float phaseOffset)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)owner).Center, Vector2.Zero, ModContent.ProjectileType<AphelionSun>(), (int)((float)((ModProjectile)this).Projectile.damage * 1.75f), ((ModProjectile)this).Projectile.knockBack, ((ModProjectile)this).Projectile.owner, (float)((Entity)((ModProjectile)this).Projectile).whoAmI, phaseOffset, 0f);
	}

	private void OnRelease()
	{
		if (VortexWhoAmI >= 0f && VortexWhoAmI < (float)Main.maxProjectiles)
		{
			Projectile vortex = Main.projectile[(int)VortexWhoAmI];
			if (((Entity)vortex).active && vortex.type == ModContent.ProjectileType<AphelionVortex>())
			{
				vortex.ai[1] = 1f;
			}
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		SpriteBatch sb = Main.spriteBatch;
		Effect effect = SmearEffect;
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		float currRot = ((ModProjectile)this).Projectile.rotation;
		float prevRot = (_firstFrame ? currRot : _prevRotation);
		_firstFrame = false;
		float delta = currRot - prevRot;
		if (delta > (float)Math.PI)
		{
			delta -= (float)Math.PI * 2f;
		}
		if (delta < -(float)Math.PI)
		{
			delta += (float)Math.PI * 2f;
		}
		float blurAngle = 0f - MathHelper.Clamp(MathF.Abs(delta) * 8f, 0f, (float)Math.PI);
		Color tint = Color.White;
		float trailFade = MathHelper.Lerp(0.04f, 1f, ChargeProgress);
		effect.Parameters["blurAngle"].SetValue(blurAngle);
		effect.Parameters["trailFade"].SetValue(trailFade);
		effect.Parameters["tintColor"].SetValue(((Color)(ref tint)).ToVector4());
		sb.End();
		sb.Begin((SpriteSortMode)1, BlendState.Additive, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, effect, Main.GameViewMatrix.TransformationMatrix);
		effect.CurrentTechnique.Passes[0].Apply();
		SpriteEffects fx = (SpriteEffects)(((Entity)owner).direction != 1);
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, owner.gfxOffY);
		sb.Draw(tex, drawPos, (Rectangle?)null, Color.White, currRot, Utils.Size(tex) * 0.5f, ((ModProjectile)this).Projectile.scale / 2f, fx, 0f);
		sb.End();
		sb.Begin((SpriteSortMode)0, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, (Effect)null, Main.GameViewMatrix.TransformationMatrix);
		sb.Draw(tex, drawPos, (Rectangle?)null, Color.White, currRot, Utils.Size(tex) * 0.5f, ((ModProjectile)this).Projectile.scale / 2f, fx, 0f);
		_prevRotation = currRot;
		float opacity = MathHelper.Lerp(0f, 0.1f, ChargeProgress);
		Color scytheColor = Color.LightGreen * opacity;
		((Color)(ref scytheColor)).A = 0;
		Texture2D slashTexture = (Texture2D)ModContent.Request<Texture2D>("RagnarokMod/Effects/Assets/Slash_3", (AssetRequestMode)2);
		float slashScale = 3.5f;
		float rotationOffset = 40f;
		if (((Entity)Main.player[((ModProjectile)this).Projectile.owner]).direction != 1)
		{
			rotationOffset *= -1f;
		}
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation + rotationOffset, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation + rotationOffset, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI + rotationOffset, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		Main.EntitySpriteDraw(slashTexture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition, (Rectangle?)null, scytheColor, ((ModProjectile)this).Projectile.rotation + (float)Math.PI + rotationOffset, Utils.Size(slashTexture) / 2f, ((ModProjectile)this).Projectile.scale * slashScale, (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection < 0), 0f);
		return false;
	}
}
