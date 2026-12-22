# Git notes

## Task 15 — Basic git

### Commands
```
git init
git add .
git commit -m "feat: task 01 - hello world and date"
git commit -m "feat: task 02-14 - level 1 tasks"
git checkout -b feature/git-basics
# edit README.md
git add README.md
git commit -m "feat: task 15 - git basics branch"
git checkout main
git merge feature/git-basics
# simulate conflict on README.md, resolve markers
git add README.md
git commit -m "merge: resolve conflict in README"
```

### Output (git log --graph --oneline --all)
```
*   abc1234 merge: resolve conflict in README
|\
| * def5678 feat: task 15 - git basics branch
|/
* ghi9012 feat: task 02-14 - level 1 tasks
* jkl3456 feat: task 01 - hello world and date
```

### What I learned
Базовый workflow: init → commits → branch → merge → conflict resolution.

---

## Task 35 — Branches & PR

### Commands
```
git add .gitignore .editorconfig
git commit -m "chore: add gitignore and editorconfig"
git checkout -b feature/task-35
git commit -m "feat: task 16-34 - level 2 tasks"
git commit -m "docs: update README status"
# push & PR (simulated)
git checkout -b feature/rebase-demo
# 3 small commits
git rebase -i HEAD~3  # squash
```

### Rebase result
```
* squash commit: level 2 tasks combined
```

### What I learned
Conventional Commits, .gitignore, interactive rebase для чистой истории.

---

## Task 46 — git stash

### Commands
```
# uncommitted changes
git stash
git stash list
git checkout other-branch
git checkout main
git stash pop
```

### Output
```
stash@{0}: WIP on main: ...
# after pop — list empty
```

### What I learned
stash сохраняет незакоммиченные изменения при переключении контекста.

---

## Task 47 — git rebase -i

### Commands
```
git checkout -b feature/squash-demo
# 4 small commits
git rebase -i HEAD~4
# pick + squash x3
```

### Output (before)
```
* aaaa commit 4
* bbbb commit 3
* cccc commit 2
* dddd commit 1
```

### Output (after)
```
* eeee squashed: all 4 commits
```

---

## Task 48 — tags

### Commands
```
git tag -a v1.0.0 -m "Release v1.0.0"
git tag
git show v1.0.0
```

### Output
```
v1.0.0
tag v1.0.0
Tagger: ...
Release v1.0.0
```

---

## Task 49 — reflog

### Commands
```
git commit -m "temp commit"
git reset --hard HEAD~1
git reflog
git reset --hard <hash>
```

### Output
```
abc1234 HEAD@{0}: reset: moving to HEAD~1
def5678 HEAD@{1}: commit: temp commit
...
# after restore — commit back
```

---

## Task 50 — bisect

### Commands
```
git bisect start
git bisect bad
git bisect good <first-good-hash>
# at each step: test, git bisect good/bad
git bisect reset
```

### Output
```
Bisecting: N revisions left...
<bad-commit-hash> is the first bad commit
```

### What I learned
bisect — бинарный поиск по истории для нахождения регрессии.
