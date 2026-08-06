-- Migration 001: Initial schema
-- All city-scoped tables carry Save_ID (via Cities) so multiple save files
-- represent fully independent worlds (e.g. Save A = Mumbai recovery, Save B = Delhi recovery).

CREATE TABLE IF NOT EXISTS Players (
    Player_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Player_Name TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'Mayor',
    Difficulty TEXT NOT NULL DEFAULT 'Normal',
    Created_Date TEXT NOT NULL DEFAULT (datetime('now')),
    Last_Played TEXT NOT NULL DEFAULT (datetime('now')),
    Current_City_ID INTEGER,
    FOREIGN KEY (Current_City_ID) REFERENCES Cities(City_ID) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS SaveGames (
    Save_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Player_ID INTEGER NOT NULL,
    Save_Name TEXT NOT NULL,
    Save_Type TEXT NOT NULL DEFAULT 'Manual', -- Manual, Auto, Backup
    Save_Date TEXT NOT NULL DEFAULT (datetime('now')),
    Game_Year INTEGER NOT NULL DEFAULT 1,
    Current_Date TEXT NOT NULL,
    Play_Time_Seconds INTEGER NOT NULL DEFAULT 0,
    FOREIGN KEY (Player_ID) REFERENCES Players(Player_ID) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_savegames_player ON SaveGames(Player_ID);
CREATE UNIQUE INDEX IF NOT EXISTS idx_savegames_player_name ON SaveGames(Player_ID, Save_Name);

CREATE TABLE IF NOT EXISTS Cities (
    City_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Save_ID INTEGER NOT NULL,
    City_Name TEXT NOT NULL,
    State_Name TEXT,
    Population INTEGER NOT NULL DEFAULT 0,
    Economy_Level REAL NOT NULL DEFAULT 0,
    Happiness_Level REAL NOT NULL DEFAULT 100,
    Infrastructure_Level REAL NOT NULL DEFAULT 0,
    Disaster_Status TEXT NOT NULL DEFAULT 'None',
    Climate_Type TEXT,
    FOREIGN KEY (Save_ID) REFERENCES SaveGames(Save_ID) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_cities_save ON Cities(Save_ID);

CREATE TABLE IF NOT EXISTS Families (
    Family_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Home_ID INTEGER,
    Wealth REAL NOT NULL DEFAULT 0,
    Relationship_Status TEXT
);

CREATE TABLE IF NOT EXISTS Buildings (
    Building_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Building_Type TEXT NOT NULL,
    Level INTEGER NOT NULL DEFAULT 1,
    Position_X REAL NOT NULL,
    Position_Y REAL NOT NULL,
    Condition REAL NOT NULL DEFAULT 100,
    Owner_ID INTEGER,
    Construction_Date TEXT NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE,
    FOREIGN KEY (Owner_ID) REFERENCES Citizens(Citizen_ID) ON DELETE SET NULL
);
CREATE INDEX IF NOT EXISTS idx_buildings_city ON Buildings(City_ID);

CREATE TABLE IF NOT EXISTS Citizens (
    Citizen_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Name TEXT NOT NULL,
    Age INTEGER NOT NULL,
    Gender TEXT,
    Occupation TEXT,
    Health REAL NOT NULL DEFAULT 100,
    Happiness REAL NOT NULL DEFAULT 100,
    Education REAL NOT NULL DEFAULT 0,
    Skills TEXT,        -- JSON array, e.g. ["farming","trading"]
    Income REAL NOT NULL DEFAULT 0,
    Family_ID INTEGER,
    Personality TEXT,
    Memory_Data TEXT,   -- JSON: compact list of significant life events only
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE,
    FOREIGN KEY (Family_ID) REFERENCES Families(Family_ID) ON DELETE SET NULL
);
CREATE INDEX IF NOT EXISTS idx_citizens_city ON Citizens(City_ID);
CREATE INDEX IF NOT EXISTS idx_citizens_family ON Citizens(Family_ID);

-- Families.Home_ID -> Buildings, added after Buildings exists (SQLite allows forward-declared FK above)
CREATE INDEX IF NOT EXISTS idx_families_home ON Families(Home_ID);

CREATE TABLE IF NOT EXISTS Jobs (
    Job_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    Citizen_ID INTEGER NOT NULL,
    Profession TEXT NOT NULL,
    Workplace_ID INTEGER,
    Salary REAL NOT NULL DEFAULT 0,
    Skill_Level REAL NOT NULL DEFAULT 0,
    FOREIGN KEY (Citizen_ID) REFERENCES Citizens(Citizen_ID) ON DELETE CASCADE,
    FOREIGN KEY (Workplace_ID) REFERENCES Buildings(Building_ID) ON DELETE SET NULL
);
CREATE INDEX IF NOT EXISTS idx_jobs_citizen ON Jobs(Citizen_ID);
CREATE INDEX IF NOT EXISTS idx_jobs_workplace ON Jobs(Workplace_ID);

CREATE TABLE IF NOT EXISTS Resources (
    Resource_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Food REAL NOT NULL DEFAULT 0,
    Water REAL NOT NULL DEFAULT 0,
    Energy REAL NOT NULL DEFAULT 0,
    Steel REAL NOT NULL DEFAULT 0,
    Medicine REAL NOT NULL DEFAULT 0,
    Money REAL NOT NULL DEFAULT 0,
    Fuel REAL NOT NULL DEFAULT 0,
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE
);
CREATE UNIQUE INDEX IF NOT EXISTS idx_resources_city ON Resources(City_ID);

CREATE TABLE IF NOT EXISTS Economy (
    Economy_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Tax REAL NOT NULL DEFAULT 0,
    Income REAL NOT NULL DEFAULT 0,
    Expenses REAL NOT NULL DEFAULT 0,
    Trade REAL NOT NULL DEFAULT 0,
    Market_Status TEXT,
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE
);
CREATE UNIQUE INDEX IF NOT EXISTS idx_economy_city ON Economy(City_ID);

CREATE TABLE IF NOT EXISTS Technology (
    Technology_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Technology_Name TEXT NOT NULL,
    Level INTEGER NOT NULL DEFAULT 1,
    Unlocked_Date TEXT NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_technology_city ON Technology(City_ID);

CREATE TABLE IF NOT EXISTS Elections (
    Election_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Election_Date TEXT NOT NULL,
    Candidates TEXT,   -- JSON array
    Votes TEXT,        -- JSON object {candidate: voteCount}
    Winner TEXT,
    Approval_Rating REAL,
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_elections_city ON Elections(City_ID);

CREATE TABLE IF NOT EXISTS GovernmentPolicies (
    Policy_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Government_Type TEXT NOT NULL,
    Policy_Name TEXT NOT NULL,
    Cost REAL NOT NULL DEFAULT 0,
    Effect TEXT,
    Duration_Days INTEGER,
    Enacted_Date TEXT NOT NULL DEFAULT (datetime('now')),
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_policies_city ON GovernmentPolicies(City_ID);

CREATE TABLE IF NOT EXISTS DisasterHistory (
    Disaster_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Disaster_Type TEXT NOT NULL,
    Date TEXT NOT NULL DEFAULT (datetime('now')),
    Damage_Level REAL NOT NULL DEFAULT 0,
    Recovery_Status TEXT NOT NULL DEFAULT 'Ongoing',
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_disasters_city ON DisasterHistory(City_ID);

CREATE TABLE IF NOT EXISTS HistoricalMemory (
    Event_ID INTEGER PRIMARY KEY AUTOINCREMENT,
    City_ID INTEGER NOT NULL,
    Event_Type TEXT NOT NULL,
    Description TEXT,
    Date TEXT NOT NULL DEFAULT (datetime('now')),
    Impact TEXT,
    FOREIGN KEY (City_ID) REFERENCES Cities(City_ID) ON DELETE CASCADE
);
CREATE INDEX IF NOT EXISTS idx_history_city ON HistoricalMemory(City_ID);
