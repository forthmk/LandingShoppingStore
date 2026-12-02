# 06 – Workflow and Pull Request Checklist

## One feature = one branch = one pull request (team rule)

Every feature, fix or change to this system is built on **its own branch** and delivered as **its own
pull request** into `main`. The project owner reviews and merges each pull request. Nobody, including AI
assistants, pushes directly to `main` or merges their own pull request.

1. Update `main`: `git checkout main && git pull`
2. Create the branch: `git checkout -b feature/<short-name>`
3. Build the feature and follow the rules in `docs/`
4. Push the branch and open a pull request into `main`, then go through the checklist below
5. The owner reviews and merges. Delete the branch after the merge.
6. Start the next feature from the updated `main`. Do not stack unrelated features on one branch.

## Branches and commits

- `main` is always buildable. Never commit directly to it.
- Name branches `feature/<short-name>`, `fix/<short-name>` or `chore/<short-name>`, for example `feature/product-stock`.
- Write commit messages in the imperative mood, under 72 characters for the first line: `Add stock quantity to products`.
- Keep each pull request to one feature or fix.

## Before opening a pull request

Backend:
- [ ] `dotnet build` passes with no new warnings
- [ ] New queries and rules are in a repository, not a controller
- [ ] New endpoints use `Run(...)`, return DTOs and are listed in `AureliaBackend/README.md`
- [ ] Money is `decimal` with a configured precision

Database:
- [ ] The migration was generated with `dotnet ef migrations add`, and its `Up()`/`Down()` were reviewed
- [ ] `dotnet ef database update` works on an **empty** database
- [ ] `dotnet ef migrations has-pending-model-changes` reports no changes
- [ ] No applied or merged migration was edited

Frontend:
- [ ] `npm run build` and `npm run lint` pass
- [ ] API calls go through `src/services/`
- [ ] Brand colours and `EditorialImage` are used

General:
- [ ] No secrets, connection strings for real servers, or `.env` files committed
- [ ] `docs/` is updated if a rule changed
- [ ] The pull request description lists any commands reviewers must run (for example `dotnet ef database update`)
