using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic3QuestionsMore2
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Hard (Paper 1) – 10 marks
        Q(1, "Refractive index from a graph",
            "A student shines a ray of light into a rectangular glass block at six different angles of incidence, <em>i</em>, and measures each angle of refraction, <em>r</em>.\n\nShe calculates sin <em>i</em> and sin <em>r</em> and plots the graph in Figure 1.",
            Calc("(a)", "Use the graph to determine the refractive index of the glass.", 3, null,
                M("Refractive index = [[gradient]] of the line (because n = sin i ÷ sin r)"),
                M("Uses a large triangle, e.g. 0.90 ÷ 0.60", "triangle must use at least half the line; readings from the line, not from crosses"),
                M("Evaluation: n = [[1.5]]", "allow 1.45 – 1.55; no unit")),
            Part("(b)", "Explain how the graph shows that sin <em>i</em> is directly proportional to sin <em>r</em>.", 2,
                M("The graph is a [[straight line]]"),
                M("that passes through the [[origin]]")),
            Calc("(c)", "Use your answer to (a) to calculate the critical angle for this glass.", 2, "°",
                M("Substitution: sin c = 1 ÷ 1.5 (= 0.667)", "ECF from (a)"),
                M("Evaluation: c = [[42°]]", "allow 41.8°; allow full credit for correct answer with no working")),
            Part("(d)", "The student's ray box produced a wide ray of light.<br>Explain how this affected her results and suggest how she could make her angle measurements more accurate.", 3,
                M("A wide ray makes it hard to see where the [[centre]] of the ray is, so the angles are [[uncertain]]"),
                M("Use a [[narrow]] slit in front of the ray box to give a thin ray"),
                M("Mark the ray with two crosses placed far apart before drawing it with a ruler and sharp pencil"),
                M("Work in a darkened room so the ray is easier to see"),
                M("Repeat each angle and take a mean / measure angles from the normal with a protractor at eye level")
            ).Lead("Any three from (max one for the effect of the wide ray):")
        ).Img("t3-sin-graph").Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 2) – 10 marks
        Q(2, "Speed of sound with two microphones",
            "A student investigates the speed of sound using two microphones connected to an electronic timer.\n\nA hammer is hit on a metal plate next to microphone 1. The timer starts when the sound reaches microphone 1 and stops when it reaches microphone 2. The student changes the distance between the microphones and records the time delay each time.\n\nFigure 2 shows the student's results.",
            Part("(a)", "Explain why this method gives a more accurate value than timing with a stopwatch.", 2,
                M("There is no human [[reaction time]]"),
                M("The timer can measure very [[short times]] (a few milliseconds) precisely", "allow 'the times are far too short to measure with a stopwatch'")),
            Part("(b)", "One of the results is anomalous.<br>Identify the anomalous result and suggest a possible cause.", 2,
                M("The result at [[2.0 m]] (6.6 ms)"),
                M("Cause: the distance was measured incorrectly / the timer was stopped by background noise or an echo / reading recorded wrongly")),
            Calc("(c)", "Use the graph to determine the speed of sound in air.", 4, "m/s",
                M("Reads a point from the line, e.g. 3.0 m and 8.8 ms", "do not use the anomalous point"),
                M("Unit conversion: 8.8 ms = 0.0088 s"),
                M("Substitution: speed = 3.0 ÷ 0.0088", "speed = 1 ÷ gradient of this graph"),
                M("Evaluation: speed = [[340 m/s]]", "allow 330 – 350 m/s")
            ).Tip("This graph has time on the y-axis, so speed = distance ÷ time = 1 ÷ gradient."),
            Part("(d)", "The student concludes that the time delay is directly proportional to the distance between the microphones.<br>Explain whether the graph supports this conclusion.", 2,
                M("Yes – the best-fit line is a [[straight line]]"),
                M("that passes through the [[origin]]")
            )
        ).Img("t3-sound-mic-graph").Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 1) – 10 marks
        Q(1, "Critical angle with a semicircular block",
            "A student uses a ray box and a semicircular glass block to investigate total internal reflection.\n\nThe ray is always aimed at the centre O of the flat face, as shown in Figure 3.",
            Part("(a)", "Explain why the ray does not change direction when it enters the curved surface of the block.", 2,
                M("The ray is aimed at the centre so it travels along a [[radius]]"),
                M("so it meets the curved surface along the [[normal]] / at an angle of incidence of 0°")),
            Part("(b)", "The student gradually increases the angle of incidence <em>i</em> from 20° to 60°.<br>Describe what she sees happen to the rays at O.", 3,
                M("The refracted ray bends further [[away from the normal]] / the angle of refraction increases"),
                M("The reflected ray becomes [[brighter]] (and the refracted ray fainter)"),
                M("At the critical angle the refracted ray travels [[along the flat surface]] (angle of refraction 90°)"),
                M("Above the critical angle there is no refracted ray – all the light is [[totally internally reflected]]")
            ).Lead("Any three from:"),
            Part("(c)", "Explain what is meant by the <strong>critical angle</strong>.", 1,
                M("The [[angle of incidence]] (in the denser material) for which the [[angle of refraction is 90°]]")),
            Calc("(d)", "The student finds that the critical angle is 43°.<br>Calculate the refractive index of the glass.", 2, null,
                M("Substitution: n = 1 ÷ sin 43° (= 1 ÷ 0.682)"),
                M("Evaluation: n = [[1.47]]", "allow 1.5; no unit; allow full credit for correct answer with no working")),
            Part("(e)", "Suggest <strong>one</strong> difficulty in finding the critical angle precisely and how the student could reduce it.", 2,
                M("Difficulty: near the critical angle the refracted ray is very [[faint]] / the ray has a width, so it is hard to judge exactly when it disappears"),
                M("Improvement: use a darkened room / a very narrow ray / approach the critical angle from both sides and average / repeat and take a mean")
            )
        ).Img("t3-semicircular-block").Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 1) – 10 marks
        Q(1, "Prisms in a periscope",
            "Figure 4 shows how two right-angled glass prisms are used in a periscope. The refractive index of the glass is 1.50.",
            Calc("(a)", "Calculate the critical angle for the glass.", 2, "°",
                M("Substitution: sin c = 1 ÷ 1.50 (= 0.667)"),
                M("Evaluation: c = [[42°]]", "allow 41.8°; allow full credit for correct answer with no working")),
            Part("(b)", "Explain why the light is totally internally reflected at the long face of each prism.", 2,
                M("The angle of incidence at the long face is [[45°]]"),
                M("which is [[greater than the critical angle]] (42°)")),
            Part("(c)", "Explain why the light does not change direction when it enters the first prism.", 1,
                M("It enters along the [[normal]] / at 90° to the surface (angle of incidence 0°)")),
            Part("(d)", "A manufacturer wants to make the prisms from a cheaper plastic with a refractive index of 1.38.<br>Determine whether the periscope would still work. Show your working.", 3,
                M("sin c = 1 ÷ 1.38 = 0.725"),
                M("c = [[46°]] (46.4°)"),
                M("45° is [[less than]] the critical angle, so the light is (mostly) refracted out of the long face – no total internal reflection, so the periscope would not work / the image would be very dim")),
            Part("(e)", "Give <strong>two</strong> advantages of using prisms rather than plane mirrors in a periscope.", 2,
                M("Total internal reflection reflects [[all]] of the light, so the image is brighter"),
                M("There is no silvered coating to tarnish or scratch"),
                M("Glass-backed mirrors can give a double image / prisms give a single sharp image"),
                M("Prisms are more robust / stay in alignment")
            ).Lead("Any two from:")
        ).Img("t3-prism-periscope").Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 1) – 10 marks
        Q(1, "Optical fibres in an endoscope",
            "An endoscope lets doctors see inside a patient's body. It contains bundles of thin glass optical fibres.\n\nFigure 5 shows a ray of light travelling along one fibre. The refractive index of the glass is 1.60.",
            Calc("(a)", "Calculate the critical angle for the glass.", 2, "°",
                M("Substitution: sin c = 1 ÷ 1.60 (= 0.625)"),
                M("Evaluation: c = [[39°]]", "allow 38.7°; allow full credit for correct answer with no working")),
            Part("(b)", "The ray in Figure 5 hits the inside surface of the fibre at an angle of incidence of 70°.<br>Describe and explain what happens to the ray.", 2,
                M("70° is [[greater than the critical angle]]"),
                M("so the ray is [[totally internally reflected]] (at 70° to the normal) and continues along the fibre")),
            Part("(c)", "Explain why light can escape from the fibre if the fibre is bent too sharply.", 3,
                M("At a sharp bend the ray hits the surface at a [[smaller angle of incidence]]"),
                M("The angle of incidence becomes [[less than the critical angle]]"),
                M("So the ray is [[refracted]] out of the fibre (only partly reflected) and light is lost")),
            Part("(d)", "An endoscope contains two separate bundles of fibres.<br>Explain why two bundles are needed.", 2,
                M("One bundle carries light [[into]] the body to light up the inside"),
                M("The other bundle carries the reflected light [[back]] to the eyepiece / camera to form an image")),
            Mcq("(e)", "Optical fibres are also used to carry telephone and internet signals.<br>In what form is the information carried?",
                ["as pulses of gamma rays", "as pulses of light or infrared", "as pulses of microwaves", "as pulses of sound"], 'B',
                "Optical fibres carry pulses of visible light (or infrared) by total internal reflection. Gamma rays and microwaves are not guided by glass fibres, and sound is not an electromagnetic wave.")
        ).Img("t3-optical-fibre").Lv(Hard),

        // ---------------------------------------------------------------- Hard (Paper 1) – 8 marks
        Q(1, "Wavefronts from a moving car",
            "A car's engine produces a steady sound with a frequency of 400 Hz. Figure 6 shows the sound wavefronts produced as the car drives to the right. Two observers, X and Y, stand still beside the road.\n\nThe speed of sound in air is 340 m/s.",
            Part("(a)", "State which observer hears the higher pitch.<br>Explain your answer using Figure 6.", 3,
                M("Observer [[X]]"),
                M("The car moves towards X, so each wavefront is emitted [[closer]] to the one before / wavefronts are bunched together in front of the car"),
                M("The [[wavelength]] reaching X is [[shorter]]"),
                M("The speed of sound is the same, so [[more waves]] reach X each second – the observed frequency is higher")
            ).Lead("Observer X (1 mark) and any two from:"),
            Calc("(b)", "The wavefronts reaching observer X are 0.75 m apart.<br>Calculate the frequency of the sound heard by X.", 2, "Hz",
                M("Rearrangement and substitution: frequency = 340 ÷ 0.75"),
                M("Evaluation: frequency = [[450 Hz]]", "allow 453 Hz; allow full credit for correct answer with no working")),
            Calc("(c)", "The wavefronts reaching observer Y are 0.95 m apart.<br>Calculate the frequency of the sound heard by Y.", 2, "Hz",
                M("Rearrangement and substitution: frequency = 340 ÷ 0.95"),
                M("Evaluation: frequency = [[360 Hz]]", "allow 358 Hz; allow full credit for correct answer with no working")),
            Mcq("(d)", "The same effect happens with light. A distant galaxy is moving away from the Earth.<br>Compared with the light the galaxy emits, the light observed on Earth has",
                ["a longer wavelength and a higher frequency", "a longer wavelength and a lower frequency", "a shorter wavelength and a higher frequency", "a shorter wavelength and a lower frequency"], 'B',
                "A source moving away stretches the waves, so the observed wavelength is longer. The speed is unchanged, so the observed frequency is lower (red-shift). Wavelength and frequency always change in opposite directions, ruling out A and D.")
        ).Img("t3-doppler-wavefronts").Lv(Hard),

        // ---------------------------------------------------------------- Very hard (Paper 2) – 12 marks
        Q(2, "Light through a triangular prism",
            "A ray of light enters an equilateral glass prism (all angles 60°). The refractive index of the glass is 1.50.\n\nFigure 7 shows the ray meeting the first face of the prism at an angle of incidence of 45°.",
            Calc("(a)", "Calculate the angle of refraction at the first face.", 3, "°",
                M("Rearrangement: sin r = sin i ÷ n"),
                M("Substitution: sin r = sin 45° ÷ 1.50 = 0.471"),
                M("Evaluation: r = [[28°]]", "allow 28.1°; allow full credit for correct answer with no working")),
            Calc("(b)", "For this prism,<br>angle of refraction at the first face + angle of incidence at the second face = 60°<br>Calculate the angle <em>e</em> at which the ray leaves the second face.", 3, "°",
                M("Angle of incidence at the second face = 60° − 28.1° = 31.9°", "ECF from (a)"),
                M("Substitution: sin <em>e</em> = 1.50 × sin 31.9° (= 0.793)", "the angle in air is the larger one – multiply by n"),
                M("Evaluation: <em>e</em> = [[52°]]", "allow 52.4°; allow full credit for correct answer with no working")),
            Part("(c)", "The angle of incidence at the first face is reduced to 20°.<br>Show that the ray does <strong>not</strong> leave through the second face and explain what happens to it there.", 4,
                M("New angle of refraction at the first face: sin r = sin 20° ÷ 1.50 = 0.228, so r = 13°"),
                M("Angle of incidence at the second face = 60° − 13° = [[47°]]"),
                M("Critical angle: sin c = 1 ÷ 1.50, so c = [[42°]]"),
                M("47° is [[greater than the critical angle]], so the ray is [[totally internally reflected]] at the second face")
            ).Tip("When a 'show that' needs a comparison, calculate BOTH numbers and say clearly which is bigger."),
            Part("(d)", "The ray box is replaced with a source of white light. The light leaving the prism spreads out into a spectrum because each colour is refracted by a slightly different amount. Red light is refracted the least.<br>List the colours of the spectrum in order, starting with the colour that is refracted the least.", 2,
                M("Starts with [[red]] and ends with [[violet]]"),
                M("Correct order: red, orange, yellow, green, blue, (indigo), violet", "allow indigo to be omitted")
            )
        ).Img("t3-triangular-prism").Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 1) – 12 marks
        Q(1, "Laser ranging to the Moon",
            "Astronauts left corner reflectors on the Moon. Each one is made from two plane mirrors at 90° to each other, as shown in Figure 8. Scientists on Earth fire laser pulses at them and time how long the light takes to return.",
            Part("(a)", "The ray in Figure 8 hits mirror 1 with an angle of incidence of 35°.<br>State the angle of reflection at mirror 1.", 1,
                M("[[35°]]")),
            Part("(b)", "Show that the angle of incidence at mirror 2 is 55°.", 2,
                M("The reflected ray makes an angle of 90° − 35° = 55° with the surface of mirror 1"),
                M("The ray and the two mirrors form a triangle with a 90° corner, so the ray makes 180° − 90° − 55° = 35° with mirror 2; angle of incidence = 90° − 35° = [[55°]]", "allow any valid geometric argument, e.g. normal to mirror 2 is parallel to mirror 1 so angle of incidence = 90° − 35°")),
            Part("(c)", "Explain why the ray leaving mirror 2 travels back parallel to the ray arriving at mirror 1.", 2,
                M("At mirror 1 the ray is turned through 180° − 2 × 35° = 110°; at mirror 2 it is turned through 180° − 2 × 55° = 70°"),
                M("The total change of direction is 110° + 70° = [[180°]], so the ray goes back the way it came (parallel)", "allow 'angle of reflection at mirror 2 (55°) equals the angle the incoming ray makes with mirror 1's surface, so the rays are parallel' with a clear argument")),
            Calc("(d)", "A laser pulse returns to Earth 2.56 s after it was sent.<br>The speed of light is 3.0 × 10<sup>8</sup> m/s.<br>Calculate the distance from the Earth to the Moon in km.", 3, "km",
                M("Total distance = 3.0 × 10<sup>8</sup> × 2.56 = 7.68 × 10<sup>8</sup> m"),
                M("Distance to Moon = 7.68 × 10<sup>8</sup> ÷ 2 = 3.84 × 10<sup>8</sup> m", "a candidate who forgets to halve can score MP1 and MP3"),
                M("Unit conversion: distance = [[3.84 × 10<sup>5</sup> km]]", "allow 384 000 km")),
            Calc("(e)", "The laser light has a wavelength of 532 nm.<br>Calculate the frequency of the laser light.", 2, "Hz",
                M("Substitution: frequency = 3.0 × 10<sup>8</sup> ÷ 532 × 10<sup>−9</sup>", "must convert nm to m"),
                M("Evaluation: frequency = [[5.6 × 10<sup>14</sup> Hz]]", "allow 5.64 × 10<sup>14</sup> Hz")),
            Part("(f)", "Explain why a corner reflector was used instead of a single plane mirror.", 2,
                M("A plane mirror only sends light back to Earth if the light hits it exactly [[along the normal]], so it would need to be aimed very precisely"),
                M("A corner reflector sends light back [[parallel]] to the incoming light for a [[range of angles]], so it does not need aiming (even as the Moon moves)"))
        ).Img("t3-corner-reflector").Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 1) – 13 marks
        Q(1, "Electromagnetic radiation: benefits and dangers",
            "Electromagnetic radiation has many uses, but too much exposure to some types can harm the human body.",
            Part("(a)", "Medical equipment is sealed in plastic packets and then sterilised using gamma rays.<br>Explain why gamma rays are suitable for this.", 3,
                M("Gamma rays [[kill]] bacteria / microorganisms"),
                M("Gamma rays are very [[penetrating]], so they pass through the sealed packet"),
                M("The equipment can be sterilised after sealing, so it cannot be re-contaminated"),
                M("No heating is needed, so plastic equipment is not melted / damaged")
            ).Lead("Any three from:"),
            Calc("(b)", "A long-wave radio station broadcasts radio waves with a wavelength of 1500 m. A gamma ray has a wavelength of 1.0 × 10<sup>−12</sup> m.<br>Calculate how many times greater the frequency of the gamma ray is than the frequency of the radio wave.", 3, null,
                M("Both waves travel at the same speed, so frequency ∝ 1 ÷ wavelength", "or calculates f(radio) = 3.0 × 10<sup>8</sup> ÷ 1500 = 2.0 × 10<sup>5</sup> Hz"),
                M("Ratio = 1500 ÷ 1.0 × 10<sup>−12</sup>", "or calculates f(gamma) = 3.0 × 10<sup>8</sup> ÷ 1.0 × 10<sup>−12</sup> = 3.0 × 10<sup>20</sup> Hz"),
                M("Evaluation: [[1.5 × 10<sup>15</sup>]] times greater", "allow full credit for correct answer with no working")),
            Part("(c)", "A health leaflet gives advice about electromagnetic radiation.<br>Discuss the harmful effects of excessive exposure to microwaves, infrared, ultraviolet and gamma rays, and describe simple measures that protect people from each of them.", 6,
                M("Microwaves cause [[internal heating]] of body tissue"),
                M("Protection from microwaves: metal casing / mesh on ovens reflects them; keep a distance from strong transmitters"),
                M("Infrared causes skin [[burns]]"),
                M("Protection from infrared: guards on heaters / heat-proof gloves / keep a safe distance"),
                M("Ultraviolet [[damages surface cells]] of the skin (sunburn, skin cancer) and can cause [[blindness]] / eye damage"),
                M("Protection from ultraviolet: sunscreen, UV-blocking sunglasses, covering clothing, limiting time in the Sun / on sunbeds"),
                M("Gamma rays cause [[mutation]] of cells / DNA and [[cancer]] (and can kill cells)"),
                M("Protection from gamma: [[lead]] / thick concrete shielding, keep the source at a distance, limit time of exposure, wear a dosimeter badge"),
                M("Higher frequency radiation transfers more energy, so ultraviolet and gamma are more dangerous / ionising")
            ).Lead("Any six from (max four marks if only harmful effects or only protection are described):").Tip("In a 6-mark 'discuss', pair each radiation with BOTH its effect and a protection – a list of effects alone cannot reach full marks."),
            Mcq("(d)", "Which of these radiations is ionising?",
                ["infrared", "microwaves", "radio waves", "x-rays"], 'D',
                "X-rays have a very high frequency and carry enough energy to ionise atoms, which is why they can damage DNA. Infrared, microwaves and radio waves have much lower frequencies and are non-ionising – they mainly cause heating.")
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 2) – 11 marks
        Q(2, "Refraction of water waves",
            "Figure 9 shows straight water waves in a ripple tank as they move from deep water into shallow water. A glass plate on the bottom of the tank makes the water shallow on the right-hand side.",
            Mcq("(a)", "Which quantity stays the same when the waves pass from the deep water into the shallow water?",
                ["direction", "frequency", "speed", "wavelength"], 'B',
                "The frequency is set by the source (the vibrating bar), so the number of waves crossing the boundary each second cannot change. The speed and wavelength decrease and the direction changes."),
            Calc("(b)", "In the deep water the waves have a frequency of 6.0 Hz and a speed of 0.18 m/s.<br>Calculate the wavelength of the waves in the deep water in cm.", 2, "cm",
                M("Rearrangement and substitution: wavelength = 0.18 ÷ 6.0 (= 0.030 m)"),
                M("Evaluation: wavelength = [[3.0 cm]]", "an answer of 0.030 with the unit changed to m scores both marks")),
            Calc("(c)", "In the shallow water the wavelength is 2.0 cm.<br>Calculate the speed of the waves in the shallow water.", 2, "m/s",
                M("Substitution: speed = 6.0 × 0.020", "must use frequency 6.0 Hz and 0.020 m"),
                M("Evaluation: speed = [[0.12 m/s]]", "allow 12 cm/s")),
            Part("(d)", "Explain, in terms of wavefronts, why the waves change direction when they cross the boundary at an angle. Also explain why waves that travel along the normal to the boundary do <strong>not</strong> change direction.<br>You may refer to Figure 9 in your answer.", 6,
                M("Waves travel more [[slowly]] in shallow water"),
                M("The frequency stays the same, so the [[wavelength decreases]] / wavefronts get closer together"),
                M("The wavefronts meet the boundary at an angle, so [[one end]] of each wavefront reaches the shallow water first"),
                M("That end [[slows down]] while the rest of the wavefront is still moving faster in the deep water"),
                M("So the wavefront [[turns]] / swings round"),
                M("The direction of travel (at 90° to the wavefronts) bends [[towards the normal]]"),
                M("When waves travel along the normal, the wavefronts are parallel to the boundary, so the [[whole wavefront]] slows down at the [[same time]]"),
                M("So the waves slow down and the wavelength shortens, but there is no change in direction"),
                M("This is [[refraction]] – the same process makes light bend when it enters glass")
            ).Lead("Any six from:").Tip("The direction of travel is always at right angles to the wavefronts – use this to link the turning wavefronts to the bending ray.")
        ).Img("t3-ripple-refraction").Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 2) – 14 marks
        Q(2, "Investigating pitch with an oscilloscope",
            "A microphone connected to an oscilloscope is used to display two different sounds, A and B. Figure 10 shows the two traces. The oscilloscope settings were the same for both sounds.\n\nThe speed of sound in air is 340 m/s.",
            Calc("(a)", "Use Figure 10 to determine the frequency of sound A.", 3, "Hz",
                M("One complete wave of A covers 4 divisions, so time period = 4 × 2 ms = 8 ms"),
                M("Unit conversion and substitution: frequency = 1 ÷ 0.008 s"),
                M("Evaluation: frequency = [[125 Hz]]", "an answer of 0.125 (ms not converted) scores max 2; allow full credit for correct answer with no working")),
            Part("(b)", "Sound B has a higher pitch and is quieter than sound A.<br>Explain how the traces show this.", 2,
                M("Trace B has [[more waves]] on the screen / a shorter time period, so it has a higher [[frequency]] and therefore a higher pitch"),
                M("Trace B has a smaller [[amplitude]] (height), so it is quieter")),
            Calc("(c)", "Calculate the wavelength of sound B in air.", 3, "m",
                M("One wave of B covers 2.5 divisions, so time period = 2.5 × 2 ms = 5 ms and frequency = 1 ÷ 0.005 = 200 Hz"),
                M("Rearrangement and substitution: wavelength = 340 ÷ 200"),
                M("Evaluation: wavelength = [[1.7 m]]", "ECF for an incorrect frequency of B; allow full credit for correct answer with no working")),
            Part("(d)", "A student wants to investigate how the frequency of the sound made by a plucked ruler depends on the length of the ruler that overhangs the edge of a bench.<br>Design an investigation the student could carry out using a microphone and an oscilloscope.", 6,
                M("[[Clamp]] the ruler firmly to the bench (e.g. with a G-clamp) so the clamped end cannot move"),
                M("Measure the overhanging length with a [[metre rule]]"),
                M("Pluck the free end and hold the [[microphone]] close to the vibrating ruler, connected to the oscilloscope"),
                M("Adjust the [[timebase]] so that a few complete waves are visible on the screen"),
                M("Count the divisions for one (or several) complete wave(s) and multiply by the timebase to find the [[time period]]"),
                M("Calculate frequency = [[1 ÷ time period]]"),
                M("Repeat for at least five different overhanging lengths across a wide range, e.g. 10 cm to 30 cm"),
                M("Repeat each length and calculate a [[mean]] frequency"),
                M("Control variables: same ruler, same clamp position / pressure; work in a quiet room to reduce background noise"),
                M("Plot a graph of frequency against overhanging length to find the relationship")
            ).Lead("Any six from:").Tip("A good 'design' answer covers equipment, what you change, what you measure and how, how you keep it a fair test, and what you do with the results.")
        ).Img("t3-scope-traces").Lv(VeryHard),

        // ---------------------------------------------------------------- Very hard (Paper 1) – 13 marks
        Q(1, "Communicating across the world",
            "Signals can be sent across the world using radio waves, microwaves via satellites, or light along optical fibres.\n\nThe speed of electromagnetic waves is 3.0 × 10<sup>8</sup> m/s.",
            Calc("(a)", "A telephone call is sent by microwaves from a ground station up to a satellite and then back down to another ground station. Each ground station is 3.6 × 10<sup>7</sup> m from the satellite.<br>Calculate the time taken for the signal to travel from one ground station to the other. Then explain why there is a noticeable pause before a person hears a reply to a question.", 4, "s",
                M("Total distance = 2 × 3.6 × 10<sup>7</sup> = 7.2 × 10<sup>7</sup> m"),
                M("Substitution: time = 7.2 × 10<sup>7</sup> ÷ 3.0 × 10<sup>8</sup>"),
                M("Evaluation: time = [[0.24 s]]"),
                M("The question and the reply must each make the journey, so the pause is about 2 × 0.24 ≈ [[0.5 s]] (plus thinking time)", "allow 0.48 s")),
            Calc("(b)", "Satellite television uses microwaves with a frequency of 12 GHz.<br>Calculate the wavelength of these microwaves in cm.", 3, "cm",
                M("Unit conversion: 12 GHz = 1.2 × 10<sup>10</sup> Hz"),
                M("Rearrangement and substitution: wavelength = 3.0 × 10<sup>8</sup> ÷ 1.2 × 10<sup>10</sup> (= 0.025 m)"),
                M("Evaluation: wavelength = [[2.5 cm]]", "allow full credit for correct answer with no working")),
            Part("(c)", "Discuss how radio waves, microwaves and visible light are used to transmit information. Your answer should explain how light is kept inside an optical fibre.", 6,
                M("Radio waves are used for [[broadcasting]] radio and television / communications"),
                M("Microwaves are used for [[satellite]] transmissions (and mobile phones)"),
                M("Microwaves pass through the atmosphere to and from satellites; the dish must point at the satellite"),
                M("Visible light (or infrared) is sent along [[optical fibres]] as pulses that carry the information"),
                M("Light inside the fibre hits the surface at an angle [[greater than the critical angle]]"),
                M("So it is [[totally internally reflected]] again and again along the fibre and does not escape"),
                M("The glass has a refractive index higher than air; critical angle given by sin c = 1 ÷ n"),
                M("All three types of wave travel at 3.0 × 10<sup>8</sup> m/s in a vacuum / air, so signals are very fast"),
                M("Satellite links have a delay from the large distance (as in (a)); fibres must be laid as cables but are not affected by the weather")
            ).Lead("Any six from:")
        ).Lv(VeryHard),
    ];
}
