using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;

namespace ThoriumMod.Core.DataClasses;

/// <summary>
/// Used for shared layer drawing to feed the separate layers
/// </summary>
public class PlayerLayerData
{
	public Func<Color, PlayerDrawSet, Color> Color { get; private set; }

	public Func<PlayerDrawSet, Asset<Texture2D>> Asset { get; private set; }

	public Func<PlayerDrawSet, Vector2> Offset { get; private set; }

	public Func<PlayerDrawSet, int> Shader { get; private set; }

	public bool HasCustomColor => Color != null;

	/// <summary>
	/// If this will piggyback the vanilla glowmask system using a glowmask below the base sheet (doubled height)
	/// </summary>
	public bool HandledByVanilla => Asset == null;

	/// <summary>
	/// Offset only applicable when drawing manually
	/// </summary>
	public bool HasOffset
	{
		get
		{
			if (!HandledByVanilla)
			{
				return Offset != null;
			}
			return false;
		}
	}

	/// <summary>
	/// Shader only applicable when drawing manually
	/// </summary>
	public bool HasShader
	{
		get
		{
			if (!HandledByVanilla)
			{
				return Shader != null;
			}
			return false;
		}
	}

	/// <summary>
	/// If <paramref name="color" /> is null, this means it will use whatever default color there is (usually white for glowmasks).
	/// If <paramref name="asset" /> is null, this means it will use vanilla code to draw the glowmask.
	/// If <paramref name="offset" /> is null, this means it will have no offset (applied to position).
	/// </summary>
	public PlayerLayerData(Func<Color, PlayerDrawSet, Color> color, Func<PlayerDrawSet, Asset<Texture2D>> asset, Func<PlayerDrawSet, Vector2> offset = null, Func<PlayerDrawSet, int> shader = null)
	{
		Color = color;
		Asset = asset;
		Offset = offset;
		Shader = shader;
	}

	/// <summary>
	/// This will return false if data is handled by vanilla. Can return true even if texture is null!
	/// </summary>
	public bool Extract(PlayerDrawSet drawInfo, out Texture2D texture, ref Color color, ref Vector2 offset, ref int shader)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		texture = null;
		if (HandledByVanilla)
		{
			return false;
		}
		if (HasCustomColor)
		{
			color = Color(color, drawInfo);
		}
		if (HasOffset)
		{
			offset = Offset(drawInfo);
		}
		if (HasShader)
		{
			shader = Shader(drawInfo);
		}
		texture = Asset(drawInfo)?.Value ?? null;
		return true;
	}
}
