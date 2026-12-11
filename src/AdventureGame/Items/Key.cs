namespace AdventureGame;

/// <summary>
/// Llave: abre los objetos bloqueables cuyo RequiredKeyId coincide con KeyId.
/// NO implementa IUsable: se aplica automáticamente con OPEN, por eso "USE KEY" se rechaza.
/// No se consume al usarse.
/// </summary>
public sealed class Key : Item
{
    public Key(string name, string description, string keyId, params string[] aliases)
        : base(name, description, aliases)
    {
        KeyId = keyId;
    }

    public string KeyId { get; }

    public bool Unlocks(LockableObject lockable) => lockable.RequiredKeyId == KeyId;

    public override string Describe() => WithArticle(Name);

    public override char? MapSymbol => 'K';

    public override string? MapTile => "KE";
}
