using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic8QuestionsMore2
{
    public static IEnumerable<Question> All() =>
    [
        // ---------------------------------------------------------------- absolute magnitude (Physics only)
        Q(2, "Comparing the brightness of stars",
            "The table shows the absolute magnitudes of four stars.<br><table><tr><th>star</th><th>absolute magnitude</th></tr><tr><td>Rigel</td><td>−7.8</td></tr><tr><td>Sirius</td><td>+1.4</td></tr><tr><td>Sun</td><td>+4.8</td></tr><tr><td>Barnard's Star</td><td>+13.2</td></tr></table>",
            Mcq("(a)", "Which star would look brightest if all four stars were at the same distance from the Earth?",
                ["Rigel", "Sirius", "Sun", "Barnard's Star"], 'A',
                "On the magnitude scale, the smaller (more negative) the number, the brighter the star. Rigel has the most negative absolute magnitude, so it gives out the most light."),
            Part("(b)", "State which star in the table gives out the least light.", 1,
                M("[[Barnard's Star]]", "it has the largest (most positive) absolute magnitude")),
            Part("(c)", "Explain why astronomers compare stars using absolute magnitude rather than how bright the stars look from the Earth.", 2,
                M("Stars are at [[different distances]] from the Earth"),
                M("A dim star that is close can look brighter than a very bright star that is far away"),
                M("Absolute magnitude compares stars as if they were all at the same [[standard distance]], so the comparison is fair", "allow 'at 10 parsecs / 32.6 light-years'")
            ).Lead("Any two from:"),
            Part("(d)", "Complete the sentence.<br>The more negative the absolute magnitude of a star, the ........................ the star is.", 1,
                M("[[brighter]]", "allow 'more luminous'"))
        ).Lv(Easy),

        // ---------------------------------------------------------------- HR diagram regions (Physics only)
        Q(2, "Groups of stars on the HR diagram",
            "The diagram shows the outline of a Hertzsprung–Russell (HR) diagram. Four groups of stars are labelled W, X, Y and Z.",
            Part("(a)", "Name the groups of stars W, X, Y and Z.", 4,
                M("W: [[main sequence]]"),
                M("X: (red) [[giants]]"),
                M("Y: [[supergiants]]", "allow 'red supergiants'"),
                M("Z: [[white dwarfs]]")),
            Mcq("(b)", "In which group is the Sun found today?",
                ["W", "X", "Y", "Z"], 'A',
                "The Sun is a stable star fusing hydrogen in its core, so it lies on the main sequence (W). It will move to X when it becomes a red giant, and to Z when it becomes a white dwarf."),
            Part("(c)", "State one unusual feature of the surface temperature axis on an HR diagram.", 1,
                M("The temperature [[decreases]] from left to right", "allow 'the hottest stars are on the left'; allow 'the scale is not linear (equal steps do not have equal temperature differences)'"))
        ).Img("t8-hr-regions").Lv(Easy),

        // ---------------------------------------------------------------- drawing / using an HR diagram (Physics only)
        Q(2, "Plotting stars on an HR diagram",
            "A student is given data for four stars, P, Q, R and S.<br><table><tr><th>star</th><th>surface temperature in K</th><th>absolute magnitude</th></tr><tr><td>P</td><td>25 000</td><td>−4</td></tr><tr><td>Q</td><td>4000</td><td>−1</td></tr><tr><td>R</td><td>12 000</td><td>+12</td></tr><tr><td>S</td><td>3200</td><td>+12</td></tr></table>",
            Part("(a)", "The student draws an HR diagram to plot the stars.<br>Describe the main features the student's HR diagram should have.", 4,
                M("Vertical axis is [[absolute magnitude]], with the brightest (most negative) values at the [[top]]"),
                M("Horizontal axis is [[surface temperature]], with the hottest stars on the [[left]]", "allow 'temperature decreasing to the right'; allow axis labelled with star colour, blue on the left to red on the right"),
                M("The [[main sequence]] is a band running diagonally from top left to bottom right"),
                M("(Red) giants and supergiants are at the top right"),
                M("White dwarfs are at the bottom left")
            ).Lead("Any four from:").Tip("Two of the marks are for the axes – learn which way each one runs."),
            Part("(b)", "Identify the star that is a white dwarf.", 1,
                M("[[R]]")),
            Part("(c)", "Identify the star that is a red giant.", 1,
                M("[[Q]]")),
            Part("(d)", "Stars R and S have the same absolute magnitude.<br>Explain which of these two stars is larger.", 2,
                M("[[S]] is larger", "no marks for S without a reason"),
                M("S is much cooler, so each square metre of its surface gives out less light, so it needs a larger [[surface area]] to give out the same total light", "allow the reverse argument for R"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- moving around the HR diagram (Physics only)
        Q(2, "A star's path on the HR diagram",
            "The diagram shows the outline of an HR diagram with four groups of stars, W, X, Y and Z.<br>A star's position on the HR diagram changes during its life.",
            Mcq("(a)", "When the Sun becomes a red giant, how will its position on the HR diagram change?",
                ["down and to the left", "up and to the right", "down and to the right", "up and to the left"], 'B',
                "A red giant is cooler (so it moves right) but much brighter (so it moves up) than it was on the main sequence."),
            Part("(b)", "At the end of its life, the Sun will become a white dwarf in group Z.<br>Explain why white dwarfs are found at the bottom left of the HR diagram.", 3,
                M("A white dwarf is the hot [[core]] left behind after the outer layers drift away"),
                M("It has a very high surface [[temperature]], so it is on the left"),
                M("It is very [[small]] / has a very small surface area"),
                M("So it gives out very little light in total / has a dim absolute magnitude, so it is near the bottom")
            ).Lead("Any three from:"),
            Part("(c)", "A star has a mass 15 times the mass of the Sun.<br>Describe how the life cycle of this star and its path on the HR diagram are different from those of the Sun.", 6,
                M("On the main sequence the massive star is [[higher up and further left]] (brighter and hotter) than the Sun", "allow 'it is a blue star at the top left'"),
                M("Its main sequence stage is much [[shorter]]"),
                M("When its hydrogen runs out it becomes a red [[supergiant]], moving to group [[Y]] (top right / very top)"),
                M("The Sun instead becomes a red giant in group X"),
                M("The massive star explodes as a [[supernova]]"),
                M("It leaves a [[neutron star]] or a [[black hole]]"),
                M("The Sun instead loses its outer layers and becomes a white dwarf in group Z"),
                M("A black hole gives out no light, so it does not appear on the HR diagram at all")
            ).Lead("Any six from:").Tip("Link each stage of the life cycle to a region (W, X, Y or Z) on the diagram.")
        ).Img("t8-hr-regions").Lv(Hard),

        // ---------------------------------------------------------------- Doppler effect with sound (Physics only)
        Q(2, "The siren of an ambulance",
            "The diagram shows the wavefronts of sound from the siren of an ambulance. The ambulance is moving to the right. Observers A and B are standing still.",
            Mcq("(a)", "Which observer hears the siren with the higher pitch?",
                ["observer A", "observer B", "both observers hear the same pitch", "neither – pitch depends only on loudness"], 'B',
                "The ambulance is moving towards B, so the wavefronts reaching B are bunched together. B receives a shorter wavelength and a higher frequency, so hears a higher pitch."),
            Part("(b)(i)", "Compare the wavelength of the sound received by observer A with the wavelength of the sound when the ambulance is stationary.", 1,
                M("The wavelength is [[longer]]", "allow 'greater'")),
            Part("(b)(ii)", "Compare the frequency of the sound received by observer A with the frequency of the sound when the ambulance is stationary.", 1,
                M("The frequency is [[lower]]", "allow 'smaller'")),
            Part("(c)", "State the equation linking wave speed, frequency and wavelength.", 1,
                M("wave speed = frequency × wavelength", "allow v = f × λ or rearrangements")),
            Calc("(d)", "When the ambulance is stationary, the siren has a frequency of 680 Hz. The speed of sound in air is 340 m/s.<br>Calculate the wavelength of the sound.", 2, "m",
                M("Rearrangement and substitution: wavelength = 340 ÷ 680"),
                M("Evaluation: wavelength = [[0.50 m]]", "allow full credit for correct answer with no working"))
        ).Img("t8-doppler-waves").Lv(Easy),

        // ---------------------------------------------------------------- measuring red-shift from a spectrum (Physics only)
        Q(2, "Measuring the speed of galaxy G",
            "The diagram shows the absorption lines in the spectrum of hydrogen measured in a laboratory, and the absorption lines in the light from a galaxy, G.",
            Part("(a)", "The longest-wavelength line for hydrogen in the laboratory is at 656 nm.<br>Use the diagram to find the wavelength of the same line in the light from galaxy G.", 1,
                M("[[682 nm]]", "allow any value from 681 nm to 683 nm")),
            Calc("(b)", "Use the formula<br>change in wavelength ÷ reference wavelength = velocity of a galaxy ÷ speed of light<br>to calculate the velocity of galaxy G.<br>[speed of light = 3.0 × 10<sup>8</sup> m/s]", 3, "m/s",
                M("Change in wavelength = 682 − 656 = [[26 nm]]", "ECF from (a)"),
                M("Rearrangement and substitution: velocity = (26 ÷ 656) × 3.0 × 10<sup>8</sup>"),
                M("Evaluation: velocity = [[1.2 × 10<sup>7</sup> m/s]]", "allow 1.19 × 10<sup>7</sup> m/s; allow 1.1 × 10<sup>7</sup> to 1.2 × 10<sup>7</sup> m/s from readings of 681–683 nm")
            ).Tip("The nanometres cancel in the ratio, so there is no need to convert them to metres."),
            Part("(c)", "Explain how astronomers can tell that the lines in the light from galaxy G are caused by hydrogen.", 2,
                M("The lines have the same [[pattern]] / spacing as the hydrogen lines in the laboratory"),
                M("Every line is shifted by the [[same proportion]] (fraction) of its wavelength", "allow 'all lines are shifted in the same direction by a similar amount'"),
                M("Each element absorbs its own particular set of wavelengths")
            ).Lead("Any two from:"),
            Part("(d)", "State whether galaxy G is moving towards the Earth or away from the Earth. Give a reason for your answer.", 2,
                M("[[Away]] from the Earth", "no mark for 'away' without a reason"),
                M("The wavelengths have [[increased]] / the lines are [[red-shifted]]", "do not accept 'the galaxy is red'"))
        ).Img("t8-spectrum-scale").Lv(Medium),

        // ---------------------------------------------------------------- red-shift and distance graph (Physics only)
        Q(2, "Red-shift of distant galaxies",
            "Astronomers measured the red-shift of light from galaxies at different distances from the Earth.<br>The graph shows their results.",
            Part("(a)", "Describe the relationship shown by the graph.", 2,
                M("As the distance increases, the red-shift (change in wavelength ÷ reference wavelength) [[increases]]"),
                M("The best-fit line is straight and passes through the [[origin]], so they are [[directly proportional]]", "allow 'proportional' for both marks if 'straight line through origin' is also given")),
            Calc("(b)", "Use the graph to calculate the velocity of a galaxy that is 500 million light-years away.<br>[speed of light = 3.0 × 10<sup>8</sup> m/s]", 3, "m/s",
                M("Reads from graph: change in wavelength ÷ reference wavelength = [[0.035]]", "allow 0.034–0.036"),
                M("Substitution: velocity = 0.035 × 3.0 × 10<sup>8</sup>"),
                M("Evaluation: velocity = [[1.05 × 10<sup>7</sup> m/s]]", "allow 1.0–1.1 × 10<sup>7</sup> m/s; ECF from reading")),
            Calc("(c)", "In the light from galaxy X, a hydrogen line with a reference wavelength of 656 nm is observed at 688 nm.<br>Use the graph to estimate the distance to galaxy X.", 3, "million light-years",
                M("Change in wavelength = 688 − 656 = [[32 nm]]"),
                M("Change in wavelength ÷ reference wavelength = 32 ÷ 656 = [[0.049]]", "allow 0.0488"),
                M("Reads distance from graph: [[700 million light-years]]", "allow 680–710 million light-years; ECF from the ratio")
            ).Tip("Work out the ratio first, then go across from the y-axis to the line and down to the x-axis."),
            Part("(d)", "Explain why the results on this graph provide evidence that the universe is expanding.", 3,
                M("All the galaxies show red-shift, so they are all moving [[away]] from us"),
                M("Galaxies that are further away have a bigger red-shift, so they are moving away [[faster]]"),
                M("This is what happens if space itself is [[expanding]] / every galaxy is moving away from every other galaxy"),
                M("Running the expansion backwards suggests the universe began from a single small point (the Big Bang)")
            ).Lead("Any three from:")
        ).Img("t8-redshift-distance-graph").Lv(Hard),

        // ---------------------------------------------------------------- blue-shift of Andromeda (Physics only)
        Q(2, "A galaxy moving towards us",
            "The Andromeda galaxy is the nearest large galaxy to the Milky Way. Unlike most galaxies, its light is blue-shifted.",
            Mcq("(a)", "What does blue-shifted mean?",
                [
                    "The observed wavelength is shorter than the reference wavelength.",
                    "The galaxy is made only of blue stars.",
                    "The observed frequency is lower than the reference frequency.",
                    "The observed wavelength is longer than the reference wavelength."
                ], 'A',
                "Blue-shift means the lines are moved towards the blue (short-wavelength) end of the spectrum because the source is moving towards us. C and D describe red-shift, and B confuses blue-shift with the colour of the stars."),
            Calc("(b)", "A hydrogen line has a reference wavelength of 656.28 nm. In the light from Andromeda, this line is observed at 655.63 nm.<br>Use the formula<br>change in wavelength ÷ reference wavelength = velocity of a galaxy ÷ speed of light<br>to calculate the speed of Andromeda towards the Milky Way.<br>[speed of light = 3.0 × 10<sup>8</sup> m/s]", 3, "m/s",
                M("Change in wavelength = 656.28 − 655.63 = [[0.65 nm]]", "ignore the minus sign"),
                M("Rearrangement and substitution: speed = (0.65 ÷ 656.28) × 3.0 × 10<sup>8</sup>"),
                M("Evaluation: speed = [[3.0 × 10<sup>5</sup> m/s]]", "allow 2.97 × 10<sup>5</sup> m/s")),
            Part("(c)", "Explain why the wavelengths do not need to be converted from nm to m in (b).", 1,
                M("They are divided, so the units [[cancel]] / the ratio has no unit", "allow 'both wavelengths are in the same unit'")),
            Calc("(d)", "Andromeda is 2.4 × 10<sup>22</sup> m away from the Milky Way.<br>Assuming its speed stays constant, calculate how long it will take Andromeda to reach the Milky Way. Give your answer in years.<br>[1 year = 3.15 × 10<sup>7</sup> s]", 3, "years",
                M("Rearrangement and substitution: time = distance ÷ speed = 2.4 × 10<sup>22</sup> ÷ 3.0 × 10<sup>5</sup>", "ECF from (b)"),
                M("Evaluation: time = [[8.0 × 10<sup>16</sup> s]]", "allow 8.1 × 10<sup>16</sup> s"),
                M("Unit conversion: 8.0 × 10<sup>16</sup> ÷ 3.15 × 10<sup>7</sup> = [[2.5 × 10<sup>9</sup> years]]", "allow 2.5–2.6 × 10<sup>9</sup> years")),
            Part("(e)", "A student says:<br><em>'The blue-shift of Andromeda proves that the universe is not expanding.'</em><br>Evaluate the student's statement.", 4,
                M("Andromeda is only [[one]] galaxy, and it is very close to us"),
                M("(Almost) all other galaxies are [[red-shifted]], so they are moving away"),
                M("More distant galaxies have greater red-shift, which is the general pattern of an expanding universe"),
                M("Nearby galaxies can move towards each other because of the [[gravitational]] attraction between them, which is stronger than the effect of expansion over short distances"),
                M("Other evidence, such as the [[CMB]], also supports an expanding universe that began with the Big Bang"),
                M("Conclusion: the student is wrong – one blue-shifted galaxy does not disprove expansion", "only award with at least one supporting reason")
            ).Lead("Any four from:")
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- CMB (Physics only)
        Q(2, "The cosmic microwave background",
            "In 1964, two radio engineers detected a faint background signal that their aerial picked up whichever way it was pointed. This was cosmic microwave background (CMB) radiation.",
            Mcq("(a)", "Which statement about CMB radiation is correct?",
                [
                    "It comes only from the direction of the Sun.",
                    "It is detected from all directions in space.",
                    "It is emitted by the Earth's atmosphere.",
                    "It is gamma radiation from exploding stars."
                ], 'B',
                "CMB radiation reaches us almost equally from every direction because it fills the whole universe. It does not come from the Sun, the atmosphere or supernovae."),
            Part("(b)", "Describe the origin of CMB radiation.", 2,
                M("It is radiation left over from the [[early]] universe / shortly after the Big Bang"),
                M("It was very high-energy (short wavelength) radiation when the universe was very hot"),
                M("As the universe [[expanded]] and cooled, its wavelength was stretched into the [[microwave]] region", "allow 'it was red-shifted'")
            ).Lead("Any two from:"),
            Calc("(c)", "The CMB radiation has its peak intensity at a wavelength of 1.06 mm.<br>Calculate the frequency of this radiation.<br>[speed of electromagnetic waves = 3.0 × 10<sup>8</sup> m/s]", 3, "Hz",
                M("Unit conversion: 1.06 mm = [[1.06 × 10<sup>−3</sup> m]]"),
                M("Recall, rearrangement and substitution: frequency = wave speed ÷ wavelength = 3.0 × 10<sup>8</sup> ÷ 1.06 × 10<sup>−3</sup>"),
                M("Evaluation: frequency = [[2.8 × 10<sup>11</sup> Hz]]", "allow 2.83 × 10<sup>11</sup> Hz; 2.8 × 10<sup>8</sup> Hz (mm not converted) scores 2 marks")),
            Part("(d)", "Explain why the discovery of CMB radiation supported the Big Bang theory rather than the Steady State theory.", 2,
                M("The Big Bang theory [[predicts]] radiation left over from a hot, dense early universe"),
                M("The Steady State theory has no hot, dense beginning, so it cannot [[explain]] radiation coming evenly from all directions"))
        ).Lv(Medium),

        // ---------------------------------------------------------------- past evolution of the universe (Physics only)
        Q(2, "The history of the universe",
            "Cosmologists use observations to work out how the universe has changed since it began.",
            Mcq("(a)", "According to the Big Bang theory, how did the universe begin?",
                [
                    "when the Sun formed, about 4.6 billion years ago",
                    "from a very small, extremely hot and dense region, about 14 billion years ago",
                    "as a collection of galaxies that has always existed",
                    "when the first stars exploded as supernovae"
                ], 'B',
                "The Big Bang theory says everything began from a tiny, very hot, very dense region about 13.8 billion years ago. The Sun (A) formed much later, C describes a universe with no beginning, and stars (D) could only form after the universe had cooled."),
            Part("(b)", "Describe how the universe has changed from the Big Bang to the present day.", 4,
                M("The universe began very small, very [[hot]] and very [[dense]]"),
                M("It has been [[expanding]] ever since"),
                M("As it expanded it [[cooled]]"),
                M("Atoms (of hydrogen and helium) formed once it was cool enough"),
                M("[[Gravity]] pulled clouds of gas together to form stars and galaxies"),
                M("Heavier elements were made by fusion in stars and in supernovae"),
                M("The radiation from the early universe is still detected today as the CMB")
            ).Lead("Any four from:"),
            Part("(c)", "Astronomers observe a galaxy that is 1.3 billion light-years away.<br>Explain why they see the galaxy as it was 1.3 billion years ago.", 2,
                M("Light travels at a [[finite]] (fixed) speed", "allow 'light takes time to travel'"),
                M("The light has taken [[1.3 billion years]] to reach the Earth, so it left the galaxy 1.3 billion years ago")),
            Part("(d)", "Explain why the universe must have been hotter in the past than it is now.", 2,
                M("The universe is [[expanding]], so in the past it was smaller / denser"),
                M("The same energy was packed into a smaller volume, so the temperature was higher"),
                M("The CMB radiation had a [[shorter]] wavelength (higher energy) in the past and has been stretched by the expansion")
            ).Lead("Any two from:")
        ).Lv(Hard),

        // ---------------------------------------------------------------- Big Bang vs Steady State (Physics only)
        Q(2, "Big Bang or Steady State?",
            "In the 20th century there were two main theories about the universe.<br><strong>Steady State theory:</strong> the universe has always existed and is expanding, but new matter is continuously created so the universe always looks the same.<br><strong>Big Bang theory:</strong> the universe began from a very small, hot, dense region and has been expanding and cooling ever since.",
            Calc("(a)", "A hydrogen line with a reference wavelength of 486 nm is observed at 503 nm in the light from a distant galaxy.<br>Use the formula<br>change in wavelength ÷ reference wavelength = velocity of a galaxy ÷ speed of light<br>to calculate the velocity of the galaxy.<br>[speed of light = 3.0 × 10<sup>8</sup> m/s]", 3, "m/s",
                M("Change in wavelength = 503 − 486 = [[17 nm]]"),
                M("Rearrangement and substitution: velocity = (17 ÷ 486) × 3.0 × 10<sup>8</sup>"),
                M("Evaluation: velocity = [[1.05 × 10<sup>7</sup> m/s]]", "allow 1.0 × 10<sup>7</sup> m/s or 1.049 × 10<sup>7</sup> m/s")),
            Calc("(b)", "The galaxy is 4.6 × 10<sup>24</sup> m away.<br>Assume the galaxy has moved away from us at a constant speed since the Big Bang.<br>Use your answer to (a) to estimate the age of the universe in years.<br>[1 year = 3.15 × 10<sup>7</sup> s]", 3, "years",
                M("Rearrangement and substitution: time = distance ÷ speed = 4.6 × 10<sup>24</sup> ÷ 1.05 × 10<sup>7</sup>", "ECF from (a)"),
                M("Evaluation: time = [[4.4 × 10<sup>17</sup> s]]"),
                M("Unit conversion: 4.4 × 10<sup>17</sup> ÷ 3.15 × 10<sup>7</sup> = [[1.4 × 10<sup>10</sup> years]]", "allow 14 billion years; allow 1.39 × 10<sup>10</sup> years")
            ).Tip("Big numbers in standard form are easy to mistype – check the powers of ten on your calculator."),
            Part("(c)", "Both theories can explain why the light from distant galaxies is red-shifted.<br>Evaluate the evidence for the two theories and explain why almost all scientists now accept the Big Bang theory.", 6,
                M("Red-shift shows that galaxies are moving [[away]] and the universe is [[expanding]] – this fits both theories"),
                M("So red-shift alone cannot decide between the theories"),
                M("In the Big Bang theory, running the expansion backwards gives a small, [[hot]], dense beginning"),
                M("The Big Bang theory predicted radiation left over from this hot early universe"),
                M("[[CMB]] radiation was discovered coming (almost) evenly from all directions, as predicted"),
                M("Its wavelength has been stretched into the microwave region by the expansion, which fits the Big Bang"),
                M("The Steady State theory cannot [[explain]] the CMB"),
                M("Very distant galaxies (seen as they were long ago) look different from nearby ones, so the universe has changed over time – this contradicts the Steady State theory"),
                M("The continuous creation of new matter needed by the Steady State theory has never been observed"),
                M("Conclusion: only the Big Bang theory explains all of the evidence, so it is accepted", "only award with supporting reasons")
            ).Lead("Any six from:").Tip("'Evaluate' means weigh up both theories and finish with a conclusion supported by evidence.")
        ).Lv(VeryHard),

        // ---------------------------------------------------------------- rotating galaxy (synoptic: red-shift + orbital speed)
        Q(2, "A spinning galaxy",
            "A spiral galaxy is moving away from the Earth. The galaxy is also spinning, and astronomers see it edge-on. The table shows the observed wavelength of one hydrogen line, measured at three places on the galaxy. The reference wavelength of this line is 656.0 nm.<br><table><tr><th>part of galaxy</th><th>observed wavelength in nm</th></tr><tr><td>left edge</td><td>662.0</td></tr><tr><td>centre</td><td>661.5</td></tr><tr><td>right edge</td><td>661.0</td></tr></table>[speed of light = 3.0 × 10<sup>8</sup> m/s]",
            Calc("(a)", "Use the formula<br>change in wavelength ÷ reference wavelength = velocity of a galaxy ÷ speed of light<br>to calculate the velocity of the centre of the galaxy away from the Earth.", 3, "m/s",
                M("Change in wavelength = 661.5 − 656.0 = [[5.5 nm]]"),
                M("Rearrangement and substitution: velocity = (5.5 ÷ 656.0) × 3.0 × 10<sup>8</sup>"),
                M("Evaluation: velocity = [[2.5 × 10<sup>6</sup> m/s]]", "allow 2.52 × 10<sup>6</sup> m/s")),
            Part("(b)", "Explain why the light from the left edge has a greater red-shift than the light from the right edge.", 2,
                M("Because the galaxy is spinning, the left edge is moving [[away]] from us relative to the centre and the right edge is moving [[towards]] us relative to the centre"),
                M("So the left edge has a greater total speed away from the Earth (rotation adds to the galaxy's speed on one side and subtracts on the other)", "allow 'the left edge is moving away faster than the right edge'")),
            Calc("(c)", "Show that the stars at the edge of the galaxy orbit the centre at a speed of about 2.3 × 10<sup>5</sup> m/s.", 3, null,
                M("Difference in wavelength between edge and centre = 662.0 − 661.5 = [[0.5 nm]]", "allow (662.0 − 661.0) ÷ 2"),
                M("Substitution: speed = (0.5 ÷ 656.0) × 3.0 × 10<sup>8</sup>", "allow (velocity of left edge − velocity of centre) using full calculations"),
                M("Evaluation: speed = [[2.29 × 10<sup>5</sup> m/s]]", "must be given to at least 3 significant figures, or be clearly correct working leading to 2.3 × 10<sup>5</sup> m/s")
            ).Tip("The rotation speed is the difference between the edge and the centre – not the full red-shift of the edge."),
            Calc("(d)", "The stars at the edge of the galaxy are 4.5 × 10<sup>20</sup> m from the centre.<br>Use the formula<br>orbital speed = (2 × π × orbital radius) ÷ time period<br>to calculate the time for one of these stars to orbit the centre of the galaxy once. Give your answer in years.<br>[1 year = 3.15 × 10<sup>7</sup> s]", 3, "years",
                M("Rearrangement and substitution: time period = (2 × π × 4.5 × 10<sup>20</sup>) ÷ 2.3 × 10<sup>5</sup>"),
                M("Evaluation: time period = [[1.2 × 10<sup>16</sup> s]]", "allow 1.23–1.24 × 10<sup>16</sup> s"),
                M("Unit conversion: 1.2 × 10<sup>16</sup> ÷ 3.15 × 10<sup>7</sup> = [[3.9 × 10<sup>8</sup> years]]", "allow 3.8–3.9 × 10<sup>8</sup> years; ECF from incorrect time in seconds")),
            Part("(e)", "Name the force that keeps the stars in orbit around the centre of the galaxy.", 1,
                M("[[Gravitational]] force", "allow gravity"))
        ).Lv(VeryHard),
    ];
}
