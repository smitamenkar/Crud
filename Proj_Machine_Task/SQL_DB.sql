create database CrudDBMachineTask


use CrudDBMachineTask ;


CREATE TABLE Users (
    UserId INT IDENTITY PRIMARY KEY,
    UserName VARCHAR(100),
    Email VARCHAR(100),
    Mobile VARCHAR(15),
    Country VARCHAR(50),
    ImagePath VARCHAR(200),
    CreatedDate DATETIME
);

CREATE TABLE LoginUsers (
    LoginId INT IDENTITY PRIMARY KEY,
    UserName VARCHAR(50),
    Password VARCHAR(50),
    Email VARCHAR(100),
    Mobile VARCHAR(20),
    Country VARCHAR(50),
    Image VARCHAR(255) NULL,
    CreatedDate DATETIME DEFAULT GETDATE()
);



INSERT INTO LoginUsers (UserName, Password, Email, Mobile, Country, Image)
VALUES 
('Sita', 'Sita123', 'sita1@example.com', '2365789765', 'India', NULL),
('Gita', 'Gita123', 'gita1@example.com', '6543567652', 'CANADA', NULL),
('Advik', 'Adu123', 'advik@example.com', '6543567896', 'India', NULL),
('laksh', 'laksh123', 'gita1@example.com', '4345676544', 'TT', NULL);


SELECT UserName, Image FROM LoginUsers;



