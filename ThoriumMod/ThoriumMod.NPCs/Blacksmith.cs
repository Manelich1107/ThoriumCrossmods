using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Steel;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class Blacksmith : ModNPC
{
	public override ITownNPCProfile TownNPCProfile()
	{
		return (ITownNPCProfile)(object)new BaseTownNPCProfile(((ModNPC)this).Texture, (NPC npc) => (Asset<Texture2D>)null);
	}

	public override void SetStaticDefaults()
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 120;
		Sets.AttackType[((ModNPC)this).NPC.type] = 3;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 20;
		Sets.AttackAverageChance[((ModNPC)this).NPC.type] = 10;
		Sets.HatOffsetY[((ModNPC)this).NPC.type] = 2;
		Dictionary<int, NPCBestiaryDrawModifiers> nPCBestiaryDrawOffset = Sets.NPCBestiaryDrawOffset;
		int type = ((ModNPC)this).NPC.type;
		NPCBestiaryDrawModifiers value = default(NPCBestiaryDrawModifiers);
		((NPCBestiaryDrawModifiers)(ref value))._002Ector();
		value.Velocity = 1f;
		value.Direction = -1;
		nPCBestiaryDrawOffset[type] = value;
		NPCHappiness val = ((ModNPC)this).NPC.Happiness;
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<UndergroundBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(38, (AffectionLevel)100);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<WeaponMaster>(), (AffectionLevel)50);
		((NPCHappiness)(ref val)).SetNPCAffection(ModContent.NPCType<Tracker>(), (AffectionLevel)(-50));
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
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.Underground });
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
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BlacksmithGore1").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BlacksmithGore2").Type, 1f);
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BlacksmithGore3").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("BlacksmithGore4").Type, 1f);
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
		return NPC.downedBoss1;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		int Demolitionist = NPC.FindFirstNPC(38);
		int PartyGirl = NPC.FindFirstNPC(208);
		int Merchant = NPC.FindFirstNPC(17);
		int Tracker = NPC.FindFirstNPC(ModContent.NPCType<Tracker>());
		if (Demolitionist >= 0 && Utils.NextBool(Main.rand, 5))
		{
			return "Me and " + Main.npc[Demolitionist].GivenName + " have a little routine going: he delivers me metal to smith, and I give him a heart attack by smoking near his explosives on purpose.";
		}
		if (PartyGirl >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return "I just witnessed " + Main.npc[PartyGirl].GivenName + " make a knife out of chocolate that's better than half of my own blades...";
		}
		if (Merchant >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return "What does that conman " + Main.npc[Merchant].GivenName + " think he's doing trying to offer his cheap trash he calls 'weapons'? If you want the real deal, you've come to the right place!";
		}
		if (Tracker >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return "That brute " + Main.npc[Tracker].GivenName + " is more Barbarian than Tracker! Do you have any idea how many times the oaf asked me to fix that battleaxe of his?!";
		}
		if (Main.bloodMoon && Utils.NextBool(Main.rand, 5))
		{
			return "Don't forget to wipe your blade if you're planning on going out there! I don't care how magical it is, those freaks' blood will rust any metal!";
		}
		return Main.rand.Next(5) switch
		{
			0 => "You know all those special weapons you find scattered about the land? I've always wondered just how they were forged in the first place. I'm an old man now, but I've still got a long journey to mastery ahead of me...", 
			1 => "Every blade's got its place in the world: a signature weapon for a hero, a beloved knife for a chef, or maybe just some gaudy piece of junk hanging from a wall.", 
			2 => "Hey brat, corral some people into helping me out at the forge. Blacksmithing ain't a single-man task, and you'll just end up with second-rate junk if you try going solo!", 
			3 => "'course I followed you here, brat. I crash-coursed you on how to forge and smith weapons for yourself before you arrived here, I'll be damned if I don't get to sit back and watch the ensuing fireworks.", 
			_ => "Welcome! I'm busy workin' on a commission weapon, if you touch anything, consider it sold!", 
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
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected O, but got Unknown
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected O, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected O, but got Unknown
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected O, but got Unknown
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Expected O, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Expected O, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected O, but got Unknown
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Expected O, but got Unknown
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Expected O, but got Unknown
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Expected O, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_0455: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(ModContent.ItemType<ArcaneArmorFabricator>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<WorldEngine>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<SteelHelmet>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelChestplate>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelGreaves>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelPickaxe>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelAxe>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelHammer>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelBlade>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelThrowingAxe>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelBow>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<SteelArrow>(), (Condition[])(object)new Condition[1] { Condition.PreHardmode });
		npcShop.Add(ModContent.ItemType<DurasteelHelmet>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelChestplate>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelGreaves>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelDrill>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelChainsaw>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelJackhammer>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelBlade>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelThrowingSpear>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelRepeater>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(ModContent.ItemType<DurasteelArrow>(), (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(12, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 1, 25)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(699, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 1, 87)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(11, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 2, 50)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(700, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 3, 0)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(14, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 3, 0)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(701, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 5, 62)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(13, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 7, 50)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(702, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 11, 25)
		}, (Condition[])(object)new Condition[1] { Condition.Hardmode });
		npcShop.Add(new Item(56, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 25, 0)
		}, (Condition[])(object)new Condition[1] { Condition.DownedMechBossAny });
		npcShop.Add(new Item(880, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 32, 50)
		}, (Condition[])(object)new Condition[1] { Condition.DownedMechBossAny });
		npcShop.Add(new Item(174, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 6, 25)
		}, (Condition[])(object)new Condition[1] { Condition.DownedMechBossAny });
		npcShop.Add(ModContent.ItemType<BlacksmithsBarrier>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<WarForger>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<SuperAnvil>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleSuperAnvil),
			Condition.DownedQueenBee
		});
		npcShop.Add(ModContent.ItemType<BlacksmithApron>(), Array.Empty<Condition>());
		Condition conditionGuardiansClothes = ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorVanities.toggleGuardiansClothes);
		npcShop.Add(ModContent.ItemType<GuardiansWig>(), (Condition[])(object)new Condition[2]
		{
			conditionGuardiansClothes,
			Condition.BloodMoon
		});
		npcShop.Add(ModContent.ItemType<GuardiansCloak>(), (Condition[])(object)new Condition[2]
		{
			conditionGuardiansClothes,
			Condition.BloodMoon
		});
		npcShop.Add(ModContent.ItemType<GuardiansBoots>(), (Condition[])(object)new Condition[2]
		{
			conditionGuardiansClothes,
			Condition.BloodMoon
		});
		((AbstractNPCShop)npcShop).Register();
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		knockback = 6f;
		damage = ((!Main.hardMode) ? 10 : 20);
	}

	public override void TownNPCAttackCooldown(ref int cooldown, ref int randExtraCooldown)
	{
		cooldown = 10;
		randExtraCooldown = 0;
	}

	public override void TownNPCAttackSwing(ref int itemWidth, ref int itemHeight)
	{
		itemWidth = ((!Main.hardMode) ? 32 : 40);
		itemHeight = ((!Main.hardMode) ? 32 : 40);
	}

	public override void DrawTownAttackSwing(ref Texture2D item, ref Rectangle itemFrame, ref int itemSize, ref float scale, ref Vector2 offset)
	{
		item = ((!Main.hardMode) ? ((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/Blacksmith_Texture", (AssetRequestMode)2).Value : ((ModType)this).Mod.Assets.Request<Texture2D>("NPCs/Blacksmith_Texture2", (AssetRequestMode)2).Value);
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		((NPCLoot)(ref npcLoot)).Add(ItemDropRule.Common(ModContent.ItemType<EbonHammer>(), 8, 1, 1));
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}
}
