using System.ComponentModel.DataAnnotations;
using TrainingDay.Common.Communication;

namespace TrainingDay.Web.Services.Tests.MobileTokens
{
    public class FirebaseTokenDtoTests
    {
        [Theory]
        [InlineData("token", "en-US", "+03:00", null)]
        [InlineData("", "en-US", "+03:00", nameof(FirebaseTokenDto.Token))]
        [InlineData(" ", "en-US", "+03:00", nameof(FirebaseTokenDto.Token))]
        [InlineData("token", "", "+03:00", nameof(FirebaseTokenDto.Language))]
        [InlineData("token", "en-US", "", nameof(FirebaseTokenDto.Zone))]
        public void Validation_RejectsEmptyValues(string token, string language, string zone, string? invalidMember)
        {
            var dto = new FirebaseTokenDto { Token = token, Language = language, Zone = zone };
            var errors = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(dto, new ValidationContext(dto), errors, validateAllProperties: true);

            Assert.Equal(invalidMember is null, isValid);
            Assert.Equal(invalidMember is null ? [] : new[] { invalidMember }, errors.SelectMany(error => error.MemberNames));
        }
    }
}
