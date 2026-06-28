using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Core.EntitySources;
using ThoriumMod.Core.Handlers.DevSetHandler;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Painting;
using ThoriumMod.Projectiles;
using ThoriumMod.Sounds;

namespace ThoriumMod.Utilities;

public static class PlayerHelper
{
	/// <summary>
	/// Cached ThoriumPlayer of Main.LocalPlayer 
	/// </summary>
	private static ThoriumPlayer localThoriumPlayer;

	public const int CooldownSlot_All = 127;

	/// <summary>
	/// Update localThoriumPlayer
	/// </summary>
	public static void SetLocalThoriumPlayer(ThoriumPlayer thoriumPlayer)
	{
		if (Main.myPlayer == ((Entity)((ModPlayer)thoriumPlayer).Player).whoAmI && !((ModPlayer)thoriumPlayer).Player.isDisplayDollOrInanimate)
		{
			localThoriumPlayer = thoriumPlayer;
		}
	}

	public static void Unload()
	{
		localThoriumPlayer = null;
	}

	public static ThoriumPlayer GetThoriumPlayer(this Player player)
	{
		if (!Main.gameMenu && ((Entity)player).whoAmI == Main.myPlayer && !player.isDisplayDollOrInanimate && localThoriumPlayer != null)
		{
			return localThoriumPlayer;
		}
		return player.GetModPlayer<ThoriumPlayer>();
	}

	public static bool TryGetMousePosition(this Player player, out Vector2 mousePosition)
	{
		return player.GetModPlayer<MousePlayer>().TryGetMousePosition(out mousePosition);
	}

	/// <summary>
	/// Clears all buffs specified from the player
	/// </summary>
	/// <param name="player">The player</param>
	/// <param name="buffs">Buff types to be cleared</param>
	public static void ClearBuffs(this Player player, params int[] buffs)
	{
		for (int i = 0; i < buffs.Length; i++)
		{
			player.ClearBuff(i);
		}
	}

	/// <summary>
	/// Clears all buffs specified from the player
	/// </summary>
	/// <param name="player">The player</param>
	/// <param name="buffs">Buff types to be cleared</param>
	public static void ClearBuffs(this Player player, IEnumerable<int> buffs)
	{
		foreach (int buff in buffs)
		{
			player.ClearBuff(buff);
		}
	}

	public static bool ZoneAnyLunarPillar(this Player player)
	{
		if (!player.ZoneTowerSolar && !player.ZoneTowerNebula && !player.ZoneTowerVortex)
		{
			return player.ZoneTowerStardust;
		}
		return true;
	}

	/// <summary>
	/// Counts and collects all items with the given <paramref name="itemType" /> and accumulates their stack, up to <paramref name="totalStack" />, then return the "inventory index to stack" mapping. Will be empty if not enough stack is accumulated
	/// <br />Use in conjunction with <see cref="M:ThoriumMod.Utilities.PlayerHelper.ConsumeItemIdxWithStack(Terraria.Player,System.Collections.Generic.Dictionary{System.Int32,System.Int32})" />
	/// </summary>
	/// <param name="player">The player</param>
	/// <param name="itemType">The item type to search</param>
	/// <param name="totalStack">The maximum stack to count towards (total)</param>
	public static Dictionary<int, int> CountInventoryItemIdxWithStack(this Player player, int itemType, int totalStack)
	{
		Dictionary<int, int> indexToConsumedStack = new Dictionary<int, int>();
		int stackToConsume = totalStack;
		for (int itemIndex = 0; itemIndex < 59; itemIndex++)
		{
			if (stackToConsume <= 0)
			{
				break;
			}
			Item item = player.inventory[itemIndex];
			if (item.type == itemType && item.stack > 0)
			{
				int stackToTake = Math.Min(item.stack, stackToConsume);
				indexToConsumedStack.Add(itemIndex, stackToTake);
				stackToConsume -= stackToTake;
			}
		}
		if (stackToConsume > 0)
		{
			return new Dictionary<int, int>();
		}
		return indexToConsumedStack;
	}

	/// <summary>
	/// Consumes the items (not via <see cref="M:Terraria.Player.ConsumeItem(System.Int32,System.Boolean,System.Boolean)" />) at the given index by subtracting their stack by the given amount
	/// <br />Use in conjunction with <see cref="M:ThoriumMod.Utilities.PlayerHelper.CountInventoryItemIdxWithStack(Terraria.Player,System.Int32,System.Int32)" />
	/// </summary>
	/// <param name="player">The player</param>
	/// <param name="indexToConsumedStack">The "inventory index to stack" mapping</param>
	public static void ConsumeItemIdxWithStack(this Player player, Dictionary<int, int> indexToConsumedStack)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		foreach (KeyValuePair<int, int> pair in indexToConsumedStack)
		{
			ref Item item = ref player.inventory[pair.Key];
			Item obj = item;
			obj.stack -= pair.Value;
			if (item.stack <= 0)
			{
				item = new Item();
			}
			if (pair.Key == 58)
			{
				item = ref Main.mouseItem;
				Item obj2 = item;
				obj2.stack -= pair.Value;
				if (item.stack <= 0)
				{
					item.SetDefaults(0);
				}
			}
		}
	}

	/// <summary>
	/// Returns a world location of the position a balloon would be in (also works without a balloon equipped though, does not reference it).
	/// <br>Not used for draw code, which uses slightly different variables</br>
	/// </summary>
	/// <param name="player">Player to calculate it for</param>
	public static Vector2 GetBalloonPosition(this Player player)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		Vector2 offsetHand = Main.OffsetsPlayerOffhand[player.bodyFrame.Y / 56];
		if (((Entity)player).direction != 1)
		{
			offsetHand.X = (float)((Entity)player).width - offsetHand.X;
		}
		if (player.gravDir != 1f)
		{
			offsetHand.Y -= ((Entity)player).height;
		}
		float num = (float)(int)((Entity)player).position.X + offsetHand.X;
		float drawY = (float)(int)((Entity)player).position.Y + offsetHand.Y * player.gravDir;
		Vector2 drawOrigin = default(Vector2);
		((Vector2)(ref drawOrigin))._002Ector(26f + (float)(((Entity)player).direction * 4), 28f + player.gravDir * 6f);
		return new Vector2(num, drawY) + drawOrigin - ((Entity)player).Size;
	}

	public static Vector2 GetSpawnPosition(this Player player, bool toWorldCentered = false)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Vector2 pos = default(Vector2);
		((Vector2)(ref pos))._002Ector((float)Main.spawnTileX, (float)Main.spawnTileY);
		if (player.SpawnX >= 0 && player.SpawnY >= 0)
		{
			((Vector2)(ref pos))._002Ector((float)player.SpawnX, (float)player.SpawnY);
		}
		if (toWorldCentered)
		{
			pos.X = pos.X * 16f + 8f;
			pos.Y = pos.Y * 16f - (float)(((Entity)player).height / 2);
		}
		return pos;
	}

	/// <summary>
	/// Carbon copy of the vanilla Player.Teleport, but with thorium instead of vanilla effects. Only handles basic code and effects, no netcode
	/// </summary>
	/// <param name="player">The player</param>
	/// <param name="newPos">The teleport position</param>
	/// <param name="effectType">The teleport type to spawn the effects for</param>
	public static void ThoriumTeleport(this Player player, Vector2 newPos, ThoriumTeleportType effectType = ThoriumTeleportType.None)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		player.RemoveAllGrapplingHooks();
		player.BeforeThoriumTeleportEffects(newPos, effectType);
		float distance = Vector2.Distance(((Entity)player).Center, newPos);
		PressurePlateHelper.UpdatePlayerPosition(player);
		((Entity)player).Center = newPos;
		player.fallStart = (int)(((Entity)player).position.Y / 16f);
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			bool offScreen = true;
			Vector2 val = new Vector2((float)Main.screenWidth, (float)Main.screenHeight);
			if (distance < ((Vector2)(ref val)).Length() / 2f + 100f)
			{
				Main.SetCameraLerp(0.1f, 0);
				offScreen = false;
			}
			else
			{
				Main.BlackFadeIn = 255;
				Lighting.Clear();
				Main.screenLastPosition = Main.screenPosition;
				Main.screenPosition = ((Entity)player).Center - new Vector2((float)(Main.screenWidth / 2), (float)(Main.screenHeight / 2));
				Main.instantBGTransitionCounter = 10;
			}
			if (offScreen)
			{
				if (Main.mapTime < 5)
				{
					Main.mapTime = 5;
				}
				Main.maxQ = true;
				Main.renderNow = true;
			}
		}
		PressurePlateHelper.UpdatePlayerPosition(player);
		for (int j = 0; j < 3; j++)
		{
			player.UpdateSocialShadow();
		}
		((Entity)player).oldPosition = ((Entity)player).position + player.BlehOldPositionFixer;
		player.ThoriumTeleportEffects(effectType);
	}

	/// <summary>
	/// Use to initiate special thorium teleports, responsible for syncing, and handling "non-teleport" teleports
	/// </summary>
	/// <param name="player">The player</param>
	/// <param name="newPos">The teleport position. "Non-teleport" teleports do not use this parameter all the time</param>
	/// <param name="tpType">The teleport type</param>
	/// <param name="broadcast">Set to true on the client side to make it initiate netcode</param>
	public static void DoSpecialTeleport(this Player player, Vector2 newPos = default(Vector2), ThoriumTeleportType tpType = ThoriumTeleportType.None, bool broadcast = false)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		int border = 32;
		newPos.X = Utils.Clamp<float>(newPos.X, (float)border, (float)(Main.maxTilesX * 16 - border));
		newPos.Y = Utils.Clamp<float>(newPos.Y, (float)border, (float)(Main.maxTilesY * 16 - border));
		bool actuallyBroadcast = broadcast;
		bool gameplayTeleport = ThoriumTeleportTypeHelper.IsGameplayTeleport(tpType);
		switch (tpType)
		{
		case ThoriumTeleportType.TheseusThread:
		case ThoriumTeleportType.JungleTemple:
		case ThoriumTeleportType.MagicMirror:
		{
			actuallyBroadcast = false;
			Vector2 pos = default(Vector2);
			switch (tpType)
			{
			case ThoriumTeleportType.MagicMirror:
				pos = player.GetSpawnPosition(toWorldCentered: true);
				break;
			case ThoriumTeleportType.TheseusThread:
				((Vector2)(ref pos))._002Ector((float)(Main.dungeonX * 16 + 8), (float)(Main.dungeonY * 16 - ((Entity)player).height / 2 - 16));
				break;
			case ThoriumTeleportType.JungleTemple:
				pos = ThoriumTeleportTypeHelper.GetJungleTempleTeleportLocation(player);
				break;
			}
			if (Main.netMode == 0)
			{
				if (!(pos == default(Vector2)))
				{
					player.ThoriumTeleport(pos, tpType);
				}
				break;
			}
			if (broadcast && Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)
			{
				ThoriumNetHandler.RequestTeleportSend(player, tpType);
				break;
			}
			if (broadcast || Main.netMode != 1)
			{
				break;
			}
			goto default;
		}
		case ThoriumTeleportType.SorcerersMirror:
			player.BeforeThoriumTeleportEffects(newPos, tpType);
			player.AddBuff(ModContent.BuffType<ChaosState>(), 600, true, false);
			player.ThoriumTeleportEffects(tpType);
			break;
		default:
			if (Main.netMode == 0 || ((!broadcast || gameplayTeleport) && Main.netMode == 1))
			{
				player.ThoriumTeleport(newPos, tpType);
			}
			break;
		}
		if (player.immuneTime <= 0 && ThoriumTeleportTypeHelper.IsDestinationTeleport(tpType))
		{
			player.SetImmune(60, 0);
		}
		if (!gameplayTeleport)
		{
			((Entity)player).velocity = Vector2.Zero;
		}
		else if (player.immuneTime <= 0)
		{
			player.SetImmune(20, 0);
		}
		if (actuallyBroadcast && Main.netMode == 1 && ((Entity)player).whoAmI == Main.myPlayer)
		{
			ModPacket packet = ((Mod)ThoriumMod.mod).GetPacket(256);
			((BinaryWriter)(object)packet).Write((byte)5);
			((BinaryWriter)(object)packet).Write((byte)((Entity)player).whoAmI);
			Utils.WriteVector2((BinaryWriter)(object)packet, newPos);
			((BinaryWriter)(object)packet).Write((byte)tpType);
			packet.Send(-1, -1);
		}
	}

	/// <summary>
	/// Special Effects spawned before the player teleports
	/// </summary>
	/// <param name="player">The player</param>
	/// <param name="newPos">The teleport position, player.Center if not defined</param>
	/// <param name="effectType">The teleport type to spawn the effects for</param>
	public static void BeforeThoriumTeleportEffects(this Player player, Vector2 newPos, ThoriumTeleportType effectType)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		if (effectType == ThoriumTeleportType.None || Main.netMode == 2)
		{
			return;
		}
		if (newPos == default(Vector2))
		{
			newPos = ((Entity)player).Center;
		}
		switch (effectType)
		{
		case ThoriumTeleportType.MagicMirror:
		{
			for (int l = 0; l < 20; l++)
			{
				int dust3 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 88, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 0, default(Color), 1.4f);
				Main.dust[dust3].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.SorcerersMirror:
		{
			for (int num2 = 0; num2 < 25; num2++)
			{
				int dust5 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 173, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 0, default(Color), 1.4f);
				Main.dust[dust5].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.SoulAnchor:
		{
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			for (int u = 0; u < 20; u++)
			{
				int dust = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 92, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 0, default(Color), 1f);
				Main.dust[dust].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.GatewayGlass:
		{
			SoundEngine.PlaySound(ref SoundID.Item6, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			for (int n = 0; n < 20; n++)
			{
				int dust4 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 132, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 0, default(Color), 1f);
				Main.dust[dust4].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.DeathGazersGlass:
		{
			for (int k = 0; k < 20; k++)
			{
				int dust2 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 90, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 0, default(Color), 1.4f);
				Main.dust[dust2].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.TheseusThread:
		{
			for (int num3 = 0; num3 < 30; num3++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 222, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 0, default(Color), 0.8f).noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.JungleTemple:
		{
			for (int num = 0; num < 30; num++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 6, (float)Main.rand.Next(-10, 11), (float)Main.rand.Next(-10, 11), 0, default(Color), 0.8f).noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.TechniqueShadowDance:
		{
			for (int m = 0; m < 15; m++)
			{
				int DustID = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y), ((Entity)player).width, ((Entity)player).height, 90, 0f, 0f, 0, default(Color), 1.5f);
				Main.dust[DustID].noGravity = true;
				int DustID2 = Dust.NewDust(new Vector2(((Entity)player).position.X, ((Entity)player).position.Y), ((Entity)player).width, ((Entity)player).height, 54, 0f, 0f, 0, default(Color), 1.35f);
				Main.dust[DustID2].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.GardenersSheath:
		{
			for (int i = 0; i < 20; i++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 89, 0f, 0f, 100, default(Color), 1.5f).noGravity = true;
			}
			Vector2 between = newPos - ((Entity)player).Center;
			int steps = (int)(((Vector2)(ref between)).Length() / 4f);
			for (int j = 0; j < steps; j++)
			{
				float percent = (float)j / (float)steps;
				int width = (int)(percent * 100f);
				Dust obj = Dust.NewDustDirect(Utils.TopLeft(Utils.CenteredRectangle(((Entity)player).Center + between * percent, new Vector2((float)width))), width, width, 107, 0f, 0f, 125, default(Color), 1.2f);
				obj.fadeIn = 0.5f + percent;
				obj.noGravity = true;
			}
			break;
		}
		}
	}

	/// <summary>
	/// Returns true if the player matches the vanilla conditions of drowning (aka fully submerged in liquid)
	/// </summary>
	/// <param name="player">The player</param>
	/// <returns>true if the player matches the vanilla conditions of drowning</returns>
	public static bool CanDrown(this Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Collision.DrownCollision(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, player.gravDir, false);
	}

	/// <summary>
	/// Special Effects spawned after the player teleports
	/// </summary>
	/// <param name="player">The player</param>
	/// <param name="effectType">The teleport type to spawn the effects for</param>
	public static void ThoriumTeleportEffects(this Player player, ThoriumTeleportType effectType)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_0780: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_079d: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0738: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0553: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Unknown result type (might be due to invalid IL or missing references)
		//IL_0830: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Unknown result type (might be due to invalid IL or missing references)
		if (effectType == ThoriumTeleportType.None || Main.netMode == 2)
		{
			return;
		}
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			TeleportEffect.Spawn(new AttachedEntityEntitySource_Parent((Entity)(object)player, (Entity)(object)player), effectType);
		}
		switch (effectType)
		{
		case ThoriumTeleportType.MagicMirror:
			if (player.GetModPlayer<ScytheofUndoingPlayer>().Inventory)
			{
				ScytheofUndoingSystem.Create(player, ScytheofUndoingMessageSource.RecallHome);
			}
			break;
		case ThoriumTeleportType.SandShiftersPouch:
		{
			SoundEngine.PlaySound(ref SoundID.Item70, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			for (int j = 0; j < 15; j++)
			{
				int dust4 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 32, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 125, default(Color), 2f);
				Main.dust[dust4].noGravity = true;
				int dust5 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 87, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 0, default(Color), 2f);
				Main.dust[dust5].noGravity = true;
				int dust6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 138, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 125, default(Color), 1.5f);
				Main.dust[dust6].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.SoulAnchor:
		{
			SoundEngine.PlaySound(ref SoundID.Item74, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			for (int n = 0; n < 10; n++)
			{
				int dust9 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 15, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 255, default(Color), 1.5f);
				Main.dust[dust9].noGravity = true;
				int dust10 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 88, Utils.NextFloat(Main.rand, -4f, 4f), Utils.NextFloat(Main.rand, -4f, 4f), 0, default(Color), 1.5f);
				Main.dust[dust10].noGravity = true;
				int dust11 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 92, Utils.NextFloat(Main.rand, -5f, 5f), Utils.NextFloat(Main.rand, -5f, 5f), 0, default(Color), 1.5f);
				Main.dust[dust11].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.DarkGate:
		{
			SoundEngine.PlaySound(ref SoundID.NPCDeath58, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			for (int i = 0; i < 15; i++)
			{
				int num6 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 27, 0f, 0f, 255, default(Color), 1.35f);
				Dust obj = Main.dust[num6];
				int num7 = Main.rand.Next(-50, 51);
				int num8 = Main.rand.Next(-50, 51);
				obj.position.X += num7;
				obj.position.Y += num8;
				obj.velocity.X = (float)(-num7) * 0.1f;
				obj.velocity.Y = (float)(-num8) * 0.1f;
			}
			break;
		}
		case ThoriumTeleportType.TechniqueShadowDance:
			SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			break;
		case ThoriumTeleportType.GardenersSheath:
		{
			SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			Vector2 scaleChoice = default(Vector2);
			for (int num9 = 0; num9 < 3; num9++)
			{
				int dustType = 89;
				((Vector2)(ref scaleChoice))._002Ector(50f, 50f);
				if (num9 == 0)
				{
					dustType = 107;
				}
				if (num9 == 1)
				{
					((Vector2)(ref scaleChoice))._002Ector(15f, 50f);
				}
				if (num9 == 2)
				{
					((Vector2)(ref scaleChoice))._002Ector(50f, 15f);
				}
				float num102 = 50f;
				for (int num103 = 0; (float)num103 < num102; num103++)
				{
					Vector2 vector12 = Vector2.UnitX * 0f;
					vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)num103 * ((float)Math.PI * 2f / num102)), default(Vector2)) * scaleChoice;
					vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
					int num104 = Dust.NewDust(((Entity)player).Center, 0, 0, dustType, 0f, 0f, 125, default(Color), 1.5f);
					Main.dust[num104].noGravity = true;
					Main.dust[num104].position = ((Entity)player).Center + vector12;
					Main.dust[num104].velocity = Utils.SafeNormalize(vector12, Vector2.UnitY) * 3f;
				}
			}
			break;
		}
		case ThoriumTeleportType.Revivify:
		{
			for (int m = 0; m < 20; m++)
			{
				int dust7 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 87, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 1.5f);
				Main.dust[dust7].noGravity = true;
				int dust8 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 222, Utils.NextFloat(Main.rand, -10f, 10f), Utils.NextFloat(Main.rand, -10f, 10f), 0, default(Color), 1.25f);
				Main.dust[dust8].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.RedeemersStaff:
		{
			for (int u = 0; u < 20; u++)
			{
				int dust2 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 88, Utils.NextFloat(Main.rand, -6f, 6f), Utils.NextFloat(Main.rand, -6f, 6f), 0, default(Color), 1.5f);
				Main.dust[dust2].noGravity = true;
				int dust3 = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 172, Utils.NextFloat(Main.rand, -10f, 10f), Utils.NextFloat(Main.rand, -10f, 10f), 0, default(Color), 1.25f);
				Main.dust[dust3].noGravity = true;
			}
			break;
		}
		case ThoriumTeleportType.WormholeMirror:
		{
			Rectangle effectRect = player.getRect();
			SoundEngine.PlaySound(ref SoundID.Item6, (Vector2?)new Vector2((float)(effectRect.X + effectRect.Width / 2), (float)(effectRect.Y + effectRect.Height / 2)), (SoundUpdateCallback)null);
			for (int k = 0; k < 50; k++)
			{
				int d = Dust.NewDust(new Vector2((float)effectRect.X, (float)effectRect.Y), effectRect.Width, effectRect.Height, 180, 0f, 0f, 0, default(Color), 1f);
				Dust dust = Main.dust[d];
				dust.noGravity = true;
				for (int l = 0; l < 5; l++)
				{
					if (Utils.NextBool(Main.rand, 3))
					{
						dust.velocity *= 0.75f;
					}
				}
				if (Utils.NextBool(Main.rand, 3))
				{
					dust.velocity *= 2f;
					dust.scale *= 1.2f;
				}
				if (Utils.NextBool(Main.rand, 3))
				{
					dust.velocity *= 2f;
					dust.scale *= 1.2f;
				}
				if (Utils.NextBool(Main.rand, 2))
				{
					dust.fadeIn = (float)Main.rand.Next(75, 100) * 0.01f;
					dust.scale = (float)Main.rand.Next(25, 75) * 0.01f;
				}
				dust.scale *= 0.8f;
			}
			break;
		}
		}
	}

	/// <summary>
	/// Used as a replacement for AddBuff when a buff without Main.pvpBuff (such as BuffID.Honey) is applied on a player that is different from the current client.
	/// <para>If using modded buffs, set Main.pvpBuff and use AddBuff with "quiet: false" parameter</para>
	/// <para>Only use it in "single instance" cases (i.e. not continuous (each tick), and if you need to, use a timer), otherwise there will be alot of net spam!</para>
	/// </summary>
	/// <param name="player">The player to apply the buff to</param>
	/// <param name="buffType">The buff type</param>
	/// <param name="buffTime">The buff time</param>
	public static void AddPVPBuff(this Player player, int buffType, int buffTime)
	{
		if (((Entity)player).whoAmI == Main.myPlayer)
		{
			player.AddBuff(buffType, buffTime, true, false);
		}
		else
		{
			ThoriumNetHandler.PVPBuffSend(player, buffType, buffTime, ((Entity)player).whoAmI);
		}
	}

	public static void TryGettingThoriumDevArmor(this Player player, IEntitySource source, int bagType)
	{
		if (!Sets.BossBag[bagType])
		{
			return;
		}
		int denominator = (Main.tenthAnniversaryWorld ? 10 : 20);
		if (!Utils.NextBool(Main.rand, denominator))
		{
			return;
		}
		List<DevSetCollection> devSets = DevSetSystem.GetDevSets();
		List<DevSetCollection> separateDevSets = devSets.Where((DevSetCollection devSetCollection) => devSetCollection.SeparateChance.HasValue).ToList();
		List<DevSetCollection> otherDevSets = devSets.Where((DevSetCollection devSetCollection) => !devSetCollection.SeparateChance.HasValue).ToList();
		foreach (DevSetCollection set in separateDevSets)
		{
			if (!set.CanDrop(bagType))
			{
				continue;
			}
			foreach (int item in set.Items)
			{
				player.QuickSpawnItem(source, item, 1);
			}
		}
		DevSetCollection devSetToDrop = null;
		int devSetIteration = 0;
		while (devSetIteration < 1000 && devSetToDrop == null)
		{
			devSetIteration++;
			DevSetCollection set2 = Utils.Next<DevSetCollection>(Main.rand, (IList<DevSetCollection>)otherDevSets);
			if (set2.CanDrop(bagType))
			{
				devSetToDrop = set2;
			}
		}
		if (devSetToDrop == null)
		{
			throw new Exception($"Somehow failed to pick a dev set to drop after {devSetIteration} iterations!");
		}
		foreach (int item2 in devSetToDrop.Items)
		{
			player.QuickSpawnItem(source, item2, 1);
		}
		player.QuickSpawnItem(source, ModContent.ItemType<GreatForImpersonatingDevsPaint>(), 1);
	}

	/// <summary>
	/// Variant of <see cref="M:Terraria.Player.FindSentryRestingSpot(System.Int32,System.Int32@,System.Int32@,System.Int32@)" /> but counting modded projectiles and easier use with Vector2 parameter.
	/// <br />Only suitable for ground-based sentries. Airborne ones just spawn using Main.MouseWorld
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="checkProj">The projectile to check and to offset position with.</param>
	/// <param name="position">The position to spawn the sentry in, matching so that it spawn on solid tiles.</param>
	public static void ThoriumFindSentryRestingSpot(this Player player, int checkProj, out Vector2 position)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int worldX = default(int);
		int worldY = default(int);
		int pushYUp = default(int);
		player.FindSentryRestingSpot(checkProj, ref worldX, ref worldY, ref pushYUp);
		position = new Vector2((float)worldX, (float)worldY);
		if (checkProj <= -1 || checkProj >= ProjectileLoader.ProjectileCount)
		{
			position.Y -= pushYUp;
			return;
		}
		pushYUp = (int)Math.Ceiling((float)((Entity)ContentSamples.ProjectilesByType[checkProj]).height / 2f);
		position.Y -= pushYUp;
	}

	/// <summary>
	/// Call to set a player's immunity timers. Defaults to 60 + 30 immune time and blinking.
	/// <para>If this method is called elsewhere and request is true, netcode will be initiated.</para>
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="time">The immune time.</param>
	/// <param name="longTime">The additional immune time when longInvince is true (cross necklace).</param>
	/// <param name="noBlink">Set to true to make it so the player doesn't blink during immunity.</param>
	/// <param name="cooldownID">The <see cref="T:Terraria.ID.ImmunityCooldownID" />. Default for applying all.</param>
	/// <param name="combatText">Optional CombatText. defaults to "", which means no text</param>
	/// <param name="combatTextColor">Parameter for CombatText.</param>
	/// <param name="dramatic">Parameter for CombatText.</param>
	/// <param name="dot">Parameter for CombatText.</param>
	/// <param name="request">Set to true if you are calling this on another player in multiplayer, or the server. Concider checking myPlayer or netmode.</param>
	public static void SetImmune(this Player player, short time = 60, short longTime = 30, bool noBlink = false, int cooldownID = 127, string combatText = "", Color combatTextColor = default(Color), bool dramatic = false, bool dot = false, bool request = false)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer && request && Main.netMode != 0)
		{
			int toWho = -1;
			ThoriumNetHandler.PlayerSetImmuneSend(player, time, longTime, noBlink, cooldownID, combatText, combatTextColor, dramatic, dot, toWho);
		}
		else
		{
			if (Main.netMode == 2)
			{
				return;
			}
			player.immune = true;
			int combinedTime = time;
			if (player.longInvince)
			{
				combinedTime += longTime;
			}
			if (cooldownID == -1 || cooldownID == 127)
			{
				player.immuneTime = combinedTime;
				if (cooldownID == 127)
				{
					for (int i = 0; i < player.hurtCooldowns.Length; i++)
					{
						player.hurtCooldowns[i] = combinedTime;
					}
				}
			}
			else if (cooldownID >= 0)
			{
				player.hurtCooldowns[cooldownID] = combinedTime;
			}
			player.immuneNoBlink = noBlink;
			if (!string.IsNullOrEmpty(combatText))
			{
				CombatText.NewText(player.getRect(), combatTextColor, combatText, dramatic, dot);
			}
		}
	}

	/// <summary>
	/// Uses <see cref="M:Terraria.Player.GetFarthestSpawnPositionOnLine(Microsoft.Xna.Framework.Vector2,System.Single,System.Single)" /> including boilerplate to deduce a position "towards" the players cursor, respecting collision, essentially simulating a bullet hitting a tile, then returning that position
	/// <br />Useful for "blink" teleports or projectile spawns that should not go through tiles but should appear instantly
	/// <br />Only the local client should call this
	/// </summary>
	/// <param name="player">The player.</param>
	public static Vector2 GetMousePositionLineOfSight(this Player player)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Vector2 startPosition = player.RotatedRelativePoint(player.MountedCenter, true, true);
		Vector2 directionTo = Utils.SafeNormalize(Main.MouseWorld - startPosition, Vector2.UnitX * (float)((Entity)player).direction);
		return player.GetFarthestSpawnPositionOnLine(startPosition, directionTo.X * 5f, directionTo.Y * 5f) - directionTo * ((Entity)player).Size;
	}

	/// <summary>
	/// Calls <see cref="M:Terraria.NPC.PlayerInteraction(System.Int32)" /> on every NPC in a large radius around the player. Only the local client or the server should call this
	/// </summary>
	/// <param name="player">The player.</param>
	public static void ApplyInteractionNearbyNPCs(this Player player)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.netMode != 1)
		{
			for (int i = 0; i < Main.maxNPCs; i++)
			{
				NPC npc = Main.npc[i];
				if (((Entity)npc).active && ((Entity)npc).DistanceSQ(((Entity)player).Center) < 4000000f)
				{
					npc.PlayerInteraction(((Entity)player).whoAmI);
				}
			}
		}
		else if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			ThoriumNetHandler.ApplyInteractionNearbyNPCsSend();
		}
	}

	/// <summary>
	/// Calculates the mana needed to use the given item, ignoring item.mana. Variant of <see cref="M:Terraria.Player.GetManaCost(Terraria.Item)" />
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="item">The item to check.</param>
	/// <param name="amount">The amount specified. Must be bigger than 0.</param>
	/// <returns>The amount of mana needed to use <paramref name="item" />. Cannot be less than <c>0</c>.</returns>
	public static int GetCustomManaCost(this Player player, Item item, int amount)
	{
		float reduce = player.manaCost;
		float mult = 1f;
		CombinedHooks.ModifyManaCost(player, item, ref reduce, ref mult);
		int mana = (int)((float)amount * reduce * mult);
		if (mana < 0)
		{
			return 0;
		}
		return mana;
	}

	/// <summary>
	/// Heals the player's life by the given amount. If the amount is less or equal to 0, it does nothing.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="healAmount">The amount to heal the player by.</param>
	/// <param name="healer">The other player healing this player. If null, defaults to self healing.</param>
	/// <param name="healOverMax">Whether the healing is always shown regardless of healing amount going over maximum health. defaults to true.</param>
	/// <param name="statistics">If false, doesn't register various statistics for the heal</param>
	public static int HealLife(this Player player, int healAmount, Player healer = null, bool healOverMax = true, bool statistics = true)
	{
		int real = 0;
		if (healer == null)
		{
			healer = player;
		}
		if (((Entity)healer).whoAmI != Main.myPlayer && Main.netMode != 2)
		{
			return real;
		}
		if ((!healOverMax && player.statLife >= player.statLifeMax2) || healAmount <= 0)
		{
			return real;
		}
		real = healAmount;
		int healClamped = Math.Max(0, Math.Min(real, player.statLifeMax2 - player.statLife));
		if (!healOverMax && player.statLifeMax2 < healAmount + player.statLife)
		{
			real = healClamped;
		}
		player.statLife += real;
		if (statistics)
		{
			int healForStatistics = healClamped;
			ThoriumPlayer thoriumPlayer = healer.GetThoriumPlayer();
			thoriumPlayer.AddHPS(healForStatistics);
			thoriumPlayer.totalHealingDone += healForStatistics;
			thoriumPlayer.totalHealingDarkHeart += healForStatistics;
			thoriumPlayer.healStreak += healForStatistics;
			thoriumPlayer.healStreakTimer = 180;
			thoriumPlayer.healStreakDisplay = true;
		}
		if (healOverMax && player.statLife > player.statLifeMax2)
		{
			player.statLife = player.statLifeMax2;
		}
		if (((Entity)healer).whoAmI == Main.myPlayer)
		{
			player.HealEffect(real, true);
		}
		if (((Entity)player).whoAmI != Main.myPlayer)
		{
			NetMessage.SendData(66, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, (float)real, 0f, 0f, 0, 0, 0);
		}
		return real;
	}

	/// <summary>
	/// Heals the player's mana by the given amount. If the amount is less or equal to 0, it does nothing.
	/// Doesn't work when not healing the local player.
	/// </summary>
	/// <param name="player">The player.</param>
	/// <param name="healAmount">The amount to heal the player by.</param>
	/// <param name="healOverMax">Whether the healing is always shown regardless of healing amount going over maximum mana. defaults to true.</param>
	public static int HealMana(this Player player, int healAmount, bool healOverMax = true)
	{
		int real = 0;
		if ((!healOverMax && player.statMana >= player.statManaMax2) || healAmount <= 0)
		{
			return real;
		}
		real = healAmount;
		if (!healOverMax && player.statManaMax2 < healAmount + player.statMana)
		{
			real = player.statManaMax2 - player.statMana;
		}
		player.statMana += real;
		if (healOverMax && player.statMana > player.statManaMax2)
		{
			player.statMana = player.statManaMax2;
		}
		player.ManaEffect(real);
		return real;
	}
}
