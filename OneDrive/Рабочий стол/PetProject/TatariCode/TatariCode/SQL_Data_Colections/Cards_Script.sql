USE TatariCodeDB;
GO

-- 1. Удаляем таблицу карт, если она вдруг уже была создана ранее
IF OBJECT_ID('dbo.Cards', 'U') IS NOT NULL
    DROP TABLE dbo.Cards;
GO

-- 2. Создаем новую таблицу для карт
CREATE TABLE Cards (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CollectionId INT NOT NULL,     -- К какой коллекции относится (1 - Груня, 2 - Пиробей)
    CardNumber INT NOT NULL,       -- Номер карты (1, 2, 3...)
    Rarity NVARCHAR(50) NOT NULL,  -- Редкость (Синяя или Оранжевая)
    Status NVARCHAR(50) NOT NULL,  -- Статус (ЕСТЬ или НЕТ)
    FOREIGN KEY (CollectionId) REFERENCES Collections(Id) ON DELETE CASCADE
);
GO

-- 3. Добавляем карты для Коллекции 1 (Груня, Id=1)
INSERT INTO Cards (CollectionId, CardNumber, Rarity, Status) VALUES 
(1, 1, 'Синяя', 'ЕСТЬ'), (1, 2, 'Синяя', 'НЕТ'), (1, 3, 'Оранжевая', 'ЕСТЬ'),
(1, 4, 'Синяя', 'НЕТ'), (1, 5, 'Оранжевая', 'ЕСТЬ'), (1, 6, 'Синяя', 'НЕТ'),
(1, 7, 'Оранжевая', 'ЕСТЬ'), (1, 8, 'Синяя', 'ЕСТЬ'), (1, 9, 'Синяя', 'НЕТ');
GO

-- 4. Добавляем карты для Коллекции 2 (Пиробей, Id=2)
INSERT INTO Cards (CollectionId, CardNumber, Rarity, Status) VALUES 
(2, 10, 'Оранжевая', 'ЕСТЬ'), (2, 11, 'Синяя', 'НЕТ'), (2, 12, 'Синяя', 'ЕСТЬ'),
(2, 13, 'Оранжевая', 'НЕТ'), (2, 14, 'Синяя', 'ЕСТЬ'), (2, 15, 'Синяя', 'ЕСТЬ'),
(2, 16, 'Оранжевая', 'НЕТ'), (2, 17, 'Синяя', 'ЕСТЬ'), (2, 18, 'Синяя', 'НЕТ');
GO

-- 5. Проверяем, что карты добавились (должно быть 18 строк внизу)
SELECT * FROM Cards;
GO