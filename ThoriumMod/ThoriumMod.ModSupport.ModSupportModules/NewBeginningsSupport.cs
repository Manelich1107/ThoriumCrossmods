using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BasicAccessories;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.MeleeItems;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Items.ZRemoved;
using ThoriumMod.Utilities;
using ThoriumMod.WorldGeneration;

namespace ThoriumMod.ModSupport.ModSupportModules;

public class NewBeginningsSupport : ModSupportModule
{
	public const string IconPath = "ThoriumMod/ModSupport/ModSupportModules/NewBeginningsIcons/";

	public const string LangKeyPath = "Mods.ThoriumMod.NewBeginningsSupport.";

	public static Asset<Texture2D> GetIcon(string name)
	{
		return ModContent.Request<Texture2D>("ThoriumMod/ModSupport/ModSupportModules/NewBeginningsIcons/" + name + "Icon", (AssetRequestMode)2);
	}

	public static string GetLangKey(string name)
	{
		return "Mods.ThoriumMod.NewBeginningsSupport." + name;
	}

	public NewBeginningsSupport()
		: base("NewBeginnings")
	{
	}

	public override void SafeLoad()
	{
		base.SafeLoad();
		base.OtherMod.Call(new object[2]
		{
			"Delay",
			(Action)delegate
			{
				AddMedic();
				AddOccultist();
				AddMinstrel();
				AddGraveRobber();
				AddRonin();
			}
		});
	}

	private void AddMedic()
	{
		AddOrigin("Medic", swordReplacement: ModContent.ItemType<Bonesaw>(), inventory: new(int, int)[1] { (ModContent.ItemType<Syringe>(), 300) }, head: 0, body: ModContent.ItemType<NoviceClericTabard>(), legs: ModContent.ItemType<NoviceClericPants>(), accessories: new int[1] { ModContent.ItemType<MedicalBag>() });
	}

	private void AddOccultist()
	{
		AddOrigin("Occultist", swordReplacement: ModContent.ItemType<PalmCross>(), inventory: new(int, int)[1] { (ModContent.ItemType<LeechBolt>(), 1) }, head: 0, body: 0, legs: 0, accessories: new int[3]
		{
			ModContent.ItemType<HexingTalisman>(),
			2285,
			3581
		}, life: 60, mana: 60, guideReplacement: -1, pickReplacement: -1, axeReplacement: -1, sortPriority: 11, stars: 2);
	}

	private void AddMinstrel()
	{
		AddOrigin("Minstrel", swordReplacement: ModContent.ItemType<RandomInstrument>(), inventory: new(int, int)[1] { (ModContent.ItemType<RandomInstrument>(), 1) }, head: ModContent.ItemType<CriersCap>(), body: ModContent.ItemType<CriersSash>(), legs: ModContent.ItemType<CriersLeggings>(), accessories: null, life: 80, mana: 20, guideReplacement: -1, pickReplacement: -1, axeReplacement: -1, sortPriority: 11, stars: 1, condition: null, modifyWorldGen: null, hasCustomSpawn: null, actualSpawn: null, modifyCreation: ModifyMinstrel);
	}

	private void AddGraveRobber()
	{
		AddOrigin("GraveRobber", null, 4685, 4686, 0, new int[2]
		{
			ModContent.ItemType<GlitteringChalice>(),
			ModContent.ItemType<TheRing>()
		}, 80, 20, -1, 4711, -1, -1, 10, 2, null, null, () => true, FindMarkedGrave);
	}

	private void AddRonin()
	{
		AddOrigin("Ronin", null, 5048, 5049, 5050, new int[1] { ModContent.ItemType<LeatherSheath>() }, 100, 20, -1, 2273, -1, -1, 9, 5);
	}

	private void ModifyMinstrel(Player player)
	{
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.bardResourceMax += 5;
		thoriumPlayer.receivedFirstInspirationShard = true;
		List<int> itemPool = new List<int>
		{
			ModContent.ItemType<Flute>(),
			ModContent.ItemType<Ukulele>(),
			ModContent.ItemType<Tambourine>(),
			ModContent.ItemType<GoldBugleHorn>()
		};
		for (int i = 0; i < player.inventory.Length; i++)
		{
			if (player.inventory[i].type == ModContent.ItemType<RandomInstrument>())
			{
				int roll = Main.rand.Next(itemPool.Count);
				player.inventory[i].TurnToAir(false);
				player.inventory[i].SetDefaults(itemPool[roll]);
				itemPool.RemoveAt(roll);
			}
		}
	}

	private Point16 FindMarkedGrave()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Vector2 spawnPos = WorldGenerationSystem.NewBeginningsGraveRobberSpawnPos;
		if (spawnPos != -Vector2.One)
		{
			return new Point16((int)(spawnPos.X / 16f), (int)(spawnPos.Y / 16f) - 1);
		}
		return new Point16(Main.spawnTileX, Main.spawnTileY);
	}

	private Point16 FindBloodAltar()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Vector2 altarPos = WorldGenerationSystem.AltarPosition;
		if (altarPos != -Vector2.One)
		{
			return new Point16((int)(altarPos.X / 16f), (int)(altarPos.Y / 16f) - 2);
		}
		return new Point16(Main.spawnTileX, Main.spawnTileY);
	}

	private bool AddOrigin(string originName, (int, int)[] inventory = null, int head = 0, int body = 0, int legs = 0, int[] accessories = null, int life = 100, int mana = 20, int guideReplacement = -1, int swordReplacement = -1, int pickReplacement = -1, int axeReplacement = -1, int sortPriority = 11, int stars = 1, Func<bool> condition = null, Action<List<GenPass>> modifyWorldGen = null, Func<bool> hasCustomSpawn = null, Func<Point16> actualSpawn = null, Action<Player> modifyCreation = null)
	{
		if (inventory == null)
		{
			inventory = Array.Empty<(int, int)>();
		}
		if (accessories == null)
		{
			accessories = Array.Empty<int>();
		}
		if (condition == null)
		{
			condition = () => true;
		}
		if (modifyWorldGen == null)
		{
			modifyWorldGen = delegate
			{
			};
		}
		if (hasCustomSpawn == null)
		{
			hasCustomSpawn = () => false;
		}
		if (actualSpawn == null)
		{
			actualSpawn = () => Point16.NegativeOne;
		}
		if (modifyCreation == null)
		{
			modifyCreation = delegate
			{
			};
		}
		object equipData = base.OtherMod.Call(new object[5] { "EquipData", head, body, legs, accessories });
		object miscData = base.OtherMod.Call(new object[9] { "MiscData", life, mana, guideReplacement, swordReplacement, pickReplacement, axeReplacement, sortPriority, stars });
		object delegateData = base.OtherMod.Call(new object[6] { "DelegateData", condition, modifyWorldGen, hasCustomSpawn, actualSpawn, modifyCreation });
		return (bool)base.OtherMod.Call(new object[8]
		{
			"ShortAddOrigin",
			GetIcon(originName),
			"ThoriumMod" + originName,
			GetLangKey(originName),
			inventory,
			equipData,
			miscData,
			delegateData
		});
	}
}
