namespace Codify.Api.Contracts.UnitAccess;

// Used for both Grant and Check - GrantedAt/GrantedById reflect the most
// recent access record for this (student, unit) pair even if HasAccess is
// false (i.e. the last grant was later revoked), so an admin checking a
// revoked student can still see when/by-whom the original grant happened.
public record UnitAccessResponse(int StudentCode, Guid UnitId, bool HasAccess, DateTime? GrantedAt, string? GrantedById);
