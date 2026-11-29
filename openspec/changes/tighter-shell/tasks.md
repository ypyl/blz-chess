# Tasks

- [x] 1.1 Drop the shell's gap to 0.7rem and its padding to 0.8rem 0 1.2rem.
- [x] 1.2 Measure the shell against the window at 894x809, 894x776, 1280x800, and
      1440x900 on the local build, and record `scrollHeight` and `innerHeight`.

      | window | shell | board | scrollHeight | innerHeight | scrolls |
      |---|---|---|---|---|---|
      | 894x809 | 774.3 | 544 | 809 | 809 | no |
      | 894x776 | 774.3 | 544 | 776 | 776 | no |
      | 1280x800 | 774.3 | 544 | 800 | 800 | no |
      | 1440x900 | 774.3 | 544 | 900 | 900 | no |
      | 894x844 | 774.3 | 544 | 844 | 844 | no |
      | 1920x950 | 774.3 | 544 | 950 | 950 | no |

      Before the change the same measurement at 894x809 gave `scrollHeight` 822 against
      `innerHeight` 809, which is the scrollbar in the report. The viewport of 894x809 is
      read off the screenshot: a 544-pixel board and an 809-pixel window.
- [x] 1.3 Confirm the board is still 544 and the reserved rows are unchanged: tray 28,
      status 25.6, legend 20.8, identical before and after, so a capture or a verdict still
      cannot change the shell's height.
- [x] 1.4 `bash scripts/verify.sh`: all checks passed. 24 gate tests, 119 Core tests,
      lint clean, build clean.
- [ ] 1.5 Commit, archive, merge, push, and watch `ci`, `deploy`, and `smoke`.
- [ ] 1.6 Measure the live site after the deploy: 894x809 gives `scrollHeight` 809.
