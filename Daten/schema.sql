-- Treppenlauf 2027: Schema der bestehenden Datenbank treppenlauf.db
-- Die Tabellen sind angelegt und leer. Das Programm füllt sie (A-14, A-15).

-- Gehört zur Klasse Laeufer --
CREATE TABLE IF NOT EXISTS laeufer (
                         startnummer INTEGER PRIMARY KEY,
                         vorname     TEXT    NOT NULL,
                         klasse      TEXT    NOT NULL,
                         betrieb     TEXT    NOT NULL,
                         code        TEXT    NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS scan (
                      scan_id     INTEGER PRIMARY KEY AUTOINCREMENT,
                      startnummer INTEGER NOT NULL REFERENCES laeufer (startnummer),
                      station     TEXT    NOT NULL CHECK (station IN ('EG', 'OG9')),
                      zeit        TEXT    NOT NULL            -- ISO 8601, z. B. 2027-03-12T10:03:12
);

-- Gehört zur Klasse Sponsor --
CREATE TABLE IF NOT EXISTS sponsor (
                         sponsor_id          INTEGER PRIMARY KEY AUTOINCREMENT,
                         name                TEXT    NOT NULL,
                         startnummer         INTEGER NOT NULL REFERENCES laeufer (startnummer),
                         betrag_je_10_punkte REAL    NOT NULL CHECK (betrag_je_10_punkte > 0),
                         hoechstbetrag       REAL    NOT NULL CHECK (hoechstbetrag > 0)
);

-- Gehört zur Klasse Laeufer --
CREATE TABLE IF NOT EXISTS ergebnis (
                          startnummer INTEGER PRIMARY KEY REFERENCES laeufer (startnummer),
                          aufstiege   INTEGER NOT NULL,
                          abstiege    INTEGER NOT NULL,
                          verworfen   INTEGER NOT NULL,
                          punkte      INTEGER NOT NULL,
                          spende      REAL    NOT NULL
);
