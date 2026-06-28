using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.UI.ResourceBars;
using ThoriumRework.Items;

namespace ThoriumRework.UI;

internal class RedCrescentGauge : InterfaceResource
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
				result = (sheetAsset = ModContent.Request<Texture2D>("ThoriumRework/UI/RedCrescentGauge", (AssetRequestMode)2));
			}
			return result;
		}
	}

	public static int FadeTime { get; internal set; }

	public RedCrescentGauge()
		: base("ThoriumRework: Red Crescent Gauge", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		if (Main.LocalPlayer.dead || !ModContent.GetInstance<CompatConfig>().masterDrops)
		{
			FadeTime = 0;
		}
		else if (Main.LocalPlayer.HeldItem.ModItem is RedCresent { bloodSiphon: >0 })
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
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		if (!ModContent.GetInstance<CompatConfig>().masterDrops)
		{
			return false;
		}
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || FadeTime == 0 || Main.ingameOptionsWindow || Main.InGameUI.IsVisible)
		{
			return true;
		}
		int bloodSiphon = 0;
		if (player.HeldItem.ModItem is RedCresent rc)
		{
			bloodSiphon = (int)MathHelper.Clamp((float)rc.bloodSiphon, 0f, 100f);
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
			float fill = (float)bloodSiphon / 100f;
			frame.Width = (int)((float)(frame.Width - 8) * fill + 8f);
			frame.Y = frame.Height * ((player.altFunctionUse == 2) ? 1 : 2);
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
			string text = bloodSiphon + " / 100";
			Main.instance.MouseTextHackZoom(text, 4, (byte)0, (string)null);
			Main.mouseText = true;
			return true;
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
