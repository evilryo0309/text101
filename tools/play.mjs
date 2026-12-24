// Plays the web build in headless Chrome, by touch on a 390 px phone or with --keys on a computer. It escapes from the
// prison, and turns the phone on the way. Then it reads the story of the stopped clock twice, to a bad ending and to a
// good one.
//
//   node tools/play.mjs <buildDir> [--keys] [--lang en] [--size 390x844] [--calm] [--pictures <dir>] [--record <dir>]
import { run } from './player.mjs';
import { sleep } from './web-smoke.mjs';

/** Each step names the passage, then the number and the key of the door it takes. */
const ESCAPE = [
  ['cell', 1, 'M'], ['mirror', 0, 'T'], ['cell_mirror', 1, 'L'], ['lock_1', 0, 'O'], ['corridor_0', 1, 'F'],
  ['floor', 0, 'H'], ['corridor_1', 0, 'P'], ['in_closet', 0, 'D'], ['corridor_3', 0, 'S'],
];
const RING_TOO_EARLY = [['bed', 0, '1'], ['tower', 2, '3'], ['rope', 0, '1']];
const SET_THE_CLOCK = [
  ['bed', 0, '1'], ['tower', 1, '2'], ['book', 0, '1'], ['tower', 0, '1'], ['gears', 0, '1'], ['running', 1, '2'],
  ['steps', 1, '2'], ['half_past', 0, '1'], ['nest', 0, '1'],
];

await run(async (game) => {
  const choose = (door, key, options) =>
    game.choose(String(door), [key, key.charCodeAt(0), `${/\d/.test(key) ? 'Digit' : 'Key'}${key}`], options);

  async function reach(scene) {
    const now = await game.until(`the passage ${scene}, complete`, (state) => state.scene === scene && state.ready, 12_000);
    await sleep(500);
    await game.picture(scene);
    if (scene === 'corridor_1') await game.turn();
    return now;
  }

  async function read(steps, end) {
    for (const [scene, door, key] of steps) {
      await reach(scene);
      await choose(door, key);
    }
    const { text, caption, seen } = await reach(end);
    game.say(`${seen} scenes, "${caption}", and the last words are "${text.slice(-12)}"`);
  }

  async function startOver() {
    await sleep(1400);
    await choose(0, '0');
    await game.until('the title', ({ step }) => step === 'Title');
  }

  await sleep(900);
  await game.picture('title');
  // The tap is quicker than a frame, which once stopped the page for good.
  await choose(0, '1', { quick: true });
  await read(ESCAPE, 'courtyard');
  await startOver();
  await choose(1, '2');
  await read(RING_TOO_EARLY, 'too_early');
  await startOver();
  await choose(1, '2');
  await read(SET_THE_CLOCK, 'pigeon_leaves');
  await startOver();
});
