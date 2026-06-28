using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Events;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Items.Vanity;
using ThoriumMod.Projectiles;

namespace ThoriumMod.NPCs;

[LegacyName(new string[] { "DesertTraveler" })]
[AutoloadHead]
public class DesertAcolyte : ModNPC
{
	public static LocalizedText Button2Text { get; private set; }

	public override ITownNPCProfile TownNPCProfile()
	{
		return (ITownNPCProfile)(object)new BaseTownNPCProfile(((ModNPC)this).Texture);
	}

	public override void SetStaticDefaults()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 500;
		Sets.AttackType[((ModNPC)this).NPC.type] = 0;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 90;
		Sets.AttackAverageChance[((ModNPC)this).NPC.type] = 30;
		Sets.HatOffsetY[((ModNPC)this).NPC.type] = 4;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		NPCHappiness val = ((ModNPC)this).NPC.Happiness;
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<DesertBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<JungleBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(18, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<Spiritualist>(), (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(229, (AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(107, (AffectionLevel)(-100));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(228, (AffectionLevel)(-100));
		((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<WeaponMaster>(), (AffectionLevel)(-100));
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
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Desert });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 8; k++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DesertAcolyteGore1").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DesertAcolyteGore2").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DesertAcolyteGore3").Type, 1f);
			}
		}
		else
		{
			for (int j = 0; (double)j < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; j++)
			{
				Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 5, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
			}
		}
	}

	public override bool CanTownNPCSpawn(int numTownNPCs)
	{
		return ThoriumWorld.downedTheGrandThunderBird;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		int DyeTrader = NPC.FindFirstNPC(207);
		int ArmsDealer = NPC.FindFirstNPC(19);
		if (DyeTrader >= 0 && Utils.NextBool(Main.rand, 5))
		{
			return Main.npc[DyeTrader].GivenName + " was interested in dyeing my attire, but his choice of plant dye was 'strange' to say the least.";
		}
		if (ArmsDealer >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return "Look at " + Main.npc[ArmsDealer].GivenName + " over there! He's got an entire arsenal of guns, is that really safe?";
		}
		return Main.rand.Next(5) switch
		{
			0 => "We certainly have some strange people around this town, don't we...?", 
			1 => "You didn't see any giant bird shadows while you were out in the desert, did you?", 
			2 => "I had originally stopped just to refill my canteen, but you seem like someone who can deal with a real threat!", 
			3 => "Have you ever heard tale of the Thunder Birds? Legend says they had long protected our world from cataclysmic threats, before a disagreement between them and three individuals led to their disappearance...", 
			4 => "If you're interested in the secrets of my people, be sure to purchase a 'Blank Technique Scroll'. They offer great power to those that utilize them well...", 
			_ => "I have seen so much evil in my travels... I only hope someone can put a stop to them!", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = Language.GetTextValue("LegacyInterface.28");
		button2 = Button2Text.Format(new object[1] { Utils.ToInt(Main.LocalPlayer.discountAvailable) });
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (firstButton)
		{
			shopName = "Shop";
			return;
		}
		SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)null, (SoundUpdateCallback)null);
		if (player.BuyItem((long)(player.discountAvailable ? Item.buyPrice(0, 0, 80, 0) : Item.buyPrice(0, 1, 0, 0)), -1))
		{
			SoundEngine.PlaySound(ref SoundID.Item43, (Vector2?)null, (SoundUpdateCallback)null);
			Main.npcChatText = "Although I'm only an acolyte, one of the first things we learn is how to create a sandstorm. Beware the creatures that lurk within however...";
			if (Main.netMode == 1)
			{
				ThoriumNetHandler.StartSandStormSend();
			}
			else
			{
				Main.windSpeedCurrent = (Main.windSpeedTarget = (float)Utils.ToDirectionInt(Main.windSpeedCurrent > 0f) * 0.8f);
				Sandstorm.StartSandstorm();
			}
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDustDirect(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 32, (float)Main.rand.Next(-8, 9), (float)Main.rand.Next(-8, 9), 0, default(Color), 2f).noGravity = true;
			}
		}
		else
		{
			Main.npcChatText = "Creating a sandstorm is a very taxing job. I would prefer to have some compensation in the form of money, please.";
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(ModContent.ItemType<Kunai>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<EighthPlagueStaff>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<Scorpain>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<CactusFruit>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<PotentExtract>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<ThiefsWallet>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<PaddedGrip>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<TechniqueBlankScroll>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<ThrowingGuide>(), (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(ModContent.ItemType<NightShadeFlower>(), (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(ModContent.ItemType<Canteen>(), (Condition[])(object)new Condition[1] { Condition.DownedSkeletron });
		npcShop.Add(ModContent.ItemType<NinjaRack>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<SandweaversTiara>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorAccessories.toggleSandweaversTiara),
			ThoriumConditions.DownedFallenBeholder
		});
		npcShop.Add(ModContent.ItemType<DesertAcolyteHeadcloth>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<DesertAcolyteTunic>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<DesertAcolyteBoots>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<DesertAcolyteCloak>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<AncientSandstoneHelmet>(), (Condition[])(object)new Condition[1] { Condition.InDesert });
		npcShop.Add(ModContent.ItemType<AncientSandstoneMail>(), (Condition[])(object)new Condition[1] { Condition.InDesert });
		npcShop.Add(ModContent.ItemType<AncientSandstoneGreaves>(), (Condition[])(object)new Condition[1] { Condition.InDesert });
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		if (!Main.hardMode)
		{
			damage = 12;
			knockback = 8f;
		}
		else
		{
			damage = 40;
			knockback = 10f;
		}
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		if (!Main.hardMode)
		{
			cooldown = 30;
			randExtraCooldown = 30;
		}
		else
		{
			cooldown = 20;
			randExtraCooldown = 20;
		}
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		projType = ModContent.ProjectileType<DesertAcolyteAttack>();
		attackDelay = 10;
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		randomOffset = 0f;
		if (!Main.hardMode)
		{
			multiplier = 5f;
		}
		else
		{
			multiplier = 7.5f;
		}
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}
}
