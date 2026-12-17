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
- **Real cause:** both hypotheses were right and combined: the Step Offset pushed the player up onto the bench, and with no gravity in the script he never came back down.
- **Fix:** added gravity to `PlayerMovement` (a vertical velocity that grows downward each frame with `gravity * Time.deltaTime`, reset to a small negative value when `isGrounded`) and lowered the Character Controller's Step Offset from 0.3 to 0.1.
- **Lesson:** a Character Controller does not apply gravity by itself (unlike a Rigidbody). Any vertical movement has to be handled in the script.
- **Status:** ✅ fixed

---

## 2026-12-17 — Player moves twice per frame (double speed)

- **Symptom:** found while reviewing `PlayerMovement.cs`: the player probably moves faster than the `speed` value set in the Inspector.
- **Real cause:** when adding gravity, the new `controller.Move(move * Time.deltaTime)` was added at the end of `Update()`, but the old `controller.Move(direction * speed * Time.deltaTime)` line was kept. The horizontal movement is therefore applied twice every frame, so the real speed is about 2 × `speed`.
- **Fix:** removed the first `controller.Move(...)` line and kept only the one that includes gravity.
- **Lesson:** when replacing a line of code, delete the old one. Reading the whole function again after a change helps catch this.
- **Status:** ✅ fixed

---

## 2026-12-17 — Pressing Tab does nothing (team menu never opens)

- **Symptom:** the team menu UI is built and wired, but pressing Tab in Play mode shows nothing. No error in the Console.
- **Hypotheses:**
  - ❌ A UI placement problem (menu off-screen, like the counter earlier with the zoomed Game view).
- **Real cause:** while replacing the old list slot by the new card slots in `TeamManager.cs`, the `teamMenu` field, the `IsMenuOpen` property, the `using UnityEngine.InputSystem;` line and the whole `Update()` function (the part that reads the Tab key) were lost. Nothing in the code was listening to Tab anymore, so no error could appear.
- **Second finding:** the scene still had `Team Size = 5` in the Inspector even though the script default is 4. A value set in the Inspector overrides the default value written in the script.
- **Fix:** restored the missing field, property and `Update()` function, wired `TeamMenu` in the Inspector, and set Team Size to 4 in the Inspector.
- **Lesson:** "nothing happens and no error" often means the code that should react is simply not there. Also, after changing a default value in a script, check the Inspector: the old value is kept.
- **Status:** 🔧 to fix
