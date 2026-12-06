# Minimal API + JWT: a zero-level starter

A beginner-friendly **ASP.NET Core 8 Minimal API** that teaches four ideas in one small `Program.cs`:

1. **Minimal API**: endpoints without controllers
2. **Microservice idea**: one small API that does one job (`/sum`)
3. **JWT authentication**: log in, get a token, call a protected endpoint
4. **CORS**: letting a browser front end call your API

There are no roles, no database and no extra layers, so a beginner can read the whole thing in ten minutes. Teaching notes (in Hinglish) are in [TEACHING_NOTES.txt](TEACHING_NOTES.txt).

## Run it

**You need:** .NET 8 SDK.

```bash
dotnet run
```

Swagger opens at `https://localhost:<port>/swagger`.

Optional: set your own JWT signing key. Without one, the app makes a random key each time it starts, so old tokens stop working after a restart.

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "a-long-random-string-of-at-least-32-characters"
```

## Demo flow

| Step | Request | What you see |
|---|---|---|
| 1 | `GET /sum/5/10` | `Sum of 5 + 10 = 15` (public) |
| 2 | `POST /login?username=student&password=1234` | A JWT token (demo login only) |
| 3 | Swagger **Authorize** button: `Bearer <token>` | You are now "logged in" |
| 4 | `GET /profile` | Your user name, read from the token |
| 5 | `GET /` | Welcome message (needs the token too) |

## Things to know

- The `student` / `1234` login is a hard-coded demo. Real apps check users against a database with hashed passwords (for example ASP.NET Core Identity).
- The CORS policy is commented out in `Program.cs` so you can switch it on while teaching CORS.

## License

[MIT](LICENSE)
