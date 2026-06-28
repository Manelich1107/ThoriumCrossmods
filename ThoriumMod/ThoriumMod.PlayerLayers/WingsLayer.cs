using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Items.ArcaneArmor;

namespace ThoriumMod.PlayerLayers;

public class WingsLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.Wings);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		if (drawPlayer.dead || drawPlayer.invis || drawInfo.hideEntirePlayer)
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		float wingGlowmaskMult = drawInfo.stealth * (1f - drawInfo.shadow);
		Color color = drawInfo.colorArmorBody;
		Color glowColor = drawPlayer.GetImmuneAlphaPure(Color.White * wingGlowmaskMult, drawInfo.shadow);
		Texture2D texture = null;
		Rectangle? frame = null;
		Texture2D glowTexture = null;
		Rectangle? glowFrame = null;
		Vector2 directions = drawPlayer.Directions;
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector(0f, 7f);
		Vector2 position = drawInfo.Position - Main.screenPosition + new Vector2((float)(((Entity)drawPlayer).width / 2), (float)(((Entity)drawPlayer).height - drawPlayer.bodyFrame.Height / 2));
		int yOffDefault = 0;
		int xOffDefault = 0;
		offset += new Vector2((float)(xOffDefault - 9), (float)(yOffDefault + 2)) * directions;
		int shader = drawInfo.cWings;
		int wings = drawPlayer.wings;
		EquipType wingsType = (EquipType)9;
		if (wings == EquipLoader.GetEquipSlot(((ModType)this).Mod, "SubspaceWings", wingsType))
		{
			glowColor = drawPlayer.GetImmuneAlphaPure(new Color(255, 255, 255, 0) * 0.75f * wingGlowmaskMult, drawInfo.shadow);
			glowTexture = ((ModType)this).Mod.Assets.Request<Texture2D>("Glow/SubspaceWings_Glow", (AssetRequestMode)2).Value;
			glowFrame = Utils.Frame(glowTexture, 1, 4, 0, drawPlayer.wingFrame, 0, 0);
			offset.X = directions.X * -4f;
			offset.Y = directions.Y * 7f;
		}
		else if (wings == FlightMask.wingsSlot)
		{
			texture = FlightMask.wingAsset.Value.Value;
			position = drawInfo.Position + ((Entity)drawInfo.drawPlayer).Size / 2f - Main.screenPosition - Vector2.UnitX * (float)((Entity)drawInfo.drawPlayer).direction * 4f;
			Rectangle tempFrame = Utils.Frame(texture, 1, 6, 0, drawInfo.drawPlayer.wingFrame, 0, 0);
			tempFrame.Width -= 2;
			tempFrame.Height -= 2;
			frame = tempFrame;
			shader = drawInfo.cBody;
			offset.X = directions.X * 2f;
			offset.Y = directions.Y * 2f;
		}
		DrawData val = default(DrawData);
		if (texture != null && frame.HasValue)
		{
			((DrawData)(ref val))._002Ector(texture, Utils.Floor(position + offset), frame, color, drawPlayer.bodyRotation, Utils.Size(frame.Value) / 2f, 1f, drawInfo.playerEffect, 0f);
			val.shader = shader;
			DrawData drawData = val;
			drawInfo.DrawDataCache.Add(drawData);
		}
		if (glowTexture != null && glowFrame.HasValue)
		{
			((DrawData)(ref val))._002Ector(glowTexture, Utils.Floor(position + offset), glowFrame, glowColor, drawPlayer.bodyRotation, Utils.Size(glowFrame.Value) / 2f, 1f, drawInfo.playerEffect, 0f);
			val.shader = shader;
			DrawData drawData2 = val;
			drawInfo.DrawDataCache.Add(drawData2);
		}
	}
}
