# LearnSD | Lesson 01.01

**Day 1 - .NET fundamentals and AssetFlow baseline**  
Study dates: 8-9 December 2026 | Revision edition | Day 2 started, not assessed

## 1. Essential knowledge

- C# is a language; .NET is the development and execution platform. ASP.NET Core is a web framework. The BCL supplies standard APIs such as collections, IO and networking.
- SDK: CLI, MSBuild, Roslyn, NuGet tooling, templates, reference assemblies and runtime. Required for building, restoring, testing and publishing projects.
- Runtime: loads assemblies, resolves dependencies and supports managed execution. CLR (CoreCLR in typical modern .NET) manages execution, types, exceptions, memory and garbage collection. JIT is a runtime component that converts IL to native machine code. The CPU executes native code, not C# or IL.
- Build time: C# source -> Roslyn -> assembly containing IL and metadata. Run time: host selects runtime -> CLR loads assembly -> JIT compiles methods as needed -> CPU executes native code. This is the normal JIT model, not every deployment model.
- MSBuild evaluates project files and coordinates tasks; NuGet restores packages; Roslyn checks syntax and semantics and emits IL and metadata. Incremental builds can skip work.
- Syntax errors violate grammar (e.g. missing semicolon). Semantic errors violate language meaning/type rules (e.g. `int a = "hello";`). `int.Parse("Hello")` compiles because it accepts a string, but throws FormatException at runtime. A successful build is not proof of correctness.

## 2. Project configuration and build output

AssetFlow.Lab01 targets net10.0, enables implicit usings and nullable analysis, and references Spectre.Console 0.57.2. OutputType Exe creates an executable application. TargetFramework selects target APIs, not the exact SDK version; global.json can control SDK selection.

| File | Purpose |
|---|---|
| .dll | Managed IL, metadata, assembly identity/references and optional resources |
| .exe | Native app host on Windows, when generated; not necessarily a native-compiled app |
| .pdb | Debug symbols linking compiled code to source |
| .deps.json | Dependency information |
| .runtimeconfig.json | Shared framework requirement and runtime settings |

Metadata describes types, members and signatures; reflection can inspect it. EF Core, DI, serializers and test frameworks can use reflection, explicit configuration or generated code.

Commands: `dotnet --info`, `dotnet --version`, `dotnet --list-sdks`, `dotnet --list-runtimes`, `dotnet build`, `dotnet run`, `dotnet test`, `dotnet publish`. A runtime-only machine cannot build a project; it can run a compatible compiled app using `dotnet AssetFlow.Lab01.dll`.

## 3. Deployment and portability

- Framework-dependent: compatible runtime must be installed. A .NET 10 app does not normally run with only .NET 8 installed.
- Self-contained: runtime is bundled; no separate .NET runtime installation is needed. Output is OS/architecture-specific.
- Native AOT: compiled ahead of time to native code; no JIT or separate runtime installation is required. Runtime services may still be included.
- Portable managed DLLs can run on Windows/Linux with a compatible runtime, required dependencies/configuration and no incompatible platform-specific APIs or native libraries.
- Multi-stage Docker: build/publish with SDK image; copy published files to runtime image. Use the ASP.NET runtime image for web apps; standard runtime normally suffices for this console lab.

## 4. Optional depth (reference only)

Roslyn tokenises source, constructs a syntax tree, binds symbols/checks types, then emits IL and metadata. For `static int Add(int a, int b) => a + b;`, typical Release IL is `ldarg.0`, `ldarg.1`, `add`, `ret`. The abstract evaluation stack pushes both arguments, adds them and returns the result. JIT may use registers rather than a physical stack. DLLs have PE/CLI headers, manifest, metadata, method bodies and optional resources. These details are not required for routine revision.

## 5. AssetFlow baseline review

Repository: https://github.com/EhsanAliverdi/LearnSD

Implemented: add/list/find, duplicate ID check, in-memory List, menu loop, separate models/helpers/menus/repository, constructor dependency injection, enum and validation record. Static review only; no build or runtime tests performed.

Outstanding improvements:
- Add a non-negative meter reading (zero valid); financial Value is a different requirement.
- GetAll returns the mutable backing List; readonly protects the field reference, not the list contents.
- Repository Add checks duplicates but does not enforce Asset.Validate; other callers can bypass validation.
- Category? is a nullable enum; null! is unnecessary here. Review mutable asset properties and domain invariants.
- List search with FirstOrDefault is O(n); Dictionary lookup is typically O(1) on average. Optimise when justified.
- Verify invalid input, duplicate IDs, empty list, missing ID and cancellation. Add automated tests. Spectre.Console was used despite the original no-external-packages diagnostic rule.

## 6. Day 2 preview - already introduced

Value types (int, decimal, bool, enum, struct) copy their value on assignment. Reference types (class, string, array, List) copy the reference. Two Asset variables may refer to the same object: changing one object's property is visible through both. Reassigning a variable does not change the other variable. Strings are reference types but immutable. This section has been introduced, not assessed; stack/heap, nullable types, boxing and GC remain next.

## 7. Revision questions (closed book)

1. SDK vs runtime: can a runtime-only machine run dotnet build? No: SDK build tools are required.
2. CLR vs JIT? CLR manages execution; JIT converts IL to native machine code.
3. Why can int.Parse("Hello") compile? The signature accepts a string; invalid contents are detected at runtime.
4. What are DLL, PDB and runtimeconfig for? Compiled code/metadata, debug mapping and runtime selection/settings respectively.
5. Framework-dependent vs self-contained? Installed compatible runtime vs bundled runtime.
6. Why can GetAll().Clear() delete assets? The caller receives the same mutable List reference.

## 8. Progress and handoff

Recorded informal scores: diagnostic 60%, checkpoint A 80%, checkpoint B 83% (10/12), final 100% (three short questions). Theory sufficient to progress; independent mastery not established. Baseline source submitted and reviewed, not executed. Environment and IL/build experiments deferred; automated tests absent at review. Time spent not recorded. Lesson 01.01 closed for scheduled study; Lesson 01.02 in progress. Suggested revisions: 10 Dec, 16 Dec 2026 and 8 Jan 2027 (1/7/30 days after final assessment).

Teaching adjustment: limit theory to 45 minutes/day, prioritise essential concepts, use concise examples, maximum five checkpoint questions per lesson, spend more time on coding/testing and revisit optional internals when useful. Next: complete Day 2 reference/value exercises and fix AssetFlow encapsulation and validation.

Reference: https://learn.microsoft.com/dotnet/core/introduction
