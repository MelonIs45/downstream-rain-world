---
name: handoff
description: Bring OUTLINE.md and HANDOFF.md up to date, commit them, and write a short prompt for the next session.
disable-model-invocation: true
---

# Hand off to the next session

The next session remembers nothing from this one. These two files and `CLAUDE.md` are all it gets, so anything that matters has to be in them.

## 1. Find out what's true

Don't write from memory, especially if this conversation has been summarized. Check:

- `git status`, `git log` since the commit that last changed `HANDOFF.md`, and whether `main` is ahead of GitHub
- whether the installed mod matches `mod/`, compared file by file
- the test results from this session. If code changed after the last run, run `tools/tests/run_all.ps1` again. Don't start the game just for this
- both files as they are now, all the way through

## 2. Update OUTLINE.md

- Tick a box only for something that's built. Say how it was tested: played by the user, tried in the real game by a script, covered by the outside tests, or not tested.
- "A script tried it" and "the user played it" are different claims. Never turn the first into the second.
- Untick or correct anything that turned out not to be true.
- Add work that was done but isn't listed, and playtest steps for anything new that needs a person to try it.
- Leave the plan itself alone unless the user changed it.

## 3. Rewrite HANDOFF.md

Rewrite it as a description of how things are now. Don't add another layer on top of the old one. Put today's date at the top, then these sections in this order:

1. **What we were doing:** the last piece of work, why the user wanted it, and exactly where it stopped. Say what is built, installed, committed and pushed, because those can all differ.
2. **What's unfinished:** the next steps in order, with file names and enough detail to start on. Include questions the user hasn't answered, and files left uncommitted on purpose, with the reason.
3. **Known bugs:** what happens, where, how to make it happen, and the cause if it's known. Mark guesses as guesses.
4. **Decisions and why:** what was chosen, the reason, and whether the user or Claude chose it. Quote the user where the wording matters.
5. **What didn't work:** what was tried, how it failed, and what to do instead.

After those, keep the reference parts that are still true, such as setting up the other PC, everyday commands, how it fits together, and things that cost time to find out. Fix any that are out of date.

Move old decisions, failed attempts and bugs that still matter into the new sections. Drop finished history that `git log` or `OUTLINE.md` already covers. Before dropping anything else, make sure the next session wouldn't need it.

Write for someone who has never seen this conversation: full file names, real dates instead of "yesterday", and no nicknames made up along the way. No passwords, keys, email addresses or session links.

## 4. Check it

- Every file, command, room and commit named in `HANDOFF.md` exists.
- The two files agree with each other and with step 1.
- Neither file contains a link to a Claude session: search both for `claude.ai` and `session_`.

## 5. Commit

Commit only those two files, so that nothing else gets in, even if it's already staged:

```bash
git commit -m "<what changed in the notes>" -- HANDOFF.md OUTLINE.md
```

End the message with the usual `Co-Authored-By` line, but no session link. If neither file changed, don't make a commit. Don't push unless the user asked. Leave other uncommitted work as it is, and tell the user about it.

## 6. Give the user the prompt

End with one code block to paste into the next session, of about 60 to 120 words:

- Read `HANDOFF.md`, then `OUTLINE.md`.
- The one task to start on, and what finished looks like.
- Anything that would go wrong if it were missed, such as work that isn't committed or a question to ask the user first.

Don't repeat what the files already say. Outside the block, say in a line or two what was committed, whether it's pushed, and what was left out.
