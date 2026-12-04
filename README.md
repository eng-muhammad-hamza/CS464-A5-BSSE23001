# CS464 Assignment 05 · Muhammad Hamza · BSSE23001

**Video:** https://drive.google.com/file/d/1Kv8RJdFb3XA876Muc7ZIDDh2THZAcvV5/view?usp=sharing

**Build:** https://drive.google.com/file/d/1RRR2ZSlN2RGD_vYceBLAQ9ZFrzio7oOn/view?usp=sharing

<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights

| Level    | Mood                                                                                  | Sun · intensity | Ambient | Fog · density   | Lamps · range | Lamp mode | Why                                                                                                                                                                                                      |
| -------- | ------------------------------------------------------------------------------------- | --------------- | ------- | --------------- | ------------- | --------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Menu (0) | a room with the lights on but its a flat screen so lightning might not have an effect | #FFFFFF · 0.60  | #4A5568 | none            | —             | —         | Flat and bright so the buttons read; no fog because this is just a menu pannel.                                                                                                                          |
| 1        | morning                                                                               | #FFE9C8 · 1.10  | #6E86A8 | #9AA9BE · 0.000 | 1 · 6 m       | baked     | Brightest level, because it teaches the game: a warm low sun, cool blue ambient so shadows are blue, no fog so the whole route is readable. The baked lamp marks the goal and costs nothing at run time. |
| 2        | late afternoon                                                                        | #FFC178 · 0.95  | #5A6B8C | #C0B49E · 0.004 | 2 · 5 m, 4 m  | mixed     | Orange low sun for the quarry. Thin dusty fog (90% fogged at about 379 m) only softens the far end. Two mixed lamps: one at the goal, one midway, so the player is led from lamp to lamp.                |
| 3        | night, by the fire                                                                    | #4A5A78 · 0.28  | #232C44 | #0E131C · 0.010 | 1 · 9 m       | realtime  | Dimmest sun, a moon. Dark ambient so the guards' corners stay dark. The campfire at the goal is the only warm light and flickers (Perlin noise), so the eye goes to it. Realtime because it flickers.    |
| 4        | ice cavern                                                                            | #BFE6FF · 0.55  | #3E5C78 | #16324A · 0.020 | 1 · 7 m       | baked     | Cold blue everywhere, fog 90% at about 76 m closes the cavern in. The goal lamp never moves, so it is baked. Probes carry it to the player and the door.                                                 |
| 5        | the storm                                                                             | #C8CFDC · 0.50  | #55606E | #3A4048 · 0.030 | 1 · 12 m      | realtime  | Grey overcast and the heaviest fog (90% at about 51 m): you see the next platform and not the one after. The wide lamp flickers hard like lightning and marks the exit.                                  |

Sun: Realtime in every level, soft shadows. Lights with realtime shadows per level: 1 (the sun) in Levels 1, 3, 4 and 5, and in Level 2.

## The door

|                     | Value                                                                 | Why                                                                                                                                                                             |
| ------------------- | --------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Clips · swing       | Door_Open, Door_Close (its keys reversed) · 0.6 s (36 frames) · 92°   | 0.6 s is long enough to read and short enough not to wait for. 92° is a hair past square so the leaf clears the doorway.                                                        |
| The curve           | an ease with a small overshoot: 68.7° at 0.15 s, peak 96.9° at 0.38 s | Most of the swing happens early and the door settles at the end: a door, not a robot.                                                                                           |
| Close delay · range | 1.5 s · 3 m                                                           | 1.5 s is long enough to walk through; 3 m is a little over one stride from the frame. The door is a small gatehouse 3.5 m before each goal, and opens by itself as you walk up. |
| Blend · exit time   | 0.08 s · at a clip's end only                                         | The only two transitions with Has Exit Time are Opening to Open and Closing to Closed, so the bool alone starts a swing.                                                        |
| Animation Events    | Door_Open 0.02 s `door-open` · Door_Close 0.58 s `door-shut`          | The latch lets go on frame 1 of the opening, and the thud lands on frame 35 of the closing as the leaf meets the frame.                                                         |

## The pickup

| Spin · bob                                 | Phase across a row               | Pooled                       | Why                                                                                                                                                                                             |
| ------------------------------------------ | -------------------------------- | ---------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2 … (radians) | pooled, 12 prewarmed (coins) | A full turn every 4 s is slow enough to read the face of the coin. Phase 1.1 rad spreads a row over the whole sine, so it ripples. Pooled because the Spawner makes and removes coins all game. |

## The frame, in a development build

Machine: CPU with GPU, Windows development build, 1920 by 1080, Level 4 (Crusher Works), the same 30 s route both times: collect coins, stand in the turrets' range, pick up a power-up. Target: 60 fps = 16.7 ms.

| Reading          | Before   | After   | Cause                                                                                                                                                                    |
| ---------------- | -------- | ------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Average frame    | 16.7 ms  | 16.7 ms | the average frame might be same because of my machine's gpu inference.                                                                                                   |
| Worst frame      | 35.2 ms  | 17.4 ms | GC.Collect is the reason in before worst frame but it is not bullets, coins or power-ups. It is one text object (HUD) growing its internal buffer when its text changed. |
| Batches          | 281      | 237     | static props batched together, one material per family of props                                                                                                          |
| GC Max Allocated | 280856 B | 8968 B  |                                                                                                                                                                          |

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** The sun is made Realtime in every level, because my script raises its intensity in the first 1.5 s and rotates with the level; a Mixed sun would keep a baked bounce that does not follow it. Its cost is one realtime shadow map. My Level 1 lamp is Baked: it costs nothing per frame but needs a bake, cannot move or breathe, and reaches the ball only through light probes.
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** One bool, Open, is the whole interface: SetOpen writes it through a hashed id and the controller decides the swing. The ease, the overshoot and the timing live in the two clips, where I can tune them in the Animation window without recompiling, and the sound is an event on the clip frame so it cannot drift from the motion.
3. **What allocated in my Update, and what the fix was:** GameManager rebuilt the timer string every frame, and PowerStatusHud called StringBuilder.ToString every frame. Both now use TMP SetText with a format and numbers, and the timer only reformats when the tenth changes. The JuiceFx sparks, rings, floating texts, coins and bullets also created new objects per event; they are now made at Start and reused through LevelReusePool.
4. **My worst frame before the fix: what it was, what caused it, what it became:** Before, the worst frame was 35.2 ms, a GC.Collect spike (seen in the Profiler's CPU module) caused by TMP Text HUD object. Though I guess it was fixed by the above SetText method instead of the pooling but the frame got reduced to 17.4 ms, and the Profiler shows no GC.Collect in a 30 s run.
5. **What I cut, and why:** The camera does not ease in or settle at the start. The camera already follows the player, a second motion would compete with the sun and the door for attention in two seconds, and it adds the risk of motion sickness for no gameplay gain.

## Credits

- Wallpaper (menu) · Kevin MacLeod · https://incompetech.com · CC BY 4.0
- Monkeys Spinning Monkeys (Level 1) · Kevin MacLeod · https://incompetech.com · CC BY 4.0
- Pixel Peeker Polka - faster (Level 2) · Kevin MacLeod · https://incompetech.com · CC BY 4.0
- Sneaky Snitch (Level 3) · Kevin MacLeod · https://incompetech.com · CC BY 4.0
- Volatile Reaction (Level 4) · Kevin MacLeod · https://incompetech.com · CC BY 4.0
- Voxel Revolution (Level 5) · Kevin MacLeod · https://incompetech.com · CC BY 4.0
