using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ThoriumGlobalPro : GlobalProjectile
{
	/// <summary>
	/// Used for <see cref="M:ThoriumMod.Utilities.ProjectileHelper.Despawn(Terraria.Projectile)" />, in the case of high ping clients requesting a kill more than once on the same projectile
	/// </summary>
	public bool clientRequestedDespawn;

	/// <summary>
	/// Used alongside <see cref="T:ThoriumMod.Core.EntitySources.IEntitySource_HasScaling" /> to increase a projectiles scale on spawn
	/// </summary>
	private bool spawnedFromEntityScalingSource;

	private bool adjustedHitboxFromEntityScaling;

	private float entityScalingScale;

	private bool summonedWithSteamkeeperWatchEquipped;

	private bool spawnedFromGunProj;

	private bool spawnedFromMartianItem;

	private bool spawnedFromDemonBloodItem;

	private byte initialVelocity;

	public override bool InstancePerEntity => true;

	/// <summary>
	/// Within AI, ModProjectiles that utilize AIType get their type assigned to that instead. In PreAI their actual type is accessible so it's cached
	/// </summary>
	public int? TrueType { get; private set; }

	public int SteamkeeperWatchTimer { get; private set; }

	public bool SteamkeeperWatchTimerDecaying { get; private set; }

	public static bool EnablePickAmmoWorkaround { get; private set; }

	/// <summary>
	/// Populated by items that spawn generic projectiles which should trigger Demon Blood effect
	/// </summary>
	public static HashSet<int> ItemSpawnsDemonBloodGenericProj { get; private set; }

	public bool HasInitialVelocity => initialVelocity != 0;

	/// <summary>
	/// This is only assigned if the projectile is in <see cref="P:ThoriumMod.Projectiles.ThoriumGlobalPro.NeedsInitialVelocity" />
	/// </summary>
	public float InitialVelocity
	{
		get
		{
			return (float)(int)initialVelocity / 10f;
		}
		private set
		{
			initialVelocity = (byte)Math.Min(255f, value * 10f);
		}
	}

	/// <summary>
	/// Populated by projectiles that need initial velocity (synced)
	/// </summary>
	public static HashSet<int> NeedsInitialVelocity { get; private set; }

	public override void Load()
	{
		ItemSpawnsDemonBloodGenericProj = new HashSet<int>();
		NeedsInitialVelocity = new HashSet<int>();
	}

	public override void Unload()
	{
		ItemSpawnsDemonBloodGenericProj = null;
		NeedsInitialVelocity = null;
	}

	public override void OnSpawn(Projectile projectile, IEntitySource source)
	{
		if (source is IEntitySource_HasScaling hasScaling)
		{
			spawnedFromEntityScalingSource = true;
			entityScalingScale = hasScaling.Scale;
		}
		EntitySource_ItemUse_WithAmmo withAmmo = (EntitySource_ItemUse_WithAmmo)(object)((source is EntitySource_ItemUse_WithAmmo) ? source : null);
		if (withAmmo != null)
		{
			int itemType = ((EntitySource_ItemUse)withAmmo).Item.type;
			if (Sets.gunProj[itemType])
			{
				spawnedFromGunProj = true;
			}
			if (ItemSpawnsDemonBloodGenericProj.Contains(itemType))
			{
				spawnedFromDemonBloodItem = true;
			}
			if (ThoriumCacheHandler.MartianItemIDCache.Contains(itemType))
			{
				spawnedFromMartianItem = true;
			}
		}
		EntitySource_Parent parent = (EntitySource_Parent)(object)((source is EntitySource_Parent) ? source : null);
		if (parent != null)
		{
			Entity entity = parent.Entity;
			Projectile parentProj = (Projectile)(object)((entity is Projectile) ? entity : null);
			if (parentProj != null)
			{
				Player parentPlayer = default(Player);
				if (parentProj.TryGetOwner(ref parentPlayer))
				{
					SetSteamkeeperWatchSummonedFlag(projectile, parentPlayer);
				}
			}
			else
			{
				Entity entity2 = parent.Entity;
				Player player = (Player)(object)((entity2 is Player) ? entity2 : null);
				if (player != null)
				{
					SetSteamkeeperWatchSummonedFlag(projectile, player);
				}
			}
		}
		if (NeedsInitialVelocity.Contains(projectile.type))
		{
			InitialVelocity = ((Vector2)(ref ((Entity)projectile).velocity)).Length();
		}
	}

	public override void SendExtraAI(Projectile projectile, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		bitWriter.WriteBit(spawnedFromEntityScalingSource);
		bitWriter.WriteBit(HasInitialVelocity);
		if (spawnedFromEntityScalingSource)
		{
			binaryWriter.Write(entityScalingScale);
		}
		if (HasInitialVelocity)
		{
			binaryWriter.Write(initialVelocity);
		}
	}

	public override void ReceiveExtraAI(Projectile projectile, BitReader bitReader, BinaryReader binaryReader)
	{
		spawnedFromEntityScalingSource = bitReader.ReadBit();
		bool num = bitReader.ReadBit();
		if (spawnedFromEntityScalingSource)
		{
			entityScalingScale = binaryReader.ReadSingle();
		}
		if (num)
		{
			initialVelocity = binaryReader.ReadByte();
		}
	}

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref HitModifiers modifiers)
	{
		HandleDemonBlood_ModifyHit(projectile, target, ref modifiers);
	}

	public override void OnHitNPC(Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		HandleDemonBlood_OnHit(projectile, target, hit, damageDone);
	}

	public override bool PreAI(Projectile projectile)
	{
		TrueType = projectile.type;
		if (spawnedFromGunProj && Main.myPlayer == projectile.owner)
		{
			EnablePickAmmoWorkaround = true;
		}
		HandleSteamkeeperWatchTimer(projectile);
		HandleSteamkeeperWatchDamage(projectile);
		HandleMartianItemSummonDamage(projectile);
		return ((GlobalProjectile)this).PreAI(projectile);
	}

	public static bool ValidForDynamicSentryChecks(Projectile proj)
	{
		if (!proj.sentry)
		{
			if (Sets.SentryShot[proj.type])
			{
				return proj.ContinuouslyUpdateDamageStats;
			}
			return false;
		}
		return true;
	}

	private void SetSteamkeeperWatchSummonedFlag(Projectile projectile, Player player)
	{
		if (ValidForDynamicSentryChecks(projectile) && player.GetThoriumPlayer().accSteamkeeperWatch)
		{
			summonedWithSteamkeeperWatchEquipped = true;
		}
	}

	private void HandleSteamkeeperWatchTimer(Projectile projectile)
	{
		Player player = default(Player);
		if (projectile.owner != Main.myPlayer || !ValidForDynamicSentryChecks(projectile) || !summonedWithSteamkeeperWatchEquipped || projectile.numUpdates != -1 || !projectile.TryGetOwner(ref player))
		{
			return;
		}
		int timerMax = SteamkeeperWatch.DamageBuildupTimerMax;
		if (player.GetThoriumPlayer().accSteamkeeperWatch)
		{
			SteamkeeperWatchTimerDecaying = false;
			SteamkeeperWatchTimer++;
			if (SteamkeeperWatchTimer > timerMax)
			{
				SteamkeeperWatchTimer = timerMax;
			}
		}
		else
		{
			SteamkeeperWatchTimerDecaying = true;
			SteamkeeperWatchTimer -= 2;
			if (SteamkeeperWatchTimer < 0)
			{
				SteamkeeperWatchTimer = 0;
			}
		}
		if (SteamkeeperWatchTimer > 0)
		{
			float ratio = (float)SteamkeeperWatchTimer / (float)timerMax;
			projectile.damage = (int)((float)projectile.damage * (1f + ratio * (float)SteamkeeperWatch.DamageBuildupIncrease / 100f));
		}
	}

	private void HandleSteamkeeperWatchDamage(Projectile projectile)
	{
		Player player = default(Player);
		if (projectile.owner == Main.myPlayer && ValidForDynamicSentryChecks(projectile) && summonedWithSteamkeeperWatchEquipped && projectile.TryGetOwner(ref player))
		{
			int timerMax = SteamkeeperWatch.DamageBuildupTimerMax;
			if (SteamkeeperWatchTimer > 0)
			{
				float ratio = (float)SteamkeeperWatchTimer / (float)timerMax;
				projectile.damage = (int)((float)projectile.damage * (1f + ratio * (float)SteamkeeperWatch.DamageBuildupIncrease / 100f));
			}
		}
	}

	private void HandleMartianItemSummonDamage(Projectile projectile)
	{
		Player player = default(Player);
		if (projectile.owner == Main.myPlayer && (projectile.minion || projectile.sentry || projectile.ContinuouslyUpdateDamageStats) && spawnedFromMartianItem && projectile.TryGetOwner(ref player))
		{
			ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
			projectile.damage = (int)((StatModifier)(ref thoriumPlayer.martianDamage)).ApplyTo((float)projectile.damage);
		}
	}

	public override void AI(Projectile projectile)
	{
		if (spawnedFromEntityScalingSource)
		{
			AdjustHitboxFromEntityScaling(projectile);
		}
	}

	public override void PostAI(Projectile projectile)
	{
		EnablePickAmmoWorkaround = false;
	}

	private void AdjustHitboxFromEntityScaling(Projectile projectile)
	{
		if (!adjustedHitboxFromEntityScaling)
		{
			adjustedHitboxFromEntityScaling = true;
			float scaleIncrease = entityScalingScale;
			projectile.scale += scaleIncrease;
			int newWidth = (int)((float)((Entity)projectile).width * (1f + scaleIncrease));
			int newHeight = (int)((float)((Entity)projectile).height * (1f + scaleIncrease));
			projectile.Resize(newWidth, newHeight);
		}
	}

	private void HandleDemonBlood_ModifyHit(Projectile projectile, NPC target, ref HitModifiers modifiers)
	{
		if (spawnedFromDemonBloodItem)
		{
			Main.player[projectile.owner].GetThoriumPlayer().DemonBloodEffect_ModifyHit(target, ref modifiers);
		}
	}

	private void HandleDemonBlood_OnHit(Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (spawnedFromDemonBloodItem)
		{
			Player player = Main.player[projectile.owner];
			IEntitySource source = ((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null);
			player.GetThoriumPlayer().DemonBloodEffect_OnHit(source, target, hit, damageDone);
		}
	}
}
