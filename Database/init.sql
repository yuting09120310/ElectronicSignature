CREATE DATABASE IF NOT EXISTS `ElectronicSignature` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE `ElectronicSignature`;

CREATE TABLE IF NOT EXISTS `JurisdictionUnits` (
    `Id` INT AUTO_INCREMENT PRIMARY KEY,
    `Name` VARCHAR(100) NOT NULL,
    `CreatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `Departments` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `Name` VARCHAR(100) NOT NULL,
  `JurisdictionUnitId` INT NULL,
  `CreatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`JurisdictionUnitId`) REFERENCES `JurisdictionUnits`(`Id`) ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `Users` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `UserName` VARCHAR(100) NOT NULL UNIQUE,
  `DisplayName` VARCHAR(200),
  `PasswordHash` VARCHAR(512) NOT NULL,
  `DepartmentId` INT NULL,
  `IsManager` TINYINT(1) DEFAULT 0,
  `Role` VARCHAR(50) DEFAULT 'User',
  `Email` VARCHAR(200),
  `CreatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`DepartmentId`) REFERENCES `Departments`(`Id`) ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `Forms` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `Name` VARCHAR(200) NOT NULL,
  `Description` TEXT,
  `JsonSchema` LONGTEXT,
  `CreatedByUserId` INT NULL,
  `CreatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`CreatedByUserId`) REFERENCES `Users`(`Id`) ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `FormStages` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `FormId` INT NOT NULL,
  `StageOrder` INT NOT NULL,
  `StageName` VARCHAR(200),
  `ApproverDepartmentId` INT NULL,
  `ApproverUserId` INT NULL,
  `IsFinalStage` TINYINT(1) DEFAULT 0,
  `CreatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`FormId`) REFERENCES `Forms`(`Id`) ON DELETE CASCADE,
  FOREIGN KEY (`ApproverDepartmentId`) REFERENCES `Departments`(`Id`) ON DELETE SET NULL,
  FOREIGN KEY (`ApproverUserId`) REFERENCES `Users`(`Id`) ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `FormInstances` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `FormId` INT NOT NULL,
  `ApplicantUserId` INT NOT NULL,
  `CurrentStageOrder` INT DEFAULT 0,
  `Status` VARCHAR(50) DEFAULT 'Draft',
  `FormDataJson` LONGTEXT,
  `CreatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  `UpdatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  FOREIGN KEY (`FormId`) REFERENCES `Forms`(`Id`) ON DELETE CASCADE,
  FOREIGN KEY (`ApplicantUserId`) REFERENCES `Users`(`Id`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `ApprovalHistory` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `FormInstanceId` INT NOT NULL,
  `StageOrder` INT NOT NULL,
  `ApproverUserId` INT NULL,
  `Action` VARCHAR(50) NOT NULL,
  `Comment` TEXT,
  `CreatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`FormInstanceId`) REFERENCES `FormInstances`(`Id`) ON DELETE CASCADE,
  FOREIGN KEY (`ApproverUserId`) REFERENCES `Users`(`Id`) ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `FormAttachments` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `FormInstanceId` INT NOT NULL,
  `FileName` VARCHAR(500) NOT NULL,
  `FilePath` VARCHAR(1000) NOT NULL,
  `UploadedByUserId` INT NULL,
  `UploadedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  FOREIGN KEY (`FormInstanceId`) REFERENCES `FormInstances`(`Id`) ON DELETE CASCADE,
  FOREIGN KEY (`UploadedByUserId`) REFERENCES `Users`(`Id`) ON DELETE SET NULL
) ENGINE=InnoDB;

INSERT INTO `JurisdictionUnits` (`Name`) VALUES ('總經理單位'), ('董事長單位');

INSERT INTO `Departments` (`Name`, `JurisdictionUnitId`) VALUES 
('會計部', 1), ('財務部', 1), ('資訊部', 1), ('企劃部', 2), ('業務部', 2);

INSERT INTO `Users` (`UserName`, `DisplayName`, `PasswordHash`, `DepartmentId`, `IsManager`, `Role`, `Email`) VALUES
('admin', '系統管理員', '$2a$11$6BuOqjKr8LqPXUCqL.Zzju7N5xYZxZ0xK.QGqJQkZGOqLRqJqYJdO', NULL, 0, 'Admin', 'admin@company.com'),
('manager', '部門經理', '$2a$11$6BuOqjKr8LqPXUCqL.Zzju7N5xYZxZ0xK.QGqJQkZGOqLRqJqYJdO', 1, 1, 'Manager', 'manager@company.com'),
('user', '一般使用者', '$2a$11$6BuOqjKr8LqPXUCqL.Zzju7N5xYZxZ0xK.QGqJQkZGOqLRqJqYJdO', 1, 0, 'User', 'user@company.com'),
('ceo', '總經理', '$2a$11$6BuOqjKr8LqPXUCqL.Zzju7N5xYZxZ0xK.QGqJQkZGOqLRqJqYJdO', 1, 1, 'Admin', 'ceo@company.com');

-- 範例表單模板: 請購單
INSERT INTO `Forms` (`Name`, `Description`, `JsonSchema`, `CreatedByUserId`) VALUES
('請購單', '公司物品或服務採購申請表單', '{"Title":"請購單","Fields":[{"Name":"applicantName","Type":"text","Label":"申請人姓名","Required":true},{"Name":"department","Type":"text","Label":"所屬部門","Required":true},{"Name":"applicationDate","Type":"date","Label":"申請日期","Required":true},{"Name":"itemName","Type":"text","Label":"採購品名","Required":true},{"Name":"quantity","Type":"number","Label":"數量","Required":true},{"Name":"unitPrice","Type":"number","Label":"單價(元)","Required":true},{"Name":"totalAmount","Type":"number","Label":"總金額(元)","Required":true},{"Name":"supplier","Type":"text","Label":"建議供應商"},{"Name":"purpose","Type":"textarea","Label":"用途說明","Required":true},{"Name":"urgency","Type":"select","Label":"急迫性","Options":["一般","緊急","非常緊急"]},{"Name":"remarks","Type":"textarea","Label":"備註"}]}', 1);

-- 請購單簽核流程
INSERT INTO `FormStages` (`FormId`, `StageOrder`, `StageName`, `ApproverDepartmentId`, `IsFinalStage`) VALUES
(1, 1, '部門主管審核', 1, 0),
(1, 2, '財務部審核', 2, 0),
(1, 3, '總經理核准', 1, 1);

-- 範例表單模板: 請假單
INSERT INTO `Forms` (`Name`, `Description`, `JsonSchema`, `CreatedByUserId`) VALUES
('請假單', '員工請假申請表單', '{"Title":"請假單","Fields":[{"Name":"employeeName","Type":"text","Label":"姓名","Required":true},{"Name":"employeeId","Type":"text","Label":"員工編號","Required":true},{"Name":"department","Type":"text","Label":"部門","Required":true},{"Name":"leaveType","Type":"select","Label":"假別","Required":true,"Options":["事假","病假","特休","婚假","喪假","產假","陪產假"]},{"Name":"startDate","Type":"date","Label":"開始日期","Required":true},{"Name":"endDate","Type":"date","Label":"結束日期","Required":true},{"Name":"totalDays","Type":"number","Label":"請假天數","Required":true},{"Name":"reason","Type":"textarea","Label":"請假事由","Required":true},{"Name":"contactPhone","Type":"text","Label":"聯絡電話"},{"Name":"deputy","Type":"text","Label":"職務代理人"},{"Name":"remarks","Type":"textarea","Label":"備註"}]}', 1);

-- 請假單簽核流程  
INSERT INTO `FormStages` (`FormId`, `StageOrder`, `StageName`, `ApproverDepartmentId`, `IsFinalStage`) VALUES
(2, 1, '直屬主管審核', 1, 0),
(2, 2, '人資部審核', 1, 1);
