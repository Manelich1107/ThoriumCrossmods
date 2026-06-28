using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using ThoriumMod.Core.Handlers.HoverItemHandler;
using ThoriumMod.Items.BossViscount;
using ThoriumMod.Items.HealerItems;
using ThoriumMod.NPCs.BossViscount;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;
using ThoriumMod.WorldGeneration;

namespace ThoriumMod.Tiles;

public class BloodAltar : ModTile
{
	public const int ItemConsumeAmount = 5;

	private readonly float OscillationTimer = 5f;

	public readonly int PostSummonGlowTimerMax = 45;

	public readonly Color GlowColor = new Color(255, 255, 255, 128);

	public static int ItemConsumeType => ModContent.ItemType<UnholyShards>();

	public override void SetStaticDefaults()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		Main.tileFrameImportant[((ModBlockType)this).Type] = true;
		Main.tileLighted[((ModBlockType)this).Type] = true;
		Sets.HasOutlines[((ModBlockType)this).Type] = true;
		Sets.DisableSmartCursor[((ModBlockType)this).Type] = true;
		Sets.PreventsTileRemovalIfOnTopOfIt[((ModBlockType)this).Type] = true;
		Sets.PreventsTileReplaceIfOnTopOfIt[((ModBlockType)this).Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
		TileObjectData.newTile.DrawYOffset = 2;
		TileObjectData.newTile.CoordinateHeights = new int[3] { 16, 16, 16 };
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.addTile((int)((ModBlockType)this).Type);
		((ModTile)this).AddMapEntry(new Color(100, 100, 100), ((ModItem)ModContent.GetInstance<global::ThoriumMod.Items.BossViscount.BloodAltar>()).DisplayName);
		((ModBlockType)this).DustType = 54;
		ThoriumGlobalTile.MakesBottomAnchorsUnbreakable.Add(((ModBlockType)this).Type);
	}

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings)
	{
		return true;
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = (fail ? 2 : 5);
	}

	public override bool CanExplode(int i, int j)
	{
		if (WorldGenerationSystem.HasAltar)
		{
			return ThoriumWorld.downedViscount;
		}
		return true;
	}

	public override bool CanKillTile(int i, int j, ref bool blockDamaged)
	{
		if (WorldGenerationSystem.HasAltar)
		{
			return ThoriumWorld.downedViscount;
		}
		return true;
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		if (IsViscountActive())
		{
			r = (g = (b = 0f));
			return;
		}
		r = 1f;
		g = 0.4f;
		b = 0.25f;
	}

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
	{
		if (drawData.tileFrameX % 54 == 0 && drawData.tileFrameY % 54 == 0)
		{
			Main.instance.TilesRenderer.AddSpecialPoint(i, j, (TileCounterType)13);
		}
	}

	public override void SpecialDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (!((Tile)(ref tile)).HasTile || !TileDrawing.IsVisible(tile) || ThoriumMiscSystem.ViscountAliveTimer > 1)
		{
			return;
		}
		Texture2D orbTexture = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value;
		Rectangle frame = Utils.Frame(orbTexture, 1, 1, 0, 0, 0, 0);
		Vector2 origin = Utils.Size(frame) / 2f;
		Vector2 worldPos = Utils.ToWorldCoordinates(new Point(i, j), 24f, 10f);
		float bobOffset = (float)Math.Sin(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / OscillationTimer);
		Vector2 drawPos = worldPos - Main.screenPosition + new Vector2(0f, bobOffset * 2.5f);
		if (ThoriumMiscSystem.ViscountAliveTimer == 1)
		{
			SoundEngine.PlaySound(ref ThoriumSounds.BloodAltar_Sound, (Vector2?)null, (SoundUpdateCallback)null);
			Vector2 dustCenter = worldPos;
			float numDust = 50f;
			for (int dustCounter = 0; (float)dustCounter < numDust; dustCounter++)
			{
				Vector2 angle = Vector2.UnitX * 0f;
				angle += -Utils.RotatedBy(Vector2.UnitY, (double)((float)dustCounter * ((float)Math.PI * 2f / numDust)), default(Vector2)) * new Vector2(30f, 30f);
				int dust = Dust.NewDust(dustCenter, 0, 0, 90, 0f, 0f, 100, default(Color), 1.25f);
				Main.dust[dust].noGravity = true;
				Main.dust[dust].position = dustCenter + angle;
				Main.dust[dust].velocity = -Utils.SafeNormalize(angle, Vector2.UnitY) * 4f;
			}
		}
		float scaleOffset = (float)Math.Cos(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / OscillationTimer);
		Vector2 scale = default(Vector2);
		((Vector2)(ref scale))._002Ector(1f + scaleOffset * 0.1f, 1f - scaleOffset * 0.1f);
		spriteBatch.Draw(orbTexture, drawPos, (Rectangle?)frame, GlowColor, 0f, origin, scale, (SpriteEffects)0, 0f);
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = ((Tilemap)(ref Main.tile))[i, j];
		if (((Tile)(ref tile)).HasTile && TileDrawing.IsVisible(tile) && ThoriumMiscSystem.ViscountAliveTimer < PostSummonGlowTimerMax)
		{
			Vector2 zero = default(Vector2);
			((Vector2)(ref zero))._002Ector((float)Main.offScreenRange, (float)Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			int height = 16;
			int animate = Main.tileFrame[((ModBlockType)this).Type] * ((ModTile)this).AnimationFrameHeight;
			Rectangle frame = default(Rectangle);
			((Rectangle)(ref frame))._002Ector((int)((Tile)(ref tile)).TileFrameX, ((Tile)(ref tile)).TileFrameY + animate, 16, height);
			Vector2 drawPos = new Vector2((float)(i * 16 - (int)Main.screenPosition.X), (float)(j * 16 - (int)Main.screenPosition.Y + 2)) + zero;
			Color color;
			if (ThoriumMiscSystem.ViscountAliveTimer > 0 && ThoriumMiscSystem.ViscountAliveTimer < PostSummonGlowTimerMax)
			{
				float timerRatio = (float)(PostSummonGlowTimerMax - ThoriumMiscSystem.ViscountAliveTimer) / (float)PostSummonGlowTimerMax;
				color = GlowColor * (timerRatio * 0.75f);
			}
			else
			{
				float offset = Math.Max(0f, (float)Math.Sin(Main.GlobalTimeWrappedHourly * ((float)Math.PI * 2f) / OscillationTimer));
				color = GlowColor * (offset * 0.33f);
			}
			spriteBatch.Draw(ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow2", (AssetRequestMode)2).Value, drawPos, (Rectangle?)frame, color, 0f, Vector2.Zero, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void PostDrawPlacementPreview(int i, int j, SpriteBatch spriteBatch, Rectangle frame, Vector2 position, Color color, bool validPlacement, SpriteEffects spriteEffects)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Texture2D orbTexture = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Glow", (AssetRequestMode)2).Value;
		Rectangle orbFrame = orbTexture.Bounds;
		int num = frame.X / 18 % 3;
		int tileColumn = frame.Y / 18 % 3;
		if (num == 0 && tileColumn == 1)
		{
			spriteBatch.Draw(orbTexture, position + new Vector2(24f, -8f), (Rectangle?)orbFrame, color, 0f, Utils.Size(orbFrame) / 2f, 1f, (SpriteEffects)0, 0f);
		}
	}

	public override void NearbyEffects(int i, int j, bool closer)
	{
		if (closer)
		{
			Main.SceneMetrics.ActiveFountainColor = 9;
		}
	}

	public override bool RightClick(int i, int j)
	{
		Player player = Main.LocalPlayer;
		if (!CanSpawnViscount(player))
		{
			return false;
		}
		Dictionary<int, int> indexToConsumedStack = player.CountInventoryItemIdxWithStack(ItemConsumeType, 5);
		if (indexToConsumedStack.Count > 0 && !IsViscountActive())
		{
			player.ConsumeItemIdxWithStack(indexToConsumedStack);
			NPCHelper.NPCSpawnOnPlayer(player, ModContent.NPCType<Viscount>());
		}
		return true;
	}

	public override void MouseOver(int i, int j)
	{
		Player player = Main.LocalPlayer;
		if (CanSpawnViscount(player))
		{
			player.noThrow = 2;
			HoverItemSystem.QueueHoverItem(ItemConsumeType, 5);
		}
	}

	private bool IsViscountActive()
	{
		return NPC.AnyNPCs(ModContent.NPCType<Viscount>());
	}

	private bool CanSpawnViscount(Player player)
	{
		if ((!player.ZoneDirtLayerHeight && !player.ZoneRockLayerHeight && !ThoriumWorld.downedViscount) || IsViscountActive())
		{
			return false;
		}
		return true;
	}
}
