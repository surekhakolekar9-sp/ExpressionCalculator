# ExpressionCalculator - GitHub Deployment Instructions

## 📋 Summary

Your **ExpressionCalculator Web API** project is fully initialized with git and ready to deploy to GitHub. All 26 project files have been committed and are ready to push.

**Repository Details:**
- 📍 GitHub Username: `surekhakolekar9-sp`
- 📍 Repository Name: `ExpressionCalculator`
- 📍 Visibility: Public (can be changed to Private)
- 📍 Initial Commit: `dca31ef` (26 files)

## 🚀 Two Options for Deployment

### **Option 1: Automated Deployment (Recommended)**

This is the easiest method using the provided deployment script.

#### Prerequisites:
1. ✅ Repository created on GitHub (see Step 1 below)
2. ✅ Personal Access Token ready

#### Steps:

**Step 1: Create Empty Repository on GitHub**

1. Go to [GitHub New Repository](https://github.com/new)
2. Fill in:
   - **Repository name:** `ExpressionCalculator`
   - **Description:** `A complete ASP.NET Core Web API for evaluating mathematical expressions with proper operator precedence`
   - **Visibility:** Public
   - **Initialize:** ⬜ Leave all unchecked
3. Click **Create repository**
4. ✅ Note the repository URL shown

**Step 2: Run Deployment Script**

```powershell
cd d:\Assignment
.\deploy.ps1
```

When prompted, enter your **GitHub Personal Access Token** (not your password).

**Step 3: Verify**

The script will:
- ✅ Configure the remote repository
- ✅ Rename branch to `main`
- ✅ Push all commits
- ✅ Display success message with repository link

---

### **Option 2: Manual Deployment**

If you prefer to do this step-by-step manually:

#### Prerequisites:
1. ✅ Create empty repository on GitHub (same as Step 1 above)
2. ✅ Open PowerShell in `d:\Assignment`

#### Steps:

```powershell
# Step 1: Add remote repository
git remote add origin https://github.com/surekhakolekar9-sp/ExpressionCalculator.git

# Step 2: Rename branch to main
git branch -M main

# Step 3: Push to GitHub
git push -u origin main
```

**When prompted:** Enter your GitHub Personal Access Token

**Expected output:**
```
Enumerating objects: 26, done.
Counting objects: 100% (26/26), done.
Compressing objects: 100% (25/25), done.
Writing objects: 100% (26/26), 100.5 KiB | 1.52 MiB/s, done.
...
 * [new branch]      main -> main
Branch 'main' set up to track remote branch 'main' from 'origin'.
```

---

## 🔐 GitHub Personal Access Token

If you don't have a token:

1. Go to [GitHub Settings → Developer Settings → Personal access tokens](https://github.com/settings/tokens)
2. Click **Generate new token (classic)**
3. **Token name:** `ExpressionCalculator`
4. **Expiration:** 90 days (or as needed)
5. **Scopes:** Check these:
   - ✅ `repo` (Full control of private repositories)
   - ✅ `workflow` (Update GitHub Action workflows)
   - ✅ `public_repo` (Access public repositories)
6. Click **Generate token**
7. Copy the token immediately (you won't see it again)
8. Use this token when deploying

---

## ✅ What's Being Deployed

**26 Files Included:**
```
📂 ExpressionCalculator.Api/           ← Main Web API
   ├── Controllers/
   ├── Exceptions/
   ├── Interfaces/
   ├── Middleware/
   ├── Models/
   ├── Properties/
   ├── Services/
   ├── Program.cs
   ├── *.json (settings)
   └── ExpressionCalculator.Api.csproj

📂 ExpressionCalculator.Tests/         ← Unit Tests (76 tests)
   ├── CalculationServiceTests.cs
   ├── ExpressionEvaluatorTests.cs
   └── ExpressionCalculator.Tests.csproj

📄 ExpressionCalculator.postman_collection.json
📄 ExpressionCalculator.slnx
📄 README.md
📄 PROJECT_SUMMARY.md
📄 START_HERE.txt
📄 POSTMAN_IMPORT_GUIDE.md
📄 global.json
📄 .gitignore
📄 GITHUB_DEPLOYMENT_GUIDE.md (this file)
📄 deploy.ps1
```

**Excluded Files (via .gitignore):**
- Build output: `bin/`, `obj/`
- IDE files: `.vs/`, `.vscode/`
- NuGet cache: `packages/`

---

## 🔍 Verification Steps

After successful deployment, verify everything:

### 1️⃣ Check Git Configuration
```powershell
git remote -v
# Should output:
# origin  https://github.com/surekhakolekar9-sp/ExpressionCalculator.git (fetch)
# origin  https://github.com/surekhakolekar9-sp/ExpressionCalculator.git (push)
```

### 2️⃣ View Commit History
```powershell
git log --oneline -5
# Should show:
# dca31ef Initial commit: ExpressionCalculator Web API complete implementation
```

### 3️⃣ Check Current Branch
```powershell
git branch -a
# Should show:
#  * main
#    remotes/origin/main
```

### 4️⃣ Verify on GitHub

Visit: `https://github.com/surekhakolekar9-sp/ExpressionCalculator`

Verify these files are present in the repository:
- ✅ ExpressionCalculator.Api/ (folder)
- ✅ ExpressionCalculator.Tests/ (folder)
- ✅ ExpressionCalculator.postman_collection.json
- ✅ README.md
- ✅ PROJECT_SUMMARY.md
- ✅ START_HERE.txt
- ✅ global.json
- ✅ .gitignore

---

## ⚙️ GitHub Repository Settings (Optional)

After deployment, consider:

### Add Repository Topics
Navigate to **Settings → About** and add:
- `expression-parser`
- `asp-net-core`
- `web-api`
- `calculator`
- `csharp`
- `dotnet`
- `openapi`

### Enable Features
- **Discussions:** Enable for team collaboration
- **Wiki:** Link to README and documentation
- **GitHub Pages:** Auto-generate docs from README

### Collaboration
- Add team members under **Settings → Collaborators**
- Set branch protection rules under **Settings → Branches**

---

## 🐛 Troubleshooting

### "Resource not accessible by personal access token"
**Problem:** Token doesn't have `repo` scope  
**Solution:** Generate new token with `repo` and `public_repo` scopes

### "Repository not found"
**Problem:** Repository doesn't exist on GitHub yet  
**Solution:** Create empty repository on GitHub first

### "fatal: 'origin' does not appear to be a 'git' repository"
**Problem:** Remote URL is incorrect  
**Solution:** Run `git remote set-url origin <correct-url>`

### "rejected (non-fast-forward)"
**Problem:** Repository on GitHub is not empty  
**Solution:** Create new empty repository or use `git push -f` (force push only if safe)

### "Authentication failed for 'https://...'"
**Problem:** Personal Access Token is incorrect or expired  
**Solution:** Generate new token and try again

---

## 📞 Support & Next Steps

### After Deployment:
1. ✅ Share repository link with your team
2. ✅ Import Postman collection for API testing
3. ✅ Run `dotnet run` to start the API locally
4. ✅ Access OpenAPI documentation at `/openapi/v1.json`
5. ✅ Run tests with `dotnet test`

### Project Information:
- **Language:** C# (.NET 10)
- **Framework:** ASP.NET Core Web API
- **Testing:** xUnit (76 tests, all passing)
- **Documentation:** OpenAPI/Swagger
- **API Endpoint:** POST `/api/calculations/evaluate`
- **Port:** 5131 (default)

### Documentation Files:
- **START_HERE.txt** - Quick start guide
- **PROJECT_SUMMARY.md** - Complete overview
- **README.md** - Architecture & algorithm details
- **POSTMAN_IMPORT_GUIDE.md** - API testing instructions

---

## ✨ You're Ready!

Your ExpressionCalculator project is production-ready and fully documented. The code is clean, well-tested (76/76 tests passing), and uses modern .NET 10 practices.

**Good luck with your GitHub deployment!** 🎉

---

*Last Updated: 2024*  
*Repository: https://github.com/surekhakolekar9-sp/ExpressionCalculator*
