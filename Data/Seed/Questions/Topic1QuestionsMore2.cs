using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic1QuestionsMore2
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Medium (Paper 1) – 9 marks
        Q(1, "Bus between two stops", "The graph shows how the velocity of a bus changes as it travels between two bus stops.",
            Part("(a)", "Describe the motion of the bus between 10 s and 40 s.", 1,
                M("It moves at a [[constant velocity]] of 12 m/s", "allow 'constant speed'; the value is not needed")),
            Calc("(b)", "Calculate the acceleration of the bus during the first 10 s.", 2, "m/s²",
                M("Substitution: acceleration = (12 − 0) ÷ 10", "the equation a = (v − u) ÷ t must be recalled; allow gradient of the graph"),
                M("Evaluation: acceleration = [[1.2 m/s²]]", "allow full credit for correct answer with no working")),
            Mcq("(c)", "What does the gradient of the graph between 40 s and 56 s represent?",
                ["the distance travelled by the bus", "the deceleration of the bus", "the speed of the bus", "the time taken to stop"], 'B',
                "The gradient of a velocity–time graph is the acceleration. Here the line slopes downwards, so it is a deceleration (0.75 m/s²). The distance is the area under the graph, not the gradient."),
            Calc("(d)", "Use the graph to calculate the total distance travelled by the bus between the two stops.", 3, "m",
                M("Area of the first triangle = ½ × 10 × 12 = 60 m", "allow any one area correct for this mark"),
                M("Area of the rectangle = 30 × 12 = 360 m and area of the last triangle = ½ × 16 × 12 = 96 m"),
                M("Evaluation: total distance = [[516 m]]", "allow 520 m; allow full credit for correct answer with no working; allow trapezium method ½ × (30 + 56) × 12")
            ).Tip("Split the area into triangles and rectangles – and use ½ × base × height for each triangle."),
            Calc("(e)", "Calculate the average speed of the bus between the two stops.", 2, "m/s",
                M("Substitution: average speed = 516 ÷ 56", "error carried forward (ECF) from (d)"),
                M("Evaluation: average speed = [[9.2 m/s]]", "allow 9.21 m/s")
            )
        ).Img("t1-bus-vt").Lv(Medium),

        // ---------------------------------------------------------------- Hard (Paper 1) – 12 marks
        Q(1, "Rocket launch", "A rocket has a total mass of 5.0 × 10⁵ kg at take-off. Its engines produce an upward thrust of 7.5 × 10⁶ N.\n\nUse g = 10 N/kg.",
            Part("(a)", "Explain why the rocket accelerates upwards when the engines are started.", 2,
                M("The thrust is [[greater than]] the weight", "allow 'upward force bigger than downward force'"),
                M("So there is an upward [[resultant force]]", "allow 'unbalanced force upwards'")),
            Calc("(b)", "Calculate the resultant force on the rocket at take-off.", 3, "N",
                M("Weight = 5.0 × 10⁵ × 10 = 5.0 × 10⁶ N", "W = m × g must be recalled"),
                M("Substitution: resultant force = 7.5 × 10⁶ − 5.0 × 10⁶"),
                M("Evaluation: resultant force = [[2.5 × 10⁶ N]]", "allow 2 500 000 N; allow full credit for correct answer with no working")),
            Calc("(c)", "Calculate the acceleration of the rocket at take-off.", 2, "m/s²",
                M("Substitution: a = 2.5 × 10⁶ ÷ 5.0 × 10⁵", "ECF from (b); F = m × a must be recalled"),
                M("Evaluation: a = [[5.0 m/s²]]", "using the thrust instead of the resultant force (15 m/s²) scores 0")),
            Calc("(d)", "Assume this acceleration stays constant.<br>Calculate the velocity of the rocket 20 s after take-off.", 2, "m/s",
                M("Rearrangement and substitution: v = u + at = 0 + (5.0 × 20)", "ECF from (c)"),
                M("Evaluation: v = [[100 m/s]]")),
            Part("(e)", "In fact the acceleration of the rocket increases as it rises, even though the thrust stays the same.<br>Explain why.", 3,
                M("The rocket burns [[fuel]], so its [[mass decreases]]"),
                M("So its [[weight]] decreases"),
                M("So the resultant force (thrust − weight) increases"),
                M("And a = F ÷ m: a larger resultant force acting on a smaller mass gives a larger acceleration", "allow 'smaller mass means more acceleration for the same force'"),
                M("Higher up, the air is thinner, so air resistance is less than it would otherwise be", "allow 'g decreases slightly with height'")
            ).Lead("Any three from:").Tip("Link each step: less mass → less weight → bigger resultant force → bigger acceleration.")
        ).Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 1) – 11 marks
        Q(1, "Tennis ball rolling across a hall", "A student investigates the motion of a tennis ball rolling across a sports hall floor.\n\nShe puts tape marks on the floor every 1.0 m. She rolls the ball and a friend uses a stopwatch to record the time at which the ball passes each mark.\n\n<table><tr><th>distance in m</th><td>0</td><td>1.0</td><td>2.0</td><td>3.0</td><td>4.0</td><td>5.0</td></tr><tr><th>time in s</th><td>0</td><td>0.8</td><td>1.7</td><td>2.7</td><td>3.9</td><td>5.3</td></tr></table>",
            Part("(a)", "The student plots a distance–time graph of these results.<br>Describe the shape of the graph and explain what it shows about the motion of the ball.", 2,
                M("The graph is a curve whose gradient [[decreases]]", "allow 'gets less steep' / 'levels off'"),
                M("The gradient is the speed, so the ball is [[slowing down]]", "allow 'decelerating'")),
            Calc("(b)", "Calculate the average speed of the ball over the whole 5.0 m.", 2, "m/s",
                M("Substitution: average speed = 5.0 ÷ 5.3"),
                M("Evaluation: average speed = [[0.94 m/s]]", "allow 0.943 m/s")),
            Calc("(c)", "Calculate the average speed of the ball between the 4.0 m mark and the 5.0 m mark.", 2, "m/s",
                M("Substitution: average speed = 1.0 ÷ (5.3 − 3.9) = 1.0 ÷ 1.4"),
                M("Evaluation: average speed = [[0.71 m/s]]", "allow 0.714 m/s")),
            Part("(d)", "Explain why the ball slows down.", 2,
                M("[[Friction]] with the floor and air resistance act on the ball", "allow 'rolling resistance' / 'drag'"),
                M("These forces [[oppose the motion]], so there is a resultant force backwards", "allow 'resultant force in the opposite direction to the motion'")),
            Part("(e)", "Evaluate the student's method and suggest how it could be improved.", 3,
                M("The times are short (about 1 s between marks), so the friend's [[reaction time]] causes a large uncertainty"),
                M("The friend cannot watch all the marks accurately / parallax when judging when the ball passes a mark"),
                M("Improvement: use [[light gates]] (with a data logger) at each mark"),
                M("Improvement: film the ball with a video camera, with a ruler / the marks and a timer in view, and analyse frame by frame"),
                M("Improvement: repeat the experiment and calculate mean times", "allow 'roll the ball from a ramp so the starting speed is the same each time'")
            ).Lead("Any three from:").Tip("An 'evaluate' answer needs a weakness AND a matching improvement.")
        ).Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 2) – 11 marks
        Q(2, "Ice skaters pushing apart", "Two ice skaters, A and B, stand still facing each other on smooth ice. They push against each other's hands and move apart.\n\nSkater A has a mass of 60 kg and skater B has a mass of 45 kg. Immediately after the push, skater A moves backwards at 1.5 m/s.",
            Part("(a)", "State the total momentum of the two skaters before they push.", 1,
                M("[[Zero]]", "allow 0 kg m/s")),
            Calc("(b)", "Calculate the velocity of skater B immediately after the push.", 3, "m/s",
                M("[[Momentum is conserved]], so the total momentum after the push is also zero", "allow 'momentum of A = momentum of B (in opposite directions)'"),
                M("Substitution: 60 × 1.5 = 45 × v"),
                M("Evaluation: v = [[2.0 m/s]] (in the opposite direction to A)", "allow 2 m/s; allow full credit for correct answer with no working")),
            Part("(c)", "Use Newton's third law to explain why the skaters move in opposite directions.", 3,
                M("A pushes on B, and B pushes on A with a force that is [[equal]] in size"),
                M("The two forces act in [[opposite directions]]"),
                M("The forces act on [[different]] skaters, so they do not cancel"),
                M("So each skater has a resultant force on them and accelerates in the direction of the force on them")
            ).Lead("Any three from:"),
            Calc("(d)", "The push lasts 0.30 s.<br>Use the formula<br>force = change in momentum ÷ time taken<br>to calculate the average force on skater A.", 2, "N",
                M("Substitution: force = (60 × 1.5 − 0) ÷ 0.30 = 90 ÷ 0.30"),
                M("Evaluation: force = [[300 N]]", "allow full credit for correct answer with no working")),
            Calc("(e)", "As skater A glides backwards at 1.5 m/s, she catches a stationary bag of mass 15 kg and holds on to it.<br>Calculate her velocity just after catching the bag.", 2, "m/s",
                M("Substitution: 60 × 1.5 = (60 + 15) × v", "allow 90 = 75 × v"),
                M("Evaluation: v = [[1.2 m/s]]", "allow full credit for correct answer with no working")
            ).Tip("After catching the bag, the skater and bag move together – add their masses.")
        ).Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 2) – 11 marks
        Q(2, "Tower crane", "The diagram shows a tower crane. Treat the top of the tower as the pivot.\n\nThe counterweight has a weight of 40 000 N. The jib (the horizontal arm) has a weight of 20 000 N. A load of weight 12 000 N hangs from a trolley at a distance <em>d</em> from the tower.",
            Part("(a)", "State the principle of moments.", 2,
                M("When an object is [[balanced]] / in equilibrium", "allow 'not turning'"),
                M("the total [[clockwise]] moment about a pivot = the total [[anticlockwise]] moment about the same pivot", "allow 'sum of' for 'total'")),
            Calc("(b)", "Calculate the moment of the counterweight about the pivot.", 2, "N m",
                M("Substitution: moment = 40 000 × 6.0"),
                M("Evaluation: moment = [[240 000 N m]]", "allow 2.4 × 10⁵ N m")),
            Calc("(c)", "Calculate the distance <em>d</em> at which the load must hang for the crane to be balanced.", 3, "m",
                M("Moment of the jib = 20 000 × 3.0 = 60 000 N m"),
                M("Principle of moments: 12 000 × d + 60 000 = 240 000", "ECF from (b)"),
                M("Evaluation: d = [[15 m]]", "ignoring the jib's weight (d = 20 m) scores 1 mark max")),
            Part("(d)", "Explain why the weight of the jib must be included in the calculation.", 2,
                M("The weight of the jib acts through its [[centre of gravity]]"),
                M("This is not at the pivot (it is 3.0 m away), so the jib's weight has a [[moment]] about the pivot", "allow 'has a turning effect'")),
            Calc("(e)", "The crane now lifts a heavier load of weight 18 000 N.<br>Calculate the new distance from the tower at which this load must hang for the crane to be balanced.", 2, "m",
                M("Substitution: 18 000 × d = 240 000 − 60 000 = 180 000"),
                M("Evaluation: d = [[10 m]]", "allow full credit for correct answer with no working")
            ).Tip("Heavier loads must be moved closer to the tower so that their moment stays the same.")
        ).Img("t1-crane").Lv(Hard),

        // ---------------------------------------------------------------- Very hard (Paper 1) – 14 marks
        Q(1, "Braking distance and speed", "Road safety engineers measured the braking distance of a car of mass 1400 kg on a dry road at different speeds. The graph shows their results.",
            Calc("(a)", "Use the graph and the formula<br>(final speed)² = (initial speed)² + (2 × acceleration × distance moved)<br>to calculate the deceleration of the car when it brakes from 30 m/s.", 3, "m/s²",
                M("Reads braking distance at 30 m/s = 60 m"),
                M("Substitution: 0² = 30² + (2 × a × 60), so a = −900 ÷ 120"),
                M("Evaluation: deceleration = [[7.5 m/s²]]", "ignore the minus sign; allow full credit for correct answer with no working")),
            Calc("(b)", "Calculate the braking force on the car.", 2, "N",
                M("Substitution: F = 1400 × 7.5", "ECF from (a); F = m × a must be recalled"),
                M("Evaluation: F = [[10 500 N]]", "allow 11 000 N")),
            Part("(c)", "A student says, 'If you double your speed, your braking distance doubles.'<br>Use the graph to explain why the student is wrong.", 2,
                M("At 15 m/s the braking distance is 15 m, but at 30 m/s it is 60 m", "allow any correct pair of readings where the speed doubles"),
                M("So doubling the speed makes the braking distance [[four times]] as big", "allow 'braking distance is proportional to speed²'")),
            Calc("(d)", "A driver travelling at 25 m/s on this road sees a fallen tree 60 m ahead. The driver's reaction time is 0.80 s.<br>Use calculations and the graph to decide whether the car stops before reaching the tree.", 4, null,
                M("Thinking distance = 25 × 0.80 = [[20 m]]"),
                M("Braking distance from the graph at 25 m/s = 42 m", "allow 41 m to 43 m; allow calculation 25² ÷ (2 × 7.5) = 41.7 m"),
                M("Stopping distance = 20 + 42 = 62 m", "ECF from the two distances"),
                M("62 m is greater than 60 m, so the car does [[not]] stop in time / hits the tree", "the conclusion must match the calculated stopping distance")
            ).Tip("Always add the thinking distance – the car travels at full speed before the brakes are even pressed."),
            Part("(e)", "The engineers repeat the tests on a wet road.<br>Describe and explain how the graph for the wet road would be different.", 3,
                M("There is less [[friction]] (grip) between the tyres and the road"),
                M("So the maximum braking force is smaller"),
                M("So the deceleration is smaller (a = F ÷ m)"),
                M("So the braking distance at each speed is [[greater]] – the curve lies above the dry-road curve / is steeper", "allow 'still a curve through the origin, but higher'")
            ).Lead("Any three from:")
        ).Img("t1-braking-graph").Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 1) – 12 marks
        Q(1, "Testing a metal wire", "A student investigates how the extension of a long copper wire varies with the load on it, using the apparatus shown.\n\nShe adds 1.0 kg masses one at a time and measures the position of the marker each time. Her results are shown below.\n\n<table><tr><th>load in N</th><td>0</td><td>10</td><td>20</td><td>30</td><td>40</td><td>50</td><td>60</td></tr><tr><th>extension in mm</th><td>0</td><td>0.50</td><td>1.00</td><td>1.62</td><td>2.00</td><td>2.50</td><td>3.40</td></tr></table>",
            Part("(a)", "Identify the anomalous result and suggest a reason for it.", 2,
                M("The extension at [[30 N]] (1.62 mm) is anomalous", "it should be about 1.50 mm"),
                M("Reason: misreading the scale / parallax error / the wire had a kink that straightened out / the marker slipped", "allow any sensible measurement error")),
            Part("(b)", "Use the data to estimate the load at which the wire stops obeying Hooke's law.<br>Explain how you used the data.", 3,
                M("Up to 50 N the extension increases by [[0.50 mm]] for every 10 N", "allow 'extension is directly proportional to load up to 50 N'"),
                M("Between 50 N and 60 N the extension increases by 0.90 mm, which is more than 0.50 mm"),
                M("So the limit of proportionality is between [[50 N and 60 N]]", "allow 'just above 50 N'")),
            Part("(c)", "The student removes all the masses. The marker does not return to its original position: the extension is now 0.40 mm.<br>Explain what this shows about the wire.", 2,
                M("The wire has been [[permanently]] stretched / deformed"),
                M("So it has not behaved [[elastically]] – it has gone past its elastic limit", "allow 'it has behaved plastically'")),
            Part("(d)", "The metre rule has a scale marked in millimetres.<br>Evaluate the use of the metre rule to measure these extensions and suggest an improvement.", 3,
                M("The rule can only be read to [[1 mm]] (its resolution)"),
                M("The extensions are only a few millimetres (0.50 mm per 10 N), so the readings are not precise enough to show 0.50 mm changes", "allow 'large percentage uncertainty'"),
                M("Improvement: use a [[vernier scale]] / a travelling microscope", "allow 'use a magnifying glass to read the marker against the scale'"),
                M("Improvement: use a longer wire so the extensions are larger"),
                M("Improvement: use a thinner wire so the extensions are larger")
            ).Lead("Any three from:"),
            Part("(e)", "Describe two safety precautions the student should take.", 2,
                M("Wear [[safety goggles]], in case the wire snaps and whips back", "allow 'eye protection'"),
                M("Place a box of sand / soft mat under the masses, or keep feet clear, in case the masses fall"),
                M("Clamp the bench / pulley firmly so it cannot tip")
            ).Lead("Any two from:")
        ).Img("t1-wire-apparatus").Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 2) – 13 marks
        Q(2, "Returning a tennis serve", "A tennis ball of mass 60 g travels towards a player at 20 m/s. The player hits it straight back so that it leaves the racket at 30 m/s in the opposite direction.\n\nThe ball is in contact with the racket for 5.0 ms.",
            Calc("(a)", "Calculate the change in momentum of the ball.", 3, "kg m/s",
                M("Unit conversion: 60 g = 0.060 kg"),
                M("Change in velocity = 30 − (−20) = [[50 m/s]] because the ball reverses direction", "allow 0.060 × 30 − 0.060 × (−20)"),
                M("Evaluation: change in momentum = [[3.0 kg m/s]]", "0.060 × 10 = 0.60 kg m/s (direction ignored) scores 1 mark for the conversion")
            ).Tip("Velocity is a vector: if the ball reverses, one of the velocities must be negative."),
            Calc("(b)", "Use the formula<br>force = change in momentum ÷ time taken<br>to calculate the average force exerted on the ball by the racket.", 3, "N",
                M("Unit conversion: 5.0 ms = 0.0050 s"),
                M("Substitution: force = 3.0 ÷ 0.0050", "ECF from (a)"),
                M("Evaluation: force = [[600 N]]", "allow full credit for correct answer with no working")),
            Calc("(c)", "Calculate the average acceleration of the ball while it is in contact with the racket.", 2, "m/s²",
                M("Substitution: a = 600 ÷ 0.060 or a = 50 ÷ 0.0050", "ECF from (a) or (b)"),
                M("Evaluation: a = [[10 000 m/s²]]", "allow 1.0 × 10⁴ m/s²")),
            Part("(d)", "Describe the force that the ball exerts on the racket during the contact.", 2,
                M("It has the same size, [[600 N]]", "ECF from (b)"),
                M("It acts in the [[opposite direction]] (towards the player)", "allow reference to Newton's third law for one mark if no value given")),
            Part("(e)", "A coach tells the player to 'follow through' so that the racket stays in contact with the ball for longer.<br>Explain how this can make the ball leave the racket faster, even if the force on the ball is the same.", 3,
                M("Force = change in momentum ÷ time, so change in momentum = force × [[time]]"),
                M("A longer contact time with the same force gives a [[larger change in momentum]]"),
                M("The mass of the ball is constant, so a larger change in momentum means a larger change in [[velocity]]", "allow 'the ball leaves with more momentum, so it is faster'")
            )
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 2) – 12 marks
        Q(2, "Lorry crossing a bridge", "A uniform bridge of length 20 m and weight 2.0 × 10⁵ N rests on two supports, A and B, at its ends.\n\nA lorry of weight 1.2 × 10⁵ N drives across the bridge from A to B. The centre of gravity of the lorry is a horizontal distance <em>x</em> from A.",
            Calc("(a)", "When <em>x</em> = 5.0 m, calculate the upward force on the bridge from support B.", 3, "N",
                M("Takes moments about A: clockwise moments = (2.0 × 10⁵ × 10) + (1.2 × 10⁵ × 5.0) = 2.6 × 10⁶ N m", "allow 1 mark for either moment correct (2.0 × 10⁶ N m or 6.0 × 10⁵ N m)"),
                M("Principle of moments: F<sub>B</sub> × 20 = 2.6 × 10⁶"),
                M("Evaluation: F<sub>B</sub> = [[1.3 × 10⁵ N]]", "allow 130 000 N; allow full credit for correct answer with no working")
            ).Tip("Take moments about A – the force at A then has no moment and drops out."),
            Calc("(b)", "Calculate the upward force from support A when <em>x</em> = 5.0 m.", 2, "N",
                M("Total upward force = total weight = 3.2 × 10⁵ N, so F<sub>A</sub> = 3.2 × 10⁵ − 1.3 × 10⁵", "ECF from (a)"),
                M("Evaluation: F<sub>A</sub> = [[1.9 × 10⁵ N]]", "allow 190 000 N")),
            Part("(c)", "Describe how the forces from supports A and B change as the lorry drives from A to B.<br>Include values in your answer.", 3,
                M("The force from A [[decreases]] and the force from B [[increases]]", "both needed"),
                M("When the lorry is at A, F<sub>A</sub> = 2.2 × 10⁵ N and F<sub>B</sub> = 1.0 × 10⁵ N; when it is at B the values are swapped"),
                M("Each force changes steadily (linearly) with <em>x</em>"),
                M("The [[sum]] of the two forces stays constant at 3.2 × 10⁵ N", "allow 'total equals total weight'")
            ).Lead("Any three from:"),
            Part("(d)", "An engineer says that each support must be able to provide an upward force of at least 2.2 × 10⁵ N.<br>Explain why the engineer is correct.", 2,
                M("The force on a support is [[greatest]] when the lorry is directly above that support"),
                M("Then that support carries all of the lorry's weight plus half the bridge's weight: 1.2 × 10⁵ + 1.0 × 10⁵ = 2.2 × 10⁵ N")),
            Part("(e)", "Explain why the weight of the bridge can be treated as acting at its midpoint.", 2,
                M("The weight of a body acts through its [[centre of gravity]]"),
                M("The bridge is [[uniform]], so its centre of gravity is at its centre (10 m from each support)")
            )
        ).Img("t1-bridge-lorry").Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 1) – 13 marks
        Q(1, "Landing on Mars", "A space probe lands a robot vehicle on Mars. The lander has a mass of 600 kg. The gravitational field strength on Mars is 3.7 N/kg.\n\nMars has a very thin atmosphere.",
            Calc("(a)", "Calculate the weight of the lander on Mars.", 2, "N",
                M("Substitution: W = 600 × 3.7", "W = m × g must be recalled"),
                M("Evaluation: W = [[2220 N]]", "allow 2200 N")),
            Part("(b)", "The lander first falls using a parachute. It reaches a terminal velocity of about 80 m/s, which is much higher than it would be with the same parachute on Earth.<br>Explain why the lander reaches a terminal velocity, and why it is so high on Mars.", 3,
                M("Air resistance (drag) [[increases]] as the lander speeds up"),
                M("Terminal velocity is reached when air resistance [[equals]] the weight, so the resultant force is zero"),
                M("Mars's atmosphere is thin, so the air resistance at any given speed is much [[smaller]]"),
                M("So the lander must be moving much faster before air resistance becomes as large as its weight")
            ).Lead("Any three from:"),
            Calc("(c)", "Rocket engines are then used to slow the lander from 80 m/s to rest, with a constant deceleration of 8.0 m/s².<br>Use the formula<br>(final speed)² = (initial speed)² + (2 × acceleration × distance moved)<br>to calculate the height above the ground at which the rockets must be started so that the lander stops just as it reaches the ground.", 3, "m",
                M("Substitution: 0² = 80² + (2 × (−8.0) × s)"),
                M("Rearrangement: s = 6400 ÷ 16"),
                M("Evaluation: s = [[400 m]]", "allow full credit for correct answer with no working")),
            Calc("(d)", "Calculate the thrust the rocket engines must produce to give this deceleration.<br>Ignore air resistance and any change in the mass of the lander.", 3, "N",
                M("Resultant (upward) force needed = 600 × 8.0 = 4800 N", "F = m × a must be recalled"),
                M("Thrust − weight = resultant force, so thrust = 4800 + 2220", "ECF from (a)"),
                M("Evaluation: thrust = [[7020 N]]", "allow 7000 N; 4800 N alone scores 1 mark")),
            Part("(e)", "Engineers tested the lander's engines on Earth, using the same thrust and the same 600 kg mass.<br>Explain why the deceleration on Earth would be much smaller. Use g = 10 N/kg.", 2,
                M("The weight on Earth is much larger: 600 × 10 = [[6000 N]]"),
                M("So the upward resultant force is only 7020 − 6000 = 1020 N, giving a deceleration of only about 1.7 m/s²", "allow 'resultant force is much smaller, so deceleration is smaller (a = F ÷ m)' without values")
            ).Tip("The thrust has to support the weight first – only the extra force decelerates the lander.")
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 1) – 12 marks
        Q(1, "Lift in a tall building", "A lift (elevator) carries passengers upwards from the ground floor. The total mass of the lift and passengers is 800 kg.\n\nThe graph shows how the velocity of the lift changes during the journey. Use g = 10 N/kg.",
            Calc("(a)", "Calculate the height through which the lift rises.", 3, "m",
                M("Area during speeding up = ½ × 2.0 × 4.0 = 4.0 m; area during slowing down = ½ × 4.0 × 4.0 = 8.0 m", "allow either triangle correct for this mark"),
                M("Area at constant speed = 10 × 4.0 = 40 m"),
                M("Evaluation: height = [[52 m]]", "allow trapezium ½ × (10 + 16) × 4.0; allow full credit for correct answer with no working")),
            Calc("(b)", "Calculate the tension in the lift cable during the first 2.0 s.", 4, "N",
                M("Acceleration from the gradient = 4.0 ÷ 2.0 = 2.0 m/s²"),
                M("Resultant force = 800 × 2.0 = 1600 N"),
                M("Weight = 800 × 10 = 8000 N"),
                M("Evaluation: tension = 8000 + 1600 = [[9600 N]]", "tension = 1600 N scores 2 marks; tension = 6400 N scores 3 marks")
            ).Tip("When the lift accelerates upwards, the upward force must be bigger than the weight."),
            Part("(c)", "State the tension in the cable between 2.0 s and 12 s.<br>Explain your answer.", 2,
                M("Tension = [[8000 N]]", "allow 'equal to the weight'"),
                M("The lift moves at constant velocity, so the [[resultant force is zero]]", "allow 'no acceleration, so forces are balanced'")),
            Part("(d)", "A passenger stands on bathroom scales in the lift. The scales measure the upward force they exert on the passenger.<br>Explain how the reading on the scales compares with the passenger's weight during each part of the journey.", 3,
                M("0 – 2.0 s: the reading is [[greater than]] the weight, because there is an upward resultant force (upward acceleration)"),
                M("2.0 – 12 s: the reading [[equals]] the weight, because the velocity is constant / resultant force is zero"),
                M("12 – 16 s: the reading is [[less than]] the weight, because the lift decelerates so the resultant force is downwards")
            ).Tip("For each stage: acceleration direction → resultant force direction → compare the upward force with the weight.")
        ).Img("t1-lift-vt").Lv(VeryHard),
    ];
}
