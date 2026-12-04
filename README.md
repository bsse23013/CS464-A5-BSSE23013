# CS464 Assignment 05 · Muhammad Sarmad Ahmad · BSSE23013

**Video (90–180 s):** https://drive.google.com/file/d/1mUetyElhSwFiE79VUIZ_iuWnrYeWxkjT/view?usp=sharing

<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>


## The lights

| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | White sun so UI colours are not tinted; 0.60 and a grey-blue ambient are flat and bright; no fog because there is no distance to show. |
| 1 | morning | #FFE9C8 · 1.10 | #6E86A8 | #9AA9BE · 0.000 | 1 · 6 m | baked | Warm, low sun at the top of the range for the easiest level; blue ambient is sky in the shadows; no fog so the whole route is readable; one warm lamp marks the goal and never moves, so it is baked. |
| 2 | afternoon | #FFC178 · 0.95 | #5A6B8C | #C0B49E · 0.004 | 2 · 5, 4 m | mixed | Oranger and slightly weaker sun says later in the day; cooler ambient keeps shadows apart from it; thin dusty fog adds depth; 5 m covers the goal and 4 m the checkpoint; Mixed lights the moving player in real time and bakes the bounce. |
| 3 | night fire | #4A5A78 · 0.28 | #232C44 | #0E131C · 0.010 | 1 · 9 m | realtime | Dim blue sun is moonlight at the bottom of the range; dark ambient and near-black fog make the fire the landmark; 9 m reaches the goal platform; it flickers, which a baked light cannot. |
| 4 | ice cavern | #BFE6FF · 0.55 | #3E5C78 | #16324A · 0.020 | 1 · 7 m | baked | Pale cyan, high sun at half strength feels cold and enclosed; blue ambient and denser deep-blue fog close the cave in; 7 m is a steady ice glow at the goal, so baking it is free at run time. |
| 5 | the storm | #C8CFDC · 0.50 | #55606E | #3A4048 · 0.030 | 1 · 12 m | realtime | Colourless sun, grey ambient and the thickest fog of the game for the last level; 12 m high above the goal reaches through the fog; it flickers, so it is realtime, without shadows to keep the cost down. |

The sun is Realtime in every scene, with soft shadows in the levels. At most two realtime lights cast shadows (Level 3: sun and fire). Levels 1, 2 and 4 are baked (Baked Indirect) and have a light probe group along the path.

## The door

| | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close (the same keys reversed) · 0.6 s · 92° | 92° clears the doorway; 0.6 s is quick enough not to stop the player; reversing keeps both directions matched. |
| The curve | an ease with a small overshoot: 68.7° at 0.15 s, 94.3° at 0.30 s, peak 96.9° at 0.38 s, ends at 92° | Fast start and a slight swing past make it feel like it has weight. |
| Close delay · range | 1.5 s · 3 m | 3 m is close enough to be clearly "at the door"; 1.5 s stops it slamming if I step back for a moment. |
| Blend · exit time | 0.08 s · at a clip's end only | A short blend hides the jump between states; Opening and Closing finish by exit time, everything else reacts to the Open bool at once. |
| Animation Events | Door_Open 0.02 s "door-open" · Door_Close 0.58 s "door-shut" | The latch is heard as the door starts, the thud (louder, with dust) as it lands. The clip owns the timing. |

## The pickup

| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| 90° a second · 0.12 m at 1.5 bobs a second | bobPhase 0, 1.1, 2.2 … (radians) | pooled, 12 prewarmed | Slow spin and small bob catch the eye without moving the trigger; different phases make a row ripple instead of moving as one block; the coin row over each goal spawns every 0.5 s and lives 5 s (about 10 at once), so 12 is enough. |

## The frame, in a development build

Level 1, 600 frames, 1280×720, vSync off, Intel i7-10875H / Quadro T2000. Raw numbers are in `Docs/measure-*.txt`.

The fix: the 140 scenery props (3 materials) marked Batching Static, the coin row pooled, and the IMGUI layout pass switched off in FrameStats. The GPU Resident Drawer is off in both builds.

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 3.15 ms | 3.07 ms | Fewer batches for the CPU to submit; the gain is small because this machine was already far under budget. |
| Worst frame | 7.11 ms | 7.09 ms | No spawn and no garbage collection on that frame, so the fix did not target it and it did not really change. |
| Batches (average) | 641 | 275 | Static batching merges props that never move and share materials. |
| GC Allocated In Frame | 878 B (998 B on a spawn frame) | 340 B (340 B on a spawn frame) | The pool removed the 120 B per spawn; no layout pass removed 538 B per frame. With FrameStats switched off the median is 0 B. |

![FrameStats before the fix](Docs/build-framestats-before.png)

## Answers

1. **Which mode my sun and one lamp use, and what that costs me:** My sun is Realtime, so its shadows are redrawn every frame, which adds batches, but they follow the player and the door. Level 1's goal lamp is Baked: it costs almost nothing per frame, but I pay in bake time and about 1 MB of lighting files, it cannot flicker or move, and the player only receives it through light probes.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:** The one bool, Open, moves the door from Closed through Opening to Open, and back through Closing. The script only decides when, by calling SetOpen. The angle, overshoot, length and sound moments live in the clips and the controller, so I can retune the swing in the Animation window without touching or recompiling code.

3. **What allocated in my Update, and what the fix was:** CoinStream called Instantiate and Destroy for a coin every half second, adding 120 B on each spawn frame. I replaced it with a prewarmed pool and a preallocated queue. The bigger steady cost was in OnGUI, not Update: FrameStats' layout pass, 538 B a frame, removed with useGUILayout = false. What remains is drawing the overlay itself.

4. **My worst frame before the fix: what it was, what caused it, what it became:** It was 7.11 ms, frame 404 of 600, more than twice the average. It had no coin spawn, no garbage collection and a normal batch count, so my counters do not show a script cause; similar 7 ms frames appear in both builds. After the fix the worst was 7.09 ms, which I treat as unchanged.

5. **What I cut, and why (Part D):** I left out a camera fly-over during the level intro. The brief wants the player able to move while the sun rises and the door opens, and a fly-over would either take control away or fight my CameraFollow script. The sunrise and the opening door already introduce the level.

## Credits

- Sound effects (coin, hit, button, win, lose, power-up, door), the guard hum, the goal chime and the music loop · made by using AI with a small Python script (sine, square, saw and noise waves) · no link · no third-party audio
- Level art · Synty POLYGON Generic and Prototype packs · Synty Studios · Unity Asset Store · Asset Store licence
