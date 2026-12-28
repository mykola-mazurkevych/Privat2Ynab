using Privat2Ynab.Application.Dtos;
using Privat2Ynab.Application.Extensions;
using Privat2Ynab.Application.Handlers.Models;
using Privat2Ynab.Application.Interfaces.Handlers;
using Privat2Ynab.Application.Interfaces.Persistence;
using Privat2Ynab.Application.Interfaces.Services;
using Privat2Ynab.Domain.Plans;

namespace Privat2Ynab.Application.Handlers;

internal sealed class PlanHandler(
    IOutput output,
    IRepository repository,
    IYnabClient ynabClient) :
    IPlanHandler
{
    public async Task ListAsync(CancellationToken cancellationToken = default)
    {
        var plans = await repository.GetAllAsync<Plan>(cancellationToken);
        var table = plans
            .Select(PlanModel.Create)
            .OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
            .ToTable(headless: false);
        output.WriteLine(table);
    }

    public async Task AddAsync(CreatePlanDto create, CancellationToken cancellationToken = default)
    {
        var ynabPlan =
            await ynabClient.GetPlanAsync(create.PlanId, create.Token, cancellationToken) ??
            throw new InvalidOperationException("Plan not found");

        var plan = Plan.Create(
            DateTimeOffset.UtcNow,
            ynabPlan.Id,
            ynabPlan.Name,
            create.Token,
            create.IsDefault);
        plan = await repository.AddAsync(plan, cancellationToken);
        output.WriteLine("Plan added:");
        output.WriteLine(PlanModel.Create(plan).ToTable());
    }

    public async Task SetDefaultAsync(int id, CancellationToken cancellationToken = default)
    {
        await repository.SetDefaultPlanAsync(id, cancellationToken);
        output.WriteLine($"Default plan set to {id}");
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        await repository.DeleteAsync<Plan>(id, cancellationToken);
        output.WriteLine($"Plan {id} deleted");
    }
}