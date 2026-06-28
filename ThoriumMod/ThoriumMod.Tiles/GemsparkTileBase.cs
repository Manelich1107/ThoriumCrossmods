using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Tiles;

public abstract class GemsparkTileBase : ModTile
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_shine_Color_int _003C0_003E__Main_shine_Color_int;

		public static hook_shine_refVector3_int _003C1_003E__Main_shine_refVector3_int;
	}

	private const byte GlobalColorAdjust = 100;

	private static bool loaded;

	protected static HashSet<int> OnlineGemsparkTileTypes { get; private set; }

	public abstract bool Offline { get; }

	/// <summary>
	/// If this instance is the online tile, this is the offline tile, and vice versa
	/// </summary>
	public abstract int OtherType { get; }

	public override void Load()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		if (!loaded)
		{
			loaded = true;
			OnlineGemsparkTileTypes = new HashSet<int>();
			object obj = _003C_003EO._003C0_003E__Main_shine_Color_int;
			if (obj == null)
			{
				hook_shine_Color_int val = Main_shine_Color_int;
				_003C_003EO._003C0_003E__Main_shine_Color_int = val;
				obj = (object)val;
			}
			On_Main.shine_Color_int += (hook_shine_Color_int)obj;
			object obj2 = _003C_003EO._003C1_003E__Main_shine_refVector3_int;
			if (obj2 == null)
			{
				hook_shine_refVector3_int val2 = Main_shine_refVector3_int;
				_003C_003EO._003C1_003E__Main_shine_refVector3_int = val2;
				obj2 = (object)val2;
			}
			On_Main.shine_refVector3_int += (hook_shine_refVector3_int)obj2;
		}
	}

	public override void Unload()
	{
		loaded = false;
		OnlineGemsparkTileTypes = null;
	}

	private static void Main_shine_refVector3_int(orig_shine_refVector3_int orig, ref Vector3 newColor, int type)
	{
		orig.Invoke(ref newColor, type);
		if (OnlineGemsparkTileTypes.Contains(type))
		{
			float adjust = 20f / 51f;
			newColor.X += adjust;
			newColor.Y += adjust;
			newColor.Z += adjust;
		}
	}

	private static Color Main_shine_Color_int(orig_shine_Color_int orig, Color newColor, int type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Color color = orig.Invoke(newColor, type);
		if (OnlineGemsparkTileTypes.Contains(type))
		{
			byte adjust = 100;
			int r = ((Color)(ref newColor)).R;
			int g = ((Color)(ref newColor)).G;
			int b = ((Color)(ref newColor)).B;
			r += adjust;
			g += adjust;
			b += adjust;
			((Color)(ref color))._002Ector((int)(byte)Math.Min(r, 255), (int)(byte)Math.Min(g, 255), (int)(byte)Math.Min(b, 255), (int)((Color)(ref newColor)).A);
		}
		return color;
	}

	public sealed override void SetStaticDefaults()
	{
		if (!Offline)
		{
			Main.tileShine2[((ModBlockType)this).Type] = true;
			Main.tileLighted[((ModBlockType)this).Type] = true;
			OnlineGemsparkTileTypes.Add(((ModBlockType)this).Type);
		}
		else
		{
			ModItem modItem = ((ModType)this).Mod.GetContent<ModItem>().FirstOrDefault((ModItem m) => m.Item.createTile == OtherType);
			if (modItem != null)
			{
				((ModTile)this).RegisterItemDrop(modItem.Type, Array.Empty<int>());
			}
		}
		Main.tileSolid[((ModBlockType)this).Type] = true;
		Main.tileBrick[((ModBlockType)this).Type] = true;
		Sets.GemsparkFramingTypes[((ModBlockType)this).Type] = ((ModBlockType)this).Type;
		Sets.ForcedDirtMerging[((ModBlockType)this).Type] = true;
		SafeSetStaticDefaults();
	}

	public virtual void SafeSetStaticDefaults()
	{
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Framing.SelfFrame8Way(i, j, ((Tilemap)(ref Main.tile))[i, j], resetFrame);
		return false;
	}

	public override void HitWire(int i, int j)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Tile tile = Framing.GetTileSafely(i, j);
		if (!((Tile)(ref tile)).HasActuator)
		{
			((Tile)(ref tile)).TileType = (ushort)OtherType;
			WorldGen.SquareTileFrame(i, j, true);
			NetMessage.SendTileSquare(-1, i, j, 1, (TileChangeType)0);
		}
	}
}
