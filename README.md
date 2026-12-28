# SubiektIntegrator

Aplikacja konsolowa dla systemu Windows, która integruje Subiekta GT z zewnętrznym API. Program cyklicznie synchronizuje produkty, udostępnia lokalny endpoint do ręcznego uruchomienia synchronizacji oraz może korzystać z wbudowanego mock servera API.

## Wymagania

- Windows
- Visual Studio 2022 lub nowsze
- .NET Framework 4.8 Developer Pack
- Subiekt GT wraz ze Sferą GT

## Uruchomienie

1. Sklonuj repozytorium:

   ```powershell
   git clone https://github.com/Mikuu-252/SubiektIntegrator.git
   cd SubiektIntegrator
   ```

2. Otwórz `SubiektIntegrator.slnx` w Visual Studio.

3. Skopiuj plik konfiguracyjny:

   ```powershell
   Copy-Item SubiektIntegrator\.env.example SubiektIntegrator\.env
   ```

4. Uzupełnij plik `SubiektIntegrator/.env` danymi połączenia z Subiektem GT oraz konfiguracją API.

5. Ustaw projekt `SubiektIntegrator` jako projekt startowy i uruchom go w konfiguracji `Debug` albo `Release`.

   Alternatywnie zbuduj rozwiązanie w Visual Studio, a następnie uruchom plik wykonywalny z katalogu `bin\Debug` lub `bin\Release`.

Po uruchomieniu aplikacja wykonuje pierwszą synchronizację, a następnie powtarza ją zgodnie z wartością `SYNC_TIMEOUT`. Program kończy działanie po naciśnięciu klawisza w konsoli.

## Konfiguracja

Konfigurację definiuje się w pliku `.env`:

| Zmienna | Opis | Wartość domyślna |
| --- | --- | --- |
| `SUBIEKT_SERVER` | Serwer SQL używany przez Subiekta GT | `localhost\SQLEXPRESS` |
| `SUBIEKT_DATABASE` | Nazwa bazy danych Subiekta GT | `BAZA_DANYCH` |
| `SUBIEKT_SQL_USER` | Użytkownik SQL | `sa` |
| `SUBIEKT_SQL_PASSWORD` | Hasło użytkownika SQL | pusta |
| `SUBIEKT_OPERATOR` | Operator Subiekta GT | `Szef` |
| `SUBIEKT_OPERATOR_PASSWORD` | Hasło operatora Subiekta GT | pusta |
| `API_BASE_URL` | Adres bazowy docelowego API | `http://localhost:8080/api` |
| `SYNC_TIMEOUT` | Odstęp między synchronizacjami w sekundach | `86400` |
| `BATCH_SIZE` | Liczba produktów przetwarzanych w jednej partii | `500` |
| `LISTEN_PORT` | Port lokalnego serwera HTTP | `5000` |
| `SYNC_API_KEY` | Klucz używany do autoryzacji żądań do API | pusta |

## Ręczne uruchomienie synchronizacji

Po uruchomieniu aplikacji można wywołać synchronizację żądaniem HTTP POST:

```powershell
Invoke-WebRequest -Method POST -Uri http://localhost:5000/api/sync/products/trigger
```

Port można zmienić za pomocą zmiennej `LISTEN_PORT`. Jeżeli aplikacja nie może rozpocząć nasłuchiwania, sprawdź, czy port jest wolny oraz czy użytkownik ma odpowiednie uprawnienia.

## Tryb mock servera

Jeśli `API_BASE_URL` ma wartość `http://localhost:8080`, aplikacja uruchamia wbudowany serwer mock API. Ułatwia to lokalne testowanie bez połączenia z właściwym API.

## Autor

**Dawid Góra**

- GitHub: [Mikuu-252](https://github.com/Mikuu-252)
- Repozytorium: [Mikuu-252/SubiektIntegrator](https://github.com/Mikuu-252/SubiektIntegrator)
