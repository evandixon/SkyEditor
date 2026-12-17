using SkyEditor.SaveEditor.ViewModels.Explorers;
using SkyEditor.SaveEditor.ViewModels.Rescue;
namespace SkyEditor.SaveEditor.ViewModels
{
    /// <summary>
    /// Synchronizes shared properties between linked active and stored Pokemon view models.
    /// </summary>
    internal static class PokemonSyncHelper
    {
        public static void SyncActiveToStored(SkyActivePokemonViewModel active, SkyStoredPokemonViewModel stored)
        {
            if (stored.IsSyncing)
            {
                return;
            }

            stored.IsSyncing = true;
            try
            {
                stored.Name = active.Name;
                CopyId(active.ID, stored.ID);
                stored.Level = active.Level;
                stored.HP = active.MaxHP;
                stored.Attack = active.Attack;
                stored.Defense = active.Defense;
                stored.SpAttack = active.SpAttack;
                stored.SpDefense = active.SpDefense;
                stored.Exp = active.Exp;
                stored.IQ = active.IQ;
                stored.Tactic = active.Tactic;
                stored.MetAt = active.MetAt;
                stored.MetFloor = active.MetFloor;
                CopyAttackToStored(active.Attack1, stored.Attack1);
                CopyAttackToStored(active.Attack2, stored.Attack2);
                CopyAttackToStored(active.Attack3, stored.Attack3);
                CopyAttackToStored(active.Attack4, stored.Attack4);
                stored.IQMap = active.IQMap;
                stored.IsValid = active.IsValid;
            }
            finally
            {
                stored.IsSyncing = false;
            }
        }

        public static void SyncStoredToActive(SkyStoredPokemonViewModel stored, SkyActivePokemonViewModel active)
        {
            if (active.IsSyncing)
            {
                return;
            }

            active.IsSyncing = true;
            try
            {
                active.Name = stored.Name;
                CopyId(stored.ID, active.ID);
                active.Level = stored.Level;
                active.MaxHP = stored.HP;
                active.CurrentHP = stored.HP;
                active.Attack = stored.Attack;
                active.Defense = stored.Defense;
                active.SpAttack = stored.SpAttack;
                active.SpDefense = stored.SpDefense;
                active.Exp = stored.Exp;
                active.IQ = stored.IQ;
                active.Tactic = stored.Tactic;
                active.MetAt = stored.MetAt;
                active.MetFloor = stored.MetFloor;
                CopyAttackToActive(stored.Attack1, active.Attack1);
                CopyAttackToActive(stored.Attack2, active.Attack2);
                CopyAttackToActive(stored.Attack3, active.Attack3);
                CopyAttackToActive(stored.Attack4, active.Attack4);
                active.IQMap = stored.IQMap;
                active.IsValid = stored.IsValid;
            }
            finally
            {
                active.IsSyncing = false;
            }
        }

        public static void SyncActiveToStored(TDActivePokemonViewModel active, TDStoredPokemonViewModel stored)
        {
            if (stored.IsSyncing)
            {
                return;
            }

            stored.IsSyncing = true;
            try
            {
                stored.Name = active.Name;
                CopyId(active.ID, stored.ID);
                stored.Level = active.Level;
                stored.HP = active.MaxHP;
                stored.Attack = active.Attack;
                stored.Defense = active.Defense;
                stored.SpAttack = active.SpAttack;
                stored.SpDefense = active.SpDefense;
                stored.Exp = active.Exp;
                stored.IQ = active.IQ;
                stored.MetAt = active.MetAt;
                stored.MetFloor = active.MetFloor;
                CopyAttackToStored(active.Attack1, stored.Attack1);
                CopyAttackToStored(active.Attack2, stored.Attack2);
                CopyAttackToStored(active.Attack3, stored.Attack3);
                CopyAttackToStored(active.Attack4, stored.Attack4);
            }
            finally
            {
                stored.IsSyncing = false;
            }
        }

        public static void SyncStoredToActive(TDStoredPokemonViewModel stored, TDActivePokemonViewModel active)
        {
            if (active.IsSyncing)
            {
                return;
            }

            active.IsSyncing = true;
            try
            {
                active.Name = stored.Name;
                CopyId(stored.ID, active.ID);
                active.Level = stored.Level;
                active.MaxHP = stored.HP;
                active.CurrentHP = stored.HP;
                active.Attack = stored.Attack;
                active.Defense = stored.Defense;
                active.SpAttack = stored.SpAttack;
                active.SpDefense = stored.SpDefense;
                active.Exp = stored.Exp;
                active.IQ = stored.IQ;
                active.MetAt = stored.MetAt;
                active.MetFloor = stored.MetFloor;
                CopyAttackToActive(stored.Attack1, active.Attack1);
                CopyAttackToActive(stored.Attack2, active.Attack2);
                CopyAttackToActive(stored.Attack3, active.Attack3);
                CopyAttackToActive(stored.Attack4, active.Attack4);
            }
            finally
            {
                active.IsSyncing = false;
            }
        }

        private static void CopyId(ExplorersPokemonIdViewModel source, ExplorersPokemonIdViewModel target)
        {
            target.PokemonId = source.PokemonId;
            target.IsFemale = source.IsFemale;
        }

        private static void CopyAttackToStored(ExplorersActiveAttackViewModel source, ExplorersAttackViewModel target)
        {
            target.MoveId = source.MoveId;
            target.PowerBoost = source.PowerBoost;
            target.IsValid = source.IsValid;
            target.IsLinked = source.IsLinked;
            target.IsSwitched = source.IsSwitched;
            target.IsSet = source.IsSet;
        }

        private static void CopyAttackToActive(ExplorersAttackViewModel source, ExplorersActiveAttackViewModel target)
        {
            target.MoveId = source.MoveId;
            target.PowerBoost = source.PowerBoost;
            target.IsValid = source.IsValid;
            target.IsLinked = source.IsLinked;
            target.IsSwitched = source.IsSwitched;
            target.IsSet = source.IsSet;
        }
    }
}
