using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.PlayerLayers;

namespace ThoriumMod.Mounts;

public class GoldenScaleMount : ModMount
{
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
		((ModMount)this).MountData.spawnDust = 29;
		((ModMount)this).MountData.buff = ModContent.BuffType<GoldenScaleBuff>();
		((ModMount)this).MountData.heightBoost = -28;
		((ModMount)this).MountData.fallDamage = 1f;
		((ModMount)this).MountData.swimSpeed = 15f;
		((ModMount)this).MountData.runSpeed = 2f;
		((ModMount)this).MountData.dashSpeed = 2f;
		((ModMount)this).MountData.fatigueMax = 1;
		((ModMount)this).MountData.jumpHeight = 10;
		((ModMount)this).MountData.acceleration = 0.25f;
		((ModMount)this).MountData.jumpSpeed = 0f;
		((ModMount)this).MountData.blockExtraJumps = false;
		((ModMount)this).MountData.totalFrames = 10;
		((ModMount)this).MountData.constantJump = false;
		((ModMount)this).MountData.usesHover = true;
		int[] array = new int[((ModMount)this).MountData.totalFrames];
		for (int l = 0; l < array.Length; l++)
		{
			array[l] = 0;
		}
		((ModMount)this).MountData.playerYOffsets = array;
		((ModMount)this).MountData.xOffset = 0;
		((ModMount)this).MountData.bodyFrame = 0;
		((ModMount)this).MountData.yOffset = -2;
		((ModMount)this).MountData.playerHeadOffset = 0;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 0;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 6;
		((ModMount)this).MountData.runningFrameDelay = 5;
		((ModMount)this).MountData.runningFrameStart = 0;
		((ModMount)this).MountData.flyingFrameCount = 4;
		((ModMount)this).MountData.flyingFrameDelay = 10;
		((ModMount)this).MountData.flyingFrameStart = 6;
		((ModMount)this).MountData.inAirFrameCount = 4;
		((ModMount)this).MountData.inAirFrameDelay = 10;
		((ModMount)this).MountData.inAirFrameStart = 6;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 10;
		((ModMount)this).MountData.idleFrameStart = 0;
		((ModMount)this).MountData.idleFrameLoop = true;
		((ModMount)this).MountData.swimFrameCount = 4;
		((ModMount)this).MountData.swimFrameDelay = 10;
		((ModMount)this).MountData.swimFrameStart = 6;
		if (Main.netMode != 2)
		{
			((ModMount)this).MountData.textureWidth = Utils.Width(((ModMount)this).MountData.backTexture);
			((ModMount)this).MountData.textureHeight = Utils.Height(((ModMount)this).MountData.backTexture);
		}
	}

	public override void UpdateEffects(Player player)
	{
		if (((Entity)player).wet)
		{
			((ModMount)this).MountData.usesHover = true;
			((ModMount)this).MountData.jumpSpeed = 1f;
			((ModMount)this).MountData.runSpeed = 5f;
			((ModMount)this).MountData.dashSpeed = 5f;
			((ModMount)this).MountData.flightTimeMax = 999999;
		}
		else
		{
			((ModMount)this).MountData.usesHover = false;
			((ModMount)this).MountData.jumpSpeed = 0f;
			((ModMount)this).MountData.runSpeed = 1.5f;
			((ModMount)this).MountData.dashSpeed = 1.5f;
			((ModMount)this).MountData.flightTimeMax = 0;
		}
	}
}
