using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

internal class FamiliarGauge : InterfaceResource
{
	private Asset<Texture2D> sheetAsset;

	public Asset<Texture2D> SheetAsset => sheetAsset ?? (sheetAsset = ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("UI/ResourceBars/FamiliarGauge_Sheet", (AssetRequestMode)1));

	public FamiliarGauge()
		: base("ThoriumMod: Familiar Gauge", (InterfaceScaleType)1)
	{
	}

	protected override bool DrawSelf()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		Player player = Main.LocalPlayer;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		Projectile familiar;
		bool anyFamiliarSummoned = thoriumPlayer.TryGetFamiliar(out familiar);
		if (player.dead || player.ghost || !thoriumPlayer.itemFamiliarDisplay || !anyFamiliarSummoned)
		{
			return true;
		}
		Texture2D texture = SheetAsset.Value;
		Rectangle frame = Utils.Frame(texture, 1, 7, 0, 0, 0, 0);
		Vector2 origin = Utils.Size(frame) / 2f;
		Vector2 position = Utils.Floor(((Entity)player).Bottom + new Vector2(0f, 30f + player.gfxOffY));
		Color color = Color.White * 0f;
		if (ThoriumCacheHandler.FamiliarItemIDCache.Contains(player.HeldItem.type))
		{
			color = Color.White * thoriumPlayer.itemFamiliarFade;
		}
		if (Main.playerInventory && Main.screenHeight < 1000 && (player.breath < player.breathMax || player.lavaTime < player.lavaMax))
		{
			position.Y += 20 + 20 * ((player.breathMax - 1) / 200 + 1);
		}
		position = Vector2.Transform(position - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix) / Main.UIScale;
		frame.Y = 0;
		if (thoriumPlayer.GetFamiliarRally(out var position2))
		{
			frame.Y = frame.Height;
		}
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		frame.Y = frame.Height * (int)(thoriumPlayer.itemFamiliarStage + 3);
		if (!thoriumPlayer.GetFamiliarRally(out position2) && thoriumPlayer.itemFamiliarStage == FamiliarStage.Rally)
		{
			frame.Y = frame.Height * 2;
		}
		Main.spriteBatch.Draw(texture, position, (Rectangle?)frame, color, 0f, origin, 1f, (SpriteEffects)0, 0f);
		if (Main.ingameOptionsWindow || Main.InGameUI.IsVisible || Main.mouseText)
		{
			return true;
		}
		if (thoriumPlayer.itemFamiliarFade > 0.1f)
		{
			((Rectangle)(ref frame))._002Ector((int)position.X - frame.Width / 2, (int)position.Y - frame.Height / 2, frame.Width, frame.Height);
			if (((Rectangle)(ref frame)).Contains(Main.mouseX, Main.mouseY))
			{
				int stageWidth = frame.Width / 4;
				int num = -(int)((position.X - (float)(frame.Width / 2) - (float)Main.mouseX) / (float)stageWidth);
				player.cursorItemIconEnabled = false;
				_ = thoriumPlayer.itemFamiliarStage;
				int num2 = ((num == (int)thoriumPlayer.itemFamiliarStage) ? 6 : 0);
				int rarity = num2;
				FamiliarStage check = (FamiliarStage)num;
				Main.instance.MouseTextHackZoom(((object)ThoriumLocalization.GetEnumText(check)).ToString(), rarity, (byte)0, (string)null);
				Main.mouseText = true;
			}
		}
		return true;
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Ingame Options"));
	}
}
