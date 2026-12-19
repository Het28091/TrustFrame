# Architecture

## Guided course

```mermaid
flowchart LR
  B[Browser] -->|GET course assets| H[ASP.NET Core on localhost]
  B -->|Practice results| S[Browser local storage]
  B -->|POST /assistant| H
  H --> T[MiniLM via ONNX Runtime]
  T --> C[Reviewed answer catalog]
  C -->|Answer and lesson link| B
```

The standalone host serves static modules and a single JSON assistant endpoint. Its runtime has no dependency on the supplemental demo services, SQLite, Identity or the sample API.

| Component | Responsibility |
| --- | --- |
| `src/TrustFrame.Course/Program.cs` | Loopback binding, response policy, static assets, tutor route |
| `Tutor.cs` and `Tutor.json` | Verify model files, tokenize questions, rank reviewed cards and return the closest match |
| `wwwroot/course/lessons.js` and `course.js` | Curriculum, routing and lesson checks |
| `cases.js`, `practice.js` and `predicate.js` | Practice content, grading and the constrained Boolean interpreter |
| `links.js`, `style.css` and `practice.css` | Navigation, small-screen picker and responsive layout |
| `progress.js` | First submissions, attempts and completion in browser storage |

### Assistant contract

Send a JSON object such as `{"text":"How do I handle duplicate refunds?"}` to `POST /assistant`. The host accepts nonblank text up to 300 characters. A successful response contains a `match` with `topic`, `answer` and `link`, or a null match when similarity is low. Invalid questions return 400, oversized bodies 413, busy inference slots 429 and unavailable model files 503.

The assistant computes normalized sentence embeddings and compares them with cached topic embeddings. Its output comes from a finite local catalog. It cannot inspect projects, execute commands or verify code.

## Supplemental projects

| Project | Purpose |
| --- | --- |
| TrustFrame.Web | Opt-in development-only Blazor demonstrations with Identity, SQLite and linked course assets |
| TrustFrame.Core | Domain entities, interfaces and stable internal lab identifiers |
| TrustFrame.Infrastructure | Data access, schema and role initialization |
| TrustFrame.Security | Demonstration services, mode switching and event logging |
| TrustFrame.Shared | Shared project types |
| TrustFrame.Api | Separate authenticated sample endpoint |

Lab numbers identify demonstrations and are independent of OWASP rankings. The lab database is separate from browser progress. Publishing the course project alone excludes the demo services.
