# T85 story ledger (tested 593ee8c, CI run 52832129650)

Bot: PlaytestBot.Story.cs plays each row and writes story_<step> lines in report.txt. All 32 passed.

Wiring = read in code: the person to talk to or deliver to is on stage at that step. Run = the cloud bot's result (step 1 walked; the rest at 3x speed, Sora moved to each person), not human play.

| # | Step | Starts by | Delivered to | Wiring | Run |
|---|---|---|---|---|---|
| 1 | act1_petals | guild | Victoria (camp) | read OK | bot PASS |
| 2 | out_1 | Hessa | Elder | read OK | bot PASS |
| 3 | out_2 | guild | Hessa | read OK | bot PASS |
| 4 | oasis_1 | Elder | Hessa | read OK | bot PASS |
| 5 | oasis_2 | guild | Elder | read OK | bot PASS |
| 6 | rebel_1 | Victoria | Elder | read OK | bot PASS |
| 7 | rebel_2 | guild | Victoria | read OK | bot PASS |
| 8 | palace | starts itself | - | read OK | bot PASS |
| 9 | truth | talk: guild | - | read OK | bot PASS |
| 10 | council | talk: Victoria | - | read OK | bot PASS |
| 11 | ultimatum | talk: Hessa | - | read OK | bot PASS |
| 12 | prepare | talk: guild | - | read OK | bot PASS |
| 13 | supply_run | auto | causeway outpost | read OK | bot PASS |
| 14 | causeway | starts itself | - | read OK | bot PASS |
| 15 | war_medic | auto | field healer | read OK | bot PASS |
| 16 | war_message | auto | Hessa + families | read OK | bot PASS |
| 17 | war_quarry | auto | Elder | read OK | bot PASS |
| 18 | war_return | auto | Victoria | read OK | bot PASS |
| 19 | held | starts itself | - | read OK | bot PASS |
| 20 | war_lantern | auto | stranded mother | read OK | bot PASS |
| 21 | war_guide | auto | quarry gate (families must arrive) | read OK | bot PASS |
| 22 | rescue | starts itself | - | read OK | bot PASS |
| 23 | regent | starts itself | - | read OK | bot PASS |
| 24 | battle | starts itself | - | read OK | bot PASS |
| 25 | war_crate | auto | causeway outpost | read OK | bot PASS |
| 26 | won | starts itself | - | read OK | bot PASS |
| 27 | plan | talk: Victoria | - | read OK | bot PASS |
| 28 | last_south | auto | Hessa | read OK | bot PASS |
| 29 | last_quarry | auto | quarry gate | read OK | bot PASS |
| 30 | last_west | auto | western ruins | read OK | bot PASS |
| 31 | final_shipment | auto | meeting place, then ending film | read OK | bot PASS |
| 32 | welcome | talk: guild | free roam | read OK | bot PASS |
