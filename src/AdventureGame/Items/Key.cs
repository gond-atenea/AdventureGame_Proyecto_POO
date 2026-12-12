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

    /// <summary>Usa su descripción en español: "una pesada llave de hierro negro (IRON KEY)".</summary>
    public override string Describe() => WithKeyword(Description.TrimEnd('.').ToLowerInvariant());

    public override char? MapSymbol => 'K';

    public override string? MapTile => "KE";
}
