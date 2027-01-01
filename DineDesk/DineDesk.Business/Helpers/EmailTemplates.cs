namespace DineDesk.Business.Helpers;

public static class EmailTemplates
{
    public static string GetEmailVerificationTemplate(string firstName, string code, int expireMinutes = 5)
    {
        return $"""
            <div style="font-family: Arial, sans-serif; max-width: 520px; margin: 0 auto; padding: 24px; border: 1px solid #e5e7eb; border-radius: 12px; background-color: #ffffff;">
                <h2 style="color: #1f2024; margin-top: 0; border-bottom: 2px solid #f59e0b; padding-bottom: 10px;">
                    Dine<span style="color: #d97706;">Desk</span> E-Posta Doğrulama
                </h2>
                <p style="color: #374151;">Merhaba <strong>{firstName}</strong>,</p>
                <p style="color: #374151;">Hesabınızı aktif hale getirmek için aşağıdaki 6 haneli doğrulama kodunu uygulamaya giriniz:</p>
                <div style="background-color: #fffbeb; border: 1px dashed #d97706; border-radius: 8px; padding: 16px; text-align: center; margin: 20px 0;">
                    <span style="font-size: 28px; font-weight: bold; letter-spacing: 6px; color: #1f2024;">{code}</span>
                </div>
                <p style="font-size: 13px; color: #6b7280; margin-bottom: 0;">
                    Bu kod <strong>{expireMinutes} dakika</strong> boyunca geçerlidir. İşlemi siz başlatmadıysanız bu e-postayı dikkate almayınız.
                </p>
            </div>
            """;
    }

    public static string GetForgotPasswordTemplate(string firstName, string code, int expireMinutes = 5)
    {
        return $"""
            <div style="font-family: Arial, sans-serif; max-width: 520px; margin: 0 auto; padding: 24px; border: 1px solid #e5e7eb; border-radius: 12px; background-color: #ffffff;">
                <h2 style="color: #1f2024; margin-top: 0; border-bottom: 2px solid #dc2626; padding-bottom: 10px;">
                    Dine<span style="color: #d97706;">Desk</span> Şifre Sıfırlama
                </h2>
                <p style="color: #374151;">Merhaba <strong>{firstName}</strong>,</p>
                <p style="color: #374151;">Hesabınız için şifre sıfırlama talebi aldık. Yeni şifrenizi belirlemek için aşağıdaki 6 haneli güvenlik kodunu uygulamaya giriniz:</p>
                <div style="background-color: #fef2f2; border: 1px dashed #dc2626; border-radius: 8px; padding: 16px; text-align: center; margin: 20px 0;">
                    <span style="font-size: 28px; font-weight: bold; letter-spacing: 6px; color: #1f2024;">{code}</span>
                </div>
                <p style="font-size: 13px; color: #6b7280; margin-bottom: 0;">
                    Bu kod <strong>{expireMinutes} dakika</strong> boyunca geçerlidir. Talebi siz oluşturmadıysanız şifreniz güvendedir, bu e-postayı dikkate almayınız.
                </p>
            </div>
            """;
    }
}