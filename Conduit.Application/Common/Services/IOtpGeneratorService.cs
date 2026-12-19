namespace Conduit.Application.Common.Services;

public interface IOtpGeneratorService
{
    string GenerateResetCode(int length = 6);
    string GenerateUrlSafeToken(int byteLength = 32);
}