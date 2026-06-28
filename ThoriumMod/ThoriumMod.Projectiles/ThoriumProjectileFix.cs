using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.NPCs;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles;

public class ThoriumProjectileFix : GlobalProjectile
{
	public override void SetDefaults(Projectile projectile)
	{
		if (!(projectile.ModProjectile is ThoriumProjectile thoriumProjectile))
		{
			return;
		}
		thoriumProjectile.spawnedTimeLeft = projectile.timeLeft;
		if (thoriumProjectile.fadeOutTime > 0 || thoriumProjectile.fadeOutSpeed > 0)
		{
			float remainingAlpha = 255f;
			if (thoriumProjectile.fadeOutTime > 0 && thoriumProjectile.fadeOutSpeed == 0)
			{
				thoriumProjectile.fadeOutSpeed = (int)(remainingAlpha / (float)thoriumProjectile.fadeOutTime);
			}
			else if (thoriumProjectile.fadeOutTime == 0 && thoriumProjectile.fadeOutSpeed > 0)
			{
				thoriumProjectile.fadeOutTime = (int)(remainingAlpha / (float)thoriumProjectile.fadeOutSpeed);
			}
		}
		if (thoriumProjectile.fadeInTime > 0 || thoriumProjectile.fadeInSpeed > 0)
		{
			float remainingAlpha2 = projectile.alpha;
			if (thoriumProjectile.fadeInTime > 0 && thoriumProjectile.fadeInSpeed == 0)
			{
				thoriumProjectile.fadeInSpeed = (int)(remainingAlpha2 / (float)thoriumProjectile.fadeInTime);
			}
			else if (thoriumProjectile.fadeInTime == 0 && thoriumProjectile.fadeInSpeed > 0)
			{
				thoriumProjectile.fadeInTime = (int)(remainingAlpha2 / (float)thoriumProjectile.fadeInSpeed);
			}
		}
	}

	public override void PostAI(Projectile projectile)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (!(projectile.ModProjectile is ThoriumProjectile thoriumProjectile))
		{
			return;
		}
		if (thoriumProjectile.fadeOutTime > 0 && thoriumProjectile.fadeOutSpeed > 0 && projectile.timeLeft < thoriumProjectile.fadeOutTime)
		{
			projectile.alpha += thoriumProjectile.fadeOutSpeed;
			if (projectile.alpha > 255)
			{
				projectile.alpha = 255;
			}
		}
		if (thoriumProjectile.fadeInTime > 0 && thoriumProjectile.fadeInSpeed > 0 && projectile.timeLeft >= thoriumProjectile.spawnedTimeLeft - thoriumProjectile.fadeInTime)
		{
			projectile.alpha -= thoriumProjectile.fadeInSpeed;
			if (projectile.alpha < 0)
			{
				projectile.alpha = 0;
			}
		}
		if (thoriumProjectile.forwardRotation)
		{
			projectile.rotation = Utils.ToRotation(((Entity)projectile).velocity) + thoriumProjectile.rotationOffset;
		}
		if (thoriumProjectile.xRotationSpeed != 0f)
		{
			projectile.rotation += (float)Utils.ToDirectionInt(((Entity)projectile).velocity.X > 0f) * thoriumProjectile.xRotationSpeed;
		}
		if (thoriumProjectile.hoverProjectile)
		{
			thoriumProjectile.hoverProjectileAmount++;
			if (thoriumProjectile.hoverProjectileAmount % 15 == 0)
			{
				((Entity)projectile).position.Y += Utils.ToDirectionInt(thoriumProjectile.hoverProjectileState);
			}
			if (thoriumProjectile.hoverProjectileAmount > 90)
			{
				thoriumProjectile.hoverProjectileState = !thoriumProjectile.hoverProjectileState;
				thoriumProjectile.hoverProjectileAmount = 0;
			}
		}
	}

	public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (!projectile.npcProj && !projectile.trap && ((Entity)Main.player[projectile.owner]).whoAmI == Main.myPlayer && !projectile.noDropItem && ThoriumCacheHandler.ProjItemDropCache.TryGetValue(projectile.type, out var data) && data.dropContext.HasFlag(DropContext.OnTileCollide) && data.CanDropItem(projectile))
		{
			data.DropItem(projectile);
		}
		if (projectile.ModProjectile is ThoriumProjectile { tileBounceStyle: >0 } thoriumProjectile)
		{
			if (((Entity)projectile).velocity.X != oldVelocity.X)
			{
				((Entity)projectile).velocity.X = 0f - oldVelocity.X;
			}
			if (((Entity)projectile).velocity.Y != oldVelocity.Y)
			{
				((Entity)projectile).velocity.Y = 0f - oldVelocity.Y;
			}
			if (thoriumProjectile.tileBounceStyle > 1)
			{
				Collision.HitTiles(((Entity)projectile).position, ((Entity)projectile).velocity, ((Entity)projectile).width, ((Entity)projectile).height);
			}
			return false;
		}
		return ((GlobalProjectile)this).OnTileCollide(projectile, oldVelocity);
	}

	public override void ModifyHitNPC(Projectile projectile, NPC target, ref HitModifiers modifiers)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)target).active && projectile.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) && target.GetThoriumGlobalNPC().debuffEnfeeble)
		{
			ref AddableFloat flatBonusDamage = ref modifiers.FlatBonusDamage;
			flatBonusDamage += (float)LightsLament.FlatDamage;
		}
	}

	public override void OnHitNPC(Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		_ = Main.player[projectile.owner];
		if (!projectile.noDropItem && ThoriumCacheHandler.ProjItemDropCache.TryGetValue(projectile.type, out var data) && data.dropContext.HasFlag(DropContext.OnHitNPC) && data.CanDropItem(projectile, target))
		{
			data.DropItem(projectile, target);
		}
		if (projectile.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance))
		{
			HealerOnHitNPC(projectile, target, hit, damageDone);
		}
	}

	private void HealerOnHitNPC(Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.player[projectile.owner];
		IEntitySource source = ((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null);
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		ThoriumGlobalNPC thoriumTarget = target.GetThoriumGlobalNPC();
		bool isHostile = target.IsHostile();
		if (isHostile && projectile.ModProjectile is ThoriumProjectile { lifeStealHealer: >0 } thoriumProjectile)
		{
			player.HealLife(thoriumProjectile.lifeStealHealer + thoriumPlayer.healBonus);
		}
		if (thoriumPlayer.buffArcanePotion && thoriumPlayer.buffArcanePotionCooldown <= 0 && isHostile)
		{
			for (int k = 0; k < 5; k++)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, new Vector2(Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f)), ModContent.ProjectileType<ArcanePotionPro>(), 0, 0f, projectile.owner, 0f, 0f, 0f);
			}
			thoriumPlayer.buffArcanePotionCooldown = 300;
		}
		if (thoriumPlayer.setCoral && isHostile)
		{
			thoriumPlayer.setCoralDamage += ((((Entity)player).wet || thoriumPlayer.oldDrownedDoubloon) ? ((int)((float)damageDone * 1.5f)) : damageDone);
		}
		if (thoriumPlayer.setIridescent && Utils.NextFloat(Main.rand) < (float)IridescentHelmet.SetLightFlashChance / 100f)
		{
			SoundEngine.PlaySound(ref SoundID.Item100, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
			for (int i = 0; i < 20; i++)
			{
				int dust = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 87, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 0, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
			}
			for (int j = 0; j < 10; j++)
			{
				int dust2 = Dust.NewDust(((Entity)target).position, ((Entity)target).width, ((Entity)target).height, 91, (float)Main.rand.Next(-2, 2), (float)Main.rand.Next(-2, 2), 0, default(Color), 1.15f);
				Main.dust[dust2].noGravity = true;
			}
			int healNoEffects = ModContent.ProjectileType<HealNoEffects>();
			int heal = 0;
			if (isHostile)
			{
				for (int l = 0; l < 255; l++)
				{
					Player ally = Main.player[l];
					if (((Entity)ally).active && !ally.dead && ally != player && ally.statLife < ally.statLifeMax2 && ((Entity)ally).DistanceSQ(((Entity)projectile).Center) < 250000f)
					{
						Projectile.NewProjectile(source, ((Entity)ally).Center, Vector2.Zero, healNoEffects, 0, 0f, projectile.owner, (float)heal, (float)((Entity)ally).whoAmI, 0f);
					}
				}
			}
			for (int u = 0; u < Main.maxNPCs; u++)
			{
				NPC enemyTarget = Main.npc[u];
				if (enemyTarget.CanBeChasedBy((object)null, false) && ((Entity)enemyTarget).DistanceSQ(((Entity)player).Center) < 62500f)
				{
					enemyTarget.AddBuff(31, 120, false);
				}
			}
		}
		if (thoriumPlayer.darkIntent)
		{
			thoriumTarget.SetDarkIntentTime(target, player, 600, broadcast: true);
		}
		if (thoriumPlayer.warlockSet && Utils.NextFloat(Main.rand) < 0.5f)
		{
			int shadowWispType = ModContent.ProjectileType<ShadowWisp>();
			if (player.ownedProjectileCounts[shadowWispType] < WarlockHood.SetShadowWispMax)
			{
				Projectile.NewProjectile(source, ((Entity)target).Center, Vector2.UnitY * -2f, shadowWispType, (int)((float)projectile.damage * 0.5f), 0f, Main.myPlayer, 0f, 0f, 0f);
			}
		}
	}

	public override void OnKill(Projectile projectile, int timeLeft)
	{
		if (!projectile.npcProj && !projectile.trap && ((Entity)Main.player[projectile.owner]).whoAmI == Main.myPlayer && !projectile.noDropItem && ThoriumCacheHandler.ProjItemDropCache.TryGetValue(projectile.type, out var data) && data.dropContext.HasFlag(DropContext.Kill) && data.CanDropItem(projectile))
		{
			data.DropItem(projectile);
		}
	}
}
