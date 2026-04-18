BEGIN;

CREATE TABLE roles (
    role_id SERIAL PRIMARY KEY,
    role_name VARCHAR(30) NOT NULL UNIQUE,
    updated_at TIMESTAMP NOT NULL DEFAULT now()
);

CREATE TABLE qualifications (
    qualification_id SERIAL PRIMARY KEY,
    qualification_name VARCHAR(80) NOT NULL UNIQUE,
    level_num SMALLINT NOT NULL UNIQUE CHECK (level_num > 0),
    updated_at TIMESTAMP NOT NULL DEFAULT now()
);

CREATE TABLE users (
    user_id SERIAL PRIMARY KEY,
    role_id INT NOT NULL REFERENCES roles(role_id),
    qualification_id INT REFERENCES qualifications(qualification_id),
    full_name VARCHAR(150) NOT NULL,
    phone VARCHAR(20) NOT NULL UNIQUE,
    email VARCHAR(120) NOT NULL UNIQUE,
    login VARCHAR(60) NOT NULL UNIQUE,
    password_hash TEXT NOT NULL,
    balance NUMERIC(12,2) NOT NULL DEFAULT 0 CHECK (balance >= 0),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    updated_at TIMESTAMP NOT NULL DEFAULT now()
);

CREATE TABLE service_types (
    service_type_id SERIAL PRIMARY KEY,
    type_name VARCHAR(50) NOT NULL UNIQUE,
    updated_at TIMESTAMP NOT NULL DEFAULT now()
);

CREATE TABLE collections (
    collection_id SERIAL PRIMARY KEY,
    collection_name VARCHAR(50) NOT NULL UNIQUE,
    updated_at TIMESTAMP NOT NULL DEFAULT now()
);

CREATE TABLE services (
    service_id SERIAL PRIMARY KEY,
    service_type_id INT NOT NULL REFERENCES service_types(service_type_id),
    title VARCHAR(120) NOT NULL,
    description TEXT,
    photo_url TEXT,
    price NUMERIC(12,2) NOT NULL CHECK (price >= 0),
    duration_minutes INT NOT NULL CHECK (duration_minutes > 0),
    is_holiday BOOLEAN NOT NULL DEFAULT FALSE,
    updated_at TIMESTAMP NOT NULL DEFAULT now(),
    UNIQUE (service_type_id, title)
);

CREATE TABLE service_collections (
    service_collection_id SERIAL PRIMARY KEY,
    service_id INT NOT NULL REFERENCES services(service_id) ON DELETE CASCADE,
    collection_id INT NOT NULL REFERENCES collections(collection_id) ON DELETE CASCADE,
    updated_at TIMESTAMP NOT NULL DEFAULT now(),
    UNIQUE (service_id, collection_id)
);

CREATE TABLE master_services (
    master_service_id SERIAL PRIMARY KEY,
    master_id INT NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    service_id INT NOT NULL REFERENCES services(service_id) ON DELETE CASCADE,
    updated_at TIMESTAMP NOT NULL DEFAULT now(),
    UNIQUE (master_id, service_id)
);

CREATE TABLE appointments (
    appointment_id SERIAL PRIMARY KEY,
    client_id INT NOT NULL REFERENCES users(user_id),
    master_id INT NOT NULL REFERENCES users(user_id),
    service_id INT NOT NULL REFERENCES services(service_id),
    appointment_at TIMESTAMP NOT NULL,
    queue_date DATE NOT NULL,
    queue_number INT NOT NULL CHECK (queue_number > 0),
    status VARCHAR(20) NOT NULL DEFAULT 'planned' CHECK (status IN ('planned', 'done', 'cancelled')),
    updated_at TIMESTAMP NOT NULL DEFAULT now(),
    CHECK (queue_date = appointment_at::date),
    UNIQUE (master_id, queue_date, queue_number)
);

CREATE TABLE reviews (
    review_id SERIAL PRIMARY KEY,
    author_user_id INT NOT NULL REFERENCES users(user_id),
    appointment_id INT NOT NULL REFERENCES appointments(appointment_id) ON DELETE CASCADE,
    service_id INT REFERENCES services(service_id) ON DELETE SET NULL,
    master_id INT REFERENCES users(user_id) ON DELETE SET NULL,
    rating SMALLINT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    review_text TEXT,
    updated_at TIMESTAMP NOT NULL DEFAULT now(),
    CHECK (
        (service_id IS NOT NULL AND master_id IS NULL) OR
        (service_id IS NULL AND master_id IS NOT NULL)
    )
);

CREATE TABLE qualification_requests (
    request_id SERIAL PRIMARY KEY,
    master_id INT NOT NULL REFERENCES users(user_id),
    from_qualification_id INT NOT NULL REFERENCES qualifications(qualification_id),
    to_qualification_id INT NOT NULL REFERENCES qualifications(qualification_id),
    status VARCHAR(20) NOT NULL DEFAULT 'new' CHECK (status IN ('new', 'approved', 'rejected')),
    moderator_id INT REFERENCES users(user_id),
    comment TEXT,
    resolved_at TIMESTAMP,
    updated_at TIMESTAMP NOT NULL DEFAULT now(),
    CHECK (from_qualification_id <> to_qualification_id)
);

COMMIT;
