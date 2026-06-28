using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Core.Handlers.HoverItemHandler;
using ThoriumMod.Items.BossLich;
using ThoriumMod.Items.ZRemoved;
using ThoriumMod.NPCs.BossLich;
using ThoriumMod.Utilities;

namespace ThoriumMod.Tiles;

public class AncientPhylactery : ModTile
{
	public const int ItemConsumeAmount = 30;

	public const int FrameCount = 4;

	public static int ItemConsumeType => 1725;

	public static LocalizedText NightRequirementText { get; private set; }

	public static LocalizedText MechBossRequirementText { get; private set; }

	public static bool DownedAllMechBosses
	{
		get
		{
			if (NPC.downedMechBoss1 && NPC.downedMechBoss2)
			{
				return NPC.downedMechBoss3;
			}
			return false;
		}
	}

	public override void SetStaticDefaults()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.PreventsTileRemovalIfOnTopOfIt[((ModBlockType)this).Type] = true;
		Sets.PreventsTileReplaceIfOnTopOfIt[((ModBlockType)this).Type] = true;
		Sets.AvoidedByMeteorLanding[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AnimationFrameHeight = 54;
		((ModTile)this).AddMapEntry(new Color(100, 100, 100), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.BossLich.AncientPhylactery>()).DisplayName);
		((ModBlockType)this).DustType = 86;
		NightRequirementText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "NightRequirement", (Func<string>)null);
		MechBossRequirementText = ILocalizedModTypeExtensions.GetLocalization((ILocalizedModType)(object)this, "MechBossRequirement", (Func<string>)null);
		ThoriumGlobalTile.MakesBottomAnchorsUnbreakable.Add(((ModBlockType)this).Type);
	}

	public override void AnimateTile(ref int frame, ref int frameCounter)
	{
		if (++frameCounter >= 8)
		{
			frameCounter = 0;
			if (++frame >= 4)
			{
				frame = 0;
			}
		}
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return DownedAllMechBosses;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 2 : 5);
	}

	public override bool CanExplode(int i, int j)
	{
		return ThoriumWorld.downedLich;
	}

	public override bool CanKillTile(int i, int j, ref bool blockDamaged)
	{
		return ThoriumWorld.downedLich;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		if (DownedAllMechBosses && !Main.IsItDay())
		{
			r = 0.9f;
			g = 0.45f;
			b = 0.75f;
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (TileDrawing.IsVisible(tile) && DownedAllMechBosses)
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = 16;
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y + 2)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, (int)((Tile)(ref tile)).TileFrameY, 16, height), Color.White, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (!TileDrawing.IsVisible(tile))
		{
			return false;
		}
		bool lichAlive = NPC.npcsFoundForCheckActive[ModContent.NPCType<Lich>()] || NPC.npcsFoundForCheckActive[ModContent.NPCType<LichHeadless>()];
		if (DownedAllMechBosses && !Main.IsItDay() && !lichAlive)
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = 16;
			int animate = Main.tileFrame[((ModBlockType)this).Type] * ((ModTile)this).AnimationFrameHeight;
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow2", (AssetRequestMode)2).Value, new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y + 2)) + zero, (Rectangle?)new Rectangle((int)((Tile)(ref tile)).TileFrameX, ((Tile)(ref tile)).TileFrameY + animate, 16, height), new Color(255, 255, 255, 50) * 0.35f, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
		return true;
	}

	public override bool RightClick(int i, int j)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		if (!DownedAllMechBosses)
		{
			Main.NewText(((object)MechBossRequirementText).ToString(), byte.MaxValue, byte.MaxValue, byte.MaxValue);
			return false;
		}
		Player player = Main.LocalPlayer;
		if (Main.IsItDay())
		{
			Main.NewText(((object)NightRequirementText).ToString(), byte.MaxValue, byte.MaxValue, byte.MaxValue);
			return false;
		}
		if (NPC.AnyNPCs(ModContent.NPCType<Lich>()) || NPC.AnyNPCs(ModContent.NPCType<LichHeadless>()))
		{
			return false;
		}
		Dictionary<int, int> indexToConsumedStack = player.CountInventoryItemIdxWithStack(ItemConsumeType, 30);
		if (indexToConsumedStack.Count > 0)
		{
			player.ConsumeItemIdxWithStack(indexToConsumedStack);
			SoundEngine.PlaySound(ref SoundID.NPCDeath7, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			Tile val = ((Tilemap)(ref Main.tile))[i, j];
			int left = i - ((Tile)(ref val)).TileFrameX / 18 % 3;
			val = ((Tilemap)(ref Main.tile))[i, j];
			int top = j - ((Tile)(ref val)).TileFrameY / 18 % 3;
			Vector2 dustCenter = default(Vector2);
			((Vector2)(ref dustCenter))._002Ector(((float)(left + 1) + 0.5f) * 16f, ((float)top + 1f - 0.2f) * 16f);
			float num102 = 50f;
			for (int k = 0; (float)k < num102; k++)
			{
				Vector2 vector12 = Vector2.UnitX * 0f;
				vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)k * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(30f, 30f);
				int num104 = Dust.NewDust(dustCenter, 0, 0, 86, 0f, 0f, 100, default(Color), 1.25f);
				Main.dust[num104].noGravity = true;
				Main.dust[num104].position = dustCenter + vector12;
				Main.dust[num104].velocity = Utils.SafeNormalize(vector12, Vector2.UnitY) * 6f;
			}
			SoundEngine.PlaySound(ref SoundID.Roar, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<Lich>());
		}
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		Player player = Main.LocalPlayer;
		int oldcursorItemIconID = player.cursorItemIconID;
		if (DownedAllMechBosses)
		{
			if (!Main.IsItDay())
			{
				player.noThrow = 2;
				HoverItemSystem.QueueHoverItem(ItemConsumeType, 30);
				return;
			}
			player.cursorItemIconID = ModContent.ItemType<LichRequirement2>();
		}
		else
		{
			player.cursorItemIconID = ModContent.ItemType<LichRequirement3>();
		}
		if (oldcursorItemIconID != player.cursorItemIconID)
		{
			player.noThrow = 2;
			player.cursorItemIconText = "";
			player.cursorItemIconEnabled = true;
		}
	}
}
