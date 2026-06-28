using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;
using ThoriumMod.NPCs;
using ThoriumMod.Tiles;

namespace ThoriumMod.UI;

internal class TrackerUIPlayer : ModPlayer
{
	public override void ProcessTriggers(TriggersSet triggersSet)
	{
		TrackerUI trackerUI = ThoriumUISystem.TrackerUI;
		if (((ModPlayer)this).Player.controlInv && ((ModPlayer)this).Player.releaseInventory && trackerUI.Visible)
		{
			trackerUI.ToggleUI(ThoriumUISystem._trackerUserInterface);
		}
	}

	public override void PreUpdate()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)((ModPlayer)this).Player).whoAmI != Main.myPlayer)
		{
			return;
		}
		TrackerUI trackerUI = ThoriumUISystem.TrackerUI;
		if (!trackerUI.Visible)
		{
			return;
		}
		Rectangle interactRect = Utils.CenteredRectangle(((Entity)((ModPlayer)this).Player).Center, new Vector2((float)Player.tileRangeX, (float)Player.tileRangeY) * 16f * 2f);
		if (((ModPlayer)this).Player.talkNPC >= 0)
		{
			NPC npc = Main.npc[((ModPlayer)this).Player.talkNPC];
			if (npc != null && npc.type == ModContent.NPCType<Tracker>())
			{
				Rectangle target = ((Entity)npc).Hitbox;
				if (!((Rectangle)(ref interactRect)).Intersects(target) || ((ModPlayer)this).Player.chest != -1 || !((Entity)npc).active)
				{
					trackerUI.ToggleUI(ThoriumUISystem._trackerUserInterface);
				}
				return;
			}
		}
		Rectangle tileRect = default(Rectangle);
		((Rectangle)(ref tileRect))._002Ector(interactRect.X / 16, interactRect.Y / 16, interactRect.Width / 16, interactRect.Height / 16);
		if (Main.GameUpdateCount % 3 == 0)
		{
			return;
		}
		bool hasTile = false;
		int type = ModContent.TileType<TrackerBoardTile>();
		for (int j = tileRect.Y; j <= tileRect.Y + tileRect.Height; j++)
		{
			for (int i = tileRect.X; i <= tileRect.X + tileRect.Width; i++)
			{
				if (WorldGen.InWorld(i, j, 0))
				{
					Tile tile = Framing.GetTileSafely(i, j);
					if (((Tile)(ref tile)).HasTile && ((Tile)(ref tile)).TileType == type)
					{
						hasTile = true;
						break;
					}
				}
			}
		}
		if (!hasTile)
		{
			trackerUI.ToggleUI(ThoriumUISystem._trackerUserInterface);
		}
	}
}
