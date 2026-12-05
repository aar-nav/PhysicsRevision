using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic1Questions
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Q1 (Paper 1) – 12 marks
        Q(1, "Skydiver", "A skydiver jumps from a hovering helicopter. The graph shows how her velocity changes from the moment she jumps until she lands.\n\nShe opens her parachute at 30 s.",
            Mcq("(a)", "Which of these quantities is a scalar?",
                ["acceleration", "force", "speed", "velocity"], 'C',
                "Speed has size (magnitude) only, so it is a scalar. Acceleration, force and velocity all have both size and direction, so they are vectors."),
            Part("(b)(i)", "State the equation linking acceleration, change in velocity and time taken.", 1,
                M("acceleration = change in velocity ÷ time taken", "allow a = (v − u) ÷ t or a = Δv ÷ t; allow rearrangements; allow 'speed' for velocity")),
            Calc("(b)(ii)", "The graph is a straight line for the first 3.0 s.<br>Use the graph to calculate the acceleration of the skydiver during the first 3.0 s.", 2, "m/s²",
                M("Substitution: acceleration = (30 − 0) ÷ 3.0", "allow any correct pair of readings from the straight section, e.g. 20 ÷ 2.0"),
                M("Evaluation: acceleration = [[10 m/s²]]", "allow full credit for correct answer with no working")
            ).Tip("Acceleration is the gradient of a velocity–time graph."),
            Part("(c)", "Explain the motion of the skydiver between 0 s and 40 s.\n\nYour answer should refer to the forces acting on her.", 6,
                M("At the start the only force acting on her is her [[weight]], so she accelerates at about 10 m/s²", "allow 'air resistance is zero / very small at first'"),
                M("As her speed increases, [[air resistance]] increases", "allow drag / friction from the air"),
                M("So the [[resultant force]] (weight − air resistance) decreases, so her acceleration decreases", "allow 'the gradient of the graph decreases'"),
                M("Eventually air resistance [[equals]] her weight", "allow 'the forces are balanced'"),
                M("The resultant force is zero, so she falls at a constant velocity – her [[terminal velocity]]", "allow 'acceleration is zero'"),
                M("When the parachute opens, the surface area increases so air resistance becomes [[greater than]] her weight", "allow 'air resistance increases suddenly'"),
                M("The resultant force is now upwards, so she [[decelerates]]", "allow 'slows down'"),
                M("As she slows down, air resistance decreases until it equals her weight again, giving a new, lower terminal velocity (6 m/s)")
            ).Lead("Any six from:").Tip("Always compare air resistance with weight and say what happens to the RESULTANT force."),
            Calc("(d)", "Use the graph to calculate the distance the skydiver falls between 35 s and 60 s.", 2, "m",
                M("Substitution: distance = area under the graph = 6.0 × 25", "allow 6 × (60 − 35)"),
                M("Evaluation: distance = [[150 m]]", "allow full credit for correct answer with no working")
            ).Tip("Distance travelled = area between a velocity–time graph and the time axis.")
        ).Img("t1-skydiver-vt").Lv(Hard),

        // ---------------------------------------------------------------- Q2 (Paper 1) – 11 marks
        Q(1, "Stretching a spring", "A student investigates how the extension of a spring depends on the force applied to it.\n\nShe hangs the spring from a clamp stand and adds 100 g slotted masses to it, one at a time. A metre rule is clamped vertically next to the spring.",
            Part("(a)", "Describe how the student should carry out the investigation.\n\nYou should include the measurements she should take and how she should use them.", 5,
                M("Measure the [[original length]] of the spring (with no masses) using the metre rule"),
                M("Add one mass and measure the [[new length]] of the spring"),
                M("Calculate the [[extension]] = new length − original length"),
                M("Repeat, adding one more mass each time, to get at least five readings"),
                M("Calculate the force from the weight of the masses using W = m × g", "allow '100 g gives a force of 1 N'"),
                M("Read the ruler at [[eye level]] / use a pointer on the spring, to avoid parallax error", "allow 'check the ruler is vertical using a set square'"),
                M("Plot a graph of extension against force")
            ).Lead("Any five from:").Tip("Extension is the INCREASE in length – not the new length."),
            Calc("(b)(i)", "The graph shows the student's results.<br>Use the graph to find the extension of the spring when the force is 2.4 N.", 1, "cm",
                M("[[4.8 cm]]", "allow 4.7 cm to 4.9 cm")
            ).Img("t1-spring-graph"),
            Part("(b)(ii)", "Describe the relationship between force and extension shown by the graph.", 2,
                M("Up to 4.0 N, the extension is [[directly proportional]] to the force", "allow 'straight line through the origin' or 'obeys Hooke's law'; 'extension increases as force increases' alone does not score"),
                M("Above 4.0 N, the extension increases by [[more]] for each extra newton / the graph curves upwards", "allow 'no longer proportional above about 4 N'")),
            Calc("(b)(iii)", "Calculate the total mass hanging on the spring when the force is 3.0 N.<br>Use g = 10 N/kg.", 2, "kg",
                M("Rearrangement: mass = weight ÷ g = 3.0 ÷ 10"),
                M("Evaluation: mass = [[0.30 kg]]", "allow 0.3 kg; allow 300 g if the unit on the answer line is changed")),
            Mcq("(c)", "When all the masses are removed, the spring goes back to its original length.<br>Which word describes this behaviour?",
                ["brittle", "elastic", "plastic", "rigid"], 'B',
                "Elastic behaviour is the ability of a material to recover its original shape after the deforming forces are removed. A plastic material stays permanently stretched, a brittle material snaps, and 'rigid' means it hardly changes shape at all.")
        ).Lv(Medium),

        // ---------------------------------------------------------------- Q3 (Paper 2) – 12 marks
        Q(2, "Car collisions and safety", "Cars are designed to protect the people inside them if there is a collision.",
            Mcq("(a)", "The stopping distance of a car is the thinking distance plus the braking distance.<br>Which of these increases the thinking distance but does <strong>not</strong> change the braking distance?",
                ["a wet road", "worn tyres", "a tired driver", "a heavier car"], 'C',
                "Tiredness increases the driver's reaction time, so the car travels further before the brakes are applied. A wet road, worn tyres and a heavier car all increase the braking distance instead."),
            Calc("(b)", "Car A has a mass of 1200 kg and is travelling at 15 m/s.<br>Calculate the momentum of car A.", 2, "kg m/s",
                M("Substitution: momentum = 1200 × 15", "the equation p = m × v must be recalled"),
                M("Evaluation: momentum = [[18 000 kg m/s]]", "allow 18 000 N s; allow full credit for correct answer with no working")),
            Calc("(c)", "Car A collides with a stationary car B of mass 800 kg. The two cars stick together and move off in the same direction that car A was travelling.<br>Calculate the velocity of the two cars just after the collision.", 3, "m/s",
                M("Idea that [[momentum is conserved]]: total momentum after = 18 000 kg m/s", "error carried forward (ECF) from (b)"),
                M("Substitution: 18 000 = (1200 + 800) × v"),
                M("Evaluation: v = [[9.0 m/s]]", "allow 9 m/s; allow full credit for correct answer with no working; using 800 kg instead of 2000 kg (22.5 m/s) scores 1 mark max")
            ).Tip("When objects stick together, add their masses for the momentum after the collision."),
            Mcq("(d)", "During the collision, car A exerts a force F on car B.<br>Which of these describes the force that car B exerts on car A?",
                ["zero", "smaller than F and in the same direction", "equal in size to F and in the opposite direction", "equal in size to F and in the same direction"], 'C',
                "Newton's third law: when two bodies interact, the forces they exert on each other are equal in size and opposite in direction. The forces act on different objects, so they do not cancel out."),
            Calc("(e)", "In a crash test, a dummy of mass 70 kg is travelling at 15 m/s. An airbag brings the dummy to rest in 0.12 s.<br>Use the formula<br>force = change in momentum ÷ time taken<br>to calculate the average force on the dummy.", 2, "N",
                M("Substitution: force = (70 × 15 − 0) ÷ 0.12", "allow 1050 ÷ 0.12"),
                M("Evaluation: force = [[8750 N]]", "allow 8800 N; ignore a minus sign; allow full credit for correct answer with no working")),
            Part("(f)", "Explain how a crumple zone reduces the force on the passengers during a collision.\n\nUse ideas about momentum in your answer.", 3,
                M("The crumple zone [[increases the time]] taken for the car (and passengers) to stop"),
                M("The [[change in momentum]] is the same", "allow 'the momentum lost is the same'"),
                M("So the [[rate of change of momentum]] is smaller", "allow 'momentum changes more slowly'"),
                M("Force = change in momentum ÷ time, so the force is [[smaller]]", "allow reference to the formula in (e)")
            ).Lead("Any three from:").Tip("Don't say the crumple zone 'absorbs the force' – it increases the time over which the momentum changes.")
        ).Lv(Medium),

        // ---------------------------------------------------------------- Q4 (Paper 2) – 12 marks
        Q(2, "Seesaws and planks", "The diagram shows a uniform seesaw balanced on a pivot at its centre.\n\nChild X has a weight of 300 N and sits 1.6 m from the pivot. Child Y has a weight of 400 N and sits a distance <em>d</em> from the pivot on the other side.",
            Calc("(a)", "Calculate the moment of child X about the pivot.<br>Give the unit.", 3, null,
                M("Substitution: moment = 300 × 1.6", "the equation moment = force × perpendicular distance from the pivot must be recalled"),
                M("Evaluation: moment = 480"),
                M("Unit: [[N m]]", "allow Nm or newton metre; do not accept N/m or J")),
            Calc("(b)", "The seesaw is balanced.<br>Calculate the distance <em>d</em>.", 2, "m",
                M("Substitution using the principle of moments: 400 × d = 480", "ECF from (a)"),
                M("Evaluation: d = [[1.2 m]]", "allow full credit for correct answer with no working")
            ).Tip("For balance: total clockwise moment = total anticlockwise moment about the pivot."),
            Part("(c)", "The seesaw has a weight of 250 N.<br>Explain why the weight of the seesaw was not needed in your calculation in (b).", 2,
                M("The weight acts through the [[centre of gravity]], which is at the pivot (because the seesaw is uniform)"),
                M("So its perpendicular distance from the pivot is zero, so its [[moment is zero]]", "allow 'it has no turning effect'")),
            Calc("(d)", "The second diagram shows a uniform plank of length 3.0 m and weight 120 N. It rests on two supports, P and Q, at its ends. A box of weight 600 N is placed on the plank 1.0 m from P.<br>Calculate the upward force on the plank from support Q.", 3, "N",
                M("Takes moments about P: total clockwise moment = (120 × 1.5) + (600 × 1.0) = 780 N m", "allow 1 mark for either moment correctly calculated (180 N m or 600 N m)"),
                M("Uses the principle of moments: F<sub>Q</sub> × 3.0 = 780"),
                M("Evaluation: F<sub>Q</sub> = [[260 N]]", "allow full credit for correct answer with no working")
            ).Img("t1-plank-bridge").Tip("Take moments about one of the supports – that support's force then has no moment."),
            Part("(e)", "The box is now slid slowly along the plank towards Q.<br>Describe how the upward forces from supports P and Q change.", 2,
                M("The force from Q [[increases]]"),
                M("The force from P [[decreases]]"),
                M("The total of the two upward forces stays the same (720 N)", "allow 'the sum of the forces equals the total weight'")
            ).Lead("Any two from:")
        ).Img("t1-seesaw").Lv(Hard),
    ];
}
