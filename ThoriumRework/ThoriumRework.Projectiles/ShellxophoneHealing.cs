using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Utilities;

namespace ThoriumRework.Projectiles;

public class ShellxophoneHealing : ModProjectile
{
	public override string Texture => "ThoriumMod/Projectiles/Boss/ForgottenOneSpit";

	public override bool IsLoadingEnabled(Mod mod)
	{
		return ModContent.GetInstance<CompatConfig>().masterDrops;
	}

	public override void SetStaticDefaults()
	{
		Sets.TrailCacheLength[((ModProjectile)this).Projectile.type] = 8;
		Sets.TrailingMode[((ModProjectile)this).Projectile.type] = 2;
	}

	public override void SetDefaults()
	{
		((Entity)((ModProjectile)this).Projectile).width = 8;
		((Entity)((ModProjectile)this).Projectile).height = 8;
		((ModProjectile)this).Projectile.aiStyle = -1;
		((ModProjectile)this).Projectile.tileCollide = false;
		((ModProjectile)this).Projectile.ignoreWater = true;
		((ModProjectile)this).Projectile.timeLeft = 300;
	}

	public override void AI()
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_050d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModProjectile)this).Projectile.timeLeft < 5)
		{
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.alpha += 51;
		}
		else if (((ModProjectile)this).Projectile.alpha > 0)
		{
			Projectile projectile2 = ((ModProjectile)this).Projectile;
			projectile2.alpha -= 51;
		}
		if (((ModProjectile)this).Projectile.ai[0] < 0f)
		{
			((ModProjectile)this).Projectile.Kill();
		}
		else if (((ModProjectile)this).Projectile.ai[0] == 0f)
		{
			Player player = Main.player[((ModProjectile)this).Projectile.owner];
			float maxRange = float.PositiveInfinity;
			Enumerator<Player> enumerator = Main.ActivePlayers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Player heal = enumerator.Current;
				if (((Entity)heal).whoAmI != ((ModProjectile)this).Projectile.owner && heal.statLife < heal.statLifeMax2 && heal.team == player.team && !heal.dead && ((Entity)heal).Distance(Main.MouseWorld) < maxRange)
				{
					maxRange = ((Entity)heal).Distance(Main.MouseWorld);
					((ModProjectile)this).Projectile.ai[0] = ((Entity)heal).whoAmI + 1;
				}
			}
			if (((ModProjectile)this).Projectile.ai[0] > 0f)
			{
				NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
			}
		}
		else
		{
			Rectangle hitbox = ((Entity)((ModProjectile)this).Projectile).Hitbox;
			if (((Rectangle)(ref hitbox)).Intersects(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Hitbox))
			{
				Player player2 = Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1];
				int healAmount = 1 + PlayerHelper.GetThoriumPlayer(Main.player[((ModProjectile)this).Projectile.owner]).healBonus;
				EmpowermentTimer e = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<AquaticAbility>();
				if (e.timer > 0)
				{
					healAmount += e.level;
				}
				EmpowermentTimer e2 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<AttackSpeed>();
				if (e2.timer > 0)
				{
					healAmount += e2.level;
				}
				EmpowermentTimer e3 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<CriticalStrikeChance>();
				if (e3.timer > 0)
				{
					healAmount += e3.level;
				}
				EmpowermentTimer e4 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<Damage>();
				if (e4.timer > 0)
				{
					healAmount += e4.level;
				}
				EmpowermentTimer e5 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<DamageReduction>();
				if (e5.timer > 0)
				{
					healAmount += e5.level;
				}
				EmpowermentTimer e6 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<Defense>();
				if (e6.timer > 0)
				{
					healAmount += e6.level;
				}
				EmpowermentTimer e7 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<FlatDamage>();
				if (e7.timer > 0)
				{
					healAmount += e7.level;
				}
				EmpowermentTimer e8 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<FlightTime>();
				if (e8.timer > 0)
				{
					healAmount += e8.level;
				}
				EmpowermentTimer e9 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<InvincibilityFrames>();
				if (e9.timer > 0)
				{
					healAmount += e9.level;
				}
				EmpowermentTimer e10 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<JumpHeight>();
				if (e10.timer > 0)
				{
					healAmount += e10.level;
				}
				EmpowermentTimer e11 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<LifeRegeneration>();
				if (e11.timer > 0)
				{
					healAmount += e11.level;
				}
				EmpowermentTimer e12 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<MovementSpeed>();
				if (e12.timer > 0)
				{
					healAmount += e12.level;
				}
				EmpowermentTimer e13 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<ResourceConsumptionChance>();
				if (e13.timer > 0)
				{
					healAmount += e13.level;
				}
				EmpowermentTimer e14 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<ResourceGrabRange>();
				if (e14.timer > 0)
				{
					healAmount += e14.level;
				}
				EmpowermentTimer e15 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<ResourceMaximum>();
				if (e15.timer > 0)
				{
					healAmount += e15.level;
				}
				EmpowermentTimer e16 = PlayerHelper.GetThoriumPlayer(player2).GetEmpTimer<ResourceRegen>();
				if (e16.timer > 0)
				{
					healAmount += e16.level;
				}
				if (((ModProjectile)this).Projectile.owner == Main.myPlayer)
				{
					NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)((ModProjectile)this).Projectile).GetSource_OnHit((Entity)(object)player2, (string)null), ((Entity)player2).Center, Vector2.Zero, ModContent.ProjectileType<HealNoEffects>(), 0, 0f, ((ModProjectile)this).Projectile.owner, (float)healAmount, (float)((Entity)player2).whoAmI, 0f), 0f, 0f, 0f, 0, 0, 0);
					((ModProjectile)this).Projectile.ai[0] = -1f;
					NetMessage.SendData(27, -1, -1, (NetworkText)null, ((Entity)((ModProjectile)this).Projectile).whoAmI, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			else
			{
				Projectile projectile3 = ((ModProjectile)this).Projectile;
				((Entity)projectile3).velocity = ((Entity)projectile3).velocity + Vector2.Normalize(((Entity)Main.player[(int)((ModProjectile)this).Projectile.ai[0] - 1]).Center - ((Entity)((ModProjectile)this).Projectile).Center) * 0.43f;
				Projectile projectile4 = ((ModProjectile)this).Projectile;
				((Entity)projectile4).velocity = ((Entity)projectile4).velocity * 0.97f;
			}
		}
		((ModProjectile)this).Projectile.rotation = Utils.ToRotation(((Entity)((ModProjectile)this).Projectile).velocity) + (float)Math.PI / 2f;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = (Texture2D)ModContent.Request<Texture2D>(((ModProjectile)this).Texture, (AssetRequestMode)2);
		Vector2 drawOrigin = new Vector2((float)texture.Width) * 0.5f;
		Vector2 drawOffset = ((Entity)((ModProjectile)this).Projectile).Size * 0.5f + Main.screenPosition;
		for (int i = 0; i < ((ModProjectile)this).Projectile.oldPos.Length; i++)
		{
			Main.EntitySpriteDraw(texture, ((ModProjectile)this).Projectile.oldPos[i] - drawOffset, (Rectangle?)null, ((ModProjectile)this).Projectile.GetAlpha(lightColor) * ((float)(((ModProjectile)this).Projectile.oldPos.Length - i) / (float)((ModProjectile)this).Projectile.oldPos.Length) * 0.25f, ((ModProjectile)this).Projectile.oldRot[i], drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		}
		Main.EntitySpriteDraw(texture, ((Entity)((ModProjectile)this).Projectile).position - drawOffset, (Rectangle?)null, ((ModProjectile)this).Projectile.GetAlpha(lightColor), ((ModProjectile)this).Projectile.rotation, drawOrigin, ((ModProjectile)this).Projectile.scale, (SpriteEffects)0, 0f);
		return false;
	}

	public override bool? CanDamage()
	{
		return false;
	}
}
