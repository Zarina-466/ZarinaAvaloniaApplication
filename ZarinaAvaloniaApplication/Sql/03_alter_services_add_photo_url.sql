BEGIN;

ALTER TABLE services
    ADD COLUMN IF NOT EXISTS photo_url TEXT;

UPDATE services
SET photo_url = CASE service_id
    WHEN 1 THEN 'Assets/Images/Custom/Pr1.jpg'
    WHEN 2 THEN 'Assets/Images/Custom/Pr2.jpg'
    WHEN 3 THEN 'Assets/Images/Custom/Pr3.jpg'
    WHEN 4 THEN 'Assets/Images/Custom/Pr4.jpg'
    WHEN 5 THEN 'Assets/Images/Custom/Pr5.jpg'
    WHEN 6 THEN 'Assets/Images/Custom/Pr6.jpg'
    WHEN 7 THEN 'Assets/Images/Cosplay/KL1.jpg'
    WHEN 8 THEN 'Assets/Images/Cosplay/KL2.jpg'
    WHEN 9 THEN 'Assets/Images/Cosplay/KL3.jpg'
    WHEN 10 THEN 'Assets/Images/Cosplay/KL4.jpg'
    WHEN 11 THEN 'Assets/Images/Cosplay/KL5.jpg'
    WHEN 12 THEN 'Assets/Images/Cosplay/KL6.jpg'
    ELSE photo_url
END;

COMMIT;
