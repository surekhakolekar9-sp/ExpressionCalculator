# 📮 Postman Collection - Quick Import Guide

## ✅ **Postman Collection Created!**

A complete Postman collection has been created with **50+ test cases** organized by category.

**File:** `ExpressionCalculator.postman_collection.json`

---

## 🚀 **How to Import into Postman**

### **Step 1: Download/Copy the Collection File**
- File location: `D:\Assignment\ExpressionCalculator.postman_collection.json`

### **Step 2: Open Postman**
1. Click **File** → **Import**
   - Or use keyboard: `Ctrl+O`

### **Step 3: Import the Collection**
**Option A: Import from File**
1. Click the **File** tab
2. Select the `ExpressionCalculator.postman_collection.json` file
3. Click **Import**

**Option B: Drag & Drop**
1. Drag the collection file directly into Postman window
2. It will auto-import!

**Option C: Paste Raw JSON**
1. Click **Paste Raw Text** tab
2. Copy-paste the entire JSON content
3. Click **Import**

---

## 📋 **Collection Contents**

### **Organized into 7 Categories:**

#### **1. Valid Expressions** (4 tests)
- ✅ Basic Addition (2+3 = 5)
- ✅ Basic Subtraction (10-5 = 5)
- ✅ Basic Multiplication (2*3 = 6)
- ✅ Basic Division (10/2 = 5)

#### **2. Operator Precedence** (4 tests)
- ✅ 4+5*2 = 14 (not 18) ⭐ Critical!
- ✅ 10-2*3 = 4 (not 24) ⭐ Critical!
- ✅ 2*3+4 = 10
- ✅ 100/10+5*2 = 20

#### **3. Left-to-Right Evaluation** (3 tests)
- ✅ 2*3*4 = 24 (left-to-right)
- ✅ 100/2/5 = 10 (left-to-right)
- ✅ 10-1-2-3 = 4 (left-to-right)

#### **4. Decimal Division** (4 tests)
- ✅ 1/2 = 0.5
- ✅ 3/2 = 1.5
- ✅ 4+5/2 = 6.5
- ✅ 4+5/2-1 = 5.5

#### **5. Complex Expressions** (2 tests)
- ✅ 10-2*3+100/5 = 24
- ✅ 2+3*4/2-1 = 7

#### **6. Error Cases** (6 tests)
- ❌ Empty Expression
- ❌ Division by Zero
- ❌ Invalid Character (#)
- ❌ Consecutive Operators (++)
- ❌ Operator at Start (+4)
- ❌ Operator at End (4+)

#### **7. Edge Cases** (4 tests)
- ✅ Large Numbers (999999999+999999999)
- ✅ Single Number (42)
- ✅ Expression with Spaces (4 + 5 * 2)
- ✅ Zero Operations (0+0)

**Total: 27 Pre-built Test Cases**

---

## 🧪 **Running Tests**

### **Run Individual Test**
1. Click on a request (e.g., "4+5*2")
2. Click **Send**
3. See response in the bottom pane

### **Run Multiple Tests**
1. Click on a folder (e.g., "Operator Precedence")
2. Click **»** (Run Collection) icon
3. All tests in folder run automatically!

### **Run Entire Collection**
1. Click the collection name: "ExpressionCalculator API"
2. Click **»** (Run Collection) icon
3. All 27 tests run with results!

---

## 🔧 **Setting the Base URL**

The collection uses a **variable** for the base URL:

**Default:**
```
{{base_url}} = http://localhost:5131
```

### **To Change the URL:**

**Option 1: Edit Variable**
1. Click **ExpressionCalculator API** collection
2. Click **Variables** tab
3. Change `base_url` value to your server
4. Click **Save**

**Option 2: Use Different Environments**
1. Create a new **Environment** in Postman
2. Set `base_url` variable to your server
3. Select environment from dropdown before running tests

**Common URLs:**
```
Local (Windows):  http://localhost:5131
Local (HTTPS):    https://localhost:5000
Remote Server:    http://192.168.1.100:5131
Production:       https://api.production.com
```

---

## ✅ **Automatic Test Validation**

**Many requests include automatic tests!**

When you send a request, Postman will:
- ✅ Verify HTTP status code (200 for success, 400 for errors)
- ✅ Check response format
- ✅ Validate result values
- ✅ Display test results below response

**Example Test (Precedence Validation):**
```
✓ Status is 200
✓ Result equals 14 (precedence correct)
```

---

## 📊 **Viewing Results**

### **Response View**
- **Body** - JSON response
- **Tests** - Automated test results
- **Status** - HTTP status code

### **Test Results**
- 🟢 **Green** = Test passed
- 🔴 **Red** = Test failed

---

## 🎓 **Example Usage**

### **Quick Test of Precedence**

1. Import collection
2. Set `base_url` to `http://localhost:5131`
3. Navigate to **Operator Precedence** folder
4. Click on **"4+5*2"** request
5. Click **Send**
6. See result: `{"expression":"4+5*2","result":14}` ✅

### **Full Test Run**

1. Import collection
2. Click **ExpressionCalculator API** in left panel
3. Click **Run Collection** (▶ icon)
4. All 27 tests execute
5. View summary showing passes/failures

---

## 💡 **Tips & Tricks**

### **Copy Request as cURL**
1. Right-click any request
2. Select **Copy as cURL**
3. Paste in terminal to test from command line

### **Export Test Results**
1. After running collection
2. Click **Export Results** button
3. Save as JSON for reporting

### **Share with Team**
1. Upload collection file to shared drive
2. Team members import the same file
3. Everyone has identical test suite!

---

## 🔍 **Understanding Collection Structure**

**JSON Hierarchy:**
```
ExpressionCalculator API (Collection)
├── Variables
│   └── base_url: http://localhost:5131
├── Valid Expressions (Folder)
│   ├── Basic Addition
│   ├── Basic Subtraction
│   ├── Basic Multiplication
│   └── Basic Division
├── Operator Precedence (Folder)
│   ├── 4+5*2 = 14
│   ├── 10-2*3 = 4
│   └── ...
├── Left-to-Right Evaluation (Folder)
│   └── ...
├── Decimal Division (Folder)
│   └── ...
├── Complex Expressions (Folder)
│   └── ...
├── Error Cases (Folder)
│   └── ...
└── Edge Cases (Folder)
    └── ...
```

---

## 🚨 **Troubleshooting**

| Problem | Solution |
|---------|----------|
| "Cannot connect to localhost:5131" | Verify API is running (`dotnet run`) |
| "Import fails with error" | Ensure file is valid JSON (check for syntax errors) |
| "Tests show red (failed)" | Check if expected value matches actual result |
| "Cannot find base_url variable" | Click on collection and check Variables tab |
| "Port 5131 not available" | Change `base_url` variable to correct port |

---

## 📮 **Sharing the Collection**

### **Email to Team**
- Attach: `ExpressionCalculator.postman_collection.json`
- Instructions: "Import using File → Import"

### **GitHub/OneDrive**
- Upload collection file to repo
- Team clones and imports

### **Postman Cloud (Requires Account)**
1. Click collection gear icon
2. Select **Share**
3. Create Postman account
4. Share link with team

---

## 🎉 **You're Ready to Test!**

**Next Steps:**
1. ✅ Open Postman
2. ✅ Import the collection file
3. ✅ Verify `base_url` points to your API
4. ✅ Click on any test and **Send**
5. ✅ See response and automatic validation results!

**All 27 test cases are ready to validate your API! 🚀**

---

## 📝 **Notes**

- Tests include both **success cases** and **error cases**
- Automatic validation checks response format and values
- Collection uses variables for easy environment switching
- Perfect for team collaboration and CI/CD integration

---

**Happy Testing! 🧪**
