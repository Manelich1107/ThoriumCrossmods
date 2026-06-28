using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class CaptureTheGemLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.CaptureTheGem);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		ThoriumPlayer modPlayer = drawPlayer.GetThoriumPlayer();
		if (drawPlayer.dead || drawInfo.shadow != 0f || BitsByte.op_Implicit(modPlayer.hasLargeGems) == 0)
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		ThoriumPlayer thoriumPlayer = drawPlayer.GetThoriumPlayer();
		BitsByte ownedLargeGems = thoriumPlayer.ownedLargeGems;
		BitsByte ownedModdedGems = thoriumPlayer.hasLargeGems;
		int gemAmount = 0;
		for (int i = 0; i < 8; i++)
		{
			if (((BitsByte)(ref ownedLargeGems))[i])
			{
				gemAmount++;
			}
			if (((BitsByte)(ref ownedModdedGems))[i])
			{
				gemAmount++;
			}
		}
		float scaleMult = 1f - (float)gemAmount * 0.045f;
		float radiusMult = ((float)gemAmount - 1f) * 4f;
		switch (gemAmount)
		{
		case 2:
			radiusMult += 10f;
			break;
		case 3:
			radiusMult += 8f;
			break;
		case 4:
		case 5:
			radiusMult += 6f;
			break;
		case 6:
			radiusMult += 2f;
			break;
		case 7:
			radiusMult += 0f;
			break;
		case 8:
			radiusMult -= 2f;
			break;
		case 9:
			radiusMult -= 4f;
			break;
		case 10:
			radiusMult -= 6f;
			break;
		}
		float angleCounter = (float)drawPlayer.miscCounter / 300f * ((float)Math.PI * 2f);
		if (gemAmount <= 0)
		{
			return;
		}
		float angleDiff = (float)Math.PI * 2f / (float)gemAmount;
		int missingGems = 0;
		List<DrawData> list = new List<DrawData>();
		string[] gemNames = new string[3] { "LargeOpal", "LargeAquamarine", "LargePrismite" };
		for (int j = 0; j < 16; j++)
		{
			if ((j < 8 && !((BitsByte)(ref ownedLargeGems))[j]) || (j >= 8 && !((BitsByte)(ref ownedModdedGems))[j - 8]))
			{
				missingGems++;
				continue;
			}
			Vector2 rotationVector = Utils.ToRotationVector2(angleCounter + angleDiff * (float)(j - missingGems));
			Vector2 position = Utils.Floor(drawInfo.Position - Main.screenPosition + new Vector2((float)(((Entity)drawPlayer).width / 2), (float)(((Entity)drawPlayer).height - 80))) + rotationVector * radiusMult;
			Texture2D gemTexture = ((j >= 8) ? ((ModType)this).Mod.Assets.Request<Texture2D>("Items/Misc/" + gemNames[j - 8] + "_Glow", (AssetRequestMode)2).Value : TextureAssets.Gem[j].Value);
			list.Add(new DrawData(gemTexture, position, (Rectangle?)null, new Color(250, 250, 250, Main.mouseTextColor / 2), 0f, Utils.Size(gemTexture) / 2f, ((float)(int)Main.mouseTextColor / 1000f + 0.8f) * scaleMult, (SpriteEffects)0, 0f));
		}
		drawInfo.DrawDataCache.AddRange(list);
	}
}
