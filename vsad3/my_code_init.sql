CREATE TABLE IF NOT EXISTS Models (
	Id SERIAL PRIMARY KEY,
	Producer VARCHAR(100) NOT NULL,
	BodyType VARCHAR(50),
	TransType INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS Locations (
	Id SERIAL PRIMARY KEY,
	City VARCHAR(100) NOT NULL,
	Address VARCHAR(200) NOT NULL
);

CREATE TABLE IF NOT EXISTS Cars (
	VIN VARCHAR(50) PRIMARY KEY,
	Class INTEGER NOT NULL,
	RentalPrice DECIMAL(10,2) NOT NULL,
	ModelId INTEGER REFERENCES Models(Id),
	LocationId INTEGER REFERENCES Locations(Id)
);

INSERT INTO Models (Producer, BodyType, TransType) VALUES 
    ('Toyota', 'Седан', 1),
    ('Kia', 'Внедорожник', 1)
;

INSERT INTO Locations (City, Address) VALUES 
    ('Москва', 'Каширское ш., 13'),
    ('Санкт-Петербург', 'ул. Москворечье, д.2, к.2')
;

INSERT INTO Cars (VIN, Class, RentalPrice, ModelId, LocationId) VALUES 
    ('ABC', 1, 2500.50, 1, 1),
    ('DEF', 2, 4500.00, 2, 2)
;