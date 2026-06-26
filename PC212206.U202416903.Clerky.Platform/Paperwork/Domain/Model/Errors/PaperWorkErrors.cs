using PC212206.U202416903.Clerky.Platform.Shared.Domain.Model;

namespace PC212206.U202416903.Clerky.Platform.Paperwork.Domain.Model.Errors;

public static class PaperWorkErrors
{
    public static readonly Error ContractCreationFailed =
        new("PaperWork.ContractCreationFailed", "An error ocurred while creating the contract.");
}
