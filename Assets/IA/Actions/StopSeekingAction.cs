using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StopSeeking", story: "[Sensor] stop seek", category: "Action", id: "0129270692d21465404bd878e4e644bd")]
public partial class StopSeekingAction : Action
{
    [SerializeReference] public BlackboardVariable<Sensor> Sensor;
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        GameObject possibleTarget = Sensor.Value.SearchTarget();
        if (possibleTarget == null)
        {
            Target.Value = possibleTarget;
            return Status.Success;
        }
        return Status.Running;
    }
    
}

