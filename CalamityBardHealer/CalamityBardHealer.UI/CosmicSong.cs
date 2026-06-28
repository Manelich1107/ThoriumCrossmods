using System;
using System.Collections.Generic;
using CalamityBardHealer.Items;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.UI.ResourceBars;

namespace CalamityBardHealer.UI;

internal class CosmicSong : InterfaceResource
{
	private Asset<Texture2D> sheetAsset;

	public const int MAX_FADE_TIME = 35;

	public const int FADE_DELAY = 5;

	public Asset<Texture2D> SheetAsset
	{
		get
		{
			Asset<Texture2D> result;
			if ((result = sheetAsset) == null)
			{
				result = (sheetAsset = ModContent.Request<Texture2D>("CalamityBardHealer/UI/CosmicSong", (AssetRequestMode)2));
			}
			return result;
		}
	}

	public static int FadeTime { get; internal set; }

	public CosmicSong()
		: base("CalamityBardHealer: Song of the Cosmos", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		if (Main.LocalPlayer.dead)
		{
			FadeTime = 0;
		}
		else if (Main.LocalPlayer.HeldItem.ModItem is SongoftheCosmos { charge: >0 })
		{
			FadeTime = 40;
		}
		else if (FadeTime > 0)
		{
			FadeTime--;
		}
	}

	protected override bool DrawSelf()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || FadeTime == 0 || Main.ingameOptionsWindow || Main.InGameUI.IsVisible)
		{
			return true;
		}
		int charge = 0;
		if (!(player.HeldItem.ModItem is SongoftheCosmos { charge: var charge2 }))
		{
			return true;
		}
		if (charge2 > 1000)
		{
			charge2 = 1000;
		}
		float alphaMult = Math.Min((float)FadeTime / 35f, 1f);
		Texture2D texture = SheetAsset.Value;
		Rectangle frame = Utils.Frame(texture, 1, 4, 0, 0, 0, 0);
		Vector2 origin = Utils.Size(frame) / 2f;
		Vector2 position = Utils.Floor(((Entity)player).Bottom + new Vector2(0f, (float)(14 + InterfaceResource.ThoriumGaugeOffset) + player.gfxOffY));
		Color color = Color.White * alphaMult;
		InterfaceResource.IncreaseThoriumGaugeOffset(26);
		if (Main.playerInventory && Main.screenHeight < 1000 && (player.breath < player.breathMax || player.lavaTime < player.lavaMax))
		{
			position.Y += 20 + 20 * ((player.breathMax - 1) / 200 + 1);
		}
		position = Vector2.Transform(position - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix) / Main.UIScale;
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		float fill = (float)charge2 / 1000f;
		frame.Width = (int)((float)(frame.Width - 8) * fill + 8f);
		frame.Y = frame.Height * ((charge2 >= 1000) ? 1 : 2);
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		frame.Y = frame.Height * 3;
		frame.Width = texture.Width;
		Main.spriteBatch.Draw(texture, position - new Vector2(6f, 0f), (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible || Main.mouseText)
		{
			return true;
		}
		((Rectangle)(ref frame))._002Ector((int)position.X - frame.Width / 2, (int)position.Y - frame.Height / 2, frame.Width, frame.Height);
		if (!((Rectangle)(ref frame)).Contains(Main.mouseX, Main.mouseY))
		{
			return true;
		}
		player.cursorItemIconEnabled = false;
		string text = charge2 + " / 1000";
		Main.instance.MouseTextHackZoom(text, -12, (byte)0, (string)null);
		Main.mouseText = true;
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
