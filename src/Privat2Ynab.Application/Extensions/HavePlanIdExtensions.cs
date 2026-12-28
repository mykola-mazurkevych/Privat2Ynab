using System.Linq.Expressions;

using Privat2Ynab.Application.Interfaces.Models;
using Privat2Ynab.Domain.Plans;

namespace Privat2Ynab.Application.Extensions;

internal static class HavePlanIdExtensions
{
    extension(IHavePlanId havePlanId)
    {
        public Expression<Func<Plan, bool>> GetPlanPredicate =>
            havePlanId.PlanId is { } planId
                ? plan => plan.Id == planId
                : plan => plan.IsDefault;
    }
}