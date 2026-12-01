using Amazon.S3;
using Application.Auth.Commands.Send;
using Application.Auth.Commands.Verify;
using Application.Auth.Commands.VerifyAdmin;
using Application.Common.Cache;
using Application.Configs.Admin;
using Application.Interfaces.AuthVerifucationPolicy;
using Application.Interfaces.CacheService;
using Application.Interfaces.Clients.Llm;
using Application.Interfaces.Clients.Youtube;
using Application.Interfaces.Code;
using Application.Interfaces.Context;
using Application.Interfaces.Email;
using Application.Interfaces.NoteCache;
using Application.Interfaces.NotePolicy;
using Application.Interfaces.NoteRead;
using Application.Interfaces.Storage;
using Application.Interfaces.Token;
using Application.Interfaces.Translate;
using Application.Interfaces.UnitOfWork;
using Application.Interfaces.VerificationCode;
using Application.Interfaces.VideoCache;
using Application.Interfaces.VideoRead;
using Application.Interfaces.Vocabulary;
using Application.Note.Commands.CreateNote;
using Application.Note.Commands.UpdateNote;
using Application.Services.AuthVerificationPolicy;
using Application.Services.NoteCache;
using Application.Services.NotePolicy;
using Application.Services.NoteRead;
using Application.Services.VerificationCode;
using Application.Services.VideoCache;
using Application.Services.VideoRead;
using Application.Services.Vocabulary;
using Application.Settings.Cache;
using Application.Settings.Code;
using Application.Settings.RateLimit;
using Application.Subtitle.Commands.CreateSubtitle;
using Application.Subtitle.Commands.UpdateSubtitle;
using Application.Translate.Commands.Translate;
using Application.Validators.CreateNote;
using Application.Validators.CreateSubtitle;
using Application.Validators.SendVerify;
using Application.Validators.TranslateWord;
using Application.Validators.UpdateSubtitle;
using Application.Validators.VerifyCode;
using Application.Validators.VerifyCodeAdmin;
using Domain.Repositories.Note;
using Domain.Repositories.Subtitle;
using Domain.Repositories.User;
using Domain.Repositories.Video;
using FluentValidation;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.UnitOfWork;
using Infrastructure.Repositories.Note;
using Infrastructure.Repositories.Subtitle;
using Infrastructure.Repositories.User;
using Infrastructure.Repositories.Video;
using Infrastructure.Services.Cache;
using Infrastructure.Services.Code;
using Infrastructure.Services.Email.Render;
using Infrastructure.Services.Email.Smtp;
using Infrastructure.Services.Jwt;
using Infrastructure.Services.Llm;
using Infrastructure.Services.Storage;
using Infrastructure.Services.Translate;
using Infrastructure.Services.Youtube;
using Infrastructure.Settings.Email;
using Infrastructure.Settings.Jwt;
using Infrastructure.Settings.Storage;
using Infrastructure.Settings.Translate;
using Infrastructure.Settings.Youtube;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Application.Common.Llm;
using Application.Interfaces.AvatarService;
using Application.Interfaces.DictionaryLevelCalculator;
using Application.Interfaces.DictionaryLevelService;
using Application.Interfaces.ImageProcessor;
using Application.Interfaces.Llm;
using Application.Interfaces.ProfileQuery;
using Application.Interfaces.VerificationCodeSender;
using Application.Services.AvatarService;
using Application.Services.DictionaryLevelCalculator;
using Application.Services.DictionaryLevelService;
using Application.Services.Llm;
using Application.Services.ProfileQuery;
using Application.Services.VerificationCodeSender;
using Application.Settings.Llm;
using Application.User.Commands.UploadAvatar;
using Application.Validators.UpdateNote;
using Application.Validators.UploadAvatar;
using Infrastructure.Services.ImageProcessor;
using Infrastructure.Services.Llm.Groq;
using Infrastructure.Services.Llm.OpenRouter;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this  IServiceCollection services, IConfiguration configuration)
    {
        #region CONFIGURATIONS
        var jwtSettings = configuration.GetSection(nameof(JwtSettings));
        services.Configure<JwtSettings>(jwtSettings);
        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        services.Configure<S3Settings>(configuration.GetSection("S3Storage"));

        services.Configure<CacheTtlSettings>(configuration.GetSection("CacheTtl"));

        services.Configure<CodeSettings>(configuration.GetSection("RateLimit:CodeVerify"));

        services.Configure<AdminSettings>(configuration.GetSection("Admin"));

        services.Configure<YoutubeApiSettings>(configuration.GetSection("YoutubeApi"));
        services.Configure<LlmSettings>(configuration.GetSection("Llm"));

        services.Configure<MyMemoryTranslationSettings>(configuration.GetSection("MyMemoryTranslate"));

        services.Configure<RateLimitSettings>(configuration.GetSection("RateLimit"));
        #endregion

        #region PERSISTENCES
        services.AddDbContext<DataContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DataBase"), npgsql =>
            {
                npgsql.EnableRetryOnFailure();
            });
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDataContext, DataContext>();

        #endregion

        #region REPOSITORIES
        services.AddScoped<IVideoRepository, VideoRepository>();
        services.AddScoped<ISubtitleRepository, SubtitleRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<INoteRepository, NoteRepository>();
        #endregion

        #region SERVICES
        services.AddRedisService(configuration);
        services.AddSingleton<ICacheService, RedisCacheService>();

        services.AddScoped<ITokenService, JwtService>();
        services.AddJwtAuth(Options.Create(jwtSettings.Get<JwtSettings>()!));
        services.AddScoped<ICodeGenerationService, CodeGenerationService>();

        services.AddScoped<IEmailService, ResendEmailService>();
        services.AddScoped<IEmailTemplateRender, EmailTemplateRender>();

        services.AddScoped<IVocabularyService, VocabularyService>();

        services.AddScoped<INotePolicyService, NotePolicyService>();

        services.AddScoped<IAuthVerificationPolicyService, AuthVerificationPolicyService>();
        services.AddScoped<IVerificationCodeService, VerificationCodeService>();

        services.AddScoped<IVerificationCodeSenderService, VerificationCodeSenderService>();

        services.AddScoped<INoteReadService, NoteReadService>();
        services.AddScoped<IVideoReadService, VideoReadService>();

        services.AddScoped<IProfileQueryService, ProfileQueryService>();

        services.AddScoped<INoteCacheService, NoteCacheService>();
        services.AddScoped<IVideoCacheService, VideoCacheService>();

        services.AddScoped<IDictionaryLevelCalculator, DictionaryLevelCalculator>();
        services.AddScoped<IDictionaryLevelService, DictionaryLevelService>();

        services.AddScoped<IAvatarService, AvatarService>();
        services.AddScoped<IImageProcessor, ImageProcessor>();

        services.AddScoped<ILlmService, LlmService>();
        
        services.AddHttpClient<IEmailService, ResendEmailService>(client =>
        {
            client.BaseAddress = new Uri(configuration["Email:BaseUrl"]!);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {configuration["Email:ResendApiKey"]}");
        });

        services.AddHttpClient<ILlmClient, GroqClient>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<LlmSettings>>().Value;
            var provider = settings.Providers
                .First(s => s.Provider == LlmProvider.Groq.ToString());
            
            client.BaseAddress = new Uri(provider.BaseUrl);
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    provider.ApiKey);
        });

        services.AddHttpClient<ILlmClient, OpenRouterClient>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<LlmSettings>>().Value;
            var provider = settings.Providers
                .First(s => s.Provider == LlmProvider.OpenRouter.ToString());
            
            client.BaseAddress = new Uri(provider.BaseUrl);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
                "Bearer",
                provider.ApiKey);
        });

        services.AddHttpClient<ITranslateService, MyMemoryTranslateService>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<MyMemoryTranslationSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
        });

        services.AddHttpClient<IYoutubeClient, YoutubeClient>((sp, client) =>
        {
            var settings = sp.GetRequiredService<IOptions<YoutubeApiSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
        });

        services.AddScoped<IFileStorageService, S3StorageService>();

        services.AddSingleton<IAmazonS3>(sp =>
        {
            var settings = sp.GetRequiredService<IOptions<S3Settings>>().Value;

            var config = new AmazonS3Config
            {
                ServiceURL = settings.EndpointUrl,
                ForcePathStyle = true
            };

            return new AmazonS3Client(
                settings.AccessKey,
                settings.SecretKey,
                config);
        });

        #endregion

        #region VALIDATORS
        services.AddScoped<IValidator<SendAuthenticationCodeCommand>, SendVerificationsCodeCommandValidator>();
        services.AddScoped<IValidator<VerificationCodeCommand>, VerificationCodeCommandValidator>();
        services.AddScoped<IValidator<VerificationCodeAndSecretAdminCommand>, VerificationCodeAdminCommandValidator>();

        services.AddScoped<IValidator<CreateNoteCommand>, CreateNoteCommandValidator>();
        services.AddScoped<IValidator<CreateNoteWithContextCommand>, CreateNoteWithContextCommandValidator>();
        services.AddScoped<IValidator<UpdateNoteCommand>, UpdateNoteCommandValidator>();
        services.AddScoped<IValidator<CreateSubtitleCommand>, CreateSubtitleCommandValidator>();
        services.AddScoped<IValidator<UpdateSubtitleCommand>, UpdateSubtitleCommandValidator>();
        services.AddScoped<IValidator<TranslateWordCommand>, TranslateWordCommandValidator>();
        services.AddScoped<IValidator<UploadAvatarCommand>, UploadAvatarCommandValidator>();
        #endregion

        return services;
    }

    public static IServiceCollection AddRedisService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            string config = configuration.GetConnectionString("Redis")!;
            return ConnectionMultiplexer.Connect(config);
        });

        return services;
    }

    public static IServiceCollection AddJwtAuth(
        this IServiceCollection services, IOptions<JwtSettings> settings)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(settings.Value.SecretKey)),

                    ValidateIssuer = true,
                    ValidIssuer = settings.Value.Issuer,

                    ValidateAudience = true,
                    ValidAudience = settings.Value.Audience,

                    RequireExpirationTime = true,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,

                    NameClaimType = ClaimTypes.NameIdentifier,

                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var jwtSettings =
                            context.HttpContext.RequestServices.GetRequiredService<IOptions<JwtSettings>>().Value;
                        var token = context.Request.Cookies[jwtSettings.TokenName];
                        if (!string.IsNullOrEmpty(token))
                            context.Token = token;

                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        var userId = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                        if (!Guid.TryParse(userId, out _))
                        {
                            context.Fail("Неверный Id пользователя");
                            return;
                        }
                        
                        var connection = context.HttpContext.RequestServices
                            .GetRequiredService<IConnectionMultiplexer>();

                        var redis = connection.GetDatabase();

                        var jti = context.Principal?
                            .FindFirst(JwtRegisteredClaimNames.Jti)?.Value;

                        if (string.IsNullOrEmpty(jti))
                        {
                            context.Fail("token jti отсутствует");
                            return;
                        };

                        var revoked = await redis.KeyExistsAsync(CacheKeyBuilder.BuildRevokeKey(jti));
                        if (revoked)
                        {
                            context.Fail("Токен уже отозван");
                            return;
                        }
                    },
                    OnAuthenticationFailed = context =>
                    {
                        var loggerFactory = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>();

                        var logger = loggerFactory.CreateLogger("Jwt");
                        logger.LogWarning(context.Exception.Message, "Ошибка проверки JWT");

                        context.Fail("Некорректный токен");
                        return Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();

                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        
                        var jwtSettings =
                            context.HttpContext.RequestServices.GetRequiredService<IOptions<JwtSettings>>().Value;

                        if (context.Request.Cookies.ContainsKey(jwtSettings.TokenName))
                        {
                            context.Response.Cookies.Append(jwtSettings.TokenName, "", new CookieOptions
                            {
                                HttpOnly = true,
                                Secure = true,
                                SameSite = SameSiteMode.Strict,
                                Expires = DateTimeOffset.UtcNow.AddDays(-1)
                            });
                        }
                        
                        return Task.CompletedTask;
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy("AdminOnlyAccess", policy =>
            {
                policy.RequireRole("Admin");
            });
        return services;
    }
}

