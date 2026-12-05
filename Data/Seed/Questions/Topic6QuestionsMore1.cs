using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic6QuestionsMore1
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------- EASY ----------------
        Q(1, "Attraction and repulsion",
            "A student has two bar magnets and a box of small objects made from different metals.",
            Mcq("(a)", "Which of these metals is <strong>not</strong> a magnetic material?",
                ["iron", "nickel", "aluminium", "cobalt"], 'C',
                "Aluminium is not attracted to a magnet. Iron, nickel and cobalt (and steel, which is mostly iron) are magnetic materials."),
            Part("(b)", "The student holds the north pole of one magnet near the north pole of the other magnet.<br>State what happens.", 1,
                M("The magnets [[repel]] (push each other apart)", "allow 'like poles repel'; do not accept 'attract'")),
            Part("(c)", "A steel paper clip is attracted to <em>both</em> ends of a bar magnet. The student says this shows the paper clip is a magnet.<br>Explain why the student is wrong.", 2,
                M("A magnet attracts any unmagnetised [[magnetic material]], so attraction does not prove it is a magnet"),
                M("Either pole attracts an unmagnetised magnetic material"),
                M("Only [[repulsion]] would show that the paper clip is a magnet", "allow 'if it were a magnet, one end would be repelled by one of the poles'")
            ).Lead("Any two from:").Tip("Repulsion is the only sure test for a magnet – attraction happens with any magnetic material."),
            Mcq("(d)", "What does the arrow on a magnetic field line show?",
                ["the direction of the force on a north pole placed there",
                 "the direction of the force on a south pole placed there",
                 "the direction an electric current flows",
                 "where the magnetic field is weakest"], 'A',
                "Field lines show the direction a north pole would be pushed, so they go from N to S. A south pole is pushed the opposite way (B). Field lines are not currents (C), and the field is weakest where the lines are furthest apart, not shown by the arrow (D)."),
            Mcq("(e)", "Electromagnets are rated in watts. Which quantity is measured in watts?",
                ["current", "voltage", "power", "resistance"], 'C',
                "The watt (W) is the unit of power. Current is in amperes (A), voltage in volts (V) and resistance in ohms (Ω).")
        ).Lv(Easy),

        Q(1, "Field pattern between two bar magnets",
            "A student uses a plotting compass to find the magnetic field between two bar magnets placed in a line. The figure shows the field pattern. The facing ends of the magnets are labelled X and Y.",
            Part("(a)", "State the type of pole at end X and at end Y. Give a reason for your answer.", 2,
                M("X and Y are both [[north]] poles"),
                M("The field lines point [[away]] from X and Y / field lines go from north to south", "the reason mark needs a reference to the direction of the arrows")),
            Part("(b)", "State whether the two magnets attract or repel each other.", 1,
                M("They [[repel]]", "allow 'like poles repel'")),
            Part("(c)", "Describe the magnetic field at point P.", 1,
                M("There is [[no]] (resultant) magnetic field at P / the field is zero", "allow 'the fields cancel'; allow 'neutral point'")),
            Mcq("(d)", "Where is the magnetic field strongest?",
                ["at point P", "close to the poles of the magnets", "far away from both magnets", "beside the middle of each magnet"], 'B',
                "The field is strongest where the field lines are closest together, which is near the poles. At P there is no field (A), and the lines are spread out far from the magnets (C) and beside the middle of each magnet (D)."),
            Part("(e)", "The student turns the right-hand magnet round so that its south pole faces X, and moves it close to X.<br>Describe the magnetic field pattern between the two magnets now.", 1,
                M("Lines go straight across from X to the S pole, [[parallel]] and [[equally spaced]] – a uniform field", "allow 'straight, evenly spaced lines'")
            ).Tip("A uniform field has parallel, equally spaced field lines – you need opposite poles facing each other.")
        ).Img("t6-repelling-field").Lv(Easy),

        Q(2, "Building an electromagnet",
            "The figure shows a simple electromagnet made by a student. It is used to pick up steel paper clips.",
            Part("(a)", "Describe how the student should build this electromagnet.", 3,
                M("Wrap [[insulated wire]] around an iron nail (the [[core]])"),
                M("Use many [[turns]] of wire to make a coil"),
                M("Connect the ends of the coil to a cell / d.c. supply and a switch"),
                M("When the switch is closed a current flows in the coil and the nail becomes magnetised")
            ).Lead("Any three from:"),
            Part("(b)", "Explain why the wire must be insulated.", 1,
                M("So that the current flows around [[every turn]] of the coil and does not take a short cut through touching turns or through the nail", "allow 'to stop a short circuit'")),
            Part("(c)", "The student opens the switch.<br>State what happens to the paper clips.", 1,
                M("The paper clips [[fall off]] / are released", "allow 'the nail loses its magnetism and the clips drop'")),
            Part("(d)", "State two ways the student could make the electromagnet pick up more paper clips.", 2,
                M("Increase the [[current]] (e.g. add another cell)"),
                M("Use more [[turns]] of wire on the coil"),
                M("Wind the turns closer together on the same length of nail", "allow 'use a thicker iron core'")
            ).Lead("Any two from:").Tip("'Use a bigger battery' is too vague – say more current or more turns.")
        ).Img("t6-electromagnet").Lv(Easy),

        Q(2, "Magnetic fields around currents",
            "An electric current in a wire produces a magnetic field around the wire.",
            Mcq("(a)", "Which describes the magnetic field lines around a long, straight wire carrying a current?",
                ["straight lines parallel to the wire",
                 "circles centred on the wire",
                 "straight lines pointing outwards from the wire",
                 "there are no field lines around a wire"], 'B',
                "The field lines are concentric circles around the wire, in planes at right angles to it. The lines are not parallel to the wire (A) or radial (C), and a current always produces a field (D)."),
            Part("(b)", "State how the strength of the field changes further away from the wire.", 1,
                M("It gets [[weaker]] / the circles get further apart", "do not accept 'it stays the same'")),
            Part("(c)", "The wire is wound into a long coil called a solenoid.<br>State the shape of the magnetic field outside the solenoid.", 1,
                M("The same shape as the field of a [[bar magnet]]")),
            Part("(d)", "A plotting compass is placed just below a wire. When the current is switched on, the compass needle turns.<br>Explain why.", 2,
                M("The current produces a [[magnetic field]] around the wire"),
                M("The compass needle lines up with this field / is pushed by this field", "allow 'the needle is a magnet and feels a force from the field'")
            )
        ).Lv(Easy),

        // ---------------- MEDIUM ----------------
        Q(2, "Scrapyard crane",
            "A crane in a scrapyard uses a large electromagnet to lift old cars. The electromagnet is a coil of copper wire wound around an iron core. The coil is connected to a 400 V d.c. supply and the current in the coil is 25 A.",
            Part("(a)", "Explain how the electromagnet is used to pick up a car and then drop it in the right place.", 3,
                M("A current in the coil produces a [[magnetic field]]"),
                M("The iron core becomes magnetised, making the field much stronger"),
                M("The steel car has magnetism [[induced]] in it and is attracted to the electromagnet", "allow 'steel is a magnetic material so is attracted'"),
                M("When the current is [[switched off]], the field disappears and the car is released")
            ).Lead("Any three from:"),
            Part("(b)", "State the equation linking power, current and voltage.", 1,
                M("power = current × voltage", "allow P = I × V and rearrangements")),
            Calc("(c)", "Calculate the power of the electromagnet in kW.", 2, "kW",
                M("Substitution: P = 25 × 400 (= 10 000 W)"),
                M("Evaluation: P = [[10 kW]]", "allow 10 000 W seen with no conversion for 1 mark only")),
            Part("(d)", "Explain why the core is made of iron and not steel.", 2,
                M("Iron is magnetically [[soft]] – it loses its magnetism as soon as the current stops"),
                M("Steel is magnetically hard and would [[stay magnetised]], so the car would not drop / would stay attached")
            ).Tip("Soft = easy to magnetise AND easy to demagnetise. Hard = keeps its magnetism.")
        ).Lv(Medium),

        Q(2, "Investigating the strength of an electromagnet",
            """
            A student investigates how the number of turns on the coil of an electromagnet affects its strength. She winds wire around an iron nail, connects it to a power supply and counts how many identical paper clips the electromagnet can hold in a chain.

            Her results are shown in the table.

            <table><tr><th>number of turns</th><td>10</td><td>20</td><td>30</td><td>40</td><td>50</td></tr><tr><th>number of paper clips held</th><td>3</td><td>6</td><td>8</td><td>11</td><td>14</td></tr></table>
            """,
            Part("(a)", "State the independent variable and the dependent variable in this investigation.", 2,
                M("Independent: the [[number of turns]]"),
                M("Dependent: the [[number of paper clips]] held", "allow 'strength of the electromagnet'")),
            Part("(b)", "State two variables the student should keep the same.", 2,
                M("The [[current]] in the coil (checked with an ammeter)"),
                M("The same iron nail / core"),
                M("The same type and size of paper clips"),
                M("The same way of attaching the clips (e.g. to the point of the nail)")
            ).Lead("Any two from:").Tip("Current is the most important control variable – the student should use an ammeter and adjust it each time."),
            Part("(c)", "Write a conclusion for this investigation.", 2,
                M("As the number of turns [[increases]], the number of paper clips held increases"),
                M("The number of clips is roughly [[proportional]] to the number of turns – e.g. doubling 20 turns to 40 roughly doubles the clips (6 to 11)", "allow any correct reference to the data showing an approximately constant ratio")),
            Part("(d)", "Suggest why counting paper clips is not a very precise way to measure the strength of an electromagnet.", 1,
                M("You can only count [[whole]] paper clips, so small changes in strength are not detected", "allow 'each paper clip is a large step'")),
            Calc("(e)", "Predict the number of paper clips the electromagnet would hold with 60 turns.", 1, "paper clips",
                M("16 or 17", "allow any value from 16 to 17"))
        ).Lv(Medium),

        // ---------------- HARD ----------------
        Q(2, "Electron beam in a magnetic field",
            "A beam of electrons is fired from an electron gun into a region where there is a uniform magnetic field directed <strong>into</strong> the page, as shown in the figure. The electrons are moving at right angles to the field.",
            Mcq("(a)", "Which path does the electron beam follow in the magnetic field?",
                ["A", "B", "C", "it is pushed into the page"], 'C',
                "Electrons are negative, so the conventional current is to the LEFT. Left-hand rule: field into the page, current to the left, so the thumb (force) points downwards: path C. B is wrong because a charge moving across a field feels a force. The force is at right angles to the field, so it cannot be into the page (D)."),
            Part("(b)", "State the direction of the conventional current in the beam.", 1,
                M("To the [[left]] / [[opposite]] to the direction the electrons move")),
            Part("(c)", "The magnetic field is reversed so that it points out of the page.<br>State which path the beam now follows.", 1,
                M("Path [[A]]", "ECF from (a): the opposite of the path chosen in (a)")),
            Part("(d)", "The magnetic field is now turned so that it points from left to right, parallel to the beam.<br>Describe and explain what happens to the beam.", 2,
                M("The beam goes [[straight]] on / follows path B"),
                M("There is [[no force]] because the electrons are moving [[parallel]] to the field")
            ).Tip("A moving charge only feels a force if its motion is NOT parallel to the field."),
            Calc("(e)", "Before entering the field, the electrons travel 0.12 m in 4.0 × 10<sup>−9</sup> s.<br>Calculate the speed of the electrons.", 2, "m/s",
                M("Substitution: speed = 0.12 ÷ 4.0 × 10<sup>−9</sup>"),
                M("Evaluation: speed = [[3.0 × 10<sup>7</sup> m/s]]", "allow 30 000 000 m/s; allow full credit for correct answer with no working")),
            Part("(f)", "The magnetic force changes the direction of the electrons but does not change their speed.<br>Explain why.", 3,
                M("The force is always at [[right angles]] to the direction the electrons are moving"),
                M("There is no part of the force acting forwards or backwards along the motion"),
                M("So [[no work]] is done on the electrons", "allow 'no energy is transferred to them'"),
                M("So their [[kinetic energy]] (and speed) stays the same; only the direction changes")
            ).Lead("Any three from:")
        ).Img("t6-electron-beam").Lv(Hard),

        Q(1, "Moving-coil loudspeaker",
            "The figure shows a cross-section of a moving-coil loudspeaker. The coil is attached to a paper cone and sits in the gap between the poles of a permanent magnet. The coil is connected to an amplifier that supplies an alternating current.",
            Part("(a)", "Explain how the loudspeaker produces a sound wave when it is connected to the amplifier.", 6,
                M("An [[alternating current]] flows in the coil"),
                M("The current produces a [[magnetic field]] around the coil"),
                M("This field [[interacts]] with the field of the permanent magnet"),
                M("So there is a [[force]] on the coil (the motor effect)"),
                M("The force pushes the coil and cone outwards; when the current [[reverses]], the force reverses and pulls them inwards"),
                M("So the coil and cone [[vibrate]] backwards and forwards"),
                M("The cone vibrates at the same [[frequency]] as the alternating current"),
                M("The cone pushes on the air, making [[compressions]] and [[rarefactions]] – a longitudinal sound wave")
            ).Lead("Any six from:").Tip("Link each step: current → field → interaction → force → reversing force → vibration → sound wave in the air."),
            Part("(b)", "The loudspeaker is connected to a battery instead of the amplifier.<br>Explain why it does not produce a continuous sound.", 2,
                M("A d.c. current gives a [[constant]] force in [[one direction]]"),
                M("So the cone moves once (a click) and then stays still"),
                M("The cone does not [[vibrate]], so no sound wave is produced")
            ).Lead("Any two from:"),
            Part("(c)", "The frequency of the alternating current is increased from 200 Hz to 400 Hz.<br>State how the sound changes.", 1,
                M("The sound has a [[higher pitch]]", "allow 'higher frequency'; ignore louder")),
            Part("(d)", "Explain why increasing the size of the alternating current makes the sound louder.", 2,
                M("A larger current gives a [[larger force]] on the coil"),
                M("So the cone vibrates with a larger [[amplitude]]"),
                M("A larger amplitude sound wave is louder")
            ).Lead("Any two from:")
        ).Img("t6-loudspeaker").Lv(Hard),

        Q(1, "Magnet falling through a coil",
            "A bar magnet is dropped, north pole first, through a vertical coil of wire. The coil is connected to a data logger. The figure shows how the voltage across the coil changes with time.",
            Calc("(a)", "Use the graph to find the maximum positive voltage.", 1, "V",
                M("[[0.40 V]]", "allow 0.4 V")),
            Calc("(b)", "Use the graph to find the time between the positive peak and the negative peak.", 1, "s",
                M("0.15 − 0.10 = [[0.05 s]]", "allow 0.050 s")),
            Part("(c)", "Explain why a voltage is produced as the magnet falls into the coil.", 2,
                M("The [[magnetic field]] through the coil [[changes]] as the magnet moves into it", "allow 'the coil cuts the field lines of the magnet'"),
                M("This [[induces]] a voltage across the coil")),
            Part("(d)", "Explain why the second peak is negative.", 2,
                M("The magnet is now [[leaving]] the coil instead of entering it"),
                M("So the field through the coil is decreasing instead of increasing / changes in the opposite way"),
                M("So the induced voltage is in the [[opposite direction]]")
            ).Lead("Any two from:"),
            Part("(e)", "The second peak is larger than the first peak and lasts for a shorter time.<br>Explain why.", 3,
                M("The magnet [[accelerates]] as it falls (because of its weight / gravity)"),
                M("So it is moving [[faster]] when it leaves the coil than when it enters"),
                M("The field through the coil changes [[more quickly]], so a larger voltage is induced"),
                M("The magnet spends [[less time]] leaving the coil, so the peak is narrower")
            ).Lead("Any three from:").Tip("Faster change of field = bigger induced voltage. That idea explains most induction graphs."),
            Part("(f)", "Suggest one change to the experiment that would make both peaks larger.", 1,
                M("Drop the magnet from a [[greater height]]"),
                M("Use a [[stronger]] magnet"),
                M("Use a coil with more [[turns]]")
            ).Lead("Any one from:")
        ).Img("t6-drop-magnet-graph").Lv(Hard),

        // ---------------- VERY HARD ----------------
        Q(1, "A.C. generator output",
            "A simple a.c. generator has a rectangular coil that rotates at a steady rate between the poles of a magnet. The ends of the coil are connected through slip rings and brushes to a data logger. The figure shows the output voltage.",
            Calc("(a)", "Use the graph to find the peak output voltage.", 1, "V",
                M("[[6.0 V]]", "allow 6 V")),
            Calc("(b)", "Use the graph to find the time period of the output and calculate its frequency.", 3, "Hz",
                M("Time period from graph = [[0.040 s]]", "allow 0.04 s"),
                M("Substitution: frequency = 1 ÷ 0.040"),
                M("Evaluation: frequency = [[25 Hz]]", "ECF from an incorrect time period; allow full credit for correct answer with no working")),
            Part("(c)", "State how many complete turns the coil makes each second.", 1,
                M("[[25]] (one cycle of the output for each complete turn)", "ECF from (b)")),
            Part("(d)", "Explain why the output voltage is alternating.", 3,
                M("As the coil rotates, each side moves [[up]] through the field and then [[down]] through the field"),
                M("So the direction of the induced voltage [[reverses]] every half turn"),
                M("The [[slip rings]] keep each end of the coil connected to the same brush / output terminal", "allow 'there is no commutator to reverse the connections'"),
                M("So the output voltage changes direction / is a.c.")
            ).Lead("Any three from:"),
            Part("(e)", "The coil is now rotated twice as fast.<br>Describe how the graph would change.", 2,
                M("The peak voltage doubles to [[12 V]]", "ECF from (a)"),
                M("The time period halves to [[0.020 s]] / the frequency doubles to 50 Hz", "ECF from (b); allow 'twice as many cycles on the graph'")),
            Part("(f)", "The output voltage is zero at 0, 0.020 s and 0.040 s.<br>Explain why.", 2,
                M("At these instants the sides of the coil are moving [[parallel]] to the field lines", "allow 'the coil is at right angles to the field'"),
                M("So they are not cutting field lines / the field through the coil is momentarily not changing"),
                M("So [[no voltage]] is induced at that instant")
            ).Lead("Any two from:").Tip("Voltage depends on how fast the field through the coil is CHANGING, not on how much field there is.")
        ).Img("t6-ac-graph").Lv(VeryHard),

        Q(1, "Measuring the motor effect force",
            """
            A student uses the apparatus in the figure to measure the force on a current-carrying copper rod. Two magnets are fixed to a steel cradle on a top-pan balance. The rod passes between the magnets at right angles to the field. It is held in a clamp and does not touch the magnets or the balance. The rod is connected to a variable d.c. supply and an ammeter.

            With no current the balance reads 152.40 g. The student records the increase in the balance reading for different currents.

            <table><tr><th>current in A</th><td>0.0</td><td>1.0</td><td>2.0</td><td>3.0</td><td>4.0</td><td>5.0</td></tr><tr><th>increase in balance reading in g</th><td>0.00</td><td>0.48</td><td>0.96</td><td>1.30</td><td>1.92</td><td>2.40</td></tr></table>
            """,
            Part("(a)", "Explain why the balance reading increases when there is a current in the rod, even though the rod does not touch the magnets.", 3,
                M("The current in the rod is in a magnetic field, so there is a [[force]] on the rod (the motor effect)"),
                M("Here the force on the rod is upwards"),
                M("By [[Newton's third law]] the rod exerts an [[equal and opposite]] force on the magnets"),
                M("This force on the magnets is [[downwards]], so the magnets push harder on the balance")
            ).Lead("Any three from:").Tip("Forces come in pairs: the rod is pushed one way, the magnets are pushed the other way."),
            Part("(b)", "Identify the anomalous result and state what the student should do about it.", 2,
                M("The result at [[3.0 A]] (1.30 g) is anomalous", "the expected value is about 1.44 g"),
                M("[[Repeat]] the reading at 3.0 A / ignore it when drawing conclusions")),
            Part("(c)", "Write a conclusion for this investigation. Use data from the table in your answer.", 2,
                M("The increase in reading (force) is [[directly proportional]] to the current"),
                M("e.g. doubling the current from 1.0 A to 2.0 A doubles the increase from 0.48 g to 0.96 g / increase ÷ current is always 0.48 g per A", "allow any correct use of data excluding the anomaly")),
            Calc("(d)", "Calculate the size of the force on the rod when the current is 5.0 A.<br>Use g = 10 N/kg.", 3, "N",
                M("Unit conversion: 2.40 g = [[0.00240 kg]]", "−1 for a power-of-ten error"),
                M("Substitution: force = m × g = 0.00240 × 10"),
                M("Evaluation: force = [[0.024 N]]", "allow 2.4 × 10<sup>−2</sup> N; allow full credit for correct answer with no working")),
            Calc("(e)", "The student reverses the current and sets it to 2.0 A.<br>Predict the new balance reading.", 2, "g",
                M("The force on the magnets is now upwards, so the reading [[decreases]] by 0.96 g"),
                M("Evaluation: 152.40 − 0.96 = [[151.44 g]]", "allow full credit for correct answer with no working")),
            Part("(f)", "Explain why the rod must be at right angles to the magnetic field.", 1,
                M("This gives the [[maximum]] force / there would be [[no force]] if the rod were parallel to the field"))
        ).Img("t6-current-balance").Lv(VeryHard),

        Q(2, "Wireless phone charger",
            "A wireless charging pad contains a flat coil connected to an alternating supply. A mobile phone placed on the pad contains a second flat coil. There is no iron core linking the two coils.",
            Part("(a)", "Explain how a voltage is produced in the coil in the phone.", 3,
                M("An [[alternating current]] in the pad's coil produces a [[changing]] magnetic field"),
                M("This magnetic field passes through the coil in the phone"),
                M("The changing field [[induces]] an (alternating) voltage in the phone's coil")),
            Part("(b)", "Explain why the pad would not charge the phone if its coil were connected to a steady d.c. supply.", 2,
                M("A d.c. supply gives a [[steady]] magnetic field that does not change"),
                M("With [[no change]] in the field through the phone's coil, no voltage is induced", "allow 'only a brief voltage when switched on or off'")),
            Part("(c)", "Suggest why a wireless charger is less efficient than a transformer with an iron core.", 2,
                M("There is no [[iron core]] to carry the magnetic field from one coil to the other"),
                M("So some of the changing field does not pass through the phone's coil"),
                M("More energy is wasted, e.g. by [[heating]] the coils / surroundings")
            ).Lead("Any two from:"),
            Calc("(d)", "The pad takes a current of 0.70 A from a 19 V supply. The phone's battery receives a current of 2.0 A at 5.0 V.<br>Calculate the efficiency of the charger.", 4, null,
                M("Input power = 19 × 0.70 = [[13.3 W]]"),
                M("Useful output power = 5.0 × 2.0 = [[10 W]]"),
                M("Substitution: efficiency = 10 ÷ 13.3"),
                M("Evaluation: efficiency = [[0.75]] or [[75%]]", "allow 0.752 or 75.2%; ECF from incorrect powers")),
            Calc("(e)", "Calculate the energy wasted by the charger in 1.5 hours.", 2, "J",
                M("Wasted power = 13.3 − 10 = 3.3 W and time = 1.5 × 3600 = 5400 s", "ECF from (d)"),
                M("Evaluation: energy = 3.3 × 5400 = [[17 820 J]]", "allow 18 000 J or 1.8 × 10<sup>4</sup> J")
            ).Tip("Always convert hours to seconds before using energy = power × time.")
        ).Lv(VeryHard),
    ];
}
