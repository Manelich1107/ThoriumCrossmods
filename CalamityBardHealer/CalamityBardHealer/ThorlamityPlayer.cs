using CalamityBardHealer.Buffs;
using CalamityBardHealer.Projectiles;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Empowerments;
using ThoriumMod.Projectiles.Healer;

namespace CalamityBardHealer;

public class ThorlamityPlayer : ModPlayer
{
	public bool yharimsJam;

	public bool ataxiaBard;

	public bool fleshWings;

	public bool dreadWings;

	public bool dragonWings;

	public bool silvaHealer;

	public bool omniSpeaker;

	public bool ataxiaHealer;

	public bool daedalusBard;

	public bool screamingClam;

	public bool elementalBloom;

	public bool saintessStatue;

	public bool demonBloodWings;

	public bool intergelacticBard;

	public bool intergelacticHealer;

	public bool noisebringerGoliath;

	public int tarragonBeat;

	public int iceCreamCoolDown;

	public int tarragonHeartbeat;

	public override void ResetEffects()
	{
		yharimsJam = false;
		ataxiaBard = false;
		fleshWings = false;
		dreadWings = false;
		dragonWings = false;
		silvaHealer = false;
		omniSpeaker = false;
		ataxiaHealer = false;
		daedalusBard = false;
		screamingClam = false;
		elementalBloom = false;
		saintessStatue = false;
		demonBloodWings = false;
		intergelacticBard = false;
		intergelacticHealer = false;
		noisebringerGoliath = false;
		if (iceCreamCoolDown > 0)
		{
			iceCreamCoolDown--;
		}
		else
		{
			iceCreamCoolDown = 0;
		}
	}

	public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		int s = ((!drawInfo.drawPlayer.armor[10].IsAir) ? 10 : 0);
		ModItem m = drawInfo.drawPlayer.armor[s].ModItem;
		if (m != null && ((ModType)m).Mod.Name == "CalamityBardHealer")
		{
			if (((ModType)m).Name == "VictideAmmoniteHat" || ((ModType)m).Name == "AugmentedAuricTeslaFeatheredHeadwear")
			{
				ref Vector2 helmetOffset = ref drawInfo.helmetOffset;
				helmetOffset -= Utils.RotatedBy(Vector2.UnitY, (double)drawInfo.drawPlayer.headRotation, default(Vector2)) * drawInfo.drawPlayer.gravDir * 6f;
			}
			else if (((ModType)m).Name == "VoidFaquirBiretta")
			{
				ref Vector2 helmetOffset2 = ref drawInfo.helmetOffset;
				helmetOffset2 -= Utils.RotatedBy(Vector2.UnitY, (double)drawInfo.drawPlayer.headRotation, default(Vector2)) * drawInfo.drawPlayer.gravDir * 4f;
			}
			else if (((ModType)m).Name == "VoidFaquirChapeau")
			{
				ref Vector2 helmetOffset3 = ref drawInfo.helmetOffset;
				helmetOffset3 -= Utils.RotatedBy(Vector2.UnitY, (double)drawInfo.drawPlayer.headRotation, default(Vector2)) * drawInfo.drawPlayer.gravDir * 2f;
			}
		}
	}

	public override void RefreshInfoAccessoriesFromTeamPlayers(Player otherPlayer)
	{
		if (otherPlayer.GetModPlayer<ThorlamityPlayer>().omniSpeaker)
		{
			omniSpeaker = true;
		}
		if (otherPlayer.GetModPlayer<ThorlamityPlayer>().daedalusBard)
		{
			daedalusBard = true;
		}
	}

	public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (!CalamityPlayer.areThereAnyDamnBosses)
		{
			return;
		}
		if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().rebirthStatuette)
		{
			Player player = ((ModPlayer)this).Player;
			player.respawnTimer /= 2;
			return;
		}
		if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().accSpiritsGrace)
		{
			((ModPlayer)this).Player.respawnTimer = (int)((float)((ModPlayer)this).Player.respawnTimer * 2f / 3f);
			return;
		}
		Enumerator<Projectile> enumerator = Main.ActiveProjectiles.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Projectile p = enumerator.Current;
			if (p.owner != ((Entity)((ModPlayer)this).Player).whoAmI && p.type == ModContent.ProjectileType<PhoenixStaffPro>() && ((Entity)p).DistanceSQ(((Entity)((ModPlayer)this).Player).Center) < 1000000f)
			{
				Player player2 = ((ModPlayer)this).Player;
				player2.respawnTimer -= (int)((float)((ModPlayer)this).Player.respawnTimer * p.ai[1]);
			}
		}
	}

	public override void OnHurt(HurtInfo info)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (silvaHealer && ((HurtInfo)(ref info)).Damage >= ((ModPlayer)this).Player.statLifeMax2 / 3)
		{
			int lowest = 0;
			int minLife = int.MaxValue;
			for (int i = 0; i < 255; i++)
			{
				if (((Entity)Main.player[i]).active && !Main.player[i].dead && i != ((Entity)((ModPlayer)this).Player).whoAmI && Main.player[i].statLife < minLife)
				{
					minLife = Main.player[i].statLife;
					lowest = i + 1;
				}
			}
			if (lowest > 0)
			{
				Main.player[lowest - 1].AddBuff(ModLoader.GetMod("ThoriumMod").Find<ModBuff>("SpiritualistBuff").Type, 1800, true, false);
			}
		}
		if (ataxiaHealer && ((HurtInfo)(ref info)).Damage > 75 && ((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<HydrothermalOasis>()] == 0 && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
		{
			int p = Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_OnHurt((Entity)(object)((ModPlayer)this).Player, (string)null), ((ModPlayer)this).Player.MountedCenter, Vector2.Zero, ModContent.ProjectileType<HydrothermalOasis>(), 0, 0f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
			NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
		}
		if (((ModPlayer)this).Player.HasBuff(ModContent.BuffType<AlluringSong>()))
		{
			Player player = ((ModPlayer)this).Player;
			player.statLife += 200;
			if (((ModPlayer)this).Player.statLife > ((ModPlayer)this).Player.statLifeMax2)
			{
				((ModPlayer)this).Player.statLife = ((ModPlayer)this).Player.statLifeMax2;
			}
			((ModPlayer)this).Player.HealEffect(250, true);
			((ModPlayer)this).Player.ClearBuff(ModContent.BuffType<AlluringSong>());
			NetMessage.SendData(16, -1, -1, (NetworkText)null, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
	}

	public override void OnHitNPCWithProj(Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile modProjectile = projectile.ModProjectile;
		if (((modProjectile != null) ? ((ModType)modProjectile).Mod.Name : null) == "CatalystMod")
		{
			ModProjectile modProjectile2 = projectile.ModProjectile;
			if (((modProjectile2 != null) ? ((ModType)modProjectile2).Name : null) == "AstralRocksProj")
			{
				if (Utils.NextBool(Main.rand, 5) && intergelacticHealer && ((ModPlayer)this).Player.statLife < ((ModPlayer)this).Player.statLifeMax2)
				{
					Player player = ((ModPlayer)this).Player;
					player.statLife += ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().healBonus;
					if (((ModPlayer)this).Player.statLife > ((ModPlayer)this).Player.statLifeMax2)
					{
						((ModPlayer)this).Player.statLife = ((ModPlayer)this).Player.statLifeMax2;
					}
					((ModPlayer)this).Player.HealEffect(((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().healBonus, true);
				}
				if (Utils.NextBool(Main.rand, 3) && intergelacticBard)
				{
					((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().HealInspiration(3, false);
				}
			}
		}
		if ((object)projectile.DamageType == ThoriumDamageBase<BardDamage>.Instance)
		{
			if (ataxiaBard && projectile.type != ModContent.ProjectileType<HydrothermalEruption>() && hit.Crit && ((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<HydrothermalEruption>()] == 0 && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				int p = Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, (((Entity)projectile).velocity != Vector2.Zero) ? Vector2.Normalize(((Entity)projectile).velocity) : (-Vector2.UnitY), ModContent.ProjectileType<HydrothermalEruption>(), 10 + (int)(Main.masterMode ? ((float)target.defense) : (Main.expertMode ? ((float)target.defense * 0.75f) : ((float)target.defense * 0.5f))), 0f, ((Entity)((ModPlayer)this).Player).whoAmI, (float)((Entity)target).whoAmI, 0f, 0f);
				NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
			}
			if (daedalusBard)
			{
				target.AddBuff(44, 240, false);
				target.AddBuff(324, 240, false);
			}
			if (omniSpeaker && !Utils.NextBool(Main.rand, 3))
			{
				target.AddBuff(ModLoader.GetMod("CalamityMod").Find<ModBuff>("GodSlayerInferno").Type, 300, false);
			}
		}
		else
		{
			if (daedalusBard && Utils.NextBool(Main.rand, 3))
			{
				target.AddBuff(324, 240, false);
			}
			if (omniSpeaker && Utils.NextBool(Main.rand, 3))
			{
				target.AddBuff(ModLoader.GetMod("CalamityMod").Find<ModBuff>("GodSlayerInferno").Type, 180, false);
			}
		}
		if ((object)projectile.DamageType == ThoriumDamageBase<HealerDamage>.Instance)
		{
			if (saintessStatue)
			{
				target.AddBuff(189, 300, false);
			}
			if (elementalBloom)
			{
				target.AddBuff(ModLoader.GetMod("CalamityMod").Find<ModBuff>("ElementalMix").Type, 300, false);
			}
		}
		if (fleshWings && Utils.NextBool(Main.rand, 5))
		{
			int healing = damageDone / 10;
			if (healing < 5)
			{
				healing = 5;
			}
			((ModPlayer)this).Player.HealEffect(healing, true);
			Player player2 = ((ModPlayer)this).Player;
			player2.statLife += healing;
			if (((ModPlayer)this).Player.statLife > ((ModPlayer)this).Player.statLifeMax2)
			{
				((ModPlayer)this).Player.statLife = ((ModPlayer)this).Player.statLifeMax2;
			}
		}
		if (dragonWings)
		{
			target.AddBuff(39, 300, false);
		}
	}

	public override void PostUpdateEquips()
	{
		if (((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().rogueStealthMax > 0f)
		{
			if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceRegen>().timer > 0)
			{
				CalamityPlayer modPlayer = ((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>();
				modPlayer.accStealthGenBoost += (float)(int)((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceRegen>().level * 0.05f;
			}
			if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceConsumptionChance>().timer > 0)
			{
				CalamityPlayer modPlayer2 = ((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>();
				modPlayer2.flatStealthLossReduction += ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceConsumptionChance>().level * 2;
			}
			if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceMaximum>().timer > 0)
			{
				CalamityPlayer modPlayer3 = ((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>();
				modPlayer3.rogueStealthMax += ((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().rogueStealthMax * (float)(int)((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().GetEmpTimer<ResourceMaximum>().level * 0.05f;
			}
		}
		if (!ModContent.GetInstance<BalanceConfig>().rogueThrowerMerge)
		{
			if (((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().omegaBlueSet)
			{
				ThoriumPlayer modPlayer4 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
				modPlayer4.bardResourceMax2 += 12;
				ThoriumPlayer modPlayer5 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
				modPlayer5.healBonus += 7;
				((ModPlayer)this).Player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.ItemDescriptions.OmegaBlueSetNoThrower") + "\n" + ((ModPlayer)this).Player.setBonus;
			}
			return;
		}
		if (((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().omegaBlueSet)
		{
			ThoriumPlayer modPlayer6 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			modPlayer6.techPointsMax++;
			ThoriumPlayer modPlayer7 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			modPlayer7.bardResourceMax2 += 12;
			ThoriumPlayer modPlayer8 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			modPlayer8.healBonus += 7;
			((ModPlayer)this).Player.setBonus = Language.GetTextValue("Mods.CalamityBardHealer.ItemDescriptions.OmegaBlueSet") + "\n" + ((ModPlayer)this).Player.setBonus;
		}
		if (((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().godSlayerThrowing || ((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().dsSetBonus)
		{
			ThoriumPlayer modPlayer9 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			modPlayer9.techPointsMax++;
		}
		if (((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().wearingRogueArmor)
		{
			ThoriumPlayer modPlayer10 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			modPlayer10.techPointsMax++;
		}
	}

	public override void PostUpdateBuffs()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().rageModeActive)
		{
			if (dreadWings)
			{
				ref StatModifier damage = ref ((ModPlayer)this).Player.GetDamage(DamageClass.Generic);
				damage += 0.5f;
			}
			if (demonBloodWings && ((ModPlayer)this).Player.statLife < ((ModPlayer)this).Player.statLifeMax2)
			{
				Player player = ((ModPlayer)this).Player;
				player.statLife++;
			}
			ThoriumPlayer modPlayer = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			modPlayer.bardResource++;
		}
		if (((ModPlayer)this).Player.GetModPlayer<CalamityPlayer>().adrenalineModeActive)
		{
			ThoriumPlayer modPlayer2 = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			modPlayer2.healBonus += ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().healBonus * 2;
		}
	}
}
