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
- **Status:** ✅ fixed

---

## 2026-12-18 — Axel's challenge: the dialogue reopens and the player is frozen

- **Symptom:** when the challenge starts, Axel's dialogue text is still on screen and the player cannot move, so the shots cannot be stopped.
- **Hypotheses:**
  - ❌ The dialogue panel is not hidden when the dialogue ends. Wrong: `EndDialogue()` does hide it.
  - ✅ The dialogue is not "still there": it is **reopened** in the same frame.
- **Real cause:** the E press that closes Axel's last line also restarts his dialogue. In the same frame:
  1. `DialogueManager.Update()` reads E, closes the dialogue (`IsOpen = false`) and calls `StartChallenge()`.
  2. `NPC.Update()` (Axel) runs after it, also sees E "pressed this frame", sees `IsOpen == false`, and the player is still considered in range (the teleport just happened, the trigger exit is only detected at the next physics step). So it starts Axel's dialogue again.
  3. With a dialogue open, `PlayerMovement` stops the player for the whole challenge.
  - The other NPCs never had this bug because `Recruit()` sets `recruited = true` before their `Update()`, which blocks the restart. Axel is not recruited yet when the challenge starts.
  - Unity does not guarantee the order in which the `Update()` of different scripts run, which makes this kind of bug appear only in some cases.
- **Fix:** `DialogueManager` remembers the frame in which a dialogue was closed (`ClosedFrame`), and `NPC` ignores the E key in that frame.
- **First fix attempt failed:** the bug was still there after the change. Reading `DialogueManager.cs` again showed why: the new `EndDialogue()` had been pasted *inside* the old `EndDialogue()`. C# allows a function to be declared inside another one (a "local function"), so it compiled without any error, but this inner function was never called: `ClosedFrame` was never set and the old behavior stayed exactly the same.
- **Lesson:** one key press can be read by several scripts in the same frame. When a key both closes and opens something, make sure only one script reacts to it. And when a fix "does nothing", check that the new code is really the one that runs: code that compiles is not always code that is executed.
- **Status:** ✅ fixed

---

## 2026-12-30 — Windows build fails: "The type or namespace name 'SceneView' could not be found"

- **Symptom:** the game runs fine in the editor, but the Windows build fails with `error CS0246` in `Assets/FastMesh/Scripts/SceneViewText.cs`, followed by "Error building Player because scripts had compiler errors".
- **Real cause:** this script comes from the Low Poly Park Pack (FastMesh). It only draws an advertising banner in the Scene view and uses `UnityEditor` (`SceneView`, `Handles`), which only exists inside the Unity editor. In the editor everything compiles, but a build does not include `UnityEditor`, so the script cannot compile there. It is not inside an `Editor` folder and has no `#if UNITY_EDITOR` guard.
- **Fix:** deleted `SceneViewText.cs` (from Unity, so its `.meta` is deleted too). It is not needed by the game: the models of the pack do not use it.
- **Lesson:** code that works in the editor can still break the build. Third-party assets can contain editor-only code. Making a test build early (and not only on the last day) catches this kind of problem in time.
- **Status:** ✅ fixed (Windows build succeeded, version 1.0 saved and tagged `v1.0-minimum`)

---

## 2027-01-02 — Goalkeeper challenge: the ball appears at random places

- **Symptom:** during the challenge, the ball is not always placed on the shot spot before Axel shoots. Sometimes it stays next to the goal after a save, sometimes it appears on the right side of the pitch. Axel runs and shoots, but the ball flies from the wrong place (or off screen), so the player cannot know where the shot goes.
- **Hypotheses:**
  - ❌ The ball is only hard to see (too small, white on light sand, too fast). It did not explain why it was seen in the wrong places in the Scene view.
  - ✅ The ball is not really moved back to the shot spot.
- **Real cause:** the ball's Rigidbody uses **interpolation**. With interpolation, Unity draws the ball between its last physics positions. The script only changed `ball.transform.position`: the physics body (`Rigidbody.position`) kept its old position, and the interpolation put the ball back where the physics thought it was (where the previous shot ended). The result depended on timing, so it looked random.
- **Fix:** move the ball while it is still deactivated, then also set `Rigidbody.position` after activating it, reset its velocities and custom acceleration, and clear its trail.
- **Lesson:** a Rigidbody must be moved through the Rigidbody (`position` / `MovePosition`), not only through its Transform, especially with interpolation on.
- **Status:** ✅ fixed
