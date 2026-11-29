using TwinEdge.Levels;
using Unity.Netcode;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    public sealed partial class GameplayCharacter
    {
        // Zero is dry. A wet revision only applies to the corresponding owner life.
        readonly NetworkVariable<int> sewerWetLife = new(0, NetworkVariableReadPermission.Owner);

        internal float SewerSpeedScale => IsSpawned && IsOwner && contestGame && contestGame.CanPlay &&
            V3GameplayBootstrap.Current?.ActiveSewer && sewerWetLife.Value == ownerLife + 1
                ? SewerLayoutV3.WetSpeedScale : 1f;

        internal void SampleSewerWetServer(SewerLayoutV3 sewer, Vector3 capsuleFeet)
        {
            int life = RespawnCount.Value;
            int wet = sewer && IsCurrentLifeServer(life) && sewer.IsWet(capsuleFeet, sewerWetLife.Value == life + 1)
                ? life + 1 : 0;
            if (sewerWetLife.Value != wet) sewerWetLife.Value = wet;
        }
    }
}
