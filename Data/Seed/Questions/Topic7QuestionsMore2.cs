using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic7QuestionsMore2
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Half-life calculations", "The half-life of a radioactive isotope is the time taken for half the undecayed nuclei in a sample to decay. It is also the time taken for the activity to halve.",
            Mcq("(a)", "A sample has an activity of 640 Bq. Its half-life is 2 hours.<br>What is its activity after 6 hours?",
                ["80 Bq", "107 Bq", "160 Bq", "213 Bq"], 'A',
                "6 hours is 3 half-lives: 640 → 320 → 160 → 80 Bq. 160 Bq is only 2 half-lives; 107 Bq (640 ÷ 6) and 213 Bq (640 ÷ 3) wrongly divide instead of halving."),
            Calc("(b)", "Iodine-131 has a half-life of 8 days.<br>Calculate how long it takes for the activity of a sample to fall from 1200 Bq to 150 Bq.", 2, "days",
                M("1200 → 600 → 300 → 150 is [[3]] half-lives"),
                M("Time = 3 × 8 = [[24 days]]", "allow full credit for correct answer with no working")),
            Calc("(c)", "A sample contains 48 mg of a radioactive isotope. The isotope has a half-life of 15 minutes.<br>Calculate the mass of the isotope that is still undecayed after 1 hour.", 2, "mg",
                M("1 hour = 60 minutes, so 60 ÷ 15 = 4 half-lives"),
                M("Mass = 48 ÷ 2<sup>4</sup> = 48 ÷ 16 = [[3.0 mg]]", "allow 3 mg"))
                .Tip("Convert hours to minutes so the time and the half-life are in the same unit."),
            Part("(d)", "A student heats a radioactive sample.<br>State what happens to its half-life.", 1,
                M("It [[stays the same]] / does not change", "temperature does not affect radioactive decay"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Sterilising hospital equipment", "Plastic syringes are sealed in packets and then exposed to gamma rays from a cobalt-60 source to sterilise them.",
            Part("(a)", "Explain why gamma rays are used rather than alpha or beta particles.", 2,
                M("Gamma is very [[penetrating]], so it passes through the sealed packet (and the whole syringe)"),
                M("So the syringe can be sterilised [[after]] it is sealed and stays sterile until it is opened", "allow 'alpha / beta would be absorbed by the packaging'")),
            Mcq("(b)", "Which effect of gamma radiation makes it useful for sterilising?",
                ["it heats the equipment to a high temperature", "it kills microorganisms such as bacteria", "it makes the equipment radioactive", "it washes dirt off the equipment"], 'B',
                "The ionising radiation kills bacteria and other microorganisms. It does not heat the syringes much, does not make them radioactive, and does not clean off dirt."),
            Part("(c)", "A patient worries that the syringe will be radioactive.<br>Explain why the syringe is not radioactive.", 1,
                M("The syringe was only [[irradiated]] (exposed to radiation); no radioactive material got onto or into it", "do not accept 'the radiation has worn off'")),
            Part("(d)", "Give <strong>two</strong> precautions that workers in the sterilising plant should take to reduce their exposure to radiation.", 2,
                M("Keep the source behind thick [[lead]] / concrete [[shielding]]"),
                M("Stay as far away from the source as possible / handle it remotely"),
                M("Keep the time of exposure as [[short]] as possible"),
                M("Wear a film badge / dosimeter to monitor the dose")
            ).Lead("Any two from:")
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Energy from the nucleus", "Nuclear reactions can be used as a source of energy.",
            Mcq("(a)", "Which of these is <strong>not</strong> a nuclear reaction?",
                ["fission", "fusion", "radioactive decay", "burning coal"], 'D',
                "Burning coal is a chemical reaction – it involves electrons, not the nucleus. Fission, fusion and radioactive decay all change nuclei and release energy."),
            Mcq("(b)", "Which isotope is used as the fuel in most nuclear power stations?",
                ["carbon-14", "hydrogen-2", "iodine-131", "uranium-235"], 'D',
                "Uranium-235 nuclei undergo fission when they absorb a neutron. Hydrogen-2 is a fusion fuel, and carbon-14 and iodine-131 are not used as reactor fuel."),
            Part("(c)", "When a uranium-235 nucleus splits, energy is released.<br>Name the two types of product formed (other than energy).", 2,
                M("Two smaller [[daughter nuclei]]", "allow 'two fission fragments'; allow named examples such as barium and krypton"),
                M("Two or three [[neutrons]]", "allow 'a small number of neutrons'")),
            Part("(d)", "State the form in which the energy is released when a uranium-235 nucleus splits.", 1,
                M("As [[kinetic energy]] of the fission products", "allow 'the products move very fast'; ignore heat")),
            Mcq("(e)", "What is the energy source of stars such as the Sun?",
                ["chemical burning of hydrogen", "nuclear fission", "nuclear fusion", "radioactive decay of uranium"], 'C',
                "In stars, hydrogen nuclei fuse to make helium. It is not chemical burning, and fission and decay of uranium are not the main energy source.")
        ).Lv(Easy),

        // ---------------------------------------------------------------- Medium (Paper 2) – 8 marks
        Q(2, "Paper thickness gauge", "A paper mill uses a radioactive source and a detector to keep the thickness of the paper constant, as shown in the diagram.\n\nIf the count rate changes, the control unit changes the pressure of the rollers.",
            Part("(a)", "The source emits beta particles.<br>Explain why a beta source is used rather than an alpha source or a gamma source.", 3,
                M("Some beta passes through the paper, and the amount absorbed [[changes]] when the thickness changes"),
                M("[[Alpha]] would be completely absorbed by the paper, so nothing would reach the detector"),
                M("[[Gamma]] would pass straight through almost unaffected, so a change in thickness would make no noticeable difference to the count rate")),
            Part("(b)", "The count rate at the detector suddenly increases.<br>State what has happened to the paper and how the rollers should be adjusted.", 2,
                M("The paper has become [[thinner]] (less radiation is absorbed)"),
                M("The pressure of the rollers should be [[reduced]] / the rollers moved further apart"))
                .Tip("Higher count rate = less absorption = thinner paper."),
            Part("(c)", "The source has a half-life of 28 years.<br>Explain why a source with a long half-life is chosen.", 2,
                M("The activity hardly [[falls]] (due to decay) over the time the gauge is used"),
                M("So any change in the count rate is caused only by a change in [[thickness]]", "allow 'source does not need replacing often'")),
            Part("(d)", "Give one other use of radioactivity in industry.", 1,
                M("Tracers to find leaks in pipes"),
                M("Sterilising food / medical equipment with gamma rays"),
                M("Smoke detectors (alpha sources)"),
                M("Checking welds or castings for cracks using gamma rays"),
                M("Generating electricity in nuclear power stations")
            ).Lead("Any one from:")
        ).Img("t7-thickness-gauge").Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 1) – 7 marks
        Q(1, "A spill in the laboratory", "A technician spills a small amount of a liquid containing an alpha-emitting isotope on a bench. Some droplets land on the technician's gloves.",
            Part("(a)", "Explain why an alpha emitter is not very dangerous when it is outside the body, but is very dangerous if it gets inside the body.", 3,
                M("Outside the body, alpha is stopped by the dead outer layer of [[skin]] / clothing / a few cm of air"),
                M("Inside the body, the alpha particles are emitted right next to living [[cells]] (organs)"),
                M("Alpha is the most strongly [[ionising]] radiation, so it causes a lot of damage in a small region")),
            Part("(b)", "Describe how ionising radiation can harm living organisms.", 2,
                M("It [[ionises]] atoms in cells, which can kill or damage cells and tissue"),
                M("It can damage [[DNA]], causing [[mutations]]"),
                M("Mutations can lead to [[cancer]] / cells dividing uncontrollably")
            ).Lead("Any two from:"),
            Part("(c)", "Suggest <strong>two</strong> precautions the technician should take when cleaning up the spill.", 2,
                M("Wear disposable [[gloves]] / protective clothing so the skin is not contaminated"),
                M("Do not eat, drink or touch the face, to avoid swallowing the material"),
                M("Use tongs / absorbent paper rather than hands"),
                M("Put the contaminated material in a sealed, labelled container for [[radioactive waste]] disposal"),
                M("Check hands and the bench with a Geiger–Müller tube afterwards")
            ).Lead("Any two from:").Tip("The danger here is CONTAMINATION, so precautions should stop the material getting onto or into the body.")
        ).Lv(Medium),

        // ---------------------------------------------------------------- Hard (Paper 1) – 10 marks
        Q(1, "Correcting for background radiation", "A student uses a Geiger–Müller tube to measure the count rate from a radioactive sample every 2 minutes.\n\nThe graph shows the student's measured count rate. The student has <strong>not</strong> subtracted the background count rate, which is 20 counts per minute.",
            Part("(a)", "Explain why the measured count rate levels off at about 20 counts per minute instead of falling to zero.", 2,
                M("The GM tube detects [[background]] radiation all the time"),
                M("As the sample decays its contribution becomes very small, so only the background (about 20 counts per minute) is left")),
            Calc("(b)", "Use the graph to determine the half-life of the sample.<br>You must correct for the background count rate.", 3, "minutes",
                M("Corrected initial count rate = 340 − 20 = 320 counts per minute"),
                M("Half of this is 160, so the [[measured]] count rate will be 160 + 20 = 180 counts per minute"),
                M("Reads time from graph at 180 counts per minute: half-life = [[4.0 minutes]]", "allow 3.8 – 4.2 minutes"))
                .Tip("Add the background back on before reading the graph, or subtract it from every reading."),
            Part("(c)", "Another student forgets about background. They read the time for the measured count rate to fall from 340 to 170 counts per minute.<br>Explain why this gives a value for the half-life that is too large.", 2,
                M("The background count does [[not halve]] / stays at 20"),
                M("So the count from the sample must fall below half (to 150) before the measured rate reaches 170, which takes [[longer]] than one half-life", "allow 'reads about 4.4 minutes instead of 4.0'")),
            Part("(d)", "The student says that the half-life could be found more accurately by also taking readings after 40 minutes.<br>Explain why this is <strong>not</strong> correct.", 2,
                M("40 minutes is 10 half-lives, so the count rate from the sample is only about 320 ÷ 1024 ≈ [[0.3]] counts per minute"),
                M("This is tiny compared with the background and its [[random]] variations, so it cannot be measured accurately")),
            Mcq("(e)", "Which change would reduce the effect of random fluctuations on each reading?",
                ["count for a longer time for each reading", "move the GM tube further from the source", "use a source with a shorter half-life", "take fewer readings"], 'A',
                "Counting for longer collects more counts, so random variation is a smaller fraction of the total. Moving further away or taking fewer readings makes it worse, and a shorter half-life gives less time to count.")
        ).Img("t7-count-rate-graph").Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 1) – 10 marks
        Q(1, "Controlling a chain reaction", "The diagram shows a uranium-235 nucleus absorbing a neutron and undergoing fission.\n\nOne possible fission reaction is:\n\n<sup>235</sup><sub>92</sub>U + <sup>1</sup><sub>0</sub>n → <sup>141</sup><sub>56</sub>Ba + <sup>92</sup><sub>36</sub>Kr + x <sup>1</sup><sub>0</sub>n",
            Calc("(a)", "Determine the number of neutrons, x, released in this reaction. Show that the atomic numbers balance.", 3, null,
                M("Mass numbers: 235 + 1 = 236 on the left"),
                M("236 = 141 + 92 + x, so x = [[3]]"),
                M("Atomic numbers: 92 + 0 = 56 + 36 + 0 = 92, so charge balances")),
            Part("(b)", "Use the diagram to explain what is meant by a chain reaction, and describe what would happen in a reactor if, on average, more than one neutron from each fission caused another fission.", 3,
                M("The neutrons released by one fission are absorbed by [[other]] U-235 nuclei, which then undergo fission"),
                M("These fissions release more neutrons, which cause further fissions, so the reaction keeps going by itself"),
                M("If more than one neutron per fission causes another fission, the number of fissions [[increases]] rapidly (exponentially)"),
                M("The energy released increases out of control – the reactor would overheat / could explode / melt down")
            ).Lead("Any three from:"),
            Part("(c)", "In an emergency the control rods are pushed fully into the reactor core. The fission chain reaction stops almost immediately, but the core keeps producing a lot of heat for days.<br>Explain why.", 2,
                M("The control rods absorb the neutrons, so no more fissions happen"),
                M("The fission products (daughter nuclei) are [[radioactive]], so they keep decaying and releasing energy", "allow 'radioactive decay of the waste still releases energy'")),
            Part("(d)", "Krypton-92 (<sup>92</sup><sub>36</sub>Kr) is radioactive. It decays by beta (β<sup>−</sup>) emission to form rubidium (Rb).<br>Write the nuclear equation for this decay.", 2,
                M("<sup>92</sup><sub>37</sub>Rb on the right-hand side"),
                M("<sup>0</sup><sub>−1</sub>e (or <sup>0</sup><sub>−1</sub>β) on the right-hand side"))
        ).Img("t7-chain-reaction").Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 1) – 9 marks
        Q(1, "How a smoke alarm works", "Many homes have a smoke alarm containing a small sample of americium-241. Americium-241 emits alpha particles and has a half-life of 432 years.\n\nThe diagram shows the inside of the smoke alarm.",
            Part("(a)", "Americium-241 (<sup>241</sup><sub>95</sub>Am) decays to form neptunium (Np).<br>Write the nuclear equation for this decay.", 2,
                M("<sup>237</sup><sub>93</sub>Np on the right-hand side"),
                M("<sup>4</sup><sub>2</sub>He (or <sup>4</sup><sub>2</sub>α) on the right-hand side")),
            Part("(b)", "Explain how the smoke alarm detects smoke.", 4,
                M("The alpha particles [[ionise]] the air between the plates"),
                M("The ions (charged particles) move to the plates, so a small [[current]] flows in the circuit"),
                M("When smoke enters, the smoke particles [[absorb]] the alpha particles / attach to the ions"),
                M("So fewer ions are made and the current [[decreases]]"),
                M("The fall in current is detected and the alarm sounds")
            ).Lead("Any four from:").Tip("Follow the chain: ionisation → current → smoke absorbs alpha → current falls → alarm."),
            Part("(c)", "Explain why an alpha source is suitable for a smoke alarm used in a home.", 2,
                M("Alpha is strongly ionising, so it produces a lot of ions and a measurable current"),
                M("Alpha has a very short range (a few cm of air) and is stopped by the plastic case, so the radiation does not [[escape]] to people"),
                M("Smoke easily absorbs alpha, so the alarm is sensitive")
            ).Lead("Any two from:"),
            Part("(d)", "Explain why a half-life of 432 years is suitable for this use.", 1,
                M("The activity stays almost [[constant]] over the lifetime of the alarm, so it does not need replacing"))
        ).Img("t7-smoke-detector").Lv(Hard),

        // ---------------------------------------------------------------- VeryHard (Paper 2) – 12 marks
        Q(2, "Absorbing beta radiation", "A student investigates how the count rate from a radioactive source changes as aluminium sheets of different thicknesses are placed between the source and a Geiger–Müller tube.\n\nThe source is known to emit beta particles. The graph shows the student's results, corrected for background radiation.",
            Part("(a)", "One of the plotted points is anomalous.<br>Identify the anomalous point and suggest a reason for it.", 2,
                M("The point at [[1.5 mm]] (150 counts per minute)", "allow 'the point above the curve'"),
                M("Reason: random variation because the count time was too short / the sheet was thinner than stated / a sheet was missing or misplaced / background not subtracted correctly", "any sensible reason")),
            Part("(b)", "Even with 5 mm of aluminium the corrected count rate does not fall to zero; it levels off at about 40 counts per minute.<br>Suggest and explain the reason for this.", 2,
                M("The source also emits [[gamma]] rays"),
                M("Gamma is only weakly absorbed by a few mm of aluminium, so it still reaches the GM tube (all the beta has been absorbed)")),
            Calc("(c)", "Use the graph to find the thickness of aluminium that halves the count rate due to the <strong>beta particles</strong> alone.", 3, "mm",
                M("Count rate due to beta at 0 mm = 600 − 40 = 560 counts per minute"),
                M("Half of this is 280, so the total corrected count rate is 280 + 40 = 320 counts per minute"),
                M("Reads from the graph: thickness = [[0.5 mm]]", "allow 0.45 – 0.55 mm; halving 600 to 300 without removing the gamma part (≈0.55 mm) does not score this mark"))
                .Tip("Take off the part of the count rate that is not beta before halving."),
            Part("(d)", "Describe how the student could check that the remaining 40 counts per minute are due to gamma rays and not beta particles.", 3,
                M("Keep a thick sheet of aluminium (e.g. 5 mm) in place so that all the beta is absorbed"),
                M("Add sheets of [[lead]] of increasing thickness and measure the count rate each time"),
                M("If the corrected count rate only falls gradually and needs [[several cm]] of lead to reduce it greatly, the radiation is gamma"),
                M("Keep the distance between source and GM tube the same and count for a long time (repeat and average)")
            ).Lead("Any three from:"),
            Part("(e)", "The student also claims that the source emits alpha particles.<br>Evaluate whether these results support this claim.", 2,
                M("The results cannot show this: alpha would be stopped by the [[first]] (thinnest) aluminium sheet, and probably by the air gap"),
                M("To test the claim, the student must compare readings with [[no absorber]] and with a sheet of paper, with the source very close to the tube (a few cm)"),
                M("The drop from 0 to 0.5 mm fits the shape of the beta curve, so there is no evidence of an extra alpha component")
            ).Lead("Any two from:")
        ).Img("t7-absorption-graph").Lv(VeryHard),

        // ---------------------------------------------------------------- VeryHard (Paper 1) – 11 marks
        Q(1, "Iodine-131 thyroid treatment", "Iodine-131 is used to treat thyroid cancer. The iodine is swallowed and collects in the thyroid gland. Iodine-131 emits both beta particles and gamma rays and has a half-life of 8.0 days.\n\nA patient is given iodine-131 with an activity of 400 MBq.",
            Calc("(a)", "Write the activity of 400 MBq in becquerels, in standard form, and state how many nuclei decay in the first second.", 1, null,
                M("4.0 × 10<sup>8</sup> Bq, so about [[4.0 × 10<sup>8</sup>]] nuclei decay in the first second", "both needed")),
            Part("(b)", "The patient may go home when the activity in their body has fallen below 30 MBq. Ignore any iodine lost from the body.<br>Explain why the time needed is more than 24 days but less than 32 days.", 2,
                M("After 3 half-lives (24 days) the activity is 400 ÷ 8 = 50 MBq, which is still above 30 MBq"),
                M("After 4 half-lives (32 days) it is 400 ÷ 16 = 25 MBq, which is below 30 MBq, so the time is in [[between]]")),
            Part("(c)", "A student says: <em>'After 10 half-lives all of the iodine-131 has decayed and the patient is no longer radioactive.'</em><br>Evaluate this statement. Use a calculation in your answer.", 3,
                M("10 half-lives = 80 days; activity = 4.0 × 10<sup>8</sup> ÷ 2<sup>10</sup> = 4.0 × 10<sup>8</sup> ÷ 1024"),
                M("= [[3.9 × 10<sup>5</sup> Bq]] (0.39 MBq), so there is still activity", "allow 390 000 Bq"),
                M("The activity halves each half-life and [[never]] reaches exactly zero / decay is random, so the statement is wrong", "accept 'it becomes very low, so the statement is only approximately true' for this mark only if a calculation is given")),
            Part("(d)", "Explain the role of the beta particles and the role of the gamma rays when iodine-131 is used in this way.", 3,
                M("Beta particles are absorbed within a short distance, inside the thyroid"),
                M("They ionise and [[kill]] (damage) the cancer cells in the thyroid with little effect on other organs"),
                M("Gamma rays [[pass out]] of the body because they are very penetrating"),
                M("So they can be detected outside (e.g. by a gamma camera) to check where the iodine is / monitor the treatment")
            ).Lead("Any three from:"),
            Part("(e)", "After the treatment, the patient is told to use a separate toilet and to avoid close contact with young children for a few days.<br>Explain these instructions using the ideas of contamination and irradiation.", 2,
                M("Body fluids (urine, sweat, saliva) contain iodine-131, so others could be [[contaminated]] by using the same toilet"),
                M("Gamma rays from the patient's body could [[irradiate]] people nearby; staying further away reduces their dose (children's cells are more sensitive)"))
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- VeryHard (Paper 2) – 12 marks
        Q(2, "Irradiating seeds", "Plant breeders sometimes expose seeds to gamma rays. The radiation causes mutations, and a few of these may produce useful new plant varieties. However, too much radiation stops seeds from germinating (starting to grow).",
            Part("(a)", "Plan an investigation into how the time that seeds are exposed to a gamma source affects the percentage of seeds that germinate.<br>You should include safety precautions in your plan.", 6,
                M("Use several batches of the [[same type]] of seed, with the [[same number]] of seeds in each batch (e.g. 50)"),
                M("Expose each batch to the gamma source for a different time (e.g. 0, 10, 20, 40, 80 minutes)"),
                M("Keep the [[distance]] from the source and the source itself the same for every batch"),
                M("Include a [[control]] batch that is not exposed (0 minutes)"),
                M("Grow all batches in the same conditions (same temperature, water, light, soil)"),
                M("After a fixed time (e.g. 7 days), count the seeds that have germinated and calculate the [[percentage]]"),
                M("Repeat with more batches and calculate a mean for each exposure time"),
                M("Safety: handle the source with [[tongs]] / remotely, keep it in a lead-lined container when not in use, and keep exposure time and distance for people to a minimum")
            ).Lead("Any six from:").Tip("A good plan names the independent, dependent and control variables, then gives safety."),
            Part("(b)", "Explain why exposing a seed to gamma rays can stop it from germinating.", 2,
                M("Gamma rays [[ionise]] atoms in the cells of the seed"),
                M("This damages or kills cells / damages [[DNA]] so the cells cannot divide and grow")),
            Part("(c)", "The table shows one set of results. There were 50 seeds in each batch.<br><table><tr><th>exposure time in minutes</th><td>0</td><td>10</td><td>20</td><td>40</td><td>80</td></tr><tr><th>percentage of seeds that germinated</th><td>92</td><td>90</td><td>81</td><td>55</td><td>12</td></tr></table>A student concludes: <em>'Any exposure to gamma rays reduces germination.'</em><br>Evaluate this conclusion.", 3,
                M("The difference between 0 and 10 minutes is only 2%, which is just [[one seed]] out of 50"),
                M("This is likely to be due to [[chance]] / natural variation, so the data do not show that a small exposure has any effect"),
                M("From 20 minutes onwards there is a clear decrease, so larger exposures do reduce germination"),
                M("Only one set of results / one type of seed, so the experiment should be [[repeated]] before drawing a firm conclusion")
            ).Lead("Any three from:"),
            Part("(d)", "A shopper worries that food grown from these seeds will be radioactive.<br>Explain why this is not the case.", 1,
                M("The seeds were [[irradiated]], not contaminated – no radioactive material was put into them, so they do not become radioactive"))
        ).Lv(VeryHard),
    ];
}
