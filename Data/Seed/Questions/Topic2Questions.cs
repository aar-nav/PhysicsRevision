using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic2Questions
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Q1 – mains safety, power, fuses
        Q(1, "Electric kettle and mains safety",
            "An electric kettle is plugged into the 230 V mains supply. The kettle has a power rating of 2.3 kW.",
            Part("(a)(i)", "State the equation linking power, current and voltage.", 1,
                M("power = current × voltage", "allow P = I × V and rearrangements, e.g. I = P ÷ V; do not accept P = I/V")),
            Calc("(a)(ii)", "Calculate the current in the kettle when it is switched on.", 3, "A",
                M("Unit conversion: 2.3 kW = [[2300 W]]"),
                M("Rearrangement and substitution: current = 2300 ÷ 230"),
                M("Evaluation: current = [[10 A]]", "allow full credit for correct answer with no working; 0.01 (A) scores 2 marks (power-of-ten error)")),
            Mcq("(b)", "Which statement about electricity supplies is correct?",
                [
                    "Mains electricity is direct current (d.c.); its direction never changes.",
                    "Mains electricity is alternating current (a.c.); its direction keeps reversing.",
                    "A battery supplies alternating current (a.c.).",
                    "A battery supplies a current that reverses direction 50 times each second."
                ], 'B',
                "Mains is a.c. – the current keeps changing direction. A is wrong because that describes d.c. C and D are wrong because a cell or battery supplies d.c., which flows in one direction only."),
            Part("(c)", "The kettle has a metal case that is connected to the earth wire. The plug contains a 13 A fuse.<br>Explain how the earth wire and the fuse protect the user if the live wire comes loose and touches the metal case.<br>In your answer, explain why a 13 A fuse is used rather than a 3 A or 5 A fuse.", 5,
                M("The metal case would become [[live]] / at a high voltage", "allow 'the case would give an electric shock'"),
                M("The [[earth wire]] gives a low-resistance path from the case to the ground"),
                M("So a [[large current]] flows (through the live and earth wires)", "allow 'current surges'"),
                M("The fuse [[melts]] / blows and breaks the circuit", "allow 'the fuse wire melts'; do not accept 'the fuse breaks' alone"),
                M("The fuse is in the [[live wire]], so the kettle is disconnected from the high voltage"),
                M("So the case is no longer live and the user does not get an electric shock"),
                M("The fuse rating must be [[just above]] the normal current of 10 A, so 13 A is used", "ECF from (a)(ii)"),
                M("A 3 A or 5 A fuse would melt even when the kettle is working normally")
            ).Lead("Any five from:").Tip("Say the fuse MELTS – examiners will not accept 'the fuse breaks' or 'trips'."),
            Calc("(d)", "The kettle is switched on for 3.0 minutes.<br>Use the formula<br>energy transferred = current × voltage × time<br>to calculate the energy transferred by the kettle.", 2, "J",
                M("Substitution with time in seconds: energy = 10 × 230 × 180", "ECF from (a)(ii); time must be converted: 3.0 min = 180 s"),
                M("Evaluation: energy = [[414 000 J]]", "allow 410 000 J or 4.1 × 10<sup>5</sup> J; 6900 J (using 3.0 min) scores 1 mark"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- Q2 – I–V characteristic practical
        Q(1, "Investigating a filament lamp",
            "A student investigates how the current in a filament lamp varies with the voltage across it. The diagram shows the circuit she uses.",
            Part("(a)", "Describe how the student should use this circuit to investigate how the current in the lamp varies with the voltage across it.", 5,
                M("MP1 Connect the [[ammeter in series]] with the lamp and the [[voltmeter in parallel]] across the lamp"),
                M("MP2 Adjust the [[variable resistor]] to change the voltage across the lamp"),
                M("MP3 Record the current from the ammeter [[and]] the voltage from the voltmeter", "both readings needed for the mark"),
                M("MP4 Take readings for at least [[five]] different voltages", "allow 'a range of voltages'"),
                M("MP5 Reverse the battery connections to obtain readings for negative voltages"),
                M("MP6 Repeat the readings and calculate a [[mean]] current for each voltage"),
                M("MP7 Wait for the readings to become steady before recording them"),
                M("MP8 Plot a graph of current (y-axis) against voltage (x-axis)", "allow 'draw an I–V graph'")
            ).Lead("Any five from:"),
            Part("(b)(i)", "State the equation linking voltage, current and resistance.", 1,
                M("voltage = current × resistance", "allow V = I × R and rearrangements")),
            Calc("(b)(ii)", "The graph shows the student's results.<br>Use the graph to calculate the resistance of the lamp when the voltage across it is 6.0 V.", 2, "Ω",
                M("Reads current from graph and substitutes: resistance = 6.0 ÷ [[0.30]]", "allow current read as 0.29–0.31 A"),
                M("Evaluation: resistance = [[20 Ω]]", "allow 19–21 Ω from a correct reading; allow full credit for correct answer with no working")).Img("t2-lamp-iv-graph"),
            Part("(c)", "The resistance of the lamp at 1.0 V is 10 Ω.<br>Explain why the resistance of the lamp increases as the voltage across it increases.", 3,
                M("A larger current flows / more energy is transferred to the filament each second"),
                M("Electrons [[collide]] with the ions / atoms in the metal filament"),
                M("Energy is transferred to the thermal store of the filament, so its [[temperature]] increases", "allow 'the filament gets hotter'"),
                M("The ions [[vibrate]] more, so there are more collisions with the electrons"),
                M("So it is harder for the electrons to flow / the current is opposed more")
            ).Lead("Any three from:").Tip("Link the rise in resistance to the filament getting HOTTER – that is the key idea."),
            Mcq("(d)", "The student repeats the experiment with a diode instead of the lamp.<br>Which statement describes the results she should obtain?",
                [
                    "The current is directly proportional to the voltage in both directions.",
                    "Current flows in one direction only, and rises steeply once the forward voltage is above a small value.",
                    "The current is the same size in both directions, but the graph gets less steep at higher voltages.",
                    "No current flows in either direction."
                ], 'B',
                "A diode has a very high resistance in the reverse direction, so current only flows one way. A describes a fixed resistor (or wire), C describes a filament lamp and D would only be true for an insulator.")
        ).Img("t2-iv-circuit").Lv(Hard),

        // ---------------------------------------------------------------- Q3 – series circuits, LDR, charge
        Q(1, "A light-sensing circuit",
            "The lamps in a house are all connected in parallel to the mains supply.",
            Part("(a)", "Give two reasons why lamps in a house are connected in parallel rather than in series.", 2,
                M("Each lamp gets the [[full]] mains voltage", "allow 'the lamps are all equally bright' / 'do not get dimmer when more are added'"),
                M("Each lamp can be switched on and off [[independently]]"),
                M("If one lamp breaks, the others [[stay on]]")
            ).Lead("Any two from:"),
            Calc("(b)(i)", "The diagram shows a circuit used in a light-sensing alarm. A 300 Ω resistor and a light-dependent resistor (LDR) are connected in series with a 9.0 V battery.<br>In bright light the resistance of the LDR is 450 Ω.<br>Calculate the current in the circuit in bright light.", 3, "A",
                M("Total resistance = 300 + 450 = [[750 Ω]]"),
                M("Substitution: current = 9.0 ÷ 750", "ECF from total resistance"),
                M("Evaluation: current = [[0.012 A]]", "allow 12 mA; 0.03 A (using 300 Ω only) or 0.02 A (using 450 Ω only) scores 1 mark")
            ).Img("t2-ldr-circuit").Tip("In a series circuit add the resistances first, then use the total in V = I × R."),
            Part("(b)(ii)", "State the equation linking charge, current and time.", 1,
                M("charge = current × time", "allow Q = I × t and rearrangements")),
            Calc("(b)(iii)", "The circuit is switched on for 5.0 minutes in bright light.<br>Calculate the charge that flows through the LDR in this time.", 3, "C",
                M("Unit conversion: 5.0 minutes = [[300 s]]"),
                M("Substitution: charge = 0.012 × 300", "ECF from (b)(i)"),
                M("Evaluation: charge = [[3.6 C]]", "allow full credit for correct answer with no working; 0.06 C (using minutes) scores 1 mark")),
            Part("(c)", "It becomes dark.<br>Explain what happens to the reading on the ammeter.", 2,
                M("The resistance of the LDR [[increases]] (in the dark)", "allow 'total resistance of the circuit increases'"),
                M("So the current / ammeter reading [[decreases]]", "do not award this mark if the LDR resistance is said to decrease")),
            Mcq("(d)", "The battery has a voltage of 9.0 V.<br>Which statement is correct?",
                [
                    "Each coulomb of charge that passes through the battery gains 9.0 J of energy.",
                    "9.0 C of charge flows through the battery each second.",
                    "The battery transfers 9.0 J of energy every second.",
                    "Each electron gains 9.0 J of energy from the battery."
                ], 'A',
                "Voltage is the energy transferred per unit charge, so 9.0 V = 9.0 J per coulomb. B describes a current of 9.0 A, C describes a power of 9.0 W, and D is wrong because one electron carries far less than 1 C of charge.")
        ).Lv(Medium),

        // ---------------------------------------------------------------- Q4 – electrostatics (Physics only)
        Q(2, "Charging insulators by friction",
            "A student investigates how insulating materials can be charged by friction. The diagram shows some of her apparatus.",
            Mcq("(a)", "Which of these materials is a good electrical conductor?",
                ["polythene", "copper", "rubber", "dry wood"], 'B',
                "Copper is a metal, so it has free electrons that can move through it. Polythene, rubber and dry wood are all insulators."),
            Part("(b)", "The student rubs a polythene rod with a woollen cloth. The rod becomes negatively charged.<br>Explain how the rod becomes negatively charged.", 2,
                M("[[Electrons]] are transferred (by friction) from the cloth to the rod", "do not accept 'negative charges' for this mark; reject any mention of protons or positive charges moving"),
                M("The rod now has [[more electrons]] than protons / has gained electrons", "allow 'the rod gains negative charge' only if electrons are mentioned in MP1")),
            Part("(c)", "The student hangs the charged polythene rod in the paper stirrup as shown in the diagram.<br>Describe how she can use this apparatus to find out whether a rod made of a different insulating material becomes positively or negatively charged when it is rubbed.", 4,
                M("MP1 Rub the test rod with a cloth (to charge it by [[friction]])"),
                M("MP2 Bring the rubbed test rod [[close to]] one end of the hanging polythene rod (without touching)"),
                M("MP3 Polythene rod is known to be negative / the stirrup lets it turn freely"),
                M("MP4 If the polythene rod moves away / is [[repelled]], the test rod is negative", "allow 'like charges repel'"),
                M("MP5 If the polythene rod moves towards it / is [[attracted]], the test rod is positive", "allow 'unlike charges attract'"),
                M("MP6 Repeat with rods of other materials / repeat to check the result")
            ).Lead("Any four from:").Tip("Repulsion is the only certain test for charge – a charged rod can also attract an uncharged object."),
            Part("(d)", "When an aircraft is refuelled, fuel flows quickly through a hose from a tanker.<br>Explain why refuelling can be dangerous, and how the danger is reduced.", 3,
                M("[[Friction]] between the fuel and the hose (or pipe) transfers electrons", "allow 'fuel rubs against the pipe'"),
                M("[[Charge]] builds up on the aircraft / tanker"),
                M("A [[spark]] can jump (to earth / between aircraft and tanker)"),
                M("The spark could ignite the fuel vapour, causing a fire / explosion"),
                M("The aircraft and tanker are connected to [[earth]] with a (bonding) wire", "allow 'earthed'"),
                M("So electrons flow to earth and the charge cannot build up")
            ).Lead("Any three from:"),
            Part("(e)", "Inkjet printers use electrostatic charge to direct droplets of ink onto paper.<br>Describe how charge is used to direct the ink droplets.", 2,
                M("The ink droplets are given a [[charge]] (as they leave the nozzle)"),
                M("They pass between [[charged plates]]", "allow 'deflecting plates'"),
                M("Droplets are attracted to the oppositely charged plate / repelled by the like-charged plate, so they are deflected"),
                M("Changing the charge on the plates controls where each droplet lands on the paper")
            ).Lead("Any two from:")
        ).Img("t2-charged-rods").Lv(Medium),
    ];
}
