using static PhysicsRevision.Data.Seed.Build;

namespace PhysicsRevision.Data.Seed.Questions;

public static class Topic5Questions
{
    public static IEnumerable<Question> All() =>
    [
        Q(1, "Density of a pebble",
            "A student wants to find the density of a small pebble. The pebble has an irregular shape.",
            Part("(a)", "Describe how the student could determine the density of the pebble in the laboratory.", 5,
                M("Measure the mass of the pebble using a (top-pan) [[balance]]"),
                M("Part-fill a [[measuring cylinder]] with water and record the volume reading", "allow use a displacement (eureka) can and collect the water that overflows in a measuring cylinder"),
                M("Lower the pebble gently into the water (e.g. on a thread) so it is completely covered"),
                M("Record the new volume reading"),
                M("Volume of pebble = [[difference]] between the two readings", "allow volume of water that overflows from the eureka can"),
                M("Read the scale at eye level, at the bottom of the meniscus"),
                M("Calculate density = mass ÷ volume"),
                M("Repeat the measurements and calculate a mean")
            ).Lead("Any five from:").Tip("For an irregular object, the volume comes from the water it displaces – say clearly how you find it."),
            Part("(b)(i)", "State the equation linking density, mass and volume.", 1,
                M("density = mass ÷ volume", "allow ρ = m ÷ V; allow rearrangements")),
            Calc("(b)(ii)", "The mass of the pebble is 54 g.<br>The diagram shows the measuring cylinder before and after the pebble is added.\n\nCalculate the density of the pebble in kg/m³.", 3, "kg/m³",
                M("Volume read from the diagram: 60 − 40 = [[20 cm³]]"),
                M("Substitution: density = 54 ÷ 20 (= 2.7 g/cm³)", "allow substitution in SI units: 0.054 ÷ 0.000 020"),
                M("Evaluation with unit conversion: density = [[2700 kg/m³]]", "2.7 (not converted to kg/m³) scores 2 marks; allow full credit for correct answer with no working")
            ).Img("t5-displacement").Tip("1 g/cm³ = 1000 kg/m³ – multiply by 1000 to convert."),
            Mcq("(c)", "Which of these units is the same as the pascal (Pa)?",
                ["N/m²", "N m", "kg/m³", "N/m"], 'A',
                "Pressure = force ÷ area, so its unit is newtons per square metre (N/m²), which is the pascal. B (N m) is the unit of a moment or of work done (joule). C (kg/m³) is the unit of density. D (N/m) is force per length, not force per area."),
            Calc("(d)", "The pebble rests on a table. The weight of the pebble is 0.54 N. The area of the pebble in contact with the table is 1.5 cm².\n\nCalculate the pressure the pebble exerts on the table in pascals.", 2, "Pa",
                M("Substitution with area in m²: pressure = 0.54 ÷ 1.5 × 10⁻⁴", "you must recall pressure = force ÷ area; 1.5 cm² = 0.000 15 m²"),
                M("Evaluation: pressure = [[3600 Pa]]", "0.36 (using the area in cm²) scores 1 mark")
            ).Tip("1 m² = 10 000 cm², so divide an area in cm² by 10 000 to get m².")
        ).Lv(Medium),

        Q(1, "Bubbles in a lake",
            "A diver is swimming 15 m below the surface of a freshwater lake.\n\nThe density of the water is 1000 kg/m³.<br>Use g = 10 N/kg.",
            Calc("(a)", "Calculate the pressure difference between the surface of the lake and a depth of 15 m.", 2, "Pa",
                M("Substitution: pressure difference = 15 × 1000 × 10", "you must recall pressure difference = height × density × g"),
                M("Evaluation: pressure difference = [[150 000 Pa]]", "allow 150 kPa or 1.5 × 10⁵ Pa; allow full credit for correct answer with no working")),
            Mcq("(b)", "Which statement about the pressure at a point in the water is correct?",
                ["It acts only downwards",
                 "It acts equally in all directions",
                 "It acts only upwards",
                 "It is the same at all depths"], 'B',
                "In a liquid at rest the pressure at any point pushes equally in all directions – that is why the diver feels it on all sides. A and C are wrong because pressure is not just in one direction. D is wrong because pressure increases with depth (pressure difference = h × ρ × g)."),
            Part("(c)", "The diver breathes out a bubble of air.\n\nExplain, in terms of molecules, how the air inside the bubble exerts a pressure on the water around it.", 3,
                M("The air molecules move [[randomly]] / in all directions at high speed"),
                M("The molecules [[collide]] with the surface (wall) of the bubble"),
                M("Each collision exerts a [[force]] on the wall", "allow each collision causes a change in momentum"),
                M("Pressure = total force ÷ area of the bubble surface")
            ).Lead("Any three from:"),
            Calc("(d)", "When it is released, the bubble has a volume of 2.0 cm³. Atmospheric pressure at the surface is 100 kPa. The temperature of the air in the bubble stays constant as it rises.\n\nUse the formula<br><strong>p<sub>1</sub> × V<sub>1</sub> = p<sub>2</sub> × V<sub>2</sub></strong><br>to calculate the volume of the bubble just before it reaches the surface.", 3, "cm³",
                M("Total pressure on the bubble at 15 m = 150 kPa + 100 kPa = [[250 kPa]]", "ECF from (a)"),
                M("Substitution: 250 × 2.0 = 100 × V<sub>2</sub>"),
                M("Evaluation: V<sub>2</sub> = [[5.0 cm³]]", "using 150 kPa for p₁ gives 3.0 cm³ and scores 2 marks")
            ).Img("t5-lake-bubble").Tip("The pressure under water is the water's pressure difference PLUS the atmospheric pressure pushing on the surface."),
            Calc("(e)", "The diver's air tank has a fixed volume. On the boat, the tank is left in the sun and the temperature of the air inside rises from 17 °C to 47 °C. At 17 °C the pressure of the air in the tank was 20 000 kPa.\n\nUse the formula<br><strong>p<sub>1</sub> ÷ T<sub>1</sub> = p<sub>2</sub> ÷ T<sub>2</sub></strong><br>to calculate the new pressure of the air in the tank.", 3, "kPa",
                M("Converts both temperatures to kelvin: T<sub>1</sub> = [[290 K]] and T<sub>2</sub> = [[320 K]]", "add 273 to a Celsius temperature"),
                M("Substitution: 20 000 ÷ 290 = p<sub>2</sub> ÷ 320"),
                M("Evaluation: p<sub>2</sub> = [[22 000 kPa]]", "allow 22 069 kPa or 2.2 × 10⁴ kPa; using °C gives 55 000 kPa, which scores 1 mark for substitution only")
            ).Tip("Gas law calculations ALWAYS need kelvin temperatures – never use °C.")
        ).Lv(Hard),

        Q(2, "Melting ice and specific heat capacity",
            "A student heats some crushed ice in a beaker using an electric heater. The heater transfers energy at a constant rate. The ice starts at −20 °C.\n\nThe graph shows how the temperature changes with time.",
            Mcq("(a)", "Which of these is the meaning of the specific heat capacity of a substance?",
                ["the energy needed to melt 1 kg of the substance without changing its temperature",
                 "the energy needed to raise the temperature of 1 kg of the substance by 1 °C",
                 "the energy needed to raise the temperature of the substance by 1 °C",
                 "the temperature rise when 1 J of energy is supplied to 1 kg of the substance"], 'B',
                "Specific heat capacity is the energy needed to change the temperature of 1 kg by 1 °C (unit J/kg °C). A describes melting (a change of state), not a temperature change. C leaves out the 'per kilogram' part. D is the wrong way round – it is energy per kg per °C, not temperature per joule."),
            Part("(b)(i)", "Use the graph to determine how long it took for the ice to melt completely.", 1,
                M("[[6 minutes]] (from 1 minute to 7 minutes)", "allow 6.0 min or 360 s")),
            Part("(b)(ii)", "Describe how the arrangement and the motion of the particles change as the ice melts.", 2,
                M("Arrangement: from a regular pattern (fixed positions) to an [[irregular]] / random arrangement", "ignore 'particles get further apart'; particles stay close together"),
                M("Motion: from [[vibrating]] about fixed positions to moving around / sliding past each other", "allow 'free to move'")),
            Part("(b)(iii)", "Between B and C the temperature does not change, even though the heater is still transferring energy to the beaker.\n\nExplain why.", 3,
                M("The ice is [[melting]] / changing state from solid to liquid"),
                M("The energy is used to break bonds / overcome the forces of attraction between the particles"),
                M("The energy increases the potential energy of the particles, not their [[kinetic energy]]", "allow 'internal energy increases but kinetic energy does not'"),
                M("The average kinetic energy (speed) of the particles stays the same, so the temperature stays constant")
            ).Lead("Any three from:").Tip("Temperature depends on the average kinetic energy of the particles – if that does not change, neither does the temperature."),
            Calc("(c)", "The student then investigates the specific heat capacity of aluminium. She heats a 1.0 kg aluminium block with an electric heater. A joulemeter shows that 18 000 J of energy is transferred to the block. The temperature of the block rises from 20.0 °C to 38.0 °C.\n\nUse the formula<br><strong>ΔQ = m × c × ΔT</strong><br>to calculate the specific heat capacity of aluminium.", 3, "J/kg °C",
                M("Temperature change: ΔT = 38.0 − 20.0 = [[18.0 °C]]"),
                M("Substitution: 18 000 = 1.0 × c × 18.0"),
                M("Rearrangement and evaluation: c = 18 000 ÷ 18.0 = [[1000 J/kg °C]]", "allow full credit for correct answer with no working")),
            Part("(d)", "The accepted value for the specific heat capacity of aluminium is 900 J/kg °C.\n\nExplain why the student's value is too high, and suggest one improvement to her method.", 2,
                M("Some energy is transferred to the [[surroundings]] (by heating the air / bench), so the temperature rise is smaller than it should be", "allow energy is wasted / dissipated to the surroundings"),
                M("So c = ΔQ ÷ (m × ΔT) gives a value that is too large"),
                M("Improvement: [[insulate]] the block, e.g. wrap it in lagging and stand it on an insulating mat"),
                M("Improvement: put a few drops of oil/water in the thermometer hole to improve thermal contact")
            ).Lead("Any two from:")
        ).Img("t5-heating-curve").Lv(Medium),
    ];
}
