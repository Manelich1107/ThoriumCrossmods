using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using ThoriumMod.Buffs.Mounts;
using ThoriumMod.PlayerLayers;

namespace ThoriumMod.Mounts;

public class FakeCoinMount : ModMount
{
	public int timer;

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
		((ModMount)this).MountData.spawnDust = 57;
		((ModMount)this).MountData.buff = ModContent.BuffType<FakeCoinBuff>();
		((ModMount)this).MountData.heightBoost = -16;
		((ModMount)this).MountData.fallDamage = 0.25f;
		((ModMount)this).MountData.runSpeed = 6f;
		((ModMount)this).MountData.dashSpeed = 6f;
		((ModMount)this).MountData.flightTimeMax = 0;
		((ModMount)this).MountData.fatigueMax = 0;
		((ModMount)this).MountData.jumpHeight = 12;
		((ModMount)this).MountData.acceleration = 0.25f;
		((ModMount)this).MountData.jumpSpeed = 4f;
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
		((ModMount)this).MountData.yOffset = -6;
		((ModMount)this).MountData.playerHeadOffset = 0;
		((ModMount)this).MountData.standingFrameCount = 1;
		((ModMount)this).MountData.standingFrameDelay = 10;
		((ModMount)this).MountData.standingFrameStart = 0;
		((ModMount)this).MountData.runningFrameCount = 5;
		((ModMount)this).MountData.runningFrameDelay = 20;
		((ModMount)this).MountData.runningFrameStart = 1;
		((ModMount)this).MountData.flyingFrameCount = 1;
		((ModMount)this).MountData.flyingFrameDelay = 0;
		((ModMount)this).MountData.flyingFrameStart = 5;
		((ModMount)this).MountData.inAirFrameCount = 1;
		((ModMount)this).MountData.inAirFrameDelay = 0;
		((ModMount)this).MountData.inAirFrameStart = 5;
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

	public override void UpdateEffects(Player player)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (((Entity)player).velocity.X == 0f)
		{
			timer++;
			if (timer == 89)
			{
				for (int k = 0; k < 5; k++)
				{
					int dust = Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 31, (float)Main.rand.Next(-6, 6), (float)Main.rand.Next(-6, 6), 175, default(Color), 1f);
					Main.dust[dust].noGravity = true;
				}
			}
			if (timer >= 90)
			{
				player.aggro -= 1000;
				timer = 90;
			}
		}
		else
		{
			timer = 0;
		}
	}
}
