using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.PlayerLayers;
using ThoriumMod.Utilities;

namespace ThoriumMod.Mounts;

public class CyberneticSphereMount : ModMount
{
	private Asset<Texture2D> glowTexture;

	public Asset<Texture2D> GlowTexture => glowTexture ?? (glowTexture = ModContent.Request<Texture2D>(((ModMount)this).Texture + "_Glow", (AssetRequestMode)2));

	public override void SetStaticDefaults()
	{
		if (!Main.dedServ)
		{
			TransformationHeadLayer.RegisterHeadIcon(((ModMount)this).Type, new TransformationHeadLayer.HeadIconInfo
			{
				IconAsset = ModContent.Request<Texture2D>(((ModMount)this).Texture + "_HeadIcon", (AssetRequestMode)2),
				FixedDirection = (SpriteEffects)0
			});
		}
		((ModMount)this).MountData.spawnDust = 229;
		((ModMount)this).MountData.buff = ModContent.BuffType<CyberneticSphereBuff>();
		((ModMount)this).MountData.heightBoost = -16;
		((ModMount)this).MountData.fallDamage = 0f;
		((ModMount)this).MountData.runSpeed = 8f;
		((ModMount)this).MountData.dashSpeed = 8f;
		((ModMount)this).MountData.flightTimeMax = 0;
		((ModMount)this).MountData.fatigueMax = 0;
		((ModMount)this).MountData.jumpHeight = 12;
		((ModMount)this).MountData.acceleration = 0.35f;
		((ModMount)this).MountData.jumpSpeed = 6f;
		((ModMount)this).MountData.blockExtraJumps = false;
		((ModMount)this).MountData.totalFrames = 18;
		((ModMount)this).MountData.constantJump = false;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 0;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 0;
		((ModMount)this).MountData.bodyFrame = 0;
		((ModMount)this).MountData.yOffset = 0;
		((ModMount)this).MountData.playerHeadOffset = 0;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 10;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 9;
		((ModMount)this).MountData.runningFrameDelay = 5;
		((ModMount)this).MountData.runningFrameStart = 0;
		((ModMount)this).MountData.flyingFrameCount = 9;
		((ModMount)this).MountData.flyingFrameDelay = 0;
		((ModMount)this).MountData.flyingFrameStart = 0;
		((ModMount)this).MountData.inAirFrameCount = 9;
		((ModMount)this).MountData.inAirFrameDelay = 0;
		((ModMount)this).MountData.inAirFrameStart = 8;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 1;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = true;
		((ModMount)this).MountData.swimFrameCount = ((ModMount)this).MountData.inAirFrameCount;
		((ModMount)this).MountData.swimFrameDelay = ((ModMount)this).MountData.inAirFrameDelay;
		((ModMount)this).MountData.swimFrameStart = ((ModMount)this).MountData.inAirFrameStart;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.backTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.backTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		Lighting.AddLight(((Entity)player).position, 0.1f, 0.25f, 0.5f);
		Vector2 newPositionU = ((Entity)player).position;
		Vector2 newPositionR = ((Entity)player).position;
		Vector2 newPositionL = ((Entity)player).position;
		newPositionU.Y = ((Entity)player).Center.Y - (float)((Entity)player).height - 8f;
		newPositionR.X = ((Entity)player).Center.X + (float)((Entity)player).width - 6f;
		newPositionL.X = ((Entity)player).Center.X - (float)((Entity)player).width + 6f;
		if (Collision.SolidCollision(newPositionU, ((Entity)player).width, ((Entity)player).height))
		{
			((ModMount)this).MountData.flightTimeMax = 20;
		}
		if ((Collision.SolidCollision(newPositionR, ((Entity)player).width, ((Entity)player).height) && ((Entity)player).direction == 1) || (Collision.SolidCollision(newPositionL, ((Entity)player).width, ((Entity)player).height) && ((Entity)player).direction == -1))
		{
			((ModMount)this).MountData.flightTimeMax = 99999999;
		}
		else
		{
			((ModMount)this).MountData.flightTimeMax = 0;
		}
	}

	public override bool Draw(List<DrawData> playerDrawData, int drawType, Player drawPlayer, ref Texture2D texture, ref Texture2D glowTexture, ref Vector2 drawPosition, ref Rectangle frame, ref Color drawColor, ref Color glowColor, ref float rotation, ref SpriteEffects spriteEffects, ref Vector2 drawOrigin, ref float drawScale, float shadow)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (drawType != 3)
		{
			return true;
		}
		Texture2D glow = GlowTexture.Value;
		int glowFrame = drawPlayer.GetThoriumPlayer().visualFrameBall;
		int frameSize = glow.Height / 8;
		int drawX = (int)drawPosition.X;
		int drawY = (int)drawPosition.Y;
		DrawData data = default(DrawData);
		((DrawData)(ref data))._002Ector(glow, new Vector2((float)drawX, (float)drawY), (Rectangle?)new Rectangle(0, frameSize * glowFrame, glow.Width, frameSize), Color.White * (1f - shadow), 0f, new Vector2((float)glow.Width / 2f, (float)frameSize / 2f), 1f, (SpriteEffects)0, 0f);
		playerDrawData.Add(data);
		return true;
	}
}
