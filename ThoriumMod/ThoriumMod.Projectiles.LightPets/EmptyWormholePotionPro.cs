using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Utilities;

namespace ThoriumMod.Projectiles.LightPets;

public class EmptyWormholePotionPro : ModProjectile
{
	public byte skinChoice;

	public const int ItemFlameCountMax = 5;

	public int itemFlameCount = 5;

	public Vector2[] itemFlamePos = (Vector2[])(object)new Vector2[7];

	public override string Texture => "ThoriumMod/Empty";

	public bool HasSkin => skinChoice != 0;

	public bool TorchOut => !((Entity)((ModProjectile)this).Projectile).wet;

	public bool GlowstickOut => ((Entity)((ModProjectile)this).Projectile).wet;

	public override void SetStaticDefaults()
	{
		Main.projFrames[((ModProjectile)this).Projectile.type] = 8;
		Sets.LightPet[((ModProjectile)this).Projectile.type] = true;
		Main.projPet[((ModProjectile)this).Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		((ModProjectile)this).Projectile.CloneDefaults(111);
		((ModProjectile)this).AIType = 111;
		((Entity)((ModProjectile)this).Projectile).width = 18;
		((Entity)((ModProjectile)this).Projectile).height = 36;
		((ModProjectile)this).DrawOriginOffsetY = -6;
		((ModProjectile)this).DrawOffsetX = 0;
	}

	public override void SendExtraAI(BinaryWriter writer)
	{
		writer.Write(skinChoice);
	}

	public override void ReceiveExtraAI(BinaryReader reader)
	{
		skinChoice = reader.ReadByte();
	}

	public override bool PreDraw(ref Color lightColor)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		if (!HasSkin)
		{
			return true;
		}
		SpriteEffects effects = (SpriteEffects)(((ModProjectile)this).Projectile.spriteDirection == 1);
		string baseTexturePath = "ThoriumMod/Projectiles/LightPets/EmptyWormholePotionPro";
		Texture2D texture2D = ModContent.Request<Texture2D>(baseTexturePath + "_Wings", (AssetRequestMode)2).Value;
		int frameCount = Main.projFrames[((ModProjectile)this).Projectile.type];
		Vector2 drawPos = ((Entity)((ModProjectile)this).Projectile).Center + new Vector2((float)((ModProjectile)this).DrawOffsetX, ((ModProjectile)this).Projectile.gfxOffY) - Main.screenPosition;
		Rectangle frame = Utils.Frame(texture2D, 1, frameCount, 0, skinChoice - 1, 0, 0);
		Vector2 wingOffset = default(Vector2);
		((Vector2)(ref wingOffset))._002Ector((float)(10 * ((ModProjectile)this).Projectile.spriteDirection), 0f);
		float rotation = ((ModProjectile)this).Projectile.rotation;
		Vector2 origin = Utils.Size(frame) / 2f - new Vector2(((ModProjectile)this).DrawOriginOffsetX, (float)((ModProjectile)this).DrawOriginOffsetY);
		float scale = 1f;
		if (((ModProjectile)this).Projectile.frame == 7)
		{
			Main.EntitySpriteDraw(texture2D, drawPos + wingOffset, (Rectangle?)frame, lightColor, rotation, origin, scale, effects, 0f);
		}
		texture2D = ModContent.Request<Texture2D>(baseTexturePath + "_Skin" + skinChoice, (AssetRequestMode)2).Value;
		frame = Utils.Frame(texture2D, 1, frameCount, 0, ((ModProjectile)this).Projectile.frame, 0, 0);
		origin = Utils.Size(frame) / 2f - new Vector2(((ModProjectile)this).DrawOriginOffsetX, (float)((ModProjectile)this).DrawOriginOffsetY);
		Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, lightColor, rotation, origin, scale, effects, 0f);
		if (TorchOut)
		{
			texture2D = ModContent.Request<Texture2D>(baseTexturePath + "_TorchGlow", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, new Color(255, 255, 255, 50) * 0.8f, rotation, origin, scale, effects, 0f);
			texture2D = ModContent.Request<Texture2D>(baseTexturePath + "_TorchFlame", (AssetRequestMode)2).Value;
			Color flameColor = default(Color);
			for (int i = 0; i < itemFlamePos.Length; i++)
			{
				((Color)(ref flameColor))._002Ector(100, 100, 100, 0);
				Vector2 flameDrawPos = drawPos + itemFlamePos[i];
				Main.EntitySpriteDraw(texture2D, flameDrawPos, (Rectangle?)frame, flameColor, rotation, origin, scale, effects, 0f);
			}
		}
		else if (GlowstickOut)
		{
			texture2D = ModContent.Request<Texture2D>(baseTexturePath + "_GlowstickGlow", (AssetRequestMode)2).Value;
			Main.EntitySpriteDraw(texture2D, drawPos, (Rectangle?)frame, Color.White, rotation, origin, scale, effects, 0f);
		}
		return true;
	}

	public override void AI()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		Player obj = Main.player[((ModProjectile)this).Projectile.owner];
		ThoriumPlayer modPlayer = obj.GetThoriumPlayer();
		if (obj.dead)
		{
			modPlayer.lightPetUselessFriend = false;
		}
		if (modPlayer.lightPetUselessFriend)
		{
			((ModProjectile)this).Projectile.timeLeft = 2;
		}
		((ModProjectile)this).Projectile.rotation = 0f;
		if (((Entity)((ModProjectile)this).Projectile).velocity.X > 0f || ((Entity)((ModProjectile)this).Projectile).velocity.X < 0f)
		{
			if (((ModProjectile)this).Projectile.frame == 0)
			{
				((ModProjectile)this).Projectile.frame = 1;
			}
			Projectile projectile = ((ModProjectile)this).Projectile;
			projectile.frameCounter--;
		}
		if (TorchOut)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.9f, 0.7f, 0.6f);
			itemFlameCount--;
			if (itemFlameCount <= 0)
			{
				itemFlameCount = 5;
				for (int k = 0; k < 7; k++)
				{
					itemFlamePos[k].X = (float)Main.rand.Next(-10, 11) * 0.15f;
					itemFlamePos[k].Y = (float)Main.rand.Next(-10, 1) * 0.35f;
				}
			}
		}
		else if (GlowstickOut)
		{
			Lighting.AddLight(((Entity)((ModProjectile)this).Projectile).Center, 0.5f, 0.75f, 0.65f);
		}
		if (!HasSkin && Main.myPlayer == ((ModProjectile)this).Projectile.owner)
		{
			skinChoice = (byte)(1 + Main.rand.Next(8));
			((ModProjectile)this).Projectile.netUpdate = true;
		}
	}
}
