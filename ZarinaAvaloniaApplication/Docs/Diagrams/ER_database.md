# ER_Database

```mermaid
erDiagram
roles ||--o{ users : has
qualifications ||--o{ users : level
service_types ||--o{ services : groups
collections ||--o{ service_collections : part_of
services ||--o{ service_collections : mapped
users ||--o{ master_services : master
services ||--o{ master_services : provides
users ||--o{ appointments : client
users ||--o{ appointments : master
services ||--o{ appointments : booked
users ||--o{ reviews : author
appointments ||--o{ reviews : source
services ||--o{ reviews : target_service
users ||--o{ reviews : target_master
users ||--o{ qualification_requests : sender
qualifications ||--o{ qualification_requests : from_level
qualifications ||--o{ qualification_requests : to_level
users ||--o{ qualification_requests : moderator
```
