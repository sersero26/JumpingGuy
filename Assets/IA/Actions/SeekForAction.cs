using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Seek For", story: "[Sensor] is searching", category: "Action", id: "af0ef1afbbb7757f58d1b90bd1360b81")]

public partial class SeekForAction : Action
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
        if (possibleTarget != null)
        {
            //tuvimos exito, encontramos algo

            Target.Value = possibleTarget;
            return Status.Success;
        }
        return Status.Running;
    }
}

