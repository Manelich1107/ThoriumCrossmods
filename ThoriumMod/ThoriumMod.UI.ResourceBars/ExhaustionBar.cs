using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

internal class ExhaustionBar : InterfaceResource
{
	private Asset<Texture2D> sheetAsset;

	public LocalizedText ExhaustedText = ((Mod)ThoriumMod.mod).GetLocalization("UI.ExhaustionBar.Exhausted", (Func<string>)null);

	public const int MAX_EXHAUSTION_FADE_TIME = 35;

	public const int EXHAUSTION_FADE_DELAY = 5;

	private int _penaltyCounter;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/ExhaustionBarSheet", (AssetRequestMode)1));

	public static int ExhaustionFadeTime { get; internal set; }

	public ExhaustionBar()
		: base("ThoriumMod: Thrower Exhaustion Bar", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		ThoriumPlayer thoriumPlayer = Main.LocalPlayer.GetThoriumPlayer();
		if (((ModPlayer)thoriumPlayer).Player.dead)
		{
			ExhaustionFadeTime = 0;
		}
		else if (thoriumPlayer.throwerExhaustion > 0f || thoriumPlayer.throwerExhaustionPenalty)
		{
			ExhaustionFadeTime = 40;
			if (thoriumPlayer.throwerExhaustionPenalty)
			{
				_penaltyCounter++;
			}
		}
		else if (ExhaustionFadeTime > 0)
		{
			ExhaustionFadeTime--;
			_penaltyCounter = 0;
		}
	}

	protected override bool DrawSelf()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || ExhaustionFadeTime == 0)
		{
			return true;
		}
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible)
		{
			return true;
		}
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		float alphaMult = Math.Min((float)ExhaustionFadeTime / 35f, 1f);
		Texture2D texture = SheetAsset.Value;
		Rectangle frame = Utils.Frame(texture, 1, 9, 0, 0, 0, 0);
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
		float fill = thoriumPlayer.throwerExhaustion / (float)thoriumPlayer.throwerExhaustionMax;
		int stage = (thoriumPlayer.throwerExhaustionPenalty ? 5 : ((int)(fill * 5f)));
		float current = 1f;
		frame.Width = (int)((float)(frame.Width - 8) * fill + 8f);
		frame.Y += frame.Height * stage;
		if (stage > 0)
		{
			Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
			current = ((stage != 5) ? ((fill - 0.2f * (float)stage) * 5f) : (((float)Math.Sin((float)_penaltyCounter * 0.5f) + 1f) / 2f));
		}
		frame.Y += frame.Height;
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color * current, 0f, origin, 1f, (SpriteEffects)0, 0f);
		frame.Y = frame.Height * 7;
		frame.Width = texture.Width;
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		if (thoriumPlayer.throwerExhaustionGlow > 0)
		{
			frame.Y = frame.Height * 8;
			Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color * ((float)thoriumPlayer.throwerExhaustionGlow * 0.05f), 0f, origin, 1f, (SpriteEffects)0, 0f);
		}
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible || Main.mouseText || !thoriumPlayer.throwerExhaustionPenalty)
		{
			return true;
		}
		((Rectangle)(ref frame))._002Ector((int)position.X - frame.Width / 2, (int)position.Y - frame.Height / 2, frame.Width, frame.Height);
		if (((Rectangle)(ref frame)).Contains(Main.mouseX, Main.mouseY))
		{
			player.cursorItemIconEnabled = false;
			string text = ((object)ExhaustedText).ToString();
			Main.instance.MouseTextHackZoom(text, 10, (byte)0, (string)null);
			Main.mouseText = true;
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
