INSERT INTO Antrenori (Id, Nume, Prenume, Specializare, Varsta, Email, Telefon)
VALUES
(NEWID(), 'Popescu', 'Andrei', 'Antrenamente cu greutati', 30, 'andrei.popescu@yahoo.com', '0712345678'),
(NEWID(), 'Marius', 'Negrila', 'BodyPump', 28, 'marius.negrila@yahoo.com', '0723456789'),
(NEWID(), 'Dumitru', 'Letitia', 'Pilates', 35, 'letitia.dumitru@yahoo.com.com', '0734567890');

INSERT INTO Clienti (Id, Nume, Prenume, Email, Telefon, TipAbonament)
VALUES
(NEWID(), 'Oroviceanu', 'Ruxandra', 'ruxandra15@yahoo.com', '0745678901', 'Silver'),
(NEWID(), 'Enache', 'Leonard', 'leonard44@yahoo.com', '0756789012', 'Bronze');

SELECT Id, Nume, Prenume FROM Antrenori;
SELECT Id, Nume, Prenume FROM Clienti;
-- Înlocuiește acești GUID cu cei reali din SELECT-ul de mai sus
INSERT INTO Rezervari (Id, Data, Ora, ClientId, InstructorId)
VALUES
(NEWID(), '2025-05-12', '10:00:00', '8B6DEB31-A5A4-401C-BCF2-0DEE23889328', 'DFD6A7BC-3C4B-4C51-8C1E-24E632F5B7AD'),
(NEWID(), '2025-05-13', '14:00:00', '95339FFD-70D4-4053-97C8-69F359254F24', 'AD99DDA6-F9A7-477A-AB13-F8FFDFBC05C7');
