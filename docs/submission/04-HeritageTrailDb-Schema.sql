IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [AboutContents] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(160) NOT NULL,
        [Introduction] nvarchar(max) NOT NULL,
        [Mission] nvarchar(max) NOT NULL,
        [Vision] nvarchar(max) NOT NULL,
        [Values] nvarchar(1000) NULL,
        [OriginStory] nvarchar(2000) NULL,
        [ContactEmail] nvarchar(160) NULL,
        [ContactPhone] nvarchar(160) NULL,
        [SocialLinks] nvarchar(500) NULL,
        CONSTRAINT [PK_AboutContents] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [Address] nvarchar(250) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [Categories] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(80) NOT NULL,
        [Description] nvarchar(300) NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [ContactQueries] (
        [Id] int NOT NULL IDENTITY,
        [SenderName] nvarchar(120) NOT NULL,
        [Email] nvarchar(160) NOT NULL,
        [Subject] nvarchar(160) NOT NULL,
        [Message] nvarchar(3000) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [Status] int NOT NULL,
        CONSTRAINT [PK_ContactQueries] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [CategoryActivityHistories] (
        [Id] int NOT NULL IDENTITY,
        [CategoryId] int NOT NULL,
        [Action] nvarchar(80) NOT NULL,
        [Details] nvarchar(1000) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UserId] nvarchar(max) NULL,
        CONSTRAINT [PK_CategoryActivityHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CategoryActivityHistories_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [Events] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(160) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Location] nvarchar(180) NOT NULL,
        [VenueName] nvarchar(180) NULL,
        [VenueAddress] nvarchar(500) NULL,
        [LocationDescription] nvarchar(500) NULL,
        [GoogleMapsUrl] nvarchar(500) NULL,
        [VideoUrl] nvarchar(500) NULL,
        [RelatedDocumentsUrl] nvarchar(500) NULL,
        [StartAt] datetime2 NOT NULL,
        [EndAt] datetime2 NULL,
        [ImageUrl] nvarchar(500) NULL,
        [IsFeatured] bit NOT NULL,
        [Status] int NOT NULL,
        [CategoryId] int NOT NULL,
        CONSTRAINT [PK_Events] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Events_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [HeritageSites] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(160) NOT NULL,
        [ShortDescription] nvarchar(500) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Location] nvarchar(180) NOT NULL,
        [Address] nvarchar(500) NULL,
        [MainImageUrl] nvarchar(500) NULL,
        [GoogleMapsUrl] nvarchar(500) NULL,
        [IsFeatured] bit NOT NULL,
        [IsPublished] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [CategoryId] int NOT NULL,
        CONSTRAINT [PK_HeritageSites] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HeritageSites_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [EventInterests] (
        [Id] int NOT NULL IDENTITY,
        [EventId] int NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_EventInterests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EventInterests_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EventInterests_Events_EventId] FOREIGN KEY ([EventId]) REFERENCES [Events] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [Comments] (
        [Id] int NOT NULL IDENTITY,
        [Content] nvarchar(1000) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [HeritageSiteId] int NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_Comments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Comments_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Comments_HeritageSites_HeritageSiteId] FOREIGN KEY ([HeritageSiteId]) REFERENCES [HeritageSites] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE TABLE [GalleryImages] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(160) NOT NULL,
        [Description] nvarchar(500) NULL,
        [ImageUrl] nvarchar(500) NOT NULL,
        [TakenAt] datetime2 NULL,
        [HeritageSiteId] int NULL,
        CONSTRAINT [PK_GalleryImages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GalleryImages_HeritageSites_HeritageSiteId] FOREIGN KEY ([HeritageSiteId]) REFERENCES [HeritageSites] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CategoryActivityHistories_CategoryId] ON [CategoryActivityHistories] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comments_HeritageSiteId] ON [Comments] ([HeritageSiteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Comments_UserId] ON [Comments] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_EventInterests_EventId_UserId] ON [EventInterests] ([EventId], [UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EventInterests_UserId] ON [EventInterests] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Events_CategoryId] ON [Events] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GalleryImages_HeritageSiteId] ON [GalleryImages] ([HeritageSiteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_HeritageSites_CategoryId] ON [HeritageSites] ([CategoryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210141835_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210141835_InitialCreate', N'9.0.0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132149_AddHeritageDetailsAndOtherLocations'
)
BEGIN
    ALTER TABLE [HeritageSites] ADD [ArchitectureSignificance] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132149_AddHeritageDetailsAndOtherLocations'
)
BEGIN
    ALTER TABLE [HeritageSites] ADD [HistoricalBackground] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132149_AddHeritageDetailsAndOtherLocations'
)
BEGIN
    ALTER TABLE [HeritageSites] ADD [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132149_AddHeritageDetailsAndOtherLocations'
)
BEGIN
    CREATE TABLE [HeritageSiteRelations] (
        [SourceSiteId] int NOT NULL,
        [RelatedSiteId] int NOT NULL,
        CONSTRAINT [PK_HeritageSiteRelations] PRIMARY KEY ([SourceSiteId], [RelatedSiteId]),
        CONSTRAINT [FK_HeritageSiteRelations_HeritageSites_RelatedSiteId] FOREIGN KEY ([RelatedSiteId]) REFERENCES [HeritageSites] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_HeritageSiteRelations_HeritageSites_SourceSiteId] FOREIGN KEY ([SourceSiteId]) REFERENCES [HeritageSites] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132149_AddHeritageDetailsAndOtherLocations'
)
BEGIN
    CREATE TABLE [OtherLocations] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(180) NOT NULL,
        [Address] nvarchar(300) NULL,
        [Description] nvarchar(1000) NULL,
        [ImageUrl] nvarchar(500) NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_OtherLocations] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132149_AddHeritageDetailsAndOtherLocations'
)
BEGIN
    CREATE INDEX [IX_HeritageSiteRelations_RelatedSiteId] ON [HeritageSiteRelations] ([RelatedSiteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132149_AddHeritageDetailsAndOtherLocations'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212132149_AddHeritageDetailsAndOtherLocations', N'9.0.0');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [ContactQueries] ADD [RepliedAt] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [ContactQueries] ADD [RepliedBy] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [ContactQueries] ADD [ReplyContent] nvarchar(3000) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [ContactQueries] ADD [UserId] nvarchar(450) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [DateOfBirth] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [InterestArea] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [Occupation] nvarchar(120) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [Organization] nvarchar(160) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AboutContents] ADD [ContactAddress] nvarchar(300) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AboutContents] ADD [OurAchievements] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AboutContents] ADD [OurSupporters] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AboutContents] ADD [OurTeam] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AboutContents] ADD [ReadAboutUs] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [AboutContents] ADD [WhatWeDo] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    CREATE TABLE [Invitations] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [HeritageSiteId] int NOT NULL,
        [FriendEmail] nvarchar(160) NOT NULL,
        [Message] nvarchar(1000) NULL,
        [Status] nvarchar(20) NOT NULL,
        [SentAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Invitations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Invitations_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Invitations_HeritageSites_HeritageSiteId] FOREIGN KEY ([HeritageSiteId]) REFERENCES [HeritageSites] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    CREATE INDEX [IX_ContactQueries_UserId] ON [ContactQueries] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    CREATE INDEX [IX_Invitations_HeritageSiteId] ON [Invitations] ([HeritageSiteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    CREATE INDEX [IX_Invitations_UserId] ON [Invitations] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    ALTER TABLE [ContactQueries] ADD CONSTRAINT [FK_ContactQueries_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE SET NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212132650_AddUserFieldsInvitationsRepliesAndAbout', N'9.0.0');
END;

COMMIT;
GO

