using Codify.Api.Contracts.Common;
using Codify.Api.Contracts.Students;

namespace Codify.Api.Services;

public interface IUserService
{
	Task<IEnumerable<UserResponse>> GetAllAsync(CancellationToken cancellationToken = default);
	Task<Result<UserResponse>> GetAsync(string userId);
	Task<Result<UserResponse>> AddAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
	Task<Result> UpdateAsync(string id, UpdateUserRequest request, CancellationToken cancellationToken = default);
	Task<Result> ToggleStatusAsync(string id);
	Task<Result> Unlock(string id);

    Task<PagedResponse<StudentResponse>> GetStudentsAsync(StudentsQueryRequest request, CancellationToken cancellationToken = default);
    Task<Result<StudentResponse>> GetStudentByCodeAsync(int studentCode, CancellationToken cancellationToken = default);

    Task<Result<UserProfileResponse>> GetProfileAsync(string userId);
	Task<Result> UpdateProfileAsync(string userId, UpdateProfileRequest request);
	//Task<Result> UpdateAvatarAsync(string userId, IFormFile avatar, CancellationToken cancellationToken = default);
	Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request);
	Task<Result> SendChangeEmailCodeAsync(string userId, string newEmail);
	Task<Result> ConfirmEmailChangeAsync(string userId, ConfirmEmailChangeRequest request);
	Task<Result> DeleteAccountAsync(string userId, string password);
}
