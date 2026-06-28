using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.Handlers.EmpoweredMinionHandler;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Minions;

public abstract class ArsenalStaffProBase : ModProjectile
{
	public float maxEnemySearchDistance = 500f;

	public float maxRetreatDistance = 600f;

	public float maxRetreatDistanceTargeting = 1000f;

	public float maxIdleDistancePlayer = 150f;

	public float dashSpeed = 6f;

	public Vector2 idleOffset = new Vector2(-60f, -40f);

	public bool hoverDown = true;

	public int hoverAmount;

	public int hoverValue;

	private const int State_Main = 0;

	private const int State_Noclip = 1;

	private const int State_Dash = 2;

	public int baseDamage = -1;

	public int previousEmpowerCount;

	public int CounterType => ModContent.ProjectileType<ArsenalStaffCounterPro>();

	public int State
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[0];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[0] = value;
		}
	}

	public int Timer
	{
		get
		{
			return (int)((ModProjectile)this).Projectile.ai[1];
		}
		set
		{
			((ModProjectile)this).Projectile.ai[1] = value;
		}
	}

	public virtual int EmpowerCount => Math.Max(Main.player[((ModProjectile)this).Projectile.owner].ownedProjectileCounts[CounterType] - 1, 0);

	public virtual int ComputeDamage()
	{
		return ((ModProjectile)this).Projectile.originalDamage;
	}

	public virtual void OnEmpower()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Rectangle rect = Utils.CenteredRectangle(((Entity)((ModProjectile)this).Projectile).Center, new Vector2(20f));
		for (int k = 0; k < 10; k++)
		{
			Dust obj = Dust.NewDustDirect(Utils.TopLeft(rect), rect.Width, rect.Height, 15, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 200, default(Color), 2f);
			obj.noGravity = true;
			obj.noLight = true;
		}
	}

	public virtual void OnDeEmpower()
	{
	}

	private void EmpowerAI()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (EmpowerCount > previousEmpowerCount)
		{
			OnEmpower();
		}
		else if (EmpowerCount < previousEmpowerCount)
		{
			OnDeEmpower();
		}
		previousEmpowerCount = EmpowerCount;
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		if (player.GetModPlayer<EmpoweredMinionModPlayer>().TryGetHighestDamage(CounterType, out var damage))
		{
			((ModProjectile)this).Projectile.originalDamage = damage;
		}
		Projectile projectile = ((ModProjectile)this).Projectile;
		StatModifier totalDamage = player.GetTotalDamage(DamageClass.Summon);
		projectile.damage = (int)((StatModifier)(ref totalDamage)).ApplyTo((float)ComputeDamage());
		((ModProjectile)this).Projectile.frame = EmpowerCount;
		int maxFrames = Main.projFrames[((ModProjectile)this).Projectile.type];
		if (((ModProjectile)this).Projectile.frame >= maxFrames)
		{
			((ModProjectile)this).Projectile.frame = maxFrames - 1;
		}
	}

	public sealed override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 4;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
		Sets.CultistIsResistantTo[((ModProjectile)this).Projectile.type] = true;
		Sets.MinionTargettingFeature[((ModProjectile)this).Projectile.type] = true;
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 5;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 0;
		ThoriumCacheHandler.ProjUnreplaceableMinion.Add(((ModProjectile)this).Projectile.type);
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public sealed override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 46;
		((Entity)((ModProjectile)this).Projectile).height = 46;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.scale = 1f;
		((ModProjectile)this).Projectile.DamageType = DamageClass.Summon;
		((ModProjectile)this).Projectile.minion = true;
		((ModProjectile)this).Projectile.friendly = true;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.minionSlots = 0f;
		((ModProjectile)this).Projectile.usesLocalNPCImmunity = true;
		((ModProjectile)this).Projectile.localNPCHitCooldown = 15;
		SafeSetDefaults();
	}

	public virtual void SafeSetDefaults()
	{
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = ModContent.Request<Texture2D>(((ModProjectile)this).Texture + "_Effect", (AssetRequestMode)2).Value;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector((float)texture.Width * 0.5f, (float)((Entity)((ModProjectile)this).Projectile).height * 0.5f);
		for (int k = 0; k < ((ModProjectile)this).Projectile.oldPos.Length; k++)
		{
			Rectangle frame = Utils.Frame(texture, 1, Main.projFrames[((ModProjectile)this).Projectile.type], 0, ((ModProjectile)this).Projectile.frame, 0, 0);
			Vector2 drawPos = ((ModProjectile)this).Projectile.oldPos[k] - Main.screenPosition + drawOrigin + new Vector2(0f, ((ModProjectile)this).Projectile.gfxOffY);
			Color color = new Color(255, 255, 255, 50) * 0.4f * ((float)(((ModProjectile)this).Projectile.oldPos.Length - k) / (float)((ModProjectile)this).Projectile.oldPos.Length);
			Main.EntitySpriteDraw(texture, drawPos, (Rectangle?)frame, color, ((ModProjectile)this).Projectile.rotation, drawOrigin, 1.25f + (float)Main.DiscoB * 0.0005f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override Color? GetAlpha(Color lightColor)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return Color.White;
	}

	public virtual void SafeAI(Player player)
	{
	}

	public virtual void AI_IsAttacking(Player player)
	{
	}

	public sealed override void AI()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0367: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_038b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_065b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_067b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0688: Unknown result type (might be due to invalid IL or missing references)
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		CheckActive(player, modPlayer);
		EmpowerAI();
		SafeAI(player);
		bool skipAI = false;
		if (State == 2)
		{
			AI_IsAttacking(player);
			Timer++;
			if (Timer > 45)
			{
				Timer = 1;
				State = 0;
				((ModProjectile)this).Projectile.extraUpdates = 0;
				((ModProjectile)this).Projectile.numUpdates = 0;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			else
			{
				skipAI = true;
			}
		}
		if (skipAI)
		{
			return;
		}
		Vector2 targetPos = ((Entity)((ModProjectile)this).Projectile).Center;
		bool hasTarget = false;
		if (State != 1)
		{
			((ModProjectile)this).Projectile.tileCollide = true;
		}
		if (((ModProjectile)this).Projectile.tileCollide && WorldGen.SolidTile(Framing.GetTileSafely((int)((Entity)((ModProjectile)this).Projectile).Center.X / 16, (int)((Entity)((ModProjectile)this).Projectile).Center.Y / 16)))
		{
			((ModProjectile)this).Projectile.tileCollide = false;
		}
		float enemySearchDistanceSQ = maxEnemySearchDistance * maxEnemySearchDistance;
		NPC targetNPC = ((ModProjectile)this).Projectile.OwnerMinionAttackTargetNPC;
		if (targetNPC != null && targetNPC.CanBeChasedBy((object)null, false))
		{
			float distSQ = Vector2.DistanceSquared(((Entity)targetNPC).Center, ((Entity)((ModProjectile)this).Projectile).Center);
			if (((Vector2.DistanceSquared(((Entity)((ModProjectile)this).Projectile).Center, targetPos) > distSQ && distSQ < enemySearchDistanceSQ) || !hasTarget) && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)targetNPC).position, ((Entity)targetNPC).width, ((Entity)targetNPC).height))
			{
				enemySearchDistanceSQ = distSQ;
				targetPos = ((Entity)targetNPC).Center;
				hasTarget = true;
			}
		}
		if (!hasTarget)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (npc.CanBeChasedBy((object)null, false))
				{
					float distSQ2 = Vector2.DistanceSquared(((Entity)npc).Center, ((Entity)((ModProjectile)this).Projectile).Center);
					if (((Vector2.DistanceSquared(((Entity)((ModProjectile)this).Projectile).Center, targetPos) > distSQ2 && distSQ2 < enemySearchDistanceSQ) || !hasTarget) && Collision.CanHitLine(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height, ((Entity)npc).position, ((Entity)npc).width, ((Entity)npc).height))
					{
						enemySearchDistanceSQ = distSQ2;
						targetPos = ((Entity)npc).Center;
						hasTarget = true;
					}
				}
			}
		}
		float retreatDistance = maxRetreatDistance;
		if (hasTarget)
		{
			retreatDistance = maxRetreatDistanceTargeting;
		}
		if (Vector2.DistanceSquared(((Entity)player).Center, ((Entity)((ModProjectile)this).Projectile).Center) > retreatDistance * retreatDistance)
		{
			State = 1;
			((ModProjectile)this).Projectile.tileCollide = false;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		if (hasTarget && State == 0)
		{
			Vector2 toTarget = targetPos - ((Entity)((ModProjectile)this).Projectile).Center;
			float num = ((Vector2)(ref toTarget)).Length();
			((Vector2)(ref toTarget)).Normalize();
			toTarget = ((!(num > 200f)) ? (toTarget * -4f) : (toTarget * 8f));
			((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * 40f + toTarget) / 41f;
		}
		else
		{
			bool noclipping = false;
			if (!noclipping)
			{
				noclipping = State == 1;
			}
			Vector2 toPlayer = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center + new Vector2(0f, -60f);
			float num2 = ((Vector2)(ref toPlayer)).Length();
			if (num2 < maxIdleDistancePlayer && noclipping && !Collision.SolidCollision(((Entity)((ModProjectile)this).Projectile).position, ((Entity)((ModProjectile)this).Projectile).width, ((Entity)((ModProjectile)this).Projectile).height))
			{
				State = 0;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			if (num2 > 2000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
			if (hoverDown)
			{
				hoverAmount++;
				if (hoverAmount % 15 == 0)
				{
					hoverValue++;
				}
				if (hoverAmount > 90)
				{
					hoverDown = false;
					hoverAmount = 0;
				}
			}
			else
			{
				hoverAmount++;
				if (hoverAmount % 15 == 0)
				{
					hoverValue--;
				}
				if (hoverAmount > 90)
				{
					hoverDown = true;
					hoverAmount = 0;
				}
			}
			Vector2 relativeToPlayer = ((Entity)player).Center - ((Entity)((ModProjectile)this).Projectile).Center;
			relativeToPlayer.X += idleOffset.X * (float)((Entity)player).direction;
			relativeToPlayer.Y += idleOffset.Y + (float)hoverValue;
			float length = ((Vector2)(ref relativeToPlayer)).Length();
			if (length > 1000f)
			{
				((Entity)((ModProjectile)this).Projectile).Center = ((Entity)player).Center;
			}
			float inertia = 3f;
			float speed = 4f;
			if (length > 200f)
			{
				speed += (length - 200f) * 0.05f;
				((ModProjectile)this).Projectile.tileCollide = false;
			}
			if (length < speed)
			{
				Projectile projectile = ((ModProjectile)this).Projectile;
				((Entity)projectile).velocity = ((Entity)projectile).velocity * 0.1f;
				speed = length;
			}
			if (relativeToPlayer.X != 0f || relativeToPlayer.Y != 0f)
			{
				((Vector2)(ref relativeToPlayer)).Normalize();
				relativeToPlayer *= speed;
			}
			((Entity)((ModProjectile)this).Projectile).velocity = (((Entity)((ModProjectile)this).Projectile).velocity * (inertia - 1f) + relativeToPlayer) / inertia;
		}
		((ModProjectile)this).Projectile.rotation = 0f;
		if (Timer > 0)
		{
			Timer += Main.rand.Next(1, 4);
		}
		if (Timer > 40)
		{
			Timer = 0;
			((ModProjectile)this).Projectile.netUpdate = true;
		}
		if (State == 0 && Timer == 0 && hasTarget && enemySearchDistanceSQ < 250000f)
		{
			Timer++;
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				State = 2;
				Vector2 toTarget2 = targetPos - ((Entity)((ModProjectile)this).Projectile).Center;
				((Vector2)(ref toTarget2)).Normalize();
				((Entity)((ModProjectile)this).Projectile).velocity = toTarget2 * dashSpeed;
				((ModProjectile)this).Projectile.netUpdate = true;
			}
		}
	}

	public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac)
	{
		fallThrough = true;
		return false;
	}

	public override bool MinionContactDamage()
	{
		return State == 2;
	}

	private void CheckActive(Player player, ThoriumPlayer modPlayer)
	{
		if (!((Entity)player).active || player.dead)
		{
			modPlayer.minionArsenalStaff = false;
		}
		if (modPlayer.minionArsenalStaff)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
	}
}
