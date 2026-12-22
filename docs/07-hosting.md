# 07 – Hosting: Vercel, Azure and Postmark

| Part | Runs on | Updates when |
|---|---|---|
| Storefront and admin (`AureliaFrontend/aurelia-storefront`) | Vercel | `main` changes (Vercel does this itself) |
| API (`AureliaBackend`) | Azure App Service, Linux, .NET 10 | `main` changes under `AureliaBackend/` (`.github/workflows/deploy-backend.yml`) |
| Database | Azure SQL Database | the same workflow applies new migrations before it deploys the API |
| Emails | Postmark, called by the API | |
| Payments | PayPal, called by the API and the checkout page | |

**Never put a password, token or connection string in Git, a chat or a pull request.** This repository is public. Secrets go only in
Azure's environment variables and GitHub's Actions secrets, as described below.

## What it costs

Prices were checked in December 2026 and exclude tax. Confirm them on each site before you pay.

| Service | Plan | About |
|---|---|---|
| Vercel | Pro. Vercel's terms allow the free Hobby plan only for personal or non-commercial use | $20 a month |
| Azure App Service | Basic B1. The free F1 plan is fine for trying things out, but stops after 60 CPU minutes a day | $13 a month |
| Azure SQL Database | Free offer: 100,000 vCore seconds and 32 GB a month | $0 |
| Postmark | Free: 100 emails a month. An order sends 2, so about 50 orders. Basic: 10,000 emails | $0, or $15 a month |
| Domain | any registrar | varies, paid yearly |

Azure SQL's free database sleeps when nobody uses it, and the first visitor afterwards can wait up to a minute.
If the free amount runs out it stays off until next month, unless you choose to pay for extra use. Do not rely on it once you have regular shoppers.

## 1. Database (Azure SQL)

1. Go to [aka.ms/azuresqlhub](https://aka.ms/azuresqlhub) and select **Start free** under *Create a database*. Check that it says the free offer is applied.
2. Name the database `AureliaAtelierDB`. Create a new server with **SQL authentication**, and save the admin login and password in a password manager.
   Choose a region near your shoppers, such as *Southeast Asia* for the Philippines, and use the same region in step 2.
3. For *Behavior when free limit reached*, choose **Auto-pause the database until next month** so it can never charge you.
4. Under *Networking*, choose **Public endpoint** and turn on **Allow Azure services and resources to access this server**. The API and the deployment need it.
5. When it is ready, open the database > **Connection strings** > **ADO.NET (SQL authentication)**. Copy it and put your password in it. You need it twice below.

You do not create any tables. The first deployment does that, and adds the starting catalog.

## 2. API (Azure App Service)

1. In the [Azure portal](https://portal.azure.com), select **App Services** > **Create** > **Web App**.
   Publish: *Code*. Runtime: *.NET 10 (LTS)*. Operating system: *Linux*. Plan: *Basic B1*. Leave its own GitHub deployment off, because this repository has its own.
2. Open **Settings > Configuration > General settings**. Turn on **HTTPS Only**, **Always On** and **SCM Basic Auth Publishing**, then save.
3. Open **Settings > Environment variables** and add:

| Name | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | the connection string from step 1 |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true` (the sign-in limit then counts each visitor, not everyone together) |
| `Jwt__SigningKey` | a random secret of 32 or more characters. Your password manager can make one |
| `AdminSeed__Email`, `AdminSeed__Password`, `AdminSeed__DisplayName` | the first owner of the admin. Use a new password, **not** the development one, which is public |
| `Cors__AllowedOrigins__0` | the storefront's address, such as `https://your-store.vercel.app`, with no `/` at the end |
| `Postmark__ServerToken`, `Postmark__From` | from step 5 |
| `PayPal__ClientId`, `PayPal__ClientSecret` | from a PayPal **sandbox** app until you have tested |
| `PayPal__Environment` | `sandbox`, later `live` |

Do not set `ASPNETCORE_ENVIRONMENT`. It is `Production` by default, which keeps Swagger and the development admin account off.
After the first owner has signed in, delete `AdminSeed__Password`.

## 3. Deployment (GitHub)

1. In the web app's *Overview*, select **Download publish profile**. The file is a password: delete it when you finish this step.
2. In the GitHub repository, open **Settings > Secrets and variables > Actions**.
   - *Secrets* > `AZURE_WEBAPP_PUBLISH_PROFILE`: everything in that file
   - *Secrets* > `AZURE_SQL_CONNECTION_STRING`: the connection string from step 1
   - *Variables* > `AZURE_WEBAPP_NAME`: the web app's name. The workflow is skipped until this exists, so add it last
3. Open **Actions > Deploy backend > Run workflow**. Later merges into `main` deploy by themselves.
4. Open `https://<the web app's default domain>/api/product/departments`. It should list Women, Men and Children.

If *Update the database* fails because the server is not reachable, check step 1.4.

## 4. Storefront (Vercel)

1. On [vercel.com/new](https://vercel.com/new), import this repository.
2. Set **Root Directory** to `AureliaFrontend/aurelia-storefront`. Vercel finds Vite by itself.
3. Add the environment variable `VITE_API_BASE_URL` = `https://<the web app's default domain>/api`, then deploy. The build stops with a message if it is missing.
4. Copy the address Vercel gives you into `Cors__AllowedOrigins__0` in Azure (step 2.3).

If you add your own domain in Vercel, add it in Azure too, as `Cors__AllowedOrigins__1`. Include both the `www` and plain address if both open the store.
Vercel also makes a preview address for each pull request. Previews cannot load products, because the API accepts only the addresses you list.
Changing `VITE_API_BASE_URL` takes effect after you redeploy.

## 5. Emails (Postmark)

1. Create a server in [Postmark](https://postmarkapp.com) and copy its **Server API token** into `Postmark__ServerToken` in Azure.
2. Add your own domain as a sender, and copy the DNS records Postmark shows to where you bought the domain. A `vercel.app` or `gmail.com` address cannot be used.
3. Set `Postmark__From` in Azure to an address on it, such as `Aurelia Atelier <orders@your-domain.com>`.
4. **Request approval** in Postmark. Until it is approved, Postmark delivers only to addresses on your own domain, so shoppers get nothing.

Hosting does not change how emails are sent. The API sends each one while it answers the request, so nothing depends on background work.

## 6. Test, then go live

1. Place an order with a PayPal **sandbox** account and one with a sandbox test card. Use an email address Postmark can deliver to.
2. Check that the confirmation email arrives and that the order is in the admin at `https://<your store>/#/admin`.
3. Mark it For Delivery and check that the second email arrives.
4. To take real money, put a **live** PayPal app's ID and secret in Azure and set `PayPal__Environment` to `live`. Place one small real order and refund it in PayPal.

## If something is wrong

| You see | Check |
|---|---|
| "Cannot reach the Aurelia API" | `Cors__AllowedOrigins__0` matches the store's address exactly; `VITE_API_BASE_URL` starts with `https://` and ends with `/api` |
| The first page takes up to a minute | the free database was asleep |
| Orders work but no email | the web app's **Log stream**. The API logs Postmark's reason for each refused email. Also check Postmark's approval |
| Staff are signed out after a restart | `Jwt__SigningKey` is missing |
