using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic2QuestionsMore1
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Easy – units, volt, current (2.1, 2.14, 2.20)
        Q(1, "Units on a camera battery",
            "A rechargeable camera battery has a label showing its voltage, the maximum current it can supply and its power output.",
            Part("(a)", "Give the unit of each quantity in the table.<br><table><tr><th>quantity</th><th>unit</th></tr><tr><td>charge</td><td></td></tr><tr><td>resistance</td><td></td></tr><tr><td>energy</td><td></td></tr></table>", 3,
                M("charge: [[coulomb]] (C)", "allow the symbol C on its own"),
                M("resistance: [[ohm]] (Ω)", "allow the symbol Ω on its own"),
                M("energy: [[joule]] (J)", "allow the symbol J on its own; do not accept kWh")),
            Mcq("(b)", "The battery has a voltage of 7.2 V.<br>Which of these is equal to 1 volt?",
                ["1 ampere per second", "1 coulomb per joule", "1 joule per coulomb", "1 watt per second"], 'C',
                "Voltage is the energy transferred per unit charge, so 1 V = 1 J/C. A and D mix up other quantities, and B is the wrong way round."),
            Part("(c)", "State what is meant by an electric current.", 1,
                M("The [[rate of flow]] of [[charge]]", "allow 'charge flowing per second'; allow 'flow of electrons' only if 'per second' or 'rate' is included")),
            Mcq("(d)", "Which quantity is measured in watts?",
                ["energy", "power", "charge", "current"], 'B',
                "Power is measured in watts (1 W = 1 J/s). Energy is in joules, charge in coulombs and current in amperes.")
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy – current at junctions, parallel voltage (2.16, 2.17, 2.18)
        Q(1, "Ammeters around a junction",
            "A student sets up the circuit shown. Lamp P and lamp Q are connected in parallel.<br>Ammeter A<sub>1</sub> reads 0.80 A and ammeter A<sub>2</sub> reads 0.30 A.",
            Calc("(a)", "Calculate the reading on ammeter A<sub>3</sub>.", 2, "A",
                M("Current into junction X = current out: 0.80 − 0.30"),
                M("Evaluation: reading on A<sub>3</sub> = [[0.50 A]]", "allow full credit for correct answer with no working")),
            Part("(b)", "State the reading on ammeter A<sub>4</sub>.", 1,
                M("[[0.80 A]]", "allow 'the same as A<sub>1</sub>'")),
            Part("(c)", "Explain why the current flowing into junction X is equal to the total current flowing out of it.", 2,
                M("[[Charge]] is not used up / lost (or made) at the junction", "allow 'electrons are not used up'"),
                M("So the charge flowing into the junction each second equals the charge flowing out each second"),
                M("Current is the rate of flow of charge")
            ).Lead("Any two from:").Tip("Current is never 'used up' – the charge that goes in must come out."),
            Part("(d)", "A voltmeter connected across lamp P reads 6.0 V.<br>State the voltage across lamp Q.", 1,
                M("[[6.0 V]]", "components in parallel have the same voltage across them")),
            Mcq("(e)", "What is the electric current in the metal connecting wires?",
                ["a flow of positive ions", "a flow of protons", "a flow of electrons", "a flow of neutrons"], 'C',
                "In solid metals the current is a flow of free, negatively charged electrons. The positive ions stay fixed in place, protons are inside nuclei and neutrons have no charge.")
        ).Img("t2-junction-ammeters").Lv(Easy),

        // ---------------------------------------------------------------- Easy – double insulation, circuit breakers (2.2)
        Q(1, "A double-insulated hair dryer",
            "The diagram shows the rating plate of a hair dryer. The hair dryer has a plastic case.",
            Mcq("(a)", "What does symbol S on the rating plate show?",
                [
                    "The hair dryer must be connected to the earth wire.",
                    "The hair dryer is double insulated.",
                    "The hair dryer contains its own fuse.",
                    "The hair dryer works on d.c. only."
                ], 'B',
                "A square inside a square is the double insulation symbol. Double-insulated appliances do NOT need an earth wire, so A is wrong; the symbol says nothing about fuses or d.c."),
            Part("(b)", "The hair dryer is connected to the mains by a cable with only two wires: live and neutral.<br>Explain why it is safe for this hair dryer to have no earth wire.", 2,
                M("The case is made of plastic, which is an [[insulator]]"),
                M("So the case cannot become [[live]] even if a wire comes loose", "allow 'live parts cannot touch the outside / user'"),
                M("So no current can flow through the user / the user cannot get a shock")
            ).Lead("Any two from:"),
            Part("(c)", "The plug of the hair dryer contains a fuse.<br>State which wire in the plug the fuse is connected to.", 1,
                M("The [[live]] wire")),
            Part("(d)", "Many homes are protected by circuit breakers instead of fuses.<br>Give two advantages of a circuit breaker compared with a fuse.", 2,
                M("A circuit breaker can be [[reset]] (switched back on)", "allow 'does not need replacing'"),
                M("It switches off [[faster]] than a fuse melts"),
                M("It is easy to see which circuit has switched off / no need for spare fuses of the right rating")
            ).Lead("Any two from:"),
            Part("(e)", "The copper wires in the cable are covered with plastic.<br>Explain why.", 1,
                M("Plastic is an [[insulator]], so it stops current flowing into the user (or between the wires)", "allow 'prevents electric shock' or 'prevents a short circuit'"))
        ).Img("t2-rating-plate").Lv(Easy),

        // ---------------------------------------------------------------- Easy – thermistor graph (2.10, 2.11)
        Q(1, "Thermistor in a fire alarm",
            "A thermistor is used as the temperature sensor in a fire alarm. The graph shows how the resistance of the thermistor changes with temperature.",
            Part("(a)", "Describe how the resistance of the thermistor changes as its temperature increases.", 2,
                M("The resistance [[decreases]]"),
                M("It decreases quickly at low temperatures and more slowly at higher temperatures", "allow 'not a straight line / not proportional'; allow 'the curve levels off'")),
            Part("(b)", "Use the graph to find the resistance of the thermistor at 40 °C.", 1,
                M("[[560 Ω]]", "allow 540–580 Ω")),
            Part("(c)", "Use the graph to find the temperature when the resistance of the thermistor is 1200 Ω.", 1,
                M("[[20 °C]]", "allow 19–21 °C")),
            Part("(d)", "The thermistor is connected in series with a battery and an alarm bell.<br>Explain what happens to the current in the circuit when a fire makes the thermistor hot.", 2,
                M("The resistance of the thermistor [[decreases]]", "allow 'the total resistance decreases'"),
                M("So the current [[increases]]", "do not award if the resistance is said to increase")),
            Mcq("(e)", "Which component has a resistance that decreases when the light falling on it gets brighter?",
                ["diode", "light-dependent resistor (LDR)", "thermistor", "filament lamp"], 'B',
                "An LDR's resistance falls as light intensity increases. A thermistor responds to temperature, not light; a diode and a filament lamp are not light sensors.")
        ).Img("t2-thermistor-graph").Lv(Easy),

        // ---------------------------------------------------------------- Medium – two resistors in series (2.8, 2.13, 2.19)
        Q(1, "Two resistors in series",
            "A student connects two resistors, R<sub>1</sub> and R<sub>2</sub>, in series with a 6.0 V battery and an ammeter. Voltmeter V<sub>1</sub> is connected across R<sub>1</sub> and voltmeter V<sub>2</sub> is connected across R<sub>2</sub>.",
            Part("(a)", "State the equation linking voltage, current and resistance.", 1,
                M("voltage = current × resistance", "allow V = I × R and rearrangements")),
            Calc("(b)", "Calculate the reading on the ammeter.", 3, "A",
                M("Total resistance = 20 + 40 = [[60 Ω]]"),
                M("Substitution: current = 6.0 ÷ 60", "ECF from total resistance"),
                M("Evaluation: current = [[0.10 A]]", "allow full credit for correct answer with no working; 0.30 A (20 Ω only) or 0.15 A (40 Ω only) scores 1 mark")
            ).Tip("In a series circuit add the resistances first, then use the total."),
            Calc("(c)", "Calculate the reading on voltmeter V<sub>1</sub>.", 2, "V",
                M("Substitution: voltage = 0.10 × 20", "ECF from (b)"),
                M("Evaluation: voltage = [[2.0 V]]")),
            Part("(d)", "State the reading on voltmeter V<sub>2</sub>. Give a reason for your answer.", 2,
                M("[[4.0 V]]", "ECF: 6.0 − answer to (c)"),
                M("The voltages across components in series [[add up]] to the supply voltage (6.0 − 2.0 = 4.0)", "allow 0.10 × 40 = 4.0 V as the reason")),
            Mcq("(e)", "R<sub>2</sub> is replaced by a resistor with a larger resistance.<br>What happens to the ammeter reading and to the reading on V<sub>1</sub>?",
                [
                    "Both readings increase.",
                    "The ammeter reading decreases and the V<sub>1</sub> reading increases.",
                    "Both readings decrease.",
                    "The ammeter reading decreases and the V<sub>1</sub> reading stays the same."
                ], 'C',
                "The total resistance increases, so the current decreases. The voltage across R<sub>1</sub> is current × 20 Ω, so it decreases too – R<sub>2</sub> now takes a bigger share of the 6.0 V.")
        ).Img("t2-series-voltmeters").Lv(Medium),

        // ---------------------------------------------------------------- Medium – toaster: heating effect, fuse choice, E = IVt (2.3, 2.4, 2.5)
        Q(1, "Choosing a fuse for a toaster",
            "A toaster has a power rating of 920 W. It is connected to the 230 V mains supply. When it is switched on, its heating element glows red hot.",
            Part("(a)", "Explain why the heating element gets hot when there is a current in it.", 2,
                M("Electrons [[collide]] with the ions / atoms in the metal element"),
                M("Energy is transferred electrically to the [[thermal]] store of the element", "allow 'heat energy' for thermal"),
                M("The ions vibrate more, so the [[temperature]] of the element increases")
            ).Lead("Any two from:"),
            Part("(b)", "State the equation linking power, current and voltage.", 1,
                M("power = current × voltage", "allow P = I × V and rearrangements")),
            Calc("(c)", "Calculate the current in the toaster when it is switched on.", 2, "A",
                M("Rearrangement and substitution: current = 920 ÷ 230"),
                M("Evaluation: current = [[4.0 A]]", "allow full credit for correct answer with no working")),
            Part("(d)", "Fuses rated at 3 A, 5 A and 13 A are available.<br>State which fuse should be fitted in the toaster's plug. Give a reason for your answer.", 2,
                M("[[5 A]]", "ECF from (c)"),
                M("It is the rating [[just above]] the normal current of 4.0 A", "allow 'a 3 A fuse would melt in normal use' or 'a 13 A fuse would let a dangerously large current flow before melting'")),
            Calc("(e)", "The toaster is switched on for 2.5 minutes.<br>Use the formula<br>energy transferred = current × voltage × time<br>to calculate the energy transferred by the toaster.", 2, "J",
                M("Substitution with time in seconds: energy = 4.0 × 230 × 150", "ECF from (c); 2.5 min = 150 s"),
                M("Evaluation: energy = [[138 000 J]]", "allow 1.38 × 10<sup>5</sup> J or 140 000 J; 2300 J (using 2.5 min) scores 1 mark"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- Hard – car lighting in parallel (2.7, 2.17, 2.18, 2.4, 2.13)
        Q(1, "Car lighting circuit",
            "The diagram shows part of the lighting circuit of a car. Two headlamps and a sidelight are connected in parallel to a 12 V battery. Each headlamp has a power of 36 W.",
            Part("(a)", "State the voltage across each headlamp when the switch is closed. Give a reason for your answer.", 2,
                M("[[12 V]]"),
                M("Components connected in [[parallel]] have the same voltage across them (as the battery)")),
            Calc("(b)", "Calculate the current in one headlamp.", 3, "A",
                M("Recall: power = current × voltage", "allow P = I × V"),
                M("Rearrangement and substitution: current = 36 ÷ 12"),
                M("Evaluation: current = [[3.0 A]]", "allow full credit for correct answer with no working")),
            Calc("(c)", "The current in the sidelight is 0.50 A.<br>Calculate the reading on the ammeter.", 2, "A",
                M("Adds the branch currents: 3.0 + 3.0 + 0.50", "ECF from (b); current is conserved at a junction"),
                M("Evaluation: current = [[6.5 A]]")),
            Calc("(d)", "Calculate the resistance of the sidelight when it is lit.", 2, "Ω",
                M("Substitution: resistance = 12 ÷ 0.50"),
                M("Evaluation: resistance = [[24 Ω]]")),
            Part("(e)", "The filament in one headlamp breaks.<br>Describe and explain what happens to the other two lamps and to the reading on the ammeter.", 3,
                M("The other lamps still have the [[full 12 V]] across them / are still connected to the battery"),
                M("So they stay lit with the [[same brightness]]", "do not accept 'they go out' or 'they get brighter'"),
                M("There is no current in the branch with the broken lamp"),
                M("The ammeter reading [[decreases]] by 3.0 A, to 3.5 A", "ECF from (b) and (c)")
            ).Lead("Any three from:").Tip("In parallel, each branch is independent – breaking one branch does not change the voltage across the others.")
        ).Img("t2-car-lamps").Lv(Hard),

        // ---------------------------------------------------------------- Hard – diode I–V characteristic (2.9, 2.13)
        Q(1, "Diode characteristic",
            "A student investigates how the current in a diode depends on the voltage across it. She connects the diode in series with a fixed resistor, an ammeter and a variable power supply. A voltmeter is connected across the diode.<br>The graph shows her results with the diode in the forward direction. When she reversed the diode, the ammeter read 0 mA for every voltage up to −1.0 V.",
            Part("(a)", "Suggest why the student connected a fixed resistor in series with the diode.", 2,
                M("To [[limit]] the current / stop the current becoming too large"),
                M("Which could [[damage]] the diode (or the ammeter) / make it overheat")),
            Part("(b)", "Describe how the current in the diode varies with the voltage across it.<br>Use the graph and the information about the reversed diode.", 3,
                M("[[No current]] flows in the reverse direction / very high resistance in reverse"),
                M("In the forward direction there is (almost) no current until about 0.4–0.5 V"),
                M("Above about 0.6 V the current increases [[very steeply]] / rapidly", "allow 'large increase in current for a small increase in voltage'"),
                M("Current is not proportional to voltage")
            ).Lead("Any three from:"),
            Calc("(c)", "Use the graph to calculate the resistance of the diode when the voltage across it is 0.80 V.", 3, "Ω",
                M("Reads current from graph and converts: 40 mA = [[0.040 A]]"),
                M("Substitution: resistance = 0.80 ÷ 0.040"),
                M("Evaluation: resistance = [[20 Ω]]", "0.02 Ω (current left in mA) scores 2 marks")),
            Part("(d)", "The student says, 'In the forward direction the diode has a constant resistance.'<br>Use data from the graph to show that the student is wrong.", 2,
                M("Calculates a second resistance, e.g. at 0.70 V, 10 mA: R = 0.70 ÷ 0.010 = [[70 Ω]]", "allow any correct pair read from the curve, e.g. 0.75 V and 20 mA gives 37.5 Ω"),
                M("This is different from 20 Ω, so the resistance [[decreases]] as the voltage increases", "ECF from (c)")),
            Part("(e)", "Suggest one improvement to the method that would give a more accurate curve between 0.60 V and 0.80 V.", 1,
                M("Take [[more readings]] at smaller voltage intervals in this range", "allow 'readings every 0.02 V'; ignore 'repeat readings'"))
        ).Img("t2-diode-graph").Lv(Hard),

        // ---------------------------------------------------------------- Hard – thermistor in series with fixed resistor (2.11, 2.19)
        Q(1, "Thermistor temperature sensor",
            "A thermistor is connected in series with an 800 Ω fixed resistor and a 6.0 V battery, as shown. A voltmeter is connected across the fixed resistor.<br>At 20 °C the resistance of the thermistor is 1200 Ω.",
            Calc("(a)", "Calculate the current in the circuit at 20 °C.", 3, "A",
                M("Total resistance = 1200 + 800 = [[2000 Ω]]"),
                M("Substitution: current = 6.0 ÷ 2000", "ECF from total resistance"),
                M("Evaluation: current = [[0.0030 A]]", "allow 3.0 mA or 3 × 10<sup>−3</sup> A")),
            Calc("(b)", "Calculate the reading on the voltmeter at 20 °C.", 2, "V",
                M("Substitution: voltage = 0.0030 × 800", "ECF from (a)"),
                M("Evaluation: voltage = [[2.4 V]]")),
            Part("(c)", "State the voltage across the thermistor at 20 °C.", 1,
                M("[[3.6 V]]", "ECF: 6.0 − answer to (b)")),
            Part("(d)", "The temperature of the thermistor increases.<br>Explain what happens to the reading on the voltmeter.", 3,
                M("The resistance of the thermistor [[decreases]]"),
                M("So the total resistance decreases and the [[current increases]]"),
                M("The voltage across the fixed resistor (= current × 800 Ω) [[increases]]", "allow 'the voltmeter reading increases'"),
                M("The thermistor now takes a smaller share of the 6.0 V, so the fixed resistor takes a larger share")
            ).Lead("Any three from:"),
            Part("(e)", "The graph shows how the resistance of the thermistor changes with temperature.<br>Determine the temperature at which the voltmeter reads 3.0 V.", 3,
                M("The voltage across the thermistor is also 3.0 V (6.0 − 3.0)"),
                M("The current is the same in both, so the thermistor resistance = [[800 Ω]]", "allow 800 Ω from 3.0 ÷ (3.0 ÷ 800)"),
                M("From the graph, temperature = [[30 °C]]", "allow 29–31 °C; ECF for a correct reading from a wrong resistance")
            ).Img("t2-thermistor-graph").Tip("Equal voltages across two series components means equal resistances.")
        ).Img("t2-thermistor-series").Lv(Hard),

        // ---------------------------------------------------------------- VeryHard – lamps in series, evaluating a claim (2.8, 2.9, 2.15, 2.21)
        Q(1, "How many lamps in series?",
            """
            A student investigates how the current in a series circuit depends on the number of identical filament lamps in the circuit. The supply voltage is kept at 12 V. The diagram shows the circuit with three lamps.

            <table><tr><th>number of lamps</th><th>1</th><th>2</th><th>3</th><th>4</th><th>5</th></tr><tr><td>current in A</td><td>0.50</td><td>0.38</td><td>0.31</td><td>0.26</td><td>0.23</td></tr></table>
            """,
            Part("(a)", "Describe the relationship between the number of lamps and the current.", 1,
                M("As the number of lamps increases, the current [[decreases]]", "allow 'decreases by smaller amounts each time'")),
            Part("(b)", "Another student says, 'The current is inversely proportional to the number of lamps.'<br>Use the data to evaluate this claim.", 3,
                M("If inversely proportional, current × number of lamps would be [[constant]] / doubling the lamps would halve the current"),
                M("Uses data, e.g. current × number = 0.50, 0.76, 0.93, 1.04, 1.15 / 2 lamps would give 0.25 A but 0.38 A was measured"),
                M("These values are not constant, so the claim is [[incorrect]]"),
                M("The current falls by less than the claim predicts")
            ).Lead("Any three from:"),
            Calc("(c)", "Calculate the resistance of one lamp when there are four lamps in the circuit.", 3, "Ω",
                M("Total resistance = 12 ÷ 0.26 = [[46 Ω]]", "allow 46.2 Ω"),
                M("Divides by four: resistance of one lamp = 46.2 ÷ 4"),
                M("Evaluation: resistance = [[11.5 Ω]]", "allow 11–12 Ω; allow alternative method: voltage per lamp = 3.0 V, R = 3.0 ÷ 0.26")),
            Part("(d)", "With one lamp in the circuit, the resistance of the lamp is 24 Ω.<br>Explain why each lamp has a lower resistance when four lamps are connected.", 3,
                M("The 12 V is [[shared]] between the lamps, so each has a smaller voltage (3.0 V) across it"),
                M("The current is smaller, so less energy is transferred to each filament per second (lower power)"),
                M("The filament is at a [[lower temperature]]", "allow 'the filament is cooler'"),
                M("The ions in the metal [[vibrate]] less, so there are fewer collisions with electrons")
            ).Lead("Any three from:"),
            Calc("(e)", "Calculate the total energy transferred by the four lamps in 1.0 minute.", 3, "J",
                M("Charge: Q = I × t = 0.26 × 60 = [[15.6 C]]"),
                M("Recall and substitution: energy = charge × voltage = 15.6 × 12", "allow E = I × V × t = 0.26 × 12 × 60 for both of the first two marks"),
                M("Evaluation: energy = [[187 J]]", "allow 190 J; 3.1 J (using 1.0 minute as 1 s) scores 2 marks")
            ).Tip("Charge first (Q = It), then energy (E = QV) – always change minutes to seconds.")
        ).Img("t2-series-lamps").Lv(VeryHard),

        // ---------------------------------------------------------------- VeryHard – electric car charging (2.3, 2.4, 2.5, 2.6, 2.15, 2.21)
        Q(1, "Charging an electric car",
            "An electric car is charged at home from a charger connected to the 230 V a.c. mains supply. The current in the charging cable is 32 A.",
            Calc("(a)", "Calculate the power supplied by the home charger.", 2, "W",
                M("Recall and substitution: power = 32 × 230", "allow P = I × V"),
                M("Evaluation: power = [[7360 W]]", "allow 7400 W or 7.4 kW")),
            Calc("(b)", "The car's battery stores 2.16 × 10<sup>8</sup> J of energy when fully charged.<br>Use the formula<br>energy transferred = current × voltage × time<br>to calculate the minimum time needed to charge the battery fully from empty.<br>Give your answer in hours.", 4, "hours",
                M("Rearrangement: time = energy ÷ (current × voltage)"),
                M("Substitution: time = 2.16 × 10<sup>8</sup> ÷ (32 × 230)", "ECF from (a)"),
                M("Time = [[29 300 s]]", "allow 29 000–29 400 s"),
                M("Unit conversion: 29 300 ÷ 3600 = [[8.2 hours]]", "allow 8.1–8.2 hours")),
            Calc("(c)", "Calculate the charge that flows through the charging cable in this time.", 2, "C",
                M("Substitution: charge = 32 × 29 300", "ECF from (b); allow charge = 2.16 × 10<sup>8</sup> ÷ 230"),
                M("Evaluation: charge = [[9.4 × 10<sup>5</sup> C]]", "allow 940 000 C")),
            Calc("(d)", "A rapid charger at a motorway service station supplies a power of 50 kW at a d.c. voltage of 400 V.<br>Calculate the current in the rapid charger's cable.", 2, "A",
                M("Unit conversion and substitution: current = 50 000 ÷ 400"),
                M("Evaluation: current = [[125 A]]", "0.125 A scores 1 mark")),
            Part("(e)", "The cable of the rapid charger is much thicker than the cable of the home charger.<br>Explain why.", 3,
                M("The current in the rapid charger is much [[larger]] (about four times)", "ECF from (d)"),
                M("A larger current causes more [[heating]] in the wires / more energy transferred to the thermal store of the cable"),
                M("A thicker wire has a [[lower resistance]]"),
                M("So the temperature rise is smaller and the insulation will not melt / there is less risk of fire")
            ).Lead("Any three from:"),
            Part("(f)", "The home supply is a.c., but the battery must be charged with d.c.<br>State the difference between a.c. and d.c.", 1,
                M("a.c. repeatedly [[changes direction]]; d.c. flows in [[one direction]] only", "both needed for the mark"))
        ).Lv(VeryHard),
    ];
}
