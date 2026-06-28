using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.NPCs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public class WhipTip : ModProjectile
{
	public static readonly int DamagePercent = 50;

	private int timer;

	public int timeLeftMax = 30;

	public bool spawned;

	public bool spawnedFX;

	public override string Texture => "ThoriumMod/Empty";

	public ref float WhipDistance => ref ((ModProjectile)this).Projectile.ai[0];

	public ref float SetTimeLeft => ref ((ModProjectile)this).Projectile.ai[1];

	private static void SpawnProjectile(IEntitySource source, Player player, Vector2 position, Vector2 velocity, int type, int damage)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		StatModifier totalDamage = player.GetTotalDamage(DamageClass.Summon);
		damage = (int)((StatModifier)(ref totalDamage)).ApplyTo((float)damage);
		Projectile.NewProjectile(source, position, velocity, type, damage, 1f, ((Entity)player).whoAmI, 0f, 0f, 0f);
	}

	public static void SpawnNecroticSkullProjectile(IEntitySource source, Player player, Vector2 position, Vector2 velocity)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int type = ModContent.ProjectileType<NecroticSkullPro3>();
		SpawnProjectile(source, player, position, velocity, type, NecroticSkull.GhostDamage);
	}

	public static void SpawnSoulStoneProjectile(IEntitySource source, Player player, Vector2 position, Vector2 velocity)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		int type = ModContent.ProjectileType<SoulStonePro>();
		SpawnProjectile(source, player, position, velocity, type, SoulStone.AccDamage);
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((Entity)((ModProjectile)this).Projectile).width = 50;
		((Entity)((ModProjectile)this).Projectile).height = 50;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.friendly = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ownerHitCheck = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.stopsDealingDamageAfterPenetrateHits = true;
		((ModProjectile)this).Projectile.timeLeft = timeLeftMax;
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		ref AddableFloat scalingArmorPenetration = ref modifiers.ScalingArmorPenetration;
		scalingArmorPenetration += (float)DamagePercent / 100f;
		ref StatModifier sourceDamage = ref modifiers.SourceDamage;
		sourceDamage *= (float)DamagePercent / 100f;
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ThoriumGlobalNPC thoriumTarget = target.GetThoriumGlobalNPC();
		IEntitySource source = ((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		Vector2 velocity = Utils.NextVector2CircularEdge(Main.rand, 1f, 1f);
		int damage = ((ModProjectile)this).Projectile.damage;
		if (thoriumPlayer.accNecroticSkull)
		{
			int wispProjectile = ModContent.ProjectileType<NecroticSkullPro>();
			if (player.ownedProjectileCounts[wispProjectile] < NecroticSkull.GetMaxCount(player))
			{
				player.ownedProjectileCounts[wispProjectile]++;
				((WhipFlyBase)(object)Projectile.NewProjectileDirect(source, ((Entity)((ModProjectile)this).Projectile).Center, velocity, wispProjectile, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f).ModProjectile).StoredDamage = (float)(damage * NecroticSkull.AccDamage) / 100f;
			}
		}
		else if (thoriumPlayer.accNecromancersHeart)
		{
			int flyProjectile = ModContent.ProjectileType<NecromancersHeartPro>();
			if (player.ownedProjectileCounts[flyProjectile] < NecromancersHeart.GetMaxCount(player))
			{
				player.ownedProjectileCounts[flyProjectile]++;
				((WhipFlyBase)(object)Projectile.NewProjectileDirect(source, ((Entity)((ModProjectile)this).Projectile).Center, velocity, flyProjectile, 0, 0f, ((ModProjectile)this).Projectile.owner, 0f, 0f, 0f).ModProjectile).StoredDamage = (float)(damage * NecromancersHeart.AccDamage) / 100f;
			}
		}
		if (!target.IsBossOrRelated())
		{
			if (thoriumPlayer.accNecroticSkull)
			{
				thoriumTarget.TrySetNecroticSkullTime(target);
			}
			else if (thoriumPlayer.accSoulStone)
			{
				thoriumTarget.TrySetSoulStoneTime(target);
			}
			return;
		}
		ref int hitCount = ref thoriumPlayer.whipTipHit;
		hitCount++;
		if (hitCount >= 8)
		{
			hitCount = 0;
			if (thoriumPlayer.accNecroticSkull)
			{
				SpawnNecroticSkullProjectile(source, player, ((Entity)target).Center, Vector2.UnitY * -5f);
			}
			else if (thoriumPlayer.accSoulStone)
			{
				SpawnSoulStoneProjectile(source, player, ((Entity)target).Center, Vector2.UnitY * -5f);
			}
		}
	}

	public override bool ShouldUpdatePosition()
	{
		return false;
	}

	public override void AI()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (!spawned)
		{
			spawned = true;
			((ModProjectile)this).Projectile.timeLeft = (timeLeftMax = (int)SetTimeLeft);
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				for (int i = 0; i < Main.maxProjectiles; i++)
				{
					Projectile whip = Main.projectile[i];
					if (((Entity)whip).active && whip.type == (int)((ModProjectile)this).Projectile.ai[0] && whip.owner == ((Entity)player).whoAmI)
					{
						WhipDistance = whip.WhipSettings.RangeMultiplier * player.whipRangeMultiplier;
						((ModProjectile)this).Projectile.netUpdate = true;
						break;
					}
				}
			}
		}
		timer++;
		int timerThreshold = timeLeftMax / 2;
		if (timer < timerThreshold)
		{
			((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center + ((Entity)((ModProjectile)this).Projectile).velocity * (56f * WhipDistance);
		}
		else
		{
			((ModProjectile)this).Projectile.friendly = true;
		}
		SpawnFX(thoriumPlayer);
	}

	private void SpawnFX(ThoriumPlayer thoriumPlayer)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (spawnedFX)
		{
			return;
		}
		if (thoriumPlayer.accNecroticSkull && timer == (int)((float)timeLeftMax / 2f))
		{
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)10, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center
			}, (int?)((ModProjectile)this).Projectile.owner);
			spawnedFX = true;
		}
		else if (thoriumPlayer.accNecromancersHeart && timer == (int)((float)timeLeftMax / 1.7f))
		{
			ParticleOrchestrator.RequestParticleSpawn(true, (ParticleOrchestraType)15, new ParticleOrchestraSettings
			{
				PositionInWorld = ((Entity)((ModProjectile)this).Projectile).Center
			}, (int?)((ModProjectile)this).Projectile.owner);
			spawnedFX = true;
		}
		else if (thoriumPlayer.accSoulStone && timer == (int)((float)timeLeftMax / 1.5f))
		{
			for (int u = 0; u < 25; u++)
			{
				int dust = Dust.NewDust(((Entity)((ModProjectile)this).Projectile).Center, 4, 4, 15, Utils.NextFloat(Main.rand, -3f, 3f), Utils.NextFloat(Main.rand, -3f, 3f), 255, default(Color), 1.5f);
				Main.dust[dust].noGravity = true;
			}
			spawnedFX = true;
		}
	}
}
