# LearnSD — Current progress

Updated 11 December 2026. Study dates recorded for Lesson 01.02: 8–11 December (initial examples 8–9; assessments 10–11). Actual study hours unknown.

## Resume immediately

- Daily chat title: Day 03 — Methods, Control Flow, Validation and Debugging.
- Lesson 01.03, not started. User explicitly approved conditional closeout of 01.02 despite a below-target exit assessment. Do not claim independent mastery or repeat all of Day 2.
- Read [Day 02 handoff](lesson-01.02/HANDOFF.md), LESSON-PROTOCOL.md and the master roadmap. Begin with short closed-book retrieval of readonly field vs read-only collection vs immutable object, shallow copy, nullable defaults and GC generations. Then independently refactor duplicate validation in AssetRepository.Add using a single result and guard clause; build/run, verify the failure paths, and record actual output. Teach methods, parameter passing (value/ref/out/in), control flow, validation vs exceptions and debugger watches/call stack. Implement controlled asset updates. Keep theory around 45 minutes and prioritize coding/testing. No architecture expansion.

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
