# LearnSD — Current progress

Updated 31 December 2026 (Sydney). Lesson 01.04 studied 18 and 30 December 2026; final Q2 execution and push confirmed 31 December. Actual study hours unknown.

## Resume immediately

- Daily chat title: Day 05 — Git, Independent Coding, Edge Cases & Review.
- Lesson 01.05 started 31 December 2026. Day 4 scheduled study closed; final assessment passed 8.5/10. Final Q2 additional caller-input isolation test executed: learner reported 13 passed, 0 failed, 0 skipped (0.9 s, .NET 10.0); build succeeded with four nullable warnings (CS8600/CS8604). Git status after push reported clean and up to date; commit `9c04abf914fb4355bb3bf99526770b5202f1bc2c` verified on GitHub. Tests not run independently by assistant.
- Read [Day 04 handoff](lesson-01.04/HANDOFF.md), LESSON-PROTOCOL.md and master roadmap. Final Q2 and the stage/inspect/commit/push prerequisite are now complete by learner evidence. Begin Week 1 Day 5 Git mental model and checkpoint, followed by independent coding, nullable warnings, edge cases, maintenance terminology/customer workflows. Revisit Day 2/3 revisions. No architecture expansion.

## Lesson 01.04 — scheduled study closed, 30 December 2026

- Topics: constructors, initializer order, encapsulation and invariant protection, validation before mutation, copy constructors/chaining and null evaluation, shallow/deep copy, collection choices and key-ID consistency, Dictionary TryAdd/TryGetValue/Values, xUnit Arrange–Act–Assert and regression tests.
- Assessments: constructors 8.5/10; encapsulation 8/10; mini-challenge 9/10 after correction; copy constructor 8.5/10 (bonus 10/10); collections 8.5/10; dictionary refactor 9/10 then 10/10 for requested corrections; unit tests 8/10 then 10/10 after corrections; final 8.5/10 (3/3 tracing, 4/4 submitted test, 1.5/3 safe rekey design), pass. Provisional proficiency 3/5 in core topics after guidance; 2/5 atomic multi-step rekey design. This is not independent mastery.
- Application/test source reviewed through commit ef1f68193589f5acd72c0cdedf13740770952898. Getter-only ID/private setters, parameterised construction and copy chaining, prevalidated UpdateAsset, dictionary-backed repository and defensive copies. Day 3 update readback supplied early on Day 4. Latest reported suite: 12 passed, 0 failed, 0 skipped, 56 ms, net10.0; assistant did not run .NET tests. Additional final Q2 caller-input isolation test is correct by inspection and included in the newer 13/13 learner-reported suite (31 December); its source is verified at commit 9c04abf.
- Remaining: four nullable compiler warnings in tests; GetAll element/snapshot isolation, cancellation/latest UI readback, explicit zero/missing ViewModel value and invalid enum, null/whitespace names and optional description, validation/nullable contract improvements. Earlier Day 1 environment/IL and meter-reading, Day 2 GC/boxing and deferred assessments remain open; do not infer older runtime evidence.
- Revision dates: 31 December 2026, 6 January 2027, 29 January 2027; dates only, no reminders created.
- Artifacts: [full course PDF](lesson-01.04/Lesson-01.04-Full-Course.pdf), [revision notes PDF](lesson-01.04/Lesson-01.04-Revision-Notes.pdf), [lesson Markdown](lesson-01.04/Lesson-01.04.md), [handoff](lesson-01.04/HANDOFF.md).

## Lesson 01.03 — scheduled study closed, 17 December 2026

- Topics: readonly/immutability, shallow copy, nullable defaults and GC retrieval; methods, guard clauses, parameters by value/ref/out/in, object mutation vs reassignment, loops and control flow, validation vs exceptions, debugger and layered validation.
- Assessments: Day 2 retrieval 6.5/10; refactor 9/10; parameter checkpoint 5/10; reassessment 8/10; alias challenge three outputs correct (explanation supplied by tutor); control flow 10/10; final 8.5/10. Provisional levels: methods/control flow 3/5, parameter/reference 3/5 after correction, validation/repository 3/5 by inspection, debugging 2/5, readonly/GC 2/5. Not independent mastery.
- Application: corrected Update, Add, TryFindById and menu integration (including description) at application commit 153f92c72dc78ddfb64f83fb08f23b8dc345e67b. Regression at 19aee50 and 4c496ee (defensive copy and missing null guard); be5f13c repaired logic but typo; final fix source inspected. User reported 7/7 earlier tests; not independently logged and not final-revision proof. Fresh build and runtime output not supplied. No timed/independent authorship verification.
- Outstanding: final build and read-back, direct repository null/invalid/missing cases, cancellation, input/returned-object defensive copying, zero/missing values and undefined enum category. Domain enum validation, nullable Update signature, optional NotNullWhen(true), duplicated copy mapping and using/default!, Day 1/2 deferred tasks persist. No roadmap deviation.
- Revision dates: 18 Dec, 24 Dec 2026, 16 Jan 2027 (dates only; no reminders).
- Artifacts: [full course](lesson-01.03/Lesson-01.03-Full-Course.pdf), [revision notes](lesson-01.03/Lesson-01.03-Revision-Notes.pdf), [Markdown](lesson-01.03/Lesson-01.03.md), [handoff](lesson-01.03/HANDOFF.md).

## Lesson 01.02 — conditionally closed, 11 December 2026

- Topics: value/reference semantics, stack/managed heap and JIT caveats, nullable values/references and operators, boxing/unboxing and generics, garbage collection, disposal, readonly/init, defensive copying and repository encapsulation.
- Reviewed application revisions 2b8e896, 58f3a61, and c6843662154b2a2c1135953e515f1ff4e6530590. Final code supports 9/9 normal-workflow acceptance criteria by source inspection: draft validation before model mapping, required non-nullable fields, missing vs zero value, duplicate checks, defensive copies on Add/GetAll/FindById, read-only snapshot and init-only ID. No build/test logs or completed runtime checklist supplied; prior claim of self-reported completed testing was unsupported by visible evidence. Independent authorship not verified.
- Awarded assessments: A 4/8, B 6/6, C 9/10, D 6.5/8, E 7.5/10; theory 33/42; collection review 2/6; exit 7/10 (target 8/10, GC skipped); combined 42/58 (72.4%). Provisional overall level 3/5 after guidance, not demonstrated independent mastery. Boxing, GC and immutability level 2; value/reference, memory, nullability, defensive copying and repository encapsulation level 3 as awarded. Timed unseen transfer not verified.
- Remaining verification: build/run, nine runtime criteria, missing category and caller/reference/snapshot checks; assess GC generations/promotion, reachability/timing, exact casts and boxed values/counts, nested mutable copying and complete explanations. Draft uses 0 sentinel for missing ID; direct model construction defaults Value to zero. Enum validity not checked. Duplicate validation and copying logic, unnecessary default! and duplicate using remain low-priority cleanup. Day 1 meter reading requirement still deferred.
- Revisions due 12 Dec 2026, 18 Dec 2026, 10 Jan 2027 (dates only; no reminders created).
- Artifacts: [full course](lesson-01.02/Lesson-01.02-Full-Course.pdf), [revision notes](lesson-01.02/Lesson-01.02-Revision-Notes.pdf), [Markdown](lesson-01.02/Lesson-01.02.md), [handoff](lesson-01.02/HANDOFF.md). These are the exact locally generated files, with matching Git blob hashes verified before commit.
- No change to master curriculum; conditional progression authorized by learner, not a waiver of outstanding assessment or practical verification.

## Lesson 01.01 — scheduled study closed
- Repository and console AssetFlow.Lab01 submitted; static review completed. Add/list/find, duplicate check, in-memory persistence and menu loop implemented by inspection; runtime tests not verified. Used Spectre.Console despite original no-package constraint. Meter reading requirement not met (financial Value used; zero rejected).
- Theory: SDK/runtime, MSBuild/Roslyn, IL, CLR/JIT, DLL metadata, build files, portability, deployment models.
- Recorded informal scores: diagnostic 6/10; A 4/5; B 10/12; final 3/3 as awarded (JIT explanation incomplete but corrected). Theory understood, not demonstrated mastery. Actual independent authorship not fully verified.
- Deferred: environment output, build/run experiments, IL inspection, tests and unseen transfer assessment. Do not treat them as passed; revisit in relevant labs rather than block scheduled Day 2.
- Older revision MD/PDF exist at docs/learning/Lesson-01.01-Day-1-Revision.*. New full course/revision v2.1 supplied in chat but not published under new structure; byte match not verified. 
- Revision dates originally proposed: 10 Dec, 16 Dec, 8 Jan; no schedule created.

## Continuity

Read LESSON-PROTOCOL.md for mandatory closeout, PDFs, GitHub and handoff. Preserve all deferred items until actual evidence is recorded. Day 1 revision dates remain as previously recorded.
