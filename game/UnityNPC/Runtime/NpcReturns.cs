namespace Dreamspace.Npcs
{
    // A second meeting starts where this visitor left things. Returning null keeps the original question
    // when the player has yet to encounter the subject of an opening choice.
    static class NpcReturns
    {
        internal static string Opening(string id, NpcMemory m)
        {
            bool Has(string flag) => m.Has(flag);
            switch (id)
            {
                case "sera":
                    if (Has("tess_love")) return "I asked Tessaly for a pound of fog this morning, {name}. She had it wrapped and waiting. How long have we been doing that?";
                    if (Has("sera_song")) return "Give me the first note, {name}. My hand remembers where I wrote it. I want to see if I can manage without looking.";
                    if (Has("sera_alarm")) return "I rehearsed it, {name}. Under oath I could give the court every line of that face. I just wish I’d seen where the coat went.";
                    if (Has("sera_secret")) return "Thank you, {name}. I slept. Every morning I wake up wondering who else knows. This morning I counted two and went back to sleep.";
                    if (Has("sera_call")) return "Come up beside me, {name}. Even with the engines dead I sometimes catch myself stepping aside to let the passengers through.";
                    break;
                case "mara":
                    if (Has("watch_wheels")) return "That long lane of yours takes us right past the bakery. I’ve got three men who insist on having their dressings changed along the way.";
                    if (Has("watch_bunk")) return "One of the patients recognized your bunk on the steps. Said he’d slept in it last winter. First time he’d come down the stairs in his own bed.";
                    if (Has("watch_ramp")) return "Come and look at these tracks. Two thin lines in the dust, all the way to the door. He wheeled himself out to breakfast this morning.";
                    if (Has("watch_floor")) return "The camp’s dry. I’ve paired the stretcher crews by height. Next time tell me if you’re going to carry half the village on your back.";
                    if (Has("mara_volunteer")) return "You did something to that last batch. Half the children on this street are coming in with the same suspiciously tidy scrape.";
                    if (Has("mara_pay")) return "I put the wages down under ‘glass.’ If anybody objects I’ll show them what I broke the last time I tried to do two jobs at once.";
                    if (Has("mara_open")) return "A boy brought his jar back full of blackberries. I told him it was free. He told me the berries were too.";
                    if (Has("mara_order")) return "I measured from the floor to his fingertips. He cheated a bit. I’ll tell Borim to take an inch off for the toes.";
                    break;
                case "pip":
                    if (Has("pip_sorry")) return "Somebody asked what I’d written. I told them to ask you about the ceiling. You can make it two corks and a chandelier if you like.";
                    if (Has("pip_peek")) return "They know the first line by heart. I spent all morning trying to write a second one that rhymes with ‘please give it back.’";
                    if (Has("pip_toast")) return "You’ll never guess who bought the next round. Little old lady, bandage on one finger. Paid for the whole bar in blackberries.";
                    if (Has("pip_private")) return "I’m trying to write something I’d actually like read aloud. So far I’ve got ‘Dear.’ You were very good about that last one.";
                    if (Has("pip_jars")) return "Mind that step. I’ve got the brown jars on the top one. Clear ones go to Mara. Blue… well, I’m still waiting for a blue emergency.";
                    break;
                case "tess":
                    if (Has("press_hagno_hold")) return "Wren can keep the wax. If anyone bothers to look through my drawers they’ll find six hundred bills exactly like this one.";
                    if (Has("press_hagno_call")) return "I put a little bell on the letter slot. A working bell. For once I’d like to know exactly where a sound came from.";
                    if (Has("tess_love")) return "Do you know how hard it is to wrap a pound of fog? He’ll forget by morning. I’m doing it anyway.";
                    if (Has("tess_wire")) return "When I take the wire off, the box goes quiet. Soon as I wind it back on I hear the sea. Look at the rust on my good scissors.";
                    break;
                case "bol":
                    if (Has("bol_reply")) return "Got the bed cleared. Now I’ve got eleven years of good deeds stacked in front of the door. I’d hate him to come all that way and have to knock twice.";
                    if (Has("dusk_brother")) return "I’m trying out pens. His nib always split the paper. I thought he’d like to see a bit of that coming back the other way.";
                    if (Has("bol_amends")) return "I put your apology in my own book. Found a place for it between the fellow who rescued a stray and the stray.";
                    if (Has("bol_push")) return "It’s still sealed. If you’ve come to tell me how long it’s been, I’ve got every day of it written down.";
                    if (Has("bol_wait")) return "The captain asked who took the next watch while I sat there. I had to think a moment before I could say your name.";
                    break;
                case "dusk":
                    if (Has("dusk_expose")) return "You can keep that chair. It’s the one place in this room they can see from the street.";
                    if (Has("bol_reply")) return "A letter with four words in it. You’d be amazed how heavy that can make a saddlebag.";
                    if (Has("dusk_brother")) return "On my last run I saw fresh tracks on the road to his brother’s. Could be anyone’s. Spare Bolin that part till I know.";
                    if (Has("dusk_ally")) return "I made a copy of the mark in candle wax. If Vela asks who gave it to you, tell her it was a particularly talkative candle.";
                    break;
                case "kleen":
                    if (Has("kleen_ashes") && Has("kleen_price")) return "The left hand’s been trying to write a prayer. I got as far as two names with the right. Lessinor. Issinor. Both mine to remember.";
                    if (Has("kleen_ashes")) return "I can wash the soot off a hundred times. Those marks will still be there. Did you see anyone else in the hall?";
                    if (Has("kleen_price")) return "I keep thinking of the sound his heel made when he stepped forward. One click on the stone. How many of us heard it and did nothing?";
                    break;
                case "bor":
                    if (Has("watch_voice")) return "Nell came by with a bit of blue on a wire. I knew the twist straight off. Come here, apprentice. I’ll show you how to keep the salt out.";
                    if (Has("bor_bell")) return "I’ve got a complaint about your bell. Ferryman’s dog came running from the far bank and now he won’t leave my apron alone.";
                    if (Has("bor_rack")) return "No sharp corners on that rack. I checked it with my good elbow. Now, what do you say we make a bell?";
                    if (Has("bor_hilt")) return "Did the old man get a blade out of that scrap of wood? Good. You’re going to put a voice in a bell next.";
                    break;
                case "van":
                    if (Has("van_answer")) return "You’ve felt the blade in the grain. Try this. Put it down. Take three steps. Which way is your empty hand pointing?";
                    if (Has("van_trial")) return "If Borim handed you anything with a point on it, I’m sending you straight back. Let me see your hand.";
                    break;
                case "king":
                    if (Has("vela_archive")) return "I went down to read my own words in the square. Do you know what it’s like to stand in a crowd and hear yourself being quoted badly?";
                    if (Has("king_record")) return "I spoiled two seals signing that admission. The first time my hand shook. The second time I hoped yours would.";
                    if (Has("king_quiet")) return "My steward wants to know why I’ve taken such an interest in the price of salt. I sent him out to find a cheaper barrel.";
                    break;
                case "vela":
                    if (Has("vela_archive")) return "Someone brought me a copy to sign. He’d folded it small enough to slip into a boot. His father can’t make it to the square.";
                    if (Has("vela_quiet")) return "I’ve given the salt a column of its own. Sit where I can see the door.";
                    if (Has("vela_loss")) return "I have your signature. It cost you something to put it there. It’s worth more if you remember what was on the page before you burned it.";
                    if (Has("vela_accuse")) return "Our courier has been seen in three places at once. It appears we’ve paid for at least two useless informants.";
                    if (Has("vela_seal")) return "I pressed that mark into fresh wax. Even the shadow looks wrong without the pans.";
                    if (Has("vela_witness")) return "I’ve sent Seravin a blank sheet. I want to see what he writes before he reads a single question.";
                    break;
                case "cain":
                    if (Has("cain_ledger") && (Has("cain_seat") || Has("cain_ticket"))) return "My father kept a ledger too, {name}. One column for what he paid. A much wider one for the people who owed him.";
                    if (Has("cain_ticket")) return "Tell me, {name}. If I left the name on that ticket blank, how far down the queue would you get before you filled it in?";
                    if (Has("cain_seat")) return "Still want that seat, {name}? First order of business. The last boat has room for one more. Your family’s on the dock.";
                    break;
                case "less":
                    if (Has("less_name")) return "He looks up before you can say his name. In the ash between you, a fingertip has drawn the first letter of yours.";
                    if (Has("less_water")) return "The drop on the glass trembles. He cups a hand over it until the air grows still.";
                    if (Has("less_ashes")) return "A length of broken thread lies beside the ash. He traces a ring in the air above it and waits.";
                    break;
                case "iss":
                    if (Has("iss_peace")) return "He’s saved you the same place. His heels stop for a beat as you sit, then pick up the rhythm where yours left off.";
                    break;
                case "lyra":
                    if (Has("ayl_safe")) return "Three sails back in the harbor. The last one came in singing my part half a step flat. I’ve never heard anything so lovely.";
                    if (Has("lyra_calm")) return "From down there I can count the keels. I need Aylin to tell me how many made the turn past the reef.";
                    if (Has("lyra_note")) return "There’s a little breath after that third note. Give the ferryman time. You can’t whistle if you’ve just swallowed half the river.";
                    if (Has("bor_bell")) return "Your bell reached me before I’d even seen the ripples. Keep your feet on the sand and I’ll tell you how far it went.";
                    break;
                case "ayl":
                    if (Has("ayl_safe")) return "My brother says he never doubted he’d make it. I’m letting him say it till supper. Then I’ll ask why he’s still wearing the life belt.";
                    if (Has("lyra_calm")) return "I’ve been counting the gaps between waves. The last one was long enough for all three boats. Here, take the glass.";
                    if (Has("ayl_storm")) return "If you know the way to the cove, run. I’ll stay here till I’ve seen the last of those three sails.";
                    break;
                case "sorel":
                    if (Has("sorel_burn")) return "The choirboys have been collecting the ash for their ink. I confess I found that less amusing than they did.";
                    if (Has("sorel_receipt")) return "There’s a perfect little print of a heel in the ash. Take a step to your left, would you? I’d like to see if it fits.";
                    break;
            }
            return AtWork(id, m);
        }

        static string AtWork(string id, NpcMemory m)
        {
            bool Has(string flag) => m.Has(flag);
            switch (id)
            {
                case "miner":
                    if (Has("orra_paid")) return "She’s bought the lamp. Made me carry it home, wrapped up in my old key belt. She hasn’t decided yet if she’s speaking to me.";
                    if (Has("orra_fund")) return "The foreman sent down a message asking who’s in charge of the picket. We sent it back with thirteen signatures.";
                    if (Has("saff_wash")) return "She draws the moth on everything. There’s one on my shovel now. Sometimes I find it easier to go down with her mark in my hand.";
                    if (Has("orra_slate")) return "When I handed over the slate I could feel the place where her name used to be. Did Saff have any luck?";
                    break;
                case "alch":
                    if (Has("orra_paid")) return "Orra brought me a few coins. I said the dust was a sample. I’ve spent the last hour persuading her daughter that samples are free.";
                    if (Has("orra_fund")) return "Thirteen signatures in thirteen inks. Do you know how long it took me to mix that many shades of blue?";
                    if (Has("saff_wash")) return "I thought I’d seen the last of that little moth. Found it again on the underside of the slate. She’d practiced.";
                    break;
                case "clerk":
                    if (Has("watch_account")) return "Five more names. I had a nightmare I’d left somebody off again. Got up, counted the boots by the door and divided by two.";
                    if (TideWatch.Done(m)) return "Five people standing at my desk, and not one of them on the roll. You’ve been at the kitchen. Will you vouch for them?";
                    if (TideWatch.Signed(m)) return TideWatch.Summary(m);
                    if (Has("edric_roll")) return "They’ve charged the mine for thirteen lamps again. This time I’ve made the paymaster read the list aloud.";
                    break;
                case "press":
                    if (Has("press_hagno_hold")) return "Every morning I check the wax. For the first two days I thought I saw a third thumbprint. Turned out to be the bottom of my cup.";
                    if (Has("press_hagno_call")) return "A man wrote in offering to sell me a prize ram. On balance I think I should have printed the first name a little larger.";
                    if (Has("orra_paid")) return "There’s a line of people at the door with old pay slips. If you’re here for a correction I’m afraid you’ll have to queue.";
                    if (Has("press_named")) return "I had to set Orra’s name twice. My hands shook the first time. Kit can do the shouting.";
                    if (Has("press_shield")) return "I turned the type over where her name would have gone. If anyone asks, it’s a space for the reader’s signature.";
                    break;
                case "crier":
                    if (Has("kit_streets")) return "The man at the window’s started closing his shutters when he sees me. I take it as a compliment.";
                    if (Has("kit_doors")) return "Thirteen doors. Would’ve been quicker if we’d skipped the tea. We’d have missed half the story, though.";
                    break;
                case "wood":
                    if (Has("fen_share")) return "Do you know what I did Thursday? Walked all the way up that hill with both hands in my pockets. Just to see how it felt.";
                    if (Has("fen_board")) return "I’ve still got that offcut. A good knot puts the bowl of the spoon exactly where you want it.";
                    break;
                case "carp":
                    if (Has("watch_bunk")) return "I saved the headboard. Thought you might want to keep the bit with the little crown carved into it.";
                    if (Has("watch_wheels")) return "Mara sent a cot back. Wanted a bell put on it so she can clear the lane when she comes round that bend.";
                    if (Has("watch_ramp")) return "They’ve started racing the cots. If Mara asks, you never saw me with a stopwatch.";
                    if (Has("watch_floor")) return "My gran’s teaching the children a dance on that floor. Haven’t told her the back row’s testing my joinery.";
                    if (Has("tamsin_cart")) return "That wheel of yours is still running true. Wish I could say the same for the fellow who steers it.";
                    break;
                case "guide":
                    if (Has("watch_account")) return "Five more names on Edric’s list. Took me a while to find them. I’ve been reading his maps upside down for years.";
                    if (Has("watch_tent")) return "A gull tried to move into the tent you slept in. I told it where the rent office was and it took off.";
                    if (TideWatch.Independent(m)) return "Seven a call and all the sea air you can bear. Keep your slip dry and I’ll see you paid.";
                    if (Has("lio_lane")) return "I’ve added a stop to the tour. For some reason a wheel going uphill draws more of a crowd than a view of three worlds.";
                    break;
                case "fish":
                    if (Has("watch_voice")) return "I put Ma’s crystal by the door. My boy’s heard it twice. First time he laughed. Second time he went and got his shoes.";
                    if (Has("watch_chest")) return "I opened the lid just a crack. Six voices yelling over each other. I could pick Ma out before she’d finished the first syllable.";
                    if (Has("watch_fish")) return "I went out over the bar again. Sat with my ear to the bottom of the boat for a bit. It’s very quiet down there now.";
                    if (Has("nell_catch")) return "My boy says Ivo’s getting all the credit for that soup. Try making it with just the turnips, I said.";
                    break;
                case "farm":
                    if (Has("bea_supper")) return "There’s a very small child on the committee who thinks my turnips ought to come with a spoon from now on.";
                    if (Has("ivo_roots")) return "I’m trying out names for the chowder. Does ‘Ivo’s’ sound too modest?";
                    break;
                case "cook":
                    if (Has("watch_share")) return "They found out whose ticket it was. I’ve got five little messages for you, all written on the back of the same napkin.";
                    if (Has("watch_kettle")) return "Last of the peas had gone a bit hard. I had to leave them on so long the five at the door learned everybody’s name.";
                    if (Has("watch_split")) return "That lad came back with his bowl. Wanted to know if he could keep it for next time. I’ve hung up five more hooks.";
                    if (Has("watch_roll")) return "I sent them off with bread. One came back to ask whether signing the roll earlier would have got him a place at the table.";
                    if (Has("bea_supper")) return "A man asked me what made that soup so good. Had to take him out behind the kitchen and show him the new spoke.";
                    break;
                case "chronus":
                    if (Has("chronus_help")) return "There was a little girl with an empty trunk. She’d packed it full of the things she thought she’d find when she got there.";
                    if (Has("chronus_kept")) return "I poured one cup today. Had to go all the way back for the other when you arrived. A most agreeable inconvenience.";
                    if (Has("chronus_cost")) return "One of the families has asked me to sign their ticket. I could use some help explaining what it’s worth.";
                    if (Has("chronus_grain")) return "I’ve been watching the sand. So far it all falls the right way. Tell me what you heard.";
                    break;
                case "silens":
                    if (Has("silens_hush")) return "He holds out his closed hand. You remember the shape of a bell. For a moment you cannot imagine the sound.";
                    if (Has("silens_trade")) return "A question forms in your mind again. This time there’s a tiny, empty hook where the last word should be.";
                    break;
                case "vesper":
                    if (Has("vesper_sale")) return "From the hood comes the sound of paper tearing. “Someone’s tried to return a ticket. Very enterprising of them.”";
                    break;
            }
            return null;
        }
    }
}
