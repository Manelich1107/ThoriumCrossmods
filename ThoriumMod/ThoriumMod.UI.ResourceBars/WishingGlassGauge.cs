using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

internal class WishingGlassGauge : InterfaceResource
{
	private Asset<Texture2D> sheetAsset;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/WishingGlassGauge_Sheet", (AssetRequestMode)1));

	public WishingGlassGauge()
		: base("ThoriumMod: Wishing Glass Gauge", (InterfaceScaleType)1)
	{
	}

	protected override bool DrawSelf()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (player.dead || player.ghost)
		{
			return true;
		}
		Texture2D texture = SheetAsset.Value;
		Rectangle frame = Utils.Frame(texture, 3, 8, 0, 0, 0, 0);
		Vector2 origin = Utils.Size(frame) / 2f;
		Vector2 position = thoriumPlayer.itemWishingGlassPosition;
		Color color = Color.White * ((float)thoriumPlayer.itemWishingGlassScale / 60f);
		int maxAmount = 8;
		Vector2 rotVec = default(Vector2);
		Rectangle hoverSpot = default(Rectangle);
		for (int currentButton = 0; currentButton < maxAmount; currentButton++)
		{
			frame.X = 0;
			frame.Y = 0;
			((Vector2)(ref rotVec))._002Ector(0f, (float)thoriumPlayer.itemWishingGlassScale);
			Vector2 currentButtonPosition = position + Utils.RotatedBy(rotVec, (double)((float)currentButton * ((float)Math.PI * 2f / (float)maxAmount)), default(Vector2));
			Main.spriteBatch.Draw(texture, currentButtonPosition, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			frame.X = frame.Width;
			frame.Y = frame.Height * (int)ButtonToChoice(currentButton);
			Main.spriteBatch.Draw(texture, currentButtonPosition, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			((Rectangle)(ref hoverSpot))._002Ector((int)currentButtonPosition.X - frame.Width / 2, (int)currentButtonPosition.Y - frame.Height / 2, frame.Width, frame.Height);
			if (((Rectangle)(ref hoverSpot)).Contains(Main.mouseX, Main.mouseY) && thoriumPlayer.itemWishingGlassDisplay && thoriumPlayer.itemWishingGlassScale >= 60)
			{
				thoriumPlayer.itemWishingGlassHovering = true;
				bool changeColor = false;
				WishingGlassChoice choice = (WishingGlassChoice)(frame.Y / frame.Height);
				string text = ((object)ThoriumLocalization.GetEnumText(choice)).ToString();
				if (Main.mouseLeft && Main.mouseLeftRelease)
				{
					bool wasSelected = thoriumPlayer.itemWishingGlassChoice == choice;
					thoriumPlayer.itemWishingGlassChoice = (wasSelected ? WishingGlassChoice.None : choice);
					SoundStyle val = (wasSelected ? SoundID.MenuTick : SoundID.Item129);
					SoundEngine.PlaySound(ref val, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
					thoriumPlayer.itemWishingGlassDisplay = wasSelected;
				}
				if (!changeColor)
				{
					frame.X = 0;
					frame.Y = frame.Height;
					Main.spriteBatch.Draw(texture, currentButtonPosition, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
				}
				player.cursorItemIconEnabled = false;
				Main.instance.MouseTextHackZoom(text, changeColor ? 4 : 0, (byte)0, (string)null);
				Main.mouseText = true;
			}
			if (ButtonToChoice(currentButton) == thoriumPlayer.itemWishingGlassChoice)
			{
				frame.X = 0;
				frame.Y = frame.Height * 2;
				Main.spriteBatch.Draw(texture, currentButtonPosition, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			}
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}

	public static WishingGlassChoice ButtonToChoice(int button)
	{
		return button switch
		{
			0 => WishingGlassChoice.Random, 
			1 => WishingGlassChoice.Underworld, 
			2 => WishingGlassChoice.Dungeon, 
			3 => WishingGlassChoice.Spawn, 
			4 => WishingGlassChoice.Home, 
			5 => WishingGlassChoice.Beach, 
			6 => WishingGlassChoice.Temple, 
			7 => WishingGlassChoice.DeathLocation, 
			_ => WishingGlassChoice.Spawn, 
		};
	}
}
