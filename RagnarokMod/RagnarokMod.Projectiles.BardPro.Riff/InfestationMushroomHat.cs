using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RagnarokMod.Riffs;
using RagnarokMod.Riffs.RiffTypes;
using RagnarokMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Utilities;

namespace RagnarokMod.Projectiles.BardPro.Riff;

public class InfestationMushroomHat : BardProjectile
{
	private int mushroomTimer = 0;

	private const int MushroomInterval = 4;

	public override string Texture => "RagnarokMod/Projectiles/NoProj";

	public byte RiffType => RiffLoader.RiffType<InfestationRiff>();

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 30;
		((Entity)((ModProjectile)this).Projectile).height = 30;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.timeLeft = 20;
	}

	public override void AI()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		Player owner = Main.player[((ModProjectile)this).Projectile.owner];
		if (owner.GetRagnarokModPlayer().activeRiffType == RiffType)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.timeLeft++;
		}
		((Entity)((ModProjectile)this).Projectile).Center = ((Entity)owner).Top + new Vector2(0f, -14f);
		if (((ModProjectile)this).Projectile.alpha > 0 && ((ModProjectile)this).Projectile.timeLeft > 19)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 10;
			if (((ModProjectile)this).Projectile.alpha < 0)
			{
				((ModProjectile)this).Projectile.alpha = 0;
			}
		}
		if (((ModProjectile)this).Projectile.timeLeft < 19)
		{
			Projectile projectile3 = ((ModProjectile)this).Projectile;
			projectile3.alpha += 15;
			if (((ModProjectile)this).Projectile.alpha > 255)
			{
				((ModProjectile)this).Projectile.alpha = 255;
			}
		}
		if (Utils.NextBool(Main.rand, 6) && ((ModProjectile)this).Projectile.alpha < 100)
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + Utils.NextVector2Circular(Main.rand, 10f, 6f), 41, (Vector2?)new Vector2(0f, -0.5f), 0, default(Color), 0.8f);
			d.noGravity = true;
		}
		float lightAmt = 1f - (float)((ModProjectile)this).Projectile.alpha / 255f;
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.2f * lightAmt, 0.6f * lightAmt, 0.2f * lightAmt);
		mushroomTimer++;
		if (mushroomTimer >= 4 && ((ModProjectile)this).Projectile.alpha < 100)
		{
			mushroomTimer = 0;
			SpawnMushroomRain();
		}
	}

	private void SpawnMushroomRain()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		Vector2 velocity = default(Vector2);
		for (int i = 3; i > 0; i--)
		{
			Vector2 spawnPos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(Utils.NextFloat(Main.rand, (float)(-Main.screenWidth / 2), (float)(Main.screenWidth / 2)), (float)(-Main.screenHeight) * 0.5f);
			((Vector2)(ref velocity))._002Ector(Utils.NextFloat(Main.rand, -0.5f, 0.5f), 2f);
			Player owner = Main.player[((ModProjectile)this).Projectile.owner];
			int damage = 1;
			if (PlayerHelper.GetThoriumPlayer(owner) != null)
			{
				float num = owner.HeldItem.damage;
				StatModifier totalDamage = owner.GetTotalDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
				damage = (int)(num * ((StatModifier)(ref totalDamage)).Additive * 0.5f);
			}
			Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), spawnPos, velocity, ModContent.ProjectileType<InfestationMushroomRain>(), damage, 2f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
		}
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 15; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 4f, 4f);
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, 41, (Vector2?)velocity, 0, default(Color), Utils.NextFloat(Main.rand, 1f, 1.5f));
			d.noGravity = true;
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Texture2D tex = ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2).Value;
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition;
		float alphaLerp = 1f - (float)((ModProjectile)this).Projectile.alpha / 255f;
		Color drawColor = Color.White * alphaLerp;
		Main.EntitySpriteDraw(tex, drawPos, (Rectangle?)tex.Bounds, drawColor, 0f, Utils.Size(tex) / 2f, 0.25f, (SpriteEffects)0, 0f);
		return false;
	}
}
