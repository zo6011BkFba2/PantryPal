-- Drop tables if they exist (order matters due to FKs)
IF OBJECT_ID('dbo.RecipeCategoryMap', 'U') IS NOT NULL DROP TABLE dbo.RecipeCategoryMap;
IF OBJECT_ID('dbo.RecipeCategories', 'U') IS NOT NULL DROP TABLE dbo.RecipeCategories;
IF OBJECT_ID('dbo.RecipeIngredients', 'U') IS NOT NULL DROP TABLE dbo.RecipeIngredients;
IF OBJECT_ID('dbo.Recipes', 'U') IS NOT NULL DROP TABLE dbo.Recipes;
IF OBJECT_ID('dbo.ShoppingListItems', 'U') IS NOT NULL DROP TABLE dbo.ShoppingListItems;
IF OBJECT_ID('dbo.ShoppingLists', 'U') IS NOT NULL DROP TABLE dbo.ShoppingLists;
IF OBJECT_ID('dbo.ShoppingSources', 'U') IS NOT NULL DROP TABLE dbo.ShoppingSources;
IF OBJECT_ID('dbo.Pantry', 'U') IS NOT NULL DROP TABLE dbo.Pantry;
IF OBJECT_ID('dbo.Items', 'U') IS NOT NULL DROP TABLE dbo.Items;
IF OBJECT_ID('dbo.Units', 'U') IS NOT NULL DROP TABLE dbo.Units;
IF OBJECT_ID('dbo.Categories', 'U') IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID('dbo.Preferences', 'U') IS NOT NULL DROP TABLE dbo.Preferences;
IF OBJECT_ID('dbo.UserHouseholdMap', 'U') IS NOT NULL DROP TABLE dbo.UserHouseholdMap;
IF OBJECT_ID('dbo.Households', 'U') IS NOT NULL DROP TABLE dbo.Households;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;

-- Users
CREATE TABLE dbo.Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PlanType NVARCHAR(50),
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    CONSTRAINT chk_email_format CHECK (Email LIKE '%@%')
);

-- Households
CREATE TABLE dbo.Households (
    HouseholdID INT IDENTITY(1,1) PRIMARY KEY,
    HouseholdName NVARCHAR(100) NOT NULL UNIQUE,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME()
);

-- User ↔ Household Map
CREATE TABLE dbo.UserHouseholdMap (
    UserID INT NOT NULL,
    HouseholdID INT NOT NULL,
    Role NVARCHAR(20) DEFAULT 'Member',
    JoinedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    PRIMARY KEY (UserID, HouseholdID),
    FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID) ON DELETE CASCADE,
    FOREIGN KEY (HouseholdID) REFERENCES dbo.Households(HouseholdID) ON DELETE CASCADE,
    CONSTRAINT chk_role CHECK (Role IN ('Owner','Member','Viewer'))
);

-- Categories
CREATE TABLE dbo.Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE
);

-- Units
CREATE TABLE dbo.Units (
    UnitID INT IDENTITY(1,1) PRIMARY KEY,
    UnitName NVARCHAR(20) NOT NULL UNIQUE
);

-- Items
CREATE TABLE dbo.Items (
    ItemID INT IDENTITY(1,1) PRIMARY KEY,
    ItemName NVARCHAR(100) NOT NULL,
    CategoryID INT NOT NULL,
    DefaultUnitID INT NULL,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (CategoryID) REFERENCES dbo.Categories(CategoryID),
    FOREIGN KEY (DefaultUnitID) REFERENCES dbo.Units(UnitID),
    CONSTRAINT uq_item UNIQUE (ItemName, CategoryID)
);

-- Pantry
CREATE TABLE dbo.Pantry (
    PantryID INT IDENTITY(1,1) PRIMARY KEY,
    HouseholdID INT NOT NULL,
    ItemID INT NOT NULL,
    Quantity DECIMAL(12,3) NOT NULL CHECK (Quantity >= 0),
    UnitID INT NULL,
    ExpirationDate DATE NULL,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (HouseholdID) REFERENCES dbo.Households(HouseholdID) ON DELETE CASCADE,
    FOREIGN KEY (ItemID) REFERENCES dbo.Items(ItemID),
    FOREIGN KEY (UnitID) REFERENCES dbo.Units(UnitID)
);

-- ShoppingSources
CREATE TABLE dbo.ShoppingSources (
    SourceID INT IDENTITY(1,1) PRIMARY KEY,
    SourceName NVARCHAR(50) NOT NULL UNIQUE
);

-- ShoppingLists
CREATE TABLE dbo.ShoppingLists (
    ListID INT IDENTITY(1,1) PRIMARY KEY,
    HouseholdID INT NOT NULL,
    ListName NVARCHAR(100) NOT NULL,
    IsArchived BIT DEFAULT 0,
    CreatedByUserID INT NULL,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (HouseholdID) REFERENCES dbo.Households(HouseholdID) ON DELETE CASCADE,
    FOREIGN KEY (CreatedByUserID) REFERENCES dbo.Users(UserID),
    CONSTRAINT uq_list UNIQUE (HouseholdID, ListName)
);

-- ShoppingListItems
CREATE TABLE dbo.ShoppingListItems (
    ShoppingItemID INT IDENTITY(1,1) PRIMARY KEY,
    ListID INT NOT NULL,
    ItemID INT NOT NULL,
    Quantity DECIMAL(12,3) NULL CHECK (Quantity >= 0),
    UnitID INT NULL,
    SourceID INT NOT NULL,
    IsCompleted BIT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (ListID) REFERENCES dbo.ShoppingLists(ListID) ON DELETE CASCADE,
    FOREIGN KEY (ItemID) REFERENCES dbo.Items(ItemID),
    FOREIGN KEY (UnitID) REFERENCES dbo.Units(UnitID),
    FOREIGN KEY (SourceID) REFERENCES dbo.ShoppingSources(SourceID),
    CONSTRAINT uq_list_item UNIQUE (ListID, ItemID, SourceID)
);

-- Recipes
CREATE TABLE dbo.Recipes (
    RecipeID INT IDENTITY(1,1) PRIMARY KEY,
    RecipeName NVARCHAR(150) NOT NULL UNIQUE,
    Description NVARCHAR(MAX) NULL,
    CookTimeMinutes INT NULL,
    CreatedBy INT NULL,
    Servings INT DEFAULT 1 CHECK (Servings >= 1),
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserID)
);

-- RecipeIngredients
CREATE TABLE dbo.RecipeIngredients (
    RecipeIngredientID INT IDENTITY(1,1) PRIMARY KEY,
    RecipeID INT NOT NULL,
    ItemID INT NOT NULL,
    Quantity DECIMAL(12,3) NULL CHECK (Quantity >= 0),
    UnitID INT NULL,
    FOREIGN KEY (RecipeID) REFERENCES dbo.Recipes(RecipeID) ON DELETE CASCADE,
    FOREIGN KEY (ItemID) REFERENCES dbo.Items(ItemID),
    FOREIGN KEY (UnitID) REFERENCES dbo.Units(UnitID),
    CONSTRAINT uq_recipe_item UNIQUE (RecipeID, ItemID)
);

-- RecipeCategories
CREATE TABLE dbo.RecipeCategories (
    RecipeCategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(50) NOT NULL UNIQUE,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME()
);

-- RecipeCategoryMap
CREATE TABLE dbo.RecipeCategoryMap (
    RecipeID INT NOT NULL,
    RecipeCategoryID INT NOT NULL,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    PRIMARY KEY (RecipeID, RecipeCategoryID),
    FOREIGN KEY (RecipeID) REFERENCES dbo.Recipes(RecipeID) ON DELETE CASCADE,
    FOREIGN KEY (RecipeCategoryID) REFERENCES dbo.RecipeCategories(RecipeCategoryID)
);

-- Preferences
CREATE TABLE dbo.Preferences (
    PreferenceID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL UNIQUE,
    ExpirationAlertDays INT DEFAULT 3 CHECK (ExpirationAlertDays BETWEEN 0 AND 30),
    DarkMode BIT DEFAULT 0,
    CreatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 DEFAULT SYSUTCDATETIME(),
    FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID) ON DELETE CASCADE
);

-- Users
INSERT INTO dbo.Users (Name, Email, PlanType)
VALUES
('John Doe', 'john@example.com', 'Family Plan'),
('Sarah Smith', 'sarah@example.com', 'Individual');

-- Households
INSERT INTO dbo.Households (HouseholdName)
VALUES ('Default Household');

-- User ↔ Household Map
INSERT INTO dbo.UserHouseholdMap (UserID, HouseholdID, Role)
VALUES
(1, 1, 'Owner'),
(2, 1, 'Member');

-- Categories
INSERT INTO dbo.Categories (CategoryName)
VALUES
('Produce'), ('Dairy'), ('Meat'), ('Pantry'), ('Frozen');

-- Units
INSERT INTO dbo.Units (UnitName)
VALUES
('pcs'), ('g'), ('kg'), ('ml'), ('L');

-- Items
INSERT INTO dbo.Items (ItemName, CategoryID, DefaultUnitID)
VALUES
('Apples',
   (SELECT CategoryID FROM dbo.Categories WHERE CategoryName='Produce'),
   (SELECT UnitID FROM dbo.Units WHERE UnitName='pcs')),
('Milk',
   (SELECT CategoryID FROM dbo.Categories WHERE CategoryName='Dairy'),
   (SELECT UnitID FROM dbo.Units WHERE UnitName='L')),
('Chicken Breast',
   (SELECT CategoryID FROM dbo.Categories WHERE CategoryName='Meat'),
   (SELECT UnitID FROM dbo.Units WHERE UnitName='g')),
('Carrots',
   (SELECT CategoryID FROM dbo.Categories WHERE CategoryName='Produce'),
   (SELECT UnitID FROM dbo.Units WHERE UnitName='g'));

-- Shopping Sources
INSERT INTO dbo.ShoppingSources (SourceName)
VALUES ('auto'), ('manual');

-- Shopping List (needed before ShoppingListItems)
INSERT INTO dbo.ShoppingLists (HouseholdID, ListName, CreatedByUserID)
VALUES (1, 'Default List', 1);

-- Pantry
INSERT INTO dbo.Pantry (HouseholdID, ItemID, Quantity, UnitID, ExpirationDate)
VALUES
(1, (SELECT ItemID FROM dbo.Items WHERE ItemName='Apples'), 5,
    (SELECT UnitID FROM dbo.Units WHERE UnitName='pcs'),
    DATEADD(DAY, 7, CAST(GETUTCDATE() AS DATE))),
(1, (SELECT ItemID FROM dbo.Items WHERE ItemName='Carrots'), 200,
    (SELECT UnitID FROM dbo.Units WHERE UnitName='g'),
    DATEADD(DAY, 2, CAST(GETUTCDATE() AS DATE))),
(1, (SELECT ItemID FROM dbo.Items WHERE ItemName='Milk'), 1,
    (SELECT UnitID FROM dbo.Units WHERE UnitName='L'),
    DATEADD(DAY, 1, CAST(GETUTCDATE() AS DATE))),
(1, (SELECT ItemID FROM dbo.Items WHERE ItemName='Chicken Breast'), 500,
    (SELECT UnitID FROM dbo.Units WHERE UnitName='g'),
    DATEADD(DAY, -2, CAST(GETUTCDATE() AS DATE)));

-- Shopping List Items
INSERT INTO dbo.ShoppingListItems (ListID, ItemID, Quantity, UnitID, SourceID, IsCompleted)
VALUES
(1, (SELECT ItemID FROM dbo.Items WHERE ItemName='Apples'), 5,
    (SELECT UnitID FROM dbo.Units WHERE UnitName='pcs'),
    (SELECT SourceID FROM dbo.ShoppingSources WHERE SourceName='auto'), 0),
(1, (SELECT ItemID FROM dbo.Items WHERE ItemName='Carrots'), 200,
    (SELECT UnitID FROM dbo.Units WHERE UnitName='g'),
    (SELECT SourceID FROM dbo.ShoppingSources WHERE SourceName='auto'), 0),
(1, (SELECT ItemID FROM dbo.Items WHERE ItemName='Milk'), 1,
    (SELECT UnitID FROM dbo.Units WHERE UnitName='L'),
    (SELECT SourceID FROM dbo.ShoppingSources WHERE SourceName='auto'), 0),
(1, (SELECT ItemID FROM dbo.Items WHERE ItemName='Chicken Breast'), 500,
    (SELECT UnitID FROM dbo.Units WHERE UnitName='g'),
    (SELECT SourceID FROM dbo.ShoppingSources WHERE SourceName='auto'), 0);

-- Recipes
INSERT INTO dbo.Recipes (RecipeName, Description, CookTimeMinutes, CreatedBy)
VALUES
('Apple Cinnamon Oatmeal', 'Warm oatmeal with apples and milk.', 25, 1),
('Chicken Stir Fry', 'Quick stir fry with chicken and carrots.', 40, 1);

-- Recipe Ingredients
INSERT INTO dbo.RecipeIngredients (RecipeID, ItemID, Quantity, UnitID)
VALUES
((SELECT RecipeID FROM dbo.Recipes WHERE RecipeName='Apple Cinnamon Oatmeal'),
 (SELECT ItemID FROM dbo.Items WHERE ItemName='Apples'), 2,
 (SELECT UnitID FROM dbo.Units WHERE UnitName='pcs')),

((SELECT RecipeID FROM dbo.Recipes WHERE RecipeName='Apple Cinnamon Oatmeal'),
 (SELECT ItemID FROM dbo.Items WHERE ItemName='Milk'), 0.5,
 (SELECT UnitID FROM dbo.Units WHERE UnitName='L')),

((SELECT RecipeID FROM dbo.Recipes WHERE RecipeName='Chicken Stir Fry'),
 (SELECT ItemID FROM dbo.Items WHERE ItemName='Chicken Breast'), 250,
 (SELECT UnitID FROM dbo.Units WHERE UnitName='g')),

((SELECT RecipeID FROM dbo.Recipes WHERE RecipeName='Chicken Stir Fry'),
 (SELECT ItemID FROM dbo.Items WHERE ItemName='Carrots'), 100,
 (SELECT UnitID FROM dbo.Units WHERE UnitName='g'));

-- Recipe Categories
INSERT INTO dbo.RecipeCategories (CategoryName)
VALUES ('Breakfast'), ('Dinner');

-- Recipe Category Map
INSERT INTO dbo.RecipeCategoryMap (RecipeID, RecipeCategoryID)
VALUES
((SELECT RecipeID FROM dbo.Recipes WHERE RecipeName='Apple Cinnamon Oatmeal'),
 (SELECT RecipeCategoryID FROM dbo.RecipeCategories WHERE CategoryName='Breakfast')),
((SELECT RecipeID FROM dbo.Recipes WHERE RecipeName='Chicken Stir Fry'),
 (SELECT RecipeCategoryID FROM dbo.RecipeCategories WHERE CategoryName='Dinner'));

-- Preferences
INSERT INTO dbo.Preferences (UserID, ExpirationAlertDays, DarkMode)
VALUES
(1, 3, 0),
(2, 5, 1);
