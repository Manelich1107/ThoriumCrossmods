using System;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Core.EntitySources;

namespace ThoriumMod.Projectiles;

/// <summary>
/// Purely visual projectile, uses ai0
/// </summary>
public abstract class OrbitingDustPro : ModProjectile
{
	public int flyOut;

	public float rot;

	public Vector2 spoofedVelocity = Vector2.Zero;

	private bool onPlayer = true;

	/// <summary>
	/// Distance away from the center (aka radius)
	/// </summary>
	public virtual int Distance => 0;

	/// <summary>
	/// Amount of rotating sections
	/// </summary>
	public virtual int RotatingCount => 1;

	/// <summary>
	/// Amount of dusts spawned per section
	/// </summary>
	public virtual int DustCount => 1;

	/// <summary>
	/// Dust type, -1 for none
	/// </summary>
	public virtual int DustType => -1;

	/// <summary>
	/// Counter-clockwise to direction
	/// </summary>
	public virtual float Rotation => 0.2f;

	/// <summary>
	/// If rotation should depend on the entities direction
	/// </summary>
	public virtual bool RotationAffectedByDirection => true;

	/// <summary>
	/// If it should stick to the entity when it moves
	/// </summary>
	public virtual bool StayOnTarget => true;

	/// <summary>
	/// The whoAmI of the entity it tracks/is spawned on
	/// </summary>
	public int Index
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0] - 1;
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value + 1;
		}
	}

	public bool HasIndex
	{
		get
		{
			if (Index > -1)
			{
				if (!onPlayer)
				{
					return Index <= Main.maxNPCs;
				}
				return Index <= 255;
			}
			return false;
		}
	}

	public static int Spawn<T>(IEntitySource_HasAttachedEntity source, float ai1 = 0f) where T : OrbitingDustPro
	{
		return Spawn(source, ModContent.ProjectileType<T>(), ai1);
	}

	public static int Spawn(IEntitySource_HasAttachedEntity source, int type, float ai1 = 0f)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Entity target = source.AttachedEntity;
		return Projectile.NewProjectile((IEntitySource)source, target.Center, Vector2.Zero, type, 0, 0f, Main.myPlayer, 0f, ai1, 0f);
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.penetrate = 1;
		((ModProjectile)this).Projectile.timeLeft = 90;
	}

	public override void OnSpawn(IEntitySource source)
	{
		if (source is IEntitySource_HasAttachedEntity { AttachedEntity: var entity })
		{
			Index = entity.whoAmI;
			onPlayer = entity is Player;
		}
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(onPlayer);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		onPlayer = reader.ReadBoolean();
	}

	public sealed override void AI()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		if (!HasIndex)
		{
			((ModProjectile)this).Projectile.Kill();
			return;
		}
		Entity target = (Entity)((!onPlayer) ? ((object)Main.npc[Index]) : ((object)Main.player[Index]));
		if (StayOnTarget)
		{
			((Entity)((ModProjectile)this).Projectile).Center = target.Center;
			Player playerTarget = (Player)(object)((target is Player) ? target : null);
			if (playerTarget != null)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).Center = ((Entity)projectile).Center + new Vector2(0f, playerTarget.gfxOffY);
			}
			else
			{
				NPC npcTarget = (NPC)(object)((target is NPC) ? target : null);
				if (npcTarget != null)
				{
					Projectile projectile2 = ((ModProjectile)this).Projectile;
					((Entity)projectile2).Center = ((Entity)projectile2).Center + new Vector2(0f, npcTarget.gfxOffY);
				}
			}
		}
		int rotDir = (RotationAffectedByDirection ? Utils.ToDirectionInt(target.direction <= 0) : (-1));
		rot += (float)rotDir * Rotation;
		SafeAI(target);
		int rotatingCount = RotatingCount;
		for (int i = 0; i < rotatingCount; i++)
		{
			float offset = (float)i * ((float)Math.PI * 2f / (float)rotatingCount);
			Vector2 position = ((Entity)((ModProjectile)this).Projectile).Center + Utils.RotatedBy(new Vector2(0f, (float)(Distance + flyOut)), (double)(rot + offset), default(Vector2));
			int dustCount = DustCount;
			int dustType = DustType;
			if (dustType > -1)
			{
				for (int j = 0; j < dustCount; j++)
				{
					float xvel = spoofedVelocity.X / 3f * (float)j;
					float yvel = spoofedVelocity.Y / 3f * (float)j;
					int index = Dust.NewDust(position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, dustType, 0f, 0f, 0, default(Color), 1f);
					Dust dust = Main.dust[index];
					dust.position.X = position.X - xvel;
					dust.position.Y = position.Y - yvel;
					dust.velocity *= 0f;
					dust.noGravity = true;
					dust.noLight = true;
					ModifyDust(dust);
				}
			}
		}
	}

	public virtual void ModifyDust(Dust dust)
	{
	}

	public virtual void SafeAI(Entity target)
	{
	}
}
