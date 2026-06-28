using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Achievements;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Geode;

public class GeodeSetGlobalTile : GlobalTile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_PickTile _003C0_003E__Player_PickTile;

		public static hook_AddDamage _003C1_003E__HitTile_AddDamage;
	}

	private static bool currentlyVeinmining;

	private static int miningOreCount;

	public const int VeinSizeLimit = 200;

	private static bool MiningOreWithGeodeSet => miningOreCount > 0;

	public override void Load()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__Player_PickTile;
		if (obj == null)
		{
			hook_PickTile val = Player_PickTile;
			_003C_003EO._003C0_003E__Player_PickTile = val;
			obj = (object)val;
		}
		On_Player.PickTile += (hook_PickTile)obj;
		object obj2 = _003C_003EO._003C1_003E__HitTile_AddDamage;
		if (obj2 == null)
		{
			hook_AddDamage val2 = HitTile_AddDamage;
			_003C_003EO._003C1_003E__HitTile_AddDamage = val2;
			obj2 = (object)val2;
		}
		On_HitTile.AddDamage += (hook_AddDamage)obj2;
	}

	private static int HitTile_AddDamage(orig_AddDamage orig, HitTile self, int tileId, int damageAmount, bool updateAmount)
	{
		if (MiningOreWithGeodeSet && damageAmount > 0)
		{
			int count = miningOreCount;
			float scale = 1f - (float)count / 50f;
			damageAmount = Math.Clamp((int)((float)(damageAmount / 4) * scale), 4, 99);
		}
		return orig.Invoke(self, tileId, damageAmount, updateAmount);
	}

	private static void Player_PickTile(orig_PickTile orig, Player self, int x, int y, int pickPower)
	{
		try
		{
			HandleKickstartSequence(self, x, y);
		}
		finally
		{
			orig.Invoke(self, x, y, pickPower);
			miningOreCount = 0;
		}
	}

	private static void HandleKickstartSequence(Player player, int x, int y)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		miningOreCount = 0;
		if (Main.myPlayer != ((Entity)player).whoAmI || player.HeldItem.pick <= 0 || !WorldGen.InWorld(x, y, 0))
		{
			return;
		}
		Tile tile = Framing.GetTileSafely(x, y);
		if (((Tile)(ref tile)).HasTile && (Sets.Ore[((Tile)(ref tile)).TileType] || ThoriumCacheHandler.GemStoneTiles.Contains(((Tile)(ref tile)).TileType)) && player.GetThoriumPlayer().setGeode)
		{
			MiscHelper.GetClusterPositions(new Point(x, y), 200, out var count);
			if (count > 1)
			{
				miningOreCount = count;
			}
		}
	}

	public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (fail || currentlyVeinmining || !MiningOreWithGeodeSet || Main.netMode == 2)
		{
			return;
		}
		try
		{
			currentlyVeinmining = true;
			int count;
			foreach (Point clusterPosition in MiscHelper.GetClusterPositions(new Point(i, j), 200, out count))
			{
				int x = clusterPosition.X;
				int y = clusterPosition.Y;
				if (x == i && y == j)
				{
					continue;
				}
				Tile val = ((Tilemap)(ref Main.tile))[x, y];
				bool was = ((Tile)(ref val)).HasTile;
				WorldGen.KillTile(x, y, false, false, false);
				if (!Main.dedServ && was)
				{
					val = ((Tilemap)(ref Main.tile))[x, y];
					if (!((Tile)(ref val)).HasTile)
					{
						AchievementsHelper.HandleMining();
					}
				}
				if (Main.netMode == 1)
				{
					NetMessage.SendData(17, -1, -1, (NetworkText)null, 0, (float)x, (float)y, 0f, 0, 0, 0);
				}
			}
		}
		finally
		{
			currentlyVeinmining = false;
		}
	}
}
