using System.Globalization;
using System.Resources;

namespace ProductManagement.Application;

public class ValidationMessages
{
    private static readonly ResourceManager ResourceManager =
        new("ProductManagement.Application.ValidationMessages", typeof(ValidationMessages).Assembly);

    public static string Required => Get(nameof(Required));
    public static string Email => Get(nameof(Email));
    public static string Phone => Get(nameof(Phone));
    public static string StringLength => Get(nameof(StringLength));
    public static string StringLengthMin => Get(nameof(StringLengthMin));
    public static string Compare => Get(nameof(Compare));
    public static string Range => Get(nameof(Range));
    public static string FieldEmail => Get(nameof(FieldEmail));
    public static string FieldPassword => Get(nameof(FieldPassword));
    public static string FieldFullName => Get(nameof(FieldFullName));
    public static string FieldConfirmPassword => Get(nameof(FieldConfirmPassword));
    public static string FieldCurrentPassword => Get(nameof(FieldCurrentPassword));
    public static string FieldNewPassword => Get(nameof(FieldNewPassword));
    public static string FieldConfirmNewPassword => Get(nameof(FieldConfirmNewPassword));
    public static string FieldPhoneNumber => Get(nameof(FieldPhoneNumber));
    public static string FieldName => Get(nameof(FieldName));
    public static string FieldSku => Get(nameof(FieldSku));
    public static string FieldDescription => Get(nameof(FieldDescription));
    public static string FieldPrice => Get(nameof(FieldPrice));
    public static string FieldStock => Get(nameof(FieldStock));
    public static string FieldCategory => Get(nameof(FieldCategory));

    private static string Get(string name)
        => ResourceManager.GetString(name, CultureInfo.CurrentUICulture) ?? name;
}
