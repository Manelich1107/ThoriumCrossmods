using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Chat;
using ThoriumMod.Utilities;

namespace ThoriumMod.UI.ResourceBars;

public class InformationalIcons : InterfaceResource
{
	public LocalizedText EnduranceText = ((Mod)ThoriumMod.mod).GetLocalization("UI.InformationalIcons.Endurance.Text", (Func<string>)null);

	public LocalizedText EnduranceExtraText = ((Mod)ThoriumMod.mod).GetLocalization("UI.InformationalIcons.Endurance.Extra", (Func<string>)null);

	public LocalizedText HealerHeaderText = ((Mod)ThoriumMod.mod).GetLocalization("UI.InformationalIcons.Healer.Header", (Func<string>)null);

	public LocalizedText HealerText = ((Mod)ThoriumMod.mod).GetLocalization("UI.InformationalIcons.Healer.Text", (Func<string>)null);

	public LocalizedText BardHeaderText = ((Mod)ThoriumMod.mod).GetLocalization("UI.InformationalIcons.Bard.Header", (Func<string>)null);

	public LocalizedText BardText = ((Mod)ThoriumMod.mod).GetLocalization("UI.InformationalIcons.Bard.Text", (Func<string>)null);

	public InformationalIcons()
		: base("ThoriumMod: Informational Icons", (InterfaceScaleType)1)
	{
	}

	public override int GetInsertIndex(List<GameInterfaceLayer> layers)
	{
		return layers.FindIndex((GameInterfaceLayer layer) => layer.Active && layer.Name.Equals("Vanilla: Builder Accessories Bar"));
	}

	protected override bool DrawSelf()
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		if (Main.ingameOptionsWindow || Main.inFancyUI || !Main.playerInventory)
		{
			return true;
		}
		Player player = Main.LocalPlayer;
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		if (ThoriumConfigClient.Instance.ShowDRShieldIcon)
		{
			int totalEndurance = (int)Math.Round(player.endurance * 100f);
			int vaniEndurance = (int)Math.Round((player.endurance - thoriumPlayer.thoriumEndurance) * 100f);
			int thorEndurancePreCap = (int)Math.Round(thoriumPlayer.thoriumEndurancePreCap * 100f);
			int thorEndurance = (int)Math.Round(thoriumPlayer.thoriumEndurance * 100f);
			string iconText = totalEndurance.ToString();
			string mouseText = EnduranceText.Format(new object[3] { totalEndurance, vaniEndurance, thorEndurance });
			if (thorEndurance < thorEndurancePreCap)
			{
				mouseText = mouseText + " " + EnduranceExtraText.Format(new object[1] { thorEndurancePreCap });
			}
			DisplayIconNearEquips(Main.spriteBatch, ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("DamageReduction_Texture", (AssetRequestMode)2).Value, 174, ThoriumConfigClient.Instance.DRShieldOffsetY - 0.87f, iconText, "%", new Vector2(8f, -4f), mouseText);
		}
		if (ThoriumConfigClient.Instance.ShowHealerIcon)
		{
			int totalBonusHealing = thoriumPlayer.healBonus;
			int totalHealStreak = thoriumPlayer.highestHealStreak;
			int totalHealingDone = thoriumPlayer.totalHealingDone;
			int totalMitigatedHealing = thoriumPlayer.totalMitigatedDamage;
			int totalCloseCalls = thoriumPlayer.closeCalls;
			int totalLivesSaved = thoriumPlayer.totalHealingDone / (NPC.downedMechBossAny ? 500 : 400);
			string iconText2 = totalBonusHealing.ToString();
			float alpha = (float)(int)Main.mouseTextColor / 255f;
			string color = Utils.Hex3(new Color(250, 215, 75) * alpha);
			string mouseText2 = $"[c/{color}:{HealerHeaderText}]";
			mouseText2 = mouseText2 + "\n" + HealerText.Format(new object[6] { totalBonusHealing, totalHealStreak, totalHealingDone, totalMitigatedHealing, totalLivesSaved, totalCloseCalls });
			DisplayIconNearEquips(Main.spriteBatch, ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("HealerIcon_Texture", (AssetRequestMode)2).Value, 106, ThoriumConfigClient.Instance.HealerIconOffsetY - 0.78f, iconText2, "", new Vector2(0f, -6f), mouseText2);
		}
		if (ThoriumConfigClient.Instance.ShowBardIcon)
		{
			int totalEmpowerTime = thoriumPlayer.bardBuffDuration / 60;
			float totalDurationX = thoriumPlayer.bardBuffDurationXDisplay * 100f;
			int totalInspiration = thoriumPlayer.bardResourceMax;
			int totalInspiration2 = thoriumPlayer.bardResourceMax2 - thoriumPlayer.bardResourceMax;
			int totalTimedHits = thoriumPlayer.bardTimedHits;
			string currentPotentialInspiration = " / 20";
			currentPotentialInspiration = (Main.hardMode ? " / 30" : currentPotentialInspiration);
			currentPotentialInspiration = (NPC.downedPlantBoss ? " / 40" : currentPotentialInspiration);
			string iconText3 = totalEmpowerTime.ToString();
			float alpha2 = (float)(int)Main.mouseTextColor / 255f;
			string color2 = Utils.Hex3(new Color(70, 255, 165) * alpha2);
			string mouseText3 = $"[c/{color2}:{BardHeaderText}]";
			mouseText3 = mouseText3 + "\n" + BardText.Format(new object[5]
			{
				totalEmpowerTime,
				totalDurationX,
				totalInspiration + currentPotentialInspiration,
				totalInspiration2,
				totalTimedHits
			});
			DisplayIconNearEquips(Main.spriteBatch, ((Mod)ThoriumMod.mod).Assets.Request<Texture2D>("BardIcon_Texture", (AssetRequestMode)2).Value, 140, ThoriumConfigClient.Instance.BardIconOffsetY - 0.7f, iconText3, " sec", new Vector2(30f, -2f), mouseText3);
		}
		return true;
	}

	private static void DisplayIconNearEquips(SpriteBatch spriteBatch, Texture2D tex, int yOffDefault, float yOffFactor, string iconText, string iconTextSuf, Vector2 iconTextOffset, string mouseText)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		if (Main.EquipPage != 0)
		{
			return;
		}
		Player player = Main.LocalPlayer;
		int mH = 0;
		if (Main.mapEnabled)
		{
			if (!Main.mapFullscreen && Main.mapStyle == 1)
			{
				mH = 256;
			}
			if (mH + 600 > Main.screenHeight)
			{
				mH = Main.screenHeight - 600;
			}
		}
		int slot = 6;
		int x = Main.screenWidth - 64 - 28;
		float inventoryScale = 0.85f;
		int y = mH + (int)((float)yOffDefault + (float)(slot * 56) * inventoryScale);
		Vector2 size = Utils.Size(tex);
		Vector2 drawPos = default(Vector2);
		((Vector2)(ref drawPos))._002Ector((float)(x - 10 - 47 - 47 - 14), (float)y + (float)TextureAssets.InventoryBack.Value.Height * 0.5f);
		float offsetY = yOffFactor * (float)Main.screenHeight;
		drawPos.Y += offsetY;
		drawPos.X = Utils.Clamp<float>(drawPos.X, size.X / 2f, (float)Main.screenWidth - size.X / 2f);
		drawPos.Y = Utils.Clamp<float>(drawPos.Y, size.Y / 2f, (float)Main.screenHeight - size.Y / 2f);
		spriteBatch.Draw(tex, drawPos, (Rectangle?)null, Color.White, 0f, size / 2f, inventoryScale, (SpriteEffects)0, 0f);
		DynamicSpriteFont font = FontAssets.MouseText.Value;
		Vector2 stringLength = font.MeasureString(iconText);
		stringLength += iconTextOffset;
		ChatManager.DrawColorCodedStringWithShadow(spriteBatch, font, iconText + iconTextSuf, drawPos - stringLength * 0.5f * inventoryScale, Color.White, 0f, Vector2.Zero, new Vector2(inventoryScale), -1f, 2f);
		Rectangle val = Utils.CenteredRectangle(drawPos, size);
		if (((Rectangle)(ref val)).Contains(new Point(Main.mouseX, Main.mouseY)))
		{
			player.mouseInterface = true;
			if (!string.IsNullOrEmpty(mouseText))
			{
				Main.hoverItemName = mouseText;
			}
		}
	}
}
