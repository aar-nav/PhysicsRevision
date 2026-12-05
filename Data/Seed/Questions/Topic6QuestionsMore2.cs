using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic6QuestionsMore2
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------- EASY ----------------
        Q(1, "Force on a wire between magnets",
            "The figure shows a wire between the poles of two magnets. The current in the wire is coming out of the page.",
            Mcq("(a)", "In Fleming's left-hand rule, what does the first finger represent?",
                ["current", "force", "magnetic field", "motion"], 'C',
                "First finger = Field, seCond finger = Current, thuMb = Motion (force)."),
            Mcq("(b)", "What is the direction of the force on the wire?",
                ["upwards", "downwards", "to the left", "to the right"], 'A',
                "First finger points right (N to S), second finger points out of the page (current), so the thumb points upwards. The force is at right angles to the field, so it cannot be left or right (C, D)."),
            Part("(c)", "The current is reversed.<br>State the new direction of the force.", 1,
                M("[[Downwards]]", "ECF from (b): the opposite direction")),
            Part("(d)", "The current <em>and</em> the magnetic field are both reversed.<br>State the direction of the force.", 1,
                M("[[Upwards]] / the same as in (b)", "ECF from (b)")),
            Part("(e)", "The wire is turned so that it lies along the field, from the N pole to the S pole.<br>State the size of the force on the wire.", 1,
                M("[[Zero]] / there is no force", "allow 'no force because the current is parallel to the field'"))
        ).Img("t6-lhr-wire").Lv(Easy),

        Q(2, "Model railway transformer",
            "A model railway runs from the 230 V mains through a transformer. The transformer has 2300 turns on its primary coil and 120 turns on its secondary coil.",
            Mcq("(a)", "Which describes the structure of a transformer?",
                ["two coils of wire wound on an iron core",
                 "one coil of wire wound on a steel magnet",
                 "two coils of wire wound on a plastic tube",
                 "a coil of wire rotating in a magnetic field"], 'A',
                "A transformer has a primary and a secondary coil on the same soft iron core, which carries the changing magnetic field between them. A permanent steel magnet (B) gives no changing field, plastic (C) does not carry the field well, and D describes a generator."),
            Part("(b)", "State the equation linking the voltages across the coils and the numbers of turns on the coils.", 1,
                M("primary voltage ÷ secondary voltage = primary turns ÷ secondary turns", "allow V<sub>p</sub>/V<sub>s</sub> = N<sub>p</sub>/N<sub>s</sub> and rearrangements")),
            Calc("(c)", "Calculate the output voltage of the transformer.", 2, "V",
                M("Substitution and rearrangement: V<sub>s</sub> = 230 × 120 ÷ 2300"),
                M("Evaluation: V<sub>s</sub> = [[12 V]]", "allow full credit for correct answer with no working")),
            Part("(d)", "State whether this is a step-up or a step-down transformer. Give a reason.", 1,
                M("[[Step-down]], because the secondary has fewer turns / the output voltage is lower", "the mark needs both the answer and the reason")),
            Part("(e)", "Explain why the transformer would not work if a 12 V battery were connected to the primary coil.", 2,
                M("A battery gives [[direct current]] (d.c.)"),
                M("This produces a [[steady]] magnetic field in the core that does not change"),
                M("So [[no voltage]] is induced in the secondary coil")
            ).Lead("Any two from:")
        ).Lv(Easy),

        Q(1, "Inducing a current with a magnet",
            "A student connects a coil of wire to a centre-zero meter. She moves the north pole of a bar magnet into the coil, as shown in the figure.",
            Part("(a)", "State what the meter shows as the magnet moves into the coil.", 1,
                M("The needle [[moves]] / deflects to one side (a current is induced)")),
            Part("(b)", "The magnet is then held still inside the coil.<br>State what the meter shows.", 1,
                M("[[Zero]] / the needle returns to the centre")),
            Part("(c)", "The magnet is pulled out of the coil.<br>State what the meter shows.", 1,
                M("The needle moves in the [[opposite direction]]")),
            Part("(d)", "State two ways to make the needle move further.", 2,
                M("Move the magnet [[faster]]"),
                M("Use a [[stronger]] magnet"),
                M("Use a coil with more [[turns]]")
            ).Lead("Any two from:"),
            Mcq("(e)", "Which of these would <strong>not</strong> induce a voltage in the coil?",
                ["moving the coil towards the magnet while the magnet is held still",
                 "moving the magnet and the coil together at the same speed in the same direction",
                 "pulling the magnet out of the coil",
                 "spinning the magnet close to the end of the coil"], 'B',
                "A voltage is only induced when the magnetic field through the coil changes. If the magnet and coil move together, there is no relative movement and no change. In A, C and D the field through the coil changes.")
        ).Img("t6-magnet-coil-meter").Lv(Easy),

        // ---------------- MEDIUM ----------------
        Q(2, "High-voltage transmission",
            "A generator at a power station produces a voltage of 25 kV and a current of 20 000 A. A step-up transformer increases the voltage to 400 kV for the transmission cables. Assume the transformer is 100% efficient.",
            Part("(a)", "State the equation linking the input voltage, input current, output voltage and output current for a 100% efficient transformer.", 1,
                M("V<sub>p</sub> × I<sub>p</sub> = V<sub>s</sub> × I<sub>s</sub>", "allow input power = output power if written in terms of V × I; allow word equation")),
            Calc("(b)", "Calculate the current in the transmission cables.", 3, "A",
                M("Unit conversion: 25 kV = 25 000 V and 400 kV = 400 000 V", "allow the conversion to be implied by using the ratio 25 ÷ 400 correctly"),
                M("Substitution and rearrangement: I<sub>s</sub> = 25 000 × 20 000 ÷ 400 000"),
                M("Evaluation: I<sub>s</sub> = [[1250 A]]", "allow 1300 A; allow full credit for correct answer with no working")),
            Calc("(c)", "The primary coil has 1500 turns.<br>Calculate the number of turns on the secondary coil.", 2, "turns",
                M("Substitution and rearrangement: N<sub>s</sub> = 1500 × 400 ÷ 25"),
                M("Evaluation: N<sub>s</sub> = [[24 000]]", "allow full credit for correct answer with no working")),
            Part("(d)", "Explain why transmitting at 400 kV wastes less energy than transmitting at 25 kV.", 2,
                M("For the same power, the [[current]] is much [[smaller]] (16 times smaller)"),
                M("A smaller current causes less [[heating]] of the cables"),
                M("So less energy is wasted / transmission is more efficient")
            ).Lead("Any two from:").Tip("High voltage is not the goal in itself – it is the LOW CURRENT that cuts the heating losses.")
        ).Lv(Medium),

        Q(1, "Rolling rod on rails",
            "Two horizontal brass rails are connected to a d.c. supply. A light copper rod rests across the rails. Part of the rails lies between the poles of a horseshoe magnet, with the north pole directly above the rails and the south pole directly below them.\n\nWhen the switch is closed, the current in the rod flows from left to right, as seen by a student standing in front of the apparatus.",
            Mcq("(a)", "Which way does the rod roll?",
                ["towards the student", "away from the student", "upwards off the rails", "downwards into the rails"], 'B',
                "Field points down (N above to S below), current points to the right. Left-hand rule: first finger down, second finger right, so the thumb points away from the student. The force is at right angles to the field, so it cannot be up or down (C, D)."),
            Part("(b)", "Explain why the rod moves when the switch is closed.", 2,
                M("The current in the rod produces its own [[magnetic field]]"),
                M("This field [[interacts]] with the field of the magnet, producing a force on the rod (the motor effect)")),
            Part("(c)", "State two different changes that would make the rod roll the other way.", 2,
                M("[[Reverse the current]] (swap the supply connections)"),
                M("[[Reverse the magnetic field]] (turn the magnet upside down)", "do not accept doing both at once")),
            Part("(d)", "The student wants to investigate how the size of the current affects the force on the rod.<br>Describe how she could do this.", 3,
                M("Change the current using a [[variable resistor]] / variable supply"),
                M("Measure the current with an [[ammeter]]"),
                M("Measure the [[time]] for the rod to roll a fixed distance from rest (or measure its acceleration)", "a faster roll means a larger force"),
                M("Keep the same magnet, rod and rails / start the rod from the same position each time"),
                M("Repeat each current and calculate a mean")
            ).Lead("Any three from:")
        ).Lv(Medium),

        Q(1, "Wind turbine generator",
            "A small wind turbine turns a generator. In the generator a coil of wire rotates in a magnetic field.",
            Part("(a)", "Describe how rotating the coil produces a voltage.", 3,
                M("The blades turn the coil in the [[magnetic field]]"),
                M("The sides of the coil cut field lines / the field through the coil [[changes]]"),
                M("This [[induces]] a voltage across the coil"),
                M("Each side moves up then down through the field, so the voltage is alternating")
            ).Lead("Any three from:"),
            Part("(b)", "In large wind turbines the magnet rotates inside fixed coils instead.<br>Suggest one advantage of keeping the coils fixed.", 1,
                M("No [[slip rings]] or brushes are needed to connect to a moving coil", "allow 'less wear / no sparking at the contacts'; allow 'the output cables do not move'")),
            Calc("(c)", "On one day the generator gives a current of 15 A at 240 V.<br>Calculate the power output in kW.", 3, "kW",
                M("Equation: power = current × voltage", "may be seen in symbols"),
                M("Substitution: P = 15 × 240 (= 3600 W)"),
                M("Evaluation: P = [[3.6 kW]]", "allow 3600 W with no conversion for 2 marks only")),
            Part("(d)", "Explain why the output voltage is larger on a windier day.", 2,
                M("The coil rotates [[faster]]"),
                M("So the field through the coil changes [[more quickly]] / field lines are cut faster"),
                M("So a larger voltage is induced (and the frequency is higher)")
            ).Lead("Any two from:")
        ).Lv(Medium),

        // ---------------- HARD ----------------
        Q(2, "Field of a solenoid",
            "A solenoid is connected to a cell. Plotting compass P is placed near end X of the solenoid; its needle points as shown in the figure. Plotting compass Q is placed above the middle of the solenoid.",
            Part("(a)", "State whether end X is a north pole or a south pole. Give a reason.", 2,
                M("End X is a [[north]] pole"),
                M("The north end of compass P points [[away]] from X / field lines point away from a north pole", "the reason must refer to the compass")),
            Part("(b)", "State which way the north end of the needle in compass Q points.", 1,
                M("To the [[right]] / towards end Y", "ECF from (a)")),
            Part("(c)", "Describe the magnetic field pattern inside and outside the solenoid.", 3,
                M("Inside: field lines are [[straight]], [[parallel]] and equally spaced"),
                M("So the field inside is (strong and) [[uniform]]"),
                M("Outside: the pattern is the same shape as the field of a [[bar magnet]]"),
                M("Lines form closed loops from one end (N) around the outside to the other end (S)")
            ).Lead("Any three from:"),
            Part("(d)", "The wire is now bent into a single flat circular coil carrying a current.<br>Describe the magnetic field pattern of this coil.", 2,
                M("Close to the wire on each side of the coil, the field lines are [[circles]] around the wire"),
                M("The circles on the two sides go round in opposite directions"),
                M("Through the [[centre]] of the coil the field lines are (almost) [[straight]] and at right angles to the coil")
            ).Lead("Any two from:").Tip("A flat coil looks like a very short solenoid: circles near the wire, straight lines through the middle."),
            Part("(e)", "The cell is turned round.<br>State and explain what happens to the needle in compass P.", 2,
                M("The needle [[reverses]] / now points towards X"),
                M("Because the current is reversed, so the [[field is reversed]] / X becomes a south pole")),
            Part("(f)", "State one way to make the field of the solenoid stronger without changing the cell.", 1,
                M("Put a (soft) [[iron core]] inside the solenoid", "allow 'more turns in the same length'"))
        ).Img("t6-solenoid-compass").Lv(Hard),

        Q(2, "Transformer efficiency",
            "A transformer in the power supply for a desk lamp is connected to the 230 V mains. The lamp needs 12 V.\n\nWhen the lamp is on, the current in the primary coil is 0.50 A and the current in the secondary coil is 8.5 A. The primary coil has 1150 turns.",
            Part("(a)", "Describe the structure of this transformer.", 2,
                M("Two coils of (insulated) wire: a [[primary]] and a [[secondary]]"),
                M("Wound on the same (soft) [[iron core]]"),
                M("The secondary coil has fewer turns than the primary (step-down)")
            ).Lead("Any two from:"),
            Calc("(b)", "Calculate the number of turns on the secondary coil.", 2, "turns",
                M("Substitution and rearrangement: N<sub>s</sub> = 1150 × 12 ÷ 230"),
                M("Evaluation: N<sub>s</sub> = [[60]]", "allow full credit for correct answer with no working")),
            Calc("(c)", "Calculate the input power to the transformer.", 2, "W",
                M("Substitution: P = 230 × 0.50"),
                M("Evaluation: P = [[115 W]]")),
            Calc("(d)", "Calculate the efficiency of the transformer.", 3, null,
                M("Output power = 12 × 8.5 = [[102 W]]"),
                M("Substitution: efficiency = 102 ÷ 115", "ECF from (c)"),
                M("Evaluation: efficiency = [[0.89]] or [[89%]]", "allow 0.887 or 88.7%")),
            Part("(e)", "Explain why the output power is less than the input power.", 2,
                M("The currents in the coils [[heat]] the wires (because they have resistance)"),
                M("The iron core also heats up"),
                M("Energy is transferred to the [[surroundings]] by heating, so it is wasted")
            ).Lead("Any two from:").Tip("V<sub>p</sub>I<sub>p</sub> = V<sub>s</sub>I<sub>s</sub> only applies to a 100% efficient transformer.")
        ).Lv(Hard),

        // ---------------- VERY HARD ----------------
        Q(2, "Starter motor relay",
            "A car's starter motor needs a current of 150 A from the 12 V battery. The ignition switch in the car is connected to the coil of a relay by thin wires. The contacts of the relay are in the starter motor circuit, which uses thick cables. The figure shows the relay.",
            Part("(a)", "Explain how turning on the ignition switch makes the starter motor turn, and what happens when the ignition switch is turned off.", 6,
                M("Closing the ignition switch makes a small [[current]] flow in the relay coil"),
                M("The current produces a [[magnetic field]] and the iron core becomes [[magnetised]] (an electromagnet)"),
                M("The iron armature is [[attracted]] to the core"),
                M("The armature turns about the [[pivot]], stretching the spring"),
                M("The other end of the armature pushes the [[contacts]] together"),
                M("This completes the starter motor circuit, so a large current flows and the motor turns"),
                M("When the ignition switch is off, there is no current in the coil and the core [[loses its magnetism]]"),
                M("The [[spring]] pulls the armature back, the contacts open and the motor stops")
            ).Lead("Any six from:").Tip("Follow the chain in order: switch → coil current → electromagnet → armature → contacts → motor."),
            Calc("(b)", "Calculate the power of the starter motor.", 2, "W",
                M("Substitution: P = 150 × 12", "the student must recall P = I × V"),
                M("Evaluation: P = [[1800 W]]", "allow 1.8 kW")),
            Part("(c)", "Suggest why a relay is used rather than putting the ignition switch directly in the starter motor circuit.", 2,
                M("A small current in thin wires can [[control]] a [[large current]]"),
                M("Otherwise thick cables would be needed all the way to the ignition switch"),
                M("A switch carrying 150 A could spark / overheat / be [[dangerous]] for the driver")
            ).Lead("Any two from:"),
            Part("(d)", "Explain why the core and armature are made of iron and not steel.", 2,
                M("Iron is magnetically [[soft]], so it loses its magnetism when the current stops"),
                M("Steel would stay magnetised, so the armature would stay down / the contacts would stay closed and the motor would keep running"))
        ).Img("t6-relay").Lv(VeryHard),

        Q(2, "The aurora and charged particles",
            "The Sun gives out a stream of fast-moving charged particles, mainly protons and electrons, called the solar wind. When these particles reach the Earth's upper atmosphere near the poles they make it glow – the aurora.",
            Mcq("(a)", "Which particle feels <strong>no</strong> force from a magnetic field?",
                ["a proton moving at right angles to the field",
                 "an electron moving at 45° to the field",
                 "a proton moving parallel to the field",
                 "an electron moving at right angles to the field"], 'C',
                "A moving charged particle feels a force unless it moves parallel to the field. A, B and D are all moving across the field lines at some angle, so they feel a force."),
            Calc("(b)", "Particles in the solar wind travel at 400 km/s. The distance from the Sun to the Earth is 1.5 × 10<sup>11</sup> m.<br>Calculate the time taken for the particles to reach the Earth. Give your answer in days.", 3, "days",
                M("Unit conversion: 400 km/s = [[4.0 × 10<sup>5</sup> m/s]]"),
                M("Substitution: time = 1.5 × 10<sup>11</sup> ÷ 4.0 × 10<sup>5</sup> = 3.75 × 10<sup>5</sup> s"),
                M("Evaluation: 3.75 × 10<sup>5</sup> ÷ 86 400 = [[4.3 days]]", "allow 4.34 days; allow 3.75 × 10<sup>5</sup> s for 2 marks")),
            Part("(c)", "Explain why the aurora is usually seen near the North and South Poles and not near the equator.", 4,
                M("The Earth's magnetic field has the same shape as that of a [[bar magnet]]"),
                M("Near the equator the particles move [[across]] (at right angles to) the field lines"),
                M("So there is a [[force]] on them, at right angles to their motion, which [[deflects]] them away / stops them reaching the atmosphere"),
                M("Near the poles the field lines go almost straight down into the Earth"),
                M("So particles there move (almost) [[parallel]] to the field lines"),
                M("So they feel little or no force and can reach the atmosphere")
            ).Lead("Any four from:"),
            Part("(d)", "A proton and an electron enter the same magnetic field with the same velocity, at right angles to the field.<br>Compare the directions of the forces on them. Explain your answer.", 2,
                M("The forces are in [[opposite directions]] / they are deflected opposite ways"),
                M("Because they have [[opposite charges]], so the equivalent currents are in opposite directions")),
            Part("(e)", "The solar wind also contains some neutrons. Explain why the Earth's magnetic field does not deflect them.", 1,
                M("Neutrons have [[no charge]] / are uncharged"))
        ).Lv(VeryHard),

        Q(1, "Drop height and induced voltage",
            """
            A student drops a bar magnet through a coil of wire from different heights above the coil. A data logger records the peak voltage induced in the coil each time.

            <table><tr><th>drop height in m</th><td>0.10</td><td>0.20</td><td>0.40</td><td>0.80</td></tr><tr><th>peak voltage in V</th><td>0.20</td><td>0.28</td><td>0.40</td><td>0.57</td></tr></table>

            The student claims: <em>The peak voltage is directly proportional to the drop height.</em>
            """,
            Part("(a)", "Evaluate the student's claim. Use data from the table.", 3,
                M("If V were proportional to height, [[doubling]] the height would double the voltage"),
                M("Doubling the height from 0.20 m to 0.40 m only increases the voltage from 0.28 V to 0.40 V (about 1.4 times)"),
                M("Increasing the height four times (0.10 m to 0.40 m) only doubles the voltage", "allow 'voltage ÷ height is not constant (2.0, 1.4, 1.0, 0.71)'"),
                M("So the claim is [[not supported]] / the data do not show direct proportion")
            ).Lead("Any three from:"),
            Calc("(b)", "Calculate the speed of the magnet when it reaches the coil after falling 0.80 m.<br>Ignore air resistance. Use g = 10 N/kg.", 4, "m/s",
                M("Idea that [[GPE lost = KE gained]]: m × g × h = ½ × m × v<sup>2</sup>"),
                M("Substitution: v<sup>2</sup> = 2 × 10 × 0.80"),
                M("v<sup>2</sup> = 16"),
                M("Evaluation: v = [[4.0 m/s]]", "allow full credit for correct answer with no working")),
            Part("(c)", "A teacher suggests that the peak voltage is directly proportional to the <em>speed</em> of the magnet. The speed after falling 0.10 m is 1.4 m/s.<br>Use this and your answer to (b) to test the teacher's suggestion.", 3,
                M("0.20 ÷ 1.4 = [[0.14]]"),
                M("0.57 ÷ 4.0 = [[0.14]]", "ECF from (b)"),
                M("The ratio is the same, so the data [[support]] the teacher's suggestion", "allow 'speed increases 2.9 times and voltage increases 2.9 times'")),
            Part("(d)", "Explain why a faster-moving magnet induces a larger voltage.", 2,
                M("The magnetic field through the coil [[changes]] more [[quickly]] / field lines are cut at a greater rate"),
                M("A faster change in the field induces a larger voltage")),
            Part("(e)", "Suggest two improvements to make the results more reliable or accurate.", 2,
                M("[[Repeat]] each drop and calculate a [[mean]]"),
                M("Drop the magnet through a tube so it always passes through the centre of the coil"),
                M("Release the magnet from rest in the same orientation each time"),
                M("Use more drop heights (e.g. at least five) across a wider range")
            ).Lead("Any two from:").Tip("If y does not double when x doubles, it is not directly proportional – but it may still be proportional to something else.")
        ).Lv(VeryHard),
    ];
}
