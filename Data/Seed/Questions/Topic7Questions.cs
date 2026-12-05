using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic7Questions
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Q1 (Paper 1) – 12 marks
        Q(1, "Carbon isotopes and radiation", "Carbon has two common isotopes, <sup>12</sup><sub>6</sub>C and <sup>14</sup><sub>6</sub>C. Carbon-14 is radioactive.",
            Mcq("(a)(i)", "How many neutrons are in a nucleus of <sup>14</sup><sub>6</sub>C?",
                ["6", "8", "14", "20"], 'B',
                "Number of neutrons = mass (nucleon) number − atomic (proton) number = 14 − 6 = 8. 6 is the number of protons, 14 is the total number of nucleons, and 20 wrongly adds the two numbers."),
            Part("(a)(ii)", "Explain why <sup>12</sup><sub>6</sub>C and <sup>14</sup><sub>6</sub>C are isotopes of the same element.", 2,
                M("They have the same number of [[protons]] / the same atomic number (6)", "allow 'same proton number'"),
                M("They have different numbers of [[neutrons]] / different mass numbers", "allow '6 and 8 neutrons'")),
            Part("(b)", "Carbon-14 decays by emitting a beta (β<sup>−</sup>) particle to form an isotope of nitrogen (N).<br>The nuclear equation is<br><sup>14</sup><sub>6</sub>C → <sup>A</sup><sub>Z</sub>N + <sup>0</sup><sub>−1</sub>β<br>Determine the values of A and Z.", 2,
                M("A = [[14]] (the mass number does not change)"),
                M("Z = [[7]] (the atomic number increases by 1)", "allow 6 + 1"))
                .Tip("Check that the mass numbers AND the charges (atomic numbers) balance on both sides."),
            Part("(c)", "Describe the nature of an alpha particle and of a gamma ray.", 2,
                M("Alpha particle: a [[helium nucleus]] / 2 protons and 2 neutrons", "allow <sup>4</sup><sub>2</sub>He; do not accept 'helium atom'"),
                M("Gamma ray: an [[electromagnetic]] wave / high-frequency electromagnetic radiation", "do not accept 'particle' alone")),
            Part("(d)", "A teacher has a radioactive source that may emit alpha, beta and gamma radiation.\n\nDescribe how the teacher could use the apparatus shown, together with sheets of paper, aluminium and lead, to find out which types of radiation the source emits.", 5,
                M("Measure the [[background]] count rate with the source removed"),
                M("Measure the count rate with [[no absorber]] between the source and the GM tube"),
                M("Place paper, then a few mm of aluminium, then a few cm of lead between the source and the tube in turn, and measure the count rate each time"),
                M("Keep the [[distance]] between the source and the GM tube the same", "allow 'source close to the tube (a few cm) so that alpha can reach it'"),
                M("Count for a fixed time (e.g. 1 minute), repeat and take averages, and subtract the background count"),
                M("If the count rate falls a lot when paper is added, [[alpha]] is emitted"),
                M("If the count rate falls further when aluminium is added, [[beta]] is emitted"),
                M("If the count rate is still above background with aluminium (and is only reduced by lead), [[gamma]] is emitted"),
                M("Safety: handle the source with tongs and keep it pointed away from people")
            ).Lead("Any five from:").Img("t7-penetration-setup").Tip("Compare each count rate with the background count, not with zero.")
        ).Lv(Medium),

        // ---------------------------------------------------------------- Q2 (Paper 1) – 12 marks
        Q(1, "A medical tracer", "Technetium-99m is a radioactive isotope used as a medical tracer. It emits gamma rays.\n\nA doctor injects a sample of technetium-99m into a patient. A gamma camera outside the body detects the radiation and produces an image of an organ.\n\nThe graph shows how the activity of the sample changes with time.",
            Mcq("(a)", "Which of these can be used to detect ionising radiation?",
                ["an ammeter", "a Geiger–Müller tube", "a thermistor", "a microphone"], 'B',
                "A Geiger–Müller tube (or photographic film) detects ionising radiation. An ammeter measures current, a thermistor's resistance depends on temperature, and a microphone detects sound."),
            Part("(b)", "State what is meant by the term <strong>half-life</strong>.", 1,
                M("The time taken for [[half]] the undecayed nuclei in a sample to decay", "allow 'the time taken for the activity / count rate to halve'; do not accept 'half the time it takes to decay'")),
            Calc("(c)", "Use the graph to determine the half-life of technetium-99m.<br>Show how you used the graph.", 2, "hours",
                M("Reads a pair of values where the activity halves, e.g. 800 kBq at 0 h and 400 kBq at 6 h", "allow any correct pair, e.g. 400 kBq to 200 kBq"),
                M("Half-life = [[6.0 hours]]", "allow 5.8 to 6.2 hours")),
            Calc("(d)", "Calculate the activity of the sample 48 hours after the start of the graph.", 2, "kBq",
                M("Number of half-lives = 48 ÷ 6 = 8", "ECF from (c)"),
                M("Activity = 800 ÷ 2<sup>8</sup> = [[3.1 kBq]]", "allow 3.125 kBq or 3 kBq; allow full credit for correct answer with no working"))
                .Tip("Count the half-lives first, then halve the activity that many times."),
            Part("(e)", "Explain why a gamma emitter with a short half-life is suitable for use as a medical tracer.", 3,
                M("Gamma is very [[penetrating]], so it passes out of the body and can be detected by the camera", "allow 'alpha would be absorbed inside the body'"),
                M("Gamma is only weakly ionising, so it causes less damage to cells"),
                M("A short half-life means the activity falls quickly, so the patient is exposed to radiation for a [[short time]]"),
                M("The half-life is long enough for the scan to be completed")
            ).Lead("Any three from:"),
            Part("(f)", "After the injection the patient is contaminated, but the doctor standing nearby is only irradiated.<br>Describe the difference between contamination and irradiation.", 2,
                M("Contamination: radioactive material gets [[onto or inside]] a person or object"),
                M("Irradiation: a person or object is exposed to radiation from a source [[outside]] it, and does not become radioactive")),
            Part("(g)", "The gamma camera also detects background radiation.<br>Give one natural source of background radiation.", 1,
                M("[[Cosmic rays]] (from space / the Sun)"),
                M("[[Radon]] gas (from rocks and soil)"),
                M("[[Rocks]] such as granite / building materials"),
                M("[[Food and drink]] / our own bodies", "do not accept man-made sources such as X-rays or nuclear power")
            ).Lead("Any one from:")
        ).Img("t7-decay-curve").Lv(Medium),

        // ---------------------------------------------------------------- Q3 (Paper 2) – 12 marks
        Q(2, "Nuclear power and the Sun", "Nuclear reactions such as fission and fusion release energy.\n\nIn a nuclear power station, energy is released by the fission of uranium-235.",
            Mcq("(a)", "Which particle must be absorbed by a uranium-235 nucleus to start fission in a reactor?",
                ["an alpha particle", "an electron", "a neutron", "a proton"], 'C',
                "A slow-moving neutron is absorbed by the U-235 nucleus, which makes it unstable so it splits. Neutrons are uncharged so they are not repelled by the nucleus; alpha particles and protons are repelled, and electrons do not cause fission."),
            Part("(b)", "Describe what happens when a uranium-235 nucleus undergoes fission, and how this can lead to a chain reaction.", 3,
                M("The nucleus splits into [[two]] smaller (radioactive) daughter nuclei"),
                M("Two or three [[neutrons]] are released"),
                M("Energy is released as [[kinetic energy]] of the fission products"),
                M("The released neutrons are absorbed by [[other]] U-235 nuclei, causing more fissions – a chain reaction")
            ).Lead("Any three from:"),
            Part("(c)", "The diagram shows a simplified nuclear reactor.\n\nExplain how the moderator, the control rods and the shielding allow the reactor to work safely and at a steady rate.", 5,
                M("The moderator [[slows down]] the neutrons", "allow 'neutrons lose kinetic energy when they collide with nuclei in the moderator'"),
                M("Slow neutrons are [[more likely]] to be absorbed by U-235 nuclei and cause fission"),
                M("The control rods [[absorb]] neutrons", "allow 'control rods are made of boron'"),
                M("Lowering the control rods further absorbs more neutrons, which slows down or stops the reaction"),
                M("The rods are adjusted so that on average [[one]] neutron from each fission causes another fission, giving a steady rate"),
                M("The thick concrete shielding [[absorbs]] the radiation (gamma rays and neutrons) escaping from the core"),
                M("This protects workers and the public from ionising radiation")
            ).Lead("Any five from:").Img("t7-reactor").Tip("Moderators SLOW neutrons; control rods ABSORB neutrons – don't mix them up."),
            Mcq("(d)(i)", "Stars such as the Sun release energy by nuclear fusion.<br>Which statement describes nuclear fusion?",
                ["a large nucleus splits into two smaller nuclei", "two small nuclei join to form a larger nucleus", "a nucleus emits an alpha particle", "a nucleus absorbs a neutron and emits a gamma ray"], 'B',
                "Fusion is the joining of small nuclei to make a larger nucleus; some mass is lost and energy is released. A describes fission, C is alpha decay, and D is not fusion."),
            Part("(d)(ii)", "Explain why nuclear fusion does not happen at low temperatures and pressures.", 2,
                M("Nuclei are positively charged, so they [[repel]] each other (electrostatic repulsion)"),
                M("At low temperatures nuclei do not move [[fast]] enough (do not have enough kinetic energy) to get close enough to fuse"),
                M("At low pressures nuclei are far apart, so collisions are too rare")
            ).Lead("Any two from:")
        ).Lv(Hard),
    ];
}
