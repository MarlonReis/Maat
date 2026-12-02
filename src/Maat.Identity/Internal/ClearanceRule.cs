using MaatLib.Identity.Electoral;

namespace MaatLib.Identity.Internal
{
    /// <summary>Exige título regular e eleitor quite.</summary>
    internal sealed class ClearanceRule<T> : Rule<T, VoterRegistration?>
    {
        public override string Code => VoterIdErrorCodes.Clearance;

        public override string DefaultMessage => IdentityMessages.VoterIdClearance;

        protected override bool IsValid(T instance, VoterRegistration? value) => value!.IsClear;
    }
}
