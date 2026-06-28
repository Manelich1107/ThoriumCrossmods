using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.Depths;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class Druid : ModNPC
{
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
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 23;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 700;
		Sets.AttackType[((ModNPC)this).NPC.type] = 0;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 20;
		Sets.AttackAverageChance[((ModNPC)this).NPC.type] = 30;
		Sets.HatOffsetY[((ModNPC)this).NPC.type] = 2;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		NPCHappiness val = ((ModNPC)this).NPC.Happiness;
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<JungleBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<SnowBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(20, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(38, (AffectionLevel)(-50));
		((NPCHappiness)(ref val)).SetNPCAffection(178, (AffectionLevel)(-100));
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
		((ModNPC)this).AnimationType = 20;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Jungle });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode == 2)
		{
			return;
		}
		if (((ModNPC)this).NPC.life <= 0)
		{
			for (int k = 0; k < 5; k++)
			{
				int dust1 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 44, 2.5f * (float)hit.HitDirection, -2.5f, 0, default(Color), 0.8f);
				Main.dust[dust1].noGravity = true;
			}
			IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
			Vector2 pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DruidGore1").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DruidGore2").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DruidGore3").Type, 1f);
			}
			for (int j = 0; j < 2; j++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("DruidGore4").Type, 1f);
			}
		}
		else
		{
			for (int l = 0; (double)l < (double)((HitInfo)(ref hit)).Damage / (double)((ModNPC)this).NPC.lifeMax * 50.0; l++)
			{
				int dust2 = Dust.NewDust(((Entity)((ModNPC)this).NPC).position, ((Entity)((ModNPC)this).NPC).width, ((Entity)((ModNPC)this).NPC).height, 44, (float)hit.HitDirection, -1f, 0, default(Color), 0.6f);
				Main.dust[dust2].noGravity = true;
			}
		}
	}

	public override bool CanTownNPCSpawn(int numTownNPCs)
	{
		return ThoriumWorld.downedBloom;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		Player player = Main.LocalPlayer;
		int WitchDoctor = NPC.FindFirstNPC(228);
		int Cook = NPC.FindFirstNPC(ModContent.NPCType<Cook>());
		if (WitchDoctor >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return "Our friend there, " + Main.npc[WitchDoctor].GivenName + ", is rather strange isn't he? He speaks in riddles...";
		}
		if (Cook >= 0 && Utils.NextBool(Main.rand, 7))
		{
			return "I wonder if I can convince " + Main.npc[Cook].GivenName + " to whip me up a salad.";
		}
		if (Main.bloodMoon && Utils.NextBool(Main.rand, 5))
		{
			return "Why don't you go fetch those seeds yourself you lazy, good for nothing-";
		}
		if (Main.bloodMoon && Utils.NextBool(Main.rand, 5))
		{
			return "I bet you don't even feel guilty about destroying the natural world to better suit your needs...";
		}
		return Main.rand.Next(6) switch
		{
			0 => "Gathering seeds is a bigger hassle than you would think. Nearly drowning, almost melting, freezing to- You get the idea.", 
			1 => "I often take visits to the jungle. I can understand the aversion to the place, but the creatures within don't seem to hassle me...", 
			2 => "My mother was a well known herbalist back in the day. She doesn't talk about my father, though. I wonder why?", 
			3 => "How does today find you, " + player.name + "? Make sure to stop and smell the roses!", 
			4 => "Even a small seed can grow into a mighty oak! Keep that in mind, " + player.name + "...", 
			5 => "Defeating powerful monsters will make it safer for me to venture into different biomes in search of seeds. Check back with me regularly, " + player.name + "!", 
			_ => "The natural world is quite a wonder. Every little place has its own charm. Some more than others!", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = Language.GetTextValue("LegacyInterface.28");
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		if (firstButton)
		{
			shopName = "Shop";
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(new Item(5438, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 3, 50)
		}, Array.Empty<Condition>());
		npcShop.Add(new Item(307, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 10, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedKingSlime });
		npcShop.Add(new Item(309, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 10, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(new Item(2357, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 10, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedSkeletron });
		npcShop.Add(new Item(311, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 10, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedSkeletron });
		npcShop.Add(new Item(310, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 10, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedEowOrBoc });
		npcShop.Add(new Item(308, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 10, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedQueenBee });
		npcShop.Add(new Item(ModContent.ItemType<MarineKelpSeeds>(), 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 10, 0)
		}, (Condition[])(object)new Condition[1] { ThoriumConditions.DownedQueenJellyfish });
		npcShop.Add(new Item(312, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 10, 0)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<MarshyAstroturf>(), (Condition[])(object)new Condition[1] { Condition.DownedGoblinArmy });
		npcShop.Add(ModContent.ItemType<CherryAstroturf>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<SpookyAstroturf>(), (Condition[])(object)new Condition[1] { Condition.DownedPlantera });
		npcShop.Add(ModContent.ItemType<SnowyAstroturf>(), (Condition[])(object)new Condition[1] { Condition.DownedEverscream });
		npcShop.Add(ModContent.ItemType<GrimAstroturf>(), (Condition[])(object)new Condition[1] { Condition.InGraveyard });
		npcShop.Add(ModContent.ItemType<LifeDisperser>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<HexWand>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<StaffofOvergrowth>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<StaffofMycelium>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<BudBomb>(), (Condition[])(object)new Condition[1] { Condition.DownedPlantera });
		npcShop.Add(ModContent.ItemType<DruidCloak>(), Array.Empty<Condition>());
		Condition conditionCasualWolfClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleCasualWolfClothes);
		npcShop.Add(ModContent.ItemType<CasualWolfMask>(), (Condition[])(object)new Condition[3]
		{
			conditionCasualWolfClothes,
			Condition.BirthdayParty,
			Condition.TimeDay
		});
		npcShop.Add(ModContent.ItemType<CasualWolfShirt>(), (Condition[])(object)new Condition[3]
		{
			conditionCasualWolfClothes,
			Condition.BirthdayParty,
			Condition.TimeDay
		});
		npcShop.Add(ModContent.ItemType<CasualWolfPants>(), (Condition[])(object)new Condition[3]
		{
			conditionCasualWolfClothes,
			Condition.BirthdayParty,
			Condition.TimeDay
		});
		Condition conditionRedWolfClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleRedWolfClothes);
		npcShop.Add(ModContent.ItemType<RedWolfMask>(), (Condition[])(object)new Condition[3]
		{
			conditionRedWolfClothes,
			Condition.BirthdayParty,
			Condition.TimeNight
		});
		npcShop.Add(ModContent.ItemType<RedWolfSuit>(), (Condition[])(object)new Condition[3]
		{
			conditionRedWolfClothes,
			Condition.BirthdayParty,
			Condition.TimeNight
		});
		npcShop.Add(ModContent.ItemType<RedWolfLeggings>(), (Condition[])(object)new Condition[3]
		{
			conditionRedWolfClothes,
			Condition.BirthdayParty,
			Condition.TimeNight
		});
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		if (!Main.hardMode)
		{
			damage = 15;
			knockback = 3f;
		}
		else
		{
			damage = 35;
			knockback = 4f;
		}
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		if (!Main.hardMode)
		{
			cooldown = 20;
			randExtraCooldown = 10;
		}
		else
		{
			cooldown = 20;
			randExtraCooldown = 0;
		}
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		if (!Main.hardMode)
		{
			projType = 206;
		}
		else
		{
			projType = ModContent.ProjectileType<DruidSlice>();
		}
		attackDelay = 4;
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		if (!Main.hardMode)
		{
			multiplier = 10f;
			randomOffset = 0f;
		}
		else
		{
			multiplier = 15f;
			randomOffset = 0f;
		}
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return !toKingStatue;
	}
}
