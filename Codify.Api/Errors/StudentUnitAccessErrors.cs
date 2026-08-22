namespace Codify.Api.Errors;

public record StudentUnitAccessErrors
{
	public static readonly Error StudentNotFound =
		new("StudentUnitAccess.StudentNotFound", "No student was found with this code", StatusCodes.Status404NotFound);

	public static readonly Error StudentNotEligible =
		new("StudentUnitAccess.StudentNotEligible", "This user is not a student", StatusCodes.Status400BadRequest);

	public static readonly Error AlreadyHasAccess =
		new("StudentUnitAccess.AlreadyHasAccess", "This student already has active access to this unit", StatusCodes.Status409Conflict);

	public static readonly Error AccessNotFound =
		new("StudentUnitAccess.AccessNotFound", "This student does not have active access to this unit", StatusCodes.Status404NotFound);

	public static readonly Error UnitAccessDenied =
		new("StudentUnitAccess.UnitAccessDenied", "You do not have access to this unit", StatusCodes.Status403Forbidden);
}
