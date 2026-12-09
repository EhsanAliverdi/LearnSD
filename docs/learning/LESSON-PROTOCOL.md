# LearnSD — Daily lesson protocol

Use the authoritative Learn SD Master Roadmap and latest handoff at the start of each daily chat. Open one new project chat per study day, named `Day NN — Topic`. Resume the next incomplete lesson, not an assumed completed one.

## Required closeout

At every completed lesson invoke the LearnSD Tutorial PDF skill (v2.2 or later). Generate a professional full-course PDF, concise revision PDF and matching Markdown source. All documents must be self-contained: explain every important command, flags, working directory, purpose, expected outcome, verification and common mistakes; preserve original prompts, exercises, examples, assessments and corrections. Distinguish verified execution from examples and additional reference commands. Render and inspect every PDF page.

Publish the three artifacts in `docs/learning/lesson-XX.XX/`, plus `HANDOFF.md`, and update `docs/learning/PROGRESS.md`. Use binary-safe PDF transfer and verify repository bytes match local files. Preserve existing code and files. If publishing fails, provide local artifacts and disclose the blocker.

At the end of each daily chat, including incomplete lessons, record lesson ID, dates, time if known, concepts, independent evidence, test results, scores, proficiency, mistakes, deferred work, revision dates, next chat title, next lesson ID, prerequisites and exact first action. Never invent evidence. Keep theory to approximately 45 minutes per day and prioritise coding, testing and independent explanation. Full-course optional depth is reference material, not mandatory daily reading.

The learner creates or renames daily chats if the assistant cannot. This protocol supplements the master roadmap; it does not alter the curriculum or mark outstanding work completed.

## Short daily activation prompts

Inside the Learn SD project, treat `Day2`, `Day 2`, `Day N`, `Start new day`, `Next day`, `Continue lesson` and equivalent natural-language requests as shorthand for: Read the authoritative master roadmap, lesson protocol, latest progress and handoff; resume the requested or next appropriate study day at the exact incomplete step; follow the agreed teaching and documentation standards. Do not require the learner to repeat the full prompt. A calendar date alone does not establish lesson completion. If progress is missing, recover available evidence and disclose the gap. Current known resume point: Day 02, Lesson 01.02, value and reference types exercises (not yet assessed); Day 1 theory passed, practical verification deferred. This resume point is historical and must yield to newer progress records.

## Required opening of a daily lesson

When the learner uses a short activation prompt, read `docs/learning/PROGRESS.md` first and the latest handoff if available. Begin a real teaching session: display day, lesson ID, topic, learning objectives, concise timeboxed plan, then immediately teach or present the next pending exercise. Do not respond with only a status report or a request to paste a handoff when progress is available. Use previous assessment evidence; do not repeat completed diagnostics. If repository access fails, use the latest project context or recover prior conversation evidence before asking for missing information; distinguish verified and unverified tasks and start a useful lesson segment when possible.
