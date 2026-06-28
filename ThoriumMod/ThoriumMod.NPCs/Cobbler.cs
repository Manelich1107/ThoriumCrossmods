using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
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
using ThoriumMod.Buffs;
using ThoriumMod.Items.BasicAccessories;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.ThrownItems;
using ThoriumMod.Projectiles.Thrower;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class Cobbler : ModNPC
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
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 700;
		Sets.AttackType[((ModNPC)this).NPC.type] = 0;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 90;
		Sets.AttackAverageChance[((ModNPC)this).NPC.type] = 10;
		Sets.HatOffsetY[((ModNPC)this).NPC.type] = 4;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		NPCHappiness val = ((ModNPC)this).NPC.Happiness;
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<ForestBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<OceanBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(633, (AffectionLevel)100);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(588, (AffectionLevel)100);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<Spiritualist>(), (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<Druid>(), (AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(20, (AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(369, (AffectionLevel)(-50));
		((NPCHappiness)(ref val)).SetNPCAffection(18, (AffectionLevel)(-100));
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
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Surface });
	}

	public override void HitEffect(HitInfo hit)
	{
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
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
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CobblerGore1").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CobblerGore2").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CobblerGore3").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CobblerGore4").Type, 1f);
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
		for (int k = 0; k < 255; k++)
		{
			Player player = Main.player[k];
			if (((Entity)player).active && player.GetModPlayer<CobblerShoePlayer>().HasShoe)
			{
				return true;
			}
		}
		return false;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		Player player = Main.LocalPlayer;
		int PartyGirl = NPC.FindFirstNPC(208);
		if (PartyGirl >= 0 && Utils.NextBool(Main.rand, 5))
		{
			return "Can you believe that " + Main.npc[PartyGirl].GivenName + " wanted to throw me a birthday party? I haven't had one in so long!";
		}
		int Wizard = NPC.FindFirstNPC(108);
		if (Wizard >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return "Oh my... I think " + Main.npc[Wizard].GivenName + " might be even older than I am!";
		}
		int Guide = NPC.FindFirstNPC(22);
		if (Guide >= 0 && Utils.NextBool(Main.rand, 7))
		{
			return "Ah, so " + Main.npc[Guide].GivenName + " has been giving you advice this whole time? It's always nice to see a young man appreciate his studies.";
		}
		return Main.rand.Next(5) switch
		{
			0 => "In my younger years, I myself was a hero. But after a bad fall, I've since retired. Perhaps if I had better boots back then I would still be a hero today...", 
			1 => "Worry not young " + (Main.LocalPlayer.Male ? "man." : "lady.") + " While the journey may be tough, I have full confidence in your ability!", 
			2 => "Having proper footwear is no joke, " + player.name + ". Always make sure your shoes are polished and ready for adventure!", 
			3 => "You can learn a lot by walking a mile in someone else's boots. If only some of these townsfolk would walk a mile in yours, then they could understand...", 
			_ => "How are you doing, " + player.name + "? Are you staying safe out there in the wilds?", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = Language.GetTextValue("LegacyInterface.28");
		button2 = ((object)Button2Text).ToString();
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (firstButton)
		{
			shopName = "Shop";
		}
		if (!firstButton)
		{
			Main.npcChatText = "There we go, " + player.name + ", good as new. It won't last long, but maybe you'll notice some more spring in your step. Make sure to stay safe out there, hero!";
			SoundEngine.PlaySound(ref SoundID.Item37, (Vector2?)((Entity)((ModNPC)this).NPC).Center, (SoundUpdateCallback)null);
			player.AddBuff(ModContent.BuffType<CobblerBuff>(), 10800, true, false);
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected O, but got Unknown
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Expected O, but got Unknown
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(ModContent.ItemType<TravelersBoots>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<SteelToedBoots>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<HoverBoots>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<HealthyBoots>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<WizardShoes>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<MarchingBoots>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<TurboBoots>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<DriftBoots>(), Array.Empty<Condition>());
		npcShop.Add(new Item(863, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 10, 0, 0)
		}, (Condition[])(object)new Condition[1] { ThoriumConditions.DownedQueenJellyfish });
		npcShop.Add(ModContent.ItemType<CrashBoots>(), (Condition[])(object)new Condition[1] { Condition.DownedEowOrBoc });
		npcShop.Add(ModContent.ItemType<BeeBooties>(), (Condition[])(object)new Condition[1] { Condition.DownedQueenBee });
		npcShop.Add(3200, (Condition[])(object)new Condition[2]
		{
			Condition.DownedSkeletron,
			Condition.InBeach
		});
		npcShop.Add(1579, (Condition[])(object)new Condition[2]
		{
			Condition.DownedSkeletron,
			Condition.InSnow
		});
		npcShop.Add(4055, (Condition[])(object)new Condition[2]
		{
			Condition.DownedSkeletron,
			Condition.InDesert
		});
		Condition[] obj = new Condition[2]
		{
			Condition.DownedSkeletron,
			default(Condition)
		};
		int num = 3;
		List<Func<bool>> list = new List<Func<bool>>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<Func<bool>> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = () => !Main.LocalPlayer.ZoneBeach;
		num2++;
		span[num2] = () => !Main.LocalPlayer.ZoneSnow;
		num2++;
		span[num2] = () => !Main.LocalPlayer.ZoneDesert;
		num2++;
		List<string> textBiomesIn = new List<string>();
		num2 = 3;
		List<string> list2 = new List<string>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<string> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = "Ocean";
		num++;
		span2[num] = "Snow";
		num++;
		span2[num] = "Desert";
		num++;
		obj[1] = ThoriumConditions.BiomeCondition(list, textBiomesIn, list2);
		npcShop.Add(54, (Condition[])(object)obj);
		npcShop.Add(ModContent.ItemType<SlagStompers>(), (Condition[])(object)new Condition[1] { Condition.DownedSkeletron });
		npcShop.Add(ModContent.ItemType<SpartanSandles>(), (Condition[])(object)new Condition[1] { ThoriumConditions.DownedBuriedChampion });
		npcShop.Add(ModContent.ItemType<JetBoots>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorAccessories.toggleJetBoots),
			ThoriumConditions.DownedStarScouter
		});
		npcShop.Add(950, (Condition[])(object)new Condition[1] { Condition.DownedDeerclops });
		npcShop.Add(new Item(908, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 25, 0, 0)
		}, (Condition[])(object)new Condition[1] { ThoriumConditions.DownedFallenBeholder });
		npcShop.Add(new Item(3017, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 15, 0, 0)
		}, (Condition[])(object)new Condition[1] { ThoriumConditions.DownedCorpseBloom });
		npcShop.Add(new Item(285, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 1, 25, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedEowOrBoc });
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		if (!Main.hardMode)
		{
			damage = 10;
			knockback = 2f;
		}
		else
		{
			damage = 40;
			knockback = 3f;
		}
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		if (!Main.hardMode)
		{
			cooldown = 30;
			randExtraCooldown = 10;
		}
		else
		{
			cooldown = 15;
			randExtraCooldown = 5;
		}
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		projType = ModContent.ProjectileType<LastingPliersPro>();
		attackDelay = 9;
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		if (!Main.hardMode)
		{
			multiplier = 5f;
		}
		else
		{
			multiplier = 7.5f;
		}
		randomOffset = 0.05f;
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<LastingPliers>(), 8, 1, 1));
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}
}
