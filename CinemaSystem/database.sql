CREATE TABLE IF NOT EXISTS films (
    film_id SERIAL PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    genre VARCHAR(100) NOT NULL,
    duration_minutes INT NOT NULL
);

CREATE TABLE IF NOT EXISTS halls (
    hall_id SERIAL PRIMARY KEY,
    hall_name VARCHAR(100) NOT NULL,
    total_seats INT NOT NULL
);

CREATE TABLE IF NOT EXISTS sessions (
    session_id SERIAL PRIMARY KEY,
    film_id INT NOT NULL REFERENCES films(film_id) ON DELETE CASCADE,
    hall_id INT NOT NULL REFERENCES halls(hall_id) ON DELETE CASCADE,
    start_time TIMESTAMP NOT NULL,
    ticket_price NUMERIC(10, 2) NOT NULL
);

CREATE TABLE IF NOT EXISTS viewers (
    viewer_id SERIAL PRIMARY KEY,
    full_name VARCHAR(200) NOT NULL,
    phone_number VARCHAR(30) NOT NULL
);

CREATE TABLE IF NOT EXISTS tickets (
    ticket_id SERIAL PRIMARY KEY,
    session_id INT NOT NULL REFERENCES sessions(session_id) ON DELETE CASCADE,
    viewer_id INT NOT NULL REFERENCES viewers(viewer_id) ON DELETE CASCADE,
    seat_number INT NOT NULL,
    purchased_at TIMESTAMP NOT NULL DEFAULT NOW(),
    UNIQUE (session_id, seat_number)
);

INSERT INTO films (title, genre, duration_minutes)
SELECT v.title, v.genre, v.duration_minutes
FROM (VALUES
    ('Три кота. Дальние страны', 'приключения, мультфильм, детский', 75),
    ('Зима в Простоквашино', 'приключения, семейный', 90),
    ('Три богатыря и Гуси-лебеди', 'приключения, мультфильм, семейный', 85),
    ('Рождение империи', 'драма, биография, история', 130),
    ('Сумерки. Сага. Рассвет: Часть 1', 'мелодрама, драма, фэнтези', 117),
    ('Ёлки 13', 'комедия, семейный', 95),
    ('Скрудж', 'комедия, драма, фэнтези', 110),
    ('Унесенные призраками', 'мультфильм, фэнтези, аниме', 125),
    ('Голодные игры: Рассвет Жатвы', 'триллер, приключения, фэнтези', 140),
    ('Гарри Поттер и Тайная комната', 'приключения, фэнтези, семейный', 161),
    ('Мазерати', 'драма, биография, спорт', 120),
    ('Мангуст', 'боевик', 105),
    ('Чернила', 'триллер, драма, биография', 115),
    ('Очень сказочные дела', 'комедия, фэнтези', 90),
    ('Астрал. Ритуал Сантет', 'ужасы', 100),
    ('Падший', 'триллер', 110)
) AS v(title, genre, duration_minutes)
WHERE NOT EXISTS (SELECT 1 FROM films WHERE films.title = v.title);

INSERT INTO halls (hall_name, total_seats)
SELECT v.hall_name, v.total_seats
FROM (VALUES
    ('Зал 1', 100),
    ('Зал 2', 80),
    ('Зал 3', 90),
    ('Зал 4', 85),
    ('Зал 5', 60),
    ('Зал 6', 120),
    ('Зал 7', 70)
) AS v(hall_name, total_seats)
WHERE NOT EXISTS (SELECT 1 FROM halls WHERE halls.hall_name = v.hall_name);

INSERT INTO sessions (film_id, hall_id, start_time, ticket_price)
SELECT f.film_id, h.hall_id, CURRENT_DATE + v.session_time, v.price
FROM (VALUES
    ('Три кота. Дальние страны', 'Зал 4', TIME '14:55', 230.00),
    ('Зима в Простоквашино', 'Зал 5', TIME '15:00', 550.00),
    ('Три богатыря и Гуси-лебеди', 'Зал 1', TIME '15:05', 230.00),
    ('Зима в Простоквашино', 'Зал 7', TIME '15:40', 230.00),
    ('Рождение империи', 'Зал 6', TIME '15:50', 550.00),
    ('Зима в Простоквашино', 'Зал 3', TIME '16:20', 230.00),
    ('Сумерки. Сага. Рассвет: Часть 1', 'Зал 4', TIME '16:30', 460.00),
    ('Ёлки 13', 'Зал 1', TIME '16:50', 230.00),
    ('Скрудж', 'Зал 2', TIME '18:00', 460.00),
    ('Унесенные призраками', 'Зал 3', TIME '18:20', 230.00),
    ('Голодные игры: Рассвет Жатвы', 'Зал 6', TIME '18:35', 600.00),
    ('Гарри Поттер и Тайная комната', 'Зал 4', TIME '18:50', 460.00),
    ('Мазерати', 'Зал 5', TIME '19:00', 600.00),
    ('Мангуст', 'Зал 3', TIME '20:45', 460.00),
    ('Чернила', 'Зал 5', TIME '20:55', 600.00),
    ('Очень сказочные дела', 'Зал 1', TIME '22:25', 200.00),
    ('Астрал. Ритуал Сантет', 'Зал 2', TIME '22:35', 430.00),
    ('Падший', 'Зал 3', TIME '22:45', 200.00)
) AS v(film_title, hall_name, session_time, price)
JOIN films f ON f.title = v.film_title
JOIN halls h ON h.hall_name = v.hall_name
WHERE NOT EXISTS (
    SELECT 1 FROM sessions s
    WHERE s.film_id = f.film_id AND s.hall_id = h.hall_id AND s.start_time = CURRENT_DATE + v.session_time
);
