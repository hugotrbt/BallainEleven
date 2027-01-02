# Roadmap

**Deadline:** January 8, 2027 at 23:59 (−1 point per hour late)

**To deliver:**
- [ ] Windows build (the whole `Builds/` folder, not only the `.exe`)
- [ ] Link to the public GitHub repository
- [ ] Post-mortem (3 pages max) about one problem met during development (see `DEVLOG.md`)

---

## 🥇 Minimum version (must be finished first)

| # | Step | Status |
|---|---|---|
| 1 | Map: ground, grass areas, pitch, goals, main school building, trees, benches, fountain | ✅ Done |
| 2 | Player movement (Character Controller, camera-relative controls, gravity) | ✅ Done |
| 3 | Camera following the player (Cinemachine, fixed angle) | ✅ Done |
| 4 | Recruitable characters (NPCs) + "Press E to talk" when the player is close | ✅ Done |
| 5 | DS-style dialogue box (name tab, typewriter effect, E to skip / next / close) + recruitment message | ✅ Done |
| 6 | Team counter on screen ("0 / 4": 3 NPCs + Axel Blaze) | ✅ Done |
| 7 | DS-style team menu (Tab key): 4 player cards, team level, player count, team title | ✅ Done |
| 7b | Axel Blaze, the 4th member: hidden until the 3 other players are recruited, then appears (falls from the sky) and can be recruited | ✅ Done |
| 8 | Quit button always accessible (`Application.Quit()`) | ✅ Done |

🎯 **Milestone:** after step 8, make a Windows build and have it tested on a Windows PC. This is the version that can be handed in.

---

## 🥈 Main bonus: Axel Blaze's entrance and challenge

Axel is the 4th and last member of the team in every case (step 7b). The bonus is about making his recruitment special:

1. **Hidden at the start:** Axel is not on the map. He appears only once the 3 other members are recruited (part of step 7b).
2. **Entrance as a savior:** a small appearance animation (falling from the sky or growing, with particles). An Animator if time allows.
3. **Challenge on the pitch:** the player must win a football challenge to recruit him.
   - **Version 1 (timed challenge):** score 3 goals in 1 minute by pushing a ball into the goal. Timer + goal counter on screen.
   - **Version 2 (1v1, only if time is left):** first to 3 goals against Axel, with a simple AI that runs to the ball and shoots toward the player's goal.
4. **Win:** Axel joins the team and the team is complete.

Without the challenge, Axel is simply recruited by talking to him, like the other players.

Technical notes:
- The ball is a sphere with a Rigidbody. A Character Controller does not push physics objects by itself: use `OnControllerColliderHit` to apply a force to the ball.
- Goal detection: a trigger collider inside each goal (same idea as the NPC talk zone).
- Timer: reuse the 10-second timer logic from Lab 3.

---

## 🥉 Other bonuses (ideas, in suggested order)

- [x] **Windows build of the minimum version** (v1.0, tagged `v1.0-minimum`)
- [ ] **README**: game description, controls, screenshots, credits
- [x] **Axel's entrance, polished:** particle effect when he lands + a camera that moves smoothly to the center of the pitch during the message "Someone has just appeared on the pitch...", then goes back to the player camera (second Cinemachine camera with a higher priority, blended automatically)
- [x] **Axel's goalkeeper challenge v2:** first-person keeper view (camera behind the goal, net hidden), gloves following the mouse, Axel's run-up, 4 shot types (straight, curve, lob, power) + special final shot on match point, SAVE / GOAL / MISSED feedback, slow motion on saves, camera shake on goals
- [ ] **School building styling:** lightning emblem, entrance, windows, more details
- [ ] **Characters styling:** free asset characters (e.g. Mixamo or Quaternius) or handmade low-poly characters built from primitives
- [ ] **More map dressing**
- [ ] Recruitment quiz (reuse the Lab 3 QuizManager)
- [ ] End screen when the team is complete
- [ ] Music and sound effects
- [ ] Title menu (Play / Quit)

---

## 📅 Planning

| Period | Goal |
|---|---|
| Dec 15–29 | ✅ Minimum version (steps 1–8) + Axel's entrance cutscene + first version of the challenge |
| Dec 30 – Jan 2 | ✅ Safety Windows build, then **goalkeeper challenge v2** (first-person view, gloves following the mouse, varied shots, special final shot, save/goal feedback) |
| Jan 1–2 | 🧍 Characters (free CC0 assets, original football kit) + Animator (idle / walk) |
| Jan 3–4 | 🏫 Main school building (clock tower, entrance, windows, own emblem), then left building and map dressing if time allows |
| Jan 5–6 | ✨ Polish and remaining bonuses (cut first if late) |
| Jan 7–8 | 🧪 Final tests, final Windows build, post-mortem, delivery before Jan 8, 23:59 |

---

## ✅ Final checklist

- [ ] Game tested from start to finish, no blocking bug
- [ ] Quit button works in the build
- [ ] Final Windows build made from the latest version
- [ ] README: description, controls, screenshots, credits (Low Poly Park Pack by FastMesh, Hand Painted Nature Kit LITE)
- [ ] All work committed with clear, atomic commit messages and pushed
- [ ] Post-mortem written
- [ ] Everything sent before January 8, 23:59
