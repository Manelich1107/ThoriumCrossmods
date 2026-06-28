using System;
using CalamityMod.Buffs.DamageOverTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Projectiles.Bard;

namespace RagnarokMod.Projectiles.BardPro.Percussion;

public class CalamityBellPro : BardProjectile
{
	public override string Texture => "CalamityMod/Projectiles/Boss/SCalBrimstoneFireblast";

	public override BardInstrumentType InstrumentType => (BardInstrumentType)4;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 5;
	}

	public override void SetBardDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 100;
		((Entity)((ModProjectile)this).Projectile).height = 100;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.hostile = false;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 60;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.DamageType = (DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance;
	}

	public override void AI()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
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
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
		((ModProjectile)this).Projectile.Opacity = MathHelper.Clamp(1f - ((float)((ModProjectile)this).Projectile.timeLeft - 40f) / 20f, 0f, 1f);
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.9f * ((ModProjectile)this).Projectile.Opacity, 0f, 0f);
		if (Utils.NextBool(Main.rand))
		{
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center, Utils.NextBool(Main.rand, 3) ? 60 : 114, (Vector2?)null, 0, default(Color), 1f);
			d.noGravity = true;
			d.velocity = Utils.NextVector2Circular(Main.rand, 4f, 4f) * Utils.NextFloat(Main.rand, 0.5f, 1.3f);
			d.scale = Utils.NextFloat(Main.rand, 0.7f, 1.8f);
		}
		float inertia = 100f;
		float homeSpeed = 9f;
		float minDist = 40f;
		NPC target = FindClosestEnemy(800f);
		if (target != null && Utils.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)target).Center) > minDist)
		{
			Vector2 direction = SafeDirectionTo(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)target).Center, Vector2.UnitY);
			((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (inertia - 1f) + direction * homeSpeed) / inertia;
		}
		Projectile projectile3 = ((ModProjectile)this).Projectile;
		((Entity)projectile3).velocity = ((Entity)projectile3).velocity * 0.95f;
	}

	private Vector2 SafeDirectionTo(Vector2 from, Vector2 to, Vector2 fallback)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Vector2 direction = to - from;
		if (direction == Vector2.Zero)
		{
			return fallback;
		}
		return Vector2.Normalize(direction);
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>("CalamityMod/Projectiles/Boss/SCalBrimstoneFireblast", (AssetRequestMode)2).Value;
		int frameHeight = texture.Height / Main.projFrames[((ModProjectile)this).Projectile.type];
		int drawStart = frameHeight * ((ModProjectile)this).Projectile.frame;
		Color drawColor = ((ModProjectile)this).Projectile.GetAlpha(lightColor);
		Vector2 origin = default(Vector2);
		((Vector2)(ref origin))._002Ector((float)texture.Width / 2f, (float)frameHeight / 2f);
		Main.spriteBatch.Draw(texture, ((Entity)((ModProjectile)this).Projectile).Center - Main.screenPosition + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY), (Rectangle?)new Rectangle(0, drawStart, texture.Width, frameHeight), drawColor, ((ModProjectile)this).Projectile.rotation, origin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override void OnKill(int timeLeft)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 18; i++)
		{
			Vector2 velocity = Utils.NextVector2Circular(Main.rand, 12f, 12f);
			Dust d = Dust.NewDustPerfect(((Entity)((ModProjectile)this).Projectile).Center + velocity, Utils.NextBool(Main.rand, 3) ? 60 : 114, (Vector2?)null, 0, default(Color), 1f);
			d.noGravity = true;
			d.velocity = velocity * Utils.NextFloat(Main.rand, 0.5f, 1.3f);
			d.scale = Utils.NextFloat(Main.rand, 0.75f, 1.3f);
		}
		SoundStyle val = new SoundStyle("CalamityMod/Sounds/Custom/SCalSounds/BrimstoneFireblastImpact", (SoundType)0);
		SoundEngine.PlaySound(ref val, (Vector2?)null, (SoundUpdateCallback)null);
		int totalProjectiles = 8;
		float radians = (float)Math.PI * 2f / (float)totalProjectiles;
		int smallProjectileType = ModContent.ProjectileType<PlayerBrimstoneBarrage>();
		float speed = 8f;
		if (((ModProjectile)this).Projectile.owner != Main.myPlayer)
		{
			return;
		}
		for (int k = 0; k < totalProjectiles; k++)
		{
			Vector2 velocity2 = Utils.RotatedBy(new Vector2(0f, 0f - speed), (double)(radians * (float)k), default(Vector2));
			int projIndex = Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, velocity2, smallProjectileType, (int)((float)((ModProjectile)this).Projectile.damage * 0.25f), 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f);
			if (Utils.IndexInRange<Projectile>(Main.projectile, projIndex))
			{
				Projectile spawned = Main.projectile[projIndex];
				spawned.rotation = Utils.ToRotation(velocity2);
				spawned.ai[0] = 0f;
			}
		}
	}

	private NPC FindClosestEnemy(float maxDetectDistance)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		NPC closestNPC = null;
		float closestDistance = maxDetectDistance;
		NPC[] npc = Main.npc;
		foreach (NPC npc2 in npc)
		{
			if (npc2.CanBeChasedBy((object)this, false) && !npc2.friendly)
			{
				float distance = Vector2.Distance(((Entity)((ModProjectile)this).Projectile).Center, ((Entity)npc2).Center);
				if (distance < closestDistance)
				{
					closestDistance = distance;
					closestNPC = npc2;
				}
			}
		}
		return closestNPC;
	}

	public override void OnHitPlayer(Player target, HurtInfo info)
	{
		target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 120, true, false);
	}

	public override void BardOnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 120, false);
	}
}
