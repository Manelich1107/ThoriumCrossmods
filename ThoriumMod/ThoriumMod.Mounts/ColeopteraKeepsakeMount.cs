using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.PlayerLayers;

namespace ThoriumMod.Mounts;

public class ColeopteraKeepsakeMount : ModMount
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
		((ModMount)this).MountData.spawnDust = 14;
		((ModMount)this).MountData.buff = ModContent.BuffType<ColeopteraKeepsakeBuff>();
		((ModMount)this).MountData.heightBoost = -16;
		((ModMount)this).MountData.fallDamage = 0f;
		((ModMount)this).MountData.runSpeed = 7f;
		((ModMount)this).MountData.dashSpeed = 7f;
		((ModMount)this).MountData.flightTimeMax = 90;
		((ModMount)this).MountData.fatigueMax = 1;
		((ModMount)this).MountData.jumpHeight = 15;
		((ModMount)this).MountData.acceleration = 0.25f;
		((ModMount)this).MountData.jumpSpeed = 6f;
		((ModMount)this).MountData.blockExtraJumps = false;
		((ModMount)this).MountData.totalFrames = 6;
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
		((ModMount)this).MountData.runningFrameCount = 3;
		((ModMount)this).MountData.runningFrameDelay = 15;
		((ModMount)this).MountData.runningFrameStart = 0;
		((ModMount)this).MountData.flyingFrameCount = 3;
		((ModMount)this).MountData.flyingFrameDelay = 2;
		((ModMount)this).MountData.flyingFrameStart = 3;
		((ModMount)this).MountData.inAirFrameCount = 3;
		((ModMount)this).MountData.inAirFrameDelay = 5;
		((ModMount)this).MountData.inAirFrameStart = 3;
		((ModMount)this).MountData.idleFrameCount = 1;
		((ModMount)this).MountData.idleFrameDelay = 10;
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
}
