# Architecture diagram — Sutoli_Tees

BMAD agent: Architect

Source of truth: `project-2-sutoli-tees.md` (tech-spec table and the demo) and `instructions.md` (§Plan before code item 5, §Build items 1–12, §Every HR and CRM project, §Code and Git item 6).

## Reading this diagram

- **Components are drawn by role, not by technology.** The stack is not chosen. No framework, language, library, database engine, broker, queue or version appears anywhere in this document.
- The one-command start (§Build item 5) means the **back end, front end, database and worker each run as their own container**, so the diagram draws each as its own component.
- The notification surface is **in-app only**. Req 9, 10 and 11 each say "in-app notice"; no email, SMS or push channel is drawn because none is named.
- `PENDING` on a component means a shape the brief leaves open. Each is repeated in the closing list.

## Architecture

```mermaid
flowchart TB
    subgraph client["Client tier"]
        browser["Browser<br/>front end"]
    end

    subgraph backend["Back end"]
        api["REST API<br/>auth and role check on every route"]
        service["Service layer<br/>business rules"]
    end

    subgraph worker["Background worker"]
        job["Per-minute job<br/>moves leads past their 2-hour deadline<br/>requirement 11"]
    end

    subgraph data["Data tier"]
        db[("Database<br/>10 main tables<br/>engine undecided")]
    end

    subgraph surfaces["In-app notification surface"]
        notice["In-app notice<br/>requirements 9, 10, 11<br/>no other channel named"]
    end

    browser -->|"HTTPS requests, signed in"| api
    api -->|"validated calls"| service
    service -->|"reads and writes"| db
    job -->|"reads deadlines, writes the new owner"| db
    job -->|"calls the same assignment rule"| service
    service -->|"writes a notice row"| notice
    notice -->|"shown to the signed-in person"| browser
```

## What each component is

| Component | Role | Source |
|---|---|---|
| Browser | The front end the demo implies: a signed-in person opens the app, creates a lead, checks in, reads a notice. | Brief §Demo; §Build item 12 |
| REST API | The back end's HTTP surface. It exposes the 10 named endpoints, checks the session and the role on every route, and validates every input on the server. | §Build items 1, 7, 8; tech-spec endpoint list |
| Service layer | The business rules: eligibility, seniority, fewest-open, tie-break, leave approval, roster refusals. It holds the assignment lock. | Req 9, 10, 11; tech-spec key checks |
| Per-minute job | The background job that moves leads past their 2-hour deadline and tells the manager. It is the job, not a request handler, that clears a stale lead. | Tech-spec background job; req 11 |
| Database | One store holding the 10 named tables. Engine not chosen. | Tech-spec main tables; §Build item 3 |
| In-app notice | The notification surface. Three requirements name it and nothing else does. | Req 9, 10, 11 |

## Endpoints this architecture carries

Exactly the 10 the brief names. No endpoint is added here.

| Endpoint | Reached by |
|---|---|
| `POST /leads` | Creating a lead; triggers the assignment rule |
| `PATCH /leads/{id}/stage` | Moving a lead between new, contacted, quotation, won, lost |
| `POST /leave-requests` | Raising a leave request |
| `POST /leave-requests/{id}/approve` | Approving a leave request |
| `POST /attendance/check-in` | Check-in; also where a waiting lead is given out (req 10) |
| `POST /attendance/check-out` | Check-out; makes the person away even mid-shift |
| `GET /roster?week=` | Reading the weekly roster |
| `POST /roster-entries` | Adding a roster entry; refuses approved leave and double shifts |
| `GET /targets/me` | Reading own won revenue against target |
| `GET /reports/leads?month=` | Reading won, open and lost per salesperson with first-contact speed |

## Front-end surfaces

The screens the brief's requirements imply, under the screen rules of `instructions.md` §Code and Git item 6: real labels, one style, readable on a phone, usable with the keyboard, no filler text, no random gradients, no emoji as icons. Each screen states its empty, loading, error and permission-denied state; see `use-cases.md`.

| Screen | Comes from |
|---|---|
| Lead list | Req 4 — won, open and lost per salesperson |
| Lead detail | Req 3 — stage, and the reason when lost |
| Quotation and lead editor | Req 2 — quantity, sizes, colours, deadline |
| Roster view | Req 8 — who works which day and shift |
| Check-in and check-out | Req 7 |
| Target view | Req 12 — won revenue against target |

## Cross-cutting rules this architecture must carry

| Rule | Source |
|---|---|
| Passwords stored hashed; every route checked on the server, not only hidden in the UI. | §Build item 7 |
| Server-side validation with a clear error, never a crash or a stack trace. | §Build item 8 |
| Lists that can grow are paged and sortable or filterable. | §Build item 9 |
| Times stored in UTC, shown in the company's time zone; dates and deadlines judged in Dhaka time (UTC+6). | §Build item 10; §Every HR and CRM item 2 |
| Logs never hold passwords, tokens or personal data; key changes are kept in a history. | §Build item 11 |
| Names, letters and searches work in Bangla as well as English, from saving to printing. | §Every HR and CRM item 4 |
| Money in taka (BDT), shown with its sign, never a float. | §Every HR and CRM item 7 |
| Each user sees only their own records, a manager only their team's; anyone else's answer is 404. | §Every HR and CRM item 3 |

## Deployment note

`instructions.md` §Build item 5 requires one command — `docker compose up` — to build and start **the back end, the front end, the database and any worker**. A compose file and a Dockerfile per service are therefore mandatory deliverables, and each Dockerfile needs a `.dockerignore` beside it covering `.git` and `.env` (§Build item 12).

What is **undecided**:

- **Deployment target and host.** Not chosen. §Deploy item 1 asks for the environments and the server in `aidlc-docs/operations/deployment-plan.md`; that document is not written yet.
- **Base images and registry.** Not chosen. Which images are used and where they are stored is a §Deploy item 1 topic.
- **Whether the worker is a separate container or a second process inside the back-end container.** §Build item 5 says "any worker", which allows either; the shape is a proposal needing human confirmation.
- **Container orchestration beyond compose.** Nothing beyond `docker compose up` is required by the paper.

## What this diagram does not decide

- **The stack.** Back-end language, web framework, database engine, migration tool, test runners and versions are all unchosen. The permitted names are listed in `instructions.md` §Hand in.
- **The delivery mechanism for the in-app notice.** The brief says "in-app notice" three times. Whether it is a pull on page load, a poll, or a pushed channel is **PENDING**.
- **Whether the per-minute job is its own container or a process inside the back end.** **PENDING.**
- **The lock mechanism** that makes the assignment safe (tech-spec key checks). Database lock, application lock or queue — **PENDING**. `uml.md` draws the lock as a boundary, not as a technology.
- **The status code** returned when a lead cannot be assigned, or when a record is out of scope. §Every HR and CRM item 3 gives 404 for another person's record; nothing else is fixed.
- **The hosting topology** — single host, reverse proxy, TLS termination, static asset serving. **PENDING.**
- **Authentication token shape** — session cookie or bearer token, and its lifetime. **PENDING.**
- **Which of the two "You decide" readings of the target applies.** Whether the target counts won leads or confirmed orders is the brief's single "You decide" item; req 12 says "won revenue". The choice belongs in the SRS with its reason, not in a diagram.
