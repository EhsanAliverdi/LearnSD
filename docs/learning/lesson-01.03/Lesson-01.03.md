# Methods, Control Flow, Validation & Debugging
**LearnSD / Lesson 01.03 • Day 3 • Full course • 17 December 2026**

Study date: 17 December 2026. Planned duration: four hours; actual study time not recorded. Final assessment passed (8.5/10); final repository correction verified by source inspection, not a fresh runtime run.

## Contents
1. Prerequisites and revision • 2. Methods and guard clauses • 3. Parameter passing • 4. Control flow and failure handling • 5. AssetFlow lab and source review • 6. Debugging and verification • 7. Assessment questions • 8. Answer key and progress.

## 1. Prerequisites and revision
Day 2 was conditionally closed (exit 7/10). Retrieve the distinction between references, objects, read-only collections, nullable values, and garbage collection before progressing. Today's objectives are to write clear methods, reason about parameter passing, choose control flow and failure contracts, implement a controlled asset update in the console register, and verify behavior with a debugger.

Session plan: 10 min revision; 20 min methods/parameters; 15 min control flow/validation; 80 min AssetFlow implementation; 70 min debugging/testing; 45 min review. The actual duration was not measured.

### Read-only does not mean immutable
A readonly field cannot be reassigned outside initialization/constructor contexts. Its referenced object can still be mutable. A read-only collection interface restricts operations through that interface; another reference or writable underlying collection may still change it. An immutable collection returns a new collection when changed, but may contain mutable elements.

| Declaration or API | Reassign variable? | Change contents? |
|---|---|---|
| readonly List<T> field | Restricted | Yes |
| IReadOnlyList<T> | Depends on variable | Not through interface |
| Immutable collection | Depends on variable | New collection; elements may remain mutable |

### Shallow copying and nullable defaults
ToList copies the collection structure but shares references to its elements. Clear on the copied list does not clear the original; changing a shared mutable element affects both. GetValueOrDefault turns absent numeric values into zero, which can hide missing required input. Test for null before mapping an editable draft to the domain.

### Garbage collection
An object becomes eligible for collection when it is no longer reachable from any GC root. Roots include live stack/register references, static fields and GC handles. Setting one reference to null does not imply immediate collection. Ordinary new small managed objects typically begin in generation 0; surviving collections may promote them to generation 1 and then 2. Promotion depends on survival, not knowledge of a DI singleton or planned lifetime. Large or pinned objects can follow different allocation rules.

## 2. Methods and guard clauses
A method is a named unit of behavior with a contract: parameters, return type, accessibility and possible side effects. Arguments are the values supplied at a call site. A method may be static (belongs to the type) or instance-based (operates on a receiver). Use short responsibilities and explicit return types.

C# | illustrative example
```csharp
public static decimal CalculateTotal(decimal price, int quantity)
{
    return price * quantity;
}

decimal total = CalculateTotal(100m, 3);
```
The m suffix creates a decimal literal; calling this example returns 300. Parameters are price and quantity; 100m and 3 are arguments.

A guard clause exits early when a precondition fails. Both examples return the same Boolean; the guard-clause form leaves the normal path unnested. A single Boolean expression would also be appropriate here.

```csharp
bool IsValid(int id)
{
    if (id > 0)
    {
        return true;
    }

    return false;
}
```
```csharp
bool IsValid(int id)
{
    if (id <= 0)
        return false;

    return true;
}
```

### Exercise 01: remove duplicate validation
Original repository code:
```csharp
if(asset.Validate().IsValid == false)
    return (false, asset.Validate());
```
Refactor so Validate() is called once; return the existing validation result on failure, preserve the guard clause and behavior. Explain how many times the original calls Validate() for a valid and invalid asset, and why the refactor is better. The invalid path calls it twice, potentially allocating error lists twice, repeating work, or producing inconsistent results if validation has side effects. The valid path already calls once. See answer key.

## 3. Parameter passing
By default C# passes the value of an argument to a parameter. For a value type, that is the value itself; for a reference type, it is a copy of the reference, not a copy of the object. Mutation of a shared object and reassignment of a variable are separate operations.

```csharp
static void Change(int number)
{
    number = 50;
}
int value = 10;
Change(value);
Console.WriteLine(value); // 10
```

For examples throughout this course assume a simple mutable Asset with a writable string Name and an accessible parameterless constructor; the real lab model adds other properties and validation. Snippets are illustrative and not verified executed.

```csharp
static void Change(Asset asset)
{
    asset.Name = "Forklift";
}
var original = new Asset { Name = "Truck" };
Change(original);
Console.WriteLine(original.Name); // Forklift
```
[[diagram:refs]]
A copied reference can mutate the same object, but assigning the local parameter to a different object does not reassign the caller's variable. A ref parameter is an alias for the caller's variable itself. Assignment through that alias can switch which object the caller refers to.

### ref, out, and in
```csharp
static void Change(ref int number)
{
    number = 50;
}
int value = 10;
Change(ref value);
```
The caller must initialize value; ref allows Change to read and reassign the caller's variable.

```csharp
static void GenerateId(out int id)
{
    id = 100;
}
GenerateId(out int assetId);
```
An out argument need not be initialized by the caller; the method must assign it before every normal return, even if returning false. A Try pattern combines a Boolean success flag with an out result.

```csharp
static void Display(in int number)
{
    Console.WriteLine(number);
}
int value = 10;
Display(in value);
```
An in parameter provides a read-only reference to an argument; the method cannot reassign it. It does not make a referenced object immutable. The in modifier can often be omitted at the call site; the compiler can also create a temporary for an argument expression.

| Behavior | Default | ref | out | in |
|---|---|---|---|---|
| By reference | No | Yes | Yes | Yes |
| Caller initialized | Yes | Yes | No | Yes |
| Reassign caller variable | No | Yes | Yes | No |
| Must assign before return | No | No | Yes | No |
| Mutate shared mutable object | Yes | Yes | After assignment | Yes |

## 4. Control flow and failure handling
Use conditions to choose behavior and loops to process sequences. The break, continue and return statements have different scope.

| Statement | Purpose / lab example |
|---|---|
| if / else | Branch based on validation or existence |
| switch | Choose console menu action |
| for | Index-based iteration |
| foreach | Search or enumerate assets |
| while | Continue menu loop while active |
| break | Exit nearest loop or switch |
| continue | Skip current iteration of nearest loop |
| return | Exit the enclosing method |

A return within foreach can stop searching immediately. For a linear search of n elements, best case O(1), worst case O(n), auxiliary space O(1), assuming constant-time comparisons.

### Expected failures versus exceptional failures
A duplicate ID, malformed input, validation error or unsuccessful search is expected in a console workflow. Represent it as a meaningful validation result, Boolean or nullable value. A database connection or file access failure may surface as an appropriate exception; catch at a boundary where recovery, logging or safe reporting is possible. Exceptions can also express invalid API contracts or broken invariants. Do not assume every null or ordinary not-found result must throw.

```csharp
int id = int.Parse(input);
```
Parse can throw on invalid input, so use TryParse for normal user errors.
```csharp
if (!int.TryParse(input, out int id))
{
    Console.WriteLine("Invalid asset ID.");
    return;
}
```
On successful parsing, the method assigns id and returns true; failure is false, with a default numeric output. The guard prevents use of the invalid value.

## 5. AssetFlow lab: controlled update
Repository: EhsanAliverdi/LearnSD, exercises/week-01/AssetFlow.Lab01. Starting code already has Add, GetAll, FindById, AssetViewModel and console menus built with Spectre.Console. No new architecture or packages required. Domain uses Id (init-only), Name, Category, Value and Description; value represents monetary value, not the originally deferred meter reading.

### Independent task
Implement Update, UpdateAssetMenu, MainMenu integration, then debug and verify success/failure scenarios. Suggested contract:
```csharp
public (bool success, ValidationResult validationResult)
    Update(Asset? asset)
{
    // Your implementation
}
```

| Acceptance criterion | Expected behavior |
|---|---|
| Null input | Return failure |
| Invalid asset | Return validation errors |
| Nonexistent ID | Return failure |
| Valid existing ID | Update stored asset |
| Successful update | Preserve original ID |
| Failed update | Leave stored data unchanged |
| Caller mutates input | Stored data stays protected |

Call Validate once; use guard clauses; preserve repository encapsulation and defensive copying. Think: FindById returns a defensive copy. What happens if it is used to locate the asset and its properties are modified? Search the private list directly during internal mutation; keep outward-facing queries defensive.

### Menu and validation flow
Find by ID and edit an AssetViewModel draft. On Confirm & Save, TryToAsset validates draft data including category/value presence, then maps to an Asset. If invalid, stop and display errors. If valid, pass model to repository Update for domain validation and storage. Cancel exits without modifying the stored object. MainMenu dispatches Update Asset and loops after submenu return. Set Description was added after the first code review.

[[diagram:flow]]
Repository validation is needed even when the console ViewModel validates: a future API or direct repository caller might bypass the menu.

### Source review and regression history
Initial submitted repository used Any followed by First, searching twice; it performed correct in-place mutation, preserved ID and protected storage under existing field types. Review asked for one lookup (FirstOrDefault), nullable contract and enum validation. Later commit 19aee50 introduced a regression by using FindById to obtain a copy and omitting the null guard. Commit 4c496ee added TryFindById but retained these issues. Commit be5f13c restored the guard and direct lookup and simplified TryFindById, but contained an extra s after the semicolon; this blocked compilation. Commit 153f92c removed the typo. Final source below is the inspected method with whitespace reformatted for readability.

```csharp
public (bool success, ValidationResult validationResult)
    Update(Asset updatedAsset)
{
    if (updatedAsset == null)
        return (false, new ValidationResult(false,
            new List<string> { "Asset cannot be null" }));

    var validationResult = updatedAsset.Validate();
    if (validationResult.IsValid == false)
        return (false, validationResult);

    var asset = _assets.FirstOrDefault(
        a => a.Id == updatedAsset.Id);
    if (asset == null)
    {
        return (false, new ValidationResult(false,
            new List<string> { "Asset with the same ID does not exist" }));
    }

    asset.Name = updatedAsset.Name;
    asset.Category = updatedAsset.Category;
    asset.Value = updatedAsset.Value;
    asset.Description = updatedAsset.Description;
    return (true, new ValidationResult(true,
        new List<string> { "Asset updated successfully" }));
}
```
FirstOrDefault returns the first matching stored object's reference, or null in this reference-type collection. No extra search or copy is needed for internal mutation. All validation occurs before changes; assignment copies current simple field values. If future fields are mutable nested objects, deeper copy or explicit mapping will be needed.

Final TryFindById (submitted after assessment, using provided improvement):
```csharp
public bool TryFindById(int id, out Asset? asset)
{
    asset = id > 0 ? FindById(id) : null;
    return asset != null;
}
```
Remaining improvements: declare Update nullable if its API intentionally accepts null, reject undefined Category enum values, tidy duplicate using/default! and repeated copy mapping. Optional: annotate TryFindById with NotNullWhen(true) for nullable flow analysis. No changes to application code by assistant.

## 6. Debugging and verification
A breakpoint pauses the debugger before executing a line; inspect the actual values and execution path instead of guessing. Watch evaluates variables/expressions, and the call stack shows the current chain of calls. If a breakpoint never hits, first check whether the caller rejected the operation, then check the correct process/build/debug configuration.

| Operation | VS Code default key | Purpose |
|---|---|---|
| Toggle breakpoint | F9 | Pause at selected line |
| Start / Continue | F5 | Run under debugger / resume |
| Step over | F10 | Run line without entering calls |
| Step into | F11 | Enter the called method |
| Step out | Shift + F11 | Run until returning |
| Watch / Call Stack | Debug view | Inspect state / call chain |

Keys can differ by OS or custom bindings. Original practical exercise: set a breakpoint inside Update; attempt update with negative Value. Inspect updatedAsset, updatedAsset.Value, validationResult.IsValid, validationResult.ErrorMessages, call stack and unchanged storage. Learner observed the repository breakpoint often did not hit because Confirm & Save validated before passing to the repository. This is expected for rejected drafts. Debug directly at Confirm & Save and step into TryToAsset; to exercise repository failure paths, call Update directly with invalid values and observe return/state. Learner said no bug was encountered during initial testing; subsequent source regression was found during review and corrected.

### Build and run sequence
From the project directory (the folder containing AssetFlow.Lab01.csproj), use an installed .NET SDK. Additional reference commands; dotnet build was explicitly requested after the typo fix, but no terminal output was provided.

```bash
cd exercises/week-01/AssetFlow.Lab01
dotnet build
dotnet run
```
Run cd from repository root; it changes the shell's working directory. dotnet build restores dependencies as needed and compiles project outputs locally; success is zero errors (inspect warnings). dotnet run builds as needed and launches the console executable. Try the menu and check results. These do not push anything to GitHub.

### Verification checklist
User submitted all seven as tested and passed before subsequent regression and fixes. Treat them as learner-reported, not independently verified, and re-run after changes. No fresh output was supplied after the final typo fix.

| Case | Result expected |
|---|---|
| Successful update | Retrieve by ID; new values visible |
| Nonexistent ID | Failure; no new asset |
| Invalid name or negative value | Failure; messages |
| Failed update | Original values unchanged |
| Cancel | No stored data changes |
| Duplicate ID on Add | Failure; no duplicate |
| Modify returned asset | Stored data unchanged |

Also test direct null Update, zero value, missing category, undefined enum value (known gap), invalid and missing TryFindById IDs, and caller mutation after Update. Capture build output plus before/after stored values. Test direct repository methods even if menu prevents invalid input. No automated test or timed execution log received.

## 7. Assessment questions (closed-book practice)
All prompts below reproduce the session's examples and questions, with independent exercises separated from answers. Use a simple mutable Asset for examples.

### A. Day 2 revision (10 points)
Q1: Which line compiles and why? Does readonly make list immutable? Differentiate read-only and immutable collections.
```csharp
public class AssetRepository
{
    private readonly List<string> _assets = new();

    public void Update()
    {
        _assets.Add("Truck");        // A
        _assets = new List<string>(); // B
    }
}
```
Q2: Predict both outputs and explain why each operation affects the original list or not.
```csharp
var assets = new List<Asset>
{
    new Asset { Name = "Truck" }
};
var copy = assets.ToList();
copy[0].Name = "Forklift";
copy.Clear();
Console.WriteLine(assets[0].Name);
Console.WriteLine(assets.Count);
```
Q3: Predict both outputs; why is GetValueOrDefault dangerous in mandatory-value validation?
```csharp
decimal? value = null;
decimal a = value.GetValueOrDefault();
decimal b = value ?? 100m;
Console.WriteLine(a);
Console.WriteLine(b);
```
Q4: When is an object eligible for GC? Why might it be promoted? Does assigning null immediately destroy an object?

### B. Parameter passing checkpoint (10 points)
Q1: Predict output and explain why.
```csharp
static void Update(Asset asset)
{
    asset = new Asset { Name = "Forklift" };
}
var asset = new Asset { Name = "Truck" };
Update(asset);
Console.WriteLine(asset.Name);
```
Q2: Predict output and explain why it differs.
```csharp
static void Update(ref Asset asset)
{
    asset = new Asset { Name = "Forklift" };
}
var asset = new Asset { Name = "Truck" };
Update(ref asset);
Console.WriteLine(asset.Name);
```
Q3: Does this compile? Explain and correct if necessary.
```csharp
static bool TryGenerateId(out int id)
{
    return false;
}
```
Q4: Which lines compile and why?
```csharp
static void Update(in Asset asset)
{
    asset.Name = "Forklift";           // A
    asset = new Asset { Name = "Car" }; // B
}
```

### C. Reassessment (10 points)
Q1: Predict output and what happens to each object.
```csharp
static void Update(Asset asset)
{
    asset.Name = "Forklift";
    asset = new Asset { Name = "Car" };
    asset.Name = "Bus";
}
var asset = new Asset { Name = "Truck" };
Update(asset);
Console.WriteLine(asset.Name);
```
Q2: Predict both outputs and explain why.
```csharp
static void Update(ref Asset asset)
{
    asset = new Asset { Name = "Car" };
}
var asset = new Asset { Name = "Truck" };
var original = asset;
Update(ref asset);
Console.WriteLine(asset.Name);
Console.WriteLine(original.Name);
```
Q3: Does it compile? If yes, predict output.
```csharp
static void Update(in Asset asset)
{
    asset.Name = "Car";
    var anotherAsset = new Asset();
}
var asset = new Asset { Name = "Truck" };
Update(in asset);
Console.WriteLine(asset.Name);
```
Final challenge: What are the three outputs? What is the difference between b and c?
```csharp
var a = new Asset { Name = "Truck" };
var b = a;
ref var c = ref a;
a = new Asset { Name = "Car" };
Console.WriteLine(a.Name);
Console.WriteLine(b.Name);
Console.WriteLine(c.Name);
```

### D. Control flow (10 points)
Q1: What is the exact output?
```csharp
for (int i = 1; i <= 5; i++)
{
    if (i == 2)
        continue;
    if (i == 4)
        break;
    Console.WriteLine(i);
}
Console.WriteLine("Done");
```
Q2: Implement ContainsId using foreach, without LINQ. Stop at first matching ID.
```csharp
int[] ids = { 10, 20, 30, 40 };
static bool ContainsId(int[] ids, int target)
{
    // Your implementation
}
```
Q3: Failure result or exception? Explain each: duplicate asset ID, database connection failure, letters instead of numeric ID, and search with no result.

### E. Final assessment (10 points, target 8)
Q1 (3): Implement TryFindById: return true with asset if found, false/null for invalid or missing ID, avoid two searches, maintain defensive copying.
```csharp
public bool TryFindById(int id, out Asset? asset)
{
    // Your implementation
}
```
Q2 (3): Predict both outputs and explain why.
```csharp
static void Replace(ref Asset asset)
{
    asset.Name = "Forklift";
    asset = new Asset { Name = "Car" };
}
var a = new Asset { Name = "Truck" };
var b = a;
Replace(ref a);
Console.WriteLine(a.Name);
Console.WriteLine(b.Name);
```
Q3 (2): Valid data and Confirm & Save, but no asset update. Where place breakpoints, what inspect, and how isolate failure?
Q4 (2): Will this rename stored asset? What additional validation is missing?
```csharp
public bool RenameAsset(int id, string name)
{
    var asset = FindById(id);
    if (asset == null)
        return false;
    asset.Name = name;
    return true;
}
```

## 8. Answer key and learning record
### Revision and first exercise
A1: A compiles, B is a compiler error CS0191, not a runtime InvalidOperationException. Learner missed immutability comparison (1/3). A2: Forklift, 1; separate list structure, shared object (2/2). A3: 0, 100 (default formatting here); learner knew silent required-value logic bug, numerical answers correct (2/2). A4: unreachable from all GC roots, promotion on survival, no immediate destruction; learner described stack-only references and singleton lifetime (1.5/3). Total 6.5/10.

Exercise 01 learner's submitted solution (9/10):
```csharp
var validationResult = asset.Validate();
if(validationResult.IsValid == false)
    return (false, validationResult);
```
Valid original path calls once; invalid twice; revised calls exactly once. Learner initially answered twice without distinguishing paths. Simplify condition to !validationResult.IsValid if desired.

### Parameter passing answers
B1: Truck: copied reference reassignment only affects parameter; learner predicted Forklift and confused mutation (0.5/2.5). B2: Forklift: ref aliases caller variable and reassigns it, not the original object's Name; learner got output but incorrect explanation (1.5/2.5). B3: does not compile; out must be assigned, even on false; learner knew rule but omitted code (2/2.5). B4: A allowed, B compile error; in does not freeze the object (1/2.5).
```csharp
static bool TryGenerateId(out int id)
{
    id = 0;
    return false;
}
```
C1: Forklift; shared original mutated first, then parameter changed to new Car, subsequently Bus; caller still tracks original (4/4). C2: Car, Truck; ref reassigns asset only, original still points to old object. Learner predicted both Car (1/3). C3: compiles; Car; in prohibits reassignment, not mutation or independent allocations (3/3). Total 8/10. Final challenge: Car, Truck, Car (learner outputs correct); b holds reference copy; c aliases a (explanation supplied in feedback).

### Control flow answers
D1: 1, 3, Done on separate lines (3/3). D2 submitted correct:
```csharp
static bool ContainsId(int[] ids, int target)
{
    foreach (int id in ids)
    {
        if (id == target)
        {
            return true;
        }
    }
    return false;
}
```
D2 3/3. D3 4/4: failure, connection exception, validation failure, not-found result. No-result may be null or false depending on contract. Total 10/10.

### Final assessment answers
E1 learner returned a new defensive copy of the already copied result from FindById; no explicit invalid-ID guard. Correct under invariant (2.5/3); optimized implementation in lab above. E2 outputs Car, Forklift; a and b initially share object; first mutation affects both, then a is reassigned by alias while b remains with first object (3/3). E3 start breakpoint in Confirm & Save, examine VM; step into validation, confirm conversion, trace call into repository and check stored object vs copy, result and subsequent retrieval (2/2). E4 no persisted change because FindById returns a copy; call Update on the modified draft or locate stored object directly. Reject blank/whitespace/null names before mutation, and invalid IDs as appropriate. Learner correctly identified copy problem and Update but missed explicit name validation (1/2).

| Assessment | Awarded |
|---|---|
| Revision checkpoint | 6.5/10 |
| Refactor exercise | 9/10 |
| Initial parameter checkpoint | 5/10 |
| Parameter reassessment | 8/10 |
| Final alias challenge | 3/3 outputs; explanation not independently submitted |
| Control flow | 10/10 |
| Final assessment | 8.5/10 |

### Evidence and next steps
Source inspection confirmed final Update, Add refactor, TryFindById, menu integration and ViewModel mapping. Final application commit 153f92c72dc78ddfb64f83fb08f23b8dc345e67b on master reviewed; prior commits 19aee50, 4c496ee, be5f13c showed remediation steps. Earlier learner-reported seven runtime passes do not prove the final changed revision. The final typo fix was confirmed by source; successful build and direct runtime regression verification remain unverified. Actual independent authorship and timed transfer duration are not established. Lesson closed for scheduled progression with theory pass and outstanding runtime evidence.

Provisional proficiency: methods/control flow 3/5; ref/out/in and object/reference reasoning 3/5 (after correction); validation/repository implementation 3/5 by review; debugging 2/5 (learner description, no independent logs); readonly and GC 2/5 remain priority revision. No demonstrated level 4 or 5 yet. Day 1/2 outstanding items remain open unless explicitly verified.

Revision dates for Day 3: 18 December 2026, 24 December 2026, 16 January 2027. Dates only, not scheduled reminders. Day 4: classes, constructors, encapsulation, collections and tests. Start with build and reproduce successful update/read-back + null/direct failure on latest revision; then compare class constructors, access modifiers and collection contracts. Refactor repeated copy/validation without exposing stored objects. No curriculum change.
