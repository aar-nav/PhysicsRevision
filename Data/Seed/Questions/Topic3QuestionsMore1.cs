using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic3QuestionsMore1
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Easy (Paper 1) – 7 marks
        Q(1, "Water waves in a ripple tank",
            "A student uses a ripple tank to make straight water waves. A vibrating bar dips in and out of the water to produce the waves.",
            Mcq("(a)", "Which of these describes a <strong>wavefront</strong>?",
                ["the distance from one crest to the next crest", "a line joining points on a wave that are all at the same point in their cycle, such as all the crests", "the maximum height of the wave above its rest position", "the number of waves passing a point each second"], 'B',
                "A wavefront joins points that are in step, e.g. a line along one crest. A is the wavelength, C is the amplitude and D is the frequency."),
            Part("(b)", "Water waves are transverse waves.<br>Give <strong>one</strong> other example of a transverse wave.", 1,
                M("any electromagnetic wave, e.g. [[light]] / radio waves / microwaves, or a wave on a string / rope", "do not accept sound – it is longitudinal")),
            Part("(c)", "A small cork floats on the water. As the waves pass, the cork moves up and down but does not move along with the waves.<br>State what this shows about waves.", 1,
                M("Waves transfer [[energy]] (and information) [[without transferring matter]]", "allow 'the water does not travel along with the wave'")),
            Calc("(d)", "The student counts 12 waves passing a point in 4.0 s.<br>Calculate the frequency of the waves.", 2, "Hz",
                M("Substitution: frequency = 12 ÷ 4.0"),
                M("Evaluation: frequency = [[3.0 Hz]]", "allow 3 Hz; allow full credit for correct answer with no working")),
            Calc("(e)", "The wavelength of the waves is 0.025 m.<br>Calculate the speed of the waves.", 2, "m/s",
                M("Substitution: wave speed = 3.0 × 0.025", "ECF from (d)"),
                M("Evaluation: wave speed = [[0.075 m/s]]", "allow 7.5 cm/s if unit is changed; allow full credit for correct answer with no working")
            ).Tip("wave speed = frequency × wavelength is a 'know and use' equation – learn it, it is not given in the exam.")
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 7 marks
        Q(1, "Naming the electromagnetic spectrum",
            "Figure 1 shows the regions of the electromagnetic spectrum. Three of the regions are labelled A, B and C.",
            Part("(a)", "Name the radiations A, B and C.", 3,
                M("A: [[microwaves]]"),
                M("B: [[ultraviolet]]", "allow UV"),
                M("C: [[gamma rays]]", "allow γ-rays")),
            Mcq("(b)", "Which statement is true for <strong>all</strong> electromagnetic waves travelling in free space (a vacuum)?",
                ["they have the same frequency", "they have the same wavelength", "they travel at the same speed", "they transfer the same amount of energy"], 'C',
                "All electromagnetic waves travel at 3.0 × 10<sup>8</sup> m/s in free space. Their frequencies and wavelengths are all different – that is what puts them in different regions – and higher frequency waves transfer more energy."),
            Part("(c)", "State how the wavelength changes from radio waves to C.", 1,
                M("The wavelength [[decreases]]", "allow 'gets shorter'")),
            Part("(d)", "Visible light is made up of a range of colours.<br>Name the colour of visible light that has<br>(i) the longest wavelength<br>(ii) the highest frequency.", 2,
                M("(i) [[red]]"),
                M("(ii) [[violet]]", "do not accept blue or purple")
            ).Tip("Order of colours from longest to shortest wavelength: red, orange, yellow, green, blue, indigo, violet.")
        ).Img("t3-em-spectrum").Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 7 marks
        Q(1, "Matching electromagnetic waves to their uses",
            "Every part of the electromagnetic spectrum has important uses.",
            Part("(a)", """
                Complete the table by naming the type of electromagnetic wave used in each case.

                <table>
                <tr><th>use</th><th>type of electromagnetic wave</th></tr>
                <tr><td>sending signals to and from satellites</td><td></td></tr>
                <tr><td>night vision cameras</td><td></td></tr>
                <tr><td>sterilising surgical instruments</td><td></td></tr>
                <tr><td>making fluorescent lamps glow</td><td></td></tr>
                <tr><td>broadcasting radio and television programmes</td><td></td></tr>
                </table>
                """, 5,
                M("satellites: [[microwaves]]"),
                M("night vision: [[infrared]]", "allow IR"),
                M("sterilising: [[gamma rays]]", "do not accept x-rays"),
                M("fluorescent lamps: [[ultraviolet]]", "allow UV"),
                M("broadcasting: [[radio waves]]")),
            Mcq("(b)", "At an airport, bags are scanned to see the objects inside them.<br>Which type of electromagnetic wave is used?",
                ["infrared", "microwaves", "radio waves", "x-rays"], 'D',
                "X-rays pass through soft materials such as cloth but are absorbed by dense materials such as metal, so they show the internal structure of the bag. The other waves would not produce an image of the inside."),
            Part("(c)", "Name the type of electromagnetic wave used in an ordinary camera to take a photograph and also carried along the optical fibres in an endoscope.", 1,
                M("[[visible light]]", "allow 'light'"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 6 marks
        Q(1, "Reflection in a plane mirror",
            "Figure 2 shows a ray of light hitting a plane mirror at point P. The reflected ray has not been drawn.",
            Part("(a)", "Name the dashed line labelled X.", 1,
                M("the [[normal]]")),
            Part("(b)", "State the law of reflection.", 1,
                M("[[angle of incidence = angle of reflection]]", "allow i = r; do not accept 'the angles are the same' without saying which angles")),
            Mcq("(c)", "The angle between the incident ray and the surface of the mirror is 50°.<br>What is the angle of reflection?",
                ["40°", "50°", "90°", "130°"], 'A',
                "Angles are measured from the normal. The angle of incidence is 90° − 50° = 40°, so the angle of reflection is also 40°. B wrongly measures from the mirror surface."),
            Part("(d)", "Describe how the student should draw the reflected ray accurately on Figure 2.", 2,
                M("Use a [[protractor]] to measure the angle of incidence (40°) from the normal"),
                M("Draw the reflected ray from P on the [[other side of the normal]] at the [[same angle]] (40°) to the normal"),
                M("Use a ruler / sharp pencil and add an arrow pointing away from the mirror")
            ).Lead("Any two from:"),
            Part("(e)", "Light waves are transverse waves.<br>State what is meant by a transverse wave.", 1,
                M("The vibrations are [[perpendicular]] to the direction of energy transfer / wave travel", "allow 'at right angles'"))
        ).Img("t3-plane-mirror").Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 2) – 7 marks
        Q(2, "Who can hear a dog whistle?",
            """
            Different animals can hear different ranges of frequency.

            <table>
            <tr><th>animal</th><th>lowest frequency heard in Hz</th><th>highest frequency heard in Hz</th></tr>
            <tr><td>dog</td><td>65</td><td>45 000</td></tr>
            <tr><td>elephant</td><td>16</td><td>12 000</td></tr>
            <tr><td>bat</td><td>2000</td><td>110 000</td></tr>
            </table>
            """,
            Part("(a)", "State the range of frequencies that a healthy human ear can hear.", 1,
                M("[[20 Hz]] to [[20 000 Hz]]", "allow 20 kHz; both values needed")),
            Part("(b)", "A dog trainer uses a whistle that produces sound with a frequency of 30 000 Hz.<br>Use the table to explain why the dog can hear the whistle but the trainer cannot.", 2,
                M("30 000 Hz is [[within]] the dog's range (65 Hz – 45 000 Hz)"),
                M("30 000 Hz is [[above]] the highest frequency humans can hear (20 000 Hz)")),
            Mcq("(c)", "The trainer blows the whistle harder so the sound is louder.<br>Which property of the sound wave increases?",
                ["amplitude", "frequency", "speed", "wavelength"], 'A',
                "Loudness depends on amplitude – a louder sound has a larger amplitude. Frequency (and so wavelength) sets the pitch, and the speed of sound in air does not change."),
            Part("(d)", "State how the pitch of a sound depends on the frequency of vibration of the source.", 1,
                M("The higher the frequency, the [[higher the pitch]]")),
            Calc("(e)", "An elephant makes a low sound with a frequency of 20 Hz.<br>Calculate the time period of the sound wave.<br>Use the formula<br>frequency = 1 ÷ time period", 2, "s",
                M("Rearrangement and substitution: time period = 1 ÷ 20"),
                M("Evaluation: time period = [[0.050 s]]", "allow 0.05 s or 50 ms; allow full credit for correct answer with no working"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 7 marks
        Q(1, "Longitudinal waves on a slinky",
            "A student moves one end of a stretched slinky spring backwards and forwards to send a wave along it.\n\nFigure 3 shows the slinky at one instant.",
            Part("(a)", "Name the regions labelled P and Q.", 2,
                M("P: [[compression]]"),
                M("Q: [[rarefaction]]")),
            Part("(b)", "Name the distance labelled <em>R</em>.", 1,
                M("[[wavelength]]")),
            Part("(c)", "Describe how the coils of the slinky move as the wave passes.", 1,
                M("They vibrate backwards and forwards [[parallel]] to the direction the wave travels", "allow 'along the same direction as the energy transfer'; do not accept 'up and down'")),
            Calc("(d)", "The student moves the end of the slinky backwards and forwards 4 times every second.<br>The wavelength is 0.40 m.<br>Calculate the speed of the wave.", 2, "m/s",
                M("Substitution: wave speed = 4 × 0.40", "frequency = 4 Hz"),
                M("Evaluation: wave speed = [[1.6 m/s]]", "allow full credit for correct answer with no working")),
            Mcq("(e)", "Which of these is a longitudinal wave?",
                ["light", "microwaves", "sound", "a wave on the surface of water"], 'C',
                "Sound is longitudinal – air particles vibrate along the direction the wave travels. Light and microwaves are electromagnetic waves and water surface waves are both transverse.")
        ).Img("t3-slinky").Lv(Easy),

        // ---------------------------------------------------------------- Easy (Paper 1) – 7 marks
        Q(1, "Thunder and lightning",
            "During a thunderstorm, a girl sees a flash of lightning and then hears the thunder a few seconds later.",
            Part("(a)", "Explain why she sees the lightning before she hears the thunder.", 1,
                M("Light travels much [[faster]] than sound", "allow light 3 × 10<sup>8</sup> m/s, sound about 340 m/s")),
            Calc("(b)", "She hears the thunder 3.0 s after she sees the lightning.<br>The speed of sound in air is 340 m/s.<br>Calculate how far away the lightning is.", 2, "m",
                M("Substitution: distance = 340 × 3.0"),
                M("Evaluation: distance = [[1020 m]]", "allow 1000 m or 1.02 km; allow full credit for correct answer with no working")),
            Part("(c)", "Thunder often 'rumbles' for several seconds instead of being a single bang.<br>Suggest why.", 1,
                M("Sound is [[reflected]] (echoes) off hills / buildings / clouds so reaches her at different times", "allow 'sound from different parts of the lightning travels different distances'")),
            Mcq("(d)", "Which statement about sound waves is correct?",
                ["they are longitudinal and can be reflected and refracted", "they are longitudinal and cannot be refracted", "they are transverse and can be reflected and refracted", "they are transverse and cannot travel through air"], 'A',
                "Sound waves are longitudinal, and like all waves they can be reflected (echoes) and refracted. They are not transverse."),
            Calc("(e)", "One part of the thunder has a frequency of 85 Hz.<br>Calculate the wavelength of this sound in air.", 2, "m",
                M("Rearrangement and substitution: wavelength = 340 ÷ 85"),
                M("Evaluation: wavelength = [[4.0 m]]", "allow 4 m; allow full credit for correct answer with no working"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- Medium (Paper 1) – 9 marks
        Q(1, "Microwave ovens and satellite dishes",
            "Microwaves are used for cooking food and for satellite transmissions.",
            Calc("(a)", "A microwave oven uses microwaves with a frequency of 2.45 GHz.<br>The speed of microwaves is 3.0 × 10<sup>8</sup> m/s.<br>Calculate the wavelength of the microwaves.", 3, "m",
                M("Unit conversion: 2.45 GHz = 2.45 × 10<sup>9</sup> Hz", "−1 for a power-of-ten error"),
                M("Rearrangement and substitution: wavelength = 3.0 × 10<sup>8</sup> ÷ 2.45 × 10<sup>9</sup>"),
                M("Evaluation: wavelength = [[0.12 m]]", "allow 0.122 m or 12 cm; allow full credit for correct answer with no working")
            ).Tip("1 GHz = 10<sup>9</sup> Hz, 1 MHz = 10<sup>6</sup> Hz, 1 kHz = 10<sup>3</sup> Hz."),
            Part("(b)", "Explain how microwaves cook food.", 2,
                M("Microwaves are [[absorbed]] by water (molecules) in the food"),
                M("This increases the [[kinetic energy]] of the particles / increases the thermal energy store, so the temperature of the food rises", "allow 'heats the food from the inside'")),
            Part("(c)", "Explain why microwaves can be harmful to people and describe how a microwave oven protects the user.", 3,
                M("Microwaves can cause [[internal heating]] of body tissue", "allow 'cook the body from inside'"),
                M("The oven has a [[metal]] case / metal mesh in the door that reflects (or absorbs) the microwaves so they cannot escape"),
                M("A safety switch / interlock stops the oven producing microwaves when the door is opened"),
                M("Keep a distance from the oven / do not use a damaged oven")
            ).Lead("Any three from (at least one about the harm and one about protection):"),
            Part("(d)", "Suggest why microwaves are suitable for sending signals to and from satellites in space.", 1,
                M("Microwaves [[pass through]] the atmosphere without being absorbed / reflected", "allow 'can be sent as a narrow beam aimed at the satellite'"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 1) – 9 marks
        Q(1, "Infrared heaters and night vision",
            "Infrared radiation is used in patio heaters, night vision equipment and television remote controls.",
            Part("(a)", "Explain why infrared radiation is used in heaters.", 2,
                M("Infrared is [[absorbed]] by skin / objects"),
                M("It transfers energy to them, so their [[temperature]] increases", "allow 'increases their thermal energy store'")),
            Part("(b)", "Describe how night vision equipment uses infrared radiation to show people in the dark.", 2,
                M("People / warm objects [[emit]] more infrared than cooler surroundings"),
                M("The equipment [[detects]] the infrared and forms an image, with warmer objects showing up brighter", "allow 'converts infrared into a visible image'")),
            Part("(c)", "State the harmful effect of too much exposure to infrared radiation and one simple way of protecting against it.", 2,
                M("Infrared can cause skin [[burns]]"),
                M("Protection: keep a safe distance / put a guard around heaters / wear heat-proof gloves or clothing / limit time of exposure")),
            Calc("(d)", "The infrared radiation from a remote control has a wavelength of 940 nm.<br>1 nm = 1 × 10<sup>−9</sup> m<br>The speed of electromagnetic waves is 3.0 × 10<sup>8</sup> m/s.<br>Calculate the frequency of the infrared radiation.", 3, "Hz",
                M("Unit conversion: 940 nm = 9.4 × 10<sup>−7</sup> m"),
                M("Rearrangement and substitution: frequency = 3.0 × 10<sup>8</sup> ÷ 9.4 × 10<sup>−7</sup>"),
                M("Evaluation: frequency = [[3.2 × 10<sup>14</sup> Hz]]", "allow 3.19 × 10<sup>14</sup> Hz; allow full credit for correct answer with no working"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 1) – 8 marks
        Q(1, "Looking into a swimming pool",
            "A coin lies on the bottom of a swimming pool. Figure 4 shows one ray of light from the coin passing from the water into the air and reaching a person's eye.\n\nThe refractive index of water is 1.33.",
            Part("(a)", "Explain why the ray changes direction when it passes from the water into the air.", 2,
                M("Light [[changes speed]] at the boundary / speeds up as it enters the air", "allow 'light travels faster in air than in water'"),
                M("Because the ray meets the surface at an angle (not along the normal) it bends [[away from the normal]]")),
            Calc("(b)", "The ray meets the water surface at an angle of 30° to the normal.<br>Calculate the angle between the ray and the normal in the air.", 3, "°",
                M("Rearrangement: sin i = n × sin r, where i is the angle in air and r is the angle in water"),
                M("Substitution: sin i = 1.33 × sin 30° = 0.665"),
                M("Evaluation: i = [[42°]]", "allow 41.7°; allow full credit for correct answer with no working")
            ).Tip("In n = sin i ÷ sin r, i is always the angle in air and r the angle in the glass or water – even when light travels out of the water."),
            Part("(c)", "Use Figure 4 to explain why the coin appears to be closer to the surface than it really is.", 2,
                M("The brain assumes light travels in [[straight lines]]"),
                M("So the person traces the ray [[back]] along the dashed line, and it seems to come from a point (the image) [[higher]] than the coin")),
            Mcq("(d)", "A ray of light from the coin travels straight up along the normal.<br>What happens to it at the water surface?",
                ["it bends away from the normal", "it bends towards the normal", "it is totally internally reflected", "it passes straight through without changing direction"], 'D',
                "A ray travelling along the normal (angle of incidence 0°) changes speed but not direction. A and B only happen when the ray hits the boundary at an angle; C needs an angle bigger than the critical angle.")
        ).Img("t3-pool").Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 2) – 8 marks
        Q(2, "Echoes and the speed of sound",
            "Two students measure the speed of sound in air using an echo. Student A stands 85 m from a large wall and claps two wooden blocks together. Student B, standing next to student A, uses a stopwatch to time the interval between the clap and the echo.",
            Part("(a)", "Explain what causes an echo.", 1,
                M("Sound waves are [[reflected]] off a hard surface (the wall)")),
            Calc("(b)", "The time between the clap and the echo is 0.50 s.<br>Calculate the speed of sound.", 3, "m/s",
                M("Distance travelled by the sound = 2 × 85 = 170 m", "a candidate who uses 85 m (answer 170 m/s) scores max 2"),
                M("Substitution: speed = 170 ÷ 0.50"),
                M("Evaluation: speed = [[340 m/s]]", "allow full credit for correct answer with no working")
            ).Tip("An echo travels to the wall AND back – always double the distance."),
            Part("(c)", "Explain why this single measurement is likely to be inaccurate.", 2,
                M("Human [[reaction time]] (about 0.2 s) when starting and stopping the stopwatch"),
                M("is [[large compared with]] the 0.50 s being measured, so the percentage error is large")),
            Part("(d)", "Describe <strong>two</strong> ways the students could improve the method.", 2,
                M("Clap repeatedly in time with the echoes and time a large number (e.g. 20) of intervals, then divide by the number of intervals"),
                M("Stand further from the wall so the time is longer"),
                M("[[Repeat]] the measurement and calculate a [[mean]]"),
                M("Use two microphones connected to an electronic timer / oscilloscope / datalogger instead of a stopwatch")
            ).Lead("Any two from:")
        ).Lv(Medium),

        // ---------------------------------------------------------------- Medium (Paper 1) – 8 marks
        Q(1, "X-rays in hospitals",
            "X-rays are used in hospitals to produce images of bones inside the body.",
            Part("(a)", "Explain how an X-ray image of a broken arm is produced.", 2,
                M("X-rays [[pass through]] soft tissue / flesh but are [[absorbed]] by bone"),
                M("A detector / photographic film behind the arm records where X-rays arrive, so the bone shows up as a shadow (white area)")),
            Calc("(b)", "The X-rays used have a wavelength of 0.10 nm.<br>1 nm = 1 × 10<sup>−9</sup> m<br>The speed of X-rays is 3.0 × 10<sup>8</sup> m/s.<br>Calculate the frequency of the X-rays.", 3, "Hz",
                M("Unit conversion: 0.10 nm = 1.0 × 10<sup>−10</sup> m"),
                M("Rearrangement and substitution: frequency = 3.0 × 10<sup>8</sup> ÷ 1.0 × 10<sup>−10</sup>"),
                M("Evaluation: frequency = [[3.0 × 10<sup>18</sup> Hz]]", "allow full credit for correct answer with no working")),
            Part("(c)", "The radiographer who takes the X-ray images stands behind a lead screen.<br>Explain why.", 2,
                M("X-rays are [[ionising]] / can damage cells and cause [[cancer]] or mutations", "allow 'can kill cells'"),
                M("[[Lead]] absorbs X-rays, and the radiographer takes many X-rays each day so would otherwise receive a large total dose")),
            Mcq("(d)", "X-rays are also used to check welds in metal pipes for cracks.<br>Which property of X-rays makes this possible?",
                ["they are absorbed by all materials by the same amount", "they pass through metal more easily where there is a crack or gap", "they are reflected back to the source by metal", "they are refracted by metal so the crack glows"], 'B',
                "Less metal is in the way where there is a crack, so more X-rays get through and the crack shows up on the detector. X-rays are absorbed by different amounts by different thicknesses and materials, and the image is not formed by reflection or glowing.")
        ).Lv(Medium),
    ];
}
