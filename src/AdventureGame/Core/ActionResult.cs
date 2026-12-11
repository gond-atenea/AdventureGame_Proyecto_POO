namespace AdventureGame;

/// <summary>
/// Resultado de una acción: indica si fue aceptada y qué mensaje ve el jugador.
/// Es inmutable: solo se crea con los métodos de fábrica Ok() y Fail().
/// </summary>
public sealed class ActionResult
{
    public bool Success { get; }
    public string Message { get; }

    private ActionResult(bool success, string message)
    {
        Success = success;
        Message = message;
    }

    public static ActionResult Ok(string message) => new(true, message);

    public static ActionResult Fail(string message) => new(false, message);

    public override string ToString() => Message;
}
