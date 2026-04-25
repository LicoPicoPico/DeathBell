global using BTD_Mod_Helper.Extensions;
using MelonLoader;
using BTD_Mod_Helper;
using DeathBell;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using Il2CppAssets.Scripts.Models.Bloons;
using System.Collections.Generic;
using System.Linq;
using BTD_Mod_Helper.Api.Bloons;

[assembly: MelonInfo(typeof(DeathBell.DeathBell), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]

namespace DeathBell;

public class DeathBell : BloonsTD6Mod
{
    public override void OnApplicationStart()
    {
        ModHelper.Msg<DeathBell>("The Death Bell rang");
    }
    public override void OnNewGameModel(GameModel result)
    {
        foreach (var weapon in result.GetDescendants<WeaponModel>().ToList())
        {
            weapon.rate *= 1.5f;
        }

        EditBloonStats(result, "Red", 2, 0, 1, 1);
        EditBloonStats(result, "Blue", 2, 0, 1.2f, 1);
        EditBloonStats(result, "Pink", 0, 1, 1.7f, 1);

        EditBloonStats(result, "Bfb", 0, 1, 1.7f, 3);
        EditBloonStats(result, "Ddt", 8, 1, 1, 2);

        AddBloonChildren(result, "Rainbow", "Pink", 1);
        AddBloonChildren(result, "Rainbow", "Yellow", 1);
        AddBloonChildren(result, "Rainbow", "Green", 1);
        AddBloonChildren(result, "Rainbow", "Blue", 1);
        AddBloonChildren(result, "Rainbow", "Red", 1);

        AddBloonChildren(result, "Moab", "Blue", 6);
        AddBloonChildren(result, "Ddt", "Lead", 6);
        AddBloonChildren(result, "Bad", "Moab", 2);
        AddBloonChildren(result, "Bad", "Purple", 8);
    }
    private void EditBloonStats(GameModel model, string bloonType, int health, int damage, float speed, int hpMult)
    {
        foreach (var bloon in GetAllVariants(model, bloonType))
        {
            bloon.maxHealth += health;
            bloon.maxHealth *= hpMult;
            bloon.leakDamage += damage;
            bloon.speed *= speed;
        }
    }
    private void AddBloonChildren(GameModel model, string bloonType, string childType, int childAmount)
    {
        foreach (var bloon in GetAllVariants(model, bloonType))
        {
            bloon.AddToChildren(childType, childAmount);
        }
    }
    private IEnumerable<BloonModel> GetAllVariants(GameModel model, string baseName)
    {
        return model.bloons.Where(b =>
            b.baseId == baseName ||
            b.name.Contains(baseName));
    }
}