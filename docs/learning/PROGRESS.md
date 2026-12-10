# LearnSD — Current progress

Last reconciled from the Day 1–2 lesson conversation. Study dates: 8–9 December 2026. Actual hours not recorded.

## Resume immediately
- Daily chat title: Day 02 — C# Types, Memory and Nullability
- Lesson 01.02, in progress. Value/reference type examples taught; four prediction exercises issued, no answers yet.
- On "new day", "Day 2" or equivalent, start with a brief lesson title, objectives and today's practical plan, recap only the relevant prerequisite, then present the four exercises below and teach interactively. No need to ask the learner to repeat Day 1 evidence or do another Day 1 diagnostic.
- After answers: stack/heap (avoid simplistic value=stack rule), nullable types, boxing and GC; apply to AssetFlow reference aliasing, validation and repository encapsulation. Keep theory around 45 minutes total, prioritise independent coding. Do not advance calendar day automatically.

## Lesson 01.01 — scheduled study closed
- Repository and console AssetFlow.Lab01 submitted; static review completed. Add/list/find, duplicate check, in-memory persistence and menu loop implemented by inspection; runtime tests not verified. Used Spectre.Console despite original no-package constraint. Meter reading requirement not met (financial Value used; zero rejected).
- Theory: SDK/runtime, MSBuild/Roslyn, IL, CLR/JIT, DLL metadata, build files, portability, deployment models.
- Recorded informal scores: diagnostic 6/10; A 4/5; B 10/12; final 3/3 as awarded (JIT explanation incomplete but corrected). Theory understood, not demonstrated mastery. Actual independent authorship not fully verified.
- Deferred: environment output, build/run experiments, IL inspection, tests and unseen transfer assessment. Do not treat them as passed; revisit in relevant labs rather than block scheduled Day 2.
- Older revision MD/PDF exist at docs/learning/Lesson-01.01-Day-1-Revision.*. New full course/revision v2.1 supplied in chat but not published under new structure; byte match not verified. 
- Revision dates originally proposed: 10 Dec, 16 Dec, 8 Jan; no schedule created.

## Day 2 pending exercises
Predict output and explain, without running:
1. `int a = 100; int b = a; b = 200; Console.WriteLine(a);`
2. `Asset a = new Asset { Id = 1 }; Asset b = a; b.Id = 5; Console.WriteLine(a.Id);`
3. `Asset a = new Asset { Id = 1 }; Asset b = a; b = new Asset { Id = 5 }; Console.WriteLine(a.Id);`
4. `string a = "Forklift"; string b = a; b = "Truck"; Console.WriteLine(a);`

Read LESSON-PROTOCOL.md for mandatory closeout, PDFs, GitHub and handoff. This record supersedes initial not-started roadmap status. No curriculum changes.
