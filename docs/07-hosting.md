# 07 – Hosting: Vercel and MonsterASP.NET

This is a free setup for a portfolio. It needs no card.

| Part | Runs on | Updates when |
|---|---|---|
| Storefront and admin (`AureliaFrontend/aurelia-storefront`) | Vercel, Hobby plan | `main` changes (Vercel does this itself) |
| API (`AureliaBackend`) and SQL Server database | [MonsterASP.NET](https://www.monsterasp.net/ASP.NET-Freehosting/), Free plan | `main` changes under `AureliaBackend/` (`.github/workflows/deploy-backend.yml`) |
| Payments | Cash on Delivery, and optionally PayPal sandbox (test money) | |
| Emails | a Gmail account. Optional, and needs no domain | |

**Limits (December 2026):** the API gets 256 MB of memory and the database 1 GB. MonsterASP.NET archives a free site after 6 months without use.
Vercel's Hobby plan is only for personal or non-commercial use. To sell to real customers, move both to paid plans.

**Never put a password, token or connection string in Git, a chat or a pull request.** This repository is public.

## 1. Website and database (MonsterASP.NET)

1. Create an account, then create a website in the Control Panel. Choose a free subdomain, such as `your-store.runasp.net`.
2. Under **Databases**, create an **MSSQL** database. Open it, go to **Users**, and turn on **Remote access**. GitHub needs it to create the tables.
3. Copy two connection strings and add your password where needed: the normal one for step 2, and the one with `public` in the server name for step 3.
4. Open the website, select **Deploy**, and turn on **WebDeploy**. You need the Site, Server and Password shown there in step 3.

You do not create any tables. The first deployment does that, and adds the starting catalog.

## 2. API settings (MonsterASP.NET)

In the website, open **Scripting** > **Environment variables**. Add these, then select **Restart application**:

| Name | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | the normal connection string |
| `Jwt__SigningKey` | a random secret of 32 or more characters. A password manager can make one |
| `AdminSeed__Email`, `AdminSeed__Password`, `AdminSeed__DisplayName` | the first owner of the admin. Use a new password, **not** the development one, which is public |
| `Cors__AllowedOrigins__0` | the storefront's address from step 4, such as `https://your-store.vercel.app`, with no `/` at the end |
| `PayPal__ClientId`, `PayPal__ClientSecret` | optional, from a PayPal **sandbox** app. Without them, checkout offers only Cash on Delivery |
| `Gmail__Address`, `Gmail__AppPassword` | optional, see step 6 |

Leave `ASPNETCORE_ENVIRONMENT` as `Production`, which keeps Swagger and the development admin account off.
After the first owner has signed in, delete `AdminSeed__Password`.

## 3. Deployment (GitHub)

In the repository, open **Settings > Secrets and variables > Actions** and add:

| Kind | Name | Value |
|---|---|---|
| Secret | `MONSTER_DB_CONNECTION_STRING` | the connection string with `public` in the server name |
| Secret | `MONSTER_DEPLOY_PASSWORD` | the WebDeploy password |
| Variable | `MONSTER_DEPLOY_SERVER` | the WebDeploy server, such as `https://siteXXXX.siteasp.net:8172` |
| Variable | `MONSTER_SITE_NAME` | the WebDeploy site, such as `siteXXXX`. The workflow is skipped until this exists, so add it last |

Open **Actions > Deploy backend > Run workflow**. Later merges into `main` deploy by themselves.

Then turn on HTTPS: open a support ticket in the Control Panel and ask for it. On the Free plan support does this, after the site is deployed. The storefront cannot use the API without it.

Open `https://<your site>/api/product/departments`. It should list Women, Men and Children.

## 4. Storefront (Vercel)

1. On [vercel.com/new](https://vercel.com/new), import this repository on the Hobby plan.
2. Set **Root Directory** to `AureliaFrontend/aurelia-storefront`. Vercel finds Vite by itself.
3. Add the environment variable `VITE_API_BASE_URL` = `https://<your site>/api`, then deploy. The build stops with a message if it is missing.
4. Copy the address Vercel gives you into `Cors__AllowedOrigins__0` (step 2) and restart the API.

Vercel also makes a preview address for each pull request. Previews cannot load products, because the API accepts only the addresses you list.
Changing `VITE_API_BASE_URL` takes effect after you redeploy.

## 5. Test

1. Browse, add to the bag, and sign in to the admin at `https://<your store>/#/admin`.
2. Place an order with Cash on Delivery. If PayPal is set up, also pay with a **sandbox** account and with a sandbox test card.
3. Find the order in the admin and mark it For Delivery.

## 6. Emails (optional)

The store works without emails. To send them free from a Gmail address:

1. Create a new Gmail account for the store, such as `your-store@gmail.com`. Do not use your personal one: shoppers see this address, and an app password gives access to its whole mailbox.
2. In that account, turn on [2-Step Verification](https://myaccount.google.com/signinoptions/twosv).
3. Create an [app password](https://myaccount.google.com/apppasswords) and copy the 16 letters. Google shows them once.
4. Add `Gmail__Address` and `Gmail__AppPassword` to the API settings (step 2), then restart the application.
5. Place a Cash on Delivery order with your own email address. Look in Spam if it does not arrive.

Gmail limits how many emails an account can send in a day, so this suits a demo or a small store. With a domain you own, use
[Postmark](https://postmarkapp.com) instead: set `Postmark__ServerToken` and `Postmark__From`, and it takes over from Gmail.

## If something is wrong

| You see | Check |
|---|---|
| "Cannot reach the Aurelia API" | HTTPS is on for the API; `Cors__AllowedOrigins__0` matches the store's address exactly; `VITE_API_BASE_URL` starts with `https://` and ends with `/api` |
| The first page is slow | the free host stops the API when nobody uses it, and it starts again on the next visit |
| *Update the database* fails in GitHub | remote access is on, and the secret uses the `public` server name |
| Orders work but no email | the website's logs. The API logs the reason for each refused email. `535` from Gmail means the address or app password is wrong. Changing the Google password also turns off app passwords |
| Staff are signed out after a restart | `Jwt__SigningKey` is missing |
