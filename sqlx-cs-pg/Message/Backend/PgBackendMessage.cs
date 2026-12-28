namespace Sqlx.Postgres.Message.Backend;

/// <summary>
/// Marker interface to associate a type as a message sent by the database backend. Implementors of
/// this interface should either be singleton messages with no contents or also implement the
/// <see cref="IPgBackendMessageDecoder{TMessage}"/> interface for itself to allow for decoding
/// a buffer into a new message instance.
/// </summary>
public closed record PgBackendMessage;

public record BindCompleteMessage : PgBackendMessage
{
    private BindCompleteMessage()
    {
    }

    internal static BindCompleteMessage Instance { get; } = new();
}

public record CloseCompleteMessage : PgBackendMessage
{
    private CloseCompleteMessage()
    {
    }

    internal static CloseCompleteMessage Instance { get; } = new();
}

public record NoDataMessage : PgBackendMessage
{
    private NoDataMessage()
    {
    }

    internal static NoDataMessage Instance { get; } = new();
}

public record ParameterDescriptionMessage : PgBackendMessage
{
    private ParameterDescriptionMessage()
    {
    }

    internal static ParameterDescriptionMessage Instance { get; } = new();
}

public record ParseCompleteMessage : PgBackendMessage
{
    private ParseCompleteMessage()
    {
    }

    internal static ParseCompleteMessage Instance { get; } = new();
}

public record EmptyQueryResponseMessage : PgBackendMessage
{
    private EmptyQueryResponseMessage()
    {
    }

    internal static EmptyQueryResponseMessage Instance { get; } = new();
}

public record CopyDoneMessage : PgBackendMessage
{
    private CopyDoneMessage()
    {
    }

    internal static CopyDoneMessage Instance { get; } = new();
}
