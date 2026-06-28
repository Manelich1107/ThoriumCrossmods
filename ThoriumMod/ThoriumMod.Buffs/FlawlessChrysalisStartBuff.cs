using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.Tracker;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class FlawlessChrysalisStartBuff : ModBuff
{
	private Asset<Texture2D> playerTexture;

	public Asset<Texture2D> PlayerTexture => playerTexture ?? (playerTexture = ModContent.Request<Texture2D>(((ModTexturedType)this).Texture + "_Texture", (AssetRequestMode)2));

	public override void SetStaticDefaults()
	{
		Main.buffNoSave[((ModBuff)this).Type] = true;
		Main.debuff[((ModBuff)this).Type] = true;
		Sets.NurseCannotRemoveDebuff[((ModBuff)this).Type] = true;
	}

	public override void Update(Player player, ref int buffIndex)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.buffFlawlessChrysalisStartVisual = true;
		thoriumPlayer.hidePlayer = true;
		player.potionDelay = 10;
		player.controlUseItem = false;
		player.controlHook = false;
		player.controlMount = false;
		player.releaseMount = false;
		if (player.mount.Active)
		{
			player.mount.Dismount(player);
		}
		player.moveSpeed = 0f;
		((Entity)player).velocity.X = 0f;
		((Entity)player).velocity.Y = 8f;
		player.aggro += 1000;
		player.endurance -= (float)FlawlessChrysalis.DamageMult / 100f;
		thoriumPlayer.lifeRecovery += FlawlessChrysalis.LifeRecovery;
		for (int i = 0; i < 3; i++)
		{
			Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 89, (float)Main.rand.Next(-5, 5), (float)Main.rand.Next(-5, 5), 0, default(Color), 0.5f).noGravity = true;
		}
		if (player.buffTime[buffIndex] <= 300)
		{
			for (int j = 0; j < 3; j++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 89, (float)Main.rand.Next(-7, 7), (float)Main.rand.Next(-7, 7), 0, default(Color), 0.7f).noGravity = true;
			}
		}
		if (player.buffTime[buffIndex] <= 90)
		{
			for (int k = 0; k < 3; k++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 89, (float)Main.rand.Next(-9, 9), (float)Main.rand.Next(-9, 9), 0, default(Color), 0.9f).noGravity = true;
			}
		}
		if (player.buffTime[buffIndex] == 5)
		{
			SoundEngine.PlaySound(ref SoundID.Item96, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			player.AddBuff(ModContent.BuffType<FlawlessChrysalisEndBuff>(), 60 * FlawlessChrysalis.DurationSeconds, true, false);
			player.AddBuff(ModContent.BuffType<FlawlessChrysalisDebuff>(), 3600 * FlawlessChrysalis.CooldownMinutes, true, false);
			for (int l = 0; l < 10; l++)
			{
				Dust.NewDustDirect(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 89, (float)Main.rand.Next(-12, 12), (float)Main.rand.Next(-12, 12), 0, default(Color), 1.2f).noGravity = true;
			}
		}
	}
}
