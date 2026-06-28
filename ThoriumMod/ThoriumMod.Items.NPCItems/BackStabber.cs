using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace ThoriumMod.Items.NPCItems;

public class BackStabber : ModItem
{
	public override void SetDefaults()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		((ModItem)this).Item.damage = 29;
		((ModItem)this).Item.DamageType = DamageClass.Melee;
		((ModItem)this).Item.crit = 6;
		((Entity)((ModItem)this).Item).width = 40;
		((Entity)((ModItem)this).Item).height = 40;
		((ModItem)this).Item.autoReuse = true;
		((ModItem)this).Item.useTime = 14;
		((ModItem)this).Item.useAnimation = 14;
		((ModItem)this).Item.useStyle = 1;
		((ModItem)this).Item.knockBack = 2f;
		((ModItem)this).Item.value = Item.sellPrice(0, 1, 50, 0);
		((ModItem)this).Item.rare = 4;
		((ModItem)this).Item.UseSound = SoundID.Item1;
	}

	public override void HoldItem(Player player)
	{
		player.aggro -= 500;
	}

	public override void UseItemHitbox(Player player, ref Rectangle hitbox, ref bool noHitbox)
	{
		float sizeMult = 0.7f;
		hitbox.X += (int)((float)hitbox.Width * (1f - sizeMult) / 2f);
		hitbox.Width = (int)((float)hitbox.Width * sizeMult);
	}

	public override void UseStyle(Player player, Rectangle heldItemFrame)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		player.itemLocation -= (player.itemLocation - player.MountedCenter) * new Vector2(2.5f, 1f) - new Vector2(0f, 4f * player.gravDir);
	}

	public override void ModifyHitNPC(Player player, NPC target, ref HitModifiers modifiers)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if ((((Entity)player).direction > 0 && ((Entity)target).velocity.X > 0f && ((Entity)player).Center.X < ((Entity)target).Center.X) || (((Entity)player).direction < 0 && ((Entity)target).velocity.X < 0f && ((Entity)player).Center.X > ((Entity)target).Center.X))
		{
			SoundEngine.PlaySound(ref SoundID.Item71, (Vector2?)((Entity)player).position, (SoundUpdateCallback)null);
			ref StatModifier critDamage = ref modifiers.CritDamage;
			critDamage += 2f;
			((HitModifiers)(ref modifiers)).SetCrit();
		}
	}
}
