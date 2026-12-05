namespace ShoeCommerce.Services;

public sealed class AccessGuard(IAuthService auth)
{
    public async Task AdminAsync(int? actorId = null)
    {
        await ActiveAsync();
        if (!auth.IsAdmin || (actorId.HasValue && actorId != auth.CurrentUser!.UserId)) Forbidden();
    }

    public async Task StaffAsync(int? actorId = null)
    {
        await ActiveAsync();
        if (!auth.IsAdminOrEmployee || (actorId.HasValue && actorId != auth.CurrentUser!.UserId)) Forbidden();
    }

    public async Task CustomerAsync(int customerId, bool allowAdmin = false, bool allowStaff = false)
    {
        await ActiveAsync();
        if ((allowAdmin && auth.IsAdmin) || (allowStaff && auth.IsAdminOrEmployee)) return;
        if (!auth.IsCustomer || auth.CurrentUser!.UserId != customerId) Forbidden();
    }

    private async Task ActiveAsync()
    {
        if (!auth.IsAuthenticated || !await auth.ValidateSessionAsync()) Unauthenticated();
    }

    private static void Unauthenticated() => throw new UnauthorizedAccessException("Bạn cần đăng nhập để thực hiện thao tác này.");
    private static void Forbidden() => throw new ForbiddenAccessException("Bạn không có quyền thực hiện thao tác này.");
}

public sealed class ForbiddenAccessException(string message) : UnauthorizedAccessException(message)
{
}
