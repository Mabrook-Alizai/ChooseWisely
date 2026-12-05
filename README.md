Every Win Has a Cost — [Choose Wisely]

A first-person maze game built for the "Every Win Has a Cost" game jam. Every success costs the player something permanent, the maze gets harder to see and navigate as those costs stack, and something is always hunting you forward.

Win types
Stage exit — reaching the end of each of the 3 stages.
Door choice — in Stage 2 (and wherever else used), two doors are offered at a junction. Each is color-coded (red/green) as a preview of which cost it carries before the player commits to it.
Total win events across all 3 stages: 6 or more (2 per stage).
The three costs

Each cost is permanent for the rest of the session and gets worse every time that same cost is taken again (not just a one-time flat loss):

Speed — walking and sprinting speed is reduced, down to a fixed floor so the player is never fully stuck.
Dizziness — the camera gains a bounded, oscillating sway (it swings back and forth within a fixed range, it never spirals or locks up), plus screen distortion and chromatic aberration. This makes it genuinely harder to walk straight or judge a turn — it is not just a visual filter.
Vision — the screen vignettes at the edges and real fog thickens with distance, so the player can no longer see as far down a corridor. Both are capped at a maximum so a minimum sight distance always remains.
How the costs combine
Reduced speed + a faster, hunting entity means each win narrows the player's safety margin against being caught — the entity's speed scales with total wins across all three cost types, so every win, regardless of which cost it paid, makes the chase meaner.
Dizziness and vision stack together: at higher levels the player is fighting to walk straight and can't see far ahead at the same time, which is a noticeably different, harder experience than either cost alone.
Pressure

A hunting entity is present in every stage from a few seconds after it starts (a short grace period at the beginning of each attempt). It paths through the maze toward the player's live position and ends the attempt on contact, so standing still or over-exploring is never free.

Why the final win is still reachable
Speed never drops below a fixed minimum.
Vision's fog and vignette are both capped below maximum, so sight distance never reaches zero.
Dizziness sway is bounded and self-correcting, never cumulative.
[FILL IN once you've added landmarks/audio cues: describe here how the player can still find the correct path even at maximum cost — e.g. "lit markers along the correct route stay visible regardless of fog/vignette" or "a directional audio cue guides the player to the next checkpoint."]
Stages

Three hand-built mazes of increasing size and complexity, with more loops and dead ends added at each stage, and a faster/more dangerous chase as a result of accumulated costs by the later stages.

Bonus features implemented
Chosen cost — the player picks between two doors, each previewing which cost it will apply.
Technical notes
Built in Unity [YOUR VERSION] using the Universal Render Pipeline.
All gameplay code — movement, the cost system, the chasing entity, the maze trigger logic — was written during the 13-hour window.
Starter code / boilerplate

[FILL IN: list any pre-written boilerplate you brought in before the clock started — e.g. the base first-person controller — per the rulebook's 200-line allowance. Be specific about what was pre-existing vs. written during the jam.]

Third-party assets

[FILL IN: list every sound effect, texture, or other asset not made by your team during the jam, with its source and licence — e.g. "Chaser laugh SFX — [source], [licence]."]

AI tool use

[FILL IN based on your module's actual AI policy: state plainly whether AI assistance was used for code, and to what extent, per whatever your module owner's policy requires. Do not leave this section blank or vague — the rulebook requires it to be declared explicitly.]

Team

[FILL IN: team name(s), submission date and time.]
