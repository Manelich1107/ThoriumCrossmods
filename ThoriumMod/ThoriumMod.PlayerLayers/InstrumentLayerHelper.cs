using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Core.DataClasses;
using ThoriumMod.Items.BardItems;
using ThoriumMod.Items.BossThePrimordials.Rhapsodist;
using ThoriumMod.Items.Donate;

namespace ThoriumMod.PlayerLayers;

/// <summary>
/// See Explanation on how this works in <seealso cref="T:ThoriumMod.PlayerLayers.TorsoLayerHelper" />
/// </summary>
[Autoload(/*Could not decode attribute arguments.*/)]
public sealed class InstrumentLayerHelper : ModSystem
{
	public class DataHolder
	{
		public Func<PlayerDrawSet, bool> Condition { get; init; }

		public PlayerLayerData Data { get; init; }

		public PlayerLayerData GlowmaskData { get; init; }

		public DataHolder([NotNull] Func<PlayerDrawSet, bool> condition, [NotNull] PlayerLayerData data, PlayerLayerData glowmaskData = null)
		{
			Condition = condition;
			Data = data;
			GlowmaskData = glowmaskData;
		}
	}

	private static bool drawingFront;

	public static bool DrawingFront => drawingFront;

	/// <summary>
	/// Data which is accessed by condition
	/// </summary>
	public static List<DataHolder> DataByCondition { get; private set; }

	private static void RegisterData()
	{
		DataByCondition.Add(new DataHolder((PlayerDrawSet drawInfo) => drawInfo.heldItem.type == ModContent.ItemType<Sousaphone>(), new PlayerLayerData(null, (PlayerDrawSet drawInfo) => ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<Sousaphone>()).Texture + "_" + (DrawingFront ? "Front" : "Back"), (AssetRequestMode)2), (PlayerDrawSet drawInfo) => new Vector2((float)((((Entity)drawInfo.drawPlayer).direction > 0) ? (-4) : 2), (float)((drawInfo.drawPlayer.gravDir != 1f) ? 22 : 0)))));
		DataByCondition.Add(new DataHolder((PlayerDrawSet drawInfo) => drawInfo.heldItem.type == ModContent.ItemType<OnemanQuartet>(), new PlayerLayerData(null, (PlayerDrawSet drawInfo) => ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<OnemanQuartet>()).Texture + "_" + (DrawingFront ? "Front" : "Back"), (AssetRequestMode)2), (PlayerDrawSet drawInfo) => new Vector2((float)((((Entity)drawInfo.drawPlayer).direction <= 0) ? ((!DrawingFront) ? 1 : 4) : (DrawingFront ? (-6) : (-1))), (float)((drawInfo.drawPlayer.gravDir != 1f) ? 22 : 0)))));
		DataByCondition.Add(new DataHolder((PlayerDrawSet drawInfo) => drawInfo.heldItem.type == ModContent.ItemType<TheSet>(), new PlayerLayerData(null, (PlayerDrawSet drawInfo) => ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<TheSet>()).Texture + "_" + (DrawingFront ? "Front" : "Back"), (AssetRequestMode)2), (PlayerDrawSet drawInfo) => new Vector2((float)((((Entity)drawInfo.drawPlayer).direction > 0) ? 2 : 0), (float)((drawInfo.drawPlayer.gravDir == 1f) ? 16 : 6)))));
		DataByCondition.Add(new DataHolder((PlayerDrawSet drawInfo) => drawInfo.heldItem.type == ModContent.ItemType<Xylophone>(), new PlayerLayerData(null, (PlayerDrawSet drawInfo) => ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<Xylophone>()).Texture + "_" + (DrawingFront ? "Front" : "Back"), (AssetRequestMode)2), (PlayerDrawSet drawInfo) => new Vector2((float)((((Entity)drawInfo.drawPlayer).direction > 0) ? 6 : (-4)), (float)((drawInfo.drawPlayer.gravDir == 1f) ? 23 : (-1)))), new PlayerLayerData((Color color, PlayerDrawSet drawInfo) => new Color(255, 255, 255, 0) * 0.75f, (PlayerDrawSet drawInfo) => (!DrawingFront) ? null : ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<Xylophone>()).Texture + "_Front", (AssetRequestMode)2), (PlayerDrawSet drawInfo) => new Vector2((float)((((Entity)drawInfo.drawPlayer).direction > 0) ? 6 : (-4)), (float)((drawInfo.drawPlayer.gravDir == 1f) ? 23 : (-1))))));
		DataByCondition.Add(new DataHolder((PlayerDrawSet drawInfo) => drawInfo.heldItem.type == ModContent.ItemType<SteelDrum>(), new PlayerLayerData(null, (PlayerDrawSet drawInfo) => ModContent.Request<Texture2D>(((ModItem)ModContent.GetInstance<SteelDrum>()).Texture + "_" + (DrawingFront ? "Front" : "Back"), (AssetRequestMode)2), (PlayerDrawSet drawInfo) => new Vector2((float)((((Entity)drawInfo.drawPlayer).direction > 0) ? 19 : (-19)), (float)((drawInfo.drawPlayer.gravDir == 1f) ? 15 : 7)))));
	}

	/// <summary>
	/// Required to be called before <see cref="M:ThoriumMod.PlayerLayers.InstrumentLayerHelper.GetTexture(Terraria.DataStructures.PlayerDrawSet,Microsoft.Xna.Framework.Color@,Microsoft.Xna.Framework.Vector2@,System.Boolean)" /> so that <see cref="M:ThoriumMod.Core.DataClasses.PlayerLayerData.Extract(Terraria.DataStructures.PlayerDrawSet,Microsoft.Xna.Framework.Graphics.Texture2D@,Microsoft.Xna.Framework.Color@,Microsoft.Xna.Framework.Vector2@,System.Int32@)" /> gets <see cref="P:ThoriumMod.PlayerLayers.InstrumentLayerHelper.DrawingFront" /> for the data to act upon correctly
	/// </summary>
	public static void SetDrawingFront(bool value)
	{
		drawingFront = value;
	}

	/// <summary>
	/// Gets a texture that can be drawn
	/// </summary>
	public static Texture2D GetTexture(PlayerDrawSet drawInfo, ref Color color, ref Vector2 offset, bool glowmask = false)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		Texture2D texture = null;
		foreach (DataHolder item in DataByCondition)
		{
			if (!item.Condition(drawInfo))
			{
				continue;
			}
			PlayerLayerData data = item.Data;
			if (glowmask)
			{
				if (item.GlowmaskData == null)
				{
					continue;
				}
				data = item.GlowmaskData;
			}
			int dummy = 0;
			if (data.Extract(drawInfo, out var condTexture, ref color, ref offset, ref dummy) && condTexture != null)
			{
				texture = condTexture;
				break;
			}
		}
		return texture;
	}

	public override void Load()
	{
		DataByCondition = new List<DataHolder>();
	}

	public override void SetStaticDefaults()
	{
		RegisterData();
	}

	public override void Unload()
	{
		DataByCondition = null;
	}
}
