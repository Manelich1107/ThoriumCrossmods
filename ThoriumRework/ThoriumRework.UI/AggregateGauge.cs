using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod;
using ThoriumMod.Items;
using ThoriumMod.UI.ResourceBars;

namespace ThoriumRework.UI;

internal class AggregateGauge : InterfaceResource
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
				result = (sheetAsset = ModContent.Request<Texture2D>("ThoriumRework/UI/AggregateGauge", (AssetRequestMode)2));
			}
			return result;
		}
	}

	public static int FadeTime { get; internal set; }

	public static int Progress { get; internal set; }

	public AggregateGauge()
		: base("ThoriumRework: Aggregate Gauge", (InterfaceScaleType)1)
	{
	}

	public override void Update(GameTime gameTime)
	{
		if (Main.LocalPlayer.dead || !ModContent.GetInstance<CompatConfig>().extraItems)
		{
			FadeTime = 0;
			return;
		}
		if (Progress > 0 || (Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().contract && Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().aggregate > 0))
		{
			if (!Main.LocalPlayer.HeldItem.CountsAsClass((DamageClass)(object)ThoriumDamageBase<HealerDamage>.Instance))
			{
				ModItem modItem = Main.LocalPlayer.HeldItem.ModItem;
				ThoriumItem t = (ThoriumItem)(object)((modItem is ThoriumItem) ? modItem : null);
				if (t == null || !t.isHealer)
				{
					goto IL_0088;
				}
			}
			FadeTime = 40;
			return;
		}
		goto IL_0088;
		IL_0088:
		if (FadeTime > 0)
		{
			FadeTime--;
		}
	}

	protected override bool DrawSelf()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		if (!ModContent.GetInstance<CompatConfig>().extraItems)
		{
			return false;
		}
		Player player = Main.LocalPlayer;
		if (player.dead || player.ghost || FadeTime == 0 || Main.ingameOptionsWindow || Main.InGameUI.IsVisible)
		{
			return true;
		}
		int aggregateCharge = 0;
		if (Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().contract)
		{
			aggregateCharge = (int)MathHelper.Clamp((float)Main.LocalPlayer.GetModPlayer<ThoriumPlayer>().aggregate, 0f, 10f);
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
			if (Progress != aggregateCharge * 10)
			{
				Progress += Math.Sign(aggregateCharge * 10 - Progress);
			}
			float fill = (float)Progress / 100f;
			frame.Width = (int)((float)(frame.Width - 8) * fill + 8f);
			frame.Y = frame.Height * ((Progress < aggregateCharge * 10) ? 1 : 2);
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
			string text = aggregateCharge + " / 10";
			Main.instance.MouseTextHackZoom(text, 2, (byte)0, (string)null);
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
