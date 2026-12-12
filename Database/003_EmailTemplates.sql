IF NOT EXISTS (SELECT 1 FROM dbo.EmailTemplates WHERE TemplateKey = N'user-welcome')
INSERT INTO dbo.EmailTemplates (TemplateKey, Name, Category, Subject, BodyHtml)
VALUES (
    N'user-welcome',
    N'Welcome New User',
    N'User Management',
    N'Welcome to DigisureERP - Your account is ready',
    N'<p>Dear <strong>{{RECIPIENT_NAME}}</strong>,</p>
      <p>Your DigisureERP account has been created.</p>
      <p><strong>Email:</strong> {{USER_EMAIL}}</p>
      <p><strong>Temporary Password:</strong> {{TEMP_PASSWORD}}</p>
      <p><a href="{{PORTAL_URL}}">Sign in to DigisureERP</a></p>'
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.EmailTemplates WHERE TemplateKey = N'password-reset')
INSERT INTO dbo.EmailTemplates (TemplateKey, Name, Category, Subject, BodyHtml)
VALUES (
    N'password-reset',
    N'Password Reset Link',
    N'Password Management',
    N'DigisureERP - Reset your password',
    N'<p>Dear <strong>{{RECIPIENT_NAME}}</strong>,</p>
      <p>We received a password reset request on {{REQUEST_DATE}}.</p>
      <p>This link expires in 24 hours:</p>
      <p><a href="{{RESET_LINK}}">Reset My Password</a></p>'
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.EmailTemplates WHERE TemplateKey = N'password-changed')
INSERT INTO dbo.EmailTemplates (TemplateKey, Name, Category, Subject, BodyHtml)
VALUES (
    N'password-changed',
    N'Password Changed Confirmation',
    N'Password Management',
    N'DigisureERP - Password changed',
    N'<p>Dear <strong>{{RECIPIENT_NAME}}</strong>,</p>
      <p>Your password was changed on {{REQUEST_DATE}}.</p>'
);
GO
