using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic8Questions
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- Q1 – orbits and gravity
        Q(1, "The International Space Station",
            "The International Space Station (ISS) is an artificial satellite that orbits the Earth.",
            Mcq("(a)", "Which list puts these in order of size, from smallest to largest?",
                [
                    "Milky Way, Solar System, Universe",
                    "Solar System, Universe, Milky Way",
                    "Solar System, Milky Way, Universe",
                    "Universe, Milky Way, Solar System"
                ], 'C',
                "Our Solar System is one small part of the Milky Way galaxy, and the Universe contains billions of galaxies. A, B and D put the three in the wrong order."),
            Calc("(b)", "The ISS orbits at a radius of 6.78 × 10<sup>6</sup> m from the centre of the Earth. One complete orbit takes 92.5 minutes.<br>Use the formula<br>orbital speed = (2 × π × orbital radius) ÷ time period<br>to calculate the orbital speed of the ISS in m/s.", 3, "m/s",
                M("Unit conversion: 92.5 minutes = 92.5 × 60 = [[5550 s]]"),
                M("Substitution: orbital speed = (2 × π × 6.78 × 10<sup>6</sup>) ÷ 5550"),
                M("Evaluation: orbital speed = [[7680 m/s]]", "allow 7700 m/s or 7.7 × 10<sup>3</sup> m/s (unrounded 7675.7…); 460 000 m/s (time left in minutes) scores 2 marks")),
            Part("(c)", "Name the force that keeps the ISS in orbit around the Earth.", 1,
                M("[[Gravitational]] force (of the Earth)", "allow gravity / weight; do not accept 'centrifugal force'")),
            Part("(d)", "The diagram shows the orbit of a planet and the orbit of a comet around the Sun.<br>Describe how the orbit of the comet is different from the orbit of the planet.", 3,
                M("The comet's orbit is a very [[elongated]] ellipse; the planet's orbit is almost circular", "allow 'eccentric' / 'elliptical' / 'oval'"),
                M("The comet's distance from the Sun changes a lot; the planet stays at about the same distance"),
                M("The Sun is [[not at the centre]] of the comet's orbit", "allow 'the Sun is near one end of the orbit'"),
                M("The comet's [[speed]] changes – fastest when it is closest to the Sun"),
                M("The comet takes much longer to complete one orbit / has a longer time period"),
                M("The comet's orbit may be in a different plane (tilted) from the planets' orbits")
            ).Lead("Any three from:").Img("t8-comet-orbit")
             .Tip("Compare both orbits in each point – don't just describe the comet."),
            Calc("(e)(i)", "An astronaut has a mass of 80 kg. When she stands on the Moon her weight is 128 N.<br>Calculate the gravitational field strength on the Moon.", 2, "N/kg",
                M("Rearrangement and substitution: g = weight ÷ mass = 128 ÷ 80", "allow 128 = 80 × g"),
                M("Evaluation: g = [[1.6 N/kg]]", "allow full credit for correct answer with no working")),
            Part("(e)(ii)", "Explain why the gravitational field strength on the Moon is smaller than on the Earth.", 1,
                M("The Moon has a smaller [[mass]] (than the Earth)", "ignore references to the Moon's size or radius alone; do not accept 'there is no atmosphere'"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- Q2 – stellar evolution and the HR diagram (Physics only)
        Q(2, "The life of a star",
            "Astronomers classify stars according to their colour.",
            Mcq("(a)", "Which colour of star has the highest surface temperature?",
                ["red", "yellow", "white", "blue"], 'D',
                "A star's colour depends on its surface temperature: blue stars are the hottest and red stars are the coolest. Yellow (like the Sun) and white stars are in between."),
            Part("(b)", "Describe the life cycle of a star with a similar mass to the Sun, starting from a nebula.", 4,
                M("A [[nebula]] (cloud of gas and dust) is pulled together by [[gravity]]"),
                M("It becomes hot enough for nuclear [[fusion]] of hydrogen to start"),
                M("It becomes a [[main sequence]] star, which is stable because the inward force of gravity is balanced by outward pressure from fusion"),
                M("When the hydrogen in the core runs out, the star expands to become a [[red giant]]"),
                M("The outer layers drift away (as a planetary nebula)"),
                M("The core shrinks to become a [[white dwarf]], which slowly cools", "stages must be in the correct order")
            ).Lead("Any four from:"),
            Part("(c)", "Describe how the life cycle of a star with a much larger mass than the Sun is different after its main sequence stage.", 3,
                M("It becomes a red [[supergiant]]", "allow 'a very large red giant'"),
                M("It explodes as a [[supernova]]"),
                M("The core collapses to form a [[neutron star]]"),
                M("If the star is very massive, the core becomes a [[black hole]]")
            ).Lead("Any three from:").Tip("Massive stars never become white dwarfs – they end as a neutron star or black hole."),
            Part("(d)(i)", "The diagram shows a Hertzsprung–Russell (HR) diagram. Four stars, A, B, C and D, are marked. Star D is the Sun.<br>The vertical axis shows absolute magnitude.<br>State what is meant by the absolute magnitude of a star.", 1,
                M("How bright the star would appear from a [[standard distance]]", "allow 'from 10 parsecs (32.6 light-years) away'; allow 'if all stars were the same distance away'; do not accept 'how bright the star is' alone")
            ).Img("t8-hr-diagram"),
            Mcq("(d)(ii)", "Which star on the HR diagram is a white dwarf?",
                ["star A", "star B", "star C", "star D"], 'A',
                "White dwarfs are very hot but very dim, so they are at the bottom left of the HR diagram. B is a hot, bright main sequence star, C is a cool, bright red giant and D (the Sun) is a main sequence star."),
            Part("(d)(iii)", "Star C has a lower surface temperature than star D, but a much brighter absolute magnitude.<br>Explain how this is possible.", 2,
                M("Star C is much [[larger]] than star D / has a much larger surface area", "allow 'C is a (red) giant'"),
                M("So it gives out more light (energy) in total, even though each square metre of its surface gives out less", "allow 'more surface emits light'"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- Q3 – red-shift and the Big Bang (Physics only)
        Q(2, "Red-shift and the Big Bang",
            "Astronomers study the light from distant galaxies.",
            Mcq("(a)", "A galaxy is moving away from the Earth.<br>Compared with the light the galaxy emits, how is the light observed on Earth different?",
                [
                    "The wavelength is longer and the frequency is lower.",
                    "The wavelength is shorter and the frequency is higher.",
                    "The wavelength is longer and the frequency is higher.",
                    "The wavelength is longer and the frequency is unchanged."
                ], 'A',
                "When a source moves away, the waves are stretched out, so the observed wavelength increases and the frequency decreases (the wave speed stays the same). C and D are impossible because if the wavelength increases at the same wave speed the frequency must fall."),
            Part("(b)", "The diagram shows the dark absorption lines in light from the Sun and in light from a distant galaxy.<br>Describe how the spectrum from the galaxy is different from the spectrum from the Sun.", 1,
                M("The (same pattern of) lines are shifted towards the [[red]] end / to longer wavelengths", "allow 'the lines are red-shifted'; do not accept 'the galaxy is red'")
            ).Img("t8-spectra"),
            Calc("(c)", "One line in the spectrum of hydrogen has a wavelength of 656 nm when measured in a laboratory.<br>In the light from the galaxy, this line has a wavelength of 669 nm.<br>Use the formula<br>change in wavelength ÷ reference wavelength = velocity of galaxy ÷ speed of light<br>to calculate the velocity of the galaxy.<br>[speed of light = 3.0 × 10<sup>8</sup> m/s]", 3, "m/s",
                M("Change in wavelength = 669 − 656 = [[13 nm]]"),
                M("Rearrangement and substitution: velocity = (13 ÷ 656) × 3.0 × 10<sup>8</sup>", "ECF from change in wavelength; no need to convert nm to m because the units cancel"),
                M("Evaluation: velocity = [[5.9 × 10<sup>6</sup> m/s]]", "allow 5.95 × 10<sup>6</sup> m/s (unrounded 5 945 122); using 669 nm as the reference wavelength (5.8 × 10<sup>6</sup> m/s) scores 2 marks")
            ).Tip("Remember to find the CHANGE in wavelength first – don't use 669 nm on its own."),
            Part("(d)", "A second galaxy is much further away from the Earth than the first galaxy.<br>Describe how the red-shift of the light from the second galaxy compares with the first, and state what this tells us about the second galaxy.", 2,
                M("The second galaxy has a [[greater]] red-shift", "allow 'its lines are shifted further towards red'"),
                M("So it is moving away [[faster]] (than the first galaxy)", "allow 'its velocity away from us is greater'")),
            Part("(e)", "The Big Bang theory says that the universe began from a single point and has been expanding ever since.<br>Explain how red-shift and cosmic microwave background (CMB) radiation provide evidence for the Big Bang theory.", 5,
                M("Light from (almost) all distant galaxies is [[red-shifted]]"),
                M("So the galaxies are all moving [[away]] from us"),
                M("More distant galaxies have a greater red-shift, so they are moving away [[faster]]"),
                M("This shows the universe is [[expanding]]"),
                M("Tracing the expansion backwards means the universe started from a very small, hot, dense point"),
                M("[[Microwave]] radiation (CMB) is detected coming from all directions in space", "allow 'evenly / uniformly from all directions'"),
                M("CMB is radiation left over from the [[early]] hot universe / from shortly after the Big Bang"),
                M("As the universe expanded and cooled, this radiation was stretched (red-shifted) into the microwave region", "allow 'its wavelength increased'"),
                M("The Steady State theory cannot explain the CMB, so it supports the Big Bang theory")
            ).Lead("Any five from:").Tip("For full marks you need to use BOTH pieces of evidence – red-shift and CMB.")
        ).Lv(Hard),
    ];
}
