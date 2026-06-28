using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.Tracker;

public class WormHoleMirror : ModItem
{
	public override void SetDefaults()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 24;
		((ModItem)this).Item.value = Item.sellPrice(0, 2, 40, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item6;
		((ModItem)this).Item.useTime = 20;
		((ModItem)this).Item.useAnimation = 20;
		((ModItem)this).Item.useStyle = 4;
	}

	public override void UpdateInventory(Player player)
	{
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).whoAmI != Main.myPlayer || !Main.mapFullscreen || !Main.mouseLeft || !Main.mouseLeftRelease)
		{
			return;
		}
		PlayerInput.SetZoom_Unscaled();
		float mapScale = 16f / Main.mapFullscreenScale;
		float mapCenterX = Main.mapFullscreenPos.X * 16f - 10f;
		float num = Main.mapFullscreenPos.Y * 16f - 21f;
		float mouseDeltaX = Main.mouseX - Main.screenWidth / 2;
		float mouseDeltaY = Main.mouseY - Main.screenHeight / 2;
		float cursorOnMapX = mapCenterX + mouseDeltaX * mapScale;
		float cursorOnMapY = num + mouseDeltaY * mapScale;
		Player localPlayer = Main.LocalPlayer;
		if (Main.netMode == 1 && localPlayer.team > 0 && !localPlayer.hostile)
		{
			for (int i = 0; i < 255; i++)
			{
				Player otherPlayer = Main.player[i];
				if (i != Main.myPlayer && ((Entity)otherPlayer).active && !otherPlayer.dead && localPlayer.team == otherPlayer.team && !otherPlayer.hostile)
				{
					float minX = ((Entity)otherPlayer).position.X - 14f * mapScale;
					float minY = ((Entity)otherPlayer).position.Y - 14f * mapScale;
					float maxX = ((Entity)otherPlayer).position.X + 14f * mapScale;
					float maxY = ((Entity)otherPlayer).position.Y + 14f * mapScale;
					if (cursorOnMapX >= minX && cursorOnMapX <= maxX && cursorOnMapY >= minY && cursorOnMapY <= maxY)
					{
						Main.mouseLeftRelease = false;
						Main.mapFullscreen = false;
						localPlayer.UnityTeleport(((Entity)otherPlayer).position);
						PlayerInput.SetZoom_Unscaled();
						return;
					}
				}
			}
		}
		for (int j = 0; j < Main.maxNPCs; j++)
		{
			NPC npc = Main.npc[j];
			if (!((Entity)npc).active || !npc.townNPC)
			{
				continue;
			}
			int headIndex = NPC.TypeToDefaultHeadIndex(npc.type);
			if (headIndex > 0)
			{
				float halfWidth = TextureAssets.NpcHead[headIndex].Value.Width / 2;
				float halfHeight = TextureAssets.NpcHead[headIndex].Value.Height / 2;
				float minX2 = ((Entity)npc).position.X - halfWidth * mapScale;
				float minY2 = ((Entity)npc).position.Y - halfHeight * mapScale;
				float maxX2 = ((Entity)npc).position.X + halfWidth * mapScale;
				float maxY2 = ((Entity)npc).position.Y + halfHeight * mapScale;
				if (cursorOnMapX >= minX2 && cursorOnMapX <= maxX2 && cursorOnMapY >= minY2 && cursorOnMapY <= maxY2)
				{
					Main.mouseLeftRelease = false;
					Main.mapFullscreen = false;
					Main.NewText(Language.GetTextValue("Game.HasTeleportedTo", (object)localPlayer.name, (object)npc.FullName), byte.MaxValue, byte.MaxValue, (byte)0);
					localPlayer.DoSpecialTeleport(((Entity)npc).Top, ThoriumTeleportType.WormholeMirror, broadcast: true);
					break;
				}
			}
		}
		PlayerInput.SetZoom_Unscaled();
	}
}
