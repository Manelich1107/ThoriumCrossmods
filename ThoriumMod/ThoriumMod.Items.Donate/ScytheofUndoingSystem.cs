using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.UI;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Core.Handlers.SlainBossHandler;
using ThoriumMod.EmoteBubbles;
using ThoriumMod.Sounds;

namespace ThoriumMod.Items.Donate;

public class ScytheofUndoingSystem : ModSystem
{
	public class Message
	{
		public readonly LocalizedText text;

		public Message(LocalizedText text)
		{
			this.text = text;
		}
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static SlainBossPlayer.SlainBossDelegate _003C0_003E__OnSlainBossHook;

		public static hook_GetItem_FillEmptyInventorySlot _003C1_003E__On_Player_GetItem_FillEmptyInventorySlot;

		public static hook_NewItem_Inner _003C2_003E__On_Item_NewItem_Inner;

		public static hook_Spawn _003C3_003E__On_Player_Spawn;

		public static ItemTransferEvent _003C4_003E__ItemSlot_OnItemTransferred;
	}

	private static byte variation;

	private const int GlobalCooldownMax = 300;

	private static float globalCooldown;

	private static float[] messageCooldownsByType;

	private static Dictionary<ScytheofUndoingMessageSource, List<Message>> sourceToMessages;

	private static Dictionary<ScytheofUndoingMessageSource, Func<int>> sourceToCooldowns;

	private static SoundStyle[] sounds;

	public static int GetEmoteDuration(int duration)
	{
		return duration + 30;
	}

	private static void RegisterMessage(ScytheofUndoingMessageSource source, List<string> messageKeys, Func<int> cooldown = null)
	{
		List<Message> messages = new List<Message>();
		foreach (string key in messageKeys)
		{
			messages.Add(new Message(((Mod)ThoriumMod.mod).GetLocalization($"Items.{"ScytheofUndoing"}.Messages.{source}.{key}", (Func<string>)(() => source.ToString()))));
		}
		sourceToMessages[source] = messages;
		if (cooldown != null)
		{
			sourceToCooldowns[source] = cooldown;
		}
	}

	private static void LoadMessages()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		messageCooldownsByType = new float[12];
		sourceToMessages = new Dictionary<ScytheofUndoingMessageSource, List<Message>>();
		sourceToCooldowns = new Dictionary<ScytheofUndoingMessageSource, Func<int>>();
		sounds = (SoundStyle[])(object)new SoundStyle[4]
		{
			ThoriumSounds.ScytheofUndoing1_Sound,
			ThoriumSounds.ScytheofUndoing2_Sound,
			ThoriumSounds.ScytheofUndoing3_Sound,
			ThoriumSounds.ScytheofUndoing4_Sound
		};
		RegisterMessage(ScytheofUndoingMessageSource.Idle, new List<string> { "TheRage", "NoToy", "NotWorthy", "GiveIn", "WillToLive" }, () => Main.rand.Next(20, 40) * 60);
		RegisterMessage(ScytheofUndoingMessageSource.Attacking, new List<string> { "KillThem", "Yes", "More", "TimeToReap", "KeepCutting" }, () => 900);
		RegisterMessage(ScytheofUndoingMessageSource.AttackingBoss, new List<string> { "KillThem", "LouderScream", "Yes", "SetFree", "More", "MuchFlesh", "TimeToReap", "CutDown", "KeepCutting" });
		RegisterMessage(ScytheofUndoingMessageSource.AttackingDummy, new List<string> { "PreferFlesh" });
		RegisterMessage(ScytheofUndoingMessageSource.EnemyKill, new List<string> { "FeltGood", "FuelsFury", "Slaughter", "RippedOut", "BetterInRed" });
		RegisterMessage(ScytheofUndoingMessageSource.BossDefeat, new List<string> { "TheUndoing", "NeverThere", "TheReaping" });
		RegisterMessage(ScytheofUndoingMessageSource.BuyItem, new List<string> { "NotFirstChoice" });
		RegisterMessage(ScytheofUndoingMessageSource.RecallHome, new List<string> { "TheWeakRun", "Retreat" });
		RegisterMessage(ScytheofUndoingMessageSource.Transforming, new List<string> { "TheseLegs", "Wrath", "Destruction", "Reaping" });
		RegisterMessage(ScytheofUndoingMessageSource.ThrownItem, new List<string> { "ALittleHelp", "ComeBack" });
		RegisterMessage(ScytheofUndoingMessageSource.Storage, new List<string> { "CantSee", "WhatAboutReaping", "StirsWrath", "MuchToKill" });
		RegisterMessage(ScytheofUndoingMessageSource.PickedUp, new List<string> { "ReapingBegun", "ILive" });
	}

	private static void FinalizeMessageData()
	{
		ScytheofUndoingMessageSource[] values = Enum.GetValues<ScytheofUndoingMessageSource>();
		for (int i = 0; i < values.Length; i++)
		{
			ScytheofUndoingMessageSource source = values[i];
			if (source.Equals(ScytheofUndoingMessageSource.Count))
			{
				continue;
			}
			if (!sourceToMessages.ContainsKey(source))
			{
				throw new Exception($"{source} not registered to {"sourceToMessages"}!");
			}
			if (!sourceToCooldowns.ContainsKey(source))
			{
				sourceToCooldowns[source] = () => 600;
			}
		}
	}

	private static void UpdateMessageCooldowns()
	{
		float reduceAmount = 1f;
		if (globalCooldown > 0f)
		{
			globalCooldown -= reduceAmount;
			if (globalCooldown < 0f)
			{
				globalCooldown = 0f;
			}
		}
		for (int i = 0; i < messageCooldownsByType.Length; i++)
		{
			if (messageCooldownsByType[i] > 0f)
			{
				messageCooldownsByType[i] -= reduceAmount;
				if (messageCooldownsByType[i] < 0f)
				{
					messageCooldownsByType[i] = 0f;
				}
			}
		}
	}

	public static void OnEnterWorld(Player player)
	{
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			variation = (byte)Main.rand.Next(12);
			PutMessageTypeOnCooldown(ScytheofUndoingMessageSource.Idle, 180);
		}
	}

	private static void OnSlainBossHook(Player player, int type)
	{
		if (Main.myPlayer == ((Entity)player).whoAmI && player.GetModPlayer<ScytheofUndoingPlayer>().Inventory)
		{
			Create(player, ScytheofUndoingMessageSource.BossDefeat);
		}
	}

	public static void ResetMessageTypeCooldown(ScytheofUndoingMessageSource source)
	{
		globalCooldown = 0f;
		messageCooldownsByType[(uint)source] = 0f;
	}

	public static void PutMessageTypeOnCooldown(ScytheofUndoingMessageSource source, int? cooldownOverride = null)
	{
		int cd = 0;
		Func<int> definedCD;
		if (cooldownOverride.HasValue)
		{
			cd = cooldownOverride.Value;
		}
		else if (sourceToCooldowns.TryGetValue(source, out definedCD))
		{
			cd = definedCD();
		}
		messageCooldownsByType[(uint)source] = cd;
	}

	/// <summary>
	/// Checks for cooldown aswell
	/// </summary>
	public static bool TryCreate(Player player, ScytheofUndoingMessageSource source, Vector2? position = null, Vector2? velocity = null, int? cooldownOverride = null, int? variantOverride = null, bool ignoreGlobalCD = false)
	{
		if ((ignoreGlobalCD || globalCooldown <= 0f) && messageCooldownsByType[(uint)source] <= 0f)
		{
			Create(player, source, position, velocity, cooldownOverride, variantOverride);
			return true;
		}
		return false;
	}

	public static void Create(Player player, ScytheofUndoingMessageSource source, Vector2? position = null, Vector2? velocity = null, int? cooldownOverride = null, int? variantOverride = null)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			PutMessageTypeOnCooldown(ScytheofUndoingMessageSource.Idle);
			int variant = variation;
			bool hasValue = variantOverride.HasValue;
			if (hasValue)
			{
				variant = variantOverride.Value;
			}
			Vector2 pos = (Vector2)(((_003F?)position) ?? (((Entity)player).Top - Vector2.UnitY * 26f));
			Vector2 vel = (Vector2)(((_003F?)velocity) ?? new Vector2(Utils.NextFloat(Main.rand, 2f, 4f) * (float)((Entity)player).direction, Utils.NextFloat(Main.rand, -3.5f, -2f)));
			SpawnPopupText(source, ref variant, pos, vel, out var duration);
			PlaySound(pos);
			if (Main.netMode == 1)
			{
				ThoriumNetHandler.ScytheofUndoingMessageSend(player, pos, vel, source, (byte)variant, duration);
			}
			else
			{
				EmoteBubble.NewBubble(ModContent.EmoteBubbleType<ScytheofUndoingEmote>(), new WorldUIAnchor((Entity)(object)player), GetEmoteDuration(duration));
			}
			if (!hasValue)
			{
				variation++;
			}
			globalCooldown = 300f;
			PutMessageTypeOnCooldown(source, cooldownOverride);
		}
	}

	public static void SpawnPopupText(ScytheofUndoingMessageSource source, ref int variationUnwrapped, Vector2 position, Vector2 velocity, out int duration)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		string textForVariation = GetTextForVariation(source, ref variationUnwrapped);
		AdvancedPopupRequest request = new AdvancedPopupRequest
		{
			Text = textForVariation
		};
		float seconds = Utils.Clamp<float>((float)textForVariation.Length / 7.5f, 2f, 4f);
		duration = (int)(seconds * 60f);
		request.DurationInFrames = duration;
		request.Velocity = velocity;
		request.Color = new Color(184, 96, 98) * 1.15f;
		PopupText.NewText(request, position);
	}

	public static void PlaySound(Vector2 position)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SoundStyle val = Utils.Next<SoundStyle>(Main.rand, sounds);
		SoundEngine.PlaySound(ref val, (Vector2?)position, (SoundUpdateCallback)null);
	}

	private static string GetTextForVariation(ScytheofUndoingMessageSource source, ref int variationUnwrapped)
	{
		List<Message> list = sourceToMessages[source];
		return ((object)list[variationUnwrapped %= list.Count].text).ToString();
	}

	public override void Load()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		LoadMessages();
		SlainBossPlayer.OnSlainBoss += OnSlainBossHook;
		object obj = _003C_003EO._003C1_003E__On_Player_GetItem_FillEmptyInventorySlot;
		if (obj == null)
		{
			hook_GetItem_FillEmptyInventorySlot val = On_Player_GetItem_FillEmptyInventorySlot;
			_003C_003EO._003C1_003E__On_Player_GetItem_FillEmptyInventorySlot = val;
			obj = (object)val;
		}
		On_Player.GetItem_FillEmptyInventorySlot += (hook_GetItem_FillEmptyInventorySlot)obj;
		object obj2 = _003C_003EO._003C2_003E__On_Item_NewItem_Inner;
		if (obj2 == null)
		{
			hook_NewItem_Inner val2 = On_Item_NewItem_Inner;
			_003C_003EO._003C2_003E__On_Item_NewItem_Inner = val2;
			obj2 = (object)val2;
		}
		On_Item.NewItem_Inner += (hook_NewItem_Inner)obj2;
		object obj3 = _003C_003EO._003C3_003E__On_Player_Spawn;
		if (obj3 == null)
		{
			hook_Spawn val3 = On_Player_Spawn;
			_003C_003EO._003C3_003E__On_Player_Spawn = val3;
			obj3 = (object)val3;
		}
		On_Player.Spawn += (hook_Spawn)obj3;
		object obj4 = _003C_003EO._003C4_003E__ItemSlot_OnItemTransferred;
		if (obj4 == null)
		{
			ItemTransferEvent val4 = ItemSlot_OnItemTransferred;
			_003C_003EO._003C4_003E__ItemSlot_OnItemTransferred = val4;
			obj4 = (object)val4;
		}
		ItemSlot.OnItemTransferred += (ItemTransferEvent)obj4;
	}

	private static void ItemSlot_OnItemTransferred(ItemTransferInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (info.ItemType == ModContent.ItemType<ScytheofUndoing>())
		{
			bool from = CountsAsStorage(info.FromContenxt);
			bool to = CountsAsStorage(info.ToContext);
			if (from != to)
			{
				ScytheofUndoingMessageSource source = (from ? ScytheofUndoingMessageSource.PickedUp : ScytheofUndoingMessageSource.Storage);
				TryCreate(Main.LocalPlayer, source, null, null, null, null, ignoreGlobalCD: true);
			}
		}
	}

	private static bool On_Player_GetItem_FillEmptyInventorySlot(orig_GetItem_FillEmptyInventorySlot orig, Player self, int plr, Item newItem, GetItemSettings settings, Item returnItem, int i)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool ret = orig.Invoke(self, plr, newItem, settings, returnItem, i);
		if (!ret)
		{
			return ret;
		}
		if (plr == Main.myPlayer && newItem.type == ModContent.ItemType<ScytheofUndoing>())
		{
			TryCreate(self, ScytheofUndoingMessageSource.PickedUp);
		}
		return ret;
	}

	private static int On_Item_NewItem_Inner(orig_NewItem_Inner orig, IEntitySource source, int X, int Y, int Width, int Height, Item itemToClone, int Type, int Stack, bool noBroadcast, int pfix, bool noGrabDelay, bool reverseLookup)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		int result = orig.Invoke(source, X, Y, Width, Height, itemToClone, Type, Stack, noBroadcast, pfix, noGrabDelay, reverseLookup);
		EntitySource_Misc val = (EntitySource_Misc)(object)((source is EntitySource_Misc) ? source : null);
		if (val != null && val.Context == "ThrowItem" && Type == ModContent.ItemType<ScytheofUndoing>() && Main.netMode != 2 && Utils.Floor(((Entity)Main.LocalPlayer).position) == new Vector2((float)X, (float)Y))
		{
			Player localPlayer = Main.LocalPlayer;
			Vector2? velocity = new Vector2((float)(7 * ((Entity)Main.LocalPlayer).direction), -2f);
			Create(localPlayer, ScytheofUndoingMessageSource.ThrownItem, null, velocity);
		}
		return result;
	}

	private static void On_Player_Spawn(orig_Spawn orig, Player self, PlayerSpawnContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		orig.Invoke(self, context);
		if ((int)context == 2 && self.GetModPlayer<ScytheofUndoingPlayer>().Held)
		{
			Create(self, ScytheofUndoingMessageSource.RecallHome);
		}
	}

	private static bool CountsAsStorage(int itemSlotContext)
	{
		if (itemSlotContext != 3 && itemSlotContext != 6)
		{
			return itemSlotContext == 15;
		}
		return true;
	}

	public override void PostSetupContent()
	{
		FinalizeMessageData();
	}

	public override void Unload()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		sourceToMessages = null;
		sourceToCooldowns = null;
		messageCooldownsByType = null;
		SlainBossPlayer.OnSlainBoss -= OnSlainBossHook;
		object obj = _003C_003EO._003C4_003E__ItemSlot_OnItemTransferred;
		if (obj == null)
		{
			ItemTransferEvent val = ItemSlot_OnItemTransferred;
			_003C_003EO._003C4_003E__ItemSlot_OnItemTransferred = val;
			obj = (object)val;
		}
		ItemSlot.OnItemTransferred -= (ItemTransferEvent)obj;
	}

	public override void PostUpdatePlayers()
	{
		UpdateMessageCooldowns();
	}
}
