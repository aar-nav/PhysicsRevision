using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic3Questions
{
    public static IEnumerable<Question> All() =>
    [
        Q(1, "Describing waves",
            "Waves transfer energy and information from one place to another without transferring matter.\n\nFigure 1 shows a wave travelling along a rope at one instant.",
            Mcq("(a)", "Which of these electromagnetic waves has the longest wavelength?",
                ["gamma rays", "infrared", "microwaves", "ultraviolet"], 'C',
                "In order of decreasing wavelength the spectrum is radio, microwaves, infrared, visible, ultraviolet, x-rays, gamma rays. Microwaves come before infrared, ultraviolet and gamma rays, so they have the longest wavelength of the four. Gamma rays have the shortest."),
            Part("(b)(i)", "Use Figure 1 to determine the amplitude of the wave.", 1,
                M("amplitude = [[2.0 cm]]", "allow 2 cm; do not accept 4.0 cm (that is peak-to-trough)")
            ).Tip("Amplitude is measured from the middle (rest) line to a peak, not from a trough to a peak."),
            Part("(b)(ii)", "Use Figure 1 to determine the wavelength of the wave.", 1,
                M("wavelength = [[20 cm]]", "allow 0.20 m; do not accept 10 cm (that is half a wave)")),
            Part("(c)", "State the equation linking wave speed, frequency and wavelength.", 1,
                M("wave speed = frequency × wavelength", "allow rearrangements and standard symbols, e.g. v = f × λ")),
            Calc("(d)", "A local radio station broadcasts radio waves with a frequency of 98 MHz.<br>Radio waves travel at 3.0 × 10<sup>8</sup> m/s.<br>Calculate the wavelength of these radio waves.", 3, "m",
                M("Unit conversion: 98 MHz = 98 000 000 Hz (9.8 × 10<sup>7</sup> Hz)", "−1 for a power-of-ten error, e.g. using 98 Hz"),
                M("Rearrangement and substitution: wavelength = 3.0 × 10<sup>8</sup> ÷ 9.8 × 10<sup>7</sup>"),
                M("Evaluation: wavelength = [[3.1 m]]", "allow 3.06 m; allow full credit for correct answer with no working")),
            Part("(e)", "An ambulance with its siren sounding drives quickly towards a person standing on the pavement.<br>Explain why the sound that the person hears has a higher frequency than the sound the siren actually produces.", 2,
                M("The source is [[moving towards]] the observer, so it moves forward between emitting one wavefront and the next"),
                M("So the wavefronts are [[closer together]] / bunched up in front of the ambulance"),
                M("So the [[wavelength]] reaching the person is [[shorter]]"),
                M("Speed of sound is unchanged, so more waves reach the person each second – frequency is higher", "just naming the 'Doppler effect' scores no marks on its own")
            ).Lead("Any two from:"),
            Part("(f)", "Ultraviolet radiation from the Sun can be harmful to people.<br>Describe the harmful effects of too much exposure to ultraviolet radiation and how people can protect themselves.", 3,
                M("[[Damage to surface cells]] of the skin / sunburn"),
                M("Can cause [[skin cancer]]", "allow 'mutations in skin cells'"),
                M("Can damage the eyes / cause [[blindness]]", "allow cataracts"),
                M("Protection: use [[sunscreen]] / sun cream"),
                M("Protection: wear [[sunglasses]] that block UV"),
                M("Protection: cover skin with clothing / hat, or stay in the shade / limit time in the Sun")
            ).Lead("Any three from (max two marks for effects only or protection only):")
        ).Img("t3-wave-graph").Lv(Medium),

        Q(1, "Refraction in a glass block",
            "A student investigates how light is refracted by a rectangular glass block.\n\nFigure 2 shows the path of one ray of light through the block.",
            Part("(a)", "Describe how the student could use a ray box, the glass block, paper and a protractor to determine the refractive index of the glass.", 5,
                M("MP1: Place the block on paper and [[draw around]] its outline"),
                M("MP2: Draw a [[normal]] at 90° to the surface where the ray will enter"),
                M("MP3: Shine a narrow ray from the ray box at the block, hitting the point where the normal meets the surface"),
                M("MP4: Mark the path of the incident ray and the emergent ray with dots / crosses"),
                M("MP5: Remove the block and join the points to draw the [[refracted ray]] inside the block"),
                M("MP6: Measure the [[angle of incidence]] and [[angle of refraction]] from the normal with the protractor"),
                M("MP7: [[Repeat]] for several different angles of incidence"),
                M("MP8: Calculate n = sin i ÷ sin r for each and find the [[mean]] / plot sin i against sin r and use the gradient")
            ).Lead("Any five from:").Tip("Angles in ray diagrams are ALWAYS measured from the normal, not from the surface of the block."),
            Part("(b)", "State the equation linking refractive index, angle of incidence and angle of refraction.", 1,
                M("refractive index = sin(angle of incidence) ÷ sin(angle of refraction)", "allow n = sin i / sin r")),
            Calc("(c)", "For one ray, the angle of incidence is 40° and the angle of refraction is 25°.<br>Calculate the refractive index of the glass.", 2, null,
                M("Substitution: n = sin 40° ÷ sin 25° (= 0.643 ÷ 0.423)"),
                M("Evaluation: n = [[1.52]]", "allow 1.5; refractive index has no unit – ignore any unit given; allow full credit for correct answer with no working")),
            Calc("(d)", "Calculate the critical angle for this glass.", 2, "°",
                M("Substitution: sin c = 1 ÷ 1.52 (= 0.658)", "ECF from (c)"),
                M("Evaluation: c = [[41°]]", "allow 41.1°; using 1.5 gives 41.8°, allow 42°")
            ).Tip("Remember the inverse sin (sin⁻¹) step – 0.658 is sin c, not the angle itself."),
            Part("(e)", "Optical fibres are thin strands of glass used to carry information as pulses of light.<br>Explain how light is transmitted along an optical fibre.", 2,
                M("Light hits the inside surface of the fibre at an angle [[greater than the critical angle]]"),
                M("So [[total internal reflection]] occurs"),
                M("The light reflects repeatedly along the fibre / none escapes through the sides", "ignore 'light bounces' without TIR")
            ).Lead("Any two from:")
        ).Img("t3-glass-block").Lv(Hard),

        Q(2, "Sound and the oscilloscope",
            "A student holds a microphone close to a vibrating tuning fork. The microphone is connected to an oscilloscope.\n\nFigure 3 shows the trace on the oscilloscope screen.",
            Mcq("(a)", "What is the range of frequencies that a healthy human ear can hear?",
                ["2 Hz to 2000 Hz", "20 Hz to 2000 Hz", "20 Hz to 20 000 Hz", "200 Hz to 200 000 Hz"], 'C',
                "Humans can hear from about 20 Hz up to 20 000 Hz (20 kHz). Range B stops far too low, range A starts and ends too low, and range D includes ultrasound that we cannot hear."),
            Part("(b)", "Sound waves are longitudinal waves.<br>Explain the difference between a longitudinal wave and a transverse wave.", 2,
                M("In a longitudinal wave the particles vibrate [[parallel]] to the direction of energy transfer / travel of the wave", "allow 'back and forth along the direction of travel'; allow 'has compressions and rarefactions'"),
                M("In a transverse wave the vibrations are [[perpendicular]] to the direction of energy transfer / travel of the wave", "allow 'at right angles'")
            ).Tip("Always compare the vibration direction with the direction the ENERGY travels."),
            Calc("(c)(i)", "The timebase of the oscilloscope is set to 0.5 ms per division.<br>Use Figure 3 to determine the time period of the sound wave.", 1, "ms",
                M("One wave = 4 divisions, so time period = 4 × 0.5 = [[2.0 ms]]", "allow 0.0020 s")),
            Calc("(c)(ii)", "Calculate the frequency of the sound wave.<br>Use the formula<br>frequency = 1 ÷ time period", 2, "Hz",
                M("Unit conversion and substitution: f = 1 ÷ 0.0020 s", "ECF from (c)(i)"),
                M("Evaluation: f = [[500 Hz]]", "an answer of 0.5 (from not converting ms) scores 1 mark; allow full credit for correct answer with no working")),
            Part("(d)", "The student now uses a different tuning fork that produces a louder sound with a higher pitch. The oscilloscope settings are not changed.<br>Describe how the trace would be different.", 2,
                M("The waves are [[taller]] / have a greater [[amplitude]] (because the sound is louder)"),
                M("[[More waves]] are shown on the screen / each wave is narrower / shorter time period (because the frequency is higher)", "allow 'waves closer together'")),
            Part("(e)", "The student and a friend want to measure the speed of sound in air outdoors.<br>They have a pair of wooden blocks, a stopwatch and a measuring tape.<br>Describe a method they could use.", 4,
                M("Measure a large distance (e.g. 100 m or more) between the two students with the [[measuring tape]]", "allow trundle wheel"),
                M("One student bangs the blocks together; the other [[starts]] the stopwatch when they [[see]] the blocks hit"),
                M("And [[stops]] the stopwatch when they [[hear]] the sound"),
                M("Calculate speed = [[distance ÷ time]]"),
                M("[[Repeat]] several times and take a mean time"),
                M("Use a large distance so that reaction time is small compared with the time measured")
            ).Lead("Any four from:")
        ).Img("t3-oscilloscope").Lv(Medium),
    ];
}
