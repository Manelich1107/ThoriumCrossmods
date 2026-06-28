using System;
using System.Collections.Generic;
using System.IO;
using CalamityMod;
using CalamityMod.Buffs.DamageOverTime;
using CalamityMod.CalPlayer;
using Microsoft.Xna.Framework;
using RagnarokMod.Buffs;
using RagnarokMod.Common.Configs;
using RagnarokMod.Items.BardItems.Accessories;
using RagnarokMod.Items.BardItems.Armor;
using RagnarokMod.Items.HealerItems.CalamityOverrides;
using RagnarokMod.Projectiles.Accessories;
using RagnarokMod.Projectiles.CalamityOverrides;
using RagnarokMod.Riffs;
using ReLogic.Utilities;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using ThoriumMod;
using ThoriumMod.Buffs;
using ThoriumMod.Buffs.Bard;
using ThoriumMod.Buffs.Healer;
using ThoriumMod.Buffs.Thrower;
using ThoriumMod.Empowerments;
using ThoriumMod.Items;
using ThoriumMod.Items.BossThePrimordials.Rhapsodist;
using ThoriumMod.Projectiles.Healer;
using ThoriumMod.Projectiles.Thrower;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace RagnarokMod.Utils;

public class RagnarokModPlayer : ModPlayer
{
	private static Mod thorium = ModLoader.GetMod("ThoriumMod");

	private static Mod calamity = ModLoader.GetMod("CalamityMod");

	private static int startMessageDisplayDelay = -1;

	public float oneTimeDamageReduction = 0f;

	public bool brimstoneFlamesOnHit = false;

	public byte activeRiffType = 0;

	public float savedMusicVolume = -1f;

	public HashSet<int> activeRiffTargets = new HashSet<int>();

	public static List<Action<Player, Player>> OnHealEffects = new List<Action<Player, Player>>();

	public bool stringInstrumentUsed = false;

	public bool batpoop = false;

	public bool redglassMonocle = false;

	public bool auricBardSet = false;

	public bool auricHealerSet = false;

	public bool tarraHealer = false;

	public bool tarraBard = false;

	public bool daedalusHealer = false;

	public bool daedalusBard = false;

	public bool godslayerBard = false;

	public bool silvaHealer = false;

	public bool bloodflareHealer = false;

	public bool bloodflareBard = false;

	public bool intergelacticBard = false;

	public bool intergelacticHealer = false;

	public bool nightfallen = false;

	public bool WhiteDwarf = false;

	public bool leviathanHeart = false;

	public bool sirenScale = false;

	public bool sirenVisualHidden = false;

	public ThoriumItem lastHeldItem;

	public int origLifeCost = 0;

	public int godslayerBardcurrentemp = 0;

	public int godslayerBardcurrentemplevel = 0;

	public int intergelacticBardcurrentemp = 0;

	public int intergelacticBardcurrentemplevel = 0;

	public int asteroidexhaustioncounter = 0;

	public int bloodflarebloodlust = 0;

	private int bloodflarepointreductiontimer = 0;

	private int bloodflarelastonhittimer = 0;

	private int bloodflareonhitcooldown = 0;

	public int elementalReaperCD = 0;

	public int elementalReaperIndex = 0;

	public bool accShinobiSigilFix = false;

	public bool blightAccFix = false;

	public bool throwGuideFix = false;

	public bool throwGuide2Fix = false;

	public bool throwGuide3Fix = false;

	public bool auricBoost;

	public bool shredderLifesteal = false;

	public int shredderLifestealCooldown = 0;

	public SlotId riffSlot;

	public bool riffPlaying;

	public int riffItemType = -1;

	public bool HasThaumonomicon = false;

	private int _dotTimer = 0;

	public float Vis { get; private set; } = 50f;

	public float Flux { get; private set; } = 0f;

	public override void OnEnterWorld()
	{
		if (ModContent.GetInstance<ClientConfig>().StartText)
		{
			startMessageDisplayDelay = Main.rand.Next(900, 3601);
		}
	}

	public override void OnHurt(HurtInfo info)
	{
		if (bloodflareHealer || bloodflareBard)
		{
			RemoveBloodFlareBloodlustPoints(25);
		}
	}

	public override void ModifyHitByNPC(NPC npc, ref HurtModifiers modifiers)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		if (oneTimeDamageReduction != 0f)
		{
			ref StatModifier finalDamage = ref modifiers.FinalDamage;
			finalDamage *= 1f - oneTimeDamageReduction;
			oneTimeDamageReduction = 0f;
		}
		if (((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<RelicOfConvergenceCrystalOverride>()] > 0 && ((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<RelicOfConvergenceOverride>())
		{
			ref StatModifier finalDamage2 = ref modifiers.FinalDamage;
			finalDamage2 *= RelicOfConvergenceOverride.IncomingDamageMultiplier;
		}
	}

	public override void ProcessTriggers(TriggersSet triggersSet)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Unknown result type (might be due to invalid IL or missing references)
		if (!ThoriumHotkeySystem.ArmorKey.JustPressed)
		{
			return;
		}
		if (auricBardSet && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<CreativeBlock>()) && BardItem.ConsumeInspiration(((ModPlayer)this).Player, 20, true))
		{
			SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<SoloistsHatSetBuff>(), 600, true, false);
			((BardItem)ModContent.GetInstance<InspiratorsHelmet>()).NetApplyEmpowerments(((ModPlayer)this).Player, BitsByte.op_Implicit((byte)0));
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<CreativeBlock>(), 2400, true, false);
			Vector2 offset3 = default(Vector2);
			for (int l = 0; l < 5; l++)
			{
				((Vector2)(ref offset3))._002Ector((float)Main.rand.Next(-50, 51), (float)Main.rand.Next(-50, 51));
				Dust obj4 = Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position + offset3, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 87, 0f, 0f, 0, default(Color), 2f);
				obj4.noGravity = true;
				obj4.velocity = -offset3 * 0.075f;
			}
		}
		if (auricHealerSet && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<DreamWeaversHoodDebuff>()) && ((ModPlayer)this).Player.CheckMana(200, true, false))
		{
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<DreamWeaversHoodDreamBuff>(), 600, true, false);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<DreamWeaversMaskBuff>(), 900, true, false);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<DreamWeaversHoodDebuff>(), 3660, true, false);
			SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
			for (int n = 0; n < 20; n++)
			{
				Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 173, (float)Main.rand.Next(-8, 9), (float)Main.rand.Next(-8, 9), 0, default(Color), 2f).noGravity = true;
			}
			for (int k2 = 0; k2 < 10; k2++)
			{
				Dust.NewDustDirect(((Entity)((ModPlayer)this).Player).position, ((Entity)((ModPlayer)this).Player).width, ((Entity)((ModPlayer)this).Player).height, 65, (float)Main.rand.Next(-8, 9), (float)Main.rand.Next(-8, 9), 0, default(Color), 1.4f).noGravity = true;
			}
		}
		if (daedalusHealer && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<AntarcticExhaustionDebuff>()) && ((ModPlayer)this).Player.CheckMana(100, true, false))
		{
			SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
			ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<AntarcticExhaustionDebuff>(), 3600, true, false);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<AntarcticReinforcementBuff>(), 900, true, false);
			thoriumPlayer.shieldHealth += 50;
			Player player = ((ModPlayer)this).Player;
			player.statLife += 50;
		}
		if (daedalusBard && !((ModPlayer)this).Player.HasBuff(ModContent.BuffType<AntarcticExhaustionDebuff>()) && BardItem.ConsumeInspiration(((ModPlayer)this).Player, 12, true))
		{
			SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
			((BardItem)ModContent.GetInstance<DaedalusHeadBard>()).NetApplyEmpowerments(((ModPlayer)this).Player, BitsByte.op_Implicit((byte)0));
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<AntarcticExhaustionDebuff>(), 3600, true, false);
			((ModPlayer)this).Player.AddBuff(ModContent.BuffType<AntarcticCreativityBuff>(), 900, true, false);
		}
		if (intergelacticBard && asteroidexhaustioncounter == 0)
		{
			asteroidexhaustioncounter = 1800;
			SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
			((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().HealInspiration(100, false);
		}
		if (intergelacticHealer && asteroidexhaustioncounter == 0)
		{
			asteroidexhaustioncounter = 1800;
			SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)null, (SoundUpdateCallback)null);
			Player player2 = ((ModPlayer)this).Player;
			player2.statLife += 50;
			ThoriumPlayer thoriumPlayer2 = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
			thoriumPlayer2.shieldHealth += 100;
		}
		if (bloodflareBard && !auricBardSet && bloodflarebloodlust >= 20)
		{
			RemoveBloodFlareBloodlustPoints(20);
			((ModPlayer)this).Player.GetModPlayer<ThoriumPlayer>().HealInspiration(10, false);
		}
		if (bloodflareHealer && !auricHealerSet && bloodflarebloodlust >= 20)
		{
			RemoveBloodFlareBloodlustPoints(20);
			ThoriumPlayer thoriumPlayer3 = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
			((ModPlayer)this).Player.Heal(25 + thoriumPlayer3.healBonus);
		}
	}

	public override void PreUpdateBuffs()
	{
		if (((ModPlayer)this).Player.HasBuff(ModContent.BuffType<LastStandBuff>()))
		{
			int bufftypeindex = -100;
			for (int i = 0; i < ((ModPlayer)this).Player.buffType.Length; i++)
			{
				if (((ModPlayer)this).Player.buffType[i] == ModContent.BuffType<LastStandBuff>())
				{
					bufftypeindex = i;
				}
			}
			if (((ModPlayer)this).Player.buffTime[bufftypeindex] > 480 && bufftypeindex != -100)
			{
				((ModPlayer)this).Player.buffTime[bufftypeindex] = 480;
			}
		}
		else
		{
			if (!((ModPlayer)this).Player.HasBuff(ModContent.BuffType<OceansBuffer>()))
			{
				return;
			}
			int bufftypeindex2 = -100;
			for (int j = 0; j < ((ModPlayer)this).Player.buffType.Length; j++)
			{
				if (((ModPlayer)this).Player.buffType[j] == ModContent.BuffType<OceansBuffer>())
				{
					bufftypeindex2 = j;
				}
			}
			if (((ModPlayer)this).Player.buffTime[bufftypeindex2] > 360 && bufftypeindex2 != -100)
			{
				((ModPlayer)this).Player.buffTime[bufftypeindex2] = 360;
			}
		}
	}

	public override void PostUpdateMiscEffects()
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_087d: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_090a: Unknown result type (might be due to invalid IL or missing references)
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Unknown result type (might be due to invalid IL or missing references)
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_095e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0963: Unknown result type (might be due to invalid IL or missing references)
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_0988: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		if (OnHealEffects == null)
		{
			OnHealEffects = new List<Action<Player, Player>>();
		}
		OnHealEffects.Clear();
		HandleTextChatMessages();
		if (redglassMonocle)
		{
			ThoriumPlayer tp = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
			byte flatDmgLevel = tp.GetEmpTimer<FlatDamage>().level;
			if (flatDmgLevel > 0)
			{
				((ModPlayer)this).Player.GetDamage(DamageClass.Generic).Flat += (int)flatDmgLevel;
			}
		}
		if (tarraBard)
		{
			ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
			thoriumPlayer.setOrnate = true;
			thoriumPlayer.bardBuffDurationX *= 1.5f;
			thoriumPlayer.bardBuffDurationXDisplay *= 1.5f;
		}
		if (godslayerBard && (object)((ModPlayer)this).Player.HeldItem.DamageType == ThoriumDamageBase<BardDamage>.Instance)
		{
			Random rnd = new Random();
			if (rnd.Next(180) == 0)
			{
				godslayerBardcurrentemp = rnd.Next(1, 18);
				godslayerBardcurrentemplevel = rnd.Next(1, 4);
				((BardItem)ModContent.GetInstance<GodSlayerHeadBard>()).NetApplyEmpowerments(((ModPlayer)this).Player, BitsByte.op_Implicit((byte)0));
				godslayerBardcurrentemp = 0;
				godslayerBardcurrentemplevel = 0;
			}
		}
		if (silvaHealer)
		{
			ThoriumPlayer thoriumPlayer2 = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
			thoriumPlayer2.setBlooming = true;
			thoriumPlayer2.setLifeBinder = true;
			int triggerchance = 400;
			if ((double)((ModPlayer)this).Player.statLife >= 0.8 * (double)((ModPlayer)this).Player.statLifeMax2 && (double)((ModPlayer)this).Player.statLife < 0.9 * (double)((ModPlayer)this).Player.statLifeMax2)
			{
				triggerchance = 360;
			}
			else if ((double)((ModPlayer)this).Player.statLife >= 0.5 * (double)((ModPlayer)this).Player.statLifeMax2 && (double)((ModPlayer)this).Player.statLife < 0.8 * (double)((ModPlayer)this).Player.statLifeMax2)
			{
				triggerchance = 240;
			}
			else if ((double)((ModPlayer)this).Player.statLife >= 0.2 * (double)((ModPlayer)this).Player.statLifeMax2 && (double)((ModPlayer)this).Player.statLife < 0.5 * (double)((ModPlayer)this).Player.statLifeMax2)
			{
				triggerchance = 160;
			}
			else if ((double)((ModPlayer)this).Player.statLife < 0.2 * (double)((ModPlayer)this).Player.statLifeMax2)
			{
				triggerchance = 80;
			}
			switch (Main.rand.Next(triggerchance))
			{
			case 1:
				if (thoriumPlayer2.shieldHealth + 7 <= 50)
				{
					thoriumPlayer2.shieldHealth += 7;
					Player player = ((ModPlayer)this).Player;
					player.statLife += 7;
				}
				break;
			case 2:
				((ModPlayer)this).Player.Heal(12);
				break;
			}
		}
		if (bloodflareBard || bloodflareHealer)
		{
			if (bloodflarelastonhittimer > 0)
			{
				bloodflarelastonhittimer--;
			}
			else
			{
				bloodflarepointreductiontimer--;
				if (bloodflarepointreductiontimer <= 0)
				{
					bloodflarepointreductiontimer = 10;
					RemoveBloodFlareBloodlustPoints(1);
				}
			}
		}
		if (bloodflareHealer && bloodflarebloodlust >= 100)
		{
			Player player2 = ((ModPlayer)this).Player;
			player2.moveSpeed += 0.2f;
			ThoriumPlayer thoriumPlayer3 = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
			thoriumPlayer3.healBonus += 3;
			ref StatModifier damage = ref ((ModPlayer)this).Player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
			damage += 0.2f;
			((ModPlayer)this).Player.GetCritChance((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance) += 20f;
		}
		if (bloodflareBard && bloodflarebloodlust >= 100)
		{
			Player player3 = ((ModPlayer)this).Player;
			player3.moveSpeed += 0.25f;
			ThoriumPlayer thoriumPlayer4 = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
			thoriumPlayer4.inspirationRegenBonus += 0.1f;
			ref StatModifier damage2 = ref ((ModPlayer)this).Player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
			damage2 += 0.2f;
			((ModPlayer)this).Player.GetCritChance((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance) += 20f;
			thoriumPlayer4.bardBuffDuration += 180;
		}
		if (intergelacticBard || intergelacticHealer)
		{
			if (asteroidexhaustioncounter > 0)
			{
				asteroidexhaustioncounter--;
				if (intergelacticBard && asteroidexhaustioncounter == 1799)
				{
					((BardItem)ModContent.GetInstance<IntergelacticRobohelm>()).NetApplyEmpowerments(((ModPlayer)this).Player, BitsByte.op_Implicit((byte)0));
				}
			}
			else
			{
				asteroidexhaustioncounter = 0;
			}
		}
		if (batpoop)
		{
			long effectivecoinvalue = 0L;
			for (int i = 50; i < 54; i++)
			{
				if (((ModPlayer)this).Player.inventory[i].type >= 71 && ((ModPlayer)this).Player.inventory[i].type <= 74)
				{
					effectivecoinvalue += (long)(Math.Pow(100.0, ((ModPlayer)this).Player.inventory[i].type - 71) * (double)((ModPlayer)this).Player.inventory[i].stack);
				}
			}
			float damagemodifier = (float)Math.Pow((float)effectivecoinvalue / 20000000f, 0.2) / 10f;
			CalamityPlayer calamityPlayer = CalamityUtils.Calamity(((ModPlayer)this).Player);
			if (calamityPlayer.adrenalineModeActive)
			{
				damagemodifier *= 1.5f;
			}
			ref StatModifier damage3 = ref ((ModPlayer)this).Player.GetDamage(DamageClass.Generic);
			damage3 += damagemodifier;
		}
		if (CalamityUtils.Calamity(((ModPlayer)this).Player).starBeamRye)
		{
			ref StatModifier damage4 = ref ((ModPlayer)this).Player.GetDamage<HealerDamage>();
			damage4 *= 0.9f;
		}
		if (elementalReaperCD > 0)
		{
			elementalReaperCD--;
		}
		OnHealEffects.Add(delegate(Player healer, Player target)
		{
			RagnarokModPlayer modPlayer = healer.GetModPlayer<RagnarokModPlayer>();
			if (modPlayer.leviathanHeart)
			{
				ThoriumPlayer modPlayer2 = healer.GetModPlayer<ThoriumPlayer>();
				if (!modPlayer2.darkAura)
				{
					if (((Entity)target).whoAmI == Main.myPlayer)
					{
						target.AddBuff(ModContent.BuffType<LeviathanHeartBubble>(), 300, true, false);
					}
					else
					{
						ModPacket packet = ((Mod)ModContent.GetInstance<RagnarokMod>()).GetPacket(256);
						((BinaryWriter)(object)packet).Write((byte)0);
						((BinaryWriter)(object)packet).Write((byte)((Entity)target).whoAmI);
						packet.Send(-1, -1);
					}
				}
			}
		});
		ThoriumPlayer thoriumPlayer5 = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
		if (thoriumPlayer5.accShinobiSigil)
		{
			thoriumPlayer5.accShinobiSigil = false;
			accShinobiSigilFix = true;
		}
		if (thoriumPlayer5.blightAcc)
		{
			thoriumPlayer5.blightAcc = false;
			blightAccFix = true;
		}
		if (thoriumPlayer5.throwGuide)
		{
			thoriumPlayer5.throwGuide = false;
			throwGuideFix = true;
		}
		if (thoriumPlayer5.throwGuide2)
		{
			thoriumPlayer5.throwGuide2 = false;
			throwGuide2Fix = true;
		}
		if (thoriumPlayer5.throwGuide3)
		{
			thoriumPlayer5.throwGuide3 = false;
			throwGuide3Fix = true;
		}
		if (((ModPlayer)this).Player.HeldItem.type != riffItemType && riffPlaying && activeRiffType != 0 && ClassBalancerConfig.Instance.RiffsRequireRiffInstrumentToBeHeld)
		{
			ActiveSound sound = default(ActiveSound);
			if (SoundEngine.TryGetActiveSound(riffSlot, ref sound))
			{
				sound.Stop();
			}
			riffPlaying = false;
			activeRiffType = 0;
			riffItemType = -1;
			PlayerHelper.ClearAllEmpowerments(((ModPlayer)this).Player);
			if (Main.netMode == 1)
			{
				ModPacket p = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)p).Write((byte)3);
				((BinaryWriter)(object)p).Write((byte)1);
				((BinaryWriter)(object)p).Write((byte)((Entity)((ModPlayer)this).Player).whoAmI);
				p.Send(-1, -1);
			}
		}
		ref StatModifier damage5 = ref ((ModPlayer)this).Player.GetDamage((DamageClass)(object)ThoriumDamageBase<BardDamage>.Instance);
		damage5 *= ModContent.GetInstance<ClassBalancerConfig>().BardDamageModifier;
		ref StatModifier damage6 = ref ((ModPlayer)this).Player.GetDamage((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance);
		damage6 *= ModContent.GetInstance<ClassBalancerConfig>().HealerDamageModifier;
		ref StatModifier damage7 = ref ((ModPlayer)this).Player.GetDamage(DamageClass.Throwing);
		damage7 *= ModContent.GetInstance<ClassBalancerConfig>().RogueDamageModifier;
		ref StatModifier damage8 = ref ((ModPlayer)this).Player.GetDamage(DamageClass.Magic);
		damage8 *= ModContent.GetInstance<ClassBalancerConfig>().MagicDamageModifier;
		ref StatModifier damage9 = ref ((ModPlayer)this).Player.GetDamage(DamageClass.Summon);
		damage9 *= ModContent.GetInstance<ClassBalancerConfig>().SummonDamageModifier;
		ref StatModifier damage10 = ref ((ModPlayer)this).Player.GetDamage(DamageClass.Ranged);
		damage10 *= ModContent.GetInstance<ClassBalancerConfig>().RangedDamageModifier;
		ref StatModifier damage11 = ref ((ModPlayer)this).Player.GetDamage(DamageClass.Melee);
		damage11 *= ModContent.GetInstance<ClassBalancerConfig>().MeleeDamageModifier;
		thoriumPlayer5.healBonus = (int)Math.Round((float)thoriumPlayer5.healBonus * ModContent.GetInstance<ClassBalancerConfig>().HealingBonusModifier);
	}

	public override void UpdateEquips()
	{
		UpdateThaumonomicon();
	}

	public override void PostUpdateEquips()
	{
		RiffLoader.UpdateRiffs(((ModPlayer)this).Player);
		if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("SandStoneHelmet").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("SandStoneMail").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("SandStoneGreaves").Type)
		{
			AddStealth(60);
		}
		else if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("FlightMask").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("FlightMail").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("FlightBoots").Type)
		{
			AddStealth(70);
		}
		else if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("BronzeHelmet").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("BronzeBreastplate").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("BronzeGreaves").Type)
		{
			AddStealth(85);
		}
		else if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("PlagueDoctorsMask").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("PlagueDoctorsGarb").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("PlagueDoctorsLeggings").Type)
		{
			AddStealth(100);
		}
		else if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("FungusHat").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("FungusGuard").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("FungusLeggings").Type)
		{
			AddStealth(105);
		}
		else if ((((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("HallowedGuise").Type || ((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("AncientHallowedGuise").Type) && (((ModPlayer)this).Player.armor[1].type == 551 || ((ModPlayer)this).Player.armor[1].type == 4900) && (((ModPlayer)this).Player.armor[2].type == 552 || ((ModPlayer)this).Player.armor[2].type == 4901))
		{
			AddStealth(110);
		}
		else if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("LichCowl").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("LichCarapace").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("LichTalon").Type)
		{
			AddStealth(110);
		}
		else if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("ShadeMasterMask").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("ShadeMasterGarb").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("ShadeMasterTreads").Type)
		{
			AddStealth(110);
		}
		else if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("WhiteDwarfMask").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("WhiteDwarfGuard").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("WhiteDwarfGreaves").Type)
		{
			AddStealth(115);
		}
		else if (((ModPlayer)this).Player.armor[0].type == thorium.Find<ModItem>("TideTurnersGaze").Type && ((ModPlayer)this).Player.armor[1].type == thorium.Find<ModItem>("TideTurnerBreastplate").Type && ((ModPlayer)this).Player.armor[2].type == thorium.Find<ModItem>("TideTurnerGreaves").Type)
		{
			AddStealth(120);
		}
	}

	public override void PostUpdate()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		ActiveSound sound = default(ActiveSound);
		if (!riffPlaying)
		{
			activeRiffType = 0;
			activeRiffTargets.Clear();
		}
		else if (SoundEngine.TryGetActiveSound(riffSlot, ref sound))
		{
			sound.Position = ((Entity)((ModPlayer)this).Player).Center;
		}
		else
		{
			riffPlaying = false;
			activeRiffType = 0;
			activeRiffTargets.Clear();
		}
		if (shredderLifestealCooldown > 0)
		{
			shredderLifestealCooldown--;
		}
		if (((ModPlayer)this).Player.ownedProjectileCounts[ModContent.ProjectileType<RelicOfConvergenceCrystalOverride>()] > 0 && ((ModPlayer)this).Player.HeldItem.type == ModContent.ItemType<RelicOfConvergenceOverride>())
		{
			Player player = ((ModPlayer)this).Player;
			player.statDefense *= RelicOfConvergenceOverride.DefenseMultiplier;
		}
		if (bloodflareHealer || bloodflareBard)
		{
			if (bloodflarebloodlust >= 100 && Utils.NextBool(Main.rand, 4))
			{
				Vector2 pos = ((Entity)((ModPlayer)this).Player).Center + new Vector2(Utils.NextFloat(Main.rand, -6f, 6f), (float)(-((Entity)((ModPlayer)this).Player).height) * 0.45f - 25f);
				Dust dust = Dust.NewDustDirect(pos, 4, 4, 5, 0f, 0f, 0, default(Color), 1f);
				dust.velocity.X = Utils.NextFloat(Main.rand, -0.6f, 0.6f);
				dust.velocity.Y = Utils.NextFloat(Main.rand, 1.25f, 2f);
				dust.scale = Utils.NextFloat(Main.rand, 1.3f, 2.1f);
				dust.noGravity = false;
			}
			if (bloodflareonhitcooldown > 0)
			{
				bloodflareonhitcooldown--;
			}
		}
	}

	public void AddStealth(int stealth)
	{
		CalamityPlayer calamityPlayer = CalamityUtils.Calamity(((ModPlayer)this).Player);
		calamityPlayer.rogueStealthMax += (float)stealth / 100f;
		CalamityUtils.Calamity(((ModPlayer)this).Player).wearingRogueArmor = true;
		((ModPlayer)this).Player.setBonus = ((ModPlayer)this).Player.setBonus + "\n+" + stealth + " maximum stealth";
	}

	public void InstrumentRotationModifier(float modifier)
	{
		ThoriumPlayer thoriumPlayer = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
		if (!thoriumPlayer.bardBigInstrumentRotationShift)
		{
			thoriumPlayer.bardBigInstrumentRotation -= (1f - modifier) * thoriumPlayer.bardBigInstrumentRotationSpeed;
		}
		else
		{
			thoriumPlayer.bardBigInstrumentRotation += (1f - modifier) * thoriumPlayer.bardBigInstrumentRotationSpeed;
		}
	}

	public override void OnHitNPCWithProj(Projectile projectile, NPC target, HitInfo hit, int damageDone)
	{
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_0519: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		if (brimstoneFlamesOnHit)
		{
			target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 300, false);
		}
		if (bloodflareHealer && (object)projectile.DamageType == ThoriumDamageBase<HealerDamage>.Instance)
		{
			ApplyBloodFlareOnHit(target, damageDone);
		}
		if (bloodflareBard && (object)projectile.DamageType == ThoriumDamageBase<BardDamage>.Instance)
		{
			ApplyBloodFlareOnHit(target, damageDone);
		}
		if (intergelacticBard)
		{
			ModProjectile modProjectile = projectile.ModProjectile;
			if (((modProjectile != null) ? ((ModType)modProjectile).Mod.Name : null) == "CatalystMod")
			{
				ModProjectile modProjectile2 = projectile.ModProjectile;
				if (((modProjectile2 != null) ? ((ModType)modProjectile2).Name : null) == "AstralRocksProj")
				{
					Random rnd = new Random();
					if (rnd.Next(0, 20) == 0)
					{
						intergelacticBardcurrentemp = rnd.Next(1, 18);
						intergelacticBardcurrentemplevel = rnd.Next(1, 4);
						((BardItem)ModContent.GetInstance<IntergelacticRobohelm>()).NetApplyEmpowerments(((ModPlayer)this).Player, BitsByte.op_Implicit((byte)0));
						intergelacticBardcurrentemp = 0;
						intergelacticBardcurrentemplevel = 0;
					}
				}
			}
		}
		if (intergelacticHealer)
		{
			ModProjectile modProjectile3 = projectile.ModProjectile;
			if (((modProjectile3 != null) ? ((ModType)modProjectile3).Mod.Name : null) == "CatalystMod")
			{
				ModProjectile modProjectile4 = projectile.ModProjectile;
				if (((modProjectile4 != null) ? ((ModType)modProjectile4).Name : null) == "AstralRocksProj")
				{
					Random rnd2 = new Random();
					if (rnd2.Next(0, 20) == 0)
					{
						Projectile astralrock = modProjectile4.Projectile;
						Projectile.NewProjectile(((Entity)astralrock).GetSource_FromThis((string)null), ((Entity)astralrock).Center, Vector2.Zero, ModContent.ProjectileType<HeartWandPro2>(), 0, 0f, astralrock.owner, 0f, 0f, 0f);
					}
				}
			}
		}
		if (projectile.IsThrown())
		{
			if (accShinobiSigilFix)
			{
				ThoriumPlayer thoriumplayer = PlayerHelper.GetThoriumPlayer(((ModPlayer)this).Player);
				if (hit.Crit)
				{
					int shinobi = ModContent.ProjectileType<ShinobiSigilPro>();
					if (projectile.type != shinobi)
					{
						thoriumplayer.accShinobiSigilCrit++;
						if (thoriumplayer.accShinobiSigilCrit >= 2)
						{
							thoriumplayer.accShinobiSigilCrit = 0;
							SoundEngine.PlaySound(ref SoundID.Item103, (Vector2?)((Entity)projectile).Center, (SoundUpdateCallback)null);
							((ModPlayer)this).Player.AddBuff(ModContent.BuffType<ThrowingSpeed>(), 300, true, false);
							int shinobiDamage = (int)((float)projectile.damage * 0.25f);
							if (shinobiDamage > 500)
							{
								shinobiDamage = 500;
							}
							IEntitySource source = ((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null);
							Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, 0f, -1f, shinobi, shinobiDamage, 1f, projectile.owner, 0f, 0f, 0f);
							Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, 0.75f, 1f, shinobi, shinobiDamage, 1f, projectile.owner, 0f, 0f, 0f);
							Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, -1f, -0.75f, shinobi, shinobiDamage, 1f, projectile.owner, 0f, 0f, 0f);
							Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, 1f, -0.75f, shinobi, shinobiDamage, 1f, projectile.owner, 0f, 0f, 0f);
							Projectile.NewProjectile(source, ((Entity)target).Center.X, ((Entity)target).Center.Y, -0.75f, 1f, shinobi, shinobiDamage, 1f, projectile.owner, 0f, 0f, 0f);
						}
					}
				}
				else
				{
					thoriumplayer.accShinobiSigilCrit = 0;
				}
			}
			int guideDamage = 0;
			if (throwGuide3Fix)
			{
				guideDamage = (int)((double)projectile.damage * 0.175);
				if (guideDamage > 200)
				{
					guideDamage = 200;
				}
			}
			else if (throwGuide2Fix)
			{
				guideDamage = (int)((double)projectile.damage * 0.15);
				if (guideDamage > 100)
				{
					guideDamage = 100;
				}
			}
			else if (throwGuideFix)
			{
				guideDamage = (int)((double)projectile.damage * 0.125);
				if (guideDamage > 50)
				{
					guideDamage = 50;
				}
			}
			if (guideDamage > 0)
			{
				IEntitySource source2 = ((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null);
				Projectile.NewProjectile(source2, ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<ThrowingGuideFollowup>(), guideDamage, 0f, projectile.owner, (float)((Entity)target).whoAmI, 0f, 0f);
			}
		}
		if (WhiteDwarf && Main.rand.Next(20) == 0 && projectile.IsThrown())
		{
			int damage = (int)((double)((HitInfo)(ref hit)).SourceDamage * 1.75);
			target.AddBuff(ModContent.BuffType<Daybroken>(), 300, false);
			SoundEngine.PlaySound(ref SoundID.Item92, (Vector2?)((Entity)target).position, (SoundUpdateCallback)null);
			Projectile result = Projectile.NewProjectileDirect(((Entity)projectile).GetSource_OnHit((Entity)(object)target, (string)null), ((Entity)target).Center, Vector2.Zero, ModContent.ProjectileType<WhiteFlare>(), damage, 0f, Main.myPlayer, 0f, 0f, 0f);
		}
		OnHitNPCWithAny(target, hit, damageDone);
	}

	public override void OnHitNPCWithItem(Item item, NPC target, HitInfo hit, int damageDone)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (brimstoneFlamesOnHit)
		{
			target.AddBuff(ModContent.BuffType<BrimstoneFlames>(), 300, false);
		}
		if (bloodflareHealer && (object)item.DamageType == ThoriumDamageBase<HealerDamage>.Instance)
		{
			ApplyBloodFlareOnHit(target, damageDone);
		}
		if (bloodflareBard && (object)item.DamageType == ThoriumDamageBase<BardDamage>.Instance)
		{
			ApplyBloodFlareOnHit(target, damageDone);
		}
		OnHitNPCWithAny(target, hit, damageDone);
	}

	public void ApplyBloodFlareOnHit(NPC target, int damageDone)
	{
		target.AddBuff(ModContent.BuffType<BurningBlood>(), 240, false);
		bloodflarelastonhittimer = 300;
		if (bloodflarebloodlust >= 100 && bloodflareHealer && ((ModPlayer)this).Player.lifeSteal >= 0f)
		{
			((ModPlayer)this).Player.Heal((int)Math.Sqrt(damageDone / 100));
			Player player = ((ModPlayer)this).Player;
			player.lifeSteal -= (float)damageDone;
			if (((ModPlayer)this).Player.lifeSteal <= -70f)
			{
				((ModPlayer)this).Player.lifeSteal = -70f;
			}
		}
		if (bloodflareonhitcooldown <= 0)
		{
			AddBloodFlareBloodlustPoints(2);
			bloodflareonhitcooldown = 20;
		}
	}

	public void RemoveBloodFlareBloodlustPoints(int points)
	{
		if (bloodflarebloodlust - points >= 0)
		{
			bloodflarebloodlust -= points;
		}
		else
		{
			bloodflarebloodlust = 0;
		}
	}

	public void AddBloodFlareBloodlustPoints(int points)
	{
		if (bloodflarebloodlust + points <= 100)
		{
			bloodflarebloodlust += points;
		}
		else
		{
			bloodflarebloodlust = 100;
		}
	}

	private void SetFalse()
	{
		brimstoneFlamesOnHit = false;
		tarraHealer = false;
		tarraBard = false;
		daedalusHealer = false;
		daedalusBard = false;
		godslayerBard = false;
		silvaHealer = false;
		bloodflareHealer = false;
		bloodflareBard = false;
		auricBardSet = false;
		auricHealerSet = false;
		WhiteDwarf = false;
		nightfallen = false;
		batpoop = false;
		accShinobiSigilFix = false;
		blightAccFix = false;
		throwGuideFix = false;
		throwGuide2Fix = false;
		throwGuide3Fix = false;
		intergelacticBard = false;
		intergelacticHealer = false;
		auricBoost = false;
		leviathanHeart = false;
		sirenScale = false;
		sirenVisualHidden = false;
		shredderLifesteal = false;
		redglassMonocle = false;
		HasThaumonomicon = false;
	}

	public override void ResetEffects()
	{
		if (lastHeldItem != null)
		{
			lastHeldItem.radiantLifeCost = origLifeCost;
			lastHeldItem = null;
			origLifeCost = 0;
		}
		if (!bloodflareHealer && !bloodflareBard)
		{
			bloodflarebloodlust = 0;
		}
		SetFalse();
	}

	public override bool PreKill(double damage, int hitDirection, bool pvp, ref bool playSound, ref bool genGore, ref PlayerDeathReason damageSource)
	{
		if (batpoop)
		{
			bool flag = default(bool);
			long totalCoins = Utils.CoinsCount(ref flag, ((ModPlayer)this).Player.inventory, Array.Empty<int>());
			long remainingCoins = ((!CalamityGamemodeCheck.isDeath && !Main.masterMode) ? ((long)((double)totalCoins * 0.75)) : ((long)((double)totalCoins * 0.5)));
			for (int i = 0; i < ((ModPlayer)this).Player.inventory.Length; i++)
			{
				if (((ModPlayer)this).Player.inventory[i].IsACoin)
				{
					((ModPlayer)this).Player.inventory[i].TurnToAir(false);
				}
			}
			int[] coins = Utils.CoinsSplit(remainingCoins);
			for (int j = 0; j < coins.Length; j++)
			{
				if (coins[j] > 0)
				{
					((ModPlayer)this).Player.QuickSpawnItem(((Entity)((ModPlayer)this).Player).GetSource_Misc("CoinRestore"), 71 + j, coins[j]);
				}
			}
		}
		return true;
	}

	public override void UpdateDead()
	{
		SetFalse();
		activeRiffType = 0;
		activeRiffTargets.Clear();
	}

	public override void ModifyWeaponKnockback(Item item, ref StatModifier knockback)
	{
		if (auricBoost)
		{
			knockback.Flat += item.knockBack * 0.5f;
		}
	}

	public void OnHitNPCWithAny(NPC npc, HitInfo hit, int damageDone)
	{
		if (nightfallen)
		{
			npc.AddBuff(ModContent.BuffType<NightfallenDebuff>(), 240, false);
		}
		if (shredderLifesteal && shredderLifestealCooldown <= 0)
		{
			Player player = ((ModPlayer)this).Player;
			player.statLife++;
			((ModPlayer)this).Player.HealEffect(1, true);
			if (((ModPlayer)this).Player.statLife > ((ModPlayer)this).Player.statLifeMax2)
			{
				((ModPlayer)this).Player.statLife = ((ModPlayer)this).Player.statLifeMax2;
			}
			shredderLifestealCooldown = 6;
		}
	}

	public override void ModifyHitNPC(NPC target, ref HitModifiers modifiers)
	{
		if (HasThaumonomicon && ((ModPlayer)this).Player.manaRegenDelay > 0f && ((ModPlayer)this).Player.HeldItem.mana > 0)
		{
			ApplyFluxBonus(((ModPlayer)this).Player, target, ref modifiers);
		}
	}

	public override void Unload()
	{
		OnHealEffects?.Clear();
		OnHealEffects = null;
		((ModType)this).Unload();
	}

	private void HandleTextChatMessages()
	{
		if (((Entity)((ModPlayer)this).Player).whoAmI == Main.myPlayer && !Main.dedServ && startMessageDisplayDelay >= 0)
		{
			if (startMessageDisplayDelay == 0 && ModContent.GetInstance<ClientConfig>().StartText)
			{
				CalamityUtils.BroadcastLocalizedText("Mods.RagnarokMod.FandomWarning", (Color?)null);
				CalamityUtils.BroadcastLocalizedText("Mods.RagnarokMod.WikiMessage", (Color?)null);
				CalamityUtils.BroadcastLocalizedText("Mods.RagnarokMod.DiscordInvite", (Color?)null);
				CalamityUtils.BroadcastLocalizedText("Mods.RagnarokMod.PatreonAd", (Color?)null);
				CalamityUtils.BroadcastLocalizedText("Mods.RagnarokMod.DisableMe", (Color?)null);
			}
			startMessageDisplayDelay--;
		}
	}

	public void UpdateThaumonomicon()
	{
		if (!HasThaumonomicon)
		{
			return;
		}
		bool spendingMana = ((ModPlayer)this).Player.manaRegenDelay > 0f;
		float visFraction = Vis / 50f;
		float fluxFraction = Flux / 100f;
		float total = Vis + Flux;
		if (total > 100f)
		{
			Flux -= total - 100f;
		}
		if (spendingMana)
		{
			float accel = 1f + (1f - visFraction) * (1f - visFraction) * 4f;
			Vis -= 0.06f * accel;
			Vis = MathHelper.Clamp(Vis, 0f, 50f);
			Flux += 0.04f;
			Flux = MathHelper.Clamp(Flux, 0f, 100f);
		}
		else
		{
			Vis += 0.05f;
			Vis = MathHelper.Clamp(Vis, 0f, 50f);
			float dissipate = 0.02f * (1f + visFraction * 3f);
			Flux -= dissipate;
			Flux = MathHelper.Clamp(Flux, 0f, 100f);
		}
		Player player = ((ModPlayer)this).Player;
		player.manaCost *= GetManaCostMultiplier();
		fluxFraction = Flux / 100f;
		if (fluxFraction > 0.5f)
		{
			_dotTimer++;
			if (_dotTimer >= 60)
			{
				_dotTimer = 0;
				((ModPlayer)this).Player.Hurt(PlayerDeathReason.ByCustomReason(NetworkText.FromLiteral(((ModPlayer)this).Player.name.ToString() + " " + Language.GetTextValue("Mods.RagnarokMod.Compat.TurnedToAmmo"))), 20, 0, false, false, -1, true, 0f, 0f, 4.5f);
			}
		}
		else
		{
			_dotTimer = 0;
		}
	}

	private static void ApplyFluxBonus(Player player, NPC target, ref HitModifiers modifiers)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		RagnarokModPlayer vfp = player.GetRagnarokModPlayer();
		if (vfp.HasThaumonomicon)
		{
			ref StatModifier sourceDamage = ref modifiers.SourceDamage;
			sourceDamage *= vfp.GetFluxBonus();
		}
	}

	public float GetFluxBonus()
	{
		if (!HasThaumonomicon)
		{
			return 0f;
		}
		return 1f + Flux / 100f * 0.4f;
	}

	private float GetManaCostMultiplier()
	{
		float visFraction = Vis / 50f;
		if (visFraction < 0.25f)
		{
			float t = 1f - visFraction / 0.25f;
			return 1f + t * 0.5f;
		}
		float t2 = (visFraction - 0.25f) / 0.75f;
		return 1f - t2 * 0.5f;
	}

	public override void SaveData(TagCompound tag)
	{
		tag["Vis"] = Vis;
		tag["Flux"] = Flux;
	}

	public override void LoadData(TagCompound tag)
	{
		Vis = tag.GetFloat("Vis");
		Flux = tag.GetFloat("Flux");
	}

	public void EnsureMiniAnahita()
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModPlayer)this).Player).whoAmI != Main.myPlayer)
		{
			return;
		}
		int type = ModContent.ProjectileType<MiniAnahitaCompanion>();
		for (int i = 0; i < Main.maxProjectiles; i++)
		{
			Projectile p = Main.projectile[i];
			if (((Entity)p).active && p.owner == ((Entity)((ModPlayer)this).Player).whoAmI && p.type == type)
			{
				return;
			}
		}
		Item scale = null;
		Item[] armor = ((ModPlayer)this).Player.armor;
		foreach (Item item in armor)
		{
			if (item.type == ModContent.ItemType<SirenScale>())
			{
				scale = item;
				break;
			}
		}
		if (scale != null)
		{
			int index = Projectile.NewProjectile(((ModPlayer)this).Player.GetSource_Accessory(scale, (string)null), ((Entity)((ModPlayer)this).Player).Center, Vector2.Zero, type, ((ModPlayer)this).Player.HeldItem.damage, 2f, ((Entity)((ModPlayer)this).Player).whoAmI, 0f, 0f, 0f);
		}
	}
}
