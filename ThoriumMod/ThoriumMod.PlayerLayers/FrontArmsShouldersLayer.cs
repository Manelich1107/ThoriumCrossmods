using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace ThoriumMod.PlayerLayers;

public class FrontArmsShouldersLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.ArmOverItem);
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
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		Color color = drawPlayer.GetImmuneAlphaPure(Color.White, drawInfo.shadow);
		Vector2 offset = Vector2.Zero;
		int shader = drawInfo.cBody;
		Texture2D texture = TorsoLayerHelper.GetTexture(drawInfo, ref color, ref offset, ref shader);
		if (texture == null)
		{
			return;
		}
		Vector2 position = new Vector2((float)(int)(drawInfo.Position.X - Main.screenPosition.X - (float)(drawPlayer.bodyFrame.Width / 2) + (float)(((Entity)drawPlayer).width / 2)), (float)(int)(drawInfo.Position.Y - Main.screenPosition.Y + (float)((Entity)drawPlayer).height - (float)drawPlayer.bodyFrame.Height + 4f)) + drawPlayer.bodyPosition + new Vector2((float)(drawPlayer.bodyFrame.Width / 2), (float)(drawPlayer.bodyFrame.Height / 2));
		Vector2 headGearOffset = Main.OffsetsPlayerHeadgear[drawPlayer.bodyFrame.Y / drawPlayer.bodyFrame.Height];
		headGearOffset.Y -= 2f;
		position += headGearOffset * (float)(-Utils.ToDirectionInt(((Enum)drawInfo.playerEffect).HasFlag((Enum)(object)(SpriteEffects)2)));
		float bodyRotation = drawPlayer.bodyRotation;
		float rotation = drawPlayer.bodyRotation + drawInfo.compositeFrontArmRotation;
		Vector2 bodyVect = drawInfo.bodyVect;
		Vector2 compositeOffset_FrontArm = PlayerLayerHelper.GetCompositeOffset_FrontArm(ref drawInfo);
		bodyVect += compositeOffset_FrontArm;
		position += compositeOffset_FrontArm;
		position += drawInfo.frontShoulderOffset;
		if (drawInfo.compFrontArmFrame.X / drawInfo.compFrontArmFrame.Width >= 7)
		{
			position += new Vector2((float)Utils.ToDirectionInt(!((Enum)drawInfo.playerEffect).HasFlag((Enum)(object)(SpriteEffects)1)), (float)Utils.ToDirectionInt(!((Enum)drawInfo.playerEffect).HasFlag((Enum)(object)(SpriteEffects)2)));
		}
		int showOverFrontArmIndex = (drawInfo.compShoulderOverFrontArm ? 1 : 0);
		int dontShowOverFrontArmIndex = ((!drawInfo.compShoulderOverFrontArm) ? 1 : 0);
		position += offset;
		DrawData val = default(DrawData);
		for (int i = 0; i < 2; i++)
		{
			if (i == showOverFrontArmIndex && !drawInfo.hideCompositeShoulders)
			{
				((DrawData)(ref val))._002Ector(texture, position, (Rectangle?)drawInfo.compFrontShoulderFrame, color, bodyRotation, bodyVect, 1f, drawInfo.playerEffect, 0f);
				val.shader = shader;
				DrawData drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
			if (i == dontShowOverFrontArmIndex)
			{
				((DrawData)(ref val))._002Ector(texture, position, (Rectangle?)drawInfo.compFrontArmFrame, color, rotation, bodyVect, 1f, drawInfo.playerEffect, 0f);
				val.shader = shader;
				DrawData drawData = val;
				drawInfo.DrawDataCache.Add(drawData);
			}
		}
	}
}
