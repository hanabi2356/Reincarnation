using UnityEngine;

public interface IMonsterView
{
    public Vector2 Position { get; }
    public IPlayerTarget Target { get; }
    public void SetLinearVelocity(Vector2 velocity);
    
    
}
