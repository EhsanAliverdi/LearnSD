# Classes, constructors, encapsulation & collections

**LearnSD | Day 04 | Lesson 01.04 | Full course**  
Study sessions: 18 and 30 December 2026 (Sydney). Completed: 30 December 2026. Planned: 4 hours; actual study time unknown.

## 1. Objectives and starting point

Build on Lesson 01.03's methods, validation, debugging and defensive references. Learn to initialise valid domain objects; protect state through access modifiers and meaningful operations; copy objects safely; choose collection types by access pattern; and verify changes with automated xUnit tests. Keep the console product (AssetFlow.Lab01), .NET 10 and Spectre.Console; do not expand architecture. The Day 3 final assessment was 8.5/10, with final runtime retest pending.

**Plan (4 hours, estimated, not time logged):** revision/regression 25 min; theory 45 min; implementation 100 min; testing 50 min; final assessment 20 min. The lesson spans two study dates.

**Contents:** 2 Regression testing; 3 Classes and constructors; 4 Encapsulation and atomic updates; 5 Copy constructors; 6 Collections; 7 Repository lab; 8 xUnit lab; 9 Final assessment; 10 Answer key and evidence; 11 Handoff.

## 2. Regression testing before refactoring

Working directory: the root of the personal LearnSD repository. The application is in `exercises/week-01/AssetFlow.Lab01`; the solution is `LearnSD.slnx`. Use an installed .NET 10 SDK.

```powershell
dotnet build
```

Build the solution, restoring dependencies as necessary and compiling code. Check the build summary for errors and warnings; successful compilation is not proof of functionality.

```powershell
dotnet run --project exercises/week-01/AssetFlow.Lab01
```

Build/run the chosen console project; `--project` selects its directory. No remote files are changed. Use fictional assets; exit the menu normally. Earlier Day 3 logic mistakenly mutated a defensive copy rather than the repository's stored asset. The corrected code looks up the stored object directly.

<!-- diagram:copy -->

**Original regression exercise**
- Test A: find asset ID 1, change its name to Updated Laptop, save, find ID 1 again and verify its name.
- Test B: directly call the repository with a null asset, an asset with negative value, and a valid asset whose ID does not exist; verify failure without corruption.
- Test C: predict the output below before execution, then verify. Temporary direct probes in Program.cs are acceptable; remove afterward.

```csharp
var repository = new AssetRepository();

var asset = repository.FindById(1);

asset!.Name = "Modified Laptop";

var result = repository.FindById(1);

Console.WriteLine(result!.Name);
```

This is the original Day 3 API before private setters. On today's final model, use `asset!.UpdateName("Modified Laptop")`. The null-forgiving operator `!` only suppresses compiler diagnostics; it does not prevent runtime null exceptions.

**Evidence:** learner supplied console asset details (ID 1, Name Updated Lapotop, Value 1500, Category Forklift). UI prevented invalid inputs by report; actual direct invalid update output and copy prediction runtime output were not supplied at this checkpoint. Prediction: the stored name stays unchanged. Later unit tests cover constructor rejection, null/missing update, read-back and returned-copy protection on the newer revision.

## 3. Classes and constructors

A class defines state (properties) and behaviour (methods); an object is one instance, with its own instance state. Multiple objects can follow the same definition and hold different values. Constructors initialise state. C# supplies an implicit parameterless instance constructor only when no instance constructor is declared in a normal class. Overloads allow different parameter lists; a copy constructor is an ordinary constructor accepting an instance.

Original Asset constructors (before refactoring):

```csharp
public Asset() { }

public Asset(
    int id,
    string name,
    Category category,
    decimal value,
    string? description = "")
{
    Id = id;
    Name = name;
    Category = category;
    Value = value;
    Description = description;
}
```

A parameterless constructor facilitates draft objects, but can permit invalid domain instances. Parameterised constructors can require inputs and enforce rules. Removing the empty constructor by itself is insufficient: invalid arguments still require validation. Seeded data can use the parameterised constructor; a mutable ViewModel remains appropriate for collecting incomplete input.

### Initialisation order

```csharp
public class Asset
{
    public string Name { get; set; } = "Unknown";

    public Asset()
    {
        Name = "Default";
    }
}
var asset = new Asset
{
    Name = "Laptop"
};
```

Illustrative snippet: property initializer sets Unknown, constructor body sets Default, object initializer sets Laptop after construction. In a derived class, base/derived initializer details require additional care; that is beyond this lesson.

<!-- diagram:init -->

The earlier model permitted both `new Asset()` and `new Asset(-1, "", Category.Vehicle, -500)`. The object could exist in invalid state even though Validate() subsequently detected it. An **invariant** is a rule that must remain true throughout the valid lifetime of an object.

### Constructors checkpoint (before checking answers)

1. Will the following compile? Why?

```csharp
public class Vehicle
{
    public Vehicle(string name)
    {
    }
}
var vehicle = new Vehicle();
```

2. Predict the three outputs and explain why.

```csharp
public class Asset
{
    public int Value { get; set; } = 10;

    public Asset()
    {
        Value = 20;
    }

    public Asset(int value)
    {
        Value = value;
    }
}

var a = new Asset();
var b = new Asset(50);
var c = new Asset(80) { Value = 100 };

Console.WriteLine(a.Value);
Console.WriteLine(b.Value);
Console.WriteLine(c.Value);
```

3. In AssetFlow, would you keep the parameterless constructor on Asset or remove it? Explain the impact on AssetViewModel and validation.

## 4. Encapsulation and atomic updates

Encapsulation controls access and changes to internal state, rather than merely declaring fields private. Unrestricted setters permit `asset.Name = "";` and `asset.Value = -5000;`. Private setters plus meaningful methods can protect invariants.

| Modifier | Accessible from |
|---|---|
| public | Any accessible calling code |
| private | Containing type |
| protected | Containing class and derived classes |
| internal | Same assembly |
| protected internal | Same assembly OR derived classes |
| private protected | Containing class and derived classes in same assembly |

| Property declaration | Meaning |
|---|---|
| public decimal Value { get; set; } | Anyone can read and write |
| public decimal Value { get; private set; } | Only containing type sets |
| public decimal Value { get; init; } | Write during initialization |
| public decimal Value { get; } | Getter-only auto-property, assign in constructor or initializer |

An init-only ID may still be overwritten with an object initializer after the constructor. Getter-only ID prevents that bypass. A read-only property containing a reference does not automatically make the referenced object immutable.

Illustrative behavioural update:

```csharp
public class Asset
{
    public decimal Value { get; private set; }

    public void ChangeValue(decimal newValue)
    {
        if (newValue < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newValue));
        }

        Value = newValue;
    }
}
```

This protects updates but not all construction paths unless construction also validates.

| Layer | Responsibility |
|---|---|
| AssetViewModel | Collect incomplete inputs; show friendly errors |
| Asset | Enforce ID, name, category and value invariants |
| AssetRepository | Store assets; enforce unique IDs; protect ownership |

### Encapsulation checkpoint

1. Which statements cause compilation errors and why?

```csharp
public class Asset
{
    public int Id { get; init; }
    public string Name { get; private set; } = "";
}

var asset = new Asset { Id = 1 };

asset.Id = 2;
asset.Name = "Laptop";
```

2. Implement Rename(string newName) inside Asset. Prevent null, empty or whitespace names; trim valid names; protect Name against unrestricted external modification.

3. Suppose setters become private. Redesign the repository's update assignments while maintaining encapsulation:

```csharp
asset.Name = updatedAsset.Name;
asset.Value = updatedAsset.Value;
asset.Category = updatedAsset.Category;
```

### Mini challenge: validate before changing anything

The learner proposed UpdateName and UpdateAsset. The original UpdateName used `string.IsNullOrWhiteSpace(name.Trim())`; Trim runs first and throws NullReferenceException for a null input. Instead check `string.IsNullOrWhiteSpace(name)` before trimming. Reuse validation consistently during construction and mutation.

Earlier proposed update (illustrative problematic code):

```csharp
public void UpdateAsset(Asset updatedAsset)
{
    UpdateName(updatedAsset.Name);
    Category = updatedAsset.Category;
    Value = updatedAsset.Value;
    Description = updatedAsset.Description;
}
```

If a later validation throws after a name change, the object can be partially modified. Atomicity in this single-threaded example means validate every prospective value before assigning any. It is not a guarantee of concurrent atomicity or database transactions.

<!-- diagram:atomic -->

**Mini-challenge requirements:** constructor prevents invalid initial state; Name, Category, Value and Description are not externally writable; UpdateAsset validates all inputs before mutation; reject mismatched IDs; failed update leaves the original unchanged. Submit the updated Asset class first; do not refactor the whole application yet.

**Revision 2 review `fb9438b`:** ID check `id < 0` allowed zero; init-only ID still bypassable using `new Asset(1, "Laptop", Category.Computer, 1500) { Id = 0 }`. Null source dereferenced before check; public setters persisted; repository did not call UpdateAsset. `category == default` rejects valid Other (=0) and accepts undefined casts (e.g. (Category)999). Different-ID check present for non-null sources; no full prevalidation.

**Revision 3 correction checklist:** (1) correct ID validation and prevent initializer bypass; (2) correct enum validation; (3) null checks before property access; (4) private setters; (5) validate all incoming values before changing; (6) call UpdateAsset in repository; (7) consistent constructor and update validation. Source reviewed in `f899c1c`, score 9/10. A nullable description still called Trim() directly; later corrected to `description?.Trim()`. Category validity still missing from Validate().

## 5. Copy constructors and chaining

Repeated copying in Add, GetAll and FindById originally mapped every field separately:

```csharp
new Asset(
    asset.Id,
    asset.Name,
    asset.Category,
    asset.Value,
    asset.Description
);
```

A copy constructor centralises mapping. Here is an illustrative simple example:

```csharp
public class Vehicle
{
    public string Name { get; private set; }

    public Vehicle(string name)
    {
        Name = name;
    }

    public Vehicle(Vehicle source)
    {
        ArgumentNullException.ThrowIfNull(source);

        Name = source.Name;
    }
}
var original = new Vehicle("Car");
var copy = new Vehicle(original);
```

Constructor chaining reuses an initialisation path:

```csharp
public Vehicle(string name)
{
    Name = name;
}

public Vehicle() : this("Unknown")
{
}
```

**Independent challenge:** fix null description; implement `public Asset(Asset source)`, chain it to the parameterised constructor; handle a null source correctly; replace repeated mappings in all three repository methods with `new Asset(asset)`.

**Bonus interview question:** If Asset contains a List<MaintenanceRecord>, would the copy constructor automatically deep-copy the list? Explain why.

**Revision 5 trap:** the learner wrote the null check in the copy constructor body after `: this(asset.Id, asset.Name, asset.Category, asset.Value, asset.Description)`. Arguments are evaluated before the delegated constructor and the body, so null throws earlier. The corrected version validates the first argument before subsequent dereferences:

```csharp
public Asset(Asset asset)
    : this(
        asset?.Id ?? throw new ArgumentNullException(nameof(asset)),
        asset.Name,
        asset.Category,
        asset.Value,
        asset.Description)
{
}
```

If null, the thrown exception stops the argument evaluation. The final model implements this at revision 6. The learner's bonus answer correctly identified that direct assignment would share a list reference. Explicit copying choices matter:

<!-- diagram:deep -->

```csharp
copy.Records = original.Records;
copy.Records = original.Records.ToList();
copy.Records = original.Records.Select(r =>
    new MaintenanceRecord(r)).ToList();
```

First shares the list, second builds a separate list but shares mutable element objects, third copies each element assuming MaintenanceRecord's own constructor recursively copies the mutable state that requires independence. These are illustrative alternatives, not implemented AssetFlow features.

## 6. Collections and lookup trade-offs

| Collection | Typical use |
|---|---|
| T[] | Fixed-length indexed data |
| List<T> | Resizable ordered sequence |
| Dictionary<TKey, TValue> | Unique key to value lookup |
| HashSet<T> | Unique values and membership |
| Queue<T> | FIFO work processing |
| Stack<T> | LIFO history or undo |

The previous repository used `private readonly List<Asset> _assets = new();` and `_assets.FirstOrDefault(a => a.Id == id);`. List sequential lookup is O(n) worst case. Dictionary hashes keys to locate entries, yielding expected/average O(1) lookup with suitable hashing, not a guarantee for every case. Hash collisions and resizing affect costs.

<!-- diagram:lookup -->

| Operation | List | Dictionary |
|---|---|---|
| Search by asset ID | O(n) worst | O(1) average |
| Duplicate ID check | O(n) worst | O(1) average |
| Add without duplicate check | O(1) amortised | O(1) average amortised |
| Iterate all assets | O(n) | O(n) |
| Memory | Usually lower | Usually higher |

Dictionary has no guaranteed ordering contract; sort explicitly when order matters. Key and Asset.Id duplicate the identity, so enforce consistency at insertion and avoid uncontrolled ID mutation.

### Collections checkpoint

1. What happens?

```csharp
var assets = new Dictionary<int, string>();

assets.Add(1, "Laptop");
assets.Add(2, "Forklift");
assets.Add(1, "Computer");
```

2. Difference between these operations?

```csharp
assets.Add(1, "Laptop");

assets[1] = "Laptop";
```

3. Would you replace List<Asset> with Dictionary<int, Asset> in AssetFlow? Explain benefits and disadvantages.

## 7. AssetRepository refactoring lab

Use `private readonly Dictionary<int, Asset> _assets;` in concept (learner named it _asset). Preserve public method signatures and menu behaviour.

```csharp
if (!dictionary.ContainsKey(id))
{
    dictionary.Add(id, asset);
}
bool success = dictionary.TryAdd(id, asset);

if (dictionary.TryGetValue(id, out var asset))
{
    Console.WriteLine(asset.Name);
}

foreach (var asset in dictionary.Values)
{
    Console.WriteLine(asset.Name);
}
```

These are separate illustrative alternatives. TryAdd avoids separate duplicate-check lookup and returns false when a key exists; TryGetValue returns false for missing keys and avoids throwing KeyNotFoundException. Values permits iteration of entries' values; do not leak mutable stored objects through it.

**Acceptance criteria (15–20 minutes target, not measured):** convert four seed records; Add via TryAdd; Update and FindById via TryGetValue; GetAll via Values; preserve defensive copying; correct copy-constructor null handling; build and run. No FirstOrDefault/Any ID lookups; validate before modification; no unnecessary classes.

Revision 7 `a2ee1f2` contained ContainsKey then Add, plus an unnecessary alias around TryGetValue. Revision 8 `b4616da` corrected both; 9/10 then 10/10 for requested corrections. Final source patterns (abridged; see exact repository source at the pinned commit below):

```csharp
var newAsset = new Asset(asset);
var added = _asset.TryAdd(newAsset.Id, newAsset);

if (!_asset.TryGetValue(updatedAsset.Id, out var existingAsset))
{
    // Return failure (actual code returns a tuple)
}
existingAsset.UpdateAsset(updatedAsset);

var assetsCopy = _asset.Values.Select(a => new Asset(a)).ToList();
return assetsCopy.AsReadOnly();
```

Updated model uses getter-only ID, private setters, guard clauses for positive ID, nonblank name, defined Category via Enum.IsDefined, nonnegative Value and optional description. Category.Other is legitimate. UpdateAsset rejects null then mismatched ID, validates then mutates. Repository finds the actual stored object, calls UpdateAsset and returns results. Add/Find/GetAll produce defensive copies. A read-only list wrapper alone would not protect mutable elements.

**Remaining improvements:** duplicate validation remains; Validate lacks enum check though constructor prevents invalid enum, and ViewModel's TryToAsset can throw on programmatically supplied undefined enum rather than return false. Add and Update accept nonnullable Asset signatures despite null failure behaviour. Improve duplicate ID failure message, duplicate using/default! cleanup. Seed labels/categories are synthetic and not always semantically matched.

## 8. Automated unit testing with xUnit

Automated tests make behaviour repeatable. Unit tests should inspect an observable outcome, fail when the intended behaviour is broken, and isolate setup. Testing an exception alone is not testing unchanged state. The AAA pattern: Arrange creates input and dependencies, Act performs one behaviour, Assert verifies outcome.

### Setup commands (as taught)

All from LearnSD repository root. Long command lines are visually wrapped in PDF; source Markdown preserves each complete command.

```powershell
dotnet new xunit -n AssetFlow.Lab01.Tests -o tests/AssetFlow.Lab01.Tests -f net10.0
```

Create xUnit test project, with -n project name, -o output directory, -f target framework. Restore packages using NuGet. Expected: template and project created. The learner instead placed it alongside the app at exercises/week-01/AssetFlow.Lab01.Tests; use actual path for subsequent commands if following their layout.

```powershell
dotnet sln LearnSD.slnx add tests/AssetFlow.Lab01.Tests/AssetFlow.Lab01.Tests.csproj
```

Add project to existing solution; this edits LearnSD.slnx. Verify project listed in solution. Next command adds a project reference to allow tests to compile against the application.

```powershell
dotnet add tests/AssetFlow.Lab01.Tests/AssetFlow.Lab01.Tests.csproj reference exercises/week-01/AssetFlow.Lab01/AssetFlow.Lab01.csproj
```

The exact taught commands are above; learner's verified source shows sibling project reference and solution membership, not exact commands executed. Additional reference commands for learner's actual folder:

```powershell
dotnet sln LearnSD.slnx add exercises/week-01/AssetFlow.Lab01.Tests/AssetFlow.Lab01.Tests.csproj
dotnet add exercises/week-01/AssetFlow.Lab01.Tests/AssetFlow.Lab01.Tests.csproj reference exercises/week-01/AssetFlow.Lab01/AssetFlow.Lab01.csproj
```

Do not recreate the project if it already exists. The learner's project targets net10.0, includes xunit 2.9.3, runner 3.1.4, Microsoft.NET.Test.Sdk 17.14.1 and coverlet.collector 6.0.4 (source inspected).

### Worked example (instructor-provided)

```csharp
using AssetFlow.Lab01.Models;
using Xunit;

public class AssetTests
{
    [Fact]
    public void Constructor_ValidName_ShouldTrimName()
    {
        // Arrange
        var name = "  Laptop  ";

        // Act
        var asset = new Asset(
            1, name, Category.Computer, 1500);

        // Assert
        Assert.Equal("Laptop", asset.Name);
    }
}
```

Fact marks a single test. Assertions fail when behaviour differs from the expectation. A test class's constructor can create a fresh in-memory repository for each xUnit test instance.

| Assertion | Purpose |
|---|---|
| Assert.Equal(expected, actual) | Match expected value |
| Assert.True / Assert.False | Check Boolean outcome |
| Assert.Null / Assert.NotNull | Check absence / presence |
| Assert.Throws<T>(() => ...) | Expect exact exception type |
| Assert.NotSame(a, b) | Verify reference identity differs |

### Independent testing assignment (as assigned)

AssetTests.cs: construct with ID 0, negative value, and undefined category (ArgumentException); copy constructor null (ArgumentNullException); Update with different ID, exception and original unchanged.

AssetRepositoryTests.cs: add duplicate ID returns failure; update null returns failure; update missing ID returns failure; update existing ID followed by FindById returns updated details; modify retrieved Asset using UpdateName and stored Asset must remain unchanged. Repository begins with IDs 1–4 already populated. Time target 30–45 minutes, without AI assistance (not measured).

```powershell
dotnet test
```

Build, discover and execute tests from solution/project in current directory. Inspect pass/fail/skip counts. In this repository, explicit solution selection is clearer:

```powershell
dotnet test LearnSD.slnx
```

Push test project to GitHub and report actual output. The assistant could inspect files but could not execute tests because .NET SDK unavailable in its environment.

### Unit test correction record

Revision 9 `f08db93` had 11 tests, 8/10. In mismatched-ID test the input values were identical except for ID; it asserted only the exception. A different-ID update with different values and before snapshot better tests unchanged state. In the retrieval-copy test, the learner explicitly called repository.Update, testing persistence rather than isolation. Update-existing setup tried to Add seed ID 1 and ignored failure.

Revision 10 `badc0a9` introduced IComparable<Asset> comparing ID, name (ordinal), value, description (ordinal), and category; it is an ordering interface, not required for equality tests. Added a new isolation test but reversed the assertion:

```csharp
Assert.NotEqual(asset.CompareTo(retrievedUpdatedAsset), 0);
```

Correct comparison, if using this ordering implementation, is `Assert.Equal(0, asset.CompareTo(retrievedUpdatedAsset));`. Prefer direct property assertions for specific expectations.

Revision 11 `ef1f681` fixes the seeded-ID setup and uses actual source below for defensive copying. The supplied suite comprises six Asset tests and six repository tests, including the additional explicit save test.

```csharp
[Fact]
public void ModifyRetrievedAsset_ShouldNotModifyStoredAsset_WhenUpdateIsNotCalled()
{
    // Arrange
    var asset = new Asset(id: 13, name: "Asset 1",
        category: Category.Other, value: 0m);
    var addResult = _repository.Add(asset);
    Assert.True(addResult.success);

    var retrievedAsset = _repository.FindById(13);
    Assert.NotNull(retrievedAsset);

    // Act
    retrievedAsset.UpdateName("Modified Name For Asset 1");

    // Assert
    var storedAsset = _repository.FindById(13);
    Assert.Equal("Asset 1", storedAsset?.Name);
    Assert.NotSame(retrievedAsset, storedAsset);
}
```

Source excerpt reflowed for page width (logic unchanged). Other tests verify name trimming, zero ID, negative value, invalid enum, null copy, mismatched ID leaves original unchanged, duplicate add, null update, nonexistent update, successful update, and explicitly persisting a modified retrieved asset.

Reported local test result (30 December; verbatim; not assistant-run):

```text
Passed!  - Failed: 0, Passed: 12, Skipped: 0, Total: 12, Duration: 56 ms - AssetFlow.Lab01.Tests.dll (net10.0)
```

Unit testing assignment 10/10 after correction by source review and learner-reported execution. This does not establish complete test coverage. Typical warnings in source: deliberate null test inputs passed to nonnullable signatures, duplicate usings, test class UnitTest1 name. Improve later.

## 9. Final assessment (10 marks, threshold 8/10)

Attempt without notes first. Time target 10–15 minutes, not observed.

**Q1 (3 marks):** predict all three outputs and explain why.

```csharp
var repository = new AssetRepository();

var a = new Asset(
    10, "Laptop", Category.Computer, 1500);

repository.Add(a);

var b = repository.FindById(10)!;

a.UpdateName("Dell");
b.UpdateName("HP");

Console.WriteLine(a.Name);
Console.WriteLine(b.Name);
Console.WriteLine(repository.FindById(10)!.Name);
```

**Q2 (4 marks):** Write an xUnit test proving that modifying an asset passed into repository.Add() afterward does not modify the stored asset. Follow Arrange–Act–Assert.

**Q3 (3 marks):** New requirement permits changing an asset's ID after registration. Repository uses Dictionary<int, Asset>. What problems could this introduce? How would you implement safely? How would you ensure an unsuccessful ID change leaves the repository unchanged?

## 10. Answer key, assessment and review

**Regression:** Day 3 test C would print the original seeded name (Laptop) when run on a fresh repository, because FindById returns a defensive copy. A fresh repository is distinct from the interactive app's previously updated state. UI input guards do not prove direct repository behaviour.

**Constructors:** Q1 no implicit parameterless constructor after declaring a parameterised one. Q2 20, 50, 100; property initializer precedes body, object initializer follows. Q3 use constructor guards for valid domain creation, replace seed initializers, leave draft ViewModel mutable and validate before mapping. Learner Q1 3/3, Q2 4/4, Q3 1.5/3 because seed issue solvable, removing default is insufficient and ViewModel impact missing. 8.5/10.

**Encapsulation:** both final assignments fail: init cannot be normally reassigned after initialization, and private setter inaccessible. Validate name before Trim; private setter plus controlled method. Repository locates object, domain validates before state mutation. Learner Q1 3/3, Q2 2/3 (Trim null bug), Q3 3/4 (method useful, incomplete protection/prevalidation). 8/10.

**Copy constructors:** fix null source in the first chained argument before access. List direct reference shares list; ToList copies the container, not mutable elements. Copy challenge 8.5/10 (null source bug); bonus 10/10; corrected in revision 6.

**Collections:** Q1 third Add throws ArgumentException; Q2 Add rejects duplicate while indexer inserts missing or updates existing. TryAdd true/false; TryGetValue returns false for missing key while indexer read throws KeyNotFoundException. Q3 faster lookup on average, extra memory and key-ID consistency; no guaranteed order. Learner scored 3/3, 2.5/3, 3/4 = 8.5/10. Their ID-duplication observation was good.

**Final Q1:** Dell, HP, Laptop. Both Add and FindById copy. UpdateName on caller or retrieved object does not mutate underlying record; explicit Update is needed. Learner submitted correct outputs and explanation (3/3).

**Final Q2: learner's submitted code (4/4 by source inspection, not yet executed/pushed)**

```csharp
[Fact]
public void ModifyingAddedAsset_ShouldNotModifyStoredAsset_WhenUpdateIsNotCalled()
{
    // Arrange
    var asset = new Asset(id: 14, name: "Asset 14", category: Category.Other, value: 0m);
    var addResult = _repository.Add(asset);
    Assert.True(addResult.success);

    var storedAsset = _repository.FindById(14);
    Assert.NotNull(storedAsset);

    // Act
    asset.UpdateName("Modified Name For Asset 14");

    // Assert
    var storedAssetAfterUpdate = _repository.FindById(14);
    Assert.Equal("Asset 14", storedAssetAfterUpdate?.Name);
    Assert.NotSame(asset, storedAssetAfterUpdate);
}
```

The name check is the decisive behavioural assertion; NotSame is additional reference evidence. Add this test to the repository test class and run it. Do not claim 13 tests passed until a new result is supplied.

**Final Q3:** learner identified duplicate key and key-ID mismatch, suggested double-checks and defensive copies. Award 1.5/3: no concrete rekey operation or rollback/atomicity mechanism. For the single-threaded lab, validate old/new ID, reject equal/duplicate or decide no-op semantics, construct replacement preserving all properties, then safely make the new entry and remove the old only after successful insertion; if removal fails, undo insertion. No mutations before validation. More robust strong exception safety can stage a candidate dictionary then swap the reference; if concurrent, use a lock around the complete operation or a suitable transaction. Database constraints and transactions are future topics. Immutable IDs are often preferable; no actual ID-change feature requested.

| Assessment | Awarded score |
|---|---|
| Constructors | 8.5/10 |
| Encapsulation | 8/10 |
| Mini-challenge revision 3 | 9/10 (remaining issues later corrected) |
| Copy constructors | 8.5/10, bonus 10/10 |
| Collections | 8.5/10 |
| Repository refactor | 9/10, then 10/10 for corrections |
| Unit test review | 8/10, then 10/10 after corrections |
| Final assessment | 8.5/10 (3 + 4 + 1.5), pass |

**Provisional proficiency (roadmap 0–5):** 3/5 classes/constructors, encapsulation, defensive copying, dictionary usage and unit testing after review/guidance. 2/5 atomic multi-step operations/rekey trade-offs. Evidence is code inspection, submitted transfer answers and learner-reported run; no independently measured timing or independent authorship verification. Not proof of senior mastery.

## 11. Handoff and revision

Lesson 01.04 scheduled study completed 30 Dec 2026, final assessment passed. Revision dates: 31 Dec 2026, 6 Jan 2027 and 29 Jan 2027. Dates only; no reminders created. Next: **Day 05 — Git, Independent Coding, Edge Cases & Review**, proposed Lesson 01.05; roadmap Week 1 also includes maintenance domain terminology and customer workflows. Begin by adding the final Q2 test, run dotnet test LearnSD.slnx, record actual pass/fail and review git status/diff before staging and committing (additional Day 5 reference, not executed today). Review Day 2/3 due topics; do not infer earlier deferred test outputs.

Outstanding: final question 2 test not included in 12 reported tests; GetAll copy/collection snapshot, cancellation and menu readback on latest revision, explicit zero/missing ViewModel value distinction and undefined ViewModel enum scenario; null/whitespace name tests and optional null description; consistent duplicate validation, nullable contracts, NotNullWhen on TryFindById, IComparable only if ordering is needed; earlier Day 1 meter reading requirement, environment/IL checks and Day 2 GC/boxing remain deferred. Current product still uses financial Value not meter readings. No curriculum change.

**Sources and references:** current LearnSD master roadmap v4, lesson continuity, Day 3 handoff/progress, Day 4 conversation and application/test source at commit ef1f68193589f5acd72c0cdedf13740770952898. Repo: https://github.com/EhsanAliverdi/LearnSD ; exact app/test sources in exercises/week-01/AssetFlow.Lab01 and AssetFlow.Lab01.Tests. Microsoft Learn xUnit tutorial (consulted during lesson): https://learn.microsoft.com/en-us/dotnet/core/testing/unit-testing-csharp-with-xunit . No assistant execution of dotnet; actual test output supplied by learner. Some explanations are concise paraphrases of original teaching; exercises and commands preserved, code excerpts clearly labelled.
