using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod.Items.BossForgottenOne;
using ThoriumMod.Utilities;

namespace ThoriumMod.Buffs;

public class AbyssalShellBuff : ModBuff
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
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accAbyssalShellActive = true;
		thoriumPlayer.hidePlayer = true;
		player.SetImmune(2, 0, noBlink: true);
		player.noFallDmg = true;
		player.moveSpeed = 0f;
		player.potionDelay = 10;
		player.controlUseItem = false;
		player.controlHook = false;
		player.controlMount = false;
		player.releaseMount = false;
		if (player.mount.Active)
		{
			player.mount.Dismount(player);
		}
		((Entity)player).velocity.X = 0f;
		((Entity)player).velocity.Y += 0.25f;
		player.maxFallSpeed += 2.5f;
		player.aggro -= 1000;
		if (player.buffTime[buffIndex] == 5)
		{
			player.SetImmune(60, 0);
			SoundEngine.PlaySound(ref SoundID.NPCDeath44, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			player.AddBuff(ModContent.BuffType<AbyssalShellDebuff>(), AbyssalShell.Cooldown * 60, true, false);
			player.DelBuff(buffIndex);
			buffIndex--;
			for (int k = 0; k < 10; k++)
			{
				Dust.NewDust(((Entity)player).position, ((Entity)player).width, ((Entity)player).height, 37, (float)Main.rand.Next(-4, 4), (float)Main.rand.Next(-4, 4), 50, default(Color), 1.25f);
			}
		}
	}
}
