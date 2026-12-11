#!/usr/bin/env powershell
# GitHub Deployment Script for ExpressionCalculator
# This script automates the git push to your GitHub repository

$username = "surekhakolekar9-sp"
$repo = "ExpressionCalculator"
$repoUrl = "https://github.com/$username/$repo.git"

Write-Host "================================================"
Write-Host "ExpressionCalculator - GitHub Deployment"
Write-Host "================================================"
Write-Host ""

# Check if we're in the right directory
if (-not (Test-Path ".git")) {
    Write-Host "ERROR: Not a git repository. Please run this from the project root."
    exit 1
}

Write-Host "Step 1: Configuring remote repository..."
Write-Host "Repository URL: $repoUrl"
Write-Host ""

# Check if remote already exists
if (git config --get remote.origin.url) {
    Write-Host "Remote 'origin' already configured. Updating..."
    git remote set-url origin $repoUrl
} else {
    Write-Host "Adding new remote 'origin'..."
    git remote add origin $repoUrl
}

Write-Host ""
Write-Host "Step 2: Preparing branch for GitHub..."
git branch -M main
Write-Host "Branch renamed to 'main'"

Write-Host ""
Write-Host "Step 3: Pushing code to GitHub..."
Write-Host "You will be prompted for your GitHub Personal Access Token"
Write-Host ""

git push -u origin main

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "================================================"
    Write-Host "SUCCESS! Deployment Complete!"
    Write-Host "================================================"
    Write-Host ""
    Write-Host "Repository is now live at:"
    Write-Host "https://github.com/$username/$repo"
    Write-Host ""
    Write-Host "Next steps:"
    Write-Host "  1. Visit your repository on GitHub"
    Write-Host "  2. Verify all files are present"
    Write-Host "  3. Add repository topics (optional)"
    Write-Host "  4. Share the link with your team"
    Write-Host ""
} else {
    Write-Host ""
    Write-Host "FAILED! Deployment did not complete."
    Write-Host ""
    Write-Host "Common issues:"
    Write-Host "  - Invalid Personal Access Token"
    Write-Host "  - Repository does not exist on GitHub"
    Write-Host "  - Repository is not empty (create empty repo first)"
    Write-Host ""
    exit 1
}
