using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic2QuestionsMore2
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Easy – balloon and hair (2.22P, 2.24P, 2.25P)
        Q(2, "Balloon rubbed on hair",
            "A student rubs a balloon on her hair. The balloon becomes negatively charged.",
            Mcq("(a)", "Which two materials are both electrical insulators?",
                ["copper and polythene", "rubber and polythene", "aluminium and rubber", "steel and copper"], 'B',
                "Rubber and polythene are both insulators. Copper, aluminium and steel are metals, so they are conductors."),
            Part("(b)", "Explain why the student's hair becomes positively charged.", 2,
                M("[[Electrons]] are transferred from the hair to the balloon", "reject any mention of positive charges / protons moving"),
                M("The hair has [[lost electrons]], so it has more protons than electrons")),
            Part("(c)", "After rubbing, the hairs on her head stand up and move apart.<br>Explain why.", 2,
                M("Each hair has the [[same]] (positive) charge"),
                M("[[Like charges repel]]", "allow 'the hairs repel each other'")),
            Part("(d)", "The student holds the balloon near her hair.<br>State what happens to the hair. Give a reason.", 1,
                M("The hair is attracted to the balloon because [[unlike charges attract]]", "both the effect and the reason are needed"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy – LED fuse tester, d.c., electrons (2.6, 2.12, 2.16)
        Q(1, "Testing a fuse with an LED",
            "The diagram shows a circuit used to test fuses. A fuse is connected between terminals X and Y.",
            Part("(a)", "The LED shows whether there is a current in the circuit.<br>Name one other component that could be used instead to show that there is a current.", 1,
                M("(filament) [[lamp]]", "allow bulb; allow ammeter")),
            Part("(b)", "A fuse is connected between X and Y, but the LED does not light.<br>Explain what this shows about the fuse.", 2,
                M("The fuse has [[melted]] / blown (the wire inside is broken)"),
                M("So the circuit is [[incomplete]] and there is no current")),
            Mcq("(c)", "The cell supplies direct current (d.c.).<br>Which statement describes d.c.?",
                [
                    "The current changes direction 50 times each second.",
                    "The current flows in one direction only.",
                    "The current is always larger than an a.c. current.",
                    "The current flows only when the circuit is earthed."
                ], 'B',
                "Direct current flows in one direction only. A describes the a.c. mains; C and D are not true."),
            Part("(d)", "Explain why the LED would not light if it were connected the other way round.", 1,
                M("An LED is a diode, which only lets current flow in [[one direction]]", "allow 'very high resistance in the reverse direction'")),
            Part("(e)", "Name the charged particles that move through the copper wires to make the current.", 1,
                M("[[Electrons]]", "do not accept 'negative charges' or 'ions'"))
        ).Img("t2-fuse-tester").Lv(Easy),

        // ---------------------------------------------------------------- Easy – Q = It and E = QV (2.15, 2.21)
        Q(1, "Charging a mobile phone",
            "A mobile phone is charged from a 5.0 V charger. The charging current is 2.0 A and the phone is charged for 1800 s.",
            Part("(a)", "State the equation linking charge, current and time.", 1,
                M("charge = current × time", "allow Q = I × t and rearrangements")),
            Calc("(b)", "Calculate the charge that flows into the phone.", 2, "C",
                M("Substitution: charge = 2.0 × 1800"),
                M("Evaluation: charge = [[3600 C]]", "allow full credit for correct answer with no working")),
            Part("(c)", "State the equation linking energy transferred, charge and voltage.", 1,
                M("energy transferred = charge × voltage", "allow E = Q × V and rearrangements")),
            Calc("(d)", "Calculate the energy transferred to the phone.", 2, "J",
                M("Substitution: energy = 3600 × 5.0", "ECF from (b)"),
                M("Evaluation: energy = [[18 000 J]]", "allow 1.8 × 10<sup>4</sup> J"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- Medium – photocopier (2.24P, 2.25P, 2.28P)
        Q(2, "How a photocopier works",
            "The diagram shows the main parts of a photocopier. The drum is coated with a material that conducts electricity only when light shines on it.",
            Mcq("(a)", "At the start of copying, the surface of the drum is given a positive charge.<br>How does the drum become positively charged?",
                ["It gains protons.", "It loses electrons.", "It gains electrons.", "It loses protons."], 'B',
                "Only electrons move when objects become charged. Losing electrons leaves more protons than electrons, so the drum is positive. Protons never move (A and D), and gaining electrons (C) would make it negative."),
            Part("(b)", "Describe how the photocopier uses electrostatic charge to produce a copy of the original document.", 4,
                M("Light from the lamp is reflected from the [[white]] parts of the document onto the drum"),
                M("Where light hits the drum it conducts, so the [[charge leaks away]] there", "allow 'those areas lose their charge'"),
                M("The dark parts of the document leave a [[charged]] pattern (image) on the drum"),
                M("Negatively charged toner powder is [[attracted]] to the charged areas of the drum", "allow 'unlike charges attract'"),
                M("The paper is charged positively, so the toner moves from the drum onto the paper"),
                M("The heated rollers melt the toner and fix it onto the paper")
            ).Lead("Any four from:"),
            Part("(c)", "The paper is given a positive charge that is larger than the charge on the drum.<br>Explain why.", 2,
                M("The toner is negative, so it is attracted to the positive paper"),
                M("The [[larger]] charge on the paper attracts the toner more strongly than the drum does, so the toner is pulled off the drum"))
        ).Img("t2-photocopier").Lv(Medium),

        // ---------------------------------------------------------------- Hard – electrostatic paint spraying and shocks (2.15, 2.25P, 2.26P, 2.27P, 2.28P)
        Q(2, "Electrostatic paint spraying",
            "Car body panels are painted with an electrostatic paint sprayer. As the paint droplets leave the nozzle of the spray gun, they are given a negative charge. The car panel is given a positive charge.",
            Part("(a)", "Explain, in terms of electrons, how the paint droplets become negatively charged.", 1,
                M("The droplets [[gain electrons]]", "reject 'gain negative protons' or any mention of positive charges moving")),
            Part("(b)", "Explain why the droplets spread out into a fine, even spray.", 2,
                M("All the droplets have the [[same]] (negative) charge"),
                M("So they [[repel]] each other", "allow 'like charges repel'")),
            Part("(c)", "Explain the advantages of giving the panel a positive charge.", 3,
                M("The droplets are [[attracted]] to the panel because unlike charges attract"),
                M("Less paint is [[wasted]] / less overspray"),
                M("Paint reaches hidden areas such as the back and edges of the panel", "allow 'paint wraps around the panel'"),
                M("The panel gets an [[even]] coat of paint")
            ).Lead("Any three from:"),
            Calc("(d)", "The charge is carried to the droplets by a current of 0.15 mA.<br>Calculate the charge given to the paint in 4.0 minutes.", 3, "C",
                M("Unit conversions: 0.15 mA = [[1.5 × 10<sup>−4</sup> A]] and 4.0 min = [[240 s]]"),
                M("Substitution: charge = 1.5 × 10<sup>−4</sup> × 240", "allow Q = I × t"),
                M("Evaluation: charge = [[0.036 C]]", "allow 3.6 × 10<sup>−2</sup> C; 36 C (mA not converted) scores 2 marks")),
            Part("(e)", "A worker in the paint shop walks across a nylon carpet wearing rubber-soled shoes. When she touches a metal door handle she feels a small electric shock.<br>Explain why, in terms of electrons.", 3,
                M("[[Friction]] between her shoes and the carpet transfers electrons (to or from the worker)"),
                M("The rubber soles are [[insulators]], so the charge builds up on her and cannot flow to earth"),
                M("When she touches the metal (a conductor), [[electrons flow]] suddenly between her and the handle / earth"),
                M("This sudden flow of charge (a small spark) is the shock she feels")
            ).Lead("Any three from:").Tip("Always say ELECTRONS move – never positive charges or protons.")
        ).Lv(Hard),

        // ---------------------------------------------------------------- Hard – torch: volt as J/C, E = QV, time (2.15, 2.20, 2.21, 2.5)
        Q(1, "Energy from torch cells",
            "A torch uses two cells to light a filament lamp. The total voltage of the cells is 3.0 V and the current in the lamp is 0.25 A.",
            Part("(a)", "Explain what is meant by a voltage of 3.0 V.", 2,
                M("3.0 J of [[energy]] is transferred"),
                M("For each [[coulomb]] of charge that passes", "allow 'per unit charge'; allow '3.0 joules per coulomb' for both marks")),
            Part("(b)", "State the equation linking energy transferred, charge and voltage.", 1,
                M("energy transferred = charge × voltage", "allow E = Q × V and rearrangements")),
            Calc("(c)", "The torch is switched on for 20 minutes.<br>Calculate the charge that flows through the lamp.", 3, "C",
                M("Unit conversion: 20 minutes = [[1200 s]]"),
                M("Substitution: charge = 0.25 × 1200", "allow Q = I × t"),
                M("Evaluation: charge = [[300 C]]", "5 C (using minutes) scores 1 mark")),
            Calc("(d)", "Calculate the energy transferred by the lamp in this time.", 2, "J",
                M("Substitution: energy = 300 × 3.0", "ECF from (c)"),
                M("Evaluation: energy = [[900 J]]")),
            Calc("(e)", "When new, the cells store 10 800 J of energy.<br>Calculate the maximum time that the torch can be used. Give your answer in hours.<br>Assume the current stays at 0.25 A and the voltage stays at 3.0 V.", 3, "hours",
                M("Energy transferred each second = 0.25 × 3.0 = [[0.75 J]] (0.75 W)", "allow use of the formula E = I × V × t"),
                M("Time = 10 800 ÷ 0.75 = [[14 400 s]]", "allow method from (d): 10 800 ÷ 900 = 12, × 20 min = 240 min"),
                M("Unit conversion: 14 400 ÷ 3600 = [[4.0 hours]]"))
        ).Lv(Hard),

        // ---------------------------------------------------------------- Hard – electric shower, circuit breaker, thick cable (2.2, 2.3, 2.4, 2.5)
        Q(1, "Electric shower safety",
            "An electric shower heats water as it flows through. The shower has a power of 9.2 kW and is connected to the 230 V mains supply.",
            Calc("(a)", "Calculate the current in the shower when it is switched on.", 3, "A",
                M("Recall and unit conversion: power = current × voltage, with 9.2 kW = [[9200 W]]"),
                M("Rearrangement and substitution: current = 9200 ÷ 230"),
                M("Evaluation: current = [[40 A]]", "0.04 A scores 2 marks (power-of-ten error)")),
            Part("(b)", "The shower circuit is protected by a circuit breaker. Circuit breakers are available with ratings of 32 A, 45 A and 63 A.<br>State which circuit breaker should be used. Explain your answer.", 2,
                M("[[45 A]]", "ECF from (a)"),
                M("It is just above the normal current: a 32 A breaker would trip (switch off) in normal use and a 63 A breaker would let a dangerously large current flow", "allow either half of the explanation")),
            Part("(c)", "The shower is connected to the mains with a much thicker cable than the cable used for the lights.<br>Explain why.", 3,
                M("The current in the shower is much [[larger]] than in the lights"),
                M("A current in a wire causes [[heating]] / transfers energy to the thermal store of the wire"),
                M("A thicker cable has a [[lower resistance]], so it heats up less"),
                M("A thin cable could overheat, melting the insulation or causing a [[fire]]")
            ).Lead("Any three from:"),
            Calc("(d)", "The shower is used for 6.0 minutes.<br>Use the formula<br>energy transferred = current × voltage × time<br>to calculate the energy transferred by the shower.", 2, "J",
                M("Substitution with time in seconds: energy = 40 × 230 × 360", "ECF from (a); 6.0 min = 360 s"),
                M("Evaluation: energy = [[3.3 × 10<sup>6</sup> J]]", "allow 3 312 000 J; 55 200 J (using minutes) scores 1 mark")),
            Part("(e)", "The switch for the shower is connected in the live wire.<br>Explain why.", 2,
                M("When the switch is off, the shower is [[disconnected]] from the live wire / high voltage"),
                M("So no part of the shower is [[live]] and touching it will not cause a shock", "allow 'if the switch were in the neutral wire, the shower would still be live when switched off'"))
        ).Lv(Hard),

        // ---------------------------------------------------------------- VeryHard – planning a thermistor investigation, anomaly, evaluation (2.9, 2.11, 2.13)
        Q(1, "Planning a thermistor investigation",
            "A student wants to find out how the resistance of a thermistor changes with temperature. She sets up the apparatus shown, but then finds that the ohmmeter is broken.",
            Part("(a)", "Describe how the student could carry out the investigation using an ammeter and a voltmeter instead of the ohmmeter.<br>Your answer should include how she would obtain a range of temperatures and how she would make her results as accurate as possible.", 6,
                M("MP1 Connect the thermistor in series with a [[power supply]] (or battery) and an [[ammeter]]"),
                M("MP2 Connect a [[voltmeter in parallel]] across the thermistor"),
                M("MP3 Change the water temperature, e.g. start with ice-water and add hot water / heat the beaker", "allow use of a water bath"),
                M("MP4 [[Stir]] the water so that its temperature is the same throughout"),
                M("MP5 [[Wait]] for the thermistor to reach the temperature of the water before taking readings"),
                M("MP6 Record the temperature, the current and the voltage at each temperature"),
                M("MP7 Calculate resistance = [[voltage ÷ current]] for each temperature"),
                M("MP8 Use a wide range of temperatures (e.g. 0–100 °C) at regular intervals (e.g. every 10 °C)"),
                M("MP9 Use a small voltage / switch off between readings so the current does not heat the thermistor"),
                M("MP10 Repeat the readings and calculate a mean / plot a graph of resistance against temperature")
            ).Lead("Any six from:").Tip("For 6-mark method questions, say what you measure, what you change, what you calculate and how you make it accurate."),
            Part("(b)", "The table shows the student's results.<br><table><tr><th>temperature in °C</th><th>20</th><th>30</th><th>40</th><th>50</th><th>60</th><th>70</th></tr><tr><td>resistance in Ω</td><td>1200</td><td>800</td><td>560</td><td>520</td><td>300</td><td>240</td></tr></table>Identify the anomalous result. Suggest a reason for it.", 3,
                M("The result at [[50 °C]] (520 Ω) is anomalous"),
                M("It is too high – the pattern suggests a value of about 400 Ω (between 560 Ω and 300 Ω)"),
                M("The thermistor had not reached the water temperature / was cooler than the thermometer reading when measured", "allow 'the water was not stirred' or 'reading taken too soon'; allow misreading of a meter")),
            Part("(c)", "The student concludes, 'The resistance of the thermistor halves for every 20 °C rise in temperature.'<br>Evaluate this conclusion using the data in the table.", 3,
                M("From 20 °C to 40 °C the resistance falls from 1200 Ω to 560 Ω (to 0.47 of its value)"),
                M("From 40 °C to 60 °C it falls from 560 Ω to 300 Ω (to 0.54 of its value) / from 30 °C to 50 °C cannot be checked because of the anomaly"),
                M("So the resistance [[roughly halves]], and the conclusion is approximately correct"),
                M("But it is [[not exactly]] half each time"),
                M("And it is based on a limited range (20–70 °C), so it may not be true at other temperatures")
            ).Lead("Any three from:")
        ).Img("t2-thermistor-water-bath").Lv(VeryHard),

        // ---------------------------------------------------------------- VeryHard – lightning (2.15, 2.21, 2.26P, 2.27P, synoptic power)
        Q(2, "Lightning strike",
            "During a thunderstorm, a large amount of charge builds up in the base of a cloud. A lightning flash then carries this charge to the ground.",
            Part("(a)", "Explain how the base of the cloud becomes negatively charged.", 2,
                M("Ice particles / water droplets in the cloud collide and rub together ([[friction]])"),
                M("[[Electrons]] are transferred, and the base of the cloud gains electrons", "reject positive charges moving")),
            Calc("(b)", "One lightning flash transfers 25 C of charge in 0.20 ms.<br>Calculate the average current in the lightning flash.", 3, "A",
                M("Rearrangement: current = charge ÷ time", "allow I = Q ÷ t"),
                M("Unit conversion and substitution: current = 25 ÷ 2.0 × 10<sup>−4</sup>", "0.20 ms = 2.0 × 10<sup>−4</sup> s"),
                M("Evaluation: current = [[1.25 × 10<sup>5</sup> A]]", "allow 125 000 A or 1.3 × 10<sup>5</sup> A; 125 A scores 2 marks")),
            Calc("(c)", "The voltage between the cloud and the ground is 1.2 × 10<sup>8</sup> V.<br>Calculate the energy transferred by the lightning flash.", 3, "J",
                M("Recall: energy transferred = charge × voltage", "allow E = Q × V"),
                M("Substitution: energy = 25 × 1.2 × 10<sup>8</sup>"),
                M("Evaluation: energy = [[3.0 × 10<sup>9</sup> J]]")),
            Calc("(d)", "A house uses electrical energy at an average rate of 1.5 kW.<br>Calculate how many days the energy from this lightning flash could supply the house.", 3, "days",
                M("Time = energy ÷ power = 3.0 × 10<sup>9</sup> ÷ 1500", "ECF from (c); power must be in W"),
                M("Time = [[2.0 × 10<sup>6</sup> s]]"),
                M("Unit conversion: 2.0 × 10<sup>6</sup> ÷ (24 × 3600) = [[23 days]]", "allow 23.1 days")),
            Part("(e)", "Tall buildings are fitted with a lightning conductor: a thick copper strip running from the top of the building down to a metal plate buried in the ground.<br>Explain how the lightning conductor protects the building.", 3,
                M("Copper is a good [[conductor]] / has a low resistance"),
                M("It is connected to [[earth]]"),
                M("The charge ([[electrons]]) flows to earth through the conductor rather than through the building"),
                M("So the building is not heated / does not catch fire or get damaged")
            ).Lead("Any three from:")
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- VeryHard – using I–V graphs for series and parallel (2.9, 2.13, 2.17, 2.18, 2.19)
        Q(1, "Lamp and resistor characteristics",
            "The graph shows how the current varies with the voltage for two components, P and Q. One component is a filament lamp and the other is a fixed resistor.",
            Part("(a)", "Identify which component, P or Q, is the fixed resistor. Explain your answer.", 2,
                M("[[Q]]"),
                M("Its graph is a [[straight line through the origin]], so current is directly proportional to voltage (constant resistance)", "allow 'resistance does not change'")),
            Calc("(b)", "Use the graph to calculate the resistance of Q.", 2, "Ω",
                M("Reads a correct pair of values and substitutes, e.g. resistance = 6.0 ÷ 0.24", "allow 12 ÷ 0.48 or any correct pair"),
                M("Evaluation: resistance = [[25 Ω]]")),
            Calc("(c)", "P and Q are connected in parallel to a 6.0 V supply.<br>Calculate the total current from the supply.", 3, "A",
                M("The voltage across [[each]] component is 6.0 V (components in parallel have the same voltage)"),
                M("Reads from graph: current in P = 0.30 A and current in Q = 0.24 A"),
                M("Evaluation: total current = 0.30 + 0.24 = [[0.54 A]]", "allow 0.53–0.55 A")),
            Part("(d)", "P and Q are now connected in series with an 8.0 V battery.<br>Use the graph to determine the current in the circuit. Explain your method.", 4,
                M("The current is the [[same]] in P and Q (series circuit)"),
                M("The voltages across P and Q must [[add up]] to 8.0 V"),
                M("At 0.20 A, P has 3.0 V across it and Q has 5.0 V across it (3.0 + 5.0 = 8.0 V)", "allow evidence of trying different currents on the graph"),
                M("Current = [[0.20 A]]", "a bare answer of 0.20 A scores 1 mark only")
            ).Tip("In series, find the ONE current at which the two voltages add up to the supply voltage."),
            Calc("(e)", "Calculate the power of P in the series circuit.", 2, "W",
                M("Substitution: power = 0.20 × 3.0", "ECF from (d); allow P = I × V"),
                M("Evaluation: power = [[0.60 W]]"))
        ).Img("t2-lamp-resistor-graph").Lv(VeryHard),

        // ---------------------------------------------------------------- VeryHard – Van de Graaff (2.21, 2.24P, 2.25P, 2.26P)
        Q(2, "Van de Graaff generator",
            "The diagram shows a Van de Graaff generator. A motor drives a rubber belt over a roller. Friction between the belt and the roller charges the belt, which carries charge up to the metal comb. The metal dome becomes positively charged.",
            Part("(a)", "Explain, in terms of electrons, how the dome becomes positively charged.", 2,
                M("[[Electrons]] move from the dome (through the comb) to the positively charged belt", "reject positive charges moving onto the dome"),
                M("The dome has [[lost electrons]], so it has more protons than electrons")),
            Part("(b)", "A student stands on a plastic stool and places her hand on the dome. When the generator is switched on, her hair stands on end.<br>Explain why her hair stands on end, and why she must stand on a plastic stool.", 4,
                M("Electrons flow from the student to the dome (she is a conductor)"),
                M("So the student (and her hair) becomes [[positively charged]]"),
                M("Each hair has the [[same]] charge, so the hairs [[repel]] each other (and her head)"),
                M("The plastic stool is an [[insulator]]"),
                M("So electrons cannot flow from the earth to the student to replace the ones she has lost", "allow 'charge cannot flow to/from earth'")
            ).Lead("Any four from:"),
            Part("(c)", "A small, uncharged piece of aluminium foil hangs from an insulating thread near the dome. It is attracted to the dome, touches it, and is then pushed away.<br>Explain this behaviour in terms of electrons.", 4,
                M("Free electrons in the foil are [[attracted]] towards the positive dome"),
                M("The side of the foil nearest the dome becomes negative and the far side becomes positive"),
                M("The attraction on the near side is [[greater]] than the repulsion on the far side because it is closer to the dome"),
                M("When the foil touches the dome, [[electrons flow]] from the foil to the dome"),
                M("The foil becomes [[positively]] charged"),
                M("Like charges repel, so the foil is pushed away")
            ).Lead("Any four from:").Tip("An uncharged conductor is always attracted to a charged object – the electrons inside it move."),
            Calc("(d)", "A spark jumps from the dome to an earthed metal sphere. The spark transfers 4.0 μC of charge. The voltage of the dome is 200 kV.<br>Calculate the energy transferred by the spark.", 3, "J",
                M("Unit conversions: 4.0 μC = [[4.0 × 10<sup>−6</sup> C]] and 200 kV = [[2.0 × 10<sup>5</sup> V]]"),
                M("Recall and substitution: energy = charge × voltage = 4.0 × 10<sup>−6</sup> × 2.0 × 10<sup>5</sup>", "allow E = Q × V"),
                M("Evaluation: energy = [[0.80 J]]", "a power-of-ten error scores 2 marks"))
        ).Img("t2-van-de-graaff").Lv(VeryHard),
    ];
}
