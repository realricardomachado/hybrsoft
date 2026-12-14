CREATE TABLE [Universal].[Category]
(
	[CategoryID] BIGINT NOT NULL PRIMARY KEY,
	[Name] NVARCHAR(50) NOT NULL,
	[Description] NVARCHAR(1000) NULL,
	[CreatedOn] DATETIMEOFFSET NOT NULL,
	[LastModifiedOn] DATETIMEOFFSET NULL,
	[SearchTerms] NVARCHAR(1200) NULL
)
GO
CREATE INDEX IX_Category_Name
ON [Universal].[Category] ([Name])
INCLUDE ([SearchTerms], [Description]);
GO
