CREATE TABLE IF NOT EXISTS Customers (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Name         TEXT NOT NULL CHECK (length(trim(Name)) > 0),
    Phone        TEXT NOT NULL,                              
    ZipCode      TEXT NOT NULL CHECK (length(ZipCode) = 8),  
    Street       TEXT NOT NULL,
    Neighborhood TEXT NOT NULL,
    City         TEXT NOT NULL,
    State        TEXT NOT NULL CHECK (length(State) = 2),
    Number       TEXT NOT NULL,                              
    Complement   TEXT NULL,
    CreatedAt    TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);
