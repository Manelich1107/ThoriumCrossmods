using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Rarities;
using ThoriumMod.Sounds;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.ZRemoved;

public class StoneBlue : ThoriumItem
{
	public override void SetStaticDefaults()
	{
		((ModItem)this).Item.ResearchUnlockCount = 0;
	}

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 20;
		((Entity)((ModItem)this).Item).height = 20;
		((ModItem)this).Item.useTime = 22;
		((ModItem)this).Item.useAnimation = 22;
		((ModItem)this).Item.useStyle = 4;
		((ModItem)this).Item.rare = ModContent.RarityType<BloodOrangeRarity>();
		isCheat = true;
	}

	public override void HoldItem(Player player)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		player.scope = true;
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			Lighting.AddLight(Main.MouseWorld, 0.5f, 0.75f, 1f);
		}
	}

	public override bool? UseItem(Player player)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (Main.myPlayer == ((Entity)player).whoAmI)
		{
			player.ThoriumTeleport(Main.MouseWorld);
			NetMessage.SendData(13, -1, -1, (NetworkText)null, ((Entity)player).whoAmI, 0f, 0f, 0f, 0, 0, 0);
		}
		SoundEngine.PlaySound(ref ThoriumSounds.PassbySurge, (Vector2?)((Entity)player).Center, (SoundUpdateCallback)null);
		float num102 = 50f;
		for (int i = 0; (float)i < num102; i++)
		{
			Vector2 vector12 = Vector2.UnitX * 0f;
			vector12 += -Utils.RotatedBy(Vector2.UnitY, (double)((float)i * ((float)Math.PI * 2f / num102)), default(Vector2)) * new Vector2(8f, 8f);
			vector12 = Utils.RotatedBy(vector12, (double)Utils.ToRotation(((Entity)player).velocity), default(Vector2));
			int num104 = Dust.NewDust(((Entity)player).Center, 0, 0, 172, 0f, 0f, 0, default(Color), 2.5f);
			Main.dust[num104].noGravity = true;
			Main.dust[num104].position = ((Entity)player).Center + vector12;
			Main.dust[num104].velocity = ((Entity)player).velocity * 0f + Utils.SafeNormalize(vector12, Vector2.UnitY) * 7.5f;
		}
		return true;
	}
}
