using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Items;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Thorium;
using ThoriumMod.Items.Titan;
using ThoriumMod.NPCs.BossViscount;
using ThoriumMod.Projectiles.Bard;
using ThoriumMod.Projectiles.Scythe;
using ThoriumRework.Items;
using ThoriumRework.Projectiles;

namespace ThoriumRework;

public class ThoriumPlayer : ModPlayer
{
	internal bool wasViolatedByViscount;

	public int aggregate;

	public int thoriumSet = -1;

	public bool titanSet;

	public bool contract;

	public bool loudener;

	public bool pebblePick;

	public bool impulseAmp;

	public bool concussion;

	public bool flyingFlute;

	public bool lunateCharm;

	public bool oneirophobic;

	public override void OnEnterWorld()
	{
		wasViolatedByViscount = false;
		ThoriumRework.actuallyKilledForgottenOne = ThoriumWorld.downedForgottenOne;
		if (ModContent.GetInstance<ReworkConfig>().seizures)
		{
			Main.NewText(Language.GetTextValue("Mods.ThoriumRework.PhotosensitivityWarning"), byte.MaxValue, (byte)125, (byte)75);
		}
	}

	public override void ResetEffects()
	{
		if (wasViolatedByViscount && !CurrentFrameFlags.AnyActiveBossNPC)
		{
			wasViolatedByViscount = false;
		}
		titanSet = false;
		contract = false;
		loudener = false;
		pebblePick = false;
		impulseAmp = false;
		concussion = false;
		flyingFlute = false;
		lunateCharm = false;
		oneirophobic = false;
	}

	public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (drawInfo.drawPlayer.armor[(!drawInfo.drawPlayer.armor[10].IsAir) ? 10 : 0].ModItem is TitanHat)
		{
			ref Vector2 helmetOffset = ref drawInfo.helmetOffset;
			helmetOffset -= Utils.RotatedBy(Vector2.UnitY, (double)drawInfo.drawPlayer.headRotation, default(Vector2)) * drawInfo.drawPlayer.gravDir * 6f;
		}
	}

	public override void UpdateEquips()
	{
		ThoriumPlayer thoriumPlayer = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
		if (lunateCharm && ((ModPlayer)this).Player.statLife >= ((ModPlayer)this).Player.statLifeMax2 && thoriumPlayer.soulEssence >= 5)
		{
			thoriumPlayer.shieldHealth += thoriumPlayer.healBonus + 1;
		}
	}

	public override void PostUpdateEquips()
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		ItemReworksConfig irc = ModContent.GetInstance<ItemReworksConfig>();
		ThoriumPlayer thoriumPlayer = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
		if (irc.ThoriumArmor && ((ModPlayer)this).Player.armor[0].ModItem is ThoriumHelmet && ((ModPlayer)this).Player.armor[1].ModItem is ThoriumMail && ((ModPlayer)this).Player.armor[2].ModItem is ThoriumGreaves)
		{
			Player player = ((ModPlayer)this).Player;
			player.setBonus = player.setBonus + "\n" + Language.GetTextValue("Mods.ThoriumRework.ItemDescriptions.ThoriumArmor");
			if (irc.showItemReworks)
			{
				if (Utils.PressingShift(Main.keyState))
				{
					Player player2 = ((ModPlayer)this).Player;
					player2.setBonus = player2.setBonus + "\n" + Language.GetTextValue("tModLoader.ModifiedByMods") + ((ModType)this).Mod.DisplayName;
				}
				else
				{
					Player player3 = ((ModPlayer)this).Player;
					player3.setBonus = player3.setBonus + "\n" + Language.GetTextValue("tModLoader.ModifiedByModsHoldSHIFT");
				}
			}
			if (thoriumSet >= 10 && thoriumSet < ((ModPlayer)this).Player.itemTimeMax + 60)
			{
				thoriumSet++;
			}
			else if (thoriumSet < 0)
			{
				thoriumSet++;
			}
		}
		else
		{
			thoriumSet = -1;
		}
		if (irc.TitanArmor)
		{
			ModItem m = ((ModPlayer)this).Player.armor[0].ModItem;
			if (m != null && ((ModType)m).Mod.Name.StartsWith("Thorium") && ((ModType)m).Name.StartsWith("Titan") && ((ModPlayer)this).Player.armor[1].ModItem is TitanBreastplate && ((ModPlayer)this).Player.armor[2].ModItem is TitanGreaves)
			{
				Player player4 = ((ModPlayer)this).Player;
				player4.setBonus = player4.setBonus + "\n" + Language.GetTextValue("Mods.ThoriumRework.ItemDescriptions.TitanArmor");
				if (irc.showItemReworks)
				{
					if (Utils.PressingShift(Main.keyState))
					{
						Player player5 = ((ModPlayer)this).Player;
						player5.setBonus = player5.setBonus + "\n" + Language.GetTextValue("tModLoader.ModifiedByMods") + ((ModType)this).Mod.DisplayName;
					}
					else
					{
						Player player6 = ((ModPlayer)this).Player;
						player6.setBonus = player6.setBonus + "\n" + Language.GetTextValue("tModLoader.ModifiedByModsHoldSHIFT");
					}
				}
				titanSet = true;
				((ModPlayer)this).Player.GetCritChance(DamageClass.Generic) += thoriumPlayer.shieldHealth / 2;
			}
		}
		if (irc.OrnateArmor && thoriumPlayer.setOrnate)
		{
			if (thoriumPlayer.BardBigInstrumentActive)
			{
				thoriumPlayer.inspirationRegenTimer = 0f;
			}
			Player player7 = ((ModPlayer)this).Player;
			player7.setBonus = player7.setBonus + "\n" + Language.GetTextValue("Mods.ThoriumRework.ItemDescriptions.OrnateArmor");
			if (irc.showItemReworks)
			{
				if (Utils.PressingShift(Main.keyState))
				{
					Player player8 = ((ModPlayer)this).Player;
					player8.setBonus = player8.setBonus + "\n" + Language.GetTextValue("tModLoader.ModifiedByMods") + ((ModType)this).Mod.DisplayName;
				}
				else
				{
					Player player9 = ((ModPlayer)this).Player;
					player9.setBonus = player9.setBonus + "\n" + Language.GetTextValue("tModLoader.ModifiedByModsHoldSHIFT");
				}
			}
		}
		if (((ModPlayer)this).Player.empressBrooch && thoriumPlayer.accIncandescentAlacrity && irc.IncandescentAlacrity)
		{
			thoriumPlayer.accIncandescentAlacrityChargeFunctional = 3;
		}
	}

	public override void PostUpdate()
	{
		if (((ModPlayer)this).Player.armor[0].ModItem is TitanVisage && (float)((ModPlayer)this).Player.RollLuck(100) < ((ModPlayer)this).Player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance))
		{
			ThoriumPlayer thoriumPlayer = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			thoriumPlayer.healBonus *= 2;
			ModItem modItem = ((ModPlayer)this).Player.HeldItem.ModItem;
			ThoriumItem t = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
			if (t != null && t.isHealer)
			{
				thoriumPlayer.healBonus += t.healAmount;
			}
		}
		if (thoriumSet >= 10)
		{
			((ModPlayer)this).Player.electrified = true;
		}
	}

	public override void PostItemCheck()
	{
		Item item = ((ModPlayer)this).Player.HeldItem;
		if (item.prefix > -1 && ModContent.GetInstance<CompatConfig>().extraPrefixes && (item.prefix == ((ModType)this).Mod.Find<ModPrefix>("Simplified").Type || item.prefix == ((ModType)this).Mod.Find<ModPrefix>("Complicated").Type || item.prefix == ((ModType)this).Mod.Find<ModPrefix>("Favored").Type) && item.ModItem is BigInstrumentItemBase)
		{
			ThoriumPlayer thoriumPlayer = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			bool c = thoriumPlayer.bardBigInstrumentRotationShift;
			if (item.prefix == ((ModType)this).Mod.Find<ModPrefix>("Complicated").Type)
			{
				c = !c;
			}
			if (c)
			{
				thoriumPlayer.bardBigInstrumentRotation += thoriumPlayer.bardBigInstrumentRotationSpeed / 4f;
			}
			else
			{
				thoriumPlayer.bardBigInstrumentRotation -= thoriumPlayer.bardBigInstrumentRotationSpeed / 4f;
			}
		}
	}

	public override void ModifyHitNPCWithProj(Projectile projectile, NPC target, ref HitModifiers modifiers)
	{
		if (((Entity)projectile).whoAmI == ((ModPlayer)this).Player.heldProj)
		{
			((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().sheathTracker.ModifyDamage(target, ref modifiers);
		}
		if (!projectile.npcProj && !projectile.trap && projectile.IsMinionOrSentryRelated && ((ModPlayer)this).Player.armor[0].ModItem is TitanVisor && (float)((ModPlayer)this).Player.RollLuck(100) < ((ModPlayer)this).Player.GetCritChance(DamageClass.Summon) + 4f)
		{
			((HitModifiers)(ref modifiers)).SetCrit();
		}
	}

	public override void OnHitNPC(NPC target, HitInfo hit, int damageDone)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		if (titanSet && hit.Crit)
		{
			CombatText.NewText(((Entity)((ModPlayer)this).Player).Hitbox, new Color(30, 119, 232), "+2", false, true);
			ThoriumPlayer modPlayer = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
			modPlayer.shieldHealth += 2;
		}
		if (thoriumSet >= ((ModPlayer)this).Player.itemTimeMax + 60)
		{
			thoriumSet = -1;
			Vector2 spawnPos = Utils.ToRotationVector2(Utils.NextFloat(Main.rand, (float)Math.PI * 2f));
			if (Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
			{
				for (int i = 0; i < 5; i++)
				{
					int p = Projectile.NewProjectile(((Entity)((ModPlayer)this).Player).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Utils.RotatedBy(spawnPos, (double)((float)i * ((float)Math.PI * 2f) / 5f), default(Vector2)), ModContent.ProjectileType<Mjolnir>(), damageDone / 5 + 1, 10f, ((Entity)((ModPlayer)this).Player).whoAmI, (float)(-Main.rand.Next(5) - 1), 0f, 0f);
					NetMessage.SendData(27, -1, -1, (NetworkText)null, p, 0f, 0f, 0f, 0, 0, 0);
				}
			}
			thoriumSet = -9;
		}
		else if (thoriumSet > -1 && thoriumSet < 10)
		{
			ModItem modItem = ((ModPlayer)this).Player.HeldItem.ModItem;
			if (((modItem != null) ? ((ModType)modItem).Name.StartsWith("Thorium") : hit.Crit) || hit.Crit)
			{
				thoriumSet++;
			}
		}
	}

	public override void OnHitNPCWithProj(Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		ModProjectile modProjectile = projectile.ModProjectile;
		BardProjectile bardProj = (BardProjectile)(object)((modProjectile is BardProjectile) ? modProjectile : null);
		if (bardProj != null)
		{
			Vector2 val = Utils.Size(((Entity)projectile).Hitbox);
			float projectileSize = ((Vector2)(ref val)).Length();
			if (projectileSize > 80f)
			{
				projectileSize = 80f;
			}
			else if (projectileSize < 16f)
			{
				projectileSize = 16f;
			}
			BardInstrumentType instrumentType = bardProj.InstrumentType;
			switch (instrumentType - 1)
			{
			case 0:
			case 1:
				if (loudener && global::ThoriumRework.Projectiles.Loudener.ExplosionHere(((Entity)projectile).Center, ((Entity)((ModPlayer)this).Player).whoAmI) && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, ((Entity)projectile).velocity, ModContent.ProjectileType<global::ThoriumRework.Projectiles.Loudener>(), (((HitInfo)(ref hit)).Damage + damageDone) / 3, projectile.knockBack, projectile.owner, projectileSize * 0.02f + 0.2f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
				}
				break;
			case 2:
				if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().accWaxyRosin && loudener && global::ThoriumRework.Projectiles.Loudener.ExplosionHere(((Entity)projectile).Center, ((Entity)((ModPlayer)this).Player).whoAmI) && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, ((Entity)projectile).velocity, ModContent.ProjectileType<global::ThoriumRework.Projectiles.Loudener>(), (((HitInfo)(ref hit)).Damage + damageDone) / 2, projectile.knockBack, projectile.owner, projectileSize * 0.02f + 0.2f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
				}
				if (pebblePick)
				{
					Projectile val2 = new Projectile();
					val2.SetDefaults(projectile.type);
					((Entity)val2).position = ((Entity)projectile).position;
					val2.owner = projectile.owner;
					ModProjectile modProjectile2 = val2.ModProjectile;
					if (modProjectile2 != null)
					{
						modProjectile2.OnTileCollide(((Entity)projectile).velocity);
					}
				}
				break;
			case 3:
			{
				if (!concussion)
				{
					break;
				}
				int p = ModContent.ProjectileType<global::ThoriumRework.Projectiles.ConcussiveInstrument>();
				if (p != projectile.type && ((ModPlayer)this).Player.ownedProjectileCounts[p] < (loudener ? 7 : 5) && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, new Vector2(((Entity)target).position.X - ((Entity)target).oldPosition.X, -16f), p, (((HitInfo)(ref hit)).Damage + damageDone) / 3, projectile.knockBack, projectile.owner, (float)((Entity)target).whoAmI, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
					if (loudener && global::ThoriumRework.Projectiles.Loudener.ExplosionHere(((Entity)projectile).Center, ((Entity)((ModPlayer)this).Player).whoAmI))
					{
						NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, ((Entity)projectile).velocity, ModContent.ProjectileType<global::ThoriumRework.Projectiles.Loudener>(), (((HitInfo)(ref hit)).Damage + damageDone) / 3, projectile.knockBack, projectile.owner, projectileSize * 0.02f + 0.2f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
					}
				}
				break;
			}
			case 4:
				if (loudener && global::ThoriumRework.Projectiles.Loudener.ExplosionHere(((Entity)projectile).Center, ((Entity)((ModPlayer)this).Player).whoAmI) && impulseAmp && Main.myPlayer == ((Entity)((ModPlayer)this).Player).whoAmI)
				{
					NetMessage.SendData(27, -1, -1, (NetworkText)null, Projectile.NewProjectile(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, ((Entity)projectile).velocity, ModContent.ProjectileType<global::ThoriumRework.Projectiles.Loudener>(), (((HitInfo)(ref hit)).Damage + damageDone) / 2, projectile.knockBack, projectile.owner, projectileSize * 0.02f + 0.2f, 0f, 0f), 0f, 0f, 0f, 0, 0, 0);
				}
				break;
			}
		}
		if (((Entity)((ModPlayer)this).Player).whoAmI == projectile.owner && ((ModPlayer)this).Player.heldProj == ((Entity)projectile).whoAmI)
		{
			ModNPC nPC = NPCLoader.GetNPC(target.type);
			if (((nPC != null) ? ((ModType)nPC).Mod.Name : null) == "ThoriumMod" && (target.boss || Sets.ProjectileNPC[target.type]) && projectile.friendly && ((ModPlayer)this).Player.HeldItem.noMelee)
			{
				((ModPlayer)this).Player.HeldItem.noMelee = false;
				NPCLoader.OnHitByItem(target, ((ModPlayer)this).Player, ((ModPlayer)this).Player.HeldItem, ref hit, damageDone);
				((ModPlayer)this).Player.HeldItem.noMelee = true;
			}
		}
		if (contract)
		{
			if (projectile.ModProjectile is ScythePro && ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().soulEssence > 4)
			{
				if (aggregate < 10)
				{
					aggregate++;
				}
			}
			else if (aggregate > 0 && projectile.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) && ((ModPlayer)this).Player.heldProj != ((Entity)projectile).whoAmI)
			{
				int charge = 0;
				ModItem modItem = ((ModPlayer)this).Player.HeldItem.ModItem;
				ScytheItem ssc = (ScytheItem)(object)((modItem is ScytheItem) ? modItem : null);
				if (ssc != null)
				{
					charge = ssc.scytheSoulCharge;
				}
				else if (((ModPlayer)this).Player.heldProj > -1)
				{
					ModProjectile modProjectile3 = Main.projectile[((ModPlayer)this).Player.heldProj].ModProjectile;
					ScythePro spsc = (ScythePro)(object)((modProjectile3 is ScythePro) ? modProjectile3 : null);
					if (spsc != null)
					{
						charge = spsc.ScytheCharge;
					}
				}
				if (charge <= 0)
				{
					charge = 1;
				}
				((ModPlayer)this).Player.AddBuff(ModContent.BuffType<SoulEssence>(), 1800, true, false);
				CombatText.NewText(((Entity)target).Hitbox, new Color(100, 255, 200), charge, false, true);
				ThoriumPlayer modPlayer = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>();
				modPlayer.soulEssence += charge;
				if (((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().soulEssence > 4)
				{
					if (((ModPlayer)this).Player.heldProj != -1)
					{
						Rectangle hitbox = ((Entity)Main.projectile[((ModPlayer)this).Player.heldProj]).Hitbox;
						if (!((Rectangle)(ref hitbox)).Intersects(((Entity)projectile).Hitbox))
						{
							goto IL_0672;
						}
					}
					aggregate--;
				}
			}
		}
		goto IL_0672;
		IL_0672:
		if (((Entity)projectile).whoAmI == ((ModPlayer)this).Player.heldProj)
		{
			((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().sheathTracker.Strike(target, hit, damageDone);
		}
	}

	public override bool CanUseItem(Item item)
	{
		if (item.ModItem is BigInstrumentItemBase && ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().setOrnate)
		{
			bool right = ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().bardTimerRight;
			if (right)
			{
				if (((ModPlayer)this).Player.altFunctionUse == 2)
				{
					return false;
				}
				((ModPlayer)this).Player.altFunctionUse = 2;
			}
			if (((ModPlayer)this).Player.altFunctionUse != 2)
			{
				return ((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().bardTimer;
			}
			return right;
		}
		return ((ModPlayer)this).CanUseItem(item);
	}

	public override void ModifyHitByProjectile(Projectile projectile, ref HurtModifiers modifiers)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (projectile.hostile)
		{
			ModProjectile modProjectile = projectile.ModProjectile;
			if (modProjectile != null && ((ModType)modProjectile).Mod.Name.StartsWith("Thorium"))
			{
				ref StatModifier sourceDamage = ref modifiers.SourceDamage;
				sourceDamage *= ModContent.GetInstance<CompatConfig>().damageScale;
			}
		}
	}

	public override void OnHitByNPC(NPC npc, HurtInfo hurtInfo)
	{
		if (npc.ModNPC is BiteyBaby)
		{
			wasViolatedByViscount = true;
		}
	}

	public override void OnRespawn()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (wasViolatedByViscount && CurrentFrameFlags.AnyActiveBossNPC)
		{
			Enumerator<NPC> enumerator = Main.ActiveNPCs.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.ModNPC is Viscount)
				{
					return;
				}
			}
		}
		wasViolatedByViscount = false;
	}
}
