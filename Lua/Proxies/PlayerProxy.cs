using MoonSharp.Interpreter;

namespace LuaKnight;

#pragma warning disable IDE1006

internal sealed class PlayerProxy
{
    private PlayerController _player => Game.player;
    
    public bool isReady() => _player != null;
    public bool isActive() => _player.rb.isKinematic;

    public Table getPos() => LuaVector3.FromUnity(_player.t.position);

    public void setPos(Table vec) => _player.t.transform.position = LuaVector3.ToUnity(vec);
    public void setPos(float x, float y, float z) => _player.t.position = new(x, y, z);

    public Table getVel() => LuaVector3.FromUnity(_player.vel);

    public void setVel(Table vec) => _player.rb.velocity = LuaVector3.ToUnity(vec);
    public void setVel(float x, float y, float z) => _player.rb.velocity = new(x, y, z);

    public bool isDamaged() => _player.isDamaged;

    public bool isGrounded() => _player.grounder.grounded;

    public void jump() => _player.Jump();
}
