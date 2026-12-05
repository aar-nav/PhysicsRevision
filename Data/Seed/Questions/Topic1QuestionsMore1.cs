using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic1QuestionsMore1
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Easy (Paper 1) – 7 marks
        Q(1, "Describing forces", "This question is about forces and the quantities used to describe them.",
            Mcq("(a)", "Which of these quantities is a vector?",
                ["energy", "force", "mass", "speed"], 'B',
                "Force has a size and a direction (e.g. 20 N to the left), so it is a vector. Energy, mass and speed have size only, so they are scalars."),
            Part("(b)", "Explain the difference between a scalar quantity and a vector quantity.", 2,
                M("A scalar quantity has [[magnitude]] (size) only", "allow 'size' for magnitude"),
                M("A vector quantity has magnitude and [[direction]]", "both marks can be scored from a correct pair of examples with directions shown, e.g. 'speed 5 m/s, velocity 5 m/s north'")),
            Part("(c)", "Name the type of force involved in each of these situations.<br>(i) A rubbed balloon sticks to a wall.<br>(ii) An apple falls from a tree.", 2,
                M("(i) [[electrostatic]] force", "allow 'force between charges'; do not accept 'static' alone"),
                M("(ii) [[gravitational]] force", "allow 'weight' or 'gravity'")),
            Part("(d)", "A force can change the speed of an object.<br>State two other effects that a force can have on an object.", 2,
                M("It can change the [[direction]] of motion", "allow 'make it turn'"),
                M("It can change the [[shape]] of the object", "allow 'stretch / squash / bend / deform it'"),
                M("It can make a stationary object start to move", "allow 'change its velocity'; do not allow 'change its speed' (given in the question)")
            ).Lead("Any two from:")
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 7 marks
        Q(1, "Walking to the shop", "A student walks from her house to a shop. On the way she waits at a road crossing.\n\nThe graph shows how her distance from home changes with time.",
            Part("(a)", "Describe her motion between 100 s and 200 s.", 1,
                M("She is [[stationary]]", "allow 'not moving' / 'stopped' / 'waiting at the crossing'; do not accept 'constant speed'")),
            Part("(b)", "State the equation linking average speed, distance moved and time taken.", 1,
                M("average speed = distance moved ÷ time taken", "allow v = s ÷ t; allow rearrangements")),
            Calc("(c)", "Use the graph to calculate her speed between 0 s and 100 s.", 2, "m/s",
                M("Substitution: speed = 150 ÷ 100"),
                M("Evaluation: speed = [[1.5 m/s]]", "allow full credit for correct answer with no working")
            ).Tip("The speed is the gradient of a distance–time graph: change in distance ÷ change in time."),
            Mcq("(d)", "In which section of the journey was she moving fastest?",
                ["0 s to 100 s", "100 s to 200 s", "200 s to 260 s", "her speed was the same in every section"], 'C',
                "The steepest part of a distance–time graph shows the greatest speed. From 200 s to 260 s she covers 150 m in 60 s (2.5 m/s), compared with 1.5 m/s at first and 0 m/s while waiting."),
            Calc("(e)", "Calculate her average speed for the whole journey from 0 s to 260 s.", 2, "m/s",
                M("Substitution: average speed = 300 ÷ 260"),
                M("Evaluation: average speed = [[1.2 m/s]]", "allow 1.15 m/s or 1.154 m/s; averaging the speeds of the sections scores 0")
            ).Tip("Average speed is TOTAL distance ÷ TOTAL time, including the time spent waiting.")
        ).Img("t1-walk-dt").Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Pushing a box", "A student pushes a box across a floor. The diagram shows the forces acting on the box at one instant.",
            Part("(a)", "State what is meant by friction.", 1,
                M("A force that [[opposes motion]]", "allow 'acts in the opposite direction to the movement'; allow 'resists motion'")),
            Calc("(b)", "Calculate the resultant horizontal force on the box and give its direction.", 3, "N",
                M("Substitution: resultant force = 80 − 30", "forces in opposite directions are subtracted"),
                M("Evaluation: resultant force = [[50 N]]"),
                M("Direction: to the [[right]]", "allow 'in the direction of the push'")),
            Mcq("(c)", "The box was at rest before the student pushed it.<br>Which of these describes the motion of the box while these forces act?",
                ["it stays at rest", "it moves at a constant speed", "it speeds up to the right", "it slows down"], 'C',
                "There is an unbalanced (resultant) force of 50 N to the right, so the box accelerates to the right. A constant speed or staying at rest needs a resultant force of zero."),
            Part("(d)", "Later, while the box is moving, the student reduces her push to 30 N. The friction stays at 30 N.<br>Describe the motion of the box now.", 1,
                M("It moves at a [[constant speed]] (in the same direction)", "allow 'constant velocity'; do not accept 'stops' or 'slows down'")
            ).Tip("Balanced forces do not mean 'stopped' – a moving object keeps moving at a steady speed.")
        ).Img("t1-box-forces").Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Weighing on the Moon", "An astronaut and her space suit have a total mass of 120 kg.\n\nThe gravitational field strength on Earth is 10 N/kg. The gravitational field strength on the Moon is 1.6 N/kg.",
            Part("(a)", "State the equation linking weight, mass and gravitational field strength.", 1,
                M("weight = mass × gravitational field strength", "allow W = m × g; allow rearrangements")),
            Calc("(b)", "Calculate the weight of the astronaut and her suit on Earth.", 2, "N",
                M("Substitution: weight = 120 × 10"),
                M("Evaluation: weight = [[1200 N]]", "allow full credit for correct answer with no working")),
            Calc("(c)", "On the Moon, a rock collected by the astronaut has a weight of 8.0 N.<br>Calculate the mass of the rock.", 2, "kg",
                M("Rearrangement and substitution: mass = 8.0 ÷ 1.6"),
                M("Evaluation: mass = [[5.0 kg]]", "allow 5 kg; using g = 10 N/kg (0.80 kg) scores 1 mark only")),
            Mcq("(d)", "What is the mass of the astronaut and her suit on the Moon?",
                ["0 kg", "19 kg", "120 kg", "1200 kg"], 'C',
                "Mass is the amount of matter in an object and does not change from place to place. Only the weight changes, because the gravitational field strength is different.")
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 7 marks
        Q(1, "Electric train", "An electric train starts from rest at a station. After 60 s it is travelling at 24 m/s.",
            Calc("(a)", "Calculate the acceleration of the train.", 2, "m/s²",
                M("Substitution: acceleration = (24 − 0) ÷ 60", "the equation a = (v − u) ÷ t must be recalled"),
                M("Evaluation: acceleration = [[0.40 m/s²]]", "allow 0.4 m/s²; allow full credit for correct answer with no working")),
            Part("(b)(i)", "State the equation linking unbalanced force, mass and acceleration.", 1,
                M("force = mass × acceleration", "allow F = m × a; allow rearrangements")),
            Calc("(b)(ii)", "The mass of the train is 250 000 kg.<br>Calculate the resultant force needed to give the train this acceleration.", 2, "N",
                M("Substitution: force = 250 000 × 0.40", "error carried forward (ECF) from (a)"),
                M("Evaluation: force = [[100 000 N]]", "allow 1.0 × 10⁵ N; allow full credit for correct answer with no working")),
            Part("(c)", "The driving force produced by the motors is larger than your answer to (b)(ii).<br>Explain why.", 2,
                M("[[Friction]] / [[air resistance]] act on the train", "allow 'resistive forces' / 'drag'"),
                M("These act in the opposite direction, so the driving force must be bigger to give the same [[resultant force]]", "allow 'resultant force = driving force − resistive forces'")
            )
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 2) – 6 marks
        Q(2, "Ten-pin bowling", "A bowling ball of mass 6.0 kg rolls along a lane at 5.0 m/s towards the pins.",
            Mcq("(a)", "Which of these is the unit of momentum?",
                ["kg m/s", "kg/m s", "N/m", "m/s²"], 'A',
                "Momentum = mass × velocity, so its unit is kg × m/s = kg m/s. N/m is the unit of spring stiffness and m/s² is the unit of acceleration."),
            Part("(b)", "State the equation linking momentum, mass and velocity.", 1,
                M("momentum = mass × velocity", "allow p = m × v; allow rearrangements")),
            Calc("(c)", "Calculate the momentum of the bowling ball.", 2, "kg m/s",
                M("Substitution: momentum = 6.0 × 5.0"),
                M("Evaluation: momentum = [[30 kg m/s]]", "allow 30 N s; allow full credit for correct answer with no working")),
            Part("(d)", "When the ball hits a pin, the ball exerts a force of 400 N on the pin.<br>Describe the force that the pin exerts on the ball.", 2,
                M("The force is [[400 N]]", "allow 'the same size'"),
                M("It acts in the [[opposite direction]]", "allow 'backwards' / 'towards the bowler'")
            ).Tip("Newton's third law: the two forces are equal and opposite and act on DIFFERENT objects.")
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 2) – 6 marks
        Q(2, "Tightening a nut", "A mechanic uses a spanner to tighten a nut. She pushes down on the end of the spanner with a force of 40 N, at right angles to the handle.",
            Part("(a)", "State the equation linking moment, force and perpendicular distance from the pivot.", 1,
                M("moment = force × perpendicular distance from the pivot", "allow M = F × d; allow rearrangements")),
            Calc("(b)", "Calculate the moment of the 40 N force about the centre of the nut.<br>Give the unit.", 3, null,
                M("Substitution: moment = 40 × 0.25"),
                M("Evaluation: moment = 10"),
                M("Unit: [[N m]]", "allow Nm or newton metre; do not accept N/m or J")),
            Part("(c)", "The nut is very stiff.<br>Suggest how the mechanic could produce a larger moment without pushing harder.", 1,
                M("Use a [[longer]] spanner / push [[further]] from the nut", "allow 'increase the distance from the pivot'")),
            Mcq("(d)", "The weight of the spanner can be thought of as acting at a single point.<br>What is this point called?",
                ["centre of gravity", "line of action", "pivot", "principle of moments"], 'A',
                "The weight of a body acts through its centre of gravity. The pivot is the point the object turns about, which here is the centre of the nut.")
        ).Img("t1-spanner").Lv(Easy),

        // ---------------------------------------------------------------- Medium (Paper 1) – 9 marks
        Q(1, "Toy car on a ramp", "A student investigates how the speed of a toy car at the bottom of a ramp depends on the height <em>h</em> of the top of the ramp.\n\nA card is fixed on top of the car. A light gate at the bottom of the ramp is connected to a data logger, which records the time for which the card blocks the light beam.",
            Part("(a)(i)", "State the independent variable in this investigation.", 1,
                M("The [[height]] of the ramp (<em>h</em>)", "allow 'number of blocks'")),
            Part("(a)(ii)", "State one variable the student should control.", 1,
                M("Same toy car / same mass of car"),
                M("Same starting position on the ramp / same distance travelled down the ramp"),
                M("Same ramp / same ramp surface"),
                M("Release the car without pushing it", "allow 'same initial speed (zero)'")
            ).Lead("Any one from:"),
            Part("(b)", "Describe how the student can use the light gate to find the speed of the car at the bottom of the ramp.", 4,
                M("Measure the [[length of the card]] with a ruler"),
                M("Release the car and record the [[time]] the card takes to pass through the light gate", "allow 'the time the beam is blocked'"),
                M("Speed = length of card ÷ time"),
                M("Repeat (at least 3 times) for each height and calculate a [[mean]] speed"),
                M("Measure the height <em>h</em> from the bench to the top of the ramp with a metre rule, keeping the rule vertical"),
                M("Repeat for at least five different heights")
            ).Lead("Any four from:"),
            Calc("(c)", "The card is 5.0 cm long. For one run, the data logger records a time of 0.040 s.<br>Calculate the speed of the car.", 3, "m/s",
                M("Unit conversion: 5.0 cm = 0.050 m"),
                M("Substitution: speed = 0.050 ÷ 0.040"),
                M("Evaluation: speed = [[1.25 m/s]]", "allow 1.3 m/s; 125 (cm/s not converted) scores 2 marks")
            ).Tip("Convert cm to m before dividing if the answer is wanted in m/s.")
        ).Img("t1-ramp-practical").Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 1) – 9 marks
        Q(1, "Stopping distances", "The table shows the thinking distance and braking distance for a car travelling at different speeds on a dry road.\n\n<table><tr><th>speed in m/s</th><th>thinking distance in m</th><th>braking distance in m</th></tr><tr><td>10</td><td>7</td><td>8</td></tr><tr><td>20</td><td>14</td><td>32</td></tr><tr><td>30</td><td>21</td><td>72</td></tr></table>",
            Part("(a)", "State what is meant by the stopping distance of a vehicle.", 1,
                M("The sum of the [[thinking distance]] and the [[braking distance]]", "allow 'the total distance travelled from seeing a hazard to stopping'")),
            Calc("(b)", "Calculate the stopping distance at 20 m/s.", 1, "m",
                M("[[46 m]]")),
            Calc("(c)", "Use the table to calculate the driver's reaction time.", 3, "s",
                M("Recall: average speed = distance ÷ time", "allow any correct row of the table"),
                M("Rearrangement and substitution: time = 14 ÷ 20"),
                M("Evaluation: reaction time = [[0.70 s]]", "allow 0.7 s; allow full credit for correct answer with no working")
            ).Tip("During the thinking time the car is still moving at its full speed."),
            Part("(d)", "Describe how the thinking distance and the braking distance change when the speed doubles from 10 m/s to 20 m/s.", 2,
                M("Thinking distance [[doubles]]", "allow 'is directly proportional to speed'"),
                M("Braking distance increases by [[four times]]", "allow 'quadruples'; allow 'more than doubles' for this mark")),
            Part("(e)", "State two factors, other than speed, that would increase the braking distance of the car.", 2,
                M("[[Wet]] or [[icy]] road", "allow 'oily / gravel / slippery road'"),
                M("[[Worn]] tyres", "allow 'bald tyres' / 'low tread'"),
                M("Worn or faulty brakes"),
                M("Greater [[mass]] of the car", "allow 'more passengers / heavy load'"),
                M("Driving downhill")
            ).Lead("Any two from:").Tip("Tiredness, alcohol and distractions affect THINKING distance, not braking distance.")
        ).Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 1) – 8 marks
        Q(1, "Stretching a rubber band", "A student investigates how the extension of a rubber band varies with the force applied to it.\n\nThe graph shows her results.",
            Part("(a)", "Explain how the graph shows that the rubber band does <strong>not</strong> obey Hooke's law.", 2,
                M("The graph is not a [[straight line]] (through the origin)", "allow 'the graph is curved'"),
                M("So the extension is not [[directly proportional]] to the force, e.g. doubling the force from 2 N to 4 N more than doubles the extension (4.5 cm to 11.0 cm)", "allow any correct pair of readings showing this")),
            Calc("(b)", "Use the graph to find the force needed to give an extension of 15.0 cm.", 1, "N",
                M("[[5.0 N]]", "allow 4.9 N to 5.1 N")),
            Part("(c)", "The student thinks that the rubber band behaves elastically.<br>Describe how she could check this.", 2,
                M("[[Remove]] all the masses / forces"),
                M("Measure the length again; if it returns to its [[original length]] the behaviour is elastic", "allow 'extension goes back to zero'")),
            Mcq("(d)", "For a metal spring, which part of the force–extension graph is associated with Hooke's law?",
                ["the whole graph", "the initial linear region", "the curved region at the end", "only the region after the spring is permanently stretched"], 'B',
                "Hooke's law (extension directly proportional to force) only applies to the first, straight-line part of the graph. Beyond the limit of proportionality the graph curves."),
            Part("(e)", "The student repeats the investigation with a metal wire instead of a rubber band. She uses a very long wire.<br>Explain why a long wire is used.", 2,
                M("The extension of a metal wire is very [[small]]"),
                M("A longer wire gives a [[larger extension]] (for the same force), which is easier to measure accurately", "allow 'smaller percentage uncertainty'")
            )
        ).Img("t1-rubber-band-graph").Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 1) – 8 marks
        Q(1, "Dropping and throwing a ball", "A student drops a tennis ball from rest out of a window. The ball falls 5.0 m to the ground.\n\nIgnore air resistance in parts (a) and (b). Use g = 10 N/kg, so the acceleration of a freely falling object is 10 m/s².",
            Calc("(a)", "Use the formula<br>(final speed)² = (initial speed)² + (2 × acceleration × distance moved)<br>to calculate the speed of the ball just before it hits the ground.", 3, "m/s",
                M("Substitution: v² = 0² + (2 × 10 × 5.0)"),
                M("v² = 100"),
                M("Evaluation: v = [[10 m/s]]", "allow full credit for correct answer with no working; 100 m/s (no square root) scores 2 marks")
            ).Tip("Don't forget to take the square root at the end."),
            Calc("(b)", "The student then throws the ball straight upwards with a speed of 8.0 m/s.<br>Calculate the maximum height the ball reaches above the point where it leaves her hand.", 3, "m",
                M("At the top the final speed is 0, and the acceleration is −10 m/s² (it slows down)", "allow use of 8.0² = 2 × 10 × s"),
                M("Rearrangement and substitution: s = 8.0² ÷ (2 × 10)"),
                M("Evaluation: s = [[3.2 m]]", "allow full credit for correct answer with no working")),
            Part("(c)", "In reality, the dropped ball in (a) hits the ground at a lower speed than you calculated.<br>Explain why.", 2,
                M("[[Air resistance]] acts upwards / opposes the motion", "allow 'drag' / 'friction with the air'"),
                M("So the [[resultant force]] is less than the weight, so the acceleration is less than 10 m/s²", "allow 'acceleration is smaller'")
            )
        ).Lv(Medium),
    ];
}
