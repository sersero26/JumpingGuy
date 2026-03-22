using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "StartPosition", story: "[Transform] is now [Self]", category: "Action", id: "edfdd1443e8e9e9028edc78f224d00aa")]
public partial class StartPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> Transform;
    [SerializeReference] public BlackboardVariable<GameObject> Self;

    protected override Status OnStart()
    {
        Transform.Value = Self.Value.transform.position;
        return Status.Success;
    }
    

   
}

