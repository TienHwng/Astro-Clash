using Unity.Netcode;
using UnityEngine;

public struct PlayerSnapshot : INetworkSerializable
{
    public Vector2 position;
    public Vector2 velocity;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref position);
        serializer.SerializeValue(ref velocity);
    }

    public PlayerSnapshot(Vector3 position, Vector3 velocity)
    {
        this.position = position;
        this.velocity = velocity;
    }
}