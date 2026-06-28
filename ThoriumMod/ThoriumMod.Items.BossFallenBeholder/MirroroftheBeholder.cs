using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using ThoriumMod.Buffs;
using ThoriumMod.Utilities;

namespace ThoriumMod.Items.BossFallenBeholder;

[LegacyName(new string[] { "EyeofBeholder" })]
[AutoloadEquip(/*Could not decode attribute arguments.*/)]
public class MirroroftheBeholder : ModItem
{
	public override LocalizedText Tooltip => ((ModItem)this).Tooltip.WithFormatArgs(new object[1] { MirroroftheBeholderDebuff.EnemyDamageTakenIncrease });

	public override void SetDefaults()
	{
		((Entity)((ModItem)this).Item).width = 24;
		((Entity)((ModItem)this).Item).height = 28;
		((ModItem)this).Item.value = Item.sellPrice(0, 3, 0, 0);
		((ModItem)this).Item.rare = 5;
		((ModItem)this).Item.accessory = true;
		((ModItem)this).Item.expert = true;
	}

	public override void EquipFrameEffects(Player player, EquipType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Vector2 balloonPosition = player.GetBalloonPosition();
		Vector2 offset = default(Vector2);
		((Vector2)(ref offset))._002Ector(0f, -16f);
		float intensity = 0.15f;
		Vector2 val = balloonPosition + offset;
		Color val2 = new Color(255, 175, 175);
		Lighting.AddLight(val, ((Color)(ref val2)).ToVector3() * intensity);
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		ThoriumPlayer thoriumPlayer = player.GetThoriumPlayer();
		thoriumPlayer.accBeholderMirror = true;
		thoriumPlayer.accBeholderMirrorHidden = hideVisual;
		if (Main.myPlayer != ((Entity)player).whoAmI)
		{
			return;
		}
		Lighting.AddLight(Main.MouseWorld, 0.5f, 0.35f, 0.35f);
		Vector2 offset = default(Vector2);
		for (int u = 0; u < Main.maxNPCs; u++)
		{
			NPC target = Main.npc[u];
			int revealedType = ModContent.BuffType<MirroroftheBeholderDebuff>();
			if (!((Entity)target).active || target.buffImmune[revealedType] || !target.IsHostile() || target.HasBuff(revealedType))
			{
				continue;
			}
			if (!(((Entity)target).DistanceSQ(Main.MouseWorld) < 2500f))
			{
				Rectangle hitbox = ((Entity)target).Hitbox;
				if (!((Rectangle)(ref hitbox)).Contains(Utils.ToPoint(Main.MouseWorld)))
				{
					continue;
				}
			}
			target.AddBuff(revealedType, 300, false);
			for (int k = 0; k < 15; k++)
			{
				((Vector2)(ref offset))._002Ector((float)Main.rand.Next(-65, 66), (float)Main.rand.Next(-65, 66));
				Dust obj = Dust.NewDustDirect(((Entity)target).position + offset, ((Entity)target).width, ((Entity)target).height, 90, 0f, 0f, 0, default(Color), 1.15f);
				obj.noGravity = true;
				obj.velocity = -offset * 0.05f;
			}
		}
	}
}
