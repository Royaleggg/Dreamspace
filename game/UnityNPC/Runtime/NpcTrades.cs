namespace Dreamspace.Npcs
{
    public static partial class NpcStories
    {
        // The night shift. Either edition of the Chronicle can go to print, never both.
        private static NpcDefinition Miner() => new NpcDefinition(
            "miner", "Orra", "Miner", -1, 19, 5,
            N("start", "Count the hooks on my lamp belt. The little one on the end belongs to my daughter. First year underground.",
                C("Why does the slate say twelve lamps?", "slate", once: "orra_slate", trust: 8,
                    heardBy: "alch", rumor: "Orra’s sending me a slate. She says to look at the last line."),
                C("What did you want me to show Saff?", "mark", "orra_slate"),
                C("Kit read your name in the square.", "paid", "kit_streets", "orra_paid", -5,
                    "Mine pays thirteen workers. The night shift still needs a forewoman."),
                C("Did the envelopes reach everyone?", "fund", "kit_doors", "orra_fund", 12,
                    "All thirteen miners join the wage petition."),
                C("Tell me about your daughter.", "child", minTrust: 8),
                C("Have a good shift.")),
            N("slate", "Thirteen hooks, twelve wages. Someone wiped my girl’s line clean. I signed the count before they did it. Saff can bring the marks back. Let her try.",
                C("How do you know it was her line?", "mark"), C("I’ll find Saff.")),
            N("mark", "We each scratch our own sign into the lamp slate. My girl draws a moth. Hold the stone sideways to the light and you can see half a wing.",
                C("Take the slate to the alchemist.")),
            N("paid", "She got every copper. They took my keys and offered me my old pick back. The girl’s furious. Me? I’d forgotten how nice it is to be home for breakfast.",
                C("What did she buy?", "child"), C("Leave her to her breakfast.")),
            N("fund", "Thirteen envelopes. Thirteen signatures. I still have my keys and she’s still waiting for her pay. We’ve agreed nobody goes down until she gets it.",
                C("I hope they listen.")),
            N("child", "She’s saving for a brass lamp of her own. Wants to put a little door in the back so the moths can get out.",
                C("I’d like to see that.")));

        private static NpcDefinition Alchemist() => new NpcDefinition(
            "alch", "Saff", "Alchemist", -1, 10, 20,
            N("start", "Pick up the blue bottle. Now turn it upside down. That speck clinging to the bottom? That’s the expensive bit.",
                C("Can you read Orra’s slate?", "wash", "orra_slate", "saff_wash", 10,
                    heardBy: "clerk", rumor: "Saff found a thirteenth mark under the lamp count. I’ll need the original roll."),
                C("Show me the restored mark.", "moth", "saff_wash"),
                C("What’s in the bottle?", "dust"),
                C("Put the bottle back.")),
            N("dust", "Moonmoth dust. It settles in the grooves left by a stylus. I used to sell it to jealous husbands. These days I ask whose letters they’re reading.",
                C("Fair question.")),
            N("wash", "Easy now. Tilt it so the dust runs across the scratches. Which of these did the stylus cut?",
                C("The dark stain.", "stain"), C("The silver wings.", "moth"), C("I’ll come back to see the mark.")),
            N("stain", "That’s my thumbprint. Watch what catches the light as I tip the slate.",
                C("Look at the wings.", "moth"), C("I’ll let you finish.")),
            N("moth", "A whole moth. Both wings, six legs, even a little smile. Edric at the registry can match it to a name. Tell him I haven’t forgotten who taught me this trick.",
                C("Go see Edric.")));

        private static NpcDefinition Clerk() => new NpcDefinition(
            "clerk", "Edric", "Registry Clerk", -1, 8, 16,
            N("start", "You’re welcome to sit. The sign says ‘No Loitering’ because a goose used to nest in that chair.",
                C("Can you match this moth to a worker?", "wages", "saff_wash", "edric_roll", 10,
                    heardBy: "press", rumor: "Edric will certify a missing wage. He says the forewoman will testify if we ask."),
                C("Who can print the correction?", "terms", "edric_roll"),
                C("How do I check a record?", "index"),
                C("Give the goose your regards.")),
            N("index", "Start with the date, then the trade. Names change. A person who drew wages as a cooper on the fifth stays a cooper on that page forever.",
                C("I’ll try that.")),
            N("wages", "Here. The apprentice drew that moth on her first contract. Someone’s struck her off the pay list but kept the lamp oil charge. She owes the mine money for working there.",
                C("What can we do?", "terms"), C("Take the certified copy.")),
            N("terms", "Wren at the Chronicle has my copy. Orra will put her name to it if that’s what it takes. A signed complaint forces payment. It also tells the foreman whose keys to take.",
                C("Ask Wren about the risks.")));

        private static NpcDefinition Journalist() => new NpcDefinition(
            "press", "Wren", "Journalist", -1, 6, 21,
            N("start", "If you’re here about yesterday’s correction, I’ve already apologized to both twins.",
                C("What are you investigating?", "source", "!edric_roll"),
                C("Let’s see the proof of the mine story.", "proof", "edric_roll"),
                C("Where did the signed edition go?", "named", "press_named"),
                C("How do we find the other workers?", "shield", "press_shield"),
                C("How did you tell the twins apart?", "twins"),
                C("Let Wren get back to work.")),
            N("source", "Orra counts lamps at the mine. Her count and the pay list differ by one. Ask to see her slate. I need two independent records before I print a word.",
                C("I’ll speak to Orra.")),
            N("twins", "Asked their mother. Then I asked the twins. On the whole, I recommend starting with the twins.",
                C("Good advice.")),
            N("proof", "Orra’s given permission to use her name. Print it and the mine must pay, but she could lose her post. Leave it out and we’ll need every worker’s signature for a hearing.",
                C("Run Orra’s signed complaint.", "named", "!press_shield", "press_named", 5,
                    "Forewoman Orra challenges the mine’s pay list under oath.", "crier",
                    "Wren’s sent me the signed edition. I’ll need a good loud voice for this one."),
                C("Keep her name out. Ask the crew to sign.", "shield", "!press_named", "press_shield", 8,
                    "Thirteen lamps, twelve wages. Chronicle seeks witnesses.", "crier",
                    "Wren’s tucked a blank petition into every copy. Those ought to go straight to the crew."),
                C("Put the proof down.")),
            N("named", "Kit has the first copies. Go help read the petition in the square. The paymaster will hear it from his window.",
                C("Find Kit.")),
            N("shield", "Kit knows which doors belong to the night shift. Ask for a quiet round. I’ll keep the signed original here under the press.",
                C("Find Kit.")));

        private static NpcDefinition Crier() => new NpcDefinition(
            "crier", "Kit", "Handbill Distributor", -1, 5, 15,
            N("start", "Take the top sheet. I wrapped my lunch in the next one.",
                C("I’ll read Orra’s complaint with you.", "streets", "press_named", "kit_streets", 10,
                    heardBy: "miner", rumor: "Kit’s reading my name in the square. The paymaster’s coming down the steps."),
                C("Let’s deliver Wren’s petitions quietly.", "doors", "press_shield", "kit_doors", 10,
                    heardBy: "miner", rumor: "Kit slipped a petition under every door. I’ve got the first signatures here."),
                C("How much of a story fits on one sheet?", "fold"),
                C("Leave the stack alone.")),
            N("fold", "Fold it twice. See what sticks out of your pocket? That’s where the news goes. Weather on the back so you can pretend that’s all you bought it for.",
                C("Fold the paper into quarters.")),
            N("streets", "Together, on three. ‘Thirteen lamps!’ Oh, look. He’s counting coins on the sill. Go see Orra. I’ll stay here till he’s done.",
                C("Ask Orra what happened.")),
            N("doors", "One copy tucked in each door. By the time we reached the last house, the first twelve were walking behind us. Ask Orra how many signed.",
                C("Return to Orra.")));

        // A village meal runs independently of the investigation.
        private static NpcDefinition Woodcutter() => new NpcDefinition(
            "wood", "Fen", "Woodcutter", -1, 5, 14,
            N("start", "My sister Bea feeds the night shift. Ask what I do for a living and she’ll tell you I’m a professional soup hauler.",
                C("Let’s mend that split spoke on the soup cart.", "board", once: "fen_board", trust: 10,
                    heardBy: "carp", rumor: "Fen’s set aside a length of ash for the soup cart."),
                C("Which wood did you choose?", "grain", "fen_board"),
                C("Bea saved you a bowl.", "share", "bea_supper", "fen_share", 15,
                    "Volunteers take turns delivering hot suppers to the night shift."),
                C("I’ll leave you to it.")),
            N("board", "We need a new spoke. I’ve got two offcuts. One’s straight, one’s got a handsome knot. Which would you put under a kettle of hot soup?",
                C("Straight grain.", "grain"), C("The handsome one.", "knot"), C("I’ll let you pick.")),
            N("knot", "So did I. First wheel lasted half a hill. I still find peas in my boots.",
                C("Let’s try the other one.", "grain"), C("Let Fen choose.")),
            N("grain", "See how the grain runs the whole length? That’s the piece Tamsin needs. Tell her I’ll take the crooked bit home for a spoon.",
                C("Find Tamsin.")),
            N("share", "She left the spoon in it. My old crooked one. Here, slide over. I asked the crew for a little help and now I’ve got Thursdays off.",
                C("Share the bench.")));

        private static NpcDefinition Carpenter() => new NpcDefinition(
            "carp", "Tamsin", "Carpenter", -1, 7, 17,
            N("start", "If you hold still long enough I’ll have you measured for a bench.",
                C("Fen’s picked out ash for the spoke.", "cart", "fen_board", "tamsin_cart", 10,
                    heardBy: "guide", rumor: "Tamsin’s mended the soup cart. She wants a gentler climb for the new wheel."),
                C("Where should I take the cart?", "road", "tamsin_cart"),
                C("How do you know a wheel runs true?", "spin"),
                C("Keep moving.")),
            N("spin", "Hold a piece of chalk still against a spinning rim. An even line means a true wheel. Broken little dashes mean I’ll miss supper.",
                C("Watch the chalk trace a circle.")),
            N("cart", "There. New spoke, tight fit. Hold the chalk for me, will you? One clean circle. Now, about that hill.",
                C("Is there a gentler climb?", "road"), C("Leave the cart with Tamsin.")),
            N("road", "Ask Lio for the route he takes with his oldest visitors. My gran came back from his tour with three more friends and no complaints about her knees.",
                C("Ask Lio about his tour.")));

        private static NpcDefinition Guide() => new NpcDefinition(
            "guide", "Lio", "Tour Guide", -1, 8, 18,
            N("start", "Welcome to the Village of Waters! Half price if you can tell me which of my stories you’ve heard before.",
                C("Can the soup cart take your tour route?", "lane", "tamsin_cart", "lio_lane", 8,
                    heardBy: "fish", rumor: "Lio’s bringing the soup cart past me. Time to count the catch."),
                C("Who’s first on the soup round?", "stop", "lio_lane"),
                C("Tell me your shortest story.", "tale"),
                C("I’ll make my own way.")),
            N("tale", "A guide once promised a view of three worlds from this village. Then the portals closed. He owed sixty people a refund. Lovely man, my grandfather.",
                C("That one’s worth full price.")),
            N("lane", "Certainly. We follow the water upstream. Any path that keeps a lazy stream in sight will suit a heavy cart.",
                C("Where do we stop?", "stop"), C("Let Lio lead.")),
            N("stop", "Nell’s fishing baskets. If you see her pretending to mend a net, ask how many people one basket feeds. She’s shy about offering.",
                C("Find Nell.")));

        private static NpcDefinition Fisher() => new NpcDefinition(
            "fish", "Nell", "Fisher", -1, 4, 12,
            N("start", "Hold this end, would you? Every time I turn my back on this net the holes get together and make plans.",
                C("How many bowls in that basket?", "catch", "lio_lane", "nell_catch", 10,
                    heardBy: "farm", rumor: "Nell’s put the silverbacks on the cart. Looks like we’ll need a dozen roots."),
                C("Who can stretch the catch?", "stretch", "nell_catch"),
                C("Why are the holes so wide?", "mesh"),
                C("Hand back the net.")),
            N("mesh", "Slip three fingers through. Any smaller and I’d catch next year’s supper along with tonight’s.",
                C("Try the next loop.")),
            N("catch", "Seven, if you’re stingy. Thirteen, if Ivo has a few turnips to spare. Oh, take the lot. My boy’s on that shift.",
                C("I’ll find Ivo.")),
            N("stretch", "Ivo grows the sweetest turnips. Say they’re for Bea’s kettle. Otherwise he’ll enter them in the fair again.",
                C("Ask Ivo.")));

        private static NpcDefinition Farmer() => new NpcDefinition(
            "farm", "Ivo", "Farmer", -1, 5, 16,
            N("start", "I’ve won a ribbon for every vegetable here except the onions. The judges get sentimental.",
                C("Nell needs turnips for Bea’s kettle.", "roots", "nell_catch", "ivo_roots", 10,
                    heardBy: "cook", rumor: "Ivo gave us his prize turnips. One of them’s still wearing its ribbon."),
                C("How do you get them so sweet?", "frost"),
                C("Admire the ribbons.")),
            N("roots", "Take the whole row. I’d like to enter a different category this year. See if Bea will put my name on the soup.",
                C("Take the cart to Bea.")),
            N("frost", "Wait for the first frost. The roots turn sweet. The trick is getting up before the rabbits find out.",
                C("Wish him an early start.")));

        private static NpcDefinition Cook() => new NpcDefinition(
            "cook", "Bea", "Cook", -1, 14, 1,
            N("start", "Taste this. Needs something, doesn’t it? If you say salt I’ll have you wash the pot.",
                C("We’ve got Nell’s fish and Ivo’s turnips.", "supper", "ivo_roots", "bea_supper", 12,
                    heardBy: "wood", rumor: "Bea’s got a bowl with my name on it. Even found my old spoon."),
                C("How did the soup turn out?", "ribbon", "bea_supper"),
                C("A squeeze of lemon?", "lemon"), C("Back away from the pot.")),
            N("lemon", "Good ear. That little squeak at the back of your jaw means you’ve got it right. Here, try the next spoonful.",
                C("Taste the difference.")),
            N("supper", "Fish goes in last. By the time that new wheel makes it up the hill it’ll be tender. Take this bowl to Fen before he starts hauling. He always forgets himself.",
                C("What shall we call it?", "ribbon"), C("Find Fen.")),
            N("ribbon", "Ivo’s Prize Chowder. I tied the ribbon to the ladle. Whoever brings the cart back gets to wear it home.",
                C("Save Fen a seat.")));

        // A broken hourglass. No route establishes the identity of the Core thief.
        private static NpcDefinition Chronus() => new NpcDefinition(
            "chronus", "Chronus", "Keeper of Time", -1, 0, 0,
            N("start", "You’re early. I’ve lived a thousand years and I still set out the second cup too soon.",
                C("Why is one grain of sand rising?", "grain", once: "chronus_grain", trust: 10,
                    heardBy: "silens", rumor: "An image forms in your mind. A single grain rises in a broken hourglass."),
                C("Who can quiet the grain?", "keeper", "chronus_grain"),
                C("Silens has sealed the bell away.", "kept", "silens_hush", "chronus_kept", 12),
                C("Vesper sold the sound.", "cost", "vesper_sale", "chronus_cost", -12),
                C("What does your order want?", "order"), C("Let the tea cool.")),
            N("order", "The Order of the Hourglass collects little errors in time. Put enough of them together and perhaps we could reach the moment before the portals went dark.",
                C("Leave the past alone for now.")),
            N("grain", "It brought back a sound from tomorrow. A bell I last heard when the portals closed. I’m afraid someone will sell it as a promise that they’ll open again.",
                C("Who else has heard it?", "keeper"), C("Consider the warning.")),
            N("keeper", "Master Silens can catch a sound before it reaches the air. Carry this grain to him. You’ll feel his answer before you can put words to it.",
                C("Seek out Silens.")),
            N("kept", "Then tomorrow is free to surprise me. Do you know how long it’s been since I could say that? Sit. I haven’t the faintest idea how you take your tea.",
                C("Ask for honey.")),
            N("cost", "There’s a family outside with all their trunks packed. They think they’re going home tomorrow. You can help me explain why a bell is no guarantee of a door.",
                C("Stay to help.", once: "chronus_help", trust: 8), C("Leave him to explain.")));

        private static NpcDefinition Silens() => new NpcDefinition(
            "silens", "Master Silens", "Order of Silence", -1, 0, 0,
            N("start", "His lips stay still. A question takes shape in your thoughts. May I listen?",
                C("Think of the grain Chronus gave you.", "listen", "chronus_grain"),
                C("Remember the silence.", "hush", "silens_hush"),
                C("Picture the merchant’s hood.", "trade", "silens_trade"),
                C("Offer him a moment of stillness.", "still"), C("Keep your thoughts to yourself.")),
            N("still", "The sound of your breath falls away. Even the syllables of a nearby spell fade. A thought, gentle as a hand on your shoulder. This is how we listen for the Creator.",
                C("Let the sounds return.")),
            N("listen", "In your mind, a bell rings once. You see two open hands. One can hold the sound forever. The other can give it to Vesper, who sells secrets at dusk.",
                C("Ask Silens to keep it.", "hush", "!silens_trade", "silens_hush", 15,
                    heardBy: "chronus", rumor: "I felt the grain go still. Silens must have heard it."),
                C("Keep it for Vesper’s market.", "trade", "!silens_hush", "silens_trade", -10,
                    heardBy: "vesper", rumor: "Word travels quickly. Someone has tomorrow’s bell for sale."),
                C("Hold on to the grain for now.")),
            N("hush", "He closes one hand. The bell fades from your thoughts. In its place you see an old man pouring tea into two cups.",
                C("Return to Chronus.")),
            N("trade", "A faceless hood fills your thoughts. Beneath it, a row of tiny silver bells. The last hook is empty.",
                C("Find Vesper.")));

        private static NpcDefinition Vesper() => new NpcDefinition(
            "vesper", "Vesper", "Twilight Merchant", -1, 18, 3,
            N("start", "You catch no glimpse of a face inside the hood. “The Twilight Merchants buy secrets in any tongue. What have you brought?”",
                C("I have tomorrow’s bell.", "auction", "silens_trade", "vesper_sale", 12,
                    "A sound from tomorrow fetches a fortune at the twilight auction.", "chronus",
                    "People have started packing. Someone’s been selling tickets on the strength of a sound."),
                C("What was my share of the sale?", "buyer", "vesper_sale"),
                C("How much for a secret?", "price"), C("Walk away.")),
            N("price", "For a name, a name. For an artifact prohibited by the Crown, safe passage past its guards. We used to take souls. Far too many claims from previous owners.",
                C("Keep your name.")),
            N("auction", "One grain, one note, sold to the gentleman in the yellow coat. Your fee is a secret. Would you like to know what he bought it for?",
                C("Tell me.", "buyer"), C("Go back to Chronus.")),
            N("buyer", "He prints ferry tickets. Never owned a boat in his life. Tell Chronus to expect a crowd.",
                C("Warn Chronus.")));
    }
}
