using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Personalities;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.Consumable;
using ThoriumMod.Items.DD;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.Placeable;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Projectiles;

namespace ThoriumMod.NPCs;

[AutoloadHead]
public class Cook : ModNPC
{
	private enum CookRecipeIndex
	{
		BlueberryTart = 1,
		GrilledShroom,
		PricklyJam,
		QuestionableStew,
		ObjectionableStock,
		MeanGreenStew,
		GunkanMaki,
		MarigoldMintTea,
		SkyBloomCocktail,
		BloodyKimchi,
		BlueCheese,
		StuffedLifeFruit,
		ManaDelight,
		Bacon,
		EtherianGrog,
		ChiTea,
		HotChocolate
	}

	public static LocalizedText Button2Text { get; private set; }

	public static LocalizedText IngredientInterestedText { get; private set; }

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
		Main.npcFrameCount[((ModNPC)this).NPC.type] = 25;
		Sets.ExtraFramesCount[((ModNPC)this).NPC.type] = 9;
		Sets.AttackFrameCount[((ModNPC)this).NPC.type] = 4;
		Sets.DangerDetectRange[((ModNPC)this).NPC.type] = 700;
		Sets.AttackType[((ModNPC)this).NPC.type] = 0;
		Sets.AttackTime[((ModNPC)this).NPC.type] = 10;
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
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<MushroomBiome>((AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetBiomeAffection<UndergroundBiome>((AffectionLevel)(-50));
		val = ((NPCHappiness)(ref val)).SetNPCAffection(142, (AffectionLevel)100);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(160, (AffectionLevel)50);
		val = ((NPCHappiness)(ref val)).SetNPCAffection(369, (AffectionLevel)(-50));
		((NPCHappiness)(ref val)).SetNPCAffection(209, (AffectionLevel)(-100));
		Button2Text = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "Button2", (Func<string>)null);
		IngredientInterestedText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "IngredientInterested", (Func<string>)null);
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
		bestiaryEntry.Info.AddRange((IEnumerable<IBestiaryInfoElement>)(object)new IBestiaryInfoElement[1] { (IBestiaryInfoElement)Biomes.SurfaceMushroom });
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
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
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
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CookGore1").Type, 1f);
			for (int i = 0; i < 2; i++)
			{
				pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
				Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CookGore2").Type, 1f);
			}
			pos = ((Entity)((ModNPC)this).NPC).position + new Vector2((float)Main.rand.Next(((Entity)((ModNPC)this).NPC).width - 8), (float)Main.rand.Next(((Entity)((ModNPC)this).NPC).height / 2));
			Gore.NewGore(source, pos, ((Entity)((ModNPC)this).NPC).velocity, ((ModType)this).Mod.Find<ModGore>("CookGore3").Type, 1f);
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
		return NPC.downedSlimeKing;
	}

	public override List<string> SetNPCNameList()
	{
		return (from x in Language.FindAll(Lang.CreateDialogFilter(ILocalizedModTypeExtensions.GetLocalizationKey((ILocalizedModType)(object)this, "Names")))
			select ((object)x).ToString()).ToList();
	}

	public override string GetChat()
	{
		_ = Main.LocalPlayer;
		int Angler = NPC.FindFirstNPC(369);
		int Dryad = NPC.FindFirstNPC(20);
		int WitchDoctor = NPC.FindFirstNPC(228);
		if (Angler >= 0 && Utils.NextBool(Main.rand, 6))
		{
			return Main.npc[Angler].GivenName + " can be a real brat at times, but as long as he keeps providing me with fresh fish, I won't complain.";
		}
		if (Dryad >= 0 && Utils.NextBool(Main.rand, 7))
		{
			return "Cooking for " + Main.npc[Dryad].GivenName + " is no easy task. She simply refuses to eat any form of meat!";
		}
		if (WitchDoctor >= 0 && Utils.NextBool(Main.rand, 8))
		{
			return "The last time " + Main.npc[WitchDoctor].GivenName + " asked me to cook for him, he requested bugs! This truly is a strange place...";
		}
		return Main.rand.Next(4) switch
		{
			0 => "I've got a lot of orders from the other townsfolk right now, make it quick!", 
			1 => "How did any of you survive before I arrived? What could you have possibly been eating, dirt?", 
			2 => "I'm stuck with dull knives while you wield weapons of unimaginable power? Give me a break...", 
			3 => "No one should go adventuring on an empty stomach. Eat well, hero!", 
			_ => "Supply me with the proper ingredients, and I can make some truly powerful foods for you, hero!", 
		};
	}

	public override void SetChatButtons(ref string button, ref string button2)
	{
		button = Language.GetTextValue("LegacyInterface.28");
		button2 = ((object)Button2Text).ToString();
	}

	public override void OnChatButtonClicked(bool firstButton, ref string shopName)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected O, but got Unknown
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Expected O, but got Unknown
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Expected O, but got Unknown
		//IL_0479: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Expected O, but got Unknown
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Expected O, but got Unknown
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0791: Expected O, but got Unknown
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Expected O, but got Unknown
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_099f: Expected O, but got Unknown
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Expected O, but got Unknown
		//IL_0946: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Expected O, but got Unknown
		//IL_0a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbb: Expected O, but got Unknown
		//IL_0b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Expected O, but got Unknown
		//IL_0c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e75: Expected O, but got Unknown
		//IL_0d6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f26: Expected O, but got Unknown
		//IL_102b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1031: Expected O, but got Unknown
		//IL_0fd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e2: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (firstButton)
		{
			shopName = "Shop";
		}
		if (firstButton)
		{
			return;
		}
		SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)null, (SoundUpdateCallback)null);
		int Item = player.FindItem(1111);
		int Item2 = player.FindItem(1107);
		int Item3 = player.FindItem(1113);
		int Item4 = player.FindItem(68);
		int Item5 = player.FindItem(1330);
		int Item6 = player.FindItem(1108);
		int Item7 = player.FindItem(1112);
		int Item8 = player.FindItem(1110);
		int Item9 = player.FindItem(1109);
		int Item10 = player.FindItem(1114);
		int Item11 = player.FindItem(183);
		int Item12 = player.FindItem(1291);
		int Item13 = player.FindItem(ModContent.ItemType<ManaBerry>());
		int Item14 = player.FindItem(ModContent.ItemType<TheAlmightyRecipe>());
		int Item15 = player.FindItem(ModContent.ItemType<BrewBlueprint>());
		int Item16 = player.FindItem(ModContent.ItemType<LivingLeaf>());
		int Item17 = player.FindItem(967);
		IEntitySource source = ((Entity)player).GetSource_GiftOrReward((string)null);
		if (Item >= 0 && ThoriumWorld.cook1 < 3)
		{
			Main.npcChatCornerItem = 1111;
			Item obj = player.inventory[Item];
			obj.stack--;
			if (player.inventory[Item].stack <= 0)
			{
				player.inventory[Item] = new Item();
			}
			if (ThoriumWorld.cook1 == 2)
			{
				Main.npcChatText = "Lovely, just enough blueberries for the job! Thanks, and please enjoy, " + player.name + "!";
				player.QuickSpawnItem(source, ModContent.ItemType<BlueberryTart>(), 5);
			}
			if (Main.netMode == 1)
			{
				ModPacket packet = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)packet).Write((byte)7);
				((BinaryWriter)(object)packet).Write((byte)1);
				packet.Send(-1, -1);
			}
			ThoriumWorld.cook1++;
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item2 >= 0 && ThoriumWorld.cook2 < 3)
		{
			Main.npcChatCornerItem = 1107;
			Item obj2 = player.inventory[Item2];
			obj2.stack--;
			if (player.inventory[Item2].stack <= 0)
			{
				player.inventory[Item2] = new Item();
			}
			if (ThoriumWorld.cook2 == 2)
			{
				Main.npcChatText = "This crisp morel was just asking to be put in a dish. I hope it's to your liking!";
				player.QuickSpawnItem(source, ModContent.ItemType<GrilledShroom>(), 5);
			}
			if (Main.netMode == 1)
			{
				ModPacket packet2 = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)packet2).Write((byte)7);
				((BinaryWriter)(object)packet2).Write((byte)2);
				packet2.Send(-1, -1);
			}
			ThoriumWorld.cook2++;
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item3 >= 0 && ThoriumWorld.cook3 < 3)
		{
			Main.npcChatCornerItem = 1113;
			Item obj3 = player.inventory[Item3];
			obj3.stack--;
			if (player.inventory[Item3].stack <= 0)
			{
				player.inventory[Item3] = new Item();
			}
			if (ThoriumWorld.cook3 == 2)
			{
				Main.npcChatText = "Pink pears can be problematic if prepared improperly. Good thing I'm a professional pear pickler!";
				player.QuickSpawnItem(source, ModContent.ItemType<PricklyJam>(), 5);
			}
			if (Main.netMode == 1)
			{
				ModPacket packet3 = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)packet3).Write((byte)7);
				((BinaryWriter)(object)packet3).Write((byte)3);
				packet3.Send(-1, -1);
			}
			ThoriumWorld.cook3++;
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item4 >= 0 && ThoriumWorld.cook4 < 8 && !WorldGen.crimson)
		{
			Main.npcChatCornerItem = 68;
			Item obj4 = player.inventory[Item4];
			obj4.stack--;
			if (player.inventory[Item4].stack <= 0)
			{
				player.inventory[Item4] = new Item();
			}
			if (ThoriumWorld.cook4 == 7)
			{
				Main.npcChatText = "Well uh... I DID cook it, though I'm not entirely sure you should eat this stuff.";
				player.QuickSpawnItem(source, ModContent.ItemType<QuestionableStew>(), 5);
			}
			if (Main.netMode == 1)
			{
				ModPacket packet4 = ((ModType)this).Mod.GetPacket(256);
				((BinaryWriter)(object)packet4).Write((byte)7);
				((BinaryWriter)(object)packet4).Write((byte)4);
				packet4.Send(-1, -1);
			}
			ThoriumWorld.cook4++;
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item5 >= 0 && ThoriumWorld.cook5 < 8 && WorldGen.crimson)
		{
			Main.npcChatCornerItem = 1330;
			Item obj5 = player.inventory[Item5];
			obj5.stack--;
			if (player.inventory[Item5].stack <= 0)
			{
				player.inventory[Item5] = new Item();
			}
			if (ThoriumWorld.cook5 == 7)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet5 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet5).Write((byte)7);
					((BinaryWriter)(object)packet5).Write((byte)5);
					packet5.Send(-1, -1);
				}
				ThoriumWorld.cook5++;
				Main.npcChatText = "Well uh... I DID cook it, though I'm not entirely sure you should eat this stuff.";
				player.QuickSpawnItem(source, ModContent.ItemType<ObjectionableStock>(), 5);
			}
			else if (ThoriumWorld.cook5 < 8)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet6 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet6).Write((byte)7);
					((BinaryWriter)(object)packet6).Write((byte)5);
					packet6.Send(-1, -1);
				}
				ThoriumWorld.cook5++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item6 >= 0 && ThoriumWorld.cook6 < 3)
		{
			Main.npcChatCornerItem = 1108;
			Item obj6 = player.inventory[Item6];
			obj6.stack--;
			if (player.inventory[Item6].stack <= 0)
			{
				player.inventory[Item6] = new Item();
			}
			if (ThoriumWorld.cook6 == 2)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet7 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet7).Write((byte)7);
					((BinaryWriter)(object)packet7).Write((byte)6);
					packet7.Send(-1, -1);
				}
				ThoriumWorld.cook6++;
				Main.npcChatText = "With just the right amount of green, this dish gets real mean. Be careful eating it!";
				player.QuickSpawnItem(source, ModContent.ItemType<MeanGreenStew>(), 5);
			}
			else if (ThoriumWorld.cook6 < 3)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet8 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet8).Write((byte)7);
					((BinaryWriter)(object)packet8).Write((byte)6);
					packet8.Send(-1, -1);
				}
				ThoriumWorld.cook6++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item7 >= 0 && ThoriumWorld.cook7 < 3)
		{
			Main.npcChatCornerItem = 1112;
			Item obj7 = player.inventory[Item7];
			obj7.stack--;
			if (player.inventory[Item7].stack <= 0)
			{
				player.inventory[Item7] = new Item();
			}
			if (ThoriumWorld.cook7 == 2)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet9 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet9).Write((byte)7);
					((BinaryWriter)(object)packet9).Write((byte)7);
					packet9.Send(-1, -1);
				}
				ThoriumWorld.cook7++;
				Main.npcChatText = "I had to visit a far away land to learn how to make this dish. Hopefully you'll appreciate it!";
				player.QuickSpawnItem(source, ModContent.ItemType<GunkanMaki>(), 5);
			}
			else if (ThoriumWorld.cook7 < 3)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet10 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet10).Write((byte)7);
					((BinaryWriter)(object)packet10).Write((byte)7);
					packet10.Send(-1, -1);
				}
				ThoriumWorld.cook7++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item8 >= 0 && ThoriumWorld.cook8 < 3)
		{
			Main.npcChatCornerItem = 1110;
			Item obj8 = player.inventory[Item8];
			obj8.stack--;
			if (player.inventory[Item8].stack <= 0)
			{
				player.inventory[Item8] = new Item();
			}
			if (ThoriumWorld.cook8 == 2)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet11 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet11).Write((byte)7);
					((BinaryWriter)(object)packet11).Write((byte)8);
					packet11.Send(-1, -1);
				}
				ThoriumWorld.cook8++;
				Main.npcChatText = "When I was younger, my mother would always greet me with some mint tea after a long, hard day... I miss the simpler times.";
				player.QuickSpawnItem(source, ModContent.ItemType<MarigoldMintTea>(), 5);
			}
			else if (ThoriumWorld.cook8 < 3)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet12 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet12).Write((byte)7);
					((BinaryWriter)(object)packet12).Write((byte)8);
					packet12.Send(-1, -1);
				}
				ThoriumWorld.cook8++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item9 >= 0 && ThoriumWorld.cook9 < 3)
		{
			Main.npcChatCornerItem = 1109;
			Item obj9 = player.inventory[Item9];
			obj9.stack--;
			if (player.inventory[Item9].stack <= 0)
			{
				player.inventory[Item9] = new Item();
			}
			if (ThoriumWorld.cook9 == 2)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet13 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet13).Write((byte)7);
					((BinaryWriter)(object)packet13).Write((byte)9);
					packet13.Send(-1, -1);
				}
				ThoriumWorld.cook9++;
				Main.npcChatText = "Yunno, it's not just called a 'Sky Blue Flower' because of its color. Some say they've fallen from the sky islands themselves long ago.";
				player.QuickSpawnItem(source, ModContent.ItemType<SkyBloomCocktail>(), 5);
			}
			else if (ThoriumWorld.cook9 < 3)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet14 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet14).Write((byte)7);
					((BinaryWriter)(object)packet14).Write((byte)9);
					packet14.Send(-1, -1);
				}
				ThoriumWorld.cook9++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item10 >= 0 && ThoriumWorld.cook10 < 3)
		{
			Main.npcChatCornerItem = 1114;
			Item obj10 = player.inventory[Item10];
			obj10.stack--;
			if (player.inventory[Item10].stack <= 0)
			{
				player.inventory[Item10] = new Item();
			}
			if (ThoriumWorld.cook10 == 2)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet15 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet15).Write((byte)7);
					((BinaryWriter)(object)packet15).Write((byte)10);
					packet15.Send(-1, -1);
				}
				ThoriumWorld.cook10++;
				Main.npcChatText = "Last time I took a bite of this stuff, I started thinking everything was out to get me... but hey, maybe that's what you're looking for?";
				player.QuickSpawnItem(source, ModContent.ItemType<BloodyKimchi>(), 5);
			}
			else if (ThoriumWorld.cook10 < 3)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet16 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet16).Write((byte)7);
					((BinaryWriter)(object)packet16).Write((byte)10);
					packet16.Send(-1, -1);
				}
				ThoriumWorld.cook10++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item11 >= 0 && ThoriumWorld.cook11 < 10)
		{
			Main.npcChatCornerItem = 183;
			Item obj11 = player.inventory[Item11];
			obj11.stack--;
			if (player.inventory[Item11].stack <= 0)
			{
				player.inventory[Item11] = new Item();
			}
			if (ThoriumWorld.cook11 == 9)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet17 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet17).Write((byte)7);
					((BinaryWriter)(object)packet17).Write((byte)11);
					packet17.Send(-1, -1);
				}
				ThoriumWorld.cook11++;
				Main.npcChatText = "Ah, just what I need to help ripen this cheese! Hopefully this'll offer a little more 'pizazz' to its taste.";
				player.QuickSpawnItem(source, ModContent.ItemType<BlueCheese>(), 5);
			}
			else if (ThoriumWorld.cook11 < 10)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet18 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet18).Write((byte)7);
					((BinaryWriter)(object)packet18).Write((byte)11);
					packet18.Send(-1, -1);
				}
				ThoriumWorld.cook11++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item12 >= 0 && ThoriumWorld.cook12 < 3)
		{
			Main.npcChatCornerItem = 1291;
			Item obj12 = player.inventory[Item12];
			obj12.stack--;
			if (player.inventory[Item12].stack <= 0)
			{
				player.inventory[Item12] = new Item();
			}
			if (ThoriumWorld.cook12 == 2)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet19 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet19).Write((byte)7);
					((BinaryWriter)(object)packet19).Write((byte)12);
					packet19.Send(-1, -1);
				}
				ThoriumWorld.cook12++;
				Main.npcChatText = "I'm honored that you'd trust me with such rare commodities. Hopefully this new recipe suits your fancy!";
				player.QuickSpawnItem(source, ModContent.ItemType<StuffedLifeFruit>(), 5);
			}
			else if (ThoriumWorld.cook12 < 3)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet20 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet20).Write((byte)7);
					((BinaryWriter)(object)packet20).Write((byte)12);
					packet20.Send(-1, -1);
				}
				ThoriumWorld.cook12++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item13 >= 0 && ThoriumWorld.cook13 < 10)
		{
			Main.npcChatCornerItem = ModContent.ItemType<ManaBerry>();
			Item obj13 = player.inventory[Item13];
			obj13.stack--;
			if (player.inventory[Item13].stack <= 0)
			{
				player.inventory[Item13] = new Item();
			}
			if (ThoriumWorld.cook13 == 9)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet21 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet21).Write((byte)7);
					((BinaryWriter)(object)packet21).Write((byte)13);
					packet21.Send(-1, -1);
				}
				ThoriumWorld.cook13++;
				Main.npcChatText = "I myself don't know much about the Hallow, it's a rather strange place... but berries are berries, right?";
				player.QuickSpawnItem(source, ModContent.ItemType<ManaDelight>(), 5);
			}
			else if (ThoriumWorld.cook13 < 10)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet22 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet22).Write((byte)7);
					((BinaryWriter)(object)packet22).Write((byte)13);
					packet22.Send(-1, -1);
				}
				ThoriumWorld.cook13++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item14 >= 0 && ThoriumWorld.cook14 < 1)
		{
			Main.npcChatCornerItem = ModContent.ItemType<TheAlmightyRecipe>();
			Item obj14 = player.inventory[Item14];
			obj14.stack--;
			if (player.inventory[Item14].stack <= 0)
			{
				player.inventory[Item14] = new Item();
			}
			if (ThoriumWorld.cook14 == 0)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet23 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet23).Write((byte)7);
					((BinaryWriter)(object)packet23).Write((byte)14);
					packet23.Send(-1, -1);
				}
				ThoriumWorld.cook14++;
				Main.npcChatText = "So the legends are true... The kitchen scholars thought this recipe was lost to time, but it's right in front of me. I can barely contain my excitement to try it out!";
				player.QuickSpawnItem(source, 3532, 1);
			}
		}
		else if (Item15 >= 0 && ThoriumWorld.cook15 < 1)
		{
			Main.npcChatCornerItem = ModContent.ItemType<BrewBlueprint>();
			Item obj15 = player.inventory[Item15];
			obj15.stack--;
			if (player.inventory[Item15].stack <= 0)
			{
				player.inventory[Item15] = new Item();
			}
			if (ThoriumWorld.cook15 == 0)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet24 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet24).Write((byte)7);
					((BinaryWriter)(object)packet24).Write((byte)16);
					packet24.Send(-1, -1);
				}
				ThoriumWorld.cook15++;
				Main.npcChatText = "I can tell this was written by an ogre... still, the pictures give me a clear idea on how to brew this. Be careful with this stuff, it's highly potent!";
				player.QuickSpawnItem(source, ModContent.ItemType<EtherianGrog>(), 5);
			}
		}
		else if (Item16 >= 0 && ThoriumWorld.cook16 < 10)
		{
			Main.npcChatCornerItem = ModContent.ItemType<LivingLeaf>();
			Item obj16 = player.inventory[Item16];
			obj16.stack--;
			if (player.inventory[Item16].stack <= 0)
			{
				player.inventory[Item16] = new Item();
			}
			if (ThoriumWorld.cook16 == 9)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet25 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet25).Write((byte)7);
					((BinaryWriter)(object)packet25).Write((byte)17);
					packet25.Send(-1, -1);
				}
				ThoriumWorld.cook16++;
				Main.npcChatText = "Leaves? You want me to cook some food... with leaves? Well, I don't think these would really work in a salad, so how about some tea instead? I'm sure it will calm you down if you're stressed.";
				player.QuickSpawnItem(source, ModContent.ItemType<ChiTea>(), 5);
			}
			else if (ThoriumWorld.cook16 < 10)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet26 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet26).Write((byte)7);
					((BinaryWriter)(object)packet26).Write((byte)17);
					packet26.Send(-1, -1);
				}
				ThoriumWorld.cook16++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else if (Item17 >= 0 && ThoriumWorld.cook17 < 10)
		{
			Main.npcChatCornerItem = 967;
			Item obj17 = player.inventory[Item17];
			obj17.stack--;
			if (player.inventory[Item17].stack <= 0)
			{
				player.inventory[Item17] = new Item();
			}
			if (ThoriumWorld.cook17 == 9)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet27 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet27).Write((byte)7);
					((BinaryWriter)(object)packet27).Write((byte)18);
					packet27.Send(-1, -1);
				}
				ThoriumWorld.cook17++;
				Main.npcChatText = "These were exactly what I was missing for my special hot chocolate recipe! If you're planning on going somewhere a little chilly, these will warm you right up for sure.";
				player.QuickSpawnItem(source, ModContent.ItemType<HotChocolate>(), 5);
			}
			else if (ThoriumWorld.cook17 < 10)
			{
				if (Main.netMode == 1)
				{
					ModPacket packet28 = ((ModType)this).Mod.GetPacket(256);
					((BinaryWriter)(object)packet28).Write((byte)7);
					((BinaryWriter)(object)packet28).Write((byte)18);
					packet28.Send(-1, -1);
				}
				ThoriumWorld.cook17++;
			}
			SoundEngine.PlaySound(ref SoundID.Chat, (Vector2?)null, (SoundUpdateCallback)null);
		}
		else
		{
			Main.npcChatText = "Looks like you don't have any ingredients in your bag. If you can find enough of an ingredient I'm looking for, I can supply you with new purchasable foods. Some of these dishes will be far more powerful than my usual wares, so keep your eyes peeled for unique ingredients!";
			Main.npcChatCornerItem = 0;
			SoundEngine.PlaySound(ref SoundID.MenuTick, (Vector2?)null, (SoundUpdateCallback)null);
		}
	}

	public override void AddShops()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Expected O, but got Unknown
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0523: Expected O, but got Unknown
		NPCShop npcShop = new NPCShop(((ModNPC)this).Type, "Shop");
		npcShop.Add(ModContent.ItemType<StackofPancakes>(), (Condition[])(object)new Condition[1] { ThoriumConditions.FirstHalfOfDayCondition });
		npcShop.Add(ModContent.ItemType<CherryPie>(), (Condition[])(object)new Condition[1] { ThoriumConditions.SecondHalfOfDayCondition });
		npcShop.Add(ModContent.ItemType<CarrotCookie>(), (Condition[])(object)new Condition[1] { Condition.TimeNight });
		int num = ModContent.ItemType<IceCreamCone>();
		Condition[] array = new Condition[1];
		int num2 = 3;
		List<Func<bool>> list = new List<Func<bool>>(num2);
		CollectionsMarshal.SetCount(list, num2);
		Span<Func<bool>> span = CollectionsMarshal.AsSpan(list);
		int num3 = 0;
		span[num3] = () => Main.LocalPlayer.ZoneSnow;
		num3++;
		span[num3] = () => !Main.LocalPlayer.ZoneDesert;
		num3++;
		span[num3] = () => !Main.LocalPlayer.ZoneJungle;
		num3++;
		num3 = 1;
		List<string> list2 = new List<string>(num3);
		CollectionsMarshal.SetCount(list2, num3);
		Span<string> span2 = CollectionsMarshal.AsSpan(list2);
		num2 = 0;
		span2[num2] = "Snow";
		num2++;
		num2 = 2;
		List<string> list3 = new List<string>(num2);
		CollectionsMarshal.SetCount(list3, num2);
		span2 = CollectionsMarshal.AsSpan(list3);
		num3 = 0;
		span2[num3] = "Desert";
		num3++;
		span2[num3] = "Jungle";
		num3++;
		array[0] = ThoriumConditions.BiomeCondition(list, list2, list3);
		npcShop.Add(num, (Condition[])(object)array);
		int num4 = ModContent.ItemType<HamandCheeseMelt>();
		Condition[] array2 = new Condition[1];
		num3 = 2;
		List<Func<bool>> list4 = new List<Func<bool>>(num3);
		CollectionsMarshal.SetCount(list4, num3);
		span = CollectionsMarshal.AsSpan(list4);
		num2 = 0;
		span[num2] = () => Main.LocalPlayer.ZoneDesert;
		num2++;
		span[num2] = () => !Main.LocalPlayer.ZoneJungle;
		num2++;
		num2 = 1;
		List<string> list5 = new List<string>(num2);
		CollectionsMarshal.SetCount(list5, num2);
		span2 = CollectionsMarshal.AsSpan(list5);
		num3 = 0;
		span2[num3] = "Desert";
		num3++;
		num3 = 1;
		List<string> list6 = new List<string>(num3);
		CollectionsMarshal.SetCount(list6, num3);
		span2 = CollectionsMarshal.AsSpan(list6);
		num2 = 0;
		span2[num2] = "Jungle";
		num2++;
		array2[0] = ThoriumConditions.BiomeCondition(list4, list5, list6);
		npcShop.Add(num4, (Condition[])(object)array2);
		npcShop.Add(ModContent.ItemType<ToughNutToffee>(), (Condition[])(object)new Condition[1] { Condition.InJungle });
		npcShop.Add(new Item(3532, 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 25, 0, 0)
		}, (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(14, 1) });
		npcShop.Add(ModContent.ItemType<Fork>(), (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(ModContent.ItemType<Spoon>(), (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(ModContent.ItemType<Knife>(), (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(ModContent.ItemType<SpudBomber>(), (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(ModContent.ItemType<global::ThoriumMod.Items.NPCItems.Spud>(), (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(ModContent.ItemType<PotionChaser>(), (Condition[])(object)new Condition[1] { Condition.DownedEyeOfCthulhu });
		npcShop.Add(ModContent.ItemType<LargePopcorn>(), (Condition[])(object)new Condition[1] { Condition.DownedEowOrBoc });
		npcShop.Add(ModContent.ItemType<JarOMayo>(), (Condition[])(object)new Condition[1] { Condition.DownedEowOrBoc });
		npcShop.Add(ModContent.ItemType<FlanPlatter>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleFlanPlatter),
			Condition.Hardmode
		});
		npcShop.Add(ModContent.ItemType<FreshPickle>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleFreshPickle),
			Condition.Eclipse
		});
		npcShop.Add(ModContent.ItemType<AromaticBiscuit>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleAromaticBiscuit),
			Condition.BloodMoon
		});
		npcShop.Add(ModContent.ItemType<SweetBeet>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.DonatorItemToggled(() => ThoriumConfigServer.Instance.donatorOther.toggleSweetBeet),
			Condition.NotEclipseAndNotBloodMoon
		});
		npcShop.Add(ModContent.ItemType<CooksHat>(), (Condition[])(object)new Condition[1] { ThoriumConditions.HalloweenNotChristmas });
		npcShop.Add(ModContent.ItemType<CooksApron>(), (Condition[])(object)new Condition[1] { ThoriumConditions.HalloweenNotChristmas });
		npcShop.Add(new Item(ModContent.ItemType<SugarCookieBlock>(), 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 0, 10)
		}, (Condition[])(object)new Condition[1] { Condition.Christmas });
		npcShop.Add(new Item(ModContent.ItemType<GingerbreadBlock>(), 1, 0)
		{
			shopCustomPrice = Item.buyPrice(0, 0, 0, 10)
		}, (Condition[])(object)new Condition[1] { Condition.Christmas });
		npcShop.Add(ModContent.ItemType<DecorativeDish>(), Array.Empty<Condition>());
		npcShop.Add(ModContent.ItemType<BlueberryTart>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(1, 3) });
		npcShop.Add(ModContent.ItemType<ChiTea>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(16, 10) });
		npcShop.Add(ModContent.ItemType<HotChocolate>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(17, 10) });
		npcShop.Add(ModContent.ItemType<GrilledShroom>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(2, 3) });
		npcShop.Add(ModContent.ItemType<PricklyJam>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(3, 3) });
		npcShop.Add(ModContent.ItemType<QuestionableStew>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.CompletedCookRecipe(4, 8),
			Condition.CorruptWorld
		});
		npcShop.Add(ModContent.ItemType<ObjectionableStock>(), (Condition[])(object)new Condition[2]
		{
			ThoriumConditions.CompletedCookRecipe(5, 8),
			Condition.CrimsonWorld
		});
		npcShop.Add(ModContent.ItemType<MeanGreenStew>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(6, 3) });
		npcShop.Add(ModContent.ItemType<GunkanMaki>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(7, 3) });
		npcShop.Add(ModContent.ItemType<MarigoldMintTea>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(8, 3) });
		npcShop.Add(ModContent.ItemType<SkyBloomCocktail>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(9, 3) });
		npcShop.Add(ModContent.ItemType<BloodyKimchi>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(10, 3) });
		npcShop.Add(ModContent.ItemType<BlueCheese>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(11, 10) });
		npcShop.Add(ModContent.ItemType<EtherianGrog>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(15, 1) });
		npcShop.Add(ModContent.ItemType<StuffedLifeFruit>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(12, 2) });
		npcShop.Add(ModContent.ItemType<ManaDelight>(), (Condition[])(object)new Condition[1] { ThoriumConditions.CompletedCookRecipe(13, 10) });
		((AbstractNPCShop)npcShop).Register();
	}

	public override void ModifyActiveShop(string shopName, Item[] items)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		int currBBIndex = Array.FindIndex(items, (Item val) => val.type == ModContent.ItemType<DecorativeDish>()) + 1;
		int indexDiff = 20 - currBBIndex;
		if (indexDiff <= 0)
		{
			return;
		}
		for (int i = items.Length - 1; i >= currBBIndex; i--)
		{
			if (items[i] != null && items[i].type != 0)
			{
				items[i + indexDiff] = items[i];
				items[i] = new Item(0, 1, 0);
			}
		}
	}

	public override void TownNPCAttackStrength(ref int damage, ref float knockback)
	{
		if (!Main.hardMode)
		{
			damage = 15;
			knockback = 4f;
		}
		else
		{
			damage = 35;
			knockback = 5f;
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
			cooldown = 10;
			randExtraCooldown = 0;
		}
	}

	public override void TownNPCAttackProj(ref int projType, ref int attackDelay)
	{
		projType = ModContent.ProjectileType<CooksAttack>();
		attackDelay = 1;
	}

	public override void TownNPCAttackProjSpeed(ref float multiplier, ref float gravityCorrection, ref float randomOffset)
	{
		multiplier = 12f;
		randomOffset = 0f;
	}

	public override void OnKill()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		IEntitySource source = ((Entity)((ModNPC)this).NPC).GetSource_Death((string)null);
		if (((ModNPC)this).NPC.GivenName == "Alfredo" || ((ModNPC)this).NPC.GivenName == "Linguini")
		{
			NPC.NewNPC(source, (int)((Entity)((ModNPC)this).NPC).Center.X, (int)((Entity)((ModNPC)this).NPC).Center.Y - 10, 610, 0, 0f, 0f, 0f, 0f, 255);
		}
	}

	public override bool CanGoToStatue(bool toKingStatue)
	{
		return toKingStatue;
	}
}
