# Development log

Bugs and problems met during development: what I saw, what I tested (including wrong guesses), what the real cause was and how I fixed it. Used to write the post-mortem.

---

## 2026-12-17 — Grass areas: "BoxCollider does not support negative scale or size"

- **Symptom:** warning in the Console as soon as the game starts.
- **Hypotheses tested:**
  - ❌ First thought it was linked to the player walking through benches (it was not, see next entry).
- **Real cause:** every `Grass` cube had a negative Scale value. While resizing them with the Rect tool (T), I dragged an edge past the opposite edge, which flips the scale to negative. A Box Collider is ignored when the scale is negative. The `Pitch` was resized differently, so it was fine.
- **Fix:** removed the minus sign on each Grass Scale. A cube is symmetric around its center, so the shape and position did not change.
- **Lesson:** with the Rect tool, never drag an edge past the opposite edge. A "-" in a Scale that I did not flip on purpose means this happened.
- **Status:** ✅ fixed

---

## 2026-12-17 — Player walks through benches and the fountain

- **Symptom:** the player collides with tree trunks, the school building and the goals, but walks straight through benches and the fountain.
- **Hypotheses tested:**
  - ❌ The negative scale warning above. Wrong: the grass is flat and does not block anything anyway.
- **Real cause:** the bench and fountain models from the Low Poly Park Pack (FastMesh) come without any collider. Trees and my own cubes already had one.
- **Fix:** added a Box Collider to the bench prefab (so all benches get it) and a collider around the fountain basin.
- **Status:** ✅ fixed

---

## 2026-12-17 — Player climbs onto benches and keeps floating in the air

- **Symptom:** when running into a bench, the player's Y position increases: he goes up onto the bench, then keeps floating at that height after leaving it, and can pass over obstacles.
- **Hypotheses:**
  - The Character Controller's **Step Offset** (0.3 by default) lets it climb small obstacles automatically, like a staircase step, and it also slides up along the edge of the collider.
  - My movement script sets the vertical movement to 0 and applies **no gravity**. So once the player has been pushed up, nothing brings him back down.
- **Fix (in progress):** add gravity to `PlayerMovement` (vertical velocity that increases downward each frame, reset when grounded) and lower the Step Offset.
- **Status:** 🔧 in progress
