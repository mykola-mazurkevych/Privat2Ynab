using System.CommandLine;

using Microsoft.Extensions.DependencyInjection;

using Privat2Ynab.Application.Dtos;
using Privat2Ynab.Application.Interfaces.Handlers;

namespace Privat2Ynab.Console.Commands;

internal static class AccountCommands
{
    extension(RootCommand rootCommand)
    {
        public RootCommand AddAccountCommands(IServiceProvider serviceProvider)
        {
            var accountHandler = serviceProvider.GetRequiredService<IAccountHandler>();

            rootCommand.Add(
                new Command("accounts")
                {
                    CreateListAccountsCommand(accountHandler),
                    CreateAddAccountCommand(accountHandler),
                    CreateSynchronizeAccountsCommand(accountHandler),
                    ////CreateUpdateAccountCommand(), // TODO: Decide if needed
                    CreateDeleteAccountCommand(accountHandler),
                });

            return rootCommand;
        }
    }

    private static Command CreateListAccountsCommand(IAccountHandler accountHandler)
    {
        var listAccountsCommand = new Command("list", "List accounts");
        listAccountsCommand.SetAction((_, cancellationToken) => accountHandler.ListAsync(cancellationToken));

        return listAccountsCommand;
    }

    private static Command CreateAddAccountCommand(IAccountHandler accountHandler)
    {
        var planIdOption = new Option<int?>("--plan-id")
        {
            Description = "Plan Id (defaults to the configured default plan)",
        };
        var ynabIdOption = new Option<Guid>("--ynab-id")
        {
            Description = "YNAB Account Id",
            Required = true,
        };
        var fileNameOption = new Option<string>("--file-name")
        {
            Description = "Statements File Name",
            Required = true,
        };

        var addAccountCommand = new Command("add", "Add new account")
        {
            planIdOption,
            ynabIdOption,
            fileNameOption,
        };

        addAccountCommand.SetAction((parseResult, cancellationToken) =>
            accountHandler.AddAsync(
                new CreateAccountDto(
                    parseResult.GetValue(planIdOption),
                    parseResult.GetRequiredValue(ynabIdOption),
                    parseResult.GetRequiredValue(fileNameOption)),
                cancellationToken));

        return addAccountCommand;
    }

    private static Command CreateDeleteAccountCommand(IAccountHandler accountHandler)
    {
        var idOption = new Option<int>("--id")
        {
            Description = "Account Id",
            Required = true,
        };

        var deleteAccountCommand = new Command("delete", "Delete existing account")
        {
            idOption,
        };

        deleteAccountCommand.SetAction((parseResult, cancellationToken) =>
            accountHandler.DeleteAsync(
                parseResult.GetRequiredValue(idOption),
                cancellationToken));

        return deleteAccountCommand;
    }

    private static Command CreateSynchronizeAccountsCommand(IAccountHandler accountHandler)
    {
        var planIdOption = new Option<int?>("--plan-id")
        {
            Description = "Plan Id to sync. Omit to sync all plans.",
        };

        var synchronizeAccountsCommand = new Command("sync", "Synchronize account names with YNAB")
        {
            planIdOption,
        };

        synchronizeAccountsCommand.SetAction((parseResult, cancellationToken) =>
            accountHandler.SynchronizeAsync(
                new FilterDto(parseResult.GetValue(planIdOption)),
                cancellationToken));

        return synchronizeAccountsCommand;
    }
}