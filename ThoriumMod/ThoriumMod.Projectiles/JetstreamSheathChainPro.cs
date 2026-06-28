using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Core.Sheaths;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class JetstreamSheathChainPro : ModProjectile
{
	private const int globalCooldownMax = 5;

	private int globalCooldown = 5;

	private readonly HashSet<int> hitTargets = new HashSet<int>();

	private readonly HashSet<int> foundTargets = new HashSet<int>();

	private Vector2 ScanCenter;

	private Vector2 lastHitPosition;

	private bool windup = true;

	private bool spawned;

	public override string Texture => "ThoriumMod/Empty";

	private float ScanRadius { get; set; }

	private int IgnoreWhoAmI { get; set; }

	private bool OnlyOneTargetInitially => IgnoreWhoAmI == -1;

	public override void SetStaticDefaults()
	{
		Sets.NoLiquidDistortion[((ModProjectile)this).Projectile.type] = true;
		ThoriumCacheHandler.ProjSheathStrike.Add(((ModProjectile)this).Projectile.type);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 10;
		((Entity)((ModProjectile)this).Projectile).height = 10;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Melee;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.extraUpdates = 20;
		((ModProjectile)this).Projectile.timeLeft = (((ModProjectile)this).Projectile.extraUpdates + 1) * 60;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 5 * (((ModProjectile)this).Projectile.extraUpdates + 1);
	}

	public override void OnSpawn(IEntitySource source)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!(source is JetstreamSheathChainEntitySource sheathSource))
		{
			IgnoreWhoAmI = -1;
			ScanCenter = ((Entity)((ModProjectile)this).Projectile).Center;
			ScanRadius = 256f;
		}
		else
		{
			IgnoreWhoAmI = sheathSource.IgnoreWhoAmI;
			ScanCenter = sheathSource.Center;
			ScanRadius = sheathSource.Radius;
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		Main.player[((ModProjectile)this).Projectile.owner].GetThoriumPlayer().sheathTracker.ApplyDamageFormula<JetstreamSheathData>(target, ref modifiers, ignoreHitCount: true, countAsCrit: false);
	}

	private void SpawnSlash(IEntitySource source, Vector2 position, Vector2 lastHitPosition)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			Vector2 velocity = position - lastHitPosition;
			float bonusRandomRotation = (OnlyOneTargetInitially ? ((float)Math.PI / 4f) : 0f);
			velocity = Utils.RotatedByRandom(velocity, (double)((float)Math.PI / 8f + bonusRandomRotation));
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<JetstreamSheathPro>(), 0, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		globalCooldown = 5;
		SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)((ModProjectile)this).Projectile).Center, (SoundUpdateCallback)null);
		SpawnSlash(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, lastHitPosition);
		lastHitPosition = ((Entity)target).Center;
	}

	public override bool? CanHitNPC(NPC target)
	{
		if (IgnoreWhoAmI == ((Entity)target).whoAmI || hitTargets.Contains(((Entity)target).whoAmI))
		{
			return false;
		}
		return ((ModProjectile)this).CanHitNPC(target);
	}

	public override void AI()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (windup)
		{
			if (((ModProjectile)this).Projectile.numUpdates == 0)
			{
				globalCooldown--;
				if (globalCooldown <= 0)
				{
					windup = false;
				}
			}
			return;
		}
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		List<int> suitableTargets = new List<int>();
		float maxDistSQ = float.MaxValue;
		Vector2 destination = ((Entity)player).Center;
		bool found = false;
		for (int i = 0; i < Main.maxNPCs; i++)
		{
			NPC npc = Main.npc[i];
			if (!npc.CanBeChasedBy((object)null, false) || i == IgnoreWhoAmI || !(((Entity)npc).DistanceSQ(ScanCenter) < ScanRadius * ScanRadius) || !Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)npc).Center, 1, 1))
			{
				continue;
			}
			float num = Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.X - ((Entity)npc).Center.X) + Math.Abs(((Entity)((ModProjectile)this).Projectile).Center.Y - ((Entity)npc).Center.Y);
			float distSQ = num * num;
			if (distSQ < maxDistSQ && globalCooldown == 0 && ((ModProjectile)this).Projectile.localNPCImmunity[((Entity)npc).whoAmI] == 0)
			{
				if (!hitTargets.Contains(((Entity)npc).whoAmI))
				{
					maxDistSQ = distSQ;
					destination = ((Entity)npc).Center;
					found = true;
				}
				suitableTargets.Add(((Entity)npc).whoAmI);
			}
		}
		if (!spawned)
		{
			spawned = true;
			bool cancelIfDummy = false;
			if (suitableTargets.Count == 0)
			{
				if (IgnoreWhoAmI > -1 && IgnoreWhoAmI < Main.maxNPCs)
				{
					cancelIfDummy = Main.npc[IgnoreWhoAmI].type == 488;
				}
				IgnoreWhoAmI = -1;
			}
			lastHitPosition = ((Entity)((ModProjectile)this).Projectile).Center;
			SpawnSlash(((Entity)((ModProjectile)this).Projectile).GetSource_FromThis((string)null), ((Entity)((ModProjectile)this).Projectile).Center, ((Entity)player).Center);
			if (cancelIfDummy)
			{
				((ModProjectile)this).Projectile.Kill();
				return;
			}
		}
		int total = JetstreamSheathData.SlashCount;
		if (((ModProjectile)this).Projectile.HandleChaining(hitTargets, foundTargets, total, (NPC n) => ((Entity)n).whoAmI != IgnoreWhoAmI && ((ModProjectile)this).Projectile.localNPCImmunity[((Entity)n).whoAmI] == 0))
		{
			return;
		}
		if (((ModProjectile)this).Projectile.numHits >= total)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		if (((ModProjectile)this).Projectile.numUpdates == 0 && globalCooldown > 0)
		{
			globalCooldown--;
		}
		if (found)
		{
			float speed = 8f;
			Vector2 towards = Utils.SafeNormalize(destination - ((Entity)((ModProjectile)this).Projectile).Center, Vector2.UnitY);
			float len = ((Vector2)(ref towards)).Length();
			if (len > 0f)
			{
				len = speed / len;
			}
			towards *= len;
			((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * 2f + towards) / 3f;
			return;
		}
		if (suitableTargets.Count > 0)
		{
			hitTargets.Clear();
			if (suitableTargets.Count >= 2 && ((ModProjectile)this).Projectile.localNPCImmunity[suitableTargets[0]] == 0)
			{
				hitTargets.Add(suitableTargets[0]);
			}
		}
		((Entity)((ModProjectile)this).Projectile).velocity = Vector2.Zero;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
