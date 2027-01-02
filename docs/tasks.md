# Draughts Game Function — Tasks

> **What this document is for:** It answers *what do we do next?* It splits the approved design into small, verifiable steps and tracks progress against them.

Last updated: 2027-01-02

<!--
How to use this file
* This file holds the order of work and its progress. It does not repeat the requirements or the design.
* In "Refs", "spec 6.2" means spec.md section 6.2, and "plan 3.1" means plan.md section 3.1.
  "Test N" refers to the numbered tests in plan section 7.2.
* The web app's repository has its own task list. "Web T27" means T27 there.
* Task numbers continue from the finished work in `docs/archive/`, so a number is never used twice.
* One task is one working session and one pull request. A task that grows beyond that is split into smaller tasks here.
* Tick a task only when every "Done when" item is true, "Verify" has passed and, for a task that changes behaviour, the review has no open blockers.
* Record deviations from the spec or plan in "Notes", and update that document to match.
* If a session ends before the task is done, write a checkpoint in "Notes": what is done, decisions and why, what failed, and the next step.
* When a task is ticked, cut its "Notes" to at most 5 short lines. Put the evidence, the review rounds and the final report in the pull request description.
* The first unticked task whose dependencies are done is the next task.
* Tasks marked (manual) use the live app or need the owner's own judgement. The owner does them, or approves each step. Claude can prepare and check them.
-->

Unless a task says otherwise, run commands from the repository root. Task branches start from `master`, and their pull requests merge into `master`. The standard test command is:

```
dotnet test DraughtsGameFunction.sln
```

**Every merge to `master` deploys to the live API.** The live web app sends no rule options until the web app's own tasks are done, so each merge here must leave its results as they are (spec 6.1.6 item 2).

## Phase 1 — Rule options

Goal: the live API accepts both rule options, every level is strong enough under each combination, and the web app can start to send them.

- [ ] **T24 — Add the rule options to the move generator and the search**
  - Refs: spec 2.7, spec 6.1.6 items 3–6, spec 6.2 examples 22, 23 and 25–30, plan 1.2, plan 3.1, plan 3.3, plan 3.5, plan 3.7, tests 35, 40, 41
  - Depends on: —
  - Done when:
    - `RuleOptions` exists, and is a required parameter of `MoveGenerator.Generate`, `MoveGenerator.HasMove`, `FindMove.FindAvailableMoves`, `PlayerTipsService.GetPotentialMoves`, `GameTreeSearch` and `ComputerPlayer.GetNextMove`, with no default value.
    - Both endpoints and the self-play tool pass both options as off, so no result changes.
    - Tests 35, 40 and 41 pass.
    - The existing tests pass both options as off, and no expected result in them has changed.
  - Verify: the standard test command; then `git diff master -- DraughtsGameFunctionTests`, which shows no changed expected result
  - Notes:
    - Differences from the spec and plan: none.
    - For T25: each endpoint has one `new RuleOptions(...)` line with both options off. Replace it with the values from the request.
    - For T26: the self-play tool reads `SelfPlayGame.Rules`, which has both options off. Both `SelfPlayGame` and `LevelPlayer` use it, so they cannot play by different rules.
    - Outside the `Done when` list: a comment in `PositionalEvaluator` now says that men cannot capture kings "under the house rules". Its values did not change.

- [ ] **T25 — Accept the rule options on both endpoints**
  - Refs: spec 5.4, spec 6.1.1 item 9, spec 6.1.2 rule 8, spec 6.1.6 items 1, 2, 6–8, spec 6.2 examples 24 and 31–33, spec 6.5 items 10 and 11, plan 3.3, plan 3.5, plan 4, tests 36–39
  - Depends on: T24
  - Done when:
    - GetNextMove and GetPotentialMoves read `MenCanTakeKings` and `MustFinishChain`, and the computer's move and the tips follow them.
    - A wrong value gives the 400 response in plan section 4, and the message names the field.
    - Tests 36 to 39 pass.
    - `README.md` lists the two optional fields beside the endpoints, and no longer says that the house rules are fixed. It says that they are the default, and that two of them can be changed for a game.
  - Verify: the standard test command; then, after the merge, the deployment's own check passes
  - Notes:

- [ ] **T26 — Meet the strength targets for every combination**
  - Refs: spec 3 goals 6 and 7, spec 6.4 item 3, plan 3.5, plan 7.4, plan 9 risk 13, test 42
  - Depends on: T25
  - Done when:
    - The self-play tool has the `--rules` option, and the README's self-play command describes it. Test 42 passes.
    - For each of `house`, `kings`, `finish` and `both`, over 200 games for each pairing, Hard scores at least 80% against Normal, and Normal at least 90% against Easy.
    - If a value changed to meet a target, the new value is in the code and in plan section 3.5, and it is used only when "men can take kings" is on. The existing evaluator and search tests, which have both options off, pass with no change.
  - Verify: the standard test command; then the command in plan section 7.4 once for each combination, two at a time in the background. All eight scores go in the pull request.
  - Notes:

- [ ] **T27 — Check the live API, and finish (manual)**
  - Refs: spec 5.1, spec 5.2, spec 5.4, spec 6.4 item 1, spec 9, plan 7.3 steps 1 and 3, plan 8.6
  - Depends on: T26
  - Done when:
    - The requests in spec sections 5.1, 5.2 and 5.4 give the expected responses on the live API, and section 5.4 holds the captured responses.
    - The speed limits in spec section 6.4, item 1 are met for each of the four combinations.
    - The owner has played one game at each level on the live site, which still sends no options.
    - Each item for the rule options in spec section 9 has its evidence in the pull request.
    - The one-off release steps are removed from plan section 8.6, and the rollback text stays.
    - `README.md` has no untrue sentence, and the repository's About box on GitHub is still right.
    - The owner has been told that Web T27 can start.
  - Verify: the results above, in the pull request
  - Notes: When this task is ticked, suggest running `/retrospective` once the web app's tasks are done too.

---

## Blocked

None.
