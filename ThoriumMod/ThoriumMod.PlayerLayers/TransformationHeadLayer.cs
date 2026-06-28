using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.ModLoader;

namespace ThoriumMod.PlayerLayers;

public class TransformationHeadLayer : PlayerDrawLayer
{
	public class HeadIconInfo
	{
		public Asset<Texture2D> IconAsset { get; init; }

		public SpriteEffects? FixedDirection { get; init; }
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static hook_DrawPlayerInternal _003C0_003E__On_LegacyPlayerRenderer_DrawPlayerInternal;
	}

	private static bool drawingHeadOnlyThisTick;

	private static Dictionary<int, HeadIconInfo> MountTypeToInfo { get; set; }

	public override bool IsHeadLayer => true;

	public static void RegisterHeadIcon(int mountType, HeadIconInfo info)
	{
		MountTypeToInfo[mountType] = info;
	}

	public override void Load()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		MountTypeToInfo = new Dictionary<int, HeadIconInfo>();
		object obj = _003C_003EO._003C0_003E__On_LegacyPlayerRenderer_DrawPlayerInternal;
		if (obj == null)
		{
			hook_DrawPlayerInternal val = On_LegacyPlayerRenderer_DrawPlayerInternal;
			_003C_003EO._003C0_003E__On_LegacyPlayerRenderer_DrawPlayerInternal = val;
			obj = (object)val;
		}
		On_LegacyPlayerRenderer.DrawPlayerInternal += (hook_DrawPlayerInternal)obj;
	}

	private static void On_LegacyPlayerRenderer_DrawPlayerInternal(orig_DrawPlayerInternal orig, LegacyPlayerRenderer self, Camera camera, Player drawPlayer, Vector2 position, float rotation, Vector2 rotationOrigin, float shadow, float alpha, float scale, bool headOnly)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		drawingHeadOnlyThisTick = headOnly;
		orig.Invoke(self, camera, drawPlayer, position, rotation, rotationOrigin, shadow, alpha, scale, headOnly);
		drawingHeadOnlyThisTick = false;
	}

	public override void Unload()
	{
		MountTypeToInfo = null;
	}

	public override Position GetDefaultPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return (Position)new Between((PlayerDrawLayer)null, PlayerDrawLayers.Head);
	}

	public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (drawInfo.drawPlayer.mount.Active)
		{
			return MountTypeToInfo.ContainsKey(drawInfo.drawPlayer.mount.Type);
		}
		return false;
	}

	protected override void Draw(ref PlayerDrawSet drawInfo)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (drawingHeadOnlyThisTick && MountTypeToInfo.TryGetValue(drawInfo.drawPlayer.mount.Type, out var info))
		{
			Vector2 position = ((PlayerDrawSet)(ref drawInfo)).Center + new Vector2(0f, -8f) - Main.screenPosition;
			position = Utils.Floor(position);
			SpriteEffects sDir = (SpriteEffects)(((int?)info.FixedDirection) ?? ((((Entity)drawInfo.drawPlayer).direction != 1) ? 1 : 0));
			List<DrawData> drawDataCache = drawInfo.DrawDataCache;
			DrawData item = default(DrawData);
			((DrawData)(ref item))._002Ector(info.IconAsset.Value, position, (Rectangle?)null, Color.White, 0f, Utils.Size(info.IconAsset) * 0.5f, 1f, sDir, 0f);
			item.shader = drawInfo.drawPlayer.cMount;
			drawDataCache.Add(item);
		}
	}
}
