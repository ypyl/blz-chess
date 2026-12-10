# Threat model

An L2 change that adds a runtime request. The app is static, has no accounts, no server, and
stores only the level and solved puzzle ids. Run before the design was fixed; the design's three
answers to a failed fetch come from this.

## Assets

- The visitor's privacy: no position, move, result, or identifier leaves the tab, and the host
  learns nothing beyond what loading the page already told it.
- The integrity of what is put on the board: a puzzle file the app did not write must not become a
  board that plays a different game, or a rule the app accepts.
- The availability of the app: puzzles and the game keep working when the network does not.

## Entry points and trust boundaries

| Entry point | Boundary crossed | Data |
|---|---|---|
| A puzzle set file, fetched over HTTPS | browser to the app's own host (GitHub Pages, and its CDN) | public puzzle rows, no player data |
| The solved ids in `localStorage` | page script to the browser store | five-character public puzzle ids |
| The response status | host to page | success, 404, or anything else |

The request crosses one boundary, and it is the same one the app already crosses to load its own
code. No third party is added: the address asked is the address that served the page.

## Threats

| # | Threat | Path | Likelihood | Impact | Mitigation |
|---|---|---|---|---|---|
| 1 | A tampered or unexpected file is played as puzzles | the fetch reads whatever the host returns, and the host is not the app's own build in every deployment (a fork, a stale CDN, a captive portal) | Low | Low: a puzzle is a position and a line, checked by the rules before it is played | Rows go through the same parser as the embedded slice, which drops a row whose fen or moves the rules reject, and a line is replayed under the rules before the puzzle is shown. A row that cannot be played cannot reach the board. Nothing from the file is used as a path, a command, or a query. |
| 2 | The file is huge, or endless, and the page waits or dies | a host or a proxy answers with a very large body or a slow stream | Low | Medium: a frozen board | The body is read once into a string and parsed by the same parser, which drops what it cannot read. The scan is bounded by `MostSets`, and `HttpClient` has a timeout. A failure is one of the three sentences, never a stuck page. |
| 3 | The request tells someone who the visitor is, or what they solved | the request path could carry an id, a count, or a query string | Medium if written carelessly | High against the product's promise | The path is built from the level and the set number only, both from the app's own table. No query string, no header, no cookie, no body. Held by a test that the built path is the expected file name and holds no `?`. |
| 4 | A wrong answer is read as "the level is finished", and the player is told there is nothing left when there is | a 500, a 403, or an off-path response is treated as 404 | Medium | Low: a wrong sentence, and the player presses again | Only 404 and 410 mean "no such set". Everything else, including no answer, is "another set needs a connection". |
| 5 | The scan is used to make the app ask repeatedly | a finished level is opened and the scan walks many sets, each time | Low | Low: a few requests to the app's own host | The scan starts at the set in hand, and it only runs when the player asks from a finished level. `MostSets` bounds it. Nothing retries on its own. |
| 6 | A service worker serves an old set forever | the app's cache serves a stale pack after a deploy | Low | Low: puzzles are not versioned state, and old puzzles still hold | Packs are not precached: `.csv` is not in the worker's list, so every fetch of a set reaches the network unless the browser's own HTTP cache answers. Nothing in the app assumes a pack is stable. |

## Accepted risks

| Risk | Why accepted | Who accepted | Revisit when |
|---|---|---|---|
| The host sees that a page asked for a level's set, and when | That is the same fact as loading the page, and it is the app's own host by design | The ADR gate for this change | A third-party host is ever asked for a puzzle |
| A brought-in set is online-only, so a player without a connection cannot reach puzzles they have already seen | Keeping them needs a second cache and a policy for content that moves every release | The ADR gate for this change | A player complains about needing the network twice for the same set, or a release ships sets more often than once a month |
| A tampered pack could show a puzzle that is legal but not the one the host meant | The rules make it playable, and a puzzle is not a claim about the world | The ADR gate for this change | The app ever serves anything from a set other than the board |

## What this fed

- Threat 4 is why the loader has three answers rather than two: the spec sentence "another set
  needs a connection" exists for it.
- Threat 3 is the test that the path carries nothing but a file name, and it is the scenario "the
  only address the app asks is its own".
- Threat 6 is why this change does not touch the service worker.
- Threat 1 is the existing parse-and-replay rule, reused rather than replaced.
