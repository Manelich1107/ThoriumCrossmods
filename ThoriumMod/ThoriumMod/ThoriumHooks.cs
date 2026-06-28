using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.NPCs.BossBuriedChampion;
using ThoriumMod.Walls;

namespace ThoriumMod;

public class ThoriumHooks : ModSystem
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_ApplyDamageToNPC _003C0_003E__On_Player_ApplyDamageToNPC;

		public static hook_TeleportationPotion _003C1_003E__On_Player_TeleportationPotion;

		public static hook_CheckForGoodTeleportationSpot _003C2_003E__On_Player_CheckForGoodTeleportationSpot;

		public static hook_DoesHoverIgnoresFatigue _003C3_003E__On_MountOnDoesHoverIgnoresFatigue;
	}

	private static bool RunningTeleportationPotion;

	public override void OnModLoad()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		object obj = _003C_003EO._003C0_003E__On_Player_ApplyDamageToNPC;
		if (obj == null)
		{
			hook_ApplyDamageToNPC val = On_Player_ApplyDamageToNPC;
			_003C_003EO._003C0_003E__On_Player_ApplyDamageToNPC = val;
			obj = (object)val;
		}
		On_Player.ApplyDamageToNPC += (hook_ApplyDamageToNPC)obj;
		object obj2 = _003C_003EO._003C1_003E__On_Player_TeleportationPotion;
		if (obj2 == null)
		{
			hook_TeleportationPotion val2 = On_Player_TeleportationPotion;
			_003C_003EO._003C1_003E__On_Player_TeleportationPotion = val2;
			obj2 = (object)val2;
		}
		On_Player.TeleportationPotion += (hook_TeleportationPotion)obj2;
		object obj3 = _003C_003EO._003C2_003E__On_Player_CheckForGoodTeleportationSpot;
		if (obj3 == null)
		{
			hook_CheckForGoodTeleportationSpot val3 = On_Player_CheckForGoodTeleportationSpot;
			_003C_003EO._003C2_003E__On_Player_CheckForGoodTeleportationSpot = val3;
			obj3 = (object)val3;
		}
		On_Player.CheckForGoodTeleportationSpot += (hook_CheckForGoodTeleportationSpot)obj3;
		object obj4 = _003C_003EO._003C3_003E__On_MountOnDoesHoverIgnoresFatigue;
		if (obj4 == null)
		{
			hook_DoesHoverIgnoresFatigue val4 = On_MountOnDoesHoverIgnoresFatigue;
			_003C_003EO._003C3_003E__On_MountOnDoesHoverIgnoresFatigue = val4;
			obj4 = (object)val4;
		}
		On_Mount.DoesHoverIgnoresFatigue += (hook_DoesHoverIgnoresFatigue)obj4;
	}

	private static bool On_MountOnDoesHoverIgnoresFatigue(orig_DoesHoverIgnoresFatigue orig, Mount self)
	{
		bool ret = orig.Invoke(self);
		return ThoriumCacheHandler.InfiniteFlightMountIDCache.Contains(self.Type) || ret;
	}

	private static Vector2 On_Player_CheckForGoodTeleportationSpot(orig_CheckForGoodTeleportationSpot orig, Player self, ref bool canSpawn, int teleportStartX, int teleportRangeX, int teleportStartY, int teleportRangeY, RandomTeleportationAttemptSettings settings)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Vector2 vector = orig.Invoke(self, ref canSpawn, teleportStartX, teleportRangeX, teleportStartY, teleportRangeY, settings);
		if (RunningTeleportationPotion && !NPC.downedBoss2)
		{
			int maxAttempts = 10;
			int attempts = 0;
			while ((attempts < maxAttempts) & canSpawn)
			{
				attempts++;
				Point coords = Utils.ToTileCoordinates(vector);
				Tile tile = ((Tilemap)(ref Main.tile))[coords];
				if (((Tile)(ref tile)).WallType != ModContent.WallType<MarineWall>())
				{
					break;
				}
				canSpawn = false;
				vector = orig.Invoke(self, ref canSpawn, teleportStartX, teleportRangeX, teleportStartY, teleportRangeY, settings);
			}
		}
		return vector;
	}

	private static void On_Player_TeleportationPotion(orig_TeleportationPotion orig, Player self)
	{
		try
		{
			RunningTeleportationPotion = true;
			orig.Invoke(self);
		}
		finally
		{
			RunningTeleportationPotion = false;
		}
	}

	private static void On_Player_ApplyDamageToNPC(orig_ApplyDamageToNPC orig, Player self, NPC npc, int damage, float knockback, int direction, bool crit, DamageClass damageType, bool damageVariation)
	{
		if (!FallenChampion1.IsFallenChampion.Contains(npc.type))
		{
			orig.Invoke(self, npc, damage, knockback, direction, crit, damageType, damageVariation);
		}
	}
}
