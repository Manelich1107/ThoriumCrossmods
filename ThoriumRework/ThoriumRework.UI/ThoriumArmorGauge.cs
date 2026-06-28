using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Rarities;
using ThoriumMod.UI.ResourceBars;

namespace ThoriumRework.UI;

internal class ThoriumArmorGauge : InterfaceResource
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
				result = (sheetAsset = ModContent.Request<Texture2D>("ThoriumRework/UI/ThoriumArmorGauge", (AssetRequestMode)2));
			}
			return result;
		}
	}

	public static int FadeTime { get; internal set; }

	public static int Progress { get; internal set; }

	public ThoriumArmorGauge()
		: base("ThoriumRework: Thorium Armor Gauge", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		if (Main.LocalPlayer.dead || !ModContent.GetInstance<ItemReworksConfig>().ThoriumArmor || Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().thoriumSet < 0)
		{
			FadeTime = 0;
		}
		else if (Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().thoriumSet * 10 != Progress)
		{
			if (Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().thoriumSet < 1)
			{
				Progress = 0;
				FadeTime = 40;
			}
			else
			{
				FadeTime = 80;
			}
		}
		else if (FadeTime > 0)
		{
			FadeTime--;
		}
	}

	protected override bool DrawSelf()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		if (!ModContent.GetInstance<ItemReworksConfig>().ThoriumArmor)
		{
			return false;
		}
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || FadeTime == 0 || Main.ingameOptionsWindow || Main.InGameUI.IsVisible)
		{
			return true;
		}
		int boltCharge = (int)MathHelper.Clamp((float)Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().thoriumSet, 0f, 10f);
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
		if (Progress < boltCharge * 10)
		{
			Progress += Math.Sign(boltCharge * 10 - Progress);
		}
		else if (Progress > boltCharge * 10)
		{
			Progress = 0;
		}
		float fill = (float)Progress / 100f;
		frame.Width = (int)((float)(frame.Width - 8) * fill + 8f);
		frame.Y = frame.Height * ((Progress < boltCharge * 10 || boltCharge >= 10) ? 1 : 2);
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
		string text = boltCharge + " / 10";
		Main.instance.MouseTextHackZoom(text, ModContent.RarityType<DonatorRarity>(), (byte)0, (string)null);
		Main.mouseText = true;
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
