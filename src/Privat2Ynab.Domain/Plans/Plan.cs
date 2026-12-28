namespace Privat2Ynab.Domain.Plans;

public sealed class Plan :
    IEntity
{
    private Plan()
    {
    }

    private Plan(DateTimeOffset createdAt, Guid ynabId, string name, string token, bool isDefault) =>
        (CreatedAt, YnabId, Name, Token, IsDefault) = (createdAt, ynabId, name, token, isDefault);

    public int Id { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public Guid YnabId { get; private set; }
    public string Name { get; private set; } = null!;

    public bool IsDefault { get; private set; }
    public string Token { get; private set; } = null!;

    public static Plan Create(
        DateTimeOffset createdAt,
        Guid ynabId,
        string name,
        string token,
        bool isDefault) =>
        new(createdAt, ynabId, name, token, isDefault);
}