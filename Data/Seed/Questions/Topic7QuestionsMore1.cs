using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic7QuestionsMore1
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Inside a lithium atom", "The diagram shows a model of an atom of lithium. The particles are labelled A, B and C.",
            Part("(a)", "Name the particles labelled A, B and C.", 2,
                M("A is a [[proton]] and B is a [[neutron]]", "both needed for this mark"),
                M("C is an [[electron]]"))
                .Tip("Protons are positive (+), neutrons have no charge, and the tiny electrons orbit outside the nucleus."),
            Mcq("(b)", "What is the charge on particle B?",
                ["−1", "0", "+1", "+2"], 'B',
                "B is a neutron, which has no charge (0). −1 is the relative charge of an electron, +1 is the charge of a proton and +2 is the charge of an alpha particle."),
            Part("(c)", "Use the diagram to give the atomic (proton) number and the mass (nucleon) number of this atom.", 2,
                M("Atomic number = [[3]]", "the number of protons"),
                M("Mass number = [[7]]", "protons + neutrons = 3 + 4")),
            Part("(d)", "Another atom of lithium has a mass number of 6.<br>State what is meant by the word <strong>isotope</strong>.", 1,
                M("Atoms (of the same element) with the same number of [[protons]] but a different number of [[neutrons]]", "allow 'same atomic number, different mass number'; both ideas needed"))
        ).Img("t7-atom-model").Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Alpha, beta and gamma facts", "Unstable nuclei can give out three main types of ionising radiation: alpha (α), beta (β<sup>−</sup>) and gamma (γ).",
            Mcq("(a)", "Which type of radiation is the most strongly ionising?",
                ["alpha", "beta", "gamma", "all three are the same"], 'A',
                "Alpha particles are large and have a +2 charge, so they ionise atoms very strongly (and so lose their energy quickly). Beta is moderately ionising and gamma is only weakly ionising."),
            Mcq("(b)", "Which type of radiation is stopped by a sheet of paper?",
                ["alpha only", "beta only", "alpha and beta", "gamma only"], 'A',
                "Only alpha is stopped by paper (or a few cm of air). Beta needs a few mm of aluminium, and gamma is only reduced by thick lead or concrete."),
            Part("(c)", "State what a beta (β<sup>−</sup>) particle is.", 1,
                M("A fast-moving [[electron]] (emitted from the nucleus)", "do not accept 'an electron from the shell / orbit'")),
            Part("(d)", "Name a material that can greatly reduce the intensity of gamma radiation.", 1,
                M("(Several cm of) [[lead]]", "allow (thick) concrete; do not accept aluminium or paper")),
            Part("(e)", "Radioactive decay is a <strong>random</strong> process.<br>State what is meant by random in this context.", 1,
                M("You [[cannot predict]] which nucleus will decay next or when it will decay", "allow 'decays cannot be predicted'")),
            Mcq("(f)", "What is the unit of the activity of a radioactive source?",
                ["becquerel (Bq)", "hertz (Hz)", "joule (J)", "watt (W)"], 'A',
                "Activity is measured in becquerels: 1 Bq is one decay per second. Hertz is the unit of frequency, joule of energy and watt of power.")
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Sources of background radiation", "The pie chart shows the sources of the background radiation received by people living in one country.",
            Mcq("(a)", "Which source gives the largest share of background radiation in this country?",
                ["cosmic rays", "food and drink", "medical", "radon gas"], 'D',
                "Radon gas is 50% – half of the pie chart. Cosmic rays are 10%, food and drink 11% and medical 14%."),
            Calc("(b)", "Cosmic rays, radon gas, food and drink, and the ground and buildings are all <strong>natural</strong> sources.<br>Calculate the percentage of background radiation that comes from natural sources.", 2, "%",
                M("Adds the natural sources: 50 + 14 + 11 + 10"),
                M("Evaluation: [[85 %]]", "allow full credit for 100 − 14 − 1 = 85%")),
            Part("(c)", "Airline pilots receive a larger dose of background radiation than most people.<br>Explain why.", 2,
                M("Pilots spend a lot of time at high altitude, where they receive more [[cosmic rays]]", "allow 'radiation from space'"),
                M("There is less [[atmosphere]] above them to absorb the radiation"))
                .Tip("Name the source (cosmic rays) AND say why it is bigger up high."),
            Part("(d)", "Give one example of a man-made source of background radiation.", 1,
                M("Medical [[X-rays]] / radiotherapy / medical tracers"),
                M("Fallout from nuclear weapons tests or accidents"),
                M("Waste from nuclear power stations / the nuclear industry")
            ).Lead("Any one from:")
        ).Img("t7-background-pie").Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Detecting ionising radiation", "Workers in a hospital nuclear medicine department wear a badge to monitor how much radiation they receive.",
            Part("(a)", "Name <strong>two</strong> types of detector that can detect ionising radiation.", 2,
                M("[[Photographic film]]", "allow film badge"),
                M("[[Geiger–Müller]] tube / Geiger counter", "allow GM tube; ignore spelling")),
            Part("(b)", "The badge contains a piece of photographic film.<br>Describe how the film shows that a worker has received more radiation.", 1,
                M("The film becomes [[darker]] (more fogged/exposed) when more radiation reaches it")),
            Mcq("(c)", "Which of these is equal to an activity of 1 becquerel?",
                ["one decay per second", "one decay per minute", "one count per hour", "one joule per second"], 'A',
                "1 Bq means one nucleus decays every second. Per minute and per hour are the wrong time units, and one joule per second is one watt (power)."),
            Calc("(d)", "A Geiger–Müller tube connected to a counter records 1440 counts in 4.0 minutes.<br>Calculate the average count rate in counts per second.", 2, "counts per second",
                M("Unit conversion: 4.0 minutes = 240 s", "allow 1440 ÷ 4 = 360 counts per minute"),
                M("Evaluation: 1440 ÷ 240 = [[6.0]] counts per second", "allow 6; 360 counts/min with no conversion scores 1 mark"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- Medium (Paper 1) – 8 marks
        Q(1, "Balancing nuclear equations", "Nuclei can become more stable by emitting alpha, beta, gamma or neutron radiation.\n\nIn every nuclear equation the total mass (nucleon) number and the total atomic (proton) number must be the same on both sides.",
            Part("(a)", "Radium-226 decays by alpha emission to form radon (Rn).<br><sup>226</sup><sub>88</sub>Ra → <sup>A</sup><sub>Z</sub>Rn + <sup>4</sup><sub>2</sub>He<br>Determine the values of A and Z.", 2,
                M("A = [[222]]", "226 − 4"),
                M("Z = [[86]]", "88 − 2")),
            Part("(b)", "Strontium-90 (<sup>90</sup><sub>38</sub>Sr) decays by beta (β<sup>−</sup>) emission to form yttrium (Y).<br>Write the nuclear equation for this decay.", 2,
                M("Correct beta particle: <sup>0</sup><sub>−1</sub>e or <sup>0</sup><sub>−1</sub>β on the right-hand side"),
                M("Yttrium written as <sup>90</sup><sub>39</sub>Y","the mass number stays at 90 and the atomic number rises by 1"))
                .Tip("In beta decay a neutron turns into a proton, so Z goes UP by 1 and A stays the same."),
            Part("(c)", "Some nuclei emit a gamma ray after an alpha or beta decay.<br>State the effect of gamma emission on the mass number and the atomic number of a nucleus.", 1,
                M("[[Neither]] changes / both stay the same", "gamma is an electromagnetic wave with no mass and no charge")),
            Part("(d)", "Beryllium-13 (<sup>13</sup><sub>4</sub>Be) is very unstable and emits a neutron.<br>Describe the effect of this neutron emission on the nucleus. Write down the symbol of the new nucleus.", 2,
                M("The mass number [[decreases by 1]] and the atomic number does [[not change]]"),
                M("New nucleus is <sup>12</sup><sub>4</sub>Be (an isotope of the same element, beryllium)", "allow 'Be-12'")),
            Mcq("(e)", "Which type of emission does <strong>not</strong> change the element?",
                ["alpha", "beta", "neutron", "both alpha and beta"], 'C',
                "The element is fixed by the proton number. Neutron emission leaves the proton number the same, so the element is unchanged (only the isotope changes). Alpha lowers Z by 2 and beta raises Z by 1, so both change the element.")
        ).Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 1) – 8 marks
        Q(1, "Measuring a half-life in the lab", "A student uses the apparatus shown to measure the half-life of a short-lived radioactive isotope.\n\nBefore starting, the student measures the background count rate. It is 30 counts per minute.\n\nThe table shows the student's results.\n\n<table><tr><th>time in s</th><th>measured count rate in counts per minute</th><th>corrected count rate in counts per minute</th></tr><tr><td>0</td><td>830</td><td>800</td></tr><tr><td>60</td><td>430</td><td></td></tr><tr><td>120</td><td>230</td><td></td></tr><tr><td>180</td><td>130</td><td></td></tr><tr><td>240</td><td>80</td><td></td></tr></table>",
            Part("(a)", "Explain why the student needs to measure the background count rate.", 1,
                M("The GM tube also detects [[background]] radiation, so it must be subtracted to find the count rate from the source alone")),
            Part("(b)", "Complete the corrected count rate column of the table.", 2,
                M("Subtracts 30 from each measured value"),
                M("All four correct: [[400, 200, 100, 50]]")),
            Calc("(c)", "Use your corrected values to determine the half-life of the isotope.<br>Give your answer in minutes.", 2, "minutes",
                M("Corrected count rate halves every 60 s (e.g. 800 → 400 in 60 s)", "ECF from (b)"),
                M("Half-life = 60 s = [[1.0 minute]]", "allow 1 minute; 60 s with no conversion scores 1 mark")),
            Part("(d)", "Describe how the student should measure the background count rate.", 2,
                M("[[Remove]] the radioactive source (put it away / far from the GM tube)"),
                M("Record the count over a [[long time]] (e.g. 10 minutes)"),
                M("Divide the total count by the time to find the count per minute / repeat and take a mean")
            ).Lead("Any two from:"),
            Part("(e)", "Even with the source in a fixed position, the count rate goes up and down slightly from second to second.<br>Explain why.", 1,
                M("Radioactive decay is [[random]], so the number of decays in each second varies"))
        ).Img("t7-halflife-practical").Lv(Medium),

        // ---------------------------------------------------------------- Hard (Paper 1) – 10 marks
        Q(1, "Storing radioactive waste", "Nuclear power stations and hospitals produce radioactive waste.\n\nHigh-level waste, such as used fuel, contains isotopes with very long half-lives. One plan is to store it deep underground, as shown in the diagram.",
            Part("(a)", "Explain why high-level waste is still dangerous thousands of years after it is produced.", 2,
                M("It contains isotopes with very [[long half-lives]]"),
                M("So the [[activity]] stays high / it keeps emitting ionising radiation for thousands of years"))
                .Tip("Link the long half-life to the activity falling only very slowly."),
            Calc("(b)", "Plutonium-239 in the waste has a half-life of 24 000 years.<br>Calculate how long it takes for the activity of the plutonium-239 to fall to <sup>1</sup>/<sub>16</sub> of its starting value.", 2, "years",
                M("1/16 = (1/2)<sup>4</sup>, so [[4]] half-lives"),
                M("Time = 4 × 24 000 = [[96 000 years]]", "allow 9.6 × 10<sup>4</sup> years; allow full credit for correct answer with no working")),
            Part("(c)", "Discuss the problems of disposing of radioactive waste, and explain how the risks to people and the environment can be reduced.", 6,
                M("The waste stays radioactive for [[thousands of years]], so it must be stored safely for a very long time"),
                M("Containers could [[corrode]] or leak over this time"),
                M("Radioactive material could get into [[groundwater]] / water supplies / the food chain and contaminate people"),
                M("Earthquakes or movement of the rock could damage the store over such a long time"),
                M("Future generations may not know the site is dangerous / waste could be stolen and misused"),
                M("High-level waste is hot, so it is first stored under water to cool"),
                M("Waste is sealed in [[glass]] (vitrified) and then in steel or concrete containers"),
                M("Stored [[deep underground]] in geologically [[stable]] rock, surrounded by clay to stop water getting in"),
                M("The site is monitored / guarded and kept well away from where people live"),
                M("Low-level waste (e.g. gloves, clothing) is sealed and buried in shallow landfill sites")
            ).Lead("Any six from:").Tip("For a 'discuss' question give BOTH the problems AND the ways the risks are reduced.")
        ).Img("t7-waste-store").Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 2) – 9 marks
        Q(2, "Finding a leak in a water pipe", "A water company thinks an underground pipe is leaking. Engineers add a radioactive tracer to the water flowing in the pipe.\n\nAfter the tracer has passed along the pipe, they move a Geiger–Müller tube along the ground above it.\n\nThe table shows four isotopes the engineers could use.\n\n<table><tr><th>isotope</th><th>radiation emitted</th><th>half-life</th></tr><tr><td>A</td><td>alpha</td><td>6 hours</td></tr><tr><td>B</td><td>beta</td><td>8 days</td></tr><tr><td>C</td><td>gamma</td><td>6 hours</td></tr><tr><td>D</td><td>gamma</td><td>30 years</td></tr></table>",
            Part("(a)", "Explain which isotope, A, B, C or D, is the most suitable tracer.", 3,
                M("Isotope [[C]]", "no further marks if the wrong isotope is chosen"),
                M("[[Gamma]] can pass through the soil to reach the detector at the surface; alpha and beta would be absorbed by the soil/pipe"),
                M("The [[short half-life]] means the water does not stay radioactive for long", "allow 'D would stay radioactive in the water supply for many years'"),
                M("6 hours is long enough to carry out the test")
            ).Lead("Any three from:"),
            Part("(b)", "The table shows the count rates measured along the pipe. The background count rate is 1.2 counts per second.<br><table><tr><th>distance in m</th><td>0</td><td>10</td><td>20</td><td>30</td><td>40</td><td>50</td></tr><tr><th>count rate in counts per second</th><td>1.3</td><td>1.1</td><td>1.4</td><td>9.6</td><td>1.3</td><td>1.2</td></tr></table>State where the leak is. Explain your answer.", 2,
                M("At (about) [[30 m]]"),
                M("The count rate there is much [[higher than background]], because tracer has leaked out and collected in the soil", "other readings are just background (random variation)")),
            Calc("(c)", "The activity of the tracer is 8.0 MBq when it is added to the water.<br>Calculate its activity 2 days later.", 3, "Bq",
                M("Unit conversion: 2 days = 48 hours, so 48 ÷ 6 = [[8]] half-lives"),
                M("Activity = 8.0 × 10<sup>6</sup> ÷ 2<sup>8</sup> = 8.0 × 10<sup>6</sup> ÷ 256"),
                M("Evaluation: [[3.1 × 10<sup>4</sup> Bq]]", "allow 31 250 Bq or 0.031 MBq; −1 if MBq is not converted and unit given as Bq"))
                .Tip("Change the time into the same unit as the half-life first."),
            Part("(d)", "Some water containing tracer soaks into the soil at the leak.<br>State whether the soil is irradiated or contaminated.", 1,
                M("[[Contaminated]] – the radioactive material is now in the soil", "do not accept irradiated"))
        ).Img("t7-tracer-pipe").Lv(Hard),

        // ---------------------------------------------------------------- VeryHard (Paper 1) – 12 marks
        Q(1, "A thorium decay chain", "Thorium-232 (<sup>232</sup><sub>90</sub>Th) decays through a series of alpha and beta decays, called a decay chain.\n\nThe graph shows the first part of the chain. Each nucleus is plotted using its proton number Z and its neutron number N.\n\nP is thorium-232.",
            Mcq("(a)", "Which nucleus on the graph has the largest number of neutrons?",
                ["P", "Q", "R", "S"], 'A',
                "P has N = 142, which is the highest point on the graph. Q has 140, R has 139 and S has 138."),
            Part("(b)", "Use the graph to identify the type of decay shown by the arrow P → Q and by the arrow Q → R. Explain your answers.", 2,
                M("P → Q is [[alpha]]: Z falls by 2 and N falls by 2 (2 protons and 2 neutrons are lost)"),
                M("Q → R is [[beta]]: Z rises by 1 and N falls by 1 (a neutron changes into a proton)"))
                .Tip("Read the change in BOTH Z and N for each arrow before deciding."),
            Part("(c)", "Write the nuclear equation for the decay P → Q. Q is radium (Ra).", 2,
                M("<sup>232</sup><sub>90</sub>Th → <sup>228</sup><sub>88</sub>Ra …", "mass number 228 and atomic number 88 both needed"),
                M("… + <sup>4</sup><sub>2</sub>He (or <sup>4</sup><sub>2</sub>α)")),
            Part("(d)", "P and S are both isotopes of thorium.<br>Explain how the graph shows this.", 2,
                M("P and S have the same proton number, Z = [[90]], so they are the same element"),
                M("They have different neutron numbers (142 and 138), so different [[mass numbers]] (232 and 228)")),
            Part("(e)", "T then emits a gamma ray. Describe how the point for the nucleus would move on the graph.", 1,
                M("It would [[not move]] – gamma emission changes neither Z nor N")),
            Part("(f)", "Describe the arrow that would represent the emission of a single neutron.", 1,
                M("A [[vertical]] arrow pointing down by one square: N decreases by 1 and Z stays the same")),
            Calc("(g)", "The chain ends at stable lead-208 (<sup>208</sup><sub>82</sub>Pb).<br>Calculate how many alpha decays and how many beta decays happen in the whole chain from <sup>232</sup><sub>90</sub>Th to <sup>208</sup><sub>82</sub>Pb.", 3, null,
                M("Mass number falls by 232 − 208 = 24; only alpha decay changes A, so 24 ÷ 4 = [[6 alpha]] decays"),
                M("6 alpha decays reduce Z by 12, from 90 to 78"),
                M("Z must rise from 78 to 82, so there are [[4 beta]] decays"))
                .Tip("Use the mass number first – beta and gamma do not change it.")
        ).Img("t7-decay-chain").Lv(VeryHard),

        // ---------------------------------------------------------------- VeryHard (Paper 2) – 12 marks
        Q(2, "Radon gas in homes", "Radon-222 is a radioactive gas that seeps out of some rocks, such as granite, into houses. It decays by emitting alpha particles and has a half-life of 3.8 days.\n\nThe concentration of radon in a room is measured in becquerels per cubic metre (Bq/m<sup>3</sup>).",
            Part("(a)", "Radon (<sup>222</sup><sub>86</sub>Rn) decays by alpha emission to form polonium (Po).<br>Write the nuclear equation for this decay.", 2,
                M("<sup>218</sup><sub>84</sub>Po on the right-hand side", "both numbers needed"),
                M("<sup>4</sup><sub>2</sub>He (or <sup>4</sup><sub>2</sub>α) on the right-hand side")),
            Calc("(b)", "A bedroom measures 5.0 m × 4.0 m × 2.5 m. The radon concentration in the room is 200 Bq/m<sup>3</sup>.<br>Calculate the number of radon nuclei that decay in the room in one hour.", 3, null,
                M("Volume = 5.0 × 4.0 × 2.5 = 50 m<sup>3</sup>"),
                M("Activity = 200 × 50 = 10 000 Bq (decays per second)"),
                M("Decays in 1 hour = 10 000 × 3600 = [[3.6 × 10<sup>7</sup>]]", "allow 36 000 000; ECF from earlier steps"))
                .Tip("1 Bq = 1 decay per SECOND, so convert the hour to seconds."),
            Part("(c)", "Alpha particles cannot pass through skin.<br>Explain why radon gas is still a serious health risk.", 3,
                M("Radon is a gas, so it is [[breathed in]] and the lungs become contaminated"),
                M("Alpha particles are then emitted [[inside]] the body, right next to living cells"),
                M("Alpha is very strongly [[ionising]], so it damages cells / DNA in the lungs"),
                M("This can cause [[mutations]] which may lead to (lung) cancer")
            ).Lead("Any three from:"),
            Part("(d)", "A newspaper claims: <em>'Every house in Region X has a dangerous level of radon.'</em><br>The table shows the results of a survey.<br><table><tr><th>region</th><th>main rock</th><th>number of houses tested</th><th>mean radon level in Bq/m<sup>3</sup></th><th>range in Bq/m<sup>3</sup></th></tr><tr><td>X</td><td>granite</td><td>5</td><td>310</td><td>40 – 1100</td></tr><tr><td>Y</td><td>clay</td><td>200</td><td>45</td><td>10 – 120</td></tr></table>Evaluate the newspaper's claim using the data.", 3,
                M("Supports: the [[mean]] level in Region X (310) is much higher than in Region Y (45), which fits granite releasing radon"),
                M("Against: the [[range]] shows some houses in X are low (40 Bq/m<sup>3</sup>), so not every house is high"),
                M("Only [[5 houses]] were tested in X, so the sample is too small to be reliable / representative"),
                M("Radon levels also depend on other factors such as ventilation or how the house is built"),
                M("Conclusion: the claim is not justified for every house – the mean is high but individual houses vary")
            ).Lead("Any three from:").Tip("In an 'evaluate' answer give evidence for AND against, then a judgement."),
            Part("(e)", "Suggest one way of reducing the radon level in a house.", 1,
                M("Improve [[ventilation]] (e.g. open windows, fans, under-floor vents)"),
                M("Seal the floor / fit a radon-proof membrane"),
                M("Use a pump (radon sump) to remove gas from under the house")
            ).Lead("Any one from:")
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- VeryHard (Paper 1) – 12 marks
        Q(1, "Building a fusion reactor", "Scientists are trying to build power stations that use nuclear fusion, the same process that powers the Sun.\n\nOne possible reaction joins a nucleus of deuterium (<sup>2</sup><sub>1</sub>H) with a nucleus of tritium (<sup>3</sup><sub>1</sub>H):\n\n<sup>2</sup><sub>1</sub>H + <sup>3</sup><sub>1</sub>H → <sup>4</sup><sub>2</sub>He + X",
            Part("(a)", "Identify particle X. Show how you used the equation.", 2,
                M("Mass number of X = (2 + 3) − 4 = 1 and atomic number of X = (1 + 1) − 2 = 0"),
                M("X is a [[neutron]] (<sup>1</sup><sub>0</sub>n)", "allow neutron without working for 1 mark only")),
            Part("(b)", "The total mass of the helium nucleus and particle X is slightly <strong>less</strong> than the total mass of the deuterium and tritium nuclei.<br>State what has happened to this 'missing' mass.", 1,
                M("It has been converted into (released as) [[energy]]", "allow 'kinetic energy of the products'")),
            Part("(c)", "Explain the differences between nuclear fission and nuclear fusion, and explain why it is much harder to build a fusion power station than a fission power station.", 6,
                M("Fission: a [[large]] (heavy) nucleus such as U-235 [[splits]] into two smaller nuclei"),
                M("Fusion: two [[small]] (light) nuclei [[join]] to form a larger nucleus"),
                M("Fission is started when a nucleus absorbs a (slow) [[neutron]]; neutrons are uncharged so they are not repelled"),
                M("Fission products are radioactive, whereas the helium made by fusion is not"),
                M("In fusion, both nuclei are [[positive]], so they repel each other (electrostatic repulsion)"),
                M("A very high [[temperature]] (millions of °C) is needed so the nuclei move fast enough to get close and fuse"),
                M("A very high [[pressure]] / density is needed so that collisions happen often enough"),
                M("No solid container can hold material at such temperatures; it must be held away from the walls (e.g. by magnetic fields)"),
                M("At the moment more energy is needed to heat the fuel than is released by fusion")
            ).Lead("Any six from:").Tip("Make sure you write about BOTH parts: the differences AND why fusion is harder."),
            Part("(d)", "In a main-sequence star like the Sun, fusion has been happening steadily for billions of years.<br>Explain why the star stays the same size during this stage.", 2,
                M("The inward force of [[gravity]] (pulling the star's material together)…"),
                M("…is [[balanced]] by the outward pressure caused by the energy released by fusion", "allow 'outward force due to thermal / radiation pressure'")),
            Part("(e)", "In one fusion reactor design, the hot charged nuclei are held in place by strong magnetic fields.<br>Suggest why particle X is <strong>not</strong> held in place by the magnetic fields.", 1,
                M("X (a neutron) is [[uncharged]], so there is no magnetic force on it", "allow 'has no charge'"))
        ).Lv(VeryHard),
    ];
}
