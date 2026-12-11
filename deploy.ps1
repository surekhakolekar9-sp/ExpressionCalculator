#!/usr/bin/env powershell
# GitHub Deployment Script for ExpressionCalculator
# This script automates the git push to your GitHub repository

$username = "surekhakolekar9-sp"
$repo = "ExpressionCalculator"
$repoUrl = "https://github.com/$username/$repo.git"

Write-Host "================================================" -ForegroundColor Cyan
Write-Host "ExpressionCalculator - GitHub Deployment" -ForegroundColor Cyan
Write-Host "================================================" -ForegroundColor Cyan
Write-Host ""

# Check if we're in the right directory
if (-not (Test-Path ".git")) {
    Write-Host "ERROR: Not a git repository. Please run this from the project root." -ForegroundColor Red
    exit 1
}

Write-Host "Step 1: Configuring remote repository..." -ForegroundColor Green
Write-Host "Repository URL: $repoUrl" -ForegroundColor Gray

# Check if remote already exists
if (git config --get remote.origin.url) {
    Write-Host "⚠️  Remote 'origin' already configured. Updating..." -ForegroundColor Yellow
    git remote set-url origin $repoUrl
} else {
    Write-Host "Adding new remote 'origin'..." -ForegroundColor Gray
    git remote add origin $repoUrl
}

Write-Host ""
Write-Host "Step 2: Preparing branch for GitHub..." -ForegroundColor Green
git branch -M main
Write-Host "✓ Branch renamed to 'main'" -ForegroundColor Green

Write-Host ""
Write-Host "Step 3: Pushing code to GitHub..." -ForegroundColor Green
Write-Host "⚠️  You will be prompted for your GitHub Personal Access Token" -ForegroundColor Yellow
Write-Host ""

git push -u origin main

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "================================================" -ForegroundColor Green
    Write-Host "✅ Deployment Successful!" -ForegroundColor Green
    Write-Host "================================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Repository is now live at:" -ForegroundColor Gray
    Write-Host "https://github.com/$username/$repo" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Gray
    Write-Host "  1. Visit your repository on GitHub" -ForegroundColor Gray
    Write-Host "  2. Verify all files are present" -ForegroundColor Gray
    Write-Host "  3. Add repository topics (optional)" -ForegroundColor Gray
    Write-Host "  4. Share the link with your team" -ForegroundColor Gray
    Write-Host ""
} else {
    Write-Host ""
    Write-Host "❌ Deployment failed. Please check the error messages above." -ForegroundColor Red
    Write-Host ""
    Write-Host "Common issues:" -ForegroundColor Gray
    Write-Host "  - Invalid Personal Access Token" -ForegroundColor Gray
    Write-Host "  - Repository doesn't exist on GitHub" -ForegroundColor Gray
    Write-Host "  - Repository is not empty (should be created empty)" -ForegroundColor Gray
    exit 1
}
