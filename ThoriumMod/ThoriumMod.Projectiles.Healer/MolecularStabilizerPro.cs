using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.Healer;

public class MolecularStabilizerPro : ModProjectile
{
	public const float InitialRangeTimerMax = 37.333332f;

	public const float BounceRangeMax = 336f;

	public bool reachedAtleastOnePlayer;

	public HashSet<int> healedPlayers = new HashSet<int>();

	public override string Texture => "ThoriumMod/Empty";

	public float Timer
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

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 4;
		((Entity)((ModProjectile)this).Projectile).height = 4;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.alpha = 255;
		((ModProjectile)this).Projectile.penetrate = -1;
		((ModProjectile)this).Projectile.timeLeft = 85381;
		((ModProjectile)this).Projectile.extraUpdates = 100;
	}

	public override void AI()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		Timer++;
		if (Timer > 4f)
		{
			for (int num452 = 0; num452 < 4; num452++)
			{
				Vector2 vector36 = ((Entity)((ModProjectile)this).Projectile).position;
				vector36 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)num452 * 0.25f);
				int num453 = Dust.NewDust(vector36, 1, 1, 180, 0f, 0f, 0, default(Color), 0.8f);
				Main.dust[num453].noGravity = true;
				Main.dust[num453].position = vector36;
				Main.dust[num453].scale = (float)Main.rand.Next(75, 100) * 0.012f;
				Dust obj = Main.dust[num453];
				obj.velocity *= 0.2f;
			}
			for (int i = 0; i < 4; i++)
			{
				Vector2 vector37 = ((Entity)((ModProjectile)this).Projectile).position;
				vector37 -= ((Entity)((ModProjectile)this).Projectile).velocity * ((float)i * 0.25f);
				int num455 = Dust.NewDust(vector37, 1, 1, 107, 0f, 0f, 0, default(Color), 0.8f);
				Main.dust[num455].noGravity = true;
				Main.dust[num455].position = vector37;
				Main.dust[num455].scale = (float)Main.rand.Next(75, 100) * 0.016f;
				Dust obj2 = Main.dust[num455];
				obj2.velocity *= 0.2f;
			}
		}
		if (!reachedAtleastOnePlayer && Timer > 37.333332f)
		{
			if (Main.myPlayer == ((ModProjectile)this).Projectile.owner)
			{
				((ModProjectile)this).Projectile.Kill();
			}
			return;
		}
		Player healer = Main.player[((ModProjectile)this).Projectile.owner];
		if (CheckNearestPlayer(healer, out var target))
		{
			if (target != null)
			{
				Vector2 toTarget = ((Entity)target).Center - ((Entity)((ModProjectile)this).Projectile).Center;
				((Entity)((ModProjectile)this).Projectile).velocity = Utils.SafeNormalize(toTarget, Vector2.Zero) * 15f;
			}
			Heal(healer);
		}
		else
		{
			((ModProjectile)this).Projectile.Kill();
		}
	}

	/// <summary>
	/// This handles both the first and consecutive heals and sets reachedAtleastOnePlayer
	/// </summary>
	private void Heal(Player healer)
	{
		int healAmount = 18;
		int radius = 40;
		for (int i = 0; i < 255; i++)
		{
			Player target = Main.player[i];
			if (((ModProjectile)this).Projectile.CanBeHealed(healer, target) && !healedPlayers.Contains(i) && ((ModProjectile)this).Projectile.CanBeHealed(healer, target, radius, null, i))
			{
				reachedAtleastOnePlayer = true;
				((ModProjectile)this).Projectile.ThoriumHeal(healAmount, radius, onHealEffects: true, bonusHealing: true, null, null, i);
				healedPlayers.Add(i);
			}
		}
	}

	/// <summary>
	/// Returns false if no player in suitable range found. targetOut can also be null if reachedAtleastOnePlayer is false
	/// </summary>
	private bool CheckNearestPlayer(Player healer, out Player targetOut)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		targetOut = null;
		if (reachedAtleastOnePlayer)
		{
			float maxDistSQ = float.MaxValue;
			for (int i = 0; i < 255; i++)
			{
				Player target = Main.player[i];
				if (((ModProjectile)this).Projectile.CanBeHealed(healer, target) && !healedPlayers.Contains(i))
				{
					float distSQ = ((Entity)((ModProjectile)this).Projectile).DistanceSQ(((Entity)target).Center);
					if (distSQ < 112896f && distSQ < maxDistSQ && Collision.CanHit(((Entity)((ModProjectile)this).Projectile).Center, 1, 1, ((Entity)target).Center, 1, 1))
					{
						maxDistSQ = distSQ;
						targetOut = target;
					}
				}
			}
			return targetOut != null;
		}
		return true;
	}
}
