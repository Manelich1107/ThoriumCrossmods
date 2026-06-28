using System;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.PlayerLayers;

public class PlayerLayerHelper : ModSystem
{
	public delegate void DrawSittingLegsDelegate(ref PlayerDrawSet drawinfo, Texture2D textureToDraw, Color matchingColor, int shaderIndex = 0, bool glowmask = false);

	public static DrawSittingLegsDelegate DrawSittingLegsMethod { get; private set; }

	public override void Load()
	{
		MethodInfo drawSittingLegsMethodInfo = typeof(PlayerDrawLayers).GetMethod("DrawSittingLegs", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		DrawSittingLegsMethod = (DrawSittingLegsDelegate)Delegate.CreateDelegate(typeof(DrawSittingLegsDelegate), drawSittingLegsMethodInfo);
	}

	public override void Unload()
	{
		DrawSittingLegsMethod = null;
	}

	public static Vector2 GetCompositeOffset_BackArm(ref PlayerDrawSet drawInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2((float)(6 * Utils.ToDirectionInt(!((Enum)drawInfo.playerEffect).HasFlag((Enum)(object)(SpriteEffects)1))), (float)(2 * Utils.ToDirectionInt(!((Enum)drawInfo.playerEffect).HasFlag((Enum)(object)(SpriteEffects)2))));
	}

	public static Vector2 GetCompositeOffset_FrontArm(ref PlayerDrawSet drawInfo)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		return new Vector2((float)(-5 * Utils.ToDirectionInt(!((Enum)drawInfo.playerEffect).HasFlag((Enum)(object)(SpriteEffects)1))), 0f);
	}

	public static bool ShouldOverrideLegs_CheckShoes(ref PlayerDrawSet drawInfo)
	{
		if (drawInfo.drawPlayer.shoe > 0)
		{
			return Sets.OverridesLegs[drawInfo.drawPlayer.shoe];
		}
		return false;
	}
}
