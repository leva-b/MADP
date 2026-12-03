# СППР. КР1, КР2 и ИПР1

Решение **BSUIR_Leuchyshyn.sln** содержит ASP.NET Core MVC UI, REST API, библиотеку Domain и модульные тесты. Предметная область — меню кафе.

## ИПР1: аутентификация и авторизация

Ветка ИПР1 продолжает КР2. Используются Keycloak (OIDC), PostgreSQL для учётных записей Keycloak, SQLite для меню, JWT Bearer на API, cookie на UI и Serilog для логирования запросов.

### 1. Запуск Keycloak

Необходимы .NET SDK 8 или более новый, Docker Desktop с работающим Linux-движком и доступ к NuGet/реестрам контейнеров при первом запуске.
Откройте Docker Desktop и дождитесь его готовности. В PowerShell из папки Projects:

```powershell
.\IPR1\Start-Keycloak.ps1
```

Скрипт один раз создаёт случайные пароли и секрет клиента в файле IPR1/.env (не включается в Git), собирает оптимизированный образ Keycloak 26.8.2 (при первом запуске скачивается официальный базовый образ и выполняется Quarkus build), затем запускает PostgreSQL и Keycloak с импортом realm Leuchyshyn. Он выведет данные двух тестовых пользователей:

- admin@mail.ru — роль POWER-USER, доступ к управлению блюдами;
- user@mail.ru — обычный пользователь, только просмотр;
- keycloak-admin — пользователь консоли Keycloak, отдельно от приложения.

Дождитесь готовности Keycloak. Первоначальная сборка образа и запуск могут занять несколько минут. Если Quarkus build завершится ошибкой, скрипт остановится до запуска контейнеров; повреждённый результат сборки не используется. После успешной сборки скрипт прекращает ожидание при остановке контейнера и показывает последние строки журнала. В терминале IPR1 можно смотреть лог: `docker compose logs -f keycloak`. Если при первом запуске произошёл сбой инициализации Quarkus, пересоздайте только Keycloak командой `docker compose up -d --force-recreate --no-deps keycloak` и повторите скрипт. Том PostgreSQL и файл .env при этом сохраняются.
Консоль: http://localhost:8080/admin/. Метаданные: http://localhost:8080/realms/Leuchyshyn/.well-known/openid-configuration.

Realm уже содержит клиента LeuchyshynUiClient, аудиторию LeuchyshynApi, mapper role, mapper avatar, служебный аккаунт с manage-users, отдельной ролью AVATAR-UPLOADER и опциональным scope kc-admin-api (Keycloak 26.8.2). Регистрация запрашивает специальный токен Admin API, а запросы к API блюд и аватаров используют обычный токен. Регистрация внутри UI не выдаёт POWER-USER. Используется Authorization Code + PKCE вместо устаревшего Implicit Flow. Password grant включён только в локальном учебном realm для проверки токенов по методическим указаниям.

### 2. REST API и интерфейс

В двух отдельных терминалах, открытых в Projects:

```powershell
dotnet run --project .\KR2\BSUIR_Leuchyshyn.API --launch-profile HTTP
```

После запуска API на 5002 во втором терминале:

```powershell
.\IPR1\Start-UI.ps1
```

Скрипт сначала проверяет доступность realm Keycloak и API, затем временно передаёт секрет клиента из IPR1/.env в переменную среды Keycloak__ClientSecret. Если сервис не запущен, UI не стартует и скрипт сразу подскажет, что запустить. Не передавайте его в Git.

Откройте http://localhost:5001. При необходимости восстановите зависимости заранее командой `dotnet restore .\BSUIR_Leuchyshyn.sln`.

Для Visual Studio: откройте решение, настройте запуск API и UI с профилями HTTP. Перед запуском настройте секрет клиента UI через User Secrets либо переменную среды Keycloak__ClientSecret (значение из IPR1/.env). Keycloak запустите отдельно, как указано выше.

### 3. Проверка ИПР1

| Проверка | Ожидаемый результат |
|---|---|
| Открыть главную и каталог без входа | КР1 и каталог доступны; кнопки «Войти» и «Регистрация» |
| Войти как обычный пользователь | Имя/email, аватар, корзина-заглушка, кнопка выхода; меню администратора скрыто |
| Открыть /Admin обычным пользователем | Доступ запрещён (403) |
| Войти как admin@mail.ru | Появляется администрирование; CRUD блюд и загрузка изображений доступны |
| Зарегистрировать новый email, пароль и PNG/JPEG/WebP | Создаётся обычный пользователь Keycloak, аватар сохраняется в API; без файла используется стандартный аватар |
| Нажать «Выход» | Удаляется cookie, завершается сессия Keycloak; вновь видны кнопки входа и регистрации |
| Открыть /no-such-page | HTTP 404 и запись в logs/requests-YYYYMMDD.log проекта UI |
| Выполнить запрос, возвращающий 302 | Запись о редиректе в том же логе |

API: GET /api/Dishes, GET /api/Dishes/{id}, GET /api/Categories доступны анонимно. POST/PUT/DELETE /api/Dishes и изменение файлов блюд — только POWER-USER. Без токена ожидается 401, с токеном обычного пользователя — 403. Эндпоинт /api/Avatars доступен лишь служебному аккаунту (регистрация UI). Файлы аватаров сохраняются под случайными именами в wwwroot/images/avatars. Содержимое журналов не включает параметры запроса и пароли.

Для проверки API через Postman используйте POST http://localhost:8080/realms/Leuchyshyn/protocol/openid-connect/token, формат x-www-form-urlencoded: client_id=LeuchyshynUiClient, client_secret из IPR1/.env, grant_type=password, username и password тестовой учётной записи. Используйте полученный access_token в Authorization: Bearer. Не публикуйте токены и секреты.

### 4. Модульные тесты

```powershell
dotnet test .\IPR1\BSUIR_Leuchyshyn.Tests\BSUIR_Leuchyshyn.Tests.csproj
```

Тестируются контроллер регистрации, права CRUD и логирование ответов со статусами 2xx, 3xx, 4xx, 5xx.

### 5. Остановка

Остановите UI и API через Ctrl+C. Для остановки Keycloak и PostgreSQL используйте `docker compose -f .\IPR1\compose.yaml --env-file .\IPR1\.env down` из Projects (том пользователей сохраняется). Не удаляйте .env и том PostgreSQL, иначе придётся перенастраивать пароли.

Локальная конфигурация с HTTP и тестовыми учётными записями предназначена только для практической работы, не для развёртывания в интернете.

## КР1 и КР2

- Главная страница http://localhost:5001 — форма КР1; отправьте тестовые поля и проверьте подтверждение.
- Каталог http://localhost:5001/Product — девять блюд, по три на странице, фильтрация по категориям.
- Администрирование http://localhost:5001/Admin — список и CRUD блюд с изображениями, теперь требует POWER-USER.
- API http://localhost:5002/api/Dishes и http://localhost:5002/api/Categories возвращает JSON. Фильтрация и пагинация: /api/Dishes/main-dishes?pageNo=2.

SQLite-база MenuDb.db создаётся автоматически при первом старте API. Загруженные изображения блюд хранятся в wwwroot/images/uploads. Функционал корзины будет реализован в следующей работе.
