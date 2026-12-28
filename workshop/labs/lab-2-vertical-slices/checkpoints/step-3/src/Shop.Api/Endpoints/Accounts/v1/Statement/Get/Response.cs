namespace Shop.Api.Endpoints.Accounts.V1.Statement.Get;

public sealed record GetStatementResponse(
    int CustomerId,
    string CustomerName,
    List<StatementLine> Lines,
    decimal TotalCharged,
    decimal TotalRefunded,
    decimal NetTotal);

public sealed record StatementLine(int OrderId, DateTime Date, string Type, decimal Amount);
