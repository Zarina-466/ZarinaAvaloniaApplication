BEGIN;

INSERT INTO roles (role_id, role_name, updated_at) VALUES
(1, 'user', now()),
(2, 'moderator', now()),
(3, 'admin', now()),
(4, 'master', now());

INSERT INTO qualifications (qualification_id, qualification_name, level_num, updated_at) VALUES
(1, 'Junior', 1, now()),
(2, 'Junior+', 2, now()),
(3, 'Middle', 3, now()),
(4, 'Middle+', 4, now()),
(5, 'Senior', 5, now()),
(6, 'Senior+', 6, now()),
(7, 'Lead', 7, now()),
(8, 'Lead+', 8, now()),
(9, 'Expert', 9, now()),
(10, 'Principal', 10, now());

INSERT INTO service_types (service_type_id, type_name, updated_at) VALUES
(1, 'Кастом', now()),
(2, 'Косплей', now()),
(3, 'Праздничный', now()),
(4, 'Срочный', now()),
(5, 'Премиум', now()),
(6, 'Мини', now()),
(7, 'Full Set', now()),
(8, 'Реставрация', now()),
(9, 'Сценический', now()),
(10, 'Учебный', now());

INSERT INTO collections (collection_id, collection_name, updated_at) VALUES
(1, 'Аниме', now()),
(2, 'Новый год', now()),
(3, 'Хэллоуин', now()),
(4, 'Киберпанк', now()),
(5, 'Нуар', now()),
(6, 'Фэнтези', now()),
(7, 'Готика', now()),
(8, 'Ретро', now()),
(9, 'Стимпанк', now()),
(10, 'Sci-Fi', now());

INSERT INTO users (user_id, role_id, qualification_id, full_name, phone, email, login, password_hash, balance, is_active, updated_at) VALUES
(1, 3, NULL, 'Системный Администратор', '+79990000101', 'admin@matye.local', 'admin', 'admin123', 0, TRUE, now()),
(2, 2, NULL, 'Главный Модератор', '+79990000102', 'moderator@matye.local', 'moderator', 'moderator123', 0, TRUE, now()),
(3, 4, 2, 'Мастер Альбина', '+79990000103', 'master1@matye.local', 'master1', 'master123', 0, TRUE, now()),
(4, 4, 3, 'Мастер Валерия', '+79990000104', 'master2@matye.local', 'master2', 'master123', 0, TRUE, now()),
(5, 4, 4, 'Мастер Диана', '+79990000105', 'master3@matye.local', 'master3', 'master123', 0, TRUE, now()),
(6, 1, NULL, 'Клиент Мария', '+79990000106', 'user1@matye.local', 'user1', 'user123', 25000, TRUE, now()),
(7, 1, NULL, 'Клиент Оксана', '+79990000107', 'user2@matye.local', 'user2', 'user123', 18000, TRUE, now()),
(8, 1, NULL, 'Клиент Елена', '+79990000108', 'user3@matye.local', 'user3', 'user123', 21000, TRUE, now()),
(9, 2, NULL, 'Служба Поддержки', '+79990000109', 'support@matye.local', 'support', 'support123', 0, TRUE, now()),
(10, 3, NULL, 'QA Инженер', '+79990000110', 'qa@matye.local', 'qa', 'qa123', 0, TRUE, now()),
(11, 1, NULL, 'Клиент София', '+79990000111', 'user4@matye.local', 'user4', 'user123', 13500, TRUE, now()),
(12, 1, NULL, 'Клиент Анна', '+79990000112', 'user5@matye.local', 'user5', 'user123', 9800, TRUE, now()),
(13, 4, 5, 'Мастер Ирина', '+79990000113', 'master4@matye.local', 'master4', 'master123', 0, TRUE, now()),
(14, 4, 6, 'Мастер Юлия', '+79990000114', 'master5@matye.local', 'master5', 'master123', 0, TRUE, now());

INSERT INTO services (service_id, service_type_id, title, description, photo_url, price, duration_minutes, is_holiday, updated_at) VALUES
(1, 1, 'Кастом худи', 'Роспись худи под выбранную коллекцию.', 'Assets/Images/Custom/Pr1.jpg', 4800, 180, FALSE, now()),
(2, 1, 'Кастом куртки', 'Персонализация куртки для фотосессии.', 'Assets/Images/Custom/Pr2.jpg', 5900, 240, FALSE, now()),
(3, 1, 'Новогодний кастом', 'Праздничный декор одежды и аксессуаров.', 'Assets/Images/Custom/Pr3.jpg', 4300, 150, TRUE, now()),
(4, 1, 'Хэллоуин кастом', 'Тематическая стилизация в стиле Halloween.', 'Assets/Images/Custom/Pr4.jpg', 4600, 170, TRUE, now()),
(5, 1, 'Киберпанк кастом', 'Неоновый дизайн и патчи.', 'Assets/Images/Custom/Pr5.jpg', 6400, 220, FALSE, now()),
(6, 1, 'Нуар кастом', 'Монохромный дизайн в стилистике noir.', 'Assets/Images/Custom/Pr6.jpg', 5100, 200, FALSE, now()),
(7, 2, 'Косплей базовый', 'Подготовка простого образа под референс.', 'Assets/Images/Cosplay/KL1.jpg', 8900, 360, FALSE, now()),
(8, 2, 'Косплей продвинутый', 'Сложный образ с аксессуарами.', 'Assets/Images/Cosplay/KL2.jpg', 14500, 600, FALSE, now()),
(9, 2, 'Косплей аниме', 'Точный образ персонажа из аниме.', 'Assets/Images/Cosplay/KL3.jpg', 12900, 520, FALSE, now()),
(10, 2, 'Косплей киберпанк', 'Футуристичный образ для ивентов.', 'Assets/Images/Cosplay/KL4.jpg', 15200, 640, FALSE, now()),
(11, 2, 'Косплей новый год', 'Праздничный cosplay-комплект.', 'Assets/Images/Cosplay/KL5.jpg', 11200, 480, TRUE, now()),
(12, 2, 'Косплей хэллоуин', 'Тематический образ для хэллоуин-вечеринки.', 'Assets/Images/Cosplay/KL6.jpg', 11800, 500, TRUE, now());

INSERT INTO service_collections (service_collection_id, service_id, collection_id, updated_at) VALUES
(1, 1, 1, now()),
(2, 2, 5, now()),
(3, 3, 2, now()),
(4, 4, 3, now()),
(5, 5, 4, now()),
(6, 6, 5, now()),
(7, 7, 1, now()),
(8, 8, 9, now()),
(9, 9, 1, now()),
(10, 10, 4, now()),
(11, 11, 2, now()),
(12, 12, 3, now());

INSERT INTO master_services (master_service_id, master_id, service_id, updated_at) VALUES
(1, 3, 1, now()),
(2, 3, 3, now()),
(3, 3, 9, now()),
(4, 4, 2, now()),
(5, 4, 5, now()),
(6, 4, 10, now()),
(7, 5, 6, now()),
(8, 5, 8, now()),
(9, 5, 12, now()),
(10, 13, 7, now()),
(11, 13, 11, now()),
(12, 14, 4, now());

INSERT INTO appointments (appointment_id, client_id, master_id, service_id, appointment_at, queue_date, queue_number, status, updated_at) VALUES
(1, 6, 3, 1, '2026-04-20 11:00:00', '2026-04-20', 1, 'planned', now()),
(2, 7, 4, 2, '2026-04-20 13:00:00', '2026-04-20', 1, 'planned', now()),
(3, 8, 5, 8, '2026-04-21 14:00:00', '2026-04-21', 1, 'planned', now()),
(4, 6, 3, 3, '2026-04-16 16:00:00', '2026-04-16', 1, 'done', now()),
(5, 11, 13, 7, '2026-04-21 10:30:00', '2026-04-21', 1, 'planned', now()),
(6, 12, 14, 4, '2026-04-22 15:00:00', '2026-04-22', 1, 'planned', now()),
(7, 7, 5, 6, '2026-04-17 12:00:00', '2026-04-17', 1, 'done', now()),
(8, 8, 4, 10, '2026-04-23 17:00:00', '2026-04-23', 1, 'planned', now()),
(9, 11, 3, 9, '2026-04-24 13:30:00', '2026-04-24', 1, 'planned', now()),
(10, 12, 13, 11, '2026-04-25 18:00:00', '2026-04-25', 1, 'cancelled', now());

INSERT INTO reviews (review_id, author_user_id, appointment_id, service_id, master_id, rating, review_text, updated_at) VALUES
(1, 6, 4, 3, NULL, 5, 'Отличная праздничная работа.', now()),
(2, 7, 7, NULL, 5, 4, 'Мастер аккуратный и пунктуальный.', now()),
(3, 8, 1, 1, NULL, 5, 'Качество кастома полностью устроило.', now()),
(4, 11, 5, NULL, 13, 5, 'Очень внимательный мастер.', now()),
(5, 12, 6, 4, NULL, 4, 'Сделано хорошо, но хотелось быстрее.', now()),
(6, 7, 2, NULL, 4, 5, 'Отличная консультация и результат.', now()),
(7, 8, 8, 10, NULL, 5, 'Образ получился яркий.', now()),
(8, 11, 9, NULL, 3, 4, 'Хорошая работа по аниме-референсу.', now()),
(9, 12, 10, 11, NULL, 4, 'Праздничный образ понравился.', now()),
(10, 6, 3, NULL, 5, 5, 'Сложный косплей выполнен отлично.', now());

INSERT INTO qualification_requests (request_id, master_id, from_qualification_id, to_qualification_id, status, moderator_id, comment, resolved_at, updated_at) VALUES
(1, 3, 2, 3, 'new', NULL, 'Прошу рассмотреть повышение после выполненных заказов.', NULL, now()),
(2, 4, 3, 4, 'approved', 2, 'Повышение согласовано.', '2026-04-10 12:00:00', now()),
(3, 5, 4, 5, 'rejected', 2, 'Нужны дополнительные работы в портфолио.', '2026-04-11 14:00:00', now()),
(4, 13, 5, 6, 'new', NULL, 'Готов к проектам повышенной сложности.', NULL, now()),
(5, 14, 6, 7, 'new', NULL, 'Опыт более 2 лет, прошу следующий уровень.', NULL, now()),
(6, 3, 2, 4, 'rejected', 2, 'Слишком большой скачок, нужно поэтапно.', '2026-04-09 10:00:00', now()),
(7, 4, 3, 5, 'new', NULL, 'Подаю повторную заявку после успешных заказов.', NULL, now()),
(8, 5, 4, 6, 'new', NULL, 'Хочу перейти на премиум-проекты.', NULL, now()),
(9, 13, 5, 7, 'approved', 2, 'Подтверждено по результатам работ.', '2026-04-08 11:30:00', now()),
(10, 14, 6, 8, 'rejected', 2, 'Недостаточно подтверждений по срокам.', '2026-04-07 16:45:00', now());

SELECT setval(pg_get_serial_sequence('roles', 'role_id'), COALESCE(MAX(role_id), 1), MAX(role_id) IS NOT NULL) FROM roles;
SELECT setval(pg_get_serial_sequence('qualifications', 'qualification_id'), COALESCE(MAX(qualification_id), 1), MAX(qualification_id) IS NOT NULL) FROM qualifications;
SELECT setval(pg_get_serial_sequence('users', 'user_id'), COALESCE(MAX(user_id), 1), MAX(user_id) IS NOT NULL) FROM users;
SELECT setval(pg_get_serial_sequence('service_types', 'service_type_id'), COALESCE(MAX(service_type_id), 1), MAX(service_type_id) IS NOT NULL) FROM service_types;
SELECT setval(pg_get_serial_sequence('collections', 'collection_id'), COALESCE(MAX(collection_id), 1), MAX(collection_id) IS NOT NULL) FROM collections;
SELECT setval(pg_get_serial_sequence('services', 'service_id'), COALESCE(MAX(service_id), 1), MAX(service_id) IS NOT NULL) FROM services;
SELECT setval(pg_get_serial_sequence('service_collections', 'service_collection_id'), COALESCE(MAX(service_collection_id), 1), MAX(service_collection_id) IS NOT NULL) FROM service_collections;
SELECT setval(pg_get_serial_sequence('master_services', 'master_service_id'), COALESCE(MAX(master_service_id), 1), MAX(master_service_id) IS NOT NULL) FROM master_services;
SELECT setval(pg_get_serial_sequence('appointments', 'appointment_id'), COALESCE(MAX(appointment_id), 1), MAX(appointment_id) IS NOT NULL) FROM appointments;
SELECT setval(pg_get_serial_sequence('reviews', 'review_id'), COALESCE(MAX(review_id), 1), MAX(review_id) IS NOT NULL) FROM reviews;
SELECT setval(pg_get_serial_sequence('qualification_requests', 'request_id'), COALESCE(MAX(request_id), 1), MAX(request_id) IS NOT NULL) FROM qualification_requests;

COMMIT;
