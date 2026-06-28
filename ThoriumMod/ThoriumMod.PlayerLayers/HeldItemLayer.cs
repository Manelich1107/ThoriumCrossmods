using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BossFallenBeholder;
using ThoriumMod.Items.BossTheGrandThunderBird;
using ThoriumMod.Items.Donate;
using ThoriumMod.Items.Geode;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.Items.MagicItems;
using ThoriumMod.Items.Mechs;
using ThoriumMod.Items.Misc;
using ThoriumMod.Items.NPCItems;
using ThoriumMod.Items.SummonItems;
using ThoriumMod.Utilities;

namespace ThoriumMod.PlayerLayers;

public class HeldItemLayer : PlayerDrawLayer
{
	public override Position GetDefaultPosition()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		return (Position)new AfterParent(PlayerDrawLayers.HeldItem);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		Item heldItem = drawInfo.heldItem;
		bool usingItem = drawPlayer.itemAnimation > 0 && heldItem.useStyle != 0;
		bool holdingSuitableItem = heldItem.holdStyle != 0 && !drawPlayer.pulley;
		if (!drawPlayer.CanVisuallyHoldItem(heldItem))
		{
			holdingSuitableItem = false;
		}
		if (drawInfo.shadow != 0f || drawPlayer.JustDroppedAnItem || drawPlayer.frozen || !(usingItem || holdingSuitableItem) || heldItem.type <= 0 || drawPlayer.dead || (((Entity)drawPlayer).wet && heldItem.noWet) || (drawPlayer.happyFunTorchTime && drawPlayer.HeldItem.createTile == 4 && drawPlayer.itemAnimation == 0))
		{
			return false;
		}
		return true;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d21: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_0538: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0582: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_0669: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_067f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0700: Unknown result type (might be due to invalid IL or missing references)
		//IL_0705: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Unknown result type (might be due to invalid IL or missing references)
		//IL_0739: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Unknown result type (might be due to invalid IL or missing references)
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_074d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0775: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0786: Unknown result type (might be due to invalid IL or missing references)
		//IL_078b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Unknown result type (might be due to invalid IL or missing references)
		//IL_0859: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Unknown result type (might be due to invalid IL or missing references)
		//IL_0888: Unknown result type (might be due to invalid IL or missing references)
		//IL_0892: Unknown result type (might be due to invalid IL or missing references)
		//IL_0897: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08da: Unknown result type (might be due to invalid IL or missing references)
		//IL_08df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0907: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0918: Unknown result type (might be due to invalid IL or missing references)
		//IL_091d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0922: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Unknown result type (might be due to invalid IL or missing references)
		//IL_0999: Unknown result type (might be due to invalid IL or missing references)
		//IL_099e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0954: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b65: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c09: Unknown result type (might be due to invalid IL or missing references)
		Mod mod = (Mod)(object)ThoriumMod.mod;
		Player drawPlayer = drawInfo.drawPlayer;
		Item item = drawInfo.heldItem;
		int itemType = item.type;
		ThoriumPlayer modPlayer = drawPlayer.GetThoriumPlayer();
		DrawData drawData = default(DrawData);
		if (itemType == ModContent.ItemType<ThunderTalon>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/ThunderTalon_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<TalonBurst>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/TalonBurst_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<StormHatchlingStaff>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/StormHatchlingStaff_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<Didgeridoo>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/Didgeridoo_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<Bellerose>() && modPlayer.bellaCharge >= 3)
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/Bellerose_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<PlasmaStaff>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/PlasmaStaff_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<UmbraBlaster>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/UmbraBlaster_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<Legacy>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/Legacy_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<DarkGrip>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/DarkGrip_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<EclipseFang>() && modPlayer.itemEclipseFangCharge >= 40)
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/EclipseFang_Glow" + (Main.dayTime ? "1" : "2"), (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<EssenceofFlame>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/EssenceofFlame_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<TerrariansLastKnife>() && modPlayer.lastKnifeGlow)
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/TerrariansLastKnife_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<HellishHalberd>() && modPlayer.hellishHalberdSwingGlow)
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/HellishHalberd_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<Obliterator>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/Obliterator_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<OmegaBlaster>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/OmegaBlaster_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, new Color(255, 255, 255, 100) * 0.75f);
		}
		else if (itemType == ModContent.ItemType<PyroclastStaff>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/PyroclastStaff_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<BeholderStaff>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/BeholderStaff_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<VoidPlanter>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/VoidPlanter_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<LifeEssenceApparatus>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/LifeEssenceApparatus_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<LifeSurgeStaff>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/LifeSurgeStaff_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<PocketGuardian>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/PocketGuardian_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<WhisperingDagger>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/WhisperingDagger_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<BlackholeCannon>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/BlackholeCannon_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<PrimesFury>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/PrimesFury_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.65f);
		}
		else if (itemType == ModContent.ItemType<DestroyersRage>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/DestroyersRage_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.65f);
		}
		else if (itemType == ModContent.ItemType<TwinsIre>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/TwinsIre_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.65f);
		}
		else if (itemType == ModContent.ItemType<SparkTaser>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/SparkTaser_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.65f);
		}
		else if (itemType == ModContent.ItemType<PrimeRoar>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/PrimeRoar_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.65f);
		}
		else if (itemType == ModContent.ItemType<BassBooster>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/BassBooster_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.65f);
		}
		else if (itemType == ModContent.ItemType<BarrierGenerator>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/BarrierGenerator_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.65f);
		}
		else if (itemType == ModContent.ItemType<ShootingStarPickaxe>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/ShootingStarPickaxe_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<ShootingStarHamaxe>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/ShootingStarHamaxe_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<CelestialPickaxe>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/CelestialPickaxe_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<CelestialHamaxe>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/CelestialHamaxe_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<WhiteDwarfPickaxe>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/WhiteDwarfPickaxe_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<WhiteDwarfHamaxe>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/WhiteDwarfHamaxe_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White * 0.8f);
		}
		else if (itemType == ModContent.ItemType<Executioner>() && modPlayer.executeStack >= 4)
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/Executioner_Glow4", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<VoidLance>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/VoidLance_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<GeodePickaxe>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/GeodePickaxe_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, new Color(255, 255, 255, 0) * 0.75f);
		}
		else if (itemType == ModContent.ItemType<GeodeHamaxe>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/GeodeHamaxe_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, new Color(255, 255, 255, 0) * 0.75f);
		}
		else if (itemType == ModContent.ItemType<GeodeGatherer>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/GeodeGatherer_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, new Color(255, 255, 255, 0) * 0.75f);
		}
		else if (itemType == ModContent.ItemType<CrystalWish>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/CrystalWish_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, new Color(255, 255, 255, 0) * 0.75f);
		}
		else if (itemType == ModContent.ItemType<GlitteringScepter>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/GlitteringScepter_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, new Color(255, 255, 255, 0) * 0.75f);
		}
		else if (itemType == ModContent.ItemType<GeodeSaxophone>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/GeodeSaxophone_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, new Color(255, 255, 255, 0) * 0.75f);
		}
		else if (itemType == ModContent.ItemType<BlackMIDI>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/BlackMIDI_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.White);
		}
		else if (itemType == ModContent.ItemType<Joyeuse>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/Joyeuse_Effect", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, drawPlayer.GetImmuneAlphaPure(drawInfo.colorArmorBody, drawInfo.shadow));
		}
		if (drawData.texture != null)
		{
			drawInfo.DrawDataCache.Add(drawData);
		}
		if (itemType == ModContent.ItemType<Joyeuse>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/Joyeuse_Glow", (AssetRequestMode)2).Value;
			drawData = GetItemDrawData(drawInfo, weaponGlow, Color.Lerp(Color.White, new Color(modPlayer.colorRainbowR, modPlayer.colorRainbowG, modPlayer.colorRainbowB, 100) * 0.85f, 0.4f) * 0.75f);
			drawInfo.DrawDataCache.Add(drawData);
		}
		if (itemType == ModContent.ItemType<WaterwickCandle>())
		{
			Texture2D weaponGlow = mod.Assets.Request<Texture2D>("Glow/WaterwickCandleHeldItem_Glow", (AssetRequestMode)2).Value;
			float sine = Utils.ToRotationVector2((float)drawPlayer.miscCounter / 75f * ((float)Math.PI * 2f)).X;
			Color glowColor = new Color(35, 167, 254) * (sine / 2f * 0.3f + 0.85f) * 0.5f;
			Rectangle sourceRect = Utils.Frame(weaponGlow, 1, 1, 0, 0, 0, 0);
			Vector2 vector5 = default(Vector2);
			((Vector2)(ref vector5))._002Ector(0f, (float)(sourceRect.Height / 2));
			if (BuildInfo.tMLVersion < new Version(2024, 3, 1, 17))
			{
				((Vector2)(ref vector5))._002Ector((float)(sourceRect.Width / 2), (float)(sourceRect.Height / 2));
			}
			Vector2 vector6 = Main.DrawPlayerItemPos(drawPlayer.gravDir, itemType);
			int num12 = (int)vector6.X;
			vector5.Y = vector6.Y;
			Vector2 origin = default(Vector2);
			((Vector2)(ref origin))._002Ector((float)(-num12), (float)(sourceRect.Height / 2));
			if (((Entity)drawPlayer).direction == -1)
			{
				((Vector2)(ref origin))._002Ector((float)(sourceRect.Width + num12), (float)(sourceRect.Height / 2));
			}
			Vector2 position = default(Vector2);
			((Vector2)(ref position))._002Ector((float)(int)(drawInfo.ItemLocation.X - Main.screenPosition.X + vector5.X), (float)(int)(drawInfo.ItemLocation.Y - Main.screenPosition.Y + vector5.Y));
			float scale = drawPlayer.GetAdjustedItemScale(drawInfo.heldItem);
			for (int i = 0; i < 4; i++)
			{
				Vector2 offset = Utils.ToRotationVector2((float)i * ((float)Math.PI / 2f)) * 2f;
				drawInfo.DrawDataCache.Add(new DrawData(weaponGlow, position + offset, (Rectangle?)sourceRect, glowColor, drawPlayer.itemRotation, origin, scale, drawInfo.itemEffect, 0f));
			}
			Texture2D heldTexture = mod.Assets.Request<Texture2D>("Items/MagicItems/WaterwickCandle_HeldItem", (AssetRequestMode)2).Value;
			Color color = Lighting.GetColor(Utils.ToTileCoordinates(((Entity)drawPlayer).Center));
			DrawData drawDataNormal = GetItemDrawData(drawInfo, heldTexture, color);
			drawInfo.DrawDataCache.Add(drawDataNormal);
			Texture2D flame = mod.Assets.Request<Texture2D>("Items/MagicItems/WaterwickCandle_Flame", (AssetRequestMode)2).Value;
			Rectangle flameSourceRect = Utils.Frame(flame, 1, 1, 0, 0, 0, 0);
			Color flameColor = default(Color);
			((Color)(ref flameColor))._002Ector(100, 100, 100, 0);
			WaterwickCandle candleItem = item.ModItem as WaterwickCandle;
			for (int j = 0; j < candleItem.flamePos.Length; j++)
			{
				drawInfo.DrawDataCache.Add(new DrawData(flame, position + candleItem.flamePos[j], (Rectangle?)flameSourceRect, flameColor, drawPlayer.itemRotation, origin, scale, drawInfo.itemEffect, 0f));
			}
		}
	}

	private static DrawData GetItemDrawData(PlayerDrawSet drawInfo, Texture2D weaponGlow, Color color)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		Player drawPlayer = drawInfo.drawPlayer;
		Item heldItem = drawInfo.heldItem;
		int itemType = heldItem.type;
		int useStyle = heldItem.useStyle;
		float adjustedItemScale = drawPlayer.GetAdjustedItemScale(heldItem);
		Vector2 position = default(Vector2);
		((Vector2)(ref position))._002Ector((float)(int)(drawInfo.ItemLocation.X - Main.screenPosition.X), (float)(int)(drawInfo.ItemLocation.Y - Main.screenPosition.Y));
		DrawAnimation obj = Main.itemAnimations[itemType];
		Rectangle sourceRect = ((obj != null) ? obj.GetFrame(weaponGlow, -1) : Utils.Frame(weaponGlow, 1, 1, 0, 0, 0, 0));
		if (Sets.IsFood[itemType])
		{
			sourceRect = Utils.Frame(weaponGlow, 1, 3, 0, 1, 0, 0);
		}
		Vector2 origin = default(Vector2);
		if (useStyle == 5)
		{
			if (Item.staff[itemType])
			{
				float num9 = drawInfo.drawPlayer.itemRotation + 0.785f * (float)((Entity)drawInfo.drawPlayer).direction;
				float num10 = 0f;
				float num11 = 0f;
				Vector2 originStaff = default(Vector2);
				((Vector2)(ref originStaff))._002Ector(0f, (float)sourceRect.Height);
				if (drawInfo.drawPlayer.gravDir == -1f)
				{
					if (((Entity)drawInfo.drawPlayer).direction == -1)
					{
						num9 += 1.57f;
						((Vector2)(ref originStaff))._002Ector((float)sourceRect.Width, 0f);
						num10 -= (float)sourceRect.Width;
					}
					else
					{
						num9 -= 1.57f;
						originStaff = Vector2.Zero;
					}
				}
				else if (((Entity)drawInfo.drawPlayer).direction == -1)
				{
					((Vector2)(ref originStaff))._002Ector((float)sourceRect.Width, (float)sourceRect.Height);
					num10 -= (float)sourceRect.Width;
				}
				ItemLoader.HoldoutOrigin(drawInfo.drawPlayer, ref originStaff);
				return new DrawData(weaponGlow, new Vector2((float)(int)(drawInfo.ItemLocation.X - Main.screenPosition.X + originStaff.X + num10), (float)(int)(drawInfo.ItemLocation.Y - Main.screenPosition.Y + num11)), (Rectangle?)sourceRect, color, num9, originStaff, adjustedItemScale, drawInfo.itemEffect, 0f);
			}
			Vector2 vector5 = default(Vector2);
			((Vector2)(ref vector5))._002Ector(0f, (float)(sourceRect.Height / 2));
			if (BuildInfo.tMLVersion < new Version(2024, 3, 1, 17))
			{
				((Vector2)(ref vector5))._002Ector((float)(sourceRect.Width / 2), (float)(sourceRect.Height / 2));
			}
			Vector2 vector6 = Main.DrawPlayerItemPos(drawPlayer.gravDir, itemType);
			int num12 = (int)vector6.X;
			vector5.Y = vector6.Y;
			((Vector2)(ref origin))._002Ector((float)(-num12), (float)(sourceRect.Height / 2));
			if (((Entity)drawPlayer).direction == -1)
			{
				((Vector2)(ref origin))._002Ector((float)(sourceRect.Width + num12), (float)(sourceRect.Height / 2));
			}
			return new DrawData(weaponGlow, new Vector2((float)(int)(drawInfo.ItemLocation.X - Main.screenPosition.X + vector5.X), (float)(int)(drawInfo.ItemLocation.Y - Main.screenPosition.Y + vector5.Y)), (Rectangle?)sourceRect, color, drawPlayer.itemRotation, origin, adjustedItemScale, drawInfo.itemEffect, 0f);
		}
		((Vector2)(ref origin))._002Ector((float)((((Entity)drawPlayer).direction == -1) ? sourceRect.Width : 0), (float)((drawPlayer.gravDir != -1f) ? sourceRect.Height : 0));
		return new DrawData(weaponGlow, position, (Rectangle?)sourceRect, color, drawPlayer.itemRotation, origin, adjustedItemScale, drawInfo.itemEffect, 0f);
	}
}
