# UseCase_Roles

```mermaid
graph LR
User((User))
Moderator((Moderator))
Admin((Admin))
Master((Master))

UC1([Регистрация / Вход])
UC2([Просмотр услуг])
UC3([Запись на услугу])
UC4([Пополнение баланса])
UC5([Отзыв])
UC6([Добавить/изменить услугу])
UC7([Привязать/отвязать услугу мастеру])
UC8([Повысить квалификацию])
UC9([Редактировать пользователей])
UC10([Добавить сотрудника])
UC11([Просмотр клиентов мастером])
UC12([Заявка на повышение])

User --> UC1
User --> UC2
User --> UC3
User --> UC4
User --> UC5

Moderator --> UC2
Moderator --> UC6
Moderator --> UC7
Moderator --> UC8

Admin --> UC9
Admin --> UC10
Admin --> UC8

Master --> UC11
Master --> UC12
```
