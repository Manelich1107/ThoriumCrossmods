using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using SpookyBardHealer.Items;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.UI.ResourceBars;

namespace SpookyBardHealer.UI;

internal class ScreamWhistleGauge : InterfaceResource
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
				result = (sheetAsset = ModContent.Request<Texture2D>("SpookyBardHealer/UI/ScreamWhistleGauge", (AssetRequestMode)2));
			}
			return result;
		}
	}

	public static int FadeTime { get; internal set; }

	public ScreamWhistleGauge()
		: base("SpookyBardHealer: Scream Whistle Gauge", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		if (Main.LocalPlayer.HeldItem.ModItem is ScreamWhistle { empowerTime: >0 })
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
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		if (player.HeldItem.type != ModContent.ItemType<ScreamWhistle>() || player.dead || player.ghost || FadeTime == 0)
		{
			return true;
		}
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible)
		{
			return true;
		}
		int empowerTime = 0;
		bool empowered = false;
		if (player.HeldItem.ModItem is ScreamWhistle sw)
		{
			empowerTime = sw.empowerTime;
			empowered = sw.empowered;
		}
		if (empowerTime > 600)
		{
			empowerTime = 600;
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
		float fill = (float)empowerTime / 600f;
		frame.Width = (int)((float)(frame.Width - 8) * fill + 8f);
		frame.Y = frame.Height * (empowered ? 1 : 2);
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		frame.Y = frame.Height * 3;
		frame.Width = texture.Width;
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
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
		string text = empowerTime + " / 600";
		Main.instance.MouseTextHackZoom(text, 8, (byte)0, (string)null);
		Main.mouseText = true;
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
