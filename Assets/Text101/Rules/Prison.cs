namespace Text101
{
    /// <summary>The prison escape from GameDev.tv's Complete Unity Developer course. See CREDITS.md.</summary>
    public static class Prison
    {
        public static readonly Story Story = new Story(chinese: false, finished: true,
            new Passage("cell",
                "You are in a prison cell, and you want to escape. There are some dirty sheets on the bed, a mirror on the wall, " +
                "and the door is locked from the outside.",
                new Door('S', "VIEW THE SHEETS", "sheets_0"),
                new Door('M', "VIEW THE MIRROR", "mirror"),
                new Door('L', "VIEW THE LOCK", "lock_0")),
            new Passage("sheets_0",
                "You can't believe you sleep in these things. Surely it's time somebody changed them. The pleasures of prison life I guess!",
                new Door('R', "BACK TO THE CELL", "cell")),
            new Passage("mirror",
                "The dirty old mirror on the wall seems loose.",
                new Door('T', "TAKE THE MIRROR", "cell_mirror"),
                new Door('R', "BACK TO THE CELL", "cell")),
            new Passage("lock_0",
                "This is one of those button locks. You have no idea what the combination is. You wish you could somehow see where the " +
                "dirty fingerprints were, maybe that would help.",
                new Door('R', "BACK TO THE CELL", "cell")),
            new Passage("cell_mirror",
                "You are still in your cell, and you STILL want to escape! There are some dirty sheets on the bed, a mark where the " +
                "mirror was, and that pesky door is still there, and firmly locked!",
                new Door('S', "VIEW THE SHEETS", "sheets_1"),
                new Door('L', "VIEW THE LOCK", "lock_1")),
            new Passage("sheets_1",
                "Holding a mirror in your hand doesn't make the sheets look any better.",
                new Door('R', "BACK TO THE CELL", "cell_mirror")),
            new Passage("lock_1",
                "You carefully put the mirror through the bars, and turn it round so you can see the lock. You can just make out " +
                "fingerprints around the buttons. You press the dirty buttons, and hear a click.",
                new Door('O', "OPEN THE DOOR", "corridor_0"),
                new Door('R', "BACK TO THE CELL", "cell_mirror")),
            new Passage("corridor_0",
                "You're out of your cell, but not out of trouble.You are in the corridor, there's a closet and some stairs leading to " +
                "the courtyard. There's also various detritus on the floor.",
                new Door('C', "VIEW THE CLOSET", "closet_door"),
                new Door('F', "SEARCH THE FLOOR", "floor"),
                new Door('S', "CLIMB THE STAIRS", "stairs_0")),
            new Passage("closet_door",
                "You are looking at a closet door, unfortunately it's locked. Maybe you could find something around to help enourage it open?",
                new Door('R', "BACK TO THE CORRIDOR", "corridor_0")),
            new Passage("stairs_0",
                "You start walking up the stairs towards the outside light. You realise it's not break time, and you'll be caught " +
                "immediately. You slither back down the stairs and reconsider.",
                new Door('R', "BACK TO THE CORRIDOR", "corridor_0")),
            new Passage("floor",
                "Rummagaing around on the dirty floor, you find a hairclip.",
                new Door('H', "TAKE THE HAIRCLIP", "corridor_1"),
                new Door('R', "STAND UP", "corridor_0")),
            new Passage("corridor_1",
                "Still in the corridor. Floor still dirty. Hairclip in hand. Now what? You wonder if that lock on the closet would " +
                "succumb to to some lock-picking?",
                new Door('P', "PICK THE LOCK", "in_closet"),
                new Door('S', "CLIMB THE STAIRS", "stairs_1")),
            new Passage("stairs_1",
                "Unfortunately weilding a puny hairclip hasn't given you the confidence to walk out into a courtyard surrounded by armed guards!",
                new Door('R', "BACK DOWN THE STAIRS", "corridor_1")),
            new Passage("in_closet",
                "Inside the closet you see a cleaner's uniform that looks about your size! Seems like your day is looking-up.",
                new Door('D', "DRESS UP", "corridor_3"),
                new Door('R', "BACK TO THE CORRIDOR", "corridor_2")),
            new Passage("corridor_2",
                "Back in the corridor, having declined to dress-up as a cleaner.",
                new Door('C', "BACK TO THE CLOSET", "in_closet"),
                new Door('S', "CLIMB THE STAIRS", "stairs_2")),
            new Passage("stairs_2",
                "You feel smug for picking the closet door open, and are still armed with a hairclip (now badly bent). Even these " +
                "achievements together don't give you the courage to climb up the staris to your death!",
                new Door('R', "BACK TO THE CORRIDOR", "corridor_2")),
            new Passage("corridor_3",
                "You're standing back in the corridor, now convincingly dressed as a cleaner. You strongly consider the run for freedom.",
                new Door('S', "TAKE THE STAIRS", "courtyard"),
                new Door('U', "UNDRESS", "in_closet")),
            new Passage("courtyard",
                "You walk through the courtyard dressed as a cleaner. The guard tips his hat at you as you waltz past, claiming your " +
                "freedom. You heart races as you walk into the sunset."));
    }
}
