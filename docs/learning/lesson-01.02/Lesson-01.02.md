# C# Types, Memory and Nullability

**LearnSD · Lesson 01.02 · Day 02**  
Study record: 8–11 December 2026 (initial examples recorded 8–9 Dec; current assessments 10–11 Dec). Actual hours not recorded. Conditional closeout: 11 December 2026. Stack: C# / .NET 10 console lab, AssetFlow.Lab01. Source review revision: `c6843662154b2a2c1135953e515f1ff4e6530590`.

## Course map and objectives

1. Value and reference semantics; 2. Stack and heap; 3. Nullability; 4. Boxing and generics; 5. Garbage collection and disposal; 6. AssetFlow lab; 7. Closed-book checkpoints; 8. Answer key, evidence and handoff.

By the end, explain assignment and mutation, predict output without executing, distinguish absence from zero, identify boxing overhead, explain object reachability and disposal, and protect repository boundaries. The planned four-hour session allocated 45 minutes theory, 45 minutes independent exercises, 90 minutes product implementation, 30 minutes testing and 30 minutes interview/revision. This is planned time, not actual time. Day 1 runtime verification remains outstanding.

## 1. Value types and reference types

A variable of a value type directly contains its value. Assignment copies that value. Examples: `int`, `bool`, `decimal`, enums and structs. A variable of a reference type contains a managed reference (or null). Assignment copies the reference, not the object. Examples: classes, arrays, strings and delegates. Shared references mean that changes to a mutable object are observable through both references. Reassignment is different from mutation. Strings are immutable reference types: reassigning a string variable does not change another variable's string.

```csharp
int a = 100;
int b = a;
b = 200;
Console.WriteLine(a); // 100
```

```csharp
Asset a = new Asset { Id = 1 };
Asset b = a;
b.Id = 5;
Console.WriteLine(a.Id); // 5
```

The second example uses the original illustrative mutable Asset class, not the final model with an init-only Id. Replacing `b` with `new Asset { Id = 5 }` instead would leave `a.Id` equal to 1. A struct copy can itself contain reference fields; copying it does not recursively copy their objects.

## 2. Stack and managed heap

Each thread has a call stack with frames for method execution; frames unwind as calls return. The managed heap stores managed objects that may outlive the method allocating them. The CLR tracks live references, including roots in registers, stack locations, static fields and runtime handles. Do not say that value types always live on the stack or that reference variables always live on the heap. Fields are stored inline in their containing object; locals can be held in registers or optimized away by the JIT.

```csharp
public class Asset
{
    public int Id;
    public decimal Value;
    public string Name = "";
}
```

```csharp
Asset asset = new Asset();
asset.Id = 1;
asset.Value = 15000;
asset.Name = "Forklift";
```

The Id and Value fields are value types stored inside the Asset object; Name contains a reference to a string object. The following original simulator steps illustrate sharing, mutation, reassignment and loss of reachability (use `Asset? b` in a real nullable-enabled example if assigning null):

```csharp
int count = 10;
Asset a = new Asset { Id = 1 };
Asset b = a;
b.Id = 5;
b = new Asset { Id = 20 };
b = null;
```

After the third line only one Asset exists; after mutation both see Id 5. After reassignment there are two objects. After null assignment the second can be collected if no other live reference exists. This is a conceptual example; the JIT determines actual lifetimes. “Managed reference” is more precise than “pointer” here.

## 3. Nullability

Null represents absence. Zero is a meaningful reading or financial value; null means not recorded. The original examples were `int id = null;` (compile error), `int? id = null;`, `decimal? price = null;` and `DateTime? lastService = null;`. `int? id;` and `Nullable<int> id;` are equivalent declarations (a local must be assigned before reading). `Nullable<T>` is a struct with a presence indicator and a value; it is not the same as a nullable-reference annotation.

| Expression for `int? id = null` | Result |
|---|---|
| `id.HasValue` | False |
| `id.Value` | InvalidOperationException |
| `id.GetValueOrDefault()` | 0 |
| `id.GetValueOrDefault(50)` | 50 |
| `id ?? -1` | -1 |
| `id == null` | True |

When `id = 25`, HasValue is true, Value and both default methods return 25, and the coalescing expression returns 25. This is a logical representation, not an exact physical layout. In contrast, `string?` is a compiler annotation; it does not create a new runtime type. With nullable analysis enabled, `string name = null;` warns, whereas `string? description = null;` is permitted. Warnings do not enforce runtime invariants. In the original contrast both `string name = null;` and `string? name = null;` were separate examples, not two declarations in one scope.

```csharp
int? length = asset.Name?.Length;
string name = asset.Name ?? "Unknown";
asset.Description ??= "Not provided";
int length = asset.Name!.Length;
```

These are separate examples: `?.` short-circuits member access for a null receiver; `??` supplies a fallback; `??=` assigns only if null; `!` suppresses a compiler warning, not a runtime exception. The last line can throw NullReferenceException. A nullable-value `.Value` access instead throws InvalidOperationException when absent.

A draft may contain missing ID, name, description and value. A registered asset should have a required positive unique ID, non-empty name and known non-negative financial value; description is optional. Non-nullable properties alone do not establish business rules. For example, `Id = 0`, `Name = ""`, `Value = -500` are still assignable in a mutable model. Validation checks acceptability; encapsulation restricts changes; nullability represents absence. Keep these responsibilities separate.

## 4. Boxing, unboxing and generic collections

Boxing converts a value type to `object` (or an implemented interface) by placing a copy in a managed object and returning its reference. Unboxing retrieves the value of the matching boxed type. Reference-to-reference casts are not boxing. The original examples:

```csharp
int number = 100;
object obj = number; // Boxing
int result = (int)obj; // Unboxing
```

```csharp
int a = 10;
object b = a;
a = 50;
int c = (int)b;
c = 200;
```

The box retains 10, a becomes 50, and c becomes 200 independently. Unboxing is not numeric conversion: `long result = (long)obj;` compiles but throws InvalidCastException when obj contains a boxed int. Correct: `long result = (long)(int)obj;`.

```csharp
ArrayList numbers = new ArrayList();
numbers.Add(10);
numbers.Add(20);
numbers.Add(30);
int first = (int)numbers[0];
```

```csharp
List<int> numbers = new List<int>();
numbers.Add(10);
numbers.Add(20);
numbers.Add(30);
int first = numbers[0];
```

These separate examples use System.Collections and System.Collections.Generic respectively. ArrayList boxes three integers; List<int> stores integers directly in its backing array. Generic collections provide type safety and avoid this particular allocation overhead. Both lists allocate backing storage. Avoid assuming all generic operations never box, or that every conceptual allocation survives JIT optimization. Measure performance before optimizing.

## 5. Garbage collection and disposal

GC reclaims managed memory occupied by unreachable objects. It traces references from GC roots. Setting one reference to null does not destroy an object; other references can keep it alive. Eligibility does not guarantee immediate reclamation, and unreachable cycles can be collected. The original example `Asset asset = new Asset { Id = 1 }; asset = null;` illustrates this only when no other live references exist.

| Generation | Typical contents | Collection frequency |
|---|---|---|
| Gen 0 | New, short-lived small objects | Most frequent |
| Gen 1 | Survivors of Gen 0 | Less frequent |
| Gen 2 | Longer-lived survivors | Least frequent |

An ordinary small object usually starts in Gen 0 and can be promoted after surviving collections. Collecting younger generations avoids repeatedly scanning the full managed heap and usually reduces overhead. Singleton services and caches may survive longer, but DI lifetime does not assign a generation. Temporary DTOs and validation results may die quickly. Optional depth: large objects (generally at least 85,000 bytes) typically go on the LOH, collected with Gen 2. Do not routinely call `GC.Collect()` to remedy retention.

```csharp
public static class AssetRepository
{
    private static List<Asset> assets = new();
    public static void Add(Asset asset)
    {
        assets.Add(asset);
    }
}
```

This illustrative static repository keeps assets reachable as long as its list retains them. Unbounded caches, static collections, subscriptions and long-lived services can cause managed retention. Keeping necessary data is not itself a leak. In an application retaining every log message forever, use an appropriate logging provider, bounded buffering, persistence and retention instead of an unbounded in-memory list.

```csharp
using var stream = File.OpenRead("assets.json");
// Read the file
```

Execute within a method where the file exists. `using` calls Dispose at scope exit, including when an exception occurs, to release resources deterministically. GC is responsible for memory; disposal releases resources such as file handles and connections. Dispose does not immediately remove an object from the heap; assigning null does not reliably release a file handle. Finalization may eventually release a handle but is not the correct resource-lifetime strategy.

## 6. AssetFlow lab — reference safety

Starting point: Day 1 console asset register in `exercises/week-01/AssetFlow.Lab01`. The project targets net10.0, nullable analysis enabled, Spectre.Console 0.57.2. Use fictional data. Do not introduce EF, a database, DI framework or a new architecture. The actual model uses financial Value, not the original Day 1 meter reading; that requirement remains deferred.

### 6.1 Assignment and acceptance criteria

Original lab tasks (condensed wording): separate the draft from the registered asset; reproduce shared-reference mutation; prevent external mutation; test all acceptance criteria. Draft allows incomplete fields; registered ID positive and unique, Name non-empty, Value known and non-negative, Description optional. Category became required in the actual implementation. Draft ID uses 0 as a missing sentinel rather than nullable int. Do not equate missing category with `Other` or missing value with 0.

| Acceptance criterion | Final static review |
|---|---|
| Register valid asset | Supported |
| Reject null or empty name | Supported |
| Reject missing or zero ID | Supported |
| Reject duplicate ID | Supported |
| Reject missing or negative financial value | Supported via draft; negative also at repository |
| Accept financial value of zero | Supported |
| Accept null description | Supported; draft mapping normalizes to empty |
| Draft mutation cannot change stored asset | Supported |
| Retrieved objects cannot mutate stored asset | Supported by copies |

The previous review mistakenly claimed that the learner ticked all nine criteria; the visible conversation contains no submitted checklist or runtime logs. The 9/9 is a static assessment of the intended normal workflow, not executed tests. The repository model permits default zero if constructed directly, so the absence distinction is enforced at the draft boundary; invalid enum values are not checked. Runtime verification remains open.

Original reference-safety reproduction prompt (illustrative mutable model):

```csharp
Asset asset = new Asset
{
    Id = 1,
    Name = "Forklift",
    Value = 15000
};
AssetRepository.Add(asset);
asset.Name = "Truck";
```

Assume the repository stores the supplied object reference directly. When listing assets, will it show Forklift or Truck? This original snippet was conceptual (the actual repository later became an instance class). Run the following equivalent on an instance with a valid category and unused ID, as supplied in the review:

```csharp
AssetRepository repository = new();
Asset asset = new Asset
{
    Id = 100,
    Name = "Forklift",
    Category = Category.Forklift,
    Value = 15000
};
repository.Add(asset);
asset.Name = "Truck";
Console.WriteLine(repository.FindById(100)?.Name);
```

Compare the expected output before and after defensive copying. The initial implementation returns Truck; the final implementation should return Forklift. These are predicted outcomes, not verified execution. Original design questions: what classes separate an incomplete and registered asset? What name does the repository show after changing the added asset from Forklift to Truck? How do you prevent outside code from changing a registered asset? Learner proposed Model/ViewModel separation and revalidation. The initial direct-reference example would print Truck, not preserve Forklift. Validation alone cannot prevent later mutation.

### 6.2 Evolution of the code reviews

Revision `2b8e896`: ViewModel created a new Asset, but required fields stayed nullable. `Value = this.Value ?? 0` lost the distinction between absent and zero; `Value <= 0` rejected zero. `Category = this.Category ?? default` mapped missing to Other (enum value 0). `_assets.Add(asset)` stored the caller's reference; `GetAll()` returned `_assets`; `FindById()` exposed a stored mutable object. Repeated validation was noted. Source assessment: 7/9.

Revision `58f3a61`: `GetAll()` returned `_assets.AsReadOnly()` and FindById returned a new Asset with copied fields. DisplayAssets accepted IEnumerable<Asset>. The wrapper protected collection structure but not mutable elements; it was a live view. Add still exposed a shared reference. Final revision resolved the main boundaries by copying in all three methods.

### 6.3 Final implementation excerpts (reviewed source)

`Models/Asset.cs`: Id uses init; Name, Category and Value are non-nullable; Description is optional. Constructor sets the properties. The validation checks positive Id, non-empty Name and non-negative Value. Exact relevant declarations:

```csharp
public int Id { get; init; } = 0;
public string Name { get; set; } = string.Empty;
public Category Category { get; set; } = default!;
public decimal Value { get; set; } = 0;
public string? Description { get; set; } = string.Empty;
```

`ViewModels/AssetViewModel.cs` validates ID, name, missing value, negative value and missing category before mapping. Actual conversion method:

```csharp
public bool TryToAsset([NotNullWhen(true)] out Asset? asset)
{
    this.ValidationResult = this.Validate();
    if (!this.ValidationResult.IsValid)
    {
        asset = null;
        return false;
    }
    asset = new Asset
    {
        Id = this.Id,
        Name = this.Name!,
        Category = this.Category!.Value,
        Value = this.Value!.Value,
        Description = this.Description ?? string.Empty
    };
    return true;
}
```

`NotNullWhen(true)` (System.Diagnostics.CodeAnalysis) tells the compiler the output is non-null on true; it does not enforce the contract at runtime. The menu uses `if (!vm.TryToAsset(out var asset)) break;` before `_assetRepository.Add(asset)`. The null-forgiving operators rely on validation, not runtime null checks.

`Repositories/AssetRepository.cs`: Add validates, checks uniqueness then stores a new object; FindById returns a new object or null. Actual copying statements:

```csharp
var _asset = new Asset(
    asset.Id,
    asset.Name,
    asset.Category,
    asset.Value,
    asset.Description
);
_assets.Add(_asset);
```

```csharp
public IReadOnlyList<Asset> GetAll()
{
    var assetsCopy = _assets.Select(a => new Asset(
        a.Id,
        a.Name,
        a.Category,
        a.Value,
        a.Description
    )).ToList();
    return assetsCopy.AsReadOnly();
}
```

This returns a read-only snapshot of separate objects, rather than a live view of the internal list. FindById uses the same constructor to copy the five fields. Since those fields are values or immutable strings, this is enough for the current model. If a mutable nested collection is added, copy it too. A list of mutable documents may also require copies of individual documents.

### 6.4 Collection safety and alternatives

`_assets.ToList()` creates a new list with the same element references. Clearing that list does not clear the original; mutating a shared Asset does affect the original. `_assets.AsReadOnly()` wraps the original list: callers cannot modify collection structure through the wrapper, but elements remain mutable and changes to the original list are visible. Returning only an IReadOnlyList interface is not by itself a guarantee of immutable underlying data. `private readonly List<Asset> _assets = new();` prevents field reassignment outside permitted initialization contexts, not adding/removing/clearing elements. Public `set` allows external changes; `private set` allows changes within the declaring type; `init` allows assignment during initialization, not necessarily exactly once. None of these creates deep immutability by itself.

Two alternatives were discussed: defensive copying at boundaries, or immutable objects plus controlled updates/replacement. The final recommendation was defensive copying for this lab (not a mandatory broader architecture change). The final implementation checklist was: create a reusable copying method; copy when adding; copy elements returned by GetAll; correct required property nullability; validate missing ViewModel values before mapping; accept zero and reject negative/missing values; avoid validating twice; build and test all nine criteria. The constructor was reused, but repeated mapping and validation remain open. A copy constructor can reduce repeated mapping:

```csharp
public Asset(Asset source)
    : this(source.Id, source.Name, source.Category,
           source.Value, source.Description)
{
}
```

This is a suggested refactor, not submitted code. A second suggestion caches the validation result:

```csharp
var validation = asset.Validate();
if (!validation.IsValid)
    return (false, validation);
```

Remaining minor issues: duplicate validation on invalid input, repeated copying in three methods, invalid enum values not checked, unnecessary `default!` on enum, duplicate using directive. Constructors and deeper encapsulation belong to Day 4. No application code was changed by the reviewer.

### 6.5 Reproducible verification — additional reference commands

No exact terminal commands were issued or confirmed in the Day 2 transcript; the learner reported commits and pushes and source revisions were retrieved. The following commands are additional reference, not verified execution. Run from the repository root (a personal clone), with .NET 10 SDK and NuGet access. `dotnet --info` checks installed SDK/runtime; `git status` shows local state; `git log -1 --oneline` identifies checked-out revision. They do not change application files.

```powershell
dotnet --info
git status
git log -1 --oneline
```

Build the console project (restores dependencies as needed, creates local build outputs), then run the same project interactively. `--project` selects the project file; `--no-build` reuses the previous successful build. A successful build has no errors; inspect warnings too. Do not run the second command if the first fails.

```powershell
dotnet build exercises/week-01/AssetFlow.Lab01
dotnet run --project exercises/week-01/AssetFlow.Lab01 --no-build
```

Use a scratch method or independent test harness for boundary tests; avoid leaving temporary test code in production paths. Register a unique ID (seed IDs 1–4), valid name and category, with zero; verify saved data. Try invalid IDs, whitespace, missing/negative value, missing category, duplicate ID and optional description. After registration modify the draft, the passed Asset, a FindById result and a GetAll result, and verify that a fresh lookup still returns the original. Verify GetAll's collection is read-only and old snapshots do not gain newly added assets. Expected results are hypotheses, not actual test output. Capture commands, build output and each expected/actual outcome. For the separate update workflow: `git diff` shows unstaged changes; `git add <path>` stages selected files; `git diff --cached` reviews staged changes; `git commit -m "message"` records a local commit; `git push` publishes to the configured remote branch (verify branch and authorization). No push by the learner was independently observed beyond retrieved revisions.

## 7. Closed-book checkpoints — original exercises

Answer before reading section 8. These are standalone examples using the original mutable Asset model where necessary; the final init-only Id would not permit mutation in some examples. Assessment prompts are reproduced or lightly condensed; original code syntax is retained. Give the result AND reasoning, not just output.

### A. Value/reference prediction (8 points)

```csharp
// A1
int a = 100;
int b = a;
b = 200;
Console.WriteLine(a);
```

```csharp
// A2
Asset a = new Asset { Id = 1 };
Asset b = a;
b.Id = 5;
Console.WriteLine(a.Id);
```

```csharp
// A3
Asset a = new Asset { Id = 1 };
Asset b = a;
b = new Asset { Id = 5 };
Console.WriteLine(a.Id);
```

```csharp
// A4
string a = "Forklift";
string b = a;
b = "Truck";
Console.WriteLine(a);
```

### B. Memory and references (6 points)

```csharp
// B1: Where is Id stored, and why?
public class Asset { public int Id; }
Asset asset = new Asset();
asset.Id = 10;
```

```csharp
// B2: Object count and two outputs?
Asset a = new Asset { Id = 1 };
Asset b = a;
Asset c = b;
c.Id = 100;
Console.WriteLine(a.Id);
Console.WriteLine(b.Id);
```

```csharp
// B3: Is the object eligible for GC? Why?
Asset a = new Asset { Id = 1 };
Asset b = a;
a = null;
```

### C. Nullability (10 points)

```csharp
// C1: Three outputs and why?
int? a = null;
Console.WriteLine(a.HasValue);
Console.WriteLine(a.GetValueOrDefault());
Console.WriteLine(a ?? 100);
```

```csharp
// C2: Compile? Runtime behaviour?
decimal? price = null;
Console.WriteLine(price.Value);
```

```csharp
// C3: Output and operators?
string? name = null;
int length = name?.Length ?? 0;
Console.WriteLine(length);
```

```csharp
// C4: Does ! prevent an exception?
string? name = null;
Console.WriteLine(name!.Length);
```

C5: Given the draft Asset model with nullable Id, Name, Description and Value, which properties remain nullable in a registered asset requiring unique ID, non-empty name and known non-negative value? Explain.

### D. Boxing and unboxing (8 points)

```csharp
// D1: Output and why?
int a = 10;
object b = a;
a = 500;
Console.WriteLine(b);
```

```csharp
// D2: Runtime behaviour and fix?
object a = 100;
decimal b = (decimal)a;
Console.WriteLine(b);
```

```csharp
// D3: Does boxing/unboxing occur? Output and why?
Asset asset = new Asset { Id = 10 };
object obj = asset;
Asset result = (Asset)obj;
result.Id = 50;
Console.WriteLine(asset.Id);
```

```csharp
// D4: Which boxes, how many, and which would you choose?
List<object> listA = new();
List<int> listB = new();
for (int i = 0; i < 10000; i++)
{
    listA.Add(i);
    listB.Add(i);
}
```

### E. Garbage collection (10 points)

```csharp
// E1: List remains reachable. Can Asset be collected?
List<Asset> assets = new();
Asset? a = new Asset { Id = 1 };
assets.Add(a);
a = null;
```

E2: Add `assets.Clear();` to E1. Assuming no other references, is it eligible and is memory reclaimed immediately? E3: Explain Gen 0, 1, 2 and why generations are used.

```csharp
// E4: Why can memory grow? How to fix the design?
public static class RequestLogger
{
    private static List<string> logs = new();
    public static void Log(string message)
    {
        logs.Add(message);
    }
}
```

```csharp
// E5: Is null a good way to release the file handle?
var stream = File.OpenRead("assets.json");
// Read the file
stream = null;
```

### F. Code review assessment (6 points)

```csharp
public List<Asset> GetAll()
{
    return _assets.ToList();
}
repository.GetAll().Clear();
repository.GetAll()[0].Name = "Changed";
```

F1: Which statement changes the repository and why? F2: Compare `public int Id { get; set; }`, `public int Id { get; private set; }`, and `public int Id { get; init; }`. Which should a registered asset use? F3: Does `private readonly List<Asset> _assets = new();` prevent adding/removing/modifying assets?

### G. Exit assessment (10 points; target 8)

```csharp
// G1: Which statements compile and why?
private readonly List<int> numbers = new();
public void Test()
{
    numbers.Add(10);
    numbers.Clear();
    numbers = new List<int>();
}
```

```csharp
// G2: Two outputs and why?
List<Asset> a = new()
{
    new Asset { Id = 1, Name = "Laptop" }
};
List<Asset> b = a.ToList();
b[0].Name = "Truck";
b.Clear();
Console.WriteLine(a.Count);
Console.WriteLine(a[0].Name);
```

```csharp
// G3: Explain each line's result.
int? number = null;
Console.WriteLine(number.GetValueOrDefault());
Console.WriteLine(number ?? 50);
Console.WriteLine(number.Value);
```

G4: Why does .NET use generations instead of collecting the entire heap every time? How does an ordinary small object move between generations?

```csharp
// G5: Original affected? How to prevent it?
public List<string> Documents { get; set; } = new();
copy.Documents = original.Documents;
copy.Documents.Clear();
```

## 8. Answer key and assessment record

### A–C: semantics, memory and nullability

A1 100 (value copy); A2 5 (same object); A3 1 (reassigned reference); A4 Forklift (immutable string, reassignment). Learner gave all outputs with no explanations: 4/8. B1 field inline in heap object; B2 one object, outputs 100 and 100; B3 reachable if b remains live. Learner correctly explained shared references and heap field, though stack location was overstated and B2 object count implicit. Awarded 6/6. C1 False, 0, 100; learner incorrectly predicted exception for GetValueOrDefault. C2 compiles, may warn, throws InvalidOperationException; C3 0 (conditional access yields null, coalescing gives 0); C4 NullReferenceException despite !; C5 only optional description remains nullable (category also required in actual model). Learner selected correct types, but business rules still require validation. Awarded 9/10.

### D–E: boxing and GC

D1 10, not 100 (boxed copy); D2 InvalidCastException, fix `(decimal)(int)a`; D3 50, no boxing/unboxing since Asset is a class; D4 10,000 boxes for List<object>, zero for List<int> in this loop. Learner explained D1 correctly but wrote 100, fixed cast, identified shared object and chose generic list without count. Awarded 6.5/8. E1 no, list holds a live reference; E2 yes, eligible after Clear, timing not guaranteed; E3 ordinary small objects typically start Gen 0 and surviving objects promote, reducing full-heap collection frequency; E4 static list retains logs, use persistent/bounded logging; E5 use using/Dispose, not null. Learner had correct conclusions but incomplete reachability/generation reasoning, correctly proposed file logging and disposal. Awarded 7.5/10.

### F–G: collection safety and transfer

F1 Clear affects the copy only, modifying an element affects shared asset. F2 public setter versus private setter versus initialization-only; init protects ID after creation. F3 readonly prevents reassignment, not mutation. Learner initially thought clearing copied list modified repository and readonly prevented modifications; understood setter differences. Awarded 2/6. G1 Add and Clear compile; reassignment of readonly field outside initialization does not. G2 1, Truck; new list, shared elements. G3 0, 50, InvalidOperationException. G4 generations and promotion as in E3 (learner explicitly deferred). G5 yes, shared nested list; use `copy.Documents = original.Documents.ToList();` because strings are immutable. Learner corrected readonly/collection/default-value misconceptions; nested copying explanation correct but no explicit code; GC skipped. Awarded 7/10 (target 8/10), 7/8 attempted. Original scores are preserved as awarded; partial-credit rubrics were informal.

| Assessment | Awarded score |
|---|---|
| A | 4/8 |
| B | 6/6 |
| C | 9/10 |
| D | 6.5/8 |
| E | 7.5/10 |
| Theory subtotal | 33/42 |
| F | 2/6 |
| G | 7/10 |
| Combined knowledge | 42/58 (72.4%) |
| Practical static review | 9/9 (100%) |

Provisional overall level 3/5 as awarded after guided implementation, not independently certified. Recorded levels: value/reference 3, stack/heap 3, nullability 3, boxing 2, GC 2, defensive copying 3, repository encapsulation 3, immutability 2. Target remains level 4 for core skills. No actual independent authorship, elapsed time, automated tests or timed unseen transfer verified. Exit target missed; conditional closeout explicitly approved by learner.

## 9. Next steps and revision schedule

Revision dates from 11 December closeout: 12 December 2026 (+1 day), 18 December 2026 (+7), 10 January 2027 (+30). These are proposed dates, not scheduled reminders. Revisit GC generations/promotion, reachability and collection timing, boxed values and exact casts/counts, location-independent readonly semantics, nested mutable fields, and explanations in A. Run Day 1 environment/build/IL experiments and Day 2 acceptance tests; record actual evidence. Keep prior Day 1 revision dates (10 Dec, 16 Dec, 8 Jan) and unresolved publication noted in existing progress. Do not mark mastery until reassessed.

Next chat: **Day 03 — Methods, Control Flow, Validation and Debugging**. Lesson 01.03; prerequisite conditional, not fully demonstrated. Start with short closed-book retrieval of readonly, shallow copies, nullable defaults and GC generations; then independently refactor duplicate repository validation into a method/guard-clause flow. Cover parameters, return values, ref/out/in, conditions, loops, exception versus validation results and debugger call stack/watches. Implement controlled asset updates and test failure paths. Keep methods and debugging the main focus, no architecture expansion. User agreed conditional progression; no change to master curriculum. See `HANDOFF.md` for the concise next-session record.
