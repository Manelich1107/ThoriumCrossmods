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

internal class HellfireMinigunGauge : InterfaceResource
{
	private Asset<Texture2D> sheetAsset;

	public LocalizedText OverloadedText = ((Mod)ThoriumMod.mod).GetLocalization("UI.HellfireMinigunGauge.Overloaded", (Func<string>)null);

	public const int MAX_FADE_TIME = 35;

	public const int FADE_DELAY = 5;

	private int _delay;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/HellfireMinigunGauge_Sheet", (AssetRequestMode)1));

	public static int FadeTime { get; internal set; }

	public HellfireMinigunGauge()
		: base("ThoriumMod: Hellfire Minigun Gauge", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		ThoriumPlayer thoriumPlayer = Main.LocalPlayer.GetThoriumPlayer();
		if (((ModPlayer)thoriumPlayer).Player.dead)
		{
			FadeTime = 0;
		}
		else if (thoriumPlayer.hellfireEnergy > 0 || thoriumPlayer.hellfireEnergyOverload)
		{
			FadeTime = 40;
			if (thoriumPlayer.hellfireEnergyOverload)
			{
				_delay++;
			}
		}
		else if (FadeTime > 0)
		{
			FadeTime--;
			_delay = 0;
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
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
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
		float fill = (float)thoriumPlayer.hellfireEnergy / 100f;
		frame.Width = (int)((float)(frame.Width - 8) * fill + 8f);
		frame.Y = frame.Height;
		if (thoriumPlayer.hellfireEnergyOverload)
		{
			frame.Y = frame.Height * 2;
			Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		}
		else
		{
			Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		}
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
			string text = ((object)OverloadedText).ToString();
			if (!thoriumPlayer.hellfireEnergyOverload)
			{
				text = thoriumPlayer.hellfireEnergy + " / 100";
				Main.instance.MouseTextHackZoom(text, 3, (byte)0, (string)null);
			}
			else
			{
				Main.instance.MouseTextHackZoom(text, 10, (byte)0, (string)null);
			}
			Main.mouseText = true;
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
