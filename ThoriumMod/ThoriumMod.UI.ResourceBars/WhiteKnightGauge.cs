using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

internal class WhiteKnightGauge : InterfaceResource
{
	private Asset<Texture2D> sheetAsset;

	public const int MAX_FADE_TIME = 35;

	public const int FADE_DELAY = 5;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/WhiteKnightGauge_Sheet", (AssetRequestMode)1));

	public static int FadeTime { get; internal set; }

	public WhiteKnightGauge()
		: base("ThoriumMod: White Knight Gauge", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		ThoriumPlayer thoriumPlayer = Main.LocalPlayer.GetThoriumPlayer();
		if (((ModPlayer)thoriumPlayer).Player.dead)
		{
			FadeTime = 0;
		}
		else if (thoriumPlayer.setWhiteKnightValue > 0 && thoriumPlayer.setWhiteKnightTimer > 0)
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
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || FadeTime == 0)
		{
			return true;
		}
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible)
		{
			return true;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		float alphaMult = Math.Min((float)FadeTime / 35f, 1f);
		Texture2D texture = SheetAsset.Value;
		Rectangle frame = Utils.Frame(texture, 1, 4, 0, 0, 0, 0);
		Vector2 origin = Utils.Size(frame) / 2f;
		Vector2 position = Utils.Floor(((Entity)player).Bottom + new Vector2(0f, (float)(14 + InterfaceResource.ThoriumGaugeOffset) + player.gfxOffY));
		Color color = Color.White * alphaMult;
		InterfaceResource.IncreaseThoriumGaugeOffset();
		if (Main.playerInventory && Main.screenHeight < 1000 && (player.breath < player.breathMax || player.lavaTime < player.lavaMax))
		{
			position.Y += 20 + 20 * ((player.breathMax - 1) / 200 + 1);
		}
		position = Vector2.Transform(position - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix) / Main.UIScale;
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		float fill = (float)thoriumPlayer.setWhiteKnightValue / (float)(player.statManaMax2 * 2);
		frame.Width = (int)((float)(frame.Width - 8) * fill + 8f);
		frame.Y = frame.Height;
		frame.Y = frame.Height * 2;
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, Color.Lerp(Color.White, Main.DiscoColor, 0.4f) * 1f * alphaMult, 0f, origin, 1f, (SpriteEffects)0, 0f);
		frame.Y = frame.Height * 3;
		frame.Width = texture.Width;
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible || Main.mouseText)
		{
			return true;
		}
		((Rectangle)(ref frame))._002Ector((int)position.X - frame.Width / 2, (int)position.Y - frame.Height / 2, frame.Width, frame.Height);
		if (((Rectangle)(ref frame)).Contains(Main.mouseX, Main.mouseY))
		{
			player.cursorItemIconEnabled = false;
			string text = thoriumPlayer.setWhiteKnightValue + " / " + player.statManaMax2 * 2;
			Main.instance.MouseTextHackZoom(text, 0, (byte)0, (string)null);
			Main.mouseText = true;
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
