BEGIN TRANSACTION;
GO
USE [Lokivo.Db];
SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Uruchom cały skrypt w SSMS. Ponowne wykonanie pomija istniejące dane demo.
-- Nie zakłada kont Identity ani nie zmienia istniejących rekordów.
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @now datetime2 = SYSUTCDATETIME();
    DECLARE @orgs TABLE (
        OrgId uniqueidentifier PRIMARY KEY, Model nvarchar(40), Nr int
    );

    INSERT @orgs
    SELECT Id, ManagementModel, ROW_NUMBER() OVER (ORDER BY CreatedAt, Id)
    FROM dbo.Organizations
    WHERE IsActive = 1 AND DeletedAt IS NULL;

    IF EXISTS (SELECT 1 FROM @orgs WHERE Model NOT IN ('OwnProperties','OnBehalfOfOwners','Mixed'))
        THROW 50001, N'Nieznany model zarządzania.', 1;

    -- Dwa kontakty dla każdej organizacji obsługującej klientów.
    DECLARE @owners TABLE (
        OrgId uniqueidentifier, Nr int, Email nvarchar(150), OwnerId uniqueidentifier,
        FirstName nvarchar(40), LastName nvarchar(40), Phone nvarchar(20),
        PRIMARY KEY (OrgId, Nr)
    );

    INSERT @owners
    SELECT o.OrgId, v.Nr,
        CONCAT('lokivo.', LOWER(CONVERT(varchar(36),o.OrgId)), '.', v.Nr, '@example.com'),
        NULL, v.FirstName, v.LastName, v.Phone
    FROM @orgs o
    CROSS JOIN (VALUES
        ('OnBehalfOfOwners',1,N'Anna',N'Kowalska','500100101'),
        ('OnBehalfOfOwners',2,N'Michał',N'Wójcik','500100102'),
        ('Mixed',1,N'Joanna',N'Zielińska','500100103'),
        ('Mixed',2,N'Piotr',N'Nowak',NULL)
    ) v(Model,Nr,FirstName,LastName,Phone)
    WHERE o.Model = v.Model;

    INSERT dbo.PropertyOwners (Id,OrganizationId,FirstName,LastName,ContactEmail,PhoneNumber,CreatedAt,IsActive)
    SELECT NEWID(),OrgId,FirstName,LastName,Email,Phone,@now,1
    FROM @owners t
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PropertyOwners p
        WHERE p.OrganizationId=t.OrgId AND p.ContactEmail=t.Email);

    UPDATE t SET OwnerId=p.Id
    FROM @owners t JOIN dbo.PropertyOwners p
      ON p.OrganizationId=t.OrgId AND p.ContactEmail=t.Email AND p.IsActive=1 AND p.DeletedAt IS NULL;

    DECLARE @flats TABLE (
        OrgId uniqueidentifier, AddressId uniqueidentifier, OwnerId uniqueidentifier,
        OwnerNr int, Label nvarchar(50), City nvarchar(50), PostCode varchar(6),
        Street nvarchar(60), HouseNo nvarchar(10), FlatNo nvarchar(10),
        Area decimal(8,2), FloorNo int, Floors int, Lift bit, Kind varchar(20), StateName varchar(20)
    );

    -- Własne lokale mają NULL w PropertyOwnerId. W Mixed pierwszy lokal jest własny.
    INSERT @flats
    SELECT o.OrgId, NEWID(), t.OwnerId, m.OwnerNr, n.Label, c.City, c.PostCode,
        v.Street, CONVERT(nvarchar(10), 10+o.Nr), v.FlatNo, v.Area,
        v.FloorNo, v.Floors, v.Lift, v.Kind, v.StateName
    FROM @orgs o
    JOIN (VALUES (0,N'Kraków','30-001'),(1,N'Warszawa','00-001'),
                 (2,N'Wrocław','50-001'),(3,N'Gdańsk','80-001'))
        c(Nr,City,PostCode) ON c.Nr=(o.Nr-1)%4
    CROSS JOIN (VALUES
        (1,N'Lipowa','4',32.50,1,3,0,'Studio','Available'),
        (2,N'Ogrodowa','18',54.20,4,6,1,'Apartment','Available'),
        (3,N'Słoneczna','7',72.80,2,4,1,'Apartment','Maintenance')
    ) v(Nr,Street,FlatNo,Area,FloorNo,Floors,Lift,Kind,StateName)
    CROSS APPLY (SELECT CASE
        WHEN o.Model='OnBehalfOfOwners' AND v.Nr IN (1,2) THEN 1
        WHEN o.Model='OnBehalfOfOwners' THEN 2
        WHEN o.Model='Mixed' AND v.Nr>1 THEN v.Nr-1 END) m(OwnerNr)
    CROSS APPLY (SELECT CONCAT(N'Demo ',v.Nr,N' – ',c.City,N', ',v.Street,N' / ',v.FlatNo)) n(Label)
    LEFT JOIN @owners t ON t.OrgId=o.OrgId AND t.Nr=m.OwnerNr
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Properties p
        WHERE p.OrganizationId=o.OrgId AND p.InternalName LIKE CONCAT(N'Demo ',v.Nr,N' – %'));

    IF EXISTS (SELECT 1 FROM @flats WHERE OwnerNr IS NOT NULL AND OwnerId IS NULL)
        THROW 50002, N'Brak aktywnego klienta demo. Sprawdź usunięte rekordy.', 1;

    INSERT dbo.Addresses (Id,Land,City,PostCode,Street,HouseNumber,FlatNumber,CreatedAt,IsActive)
    SELECT AddressId,N'Polska',City,PostCode,Street,HouseNo,FlatNo,@now,1 FROM @flats;

    INSERT dbo.Properties (Id,OrganizationId,PropertyOwnerId,AddressId,InternalName,PropertyType,
        AreaM2,Floor,TotalFloorsInBuilding,HasElevator,PropertyStatus,CreatedAt,IsActive)
    SELECT NEWID(),OrgId,OwnerId,AddressId,Label,Kind,Area,FloorNo,Floors,Lift,StateName,@now,1
    FROM @flats;

    SELECT o.OrgId, o.Model, COUNT(p.Id) AS AktywneMieszkania,
        COUNT(p.Id)-COUNT(p.PropertyOwnerId) AS Wlasne, COUNT(p.PropertyOwnerId) AS Klientow
    FROM @orgs o LEFT JOIN dbo.Properties p ON p.OrganizationId=o.OrgId AND p.IsActive=1
    GROUP BY o.OrgId,o.Model;

    SELECT p.OrganizationId, p.Id AS PropertyId,p.InternalName,p.PropertyOwnerId,
        w.FirstName,w.LastName,p.AreaM2,p.PropertyStatus
    FROM dbo.Properties p LEFT JOIN dbo.PropertyOwners w ON w.Id=p.PropertyOwnerId
    WHERE p.IsActive=1 AND p.InternalName LIKE N'Demo [123] – %'
    ORDER BY p.OrganizationId,p.InternalName;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;


GO
USE [Lokivo.Db];
SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Uruchom cały skrypt w SSMS. Ponowne wykonanie pomija istniejące dane demo.
-- Nie zakłada kont Identity ani nie zmienia istniejących rekordów.
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @now datetime2 = SYSUTCDATETIME();
    DECLARE @orgs TABLE (
        OrgId uniqueidentifier PRIMARY KEY, Model nvarchar(40), Nr int
    );

    INSERT @orgs
    SELECT Id, ManagementModel, ROW_NUMBER() OVER (ORDER BY CreatedAt, Id)
    FROM dbo.Organizations
    WHERE IsActive = 1 AND DeletedAt IS NULL;

    IF EXISTS (SELECT 1 FROM @orgs WHERE Model NOT IN ('OwnProperties','OnBehalfOfOwners','Mixed'))
        THROW 50001, N'Nieznany model zarządzania.', 1;

    -- Dwa kontakty dla każdej organizacji obsługującej klientów.
    DECLARE @owners TABLE (
        OrgId uniqueidentifier, Nr int, Email nvarchar(150), OwnerId uniqueidentifier,
        FirstName nvarchar(40), LastName nvarchar(40), Phone nvarchar(20),
        PRIMARY KEY (OrgId, Nr)
    );

    INSERT @owners
    SELECT o.OrgId, v.Nr,
        CONCAT('lokivo.', LOWER(CONVERT(varchar(36),o.OrgId)), '.', v.Nr, '@example.com'),
        NULL, v.FirstName, v.LastName, v.Phone
    FROM @orgs o
    CROSS JOIN (VALUES
        ('OnBehalfOfOwners',1,N'Anna',N'Kowalska','500100101'),
        ('OnBehalfOfOwners',2,N'Michał',N'Wójcik','500100102'),
        ('Mixed',1,N'Joanna',N'Zielińska','500100103'),
        ('Mixed',2,N'Piotr',N'Nowak',NULL)
    ) v(Model,Nr,FirstName,LastName,Phone)
    WHERE o.Model = v.Model;

    INSERT dbo.PropertyOwners (Id,OrganizationId,FirstName,LastName,ContactEmail,PhoneNumber,CreatedAt,IsActive)
    SELECT NEWID(),OrgId,FirstName,LastName,Email,Phone,@now,1
    FROM @owners t
    WHERE NOT EXISTS (SELECT 1 FROM dbo.PropertyOwners p
        WHERE p.OrganizationId=t.OrgId AND p.ContactEmail=t.Email);

    UPDATE t SET OwnerId=p.Id
    FROM @owners t JOIN dbo.PropertyOwners p
      ON p.OrganizationId=t.OrgId AND p.ContactEmail=t.Email AND p.IsActive=1 AND p.DeletedAt IS NULL;

    DECLARE @flats TABLE (
        OrgId uniqueidentifier, AddressId uniqueidentifier, OwnerId uniqueidentifier,
        OwnerNr int, Label nvarchar(50), City nvarchar(50), PostCode varchar(6),
        Street nvarchar(60), HouseNo nvarchar(10), FlatNo nvarchar(10),
        Area decimal(8,2), FloorNo int, Floors int, Lift bit, Kind varchar(20), StateName varchar(20)
    );

    -- Własne lokale mają NULL w PropertyOwnerId. W Mixed pierwszy lokal jest własny.
    INSERT @flats
    SELECT o.OrgId, NEWID(), t.OwnerId, m.OwnerNr, n.Label, c.City, c.PostCode,
        v.Street, CONVERT(nvarchar(10), 10+o.Nr), v.FlatNo, v.Area,
        v.FloorNo, v.Floors, v.Lift, v.Kind, v.StateName
    FROM @orgs o
    JOIN (VALUES (0,N'Kraków','30-001'),(1,N'Warszawa','00-001'),
                 (2,N'Wrocław','50-001'),(3,N'Gdańsk','80-001'))
        c(Nr,City,PostCode) ON c.Nr=(o.Nr-1)%4
    CROSS JOIN (VALUES
        (1,N'Lipowa','4',32.50,1,3,0,'Studio','Available'),
        (2,N'Ogrodowa','18',54.20,4,6,1,'Apartment','Available'),
        (3,N'Słoneczna','7',72.80,2,4,1,'Apartment','Maintenance')
    ) v(Nr,Street,FlatNo,Area,FloorNo,Floors,Lift,Kind,StateName)
    CROSS APPLY (SELECT CASE
        WHEN o.Model='OnBehalfOfOwners' AND v.Nr IN (1,2) THEN 1
        WHEN o.Model='OnBehalfOfOwners' THEN 2
        WHEN o.Model='Mixed' AND v.Nr>1 THEN v.Nr-1 END) m(OwnerNr)
    CROSS APPLY (SELECT CONCAT(N'Demo ',v.Nr,N' – ',c.City,N', ',v.Street,N' / ',v.FlatNo)) n(Label)
    LEFT JOIN @owners t ON t.OrgId=o.OrgId AND t.Nr=m.OwnerNr
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Properties p
        WHERE p.OrganizationId=o.OrgId AND p.InternalName LIKE CONCAT(N'Demo ',v.Nr,N' – %'));

    IF EXISTS (SELECT 1 FROM @flats WHERE OwnerNr IS NOT NULL AND OwnerId IS NULL)
        THROW 50002, N'Brak aktywnego klienta demo. Sprawdź usunięte rekordy.', 1;

    INSERT dbo.Addresses (Id,Land,City,PostCode,Street,HouseNumber,FlatNumber,CreatedAt,IsActive)
    SELECT AddressId,N'Polska',City,PostCode,Street,HouseNo,FlatNo,@now,1 FROM @flats;

    INSERT dbo.Properties (Id,OrganizationId,PropertyOwnerId,AddressId,InternalName,PropertyType,
        AreaM2,Floor,TotalFloorsInBuilding,HasElevator,PropertyStatus,CreatedAt,IsActive)
    SELECT NEWID(),OrgId,OwnerId,AddressId,Label,Kind,Area,FloorNo,Floors,Lift,StateName,@now,1
    FROM @flats;

    SELECT o.OrgId, o.Model, COUNT(p.Id) AS AktywneMieszkania,
        COUNT(p.Id)-COUNT(p.PropertyOwnerId) AS Wlasne, COUNT(p.PropertyOwnerId) AS Klientow
    FROM @orgs o LEFT JOIN dbo.Properties p ON p.OrganizationId=o.OrgId AND p.IsActive=1
    GROUP BY o.OrgId,o.Model;

    SELECT p.OrganizationId, p.Id AS PropertyId,p.InternalName,p.PropertyOwnerId,
        w.FirstName,w.LastName,p.AreaM2,p.PropertyStatus
    FROM dbo.Properties p LEFT JOIN dbo.PropertyOwners w ON w.Id=p.PropertyOwnerId
    WHERE p.IsActive=1 AND p.InternalName LIKE N'Demo [123] – %'
    ORDER BY p.OrganizationId,p.InternalName;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;


GO
ROLLBACK TRANSACTION;
