using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Core.Handlers.EquipTextureDyeHandler;

public class EquipTextureDyeHandlerPlayer : ModPlayer
{
	public override void ModifyDrawInfo(ref PlayerDrawSet drawInfo)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<EquipSlotPair, EquipType> pair in ThoriumEquipTextureSystem.EquipTextureToDesiredDyeSlot)
		{
			EquipType equipSlotType = pair.Key.EquipType;
			int equipSlot = pair.Key.Slot;
			EquipType dyeSlotType = pair.Value;
			if (GetValues(drawInfo, equipSlotType, out var comparedSlotValue, out var assignedShader) && comparedSlotValue == equipSlot && GetValues(drawInfo, dyeSlotType, out assignedShader, out var desiredShader))
			{
				SetShaderValue(ref drawInfo, equipSlotType, equipSlot, desiredShader);
			}
		}
	}

	private bool GetValues(PlayerDrawSet drawInfo, EquipType slotType, out int equipSlot, out int assignedShader)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected I4, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		equipSlot = 0;
		assignedShader = 0;
		switch ((int)slotType)
		{
		case 0:
			equipSlot = drawPlayer.head;
			assignedShader = drawInfo.cHead;
			break;
		case 1:
			equipSlot = drawPlayer.body;
			assignedShader = drawInfo.cBody;
			break;
		case 2:
			equipSlot = drawPlayer.legs;
			assignedShader = drawInfo.cLegs;
			break;
		case 3:
			equipSlot = drawPlayer.handon;
			assignedShader = drawInfo.cHandOn;
			break;
		case 4:
			equipSlot = drawPlayer.handoff;
			assignedShader = drawInfo.cHandOff;
			break;
		case 5:
			if (Sets.DrawInBackpackLayer[equipSlot])
			{
				equipSlot = drawPlayer.backpack;
				assignedShader = drawInfo.cBackpack;
			}
			else if (Sets.DrawInTailLayer[equipSlot])
			{
				equipSlot = drawPlayer.tail;
				assignedShader = drawInfo.cTail;
			}
			else
			{
				equipSlot = drawPlayer.back;
				assignedShader = drawInfo.cBack;
			}
			break;
		case 6:
			equipSlot = drawPlayer.front;
			assignedShader = drawInfo.cFront;
			break;
		case 7:
			equipSlot = drawPlayer.shoe;
			assignedShader = drawInfo.cShoe;
			break;
		case 8:
			equipSlot = drawPlayer.waist;
			assignedShader = drawInfo.cWaist;
			break;
		case 9:
			equipSlot = drawPlayer.wings;
			assignedShader = drawInfo.cWings;
			break;
		case 10:
			equipSlot = drawPlayer.shield;
			assignedShader = drawInfo.cShield;
			break;
		case 11:
			equipSlot = drawPlayer.neck;
			assignedShader = drawInfo.cNeck;
			break;
		case 12:
			if (Sets.DrawInFaceHeadLayer[equipSlot])
			{
				equipSlot = drawPlayer.faceHead;
				assignedShader = drawInfo.cFaceHead;
			}
			else if (Sets.DrawInFaceFlowerLayer[equipSlot])
			{
				equipSlot = drawPlayer.faceFlower;
				assignedShader = drawInfo.cFaceFlower;
			}
			else
			{
				equipSlot = drawPlayer.face;
				assignedShader = drawInfo.cFace;
			}
			break;
		case 13:
			if (Sets.DrawInFrontOfBackArmLayer[equipSlot])
			{
				equipSlot = drawPlayer.balloonFront;
				assignedShader = drawInfo.cBalloonFront;
			}
			else
			{
				equipSlot = drawPlayer.balloon;
				assignedShader = drawInfo.cBalloon;
			}
			break;
		case 14:
			equipSlot = drawPlayer.beard;
			assignedShader = drawInfo.cBeard;
			break;
		default:
			return false;
		}
		return true;
	}

	private void SetShaderValue(ref PlayerDrawSet drawInfo, EquipType slotType, int equipSlot, int assignedShader)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		switch ((int)slotType)
		{
		case 0:
			drawInfo.cHead = assignedShader;
			break;
		case 1:
			drawInfo.cBody = assignedShader;
			break;
		case 2:
			drawInfo.cLegs = assignedShader;
			break;
		case 3:
			drawInfo.cHandOn = assignedShader;
			break;
		case 4:
			drawInfo.cHandOff = assignedShader;
			break;
		case 5:
			if (Sets.DrawInBackpackLayer[equipSlot])
			{
				drawInfo.cBackpack = assignedShader;
			}
			else if (Sets.DrawInTailLayer[equipSlot])
			{
				drawInfo.cTail = assignedShader;
			}
			else
			{
				drawInfo.cBack = assignedShader;
			}
			break;
		case 6:
			drawInfo.cFront = assignedShader;
			break;
		case 7:
			drawInfo.cShoe = assignedShader;
			break;
		case 8:
			drawInfo.cWaist = assignedShader;
			break;
		case 9:
			drawInfo.cWings = assignedShader;
			break;
		case 10:
			drawInfo.cShield = assignedShader;
			break;
		case 11:
			drawInfo.cNeck = assignedShader;
			break;
		case 12:
			if (Sets.DrawInFaceHeadLayer[equipSlot])
			{
				drawInfo.cFaceHead = assignedShader;
			}
			else if (Sets.DrawInFaceFlowerLayer[equipSlot])
			{
				drawInfo.cFaceFlower = assignedShader;
			}
			else
			{
				drawInfo.cFace = assignedShader;
			}
			break;
		case 13:
			if (Sets.DrawInFrontOfBackArmLayer[equipSlot])
			{
				drawInfo.cBalloonFront = assignedShader;
			}
			else
			{
				drawInfo.cBalloon = assignedShader;
			}
			break;
		case 14:
			drawInfo.cBeard = assignedShader;
			break;
		}
	}
}
