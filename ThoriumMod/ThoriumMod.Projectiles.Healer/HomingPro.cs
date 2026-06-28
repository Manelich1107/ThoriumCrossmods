using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public abstract class HomingPro : ThoriumProjectile
{
	/// <summary>
	/// Return true to home in on players (will use the PlayerCanBeHomedInOn and Heal hooks), or false to home in on enemies (will use the NPCCanBeHomedInOn hook)
	/// </summary>
	public abstract bool HomingOnPlayer { get; }

	public virtual Vector3 LightColor
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			Color transparent = Color.Transparent;
			return ((Color)(ref transparent)).ToVector3();
		}
	}

	public virtual float Speed => 2.5f;

	public virtual float Inertia => 20f;

	public virtual float Distance => 750f;

	public virtual bool Slowdown => true;

	public virtual void Heal()
	{
	}

	public virtual void SafeAI()
	{
	}

	public virtual bool PlayerCanBeHomedInOn(Player healer, Player player)
	{
		return ((ModProjectile)this).Projectile.CanBeHealed(healer, player, 0f, null, -1, ignoreHealer: false);
	}

	private void CheckPlayer(Player healer, Player player, ref Player target, ref float distance)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerCanBeHomedInOn(healer, player))
		{
			float dist = ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)player).Center);
			if (dist < distance)
			{
				distance = dist;
				target = player;
			}
		}
	}

	public virtual bool NPCCanBeHomedInOn(NPC npc)
	{
		return npc.CanBeChasedBy((object)null, false);
	}

	private void CheckNPC(NPC npc, ref NPC target, ref float distance)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (NPCCanBeHomedInOn(npc))
		{
			float dist = ((Entity)((ModProjectile)this).Projectile).Distance(((Entity)npc).Center);
			if (dist < distance)
			{
				distance = dist;
				target = npc;
			}
		}
	}

	public sealed override void AI()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, LightColor);
		Player healer = Main.player[((ModProjectile)this).Projectile.owner];
		float distance = Distance;
		Vector2 targetCenter = -Vector2.One;
		if (HomingOnPlayer)
		{
			Player target = null;
			if (Main.netMode == 0)
			{
				CheckPlayer(healer, healer, ref target, ref distance);
			}
			else
			{
				for (int k = 0; k < 255; k++)
				{
					Player player = Main.player[k];
					CheckPlayer(healer, player, ref target, ref distance);
				}
			}
			if (target != null)
			{
				targetCenter = ((Entity)target).Center;
				Heal();
			}
		}
		else
		{
			NPC target2 = null;
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				CheckNPC(npc, ref target2, ref distance);
			}
			if (target2 != null)
			{
				targetCenter = ((Entity)target2).Center;
			}
		}
		if (targetCenter != -Vector2.One)
		{
			Vector2 directionTo = ((Entity)((ModProjectile)this).Projectile).DirectionTo(targetCenter);
			((Vector2)(ref directionTo)).Normalize();
			directionTo *= Speed;
			((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * Inertia + directionTo) / (1f + Inertia);
		}
		else if (Slowdown)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.95f;
		}
		SafeAI();
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		return false;
	}
}
