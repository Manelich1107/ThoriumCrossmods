using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class FungalCastanetClick : BardProjectile
{
	private const int TotalLifetime = 15;

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	private bool IsRightHand => ((ModProjectile)this).Projectile.ai[0] == 1f;

	private bool IsHeavy => ((ModProjectile)this).Projectile.ai[1] == 1f;

	private float Progress => 1f - (float)((ModProjectile)this).Projectile.timeLeft / 15f;

	private bool IsRiffing
	{
		get
		{
			Player owner = Main.player[((ModProjectile)this).Projectile.owner];
			return ((Entity)owner).active && owner.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<InfestationRiff>();
		}
	}

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 32;
		((Entity)((ModProjectile)this).Projectile).height = 38;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.timeLeft = 15;
		((ModProjectile)this).Projectile.alpha = 0;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Expected O, but got Unknown
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected O, but got Unknown
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		bool isRiffing = IsRiffing;
		((ModProjectile)this).Projectile.spriteDirection = ((Entity)owner).direction;
		Projectile projectile = ((ModProjectile)this).Projectile;
		if (++projectile.frameCounter >= 10)
		{
			((ModProjectile)this).Projectile.frameCounter = 0;
			((ModProjectile)this).Projectile.frame = (((ModProjectile)this).Projectile.frame + 1) % Main.projFrames[((ModProjectile)this).Projectile.type];
		}
		float sideOffset = (IsRightHand ? 12f : (-12f));
		float startDist = (isRiffing ? (-10f) : (-5f));
		float endDist = ((!IsHeavy) ? (isRiffing ? 80f : 40f) : (isRiffing ? 100f : 50f));
		float thrustT = EaseOutQuad(Math.Min(Progress * 2f, 1f));
		float thrustDist = MathHelper.Lerp(startDist, endDist, thrustT);
		float arcT = MathF.Sin(Progress * (float)Math.PI);
		float arcMagnitude = (IsHeavy ? 22f : 16f);
		if (isRiffing)
		{
			arcMagnitude *= 1.4f;
		}
		float arcDist = arcT * (IsRightHand ? (0f - arcMagnitude) : arcMagnitude);
		Vector2 handBase = ((Entity)owner).Center + new Vector2(sideOffset * (float)((Entity)owner).direction, -4f);
		((Entity)((ModProjectile)this).Projectile).Center = handBase + new Vector2((float)((Entity)owner).direction * thrustDist, arcDist);
		float rotAmount = (IsHeavy ? 0.7f : 0.5f);
		if (isRiffing)
		{
			rotAmount *= 1.3f;
		}
		((ModProjectile)this).Projectile.rotation = (float)((Entity)owner).direction * arcT * (IsRightHand ? (0f - rotAmount) : rotAmount);
		float maxScale = ((!IsHeavy) ? (isRiffing ? 1.5f : 1.1f) : (isRiffing ? 2f : 1.5f));
		((ModProjectile)this).Projectile.scale = MathHelper.Lerp(0.5f, maxScale, EaseOutQuad(Math.Min(Progress * 4f, 1f)));
		if (((ModProjectile)this).Projectile.localAI[0] == 0f)
		{
			((ModProjectile)this).Projectile.localAI[0] = 1f;
			if (!IsHeavy)
			{
				SpawnSpores(owner);
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft == 9)
		{
			int dustCount = (IsHeavy ? 16 : 8);
			float dustSpeed = (IsHeavy ? 5f : 3f);
			float dustScale = (IsHeavy ? 1.4f : 1f);
			Vector2 vel = default(Vector2);
			for (int i = 0; i < dustCount; i++)
			{
				((Vector2)(ref vel))._002Ector((float)((Entity)owner).direction * Utils.NextFloat(Main.rand, 1f, dustSpeed), Utils.NextFloat(Main.rand, 0f - dustSpeed, dustSpeed));
				Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 41, (Vector2?)vel, 0, default(Color), dustScale);
				d.noGravity = true;
			}
			if (IsHeavy)
			{
				PunchCameraModifier modifier = new PunchCameraModifier(((Entity)owner).Center, new Vector2((float)(-((Entity)owner).direction)), 4f, 12f, 6, -1f, (string)null);
				Main.instance.CameraModifiers.Add((ICameraModifier)(object)modifier);
			}
			else if (isRiffing)
			{
				PunchCameraModifier modifier2 = new PunchCameraModifier(((Entity)owner).Center, new Vector2((float)(-((Entity)owner).direction)), 4f, 12f, 20, -1f, (string)null);
				Main.instance.CameraModifiers.Add((ICameraModifier)(object)modifier2);
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			((ModProjectile)this).Projectile.alpha = Math.Min(((ModProjectile)this).Projectile.alpha + 60, 255);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		return false;
	}

	public static void DrawForLayer(ref PlayerDrawSet drawInfo, Projectile proj)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		Player owner = drawInfo.drawPlayer;
		bool isRiffing = owner.GetRagnarokModPlayer().activeRiffType == RiffLoader.RiffType<InfestationRiff>();
		Texture2D tex;
		Rectangle sourceRect = default(Rectangle);
		if (isRiffing)
		{
			tex = ModContent.Request<Texture2D>("CalamityMod/Gores/Crabulon6", (AssetRequestMode)2).Value;
			sourceRect = tex.Bounds;
		}
		else
		{
			tex = TextureAssets.Projectile[proj.type].Value;
			int frameHeight = tex.Height / Main.projFrames[proj.type];
			((Rectangle)(ref sourceRect))._002Ector(0, frameHeight * proj.frame, tex.Width, frameHeight);
		}
		Vector2 drawPos = ((Entity)proj).Center - Main.screenPosition;
		Vector2 origin = Utils.Size(sourceRect) / 2f;
		float opacity = (float)(255 - proj.alpha) / 255f;
		Color color = Lighting.GetColor(Utils.ToTileCoordinates(((Entity)proj).Center)) * opacity;
		SpriteEffects effects = (SpriteEffects)(proj.spriteDirection == -1);
		drawInfo.DrawDataCache.Add(new DrawData(tex, drawPos, (Rectangle?)sourceRect, color, proj.rotation, origin, isRiffing ? (proj.scale * 0.5f) : proj.scale, effects, 0f));
	}

	private static float EaseOutQuad(float t)
	{
		return 1f - (1f - t) * (1f - t);
	}

	private void SpawnSpores(Player owner)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		int sporeCount = 2 + Main.rand.Next(2);
		float baseAngle = (IsRightHand ? (MathHelper.ToRadians(-30f) * (float)((Entity)owner).direction) : (MathHelper.ToRadians(30f) * (float)((Entity)owner).direction));
		int sporeDamage = (int)((float)((ModProjectile)this).Projectile.damage * 0.4f);
		for (int i = 0; i < sporeCount; i++)
		{
			float spread = MathHelper.ToRadians(Utils.NextFloat(Main.rand, -25f, 25f));
			float speed = Utils.NextFloat(Main.rand, 6f, 18f);
			Vector2 dir = Utils.SafeNormalize(Utils.RotatedBy(new Vector2((float)((Entity)owner).direction, -0.5f), (double)(baseAngle + spread), default(Vector2)), Vector2.UnitX) * speed;
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, dir, ModContent.ProjectileType<FungalSpore>(), sporeDamage, 1f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}
}
