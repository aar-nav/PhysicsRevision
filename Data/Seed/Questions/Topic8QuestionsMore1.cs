using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic8QuestionsMore1
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- units and the structure of the universe
        Q(1, "The scale of the universe",
            "This question is about the universe and the units used in astrophysics.",
            Mcq("(a)", "What is a galaxy?",
                [
                    "a cloud of gas and dust in which stars form",
                    "a star with planets orbiting it",
                    "a large collection of billions of stars",
                    "a large collection of billions of universes"
                ], 'C',
                "A galaxy is a huge group of billions of stars held together by gravity. A is a nebula, B is a solar system, and D is wrong because the universe contains the galaxies, not the other way round."),
            Part("(b)", "Name the galaxy that our Solar System is in.", 1,
                M("The [[Milky Way]]")),
            Part("(c)", "State what the universe is made up of.", 1,
                M("A large collection of billions of [[galaxies]]", "do not accept 'stars and planets' alone")),
            Mcq("(d)", "Which of these is the unit of gravitational field strength?",
                ["N", "N/kg", "kg/N", "m/s"], 'B',
                "Gravitational field strength is the force on each kilogram, so it is measured in newtons per kilogram (N/kg). N is the unit of force (weight), kg/N is upside down and m/s is the unit of speed."),
            Part("(e)", "Name the quantity that is measured in m/s<sup>2</sup>.", 1,
                M("[[Acceleration]]", "allow 'gravitational field strength' – 1 N/kg is the same as 1 m/s<sup>2</sup>"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- W = mg on Mars
        Q(1, "A rover on Mars",
            "A robot rover is sent from the Earth to explore the surface of Mars. The rover has a mass of 900 kg.",
            Part("(a)", "State the equation linking weight, mass and gravitational field strength.", 1,
                M("weight = mass × gravitational field strength", "allow W = m × g or rearrangements; do not accept units in place of quantities")),
            Calc("(b)", "The gravitational field strength on the Earth is 10 N/kg.<br>Calculate the weight of the rover on the Earth.", 2, "N",
                M("Substitution: weight = 900 × 10"),
                M("Evaluation: weight = [[9000 N]]", "allow full credit for correct answer with no working")),
            Calc("(c)", "The gravitational field strength on Mars is 3.7 N/kg.<br>Calculate the weight of the rover on Mars.", 2, "N",
                M("Substitution: weight = 900 × 3.7"),
                M("Evaluation: weight = [[3330 N]]", "allow 3300 N")),
            Mcq("(d)", "What is the mass of the rover when it is on Mars?",
                ["less than 900 kg", "900 kg", "more than 900 kg", "0 kg"], 'B',
                "Mass is the amount of matter in the rover, so it does not change when the rover moves to another planet. Only its weight changes, because g is different on Mars.")
             .Tip("Mass stays the same everywhere – it is the weight that changes from planet to planet.")
        ).Lv(Easy),

        // ---------------------------------------------------------------- weight–mass graph on another planet
        Q(1, "Weighing masses on another planet",
            "A space probe lands on a planet. A robot arm hangs different masses from a force meter and measures their weights.<br>The graph shows the results.",
            Part("(a)", "Name a piece of equipment, other than a force meter, that can be used to measure weight.", 1,
                M("[[Newtonmeter]]", "allow spring balance; do not accept 'scales' or 'top-pan balance' (these measure mass)")),
            Part("(b)", "Use the graph to find the weight of a 2.5 kg mass on this planet.", 1,
                M("Weight = [[9.2 N]]", "allow any value from 9.0 N to 9.5 N")),
            Calc("(c)", "Use the graph to calculate the gravitational field strength on this planet.", 3, "N/kg",
                M("Reads a pair of values from the best-fit line, e.g. 18.5 N at 5.0 kg", "allow any correct pair of values from the line (not from a single cross that is off the line)"),
                M("Substitution: g = weight ÷ mass = 18.5 ÷ 5.0", "allow gradient of the line"),
                M("Evaluation: g = [[3.7 N/kg]]", "allow any value from 3.6 to 3.8 N/kg")
            ).Tip("The gravitational field strength is the gradient of a weight–mass graph."),
            Part("(d)", "The table shows the gravitational field strength on four bodies in the Solar System.<br><table><tr><th>body</th><th>gravitational field strength in N/kg</th></tr><tr><td>Moon</td><td>1.6</td></tr><tr><td>Mars</td><td>3.7</td></tr><tr><td>Venus</td><td>8.9</td></tr><tr><td>Jupiter</td><td>25</td></tr></table>Use your answer to (c) to identify the planet the probe landed on.", 1,
                M("[[Mars]]", "ECF from (c) – allow the body in the table with g closest to the answer to (c)")),
            Part("(e)", "Explain why the gravitational field strength on Jupiter is much greater than on the Earth.", 2,
                M("Jupiter has a much larger [[mass]] (than the Earth)", "do not accept 'Jupiter is bigger' alone"),
                M("A greater mass produces a [[stronger]] gravitational field / a bigger gravitational force on each kilogram", "allow 'more mass means more gravity'"))
        ).Img("t8-weight-mass-graph").Lv(Medium),

        // ---------------------------------------------------------------- artificial satellites
        Q(1, "Two satellites in orbit",
            "The diagram shows two artificial satellites, A and B, in circular orbits around the Earth.<br>Satellite B is a geostationary satellite. It takes 24 hours to complete one orbit.",
            Mcq("(a)", "What is the direction of the gravitational force on satellite A?",
                [
                    "in the direction the satellite is moving",
                    "towards the centre of the Earth",
                    "away from the centre of the Earth",
                    "opposite to the direction the satellite is moving"
                ], 'B',
                "Gravity always pulls the satellite towards the centre of the Earth. This force is at right angles to the motion, which is why the satellite keeps turning in a circle instead of flying off in a straight line."),
            Calc("(b)", "Use the formula<br>orbital speed = (2 × π × orbital radius) ÷ time period<br>to calculate the orbital speed of satellite B in m/s.", 3, "m/s",
                M("Unit conversion: 24 hours = 24 × 3600 = [[86 400 s]]"),
                M("Substitution: orbital speed = (2 × π × 4.2 × 10<sup>7</sup>) ÷ 86 400"),
                M("Evaluation: orbital speed = [[3100 m/s]]", "allow 3050 m/s or 3054 m/s; 1.1 × 10<sup>7</sup> m/s (time in hours) scores 2 marks")),
            Calc("(c)", "Satellite A has an orbital speed of 7500 m/s.<br>Calculate the time taken for satellite A to complete one orbit. Give your answer in minutes.", 4, "minutes",
                M("Rearrangement: time period = (2 × π × orbital radius) ÷ orbital speed"),
                M("Substitution: time period = (2 × π × 7.0 × 10<sup>6</sup>) ÷ 7500"),
                M("Evaluation: time period = [[5860 s]]", "allow 5864 s"),
                M("Unit conversion: 5860 ÷ 60 = [[98 minutes]]", "allow 97.7 minutes; ECF from incorrect value in seconds")
            ).Tip("Rearrange the formula before you substitute – and remember the answer must be in minutes."),
            Part("(d)", "Satellite A moves at a constant speed, but it is accelerating.<br>Explain how this is possible.", 2,
                M("The [[direction]] of motion is always changing", "allow 'it is moving in a circle'"),
                M("So its [[velocity]] is changing (and acceleration is the rate of change of velocity)", "allow 'velocity is a vector'"),
                M("There is a resultant force (gravity) acting towards the centre of the Earth")
            ).Lead("Any two from:")
        ).Img("t8-satellite-orbits").Lv(Hard),

        // ---------------------------------------------------------------- comet speed and orbits
        Q(1, "Halley's Comet",
            "Halley's Comet orbits the Sun once every 76 years. The diagram shows its orbit. P, Q, R and S are four positions of the comet.",
            Mcq("(a)", "At which position does the comet travel fastest?",
                ["P", "Q", "R", "S"], 'A',
                "P is the point of the orbit closest to the Sun. The comet has been pulled towards the Sun all the way from R, so it has its greatest kinetic energy (and speed) at P. It is slowest at R, the furthest point."),
            Part("(b)", "Explain, in terms of energy, why the speed of the comet increases as it moves from R to P.", 3,
                M("The comet moves [[closer]] to the Sun", "allow 'it moves into a stronger part of the Sun's gravitational field'"),
                M("Its [[gravitational potential]] energy decreases"),
                M("Its [[kinetic]] energy increases", "do not accept 'movement energy' alone"),
                M("There is no air resistance / friction in space, so (almost) no energy is wasted")
            ).Lead("Any three from:"),
            Calc("(c)", "The total length of one orbit of Halley's Comet is about 1.1 × 10<sup>13</sup> m.<br>Calculate the average speed of the comet over one orbit.<br>[1 year = 365 days]", 3, "m/s",
                M("Unit conversion: 76 years = 76 × 365 × 24 × 3600 = [[2.4 × 10<sup>9</sup> s]]", "allow 2.397 × 10<sup>9</sup> s"),
                M("Substitution: average speed = 1.1 × 10<sup>13</sup> ÷ 2.4 × 10<sup>9</sup>"),
                M("Evaluation: average speed = [[4600 m/s]]", "allow 4580–4590 m/s; 1.4 × 10<sup>11</sup> m/s (time in years) scores 1 mark")),
            Part("(d)", "Describe how the orbit of the Moon is different from the orbit of Halley's Comet.", 3,
                M("The Moon orbits a [[planet]] (the Earth); the comet orbits the [[Sun]]"),
                M("The Moon's orbit is almost [[circular]]; the comet's orbit is a very elongated ellipse", "allow 'highly elliptical / eccentric'"),
                M("The Moon moves at an almost [[constant]] speed; the comet's speed changes a lot"),
                M("The Moon's time period is much shorter (about 27 days compared with 76 years)"),
                M("The Moon stays at about the same distance from what it orbits; the comet's distance from the Sun changes a lot")
            ).Lead("Any three from:").Tip("Each mark needs a comparison – say what the Moon does AND what the comet does.")
        ).Img("t8-comet-positions").Lv(Hard),

        // ---------------------------------------------------------------- moons of Jupiter (data table)
        Q(1, "The moons of Jupiter",
            "The table shows data for four large moons of Jupiter.<br><table><tr><th>moon</th><th>orbital radius in m</th><th>time period in days</th><th>orbital speed in km/s</th></tr><tr><td>Io</td><td>4.22 × 10<sup>8</sup></td><td>1.77</td><td>17.3</td></tr><tr><td>Europa</td><td>6.71 × 10<sup>8</sup></td><td>3.55</td><td></td></tr><tr><td>Ganymede</td><td>1.07 × 10<sup>9</sup></td><td>7.15</td><td>10.9</td></tr><tr><td>Callisto</td><td>1.88 × 10<sup>9</sup></td><td>16.7</td><td>8.19</td></tr></table>",
            Calc("(a)", "Use the formula<br>orbital speed = (2 × π × orbital radius) ÷ time period<br>to calculate the orbital speed of Europa. Give your answer in km/s.", 4, "km/s",
                M("Unit conversion: 3.55 days = 3.55 × 24 × 3600 = [[306 720 s]]", "allow 3.07 × 10<sup>5</sup> s"),
                M("Substitution: orbital speed = (2 × π × 6.71 × 10<sup>8</sup>) ÷ 306 720"),
                M("Evaluation: orbital speed = [[13 700 m/s]]", "allow 13 746 m/s"),
                M("Unit conversion: = [[13.7 km/s]]", "ECF from an incorrect value in m/s")
            ).Tip("Two conversions are needed here: days into seconds, then m/s into km/s."),
            Part("(b)", "Describe the pattern in the data and suggest an explanation for it.", 3,
                M("The [[larger]] the orbital radius, the [[smaller]] the orbital speed", "allow the reverse argument"),
                M("Further away from Jupiter, the [[gravitational]] force (field) is weaker", "allow 'gravity from Jupiter is weaker further away'"),
                M("So a smaller speed is needed to stay in orbit / a faster moon at that distance would escape"),
                M("The time period increases much faster than the radius because the moon also has further to travel, e.g. Callisto's radius is about 4.5 × Io's but its time period is about 9.4 × Io's")
            ).Lead("Any three from:"),
            Calc("(c)", "Amalthea is a small moon that orbits Jupiter at a radius of 1.81 × 10<sup>8</sup> m with an orbital speed of 26.5 km/s.<br>Calculate the time period of Amalthea's orbit. Give your answer in hours.", 4, "hours",
                M("Unit conversion: 26.5 km/s = [[26 500 m/s]]"),
                M("Rearrangement and substitution: time period = (2 × π × 1.81 × 10<sup>8</sup>) ÷ 26 500"),
                M("Evaluation: time period = [[42 900 s]]", "allow 42 915 s"),
                M("Unit conversion: 42 900 ÷ 3600 = [[11.9 hours]]", "allow 12 hours; ECF from incorrect value in seconds")),
            Mcq("(d)", "Which statement correctly compares the orbits of Jupiter's moons with the orbits of comets?",
                [
                    "Moons orbit a planet in almost circular orbits; comets orbit the Sun in very elliptical orbits.",
                    "Moons orbit the Sun in almost circular orbits; comets orbit planets in very elliptical orbits.",
                    "Moons and comets both orbit the Sun in very elliptical orbits.",
                    "Moons orbit a planet in very elliptical orbits; comets orbit the Sun in almost circular orbits."
                ], 'A',
                "Moons are held in orbit by the gravity of a planet and their orbits are nearly circular. Comets are held in orbit by the Sun's gravity and usually have very elongated (elliptical) orbits. B, C and D mix up what each object orbits or the shape of the orbit.")
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- planet speed graph
        Q(1, "Orbital speeds of the planets",
            "The graph shows how the orbital speed of a planet depends on its mean distance from the Sun. The planets are assumed to move in circular orbits.",
            Part("(a)", "Use the graph to find the orbital speed of Mars.", 1,
                M("Orbital speed = [[24 km/s]]", "allow any value from 23.5 to 24.5 km/s")),
            Calc("(b)", "The mean distance of the Earth from the Sun is 1.50 × 10<sup>8</sup> km and its orbital speed is 29.8 km/s.<br>Use the formula<br>orbital speed = (2 × π × orbital radius) ÷ time period<br>to show that the Earth takes about one year to orbit the Sun.<br>[1 year = 365 days]", 3, null,
                M("Unit conversion: 1.50 × 10<sup>11</sup> m and 29 800 m/s", "allow both left in km and km/s – the units cancel"),
                M("Rearrangement and substitution: time period = (2 × π × 1.50 × 10<sup>11</sup>) ÷ 29 800 = [[3.16 × 10<sup>7</sup> s]]"),
                M("Conversion to years: 3.16 × 10<sup>7</sup> ÷ (365 × 24 × 3600) = [[1.0 year]]", "allow comparison with 1 year = 3.15 × 10<sup>7</sup> s")
            ).Tip("In a 'show that' question you must show every step and give your answer to more significant figures than the value you are shown."),
            Calc("(c)", "An asteroid orbits the Sun in a circular orbit at a distance of 4.0 × 10<sup>8</sup> km.<br>Use the graph to calculate the time taken for the asteroid to orbit the Sun once. Give your answer in years.", 4, "years",
                M("Reads orbital speed from the graph: [[18.2 km/s]]", "allow any value from 17.8 to 18.6 km/s"),
                M("Unit conversions: 4.0 × 10<sup>11</sup> m and 18 200 m/s", "allow both left in km and km/s"),
                M("Rearrangement and substitution: time period = (2 × π × 4.0 × 10<sup>11</sup>) ÷ 18 200 = 1.38 × 10<sup>8</sup> s"),
                M("Evaluation: time period = 1.38 × 10<sup>8</sup> ÷ 3.15 × 10<sup>7</sup> = [[4.4 years]]", "allow 4.2–4.5 years depending on the reading from the graph")),
            Part("(d)", "A student says:<br><em>'A planet twice as far from the Sun would take twice as long to complete one orbit.'</em><br>Use the graph to evaluate the student's statement.", 3,
                M("Doubling the radius [[doubles]] the distance travelled in one orbit (the circumference)"),
                M("But the graph shows the orbital speed is [[smaller]] further from the Sun, e.g. about 26 km/s at 2 × 10<sup>8</sup> km but 18 km/s at 4 × 10<sup>8</sup> km"),
                M("So the time period [[more than doubles]] – the student is wrong", "allow 'takes longer than twice as long'"),
                M("Correct ratio worked out, e.g. (4 ÷ 18) ÷ (2 ÷ 26) ≈ 2.8 times as long")
            ).Lead("Any three from:")
        ).Img("t8-planet-speed-graph").Lv(VeryHard),

        // ---------------------------------------------------------------- star colours
        Q(1, "Colours of stars",
            "Astronomers can tell a lot about a star from its colour.",
            Part("(a)", "State what the colour of a star tells astronomers about the star.", 1,
                M("Its [[surface temperature]]", "allow 'how hot it is'; do not accept 'its age' or 'its size'")),
            Mcq("(b)", "The Sun is a yellow star with a surface temperature of about 5800 K. Arcturus is an orange star.<br>Which of these is most likely to be the surface temperature of Arcturus?",
                ["2000 K", "4300 K", "7500 K", "20 000 K"], 'B',
                "Orange stars are a little cooler than yellow stars, but hotter than red stars (about 3000–3500 K). 2000 K is too cool even for a red star, while 7500 K (white) and 20 000 K (blue) are hotter than the Sun."),
            Part("(c)", "The table gives the surface temperatures of two other stars.<br><table><tr><th>star</th><th>surface temperature in K</th></tr><tr><td>Spica</td><td>22 000</td></tr><tr><td>Antares</td><td>3400</td></tr></table>Suggest the colour of each star.", 2,
                M("Spica: [[blue]]", "allow blue-white"),
                M("Antares: [[red]]", "allow orange-red")),
            Part("(d)", "Complete the sentence.<br>As the surface temperature of a star increases, its colour changes from red to yellow to white to ........................ .", 1,
                M("[[blue]]"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- life-cycle flow chart
        Q(1, "Stages in the life of stars",
            "The flow chart shows the stages in the life cycles of two stars of different masses. Some of the stages have been replaced by the letters A, B, C, D and E.",
            Mcq("(a)", "Which force pulls the gas and dust in a nebula together to form a star?",
                ["magnetic", "electrostatic", "gravitational", "friction"], 'C',
                "Gravity attracts all the particles of gas and dust towards each other, so the nebula collapses and heats up. Magnetic, electrostatic and friction forces do not cause the collapse."),
            Part("(b)", "Name the stages A and B.", 2,
                M("A: [[red giant]]"),
                M("B: [[white dwarf]]", "do not accept 'black dwarf'")),
            Part("(c)", "Name the stages C, D and E.", 3,
                M("C: red [[supergiant]]", "allow 'red giant'"),
                M("D: [[supernova]]"),
                M("E: [[neutron star]]", "allow black hole")
            ).Tip("Only very massive stars explode as supernovae – stars like the Sun end as white dwarfs.")
        ).Img("t8-stellar-flowchart").Lv(Easy),

        // ---------------------------------------------------------------- inside a main sequence star (synoptic with topic 7)
        Q(1, "Inside a main sequence star",
            "The Sun is a main sequence star. It has been shining steadily for about 4.6 billion years.",
            Part("(a)", "Name the nuclear process that releases energy in the core of the Sun.", 1,
                M("(Nuclear) [[fusion]]", "do not accept 'fission' or 'burning'")),
            Part("(b)", "Explain why the Sun stays the same size during its main sequence stage.", 3,
                M("[[Gravity]] pulls the material of the star inwards"),
                M("Energy released by fusion makes the core very hot, which creates an [[outward]] pressure (force)", "allow 'radiation pressure' / 'gas pressure'"),
                M("These inward and outward forces are [[balanced]] (equal), so the star is stable")),
            Part("(c)", "Fusion only happens at very high temperatures and pressures, such as in the core of a star.<br>Explain why.", 3,
                M("Hydrogen nuclei are [[positively]] charged, so they [[repel]] each other", "allow 'electrostatic repulsion'"),
                M("A very high temperature gives the nuclei enough (kinetic) energy / speed to get close enough to fuse"),
                M("A very high pressure (density) means the nuclei are close together, so collisions happen often enough")
            ).Tip("Use the words 'nuclei' and 'repel' – fusion is about nuclei, not atoms or molecules."),
            Part("(d)", "A star with ten times the mass of the Sun contains much more hydrogen, but its main sequence stage is much shorter than the Sun's.<br>Suggest why.", 2,
                M("The greater mass means stronger [[gravity]], so the core has a higher temperature and pressure"),
                M("So fusion happens much [[faster]], and the hydrogen in the core is used up more quickly", "allow 'it burns its fuel faster'")),
            Part("(e)", "Explain why the Sun will never become a black hole.", 1,
                M("Its [[mass]] is too small", "allow 'only stars much more massive than the Sun become black holes'"))
        ).Lv(Hard),

        // ---------------------------------------------------------------- the Crab Nebula supernova
        Q(1, "The Crab Nebula",
            "In the year 1054, astronomers recorded a very bright new star that was visible in the daytime for several weeks. It was a supernova. Today, astronomers see a cloud of expanding gas called the Crab Nebula where the supernova happened.",
            Mcq("(a)", "Which type of star ends its life as a supernova?",
                [
                    "a star with half the mass of the Sun",
                    "a star with the same mass as the Sun",
                    "a star with a much larger mass than the Sun",
                    "any star, once the hydrogen in its core runs out"
                ], 'C',
                "Only stars with a much larger mass than the Sun explode as supernovae. Stars like the Sun (or smaller) become red giants and then white dwarfs, so A, B and D are wrong."),
            Part("(b)", "Describe what happens to a massive star between the end of its main sequence stage and the supernova.", 2,
                M("When hydrogen in the core runs out it expands to become a red [[supergiant]]", "allow 'red giant'"),
                M("The core [[collapses]] (under gravity) and the star explodes", "allow 'the star becomes unstable and explodes'")),
            Calc("(c)", "The gas in the Crab Nebula is moving outwards at a speed of 1500 km/s.<br>Calculate the distance the gas moves in one year.<br>[1 year = 3.15 × 10<sup>7</sup> s]", 3, "m",
                M("Unit conversion: 1500 km/s = [[1.5 × 10<sup>6</sup> m/s]]"),
                M("Substitution: distance = speed × time = 1.5 × 10<sup>6</sup> × 3.15 × 10<sup>7</sup>", "allow average speed = distance ÷ time with values"),
                M("Evaluation: distance = [[4.7 × 10<sup>13</sup> m]]", "allow 4.725 × 10<sup>13</sup> m; 4.7 × 10<sup>10</sup> (km/s not converted) scores 2 marks")),
            Part("(d)", "Astronomers have found a very small, extremely dense, rapidly spinning object at the centre of the Crab Nebula.<br>Name this object.", 1,
                M("[[Neutron star]]", "allow pulsar")),
            Part("(e)", "State what decides whether the remnant of a supernova becomes a neutron star or a black hole.", 1,
                M("The [[mass]] of the remaining core (of the star)", "allow 'the mass of the star'"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- free fall on an exoplanet (synoptic with topics 1 and 4)
        Q(1, "Gravity on an exoplanet",
            "In the future, an astronaut lands on a rocky planet that has no atmosphere. To measure the gravitational field strength, she drops a hammer from rest. The hammer falls 1.8 m and hits the ground at a speed of 4.2 m/s.",
            Calc("(a)", "Use the formula<br>(final speed)<sup>2</sup> = (initial speed)<sup>2</sup> + (2 × acceleration × distance moved)<br>to calculate the acceleration of the hammer.", 3, "m/s²",
                M("Substitution: 4.2<sup>2</sup> = 0<sup>2</sup> + (2 × acceleration × 1.8)"),
                M("Rearrangement: acceleration = 17.64 ÷ 3.6"),
                M("Evaluation: acceleration = [[4.9 m/s²]]", "allow full credit for correct answer with no working")),
            Part("(b)", "The astronaut says that the gravitational field strength on the planet is 4.9 N/kg.<br>Explain why the gravitational field strength in N/kg has the same value as the acceleration of a falling object in m/s<sup>2</sup>.", 2,
                M("The only force on the hammer is its weight (there is no air resistance)"),
                M("Weight = m × g and force = m × a, so [[a = g]]", "allow 'mg = ma so the masses cancel'"),
                M("1 N = 1 kg m/s<sup>2</sup>, so [[1 N/kg = 1 m/s<sup>2</sup>]]")
            ).Lead("Any two from:"),
            Calc("(c)", "The astronaut and her spacesuit have a total mass of 120 kg.<br>Calculate their total weight on this planet.", 2, "N",
                M("Recall and substitution: weight = mass × g = 120 × 4.9", "ECF from (a)"),
                M("Evaluation: weight = [[590 N]]", "allow 588 N")),
            Calc("(d)", "On this planet, the astronaut jumps straight up with a take-off speed of 2.0 m/s.<br>Calculate the maximum height she rises. Assume all of her kinetic energy is transferred to gravitational potential energy.", 3, "m",
                M("Equates energies: ½ × m × v<sup>2</sup> = m × g × h", "allow use of any mass, e.g. 120 kg, in both equations"),
                M("Rearrangement and substitution: h = v<sup>2</sup> ÷ (2 × g) = 2.0<sup>2</sup> ÷ (2 × 4.9)", "ECF from (a)"),
                M("Evaluation: h = [[0.41 m]]", "allow 0.408 m; 0.20 m (using g = 10 N/kg) scores 2 marks")
            ).Tip("The mass cancels out, so you do not need to know it – but it is fine to use 120 kg throughout."),
            Part("(e)", "Suggest why the gravitational field strength on this planet is different from the gravitational field strength on the Earth.", 2,
                M("The planet has a different [[mass]] from the Earth", "allow 'a smaller mass'"),
                M("The planet has a different [[radius]] / size, so its surface is a different distance from its centre"),
                M("Gravitational field strength depends on both the mass and the size of the planet")
            ).Lead("Any two from:")
        ).Lv(VeryHard),
    ];
}
