using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic6Questions
{
    public static IEnumerable<Question> All() =>
    [
        Q(1, "Magnets and magnetic fields",
            "Magnets are used in many everyday devices, from fridge doors to bicycle lights.",
            Mcq("(a)", "Which statement describes a magnetically soft material such as iron?",
                ["It is difficult to magnetise and keeps its magnetism.",
                 "It is easily magnetised and easily loses its magnetism.",
                 "It is never attracted to a magnet.",
                 "It can only be magnetised by an electric current."], 'B',
                "A soft magnetic material (e.g. iron) magnetises easily and loses its magnetism as soon as the field is removed. A describes a hard material such as steel. Iron IS attracted to magnets (C is wrong), and it can be magnetised by any magnetic field, not just by a current (D is wrong)."),
            Part("(b)", "Describe how a student could use a plotting compass to show the magnetic field pattern around a bar magnet.", 4,
                M("Place the magnet on a sheet of paper and [[draw around]] it"),
                M("Put the [[plotting compass]] next to one pole (e.g. the N pole) of the magnet"),
                M("Mark a [[dot]] on the paper at the end the compass needle points to"),
                M("[[Move]] the compass so its other end is at the dot, then mark a new dot; repeat until the compass reaches the other pole"),
                M("[[Join the dots]] with a smooth line and add an arrow from N to S"),
                M("Repeat from several different starting points around the magnet to draw more field lines")
            ).Lead("Any four from:").Tip("Field line arrows always point from the north pole towards the south pole."),
            Part("(c)", "Describe how two bar magnets can be arranged to produce a uniform magnetic field.", 2,
                M("[[Opposite poles]] (N and S) facing each other", "do not accept like poles facing"),
                M("Flat pole faces placed parallel and close together"),
                M("Field lines between them are [[parallel]] and [[equally spaced]]", "allow 'straight and evenly spaced'")
            ).Lead("Any two from:"),
            Part("(d)", "An unmagnetised iron nail is placed near the north pole of a bar magnet. The nail is attracted to the magnet.<br>Explain why.", 2,
                M("Magnetism is [[induced]] in the nail / the nail becomes a temporary magnet"),
                M("The end of the nail nearest the N pole becomes a [[south pole]]"),
                M("[[Opposite poles attract]]", "allow 'unlike poles attract'")
            ).Lead("Any two from:"),
            Part("(e)", "A bicycle dynamo contains a magnet that rotates inside a fixed coil of wire. The dynamo produces a voltage that lights the bicycle lamp.<br>Explain how the dynamo produces a voltage and describe the factors that affect the size of this voltage.", 3,
                M("As the magnet rotates, the [[magnetic field]] through the coil [[changes]]"),
                M("This [[induces]] a voltage across the coil", "allow 'generates'"),
                M("Faster rotation gives a larger voltage"),
                M("A stronger magnet gives a larger voltage"),
                M("More turns on the coil gives a larger voltage"),
                M("An iron core inside the coil gives a larger voltage")
            ).Lead("Any three from:").Tip("No change in the magnetic field through the coil means no induced voltage – a magnet sitting still inside a coil does nothing.")
        ).Lv(Medium),

        Q(1, "Electric motors",
            "Figure 1 shows a straight wire placed between the poles of two magnets. The current in the wire flows into the page.",
            Mcq("(a)", "Use the left-hand rule to determine the direction of the force on the wire.",
                ["towards the north pole", "towards the south pole", "upwards", "downwards"], 'D',
                "Left hand: First finger = Field (left to right, N to S), seCond finger = Current (into the page), thuMb = Motion, which points downwards. The force is always at right angles to both the field and the current, so it can never be towards either pole (A and B)."),
            Part("(b)", "Explain why there is a force on the wire.", 2,
                M("The current in the wire produces its own [[magnetic field]] around the wire"),
                M("This field [[interacts]] with the field of the magnets", "allow 'the two fields combine / push against each other'"),
                M("Producing a force on the wire – the motor effect", "allow this point only if linked to an interaction of fields")
            ).Lead("Any two from:"),
            Part("(c)", "Describe how the force on the wire would change if the current and the magnetic field were changed.", 2,
                M("A [[larger current]] gives a larger force"),
                M("A [[stronger]] magnetic field gives a larger force"),
                M("Reversing the current OR reversing the field [[reverses]] the direction of the force"),
                M("Reversing both the current and the field leaves the force in the [[same direction]]")
            ).Lead("Any two from:"),
            Part("(d)", "Figure 2 shows a simple d.c. motor.<br>Explain how the motor works and how it keeps turning in the same direction.", 6,
                M("A current flows through the coil from the d.c. supply via the [[brushes]]"),
                M("The current in the coil produces a magnetic field that interacts with the field of the magnets"),
                M("There is a [[force]] on each side of the coil (the motor effect), direction given by the left-hand rule"),
                M("The current flows in [[opposite directions]] in the two sides, so the forces are in opposite directions (one up, one down)"),
                M("This produces a [[turning effect]] / moment, so the coil rotates", "allow 'torque'"),
                M("The [[split-ring commutator]] reverses the current in the coil every [[half turn]]"),
                M("So the forces keep turning the coil the [[same way]] / it rotates continuously"),
                M("The brushes keep electrical contact with the commutator as it rotates"),
                M("The coil's momentum carries it past the vertical position, where there is no turning effect")
            ).Lead("Any six from:").Tip("The commutator is the key idea for the top marks – say WHAT it reverses (the current in the coil) and WHEN (every half turn).").Img("t6-dc-motor")
        ).Img("t6-wire-field").Lv(Hard),

        Q(2, "Transformers",
            "A mobile phone charger contains a transformer. The transformer is connected to the 230 V a.c. mains supply and gives an output voltage of 5.0 V.\n\nFigure 3 shows the structure of a transformer.",
            Part("(a)", "Explain how a transformer produces a voltage across its secondary coil.", 3,
                M("An [[alternating current]] flows in the primary coil", "allow a.c."),
                M("This produces a [[changing]] / alternating [[magnetic field]] in the core"),
                M("The [[iron core]] carries the changing magnetic field to the secondary coil", "allow 'links the coils'"),
                M("The changing field through the secondary coil [[induces]] an (alternating) voltage across it")
            ).Lead("Any three from:").Tip("A transformer only works with a.c. – a steady d.c. field does not change, so nothing is induced."),
            Part("(b)", "State the equation linking the voltages across the primary and secondary coils and the numbers of turns on the coils.", 1,
                M("primary voltage ÷ secondary voltage = primary turns ÷ secondary turns", "allow V<sub>p</sub>/V<sub>s</sub> = N<sub>p</sub>/N<sub>s</sub> and rearrangements")),
            Calc("(c)", "The primary coil has 4600 turns.<br>Calculate the number of turns on the secondary coil.", 2, "turns",
                M("Rearrangement and substitution: N<sub>s</sub> = 4600 × 5.0 ÷ 230"),
                M("Evaluation: N<sub>s</sub> = [[100]]", "allow full credit for correct answer with no working")),
            Calc("(d)", "The current in the secondary coil is 2.0 A.<br>Calculate the current in the primary coil.<br>Assume the transformer is 100% efficient.", 3, "A",
                M("Uses input power = output power: V<sub>p</sub> × I<sub>p</sub> = V<sub>s</sub> × I<sub>s</sub>", "allow implied by correct substitution"),
                M("Substitution and rearrangement: I<sub>p</sub> = (5.0 × 2.0) ÷ 230"),
                M("Evaluation: I<sub>p</sub> = [[0.043 A]]", "allow 0.0435 A or 43 mA; allow full credit for correct answer with no working")),
            Part("(e)", "In the National Grid, step-up transformers are used at power stations and step-down transformers are used near homes.<br>Explain why.", 3,
                M("Step-up transformers [[increase the voltage]] for transmission"),
                M("So the [[current]] in the cables is [[reduced]] (for the same power)"),
                M("A smaller current means [[less heating]] of the cables, so less energy is wasted", "allow 'more efficient transmission'"),
                M("Step-down transformers [[reduce the voltage]] to a [[safe]] level (230 V) for use in homes")
            ).Lead("Any three from:")
        ).Img("t6-transformer").Lv(Medium),
    ];
}
