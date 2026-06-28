using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Summon;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Utilities;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class WeaponMaster : ModNPC
{
	public static LocalizedText Button2Text { get; private set; }

	public override ITownNPCProfile TownNPCProfile()
	{
		return (ITownNPCProfile)(object)new BaseTownNPCProfile(((ModNPC)this).Texture, (NPC npc) => (Asset<Texture2D>)null);
	}

	public override void SetStaticDefaults()
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 700;
		Sets.AttackType[((ModNPC)this).NPC.type] = 0;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 90;
		Sets.AttackAverageChance[((ModNPC)this).NPC.type] = 30;
		Sets.HatOffsetY[((ModNPC)this).NPC.type] = -2;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		NPCHappiness val = ((ModNPC)this).NPC.Happiness;
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<UndergroundBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<HallowBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(441, (AffectionLevel)100);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(107, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(228, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<ConfusedZombie>(), (AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(22, (AffectionLevel)(-50));
		((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<Spiritualist>(), (AffectionLevel)(-100));
		Button2Text = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Button2", (Func<string>)null);
	}

	public override void SetDefaults()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		((ModNPC)this).NPC.townNPC = true;
		((ModNPC)this).NPC.friendly = true;
		((Entity)((ModNPC)this).NPC).width = 18;
		((Entity)((ModNPC)this).NPC).height = 40;
		((ModNPC)this).NPC.aiStyle = 7;
		((ModNPC)this).NPC.damage = 10;
		((ModNPC)this).NPC.defense = 15;
		((ModNPC)this).NPC.lifeMax = 250;
		((ModNPC)this).NPC.HitSound = SoundID.NPCHit1;
		((ModNPC)this).NPC.DeathSound = SoundID.NPCDeath1;
		((ModNPC)this).NPC.knockBackResist = 0.5f;
		((ModNPC)this).AnimationType = 22;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.TheUnderworld });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 5; k++)
			{
				int dust1 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 62, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
				Main.dust[dust1].noGravity = true;
			}
			IEntitySource source_Death = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("WeaponMasterGore2").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("WeaponMasterGore3").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source_Death, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("WeaponMasterGore4").Type, 1f);
		}
		else
		{
			for (int i = 0; (double)i < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; i++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
				Main.dust[dust2].noGravity = true;
			}
		}
	}

	public override bool CanTownNPCSpawn(int numTownNPCs)
	{
		return ThoriumWorld.downedFallenBeholder;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		Player player = Main.LocalPlayer;
		ThoriumPlayer modPlayer = player.GetThoriumPlayer();
		if (ThoriumMiscSystem.DemonPresent)
		{
			return ((ModNPC)this).NPC.GivenName + " blankly stares through you, as though he's not entirely there...";
		}
		int Guide = NPC.FindFirstNPC(22);
		if (Guide >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return Main.npc[Guide].GivenName + " keeps giving me dirty looks... It's not like I carry a doll myself.";
		}
		if (Utils.NextBool(Main.rand, 8))
		{
			if (modPlayer.radiantLifeCost == 2)
			{
				return "*So... you've gained the ability to speak in tongues, " + player.name + "? Very fascinating...*";
			}
			return "Ie... oep'wl vmnjld hrl mfnbnho he iwlmc nj hejvpli, " + player.name + "? Wlgo zmisnjmhnjv...";
		}
		return Main.rand.Next(5) switch
		{
			0 => "Long ago, when this world was first taking form, my race reigned supreme. That time has passed it seems...", 
			1 => "I'm not one for idle chatter. If you have need of me, make it quick.", 
			2 => "My race's obsession with voodoo dolls has only become rampant just recently. It's truly a fad gone wrong...", 
			3 => "Should you have the coin, I would be willing to accompany you in your endeavors...", 
			_ => "A warrior without his weapon stands no chance against the ever-powering threats he must face...", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		Player player = Main.LocalPlayer;
		button = Language.GetTextValue("LegacyInterface.28");
		if (!ThoriumMiscSystem.DemonPresent)
		{
			button2 = Button2Text.Format(new object[1] { Utils.ToInt(player.discountAvailable) });
		}
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		player.GetThoriumPlayer();
		if (firstButton)
		{
			shopName = "Shop";
		}
		if (firstButton)
		{
			return;
		}
		if (!ThoriumMiscSystem.DemonPresent)
		{
			if (player.BuyItem((long)(player.discountAvailable ? Item.buyPrice(0, 8, 0, 0) : Item.buyPrice(0, 10, 0, 0)), -1))
			{
				SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)null, (SoundUpdateCallback)null);
				SoundEngine.PlaySound(ref SoundID.Roar, (Vector2?)null, (SoundUpdateCallback)null);
				player.AddBuff(ModContent.BuffType<BloodPact>(), 3600, true, false);
				ThoriumMiscSystem.DemonPresent = true;
				Main.npcChatText = ((ModNPC)this).NPC.GivenName + " blankly stares through you, as though he's not entirely there...";
			}
			else
			{
				Main.npcChatText = "I see you're lacking in coin. Remedy that and I may just help you out...";
			}
		}
		else
		{
			Main.npcChatText = ((ModNPC)this).NPC.GivenName + " blankly stares through you, as though he's not entirely there...";
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(ModContent.ItemType<Scalper>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<Executioner>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<Rapier>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<ArmorBane>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<BulletStorm>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<KineticKnife>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<WyvernSlayer>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleWyvernSlayer),
			Condition.DownedGolem
		});
		npcShop.Add(ModContent.ItemType<Thunderstruck>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorWeapons.toggleThunderstruck),
			Condition.Thunderstorm
		});
		npcShop.Add(ModContent.ItemType<RapierBadge>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<BlastShield>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorAccessories.toggleBlastShield),
			Condition.DownedGolem
		});
		npcShop.Add(ModContent.ItemType<GutWrenchersGauntlet>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorAccessories.toggleGutWrenchersGauntlet),
			Condition.DownedGolem
		});
		npcShop.Add(ModContent.ItemType<ExileGarb>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<BlueKnightHelmet>(), (Condition[])(object)new Condition[1] { Condition.MoonPhaseFull });
		npcShop.Add(ModContent.ItemType<BlueKnightArmor>(), (Condition[])(object)new Condition[1] { Condition.MoonPhaseFull });
		npcShop.Add(ModContent.ItemType<BlueKnightGreaves>(), (Condition[])(object)new Condition[1] { Condition.MoonPhaseFull });
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		if (!NPC.downedPlantBoss)
		{
			damage = 40;
			knockback = 4f;
		}
		else
		{
			damage = 60;
			knockback = 5f;
		}
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		cooldown = 20;
		randExtraCooldown = 10;
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		if (!NPC.downedPlantBoss)
		{
			projType = 45;
		}
		else
		{
			projType = 114;
		}
		attackDelay = 1;
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		if (!NPC.downedPlantBoss)
		{
			multiplier = 6f;
		}
		else
		{
			multiplier = 10f;
		}
		randomOffset = 0f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<ExileHelmet>(), 8, 1, 1));
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}

	public override void PostAI()
	{
		if (Main.netMode != 2)
		{
			Player player = Main.LocalPlayer;
			if (player.talkNPC == ((Entity)((ModNPC)this).NPC).whoAmI && ThoriumMiscSystem.DemonPresent)
			{
				player.currentShoppingSettings.HappinessReport = "";
			}
		}
	}
}
