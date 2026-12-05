namespace PhysicsRevision.Data.Seed;

/// <summary>
/// Topics, equations and definitions taken from the Pearson Edexcel International GCSE Physics (4PH1)
/// specification (Issue 4, September 2024). "Know and use" relationships are marked MustRecall;
/// "use the relationship" ones are printed on the exam formula sheet.
/// </summary>
public static class TopicData
{
    public static IEnumerable<Topic> All()
    {
        var t1 = T(1, "Forces and motion", "forces-and-motion",
            "Speed, velocity and acceleration, motion graphs, forces, stopping distances, terminal velocity, Hooke's law, momentum and moments.",
            "Units", "Movement and position", "Forces, movement, shape and momentum");
        E(t1, "1.4", "Average speed", "average speed = distance moved ÷ time taken", "v = s ÷ t", true, false,
            V("v", "average speed", "m/s"), V("s", "distance moved", "m"), V("t", "time taken", "s"));
        E(t1, "1.6", "Acceleration", "acceleration = change in velocity ÷ time taken", "a = (v − u) ÷ t", true, false,
            V("a", "acceleration", "m/s²"), V("v", "final velocity", "m/s"), V("u", "initial velocity", "m/s"), V("t", "time taken", "s"));
        E(t1, "1.10", "Speed, acceleration and distance", "(final speed)² = (initial speed)² + (2 × acceleration × distance moved)", "v² = u² + (2 × a × s)", false, false,
            V("v", "final speed", "m/s"), V("u", "initial speed", "m/s"), V("a", "acceleration", "m/s²"), V("s", "distance moved", "m"));
        E(t1, "1.17", "Force, mass and acceleration", "force = mass × acceleration", "F = m × a", true, false,
            V("F", "unbalanced (resultant) force", "N"), V("m", "mass", "kg"), V("a", "acceleration", "m/s²"));
        E(t1, "1.18", "Weight", "weight = mass × gravitational field strength", "W = m × g", true, false,
            V("W", "weight", "N"), V("m", "mass", "kg"), V("g", "gravitational field strength", "N/kg"));
        E(t1, "1.25P", "Momentum", "momentum = mass × velocity", "p = m × v", true, true,
            V("p", "momentum", "kg m/s"), V("m", "mass", "kg"), V("v", "velocity", "m/s"));
        E(t1, "1.28P", "Force and change in momentum", "force = change in momentum ÷ time taken", "F = (mv − mu) ÷ t", false, true,
            V("F", "force", "N"), V("mv − mu", "change in momentum", "kg m/s"), V("t", "time taken", "s"));
        E(t1, "1.30P", "Moment of a force", "moment = force × perpendicular distance from the pivot", "M = F × d", true, true,
            V("M", "moment", "N m"), V("F", "force", "N"), V("d", "perpendicular distance from the pivot", "m"));

        D(t1, "1.13", "Scalar quantity", "A quantity that has [[size (magnitude) only]] and no direction, e.g. speed, distance, mass, time, energy.");
        D(t1, "1.13", "Vector quantity", "A quantity that has both [[size (magnitude) and direction]], e.g. velocity, displacement, force, acceleration, momentum.");
        D(t1, "1.6", "Acceleration", "The [[rate of change of velocity]] – the change in velocity divided by the time taken.");
        D(t1, "1.15", "Resultant force", "The [[single force]] that has the same effect as all the forces acting on an object added together (taking direction into account).");
        D(t1, "1.16", "Friction", "A force that [[opposes motion]] between two surfaces in contact (or between an object and a fluid).");
        D(t1, "1.18", "Weight", "The [[gravitational force]] acting on an object; weight = mass × gravitational field strength, measured in newtons.");
        D(t1, "1.19", "Stopping distance", "The [[thinking distance]] plus the [[braking distance]] of a vehicle.");
        D(t1, "1.19", "Thinking distance", "The distance a vehicle travels during the driver's [[reaction time]] – before the brakes are applied.");
        D(t1, "1.19", "Braking distance", "The distance a vehicle travels [[after the brakes are applied]] until it stops.");
        D(t1, "1.21", "Terminal velocity", "The [[constant (maximum) velocity]] reached by a falling object when the upward drag [[equals]] its weight, so the [[resultant force is zero]].");
        D(t1, "1.23", "Hooke's law", "The extension of a spring is [[directly proportional]] to the force applied, up to the [[limit of proportionality]].");
        D(t1, "1.24", "Elastic behaviour", "The ability of a material to [[recover its original shape]] after the forces causing deformation have been removed.");
        D(t1, "1.25P", "Momentum", "The product of an object's [[mass × velocity]]; a vector quantity measured in kg m/s.", true);
        D(t1, "1.27P", "Conservation of momentum", "In a collision or explosion, the [[total momentum before]] equals the [[total momentum after]], provided no external forces act.", true);
        D(t1, "1.29P", "Newton's third law", "If body A exerts a force on body B, then body B exerts a force on A that is [[equal in size]] and [[opposite in direction]] (and of the same type).", true);
        D(t1, "1.30P", "Moment", "The [[turning effect]] of a force: force × [[perpendicular distance]] from the pivot.", true);
        D(t1, "1.31P", "Centre of gravity", "The point through which the [[weight of an object]] appears to act.", true);
        D(t1, "1.32P", "Principle of moments", "For an object in equilibrium, the [[sum of the clockwise moments]] about a pivot equals the [[sum of the anticlockwise moments]].", true);

        var t2 = T(2, "Electricity", "electricity",
            "Mains safety, power and fuses, series and parallel circuits, I–V graphs, LDRs and thermistors, charge, voltage and static electricity.",
            "Units", "Mains electricity", "Energy and voltage in circuits", "Electric charge");
        E(t2, "2.4", "Electrical power", "power = current × voltage", "P = I × V", true, false,
            V("P", "power", "W"), V("I", "current", "A"), V("V", "voltage", "V"));
        E(t2, "2.5", "Energy, current, voltage and time", "energy transferred = current × voltage × time", "E = I × V × t", false, false,
            V("E", "energy transferred", "J"), V("I", "current", "A"), V("V", "voltage", "V"), V("t", "time", "s"));
        E(t2, "2.13", "Voltage, current and resistance", "voltage = current × resistance", "V = I × R", true, false,
            V("V", "voltage", "V"), V("I", "current", "A"), V("R", "resistance", "Ω"));
        E(t2, "2.15", "Charge, current and time", "charge = current × time", "Q = I × t", true, false,
            V("Q", "charge", "C"), V("I", "current", "A"), V("t", "time", "s"));
        E(t2, "2.21", "Energy, charge and voltage", "energy transferred = charge × voltage", "E = Q × V", true, false,
            V("E", "energy transferred", "J"), V("Q", "charge", "C"), V("V", "voltage", "V"));

        D(t2, "2.14", "Electric current", "The [[rate of flow of charge]].");
        D(t2, "2.16", "Current in metals", "A flow of [[negatively charged electrons]].");
        D(t2, "2.20", "Voltage", "The [[energy transferred per unit charge]] passed.");
        D(t2, "2.20", "The volt", "A [[joule per coulomb]] (1 V = 1 J/C).");
        D(t2, "2.6", "Alternating current (a.c.)", "Current that [[repeatedly changes direction]] – as supplied by the mains.");
        D(t2, "2.6", "Direct current (d.c.)", "Current that flows in [[one direction only]] – as supplied by a cell or battery.");
        D(t2, "2.2", "Fuse", "A thin wire that [[melts]] when the current is [[larger than its rating]], breaking the circuit and isolating the appliance.");
        D(t2, "2.2", "Earthing", "Connecting the metal case of an appliance to [[earth]] so that if a live wire touches the case, a [[large current]] flows to earth and [[blows the fuse]].");
        D(t2, "2.2", "Double insulation", "An appliance whose case is made of an [[insulator]] (e.g. plastic), so the case cannot become live and no earth wire is needed.");
        D(t2, "2.11", "Light-dependent resistor (LDR)", "A resistor whose resistance [[decreases]] as light intensity [[increases]].");
        D(t2, "2.11", "Thermistor", "A resistor whose resistance [[decreases]] as temperature [[increases]].");
        D(t2, "2.24P", "Charging by friction", "Rubbing two insulators together transfers [[electrons]]; the material that [[gains electrons]] becomes negative and the one that [[loses electrons]] becomes positive.", true);
        D(t2, "2.25P", "Forces between charges", "[[Like charges repel]]; [[unlike charges attract]].", true);

        var t3 = T(3, "Waves", "waves",
            "Wave properties, the wave equation, the Doppler effect, the electromagnetic spectrum, reflection, refraction, total internal reflection and sound.",
            "Units", "Properties of waves", "The electromagnetic spectrum", "Light and sound");
        E(t3, "3.5", "Wave speed", "wave speed = frequency × wavelength", "v = f × λ", true, false,
            V("v", "wave speed", "m/s"), V("f", "frequency", "Hz"), V("λ", "wavelength", "m"));
        E(t3, "3.6", "Frequency and time period", "frequency = 1 ÷ time period", "f = 1 ÷ T", false, false,
            V("f", "frequency", "Hz"), V("T", "time period", "s"));
        E(t3, "3.18", "Refractive index", "refractive index = sin(angle of incidence) ÷ sin(angle of refraction)", "n = sin i ÷ sin r", true, false,
            V("n", "refractive index", "no unit"), V("i", "angle of incidence", "°"), V("r", "angle of refraction", "°"));
        E(t3, "3.22", "Critical angle", "sin(critical angle) = 1 ÷ refractive index", "sin c = 1 ÷ n", true, false,
            V("c", "critical angle", "°"), V("n", "refractive index", "no unit"));

        D(t3, "3.2", "Transverse wave", "A wave in which the oscillations are [[perpendicular]] to the direction of energy transfer, e.g. light and all EM waves, water waves.");
        D(t3, "3.2", "Longitudinal wave", "A wave in which the oscillations are [[parallel]] to the direction of energy transfer, with compressions and rarefactions, e.g. sound.");
        D(t3, "3.3", "Amplitude", "The [[maximum displacement]] of a point on the wave from its [[undisturbed (rest) position]].");
        D(t3, "3.3", "Wavelength", "The distance from one point on a wave to the [[same point on the next wave]], e.g. crest to crest.");
        D(t3, "3.3", "Frequency", "The number of waves passing a point [[per second]], measured in hertz (Hz).");
        D(t3, "3.3", "Time period", "The time taken for [[one complete wave]] to pass a point.");
        D(t3, "3.3", "Wavefront", "A line joining points on a wave that are [[in phase]], e.g. a line along the crest of a wave.");
        D(t3, "3.4", "What waves transfer", "Waves transfer [[energy and information]] [[without transferring matter]].");
        D(t3, "3.8", "Doppler effect", "The [[change in observed frequency and wavelength]] of a wave when its [[source is moving]] relative to the observer.");
        D(t3, "3.15", "Law of reflection", "The [[angle of incidence equals the angle of reflection]] (both measured from the normal).");
        D(t3, "3.21", "Critical angle", "The angle of incidence (in the denser medium) for which the angle of refraction is [[90°]].");
        D(t3, "3.20", "Total internal reflection", "When light travels from a [[denser to a less dense]] medium at an angle of incidence [[greater than the critical angle]], all the light is reflected back inside.");
        D(t3, "3.24P", "Range of human hearing", "[[20 Hz to 20 000 Hz]].", true);
        D(t3, "3.28P", "Pitch", "A higher pitch means a [[higher frequency]] of vibration of the source.", true);
        D(t3, "3.29P", "Loudness", "A louder sound means a [[larger amplitude]] of vibration of the source.", true);

        var t4 = T(4, "Energy resources and energy transfers", "energy",
            "Energy stores and transfers, efficiency and Sankey diagrams, conduction, convection and radiation, work, GPE, KE, power and electricity generation.",
            "Units", "Energy transfers", "Work and power", "Energy resources and electricity generation");
        E(t4, "4.4", "Efficiency", "efficiency = (useful energy output ÷ total energy output) × 100%", "efficiency = (useful output ÷ total output) × 100%", true, false,
            V("efficiency", "efficiency", "% (or no unit as a decimal)"), V("useful output", "useful energy output", "J"), V("total output", "total energy output (= input)", "J"));
        E(t4, "4.11", "Work done", "work done = force × distance moved (in the direction of the force)", "W = F × d", true, false,
            V("W", "work done", "J"), V("F", "force", "N"), V("d", "distance moved in direction of force", "m"));
        E(t4, "4.13", "Gravitational potential energy", "gravitational potential energy = mass × gravitational field strength × height", "GPE = m × g × h", true, false,
            V("GPE", "gravitational potential energy", "J"), V("m", "mass", "kg"), V("g", "gravitational field strength", "N/kg"), V("h", "height", "m"));
        E(t4, "4.14", "Kinetic energy", "kinetic energy = ½ × mass × speed²", "KE = ½ × m × v²", true, false,
            V("KE", "kinetic energy", "J"), V("m", "mass", "kg"), V("v", "speed", "m/s"));
        E(t4, "4.17", "Power", "power = work done ÷ time taken", "P = W ÷ t", false, false,
            V("P", "power", "W"), V("W", "work done (energy transferred)", "J"), V("t", "time taken", "s"));

        D(t4, "4.2", "Energy stores", "Chemical, kinetic, gravitational, elastic, thermal, magnetic, electrostatic and nuclear.");
        D(t4, "4.2", "Energy transfer pathways", "Energy is transferred [[mechanically]], [[electrically]], [[by heating]] and [[by radiation]] (light and sound).");
        D(t4, "4.3", "Conservation of energy", "Energy [[cannot be created or destroyed]]; it can only be [[transferred]] from one store to another.");
        D(t4, "4.4", "Efficiency", "The fraction (or percentage) of the total energy supplied that is transferred [[usefully]].");
        D(t4, "4.6", "Conduction", "Thermal energy transfer through a material by [[vibrating particles]] passing energy to neighbouring particles (and by free electrons in metals).");
        D(t4, "4.6", "Convection", "Thermal energy transfer in a fluid: heated fluid [[expands]], becomes [[less dense]] and [[rises]], cooler denser fluid sinks to replace it – a convection current.");
        D(t4, "4.6", "Thermal radiation", "Energy transfer by [[infrared]] electromagnetic waves; needs [[no medium]].");
        D(t4, "4.8", "Emission and absorption of radiation", "[[Dull, black]] surfaces are the best absorbers and emitters; [[shiny, white/silver]] surfaces are the worst. Hotter objects emit more radiation.");
        D(t4, "4.12", "Work done", "Work done is equal to the [[energy transferred]].");
        D(t4, "4.16", "Power", "The [[rate of transfer of energy]] or the [[rate of doing work]].");
        D(t4, "4.19P", "Renewable energy resource", "A resource that [[will not run out]] / is replenished naturally, e.g. wind, solar, hydroelectric, geothermal.", true);

        var t5 = T(5, "Solids, liquids and gases", "solids-liquids-gases",
            "Density, pressure and pressure in fluids, changes of state, specific heat capacity, the Kelvin scale and the gas laws.",
            "Units", "Density and pressure", "Change of state", "Ideal gas molecules");
        E(t5, "5.3", "Density", "density = mass ÷ volume", "ρ = m ÷ V", true, false,
            V("ρ", "density", "kg/m³"), V("m", "mass", "kg"), V("V", "volume", "m³"));
        E(t5, "5.5", "Pressure", "pressure = force ÷ area", "p = F ÷ A", true, false,
            V("p", "pressure", "Pa"), V("F", "force", "N"), V("A", "area", "m²"));
        E(t5, "5.7", "Pressure difference in a fluid", "pressure difference = height × density × gravitational field strength", "p = h × ρ × g", true, false,
            V("p", "pressure difference", "Pa"), V("h", "height (depth)", "m"), V("ρ", "density", "kg/m³"), V("g", "gravitational field strength", "N/kg"));
        E(t5, "5.13P", "Change in thermal energy", "change in thermal energy = mass × specific heat capacity × change in temperature", "Q = m × c × ΔT", false, true,
            V("Q", "change in thermal energy", "J"), V("m", "mass", "kg"), V("c", "specific heat capacity", "J/kg °C"), V("ΔT", "change in temperature", "°C"));
        E(t5, "5.21", "Pressure and temperature of a gas", "p₁ ÷ T₁ = p₂ ÷ T₂ (fixed mass, constant volume)", "p₁/T₁ = p₂/T₂", false, false,
            V("p", "pressure", "Pa"), V("T", "Kelvin temperature", "K"));
        E(t5, "5.22", "Pressure and volume of a gas", "p₁ × V₁ = p₂ × V₂ (fixed mass, constant temperature)", "p₁V₁ = p₂V₂", false, false,
            V("p", "pressure", "Pa"), V("V", "volume", "m³"));

        D(t5, "5.3", "Density", "The [[mass per unit volume]] of a material.");
        D(t5, "5.5", "Pressure", "The [[force per unit area]] acting at right angles to a surface.");
        D(t5, "5.6", "Pressure in a fluid", "At a point in a liquid or gas at rest, pressure [[acts equally in all directions]].");
        D(t5, "5.12P", "Specific heat capacity", "The energy required to change the temperature of an object by [[one degree Celsius]] [[per kilogram]] of mass (J/kg °C).", true);
        D(t5, "5.9P", "Melting", "When a solid is heated, its particles gain energy and [[break free of their fixed positions]] at the melting point, while the temperature stays [[constant]].", true);
        D(t5, "5.9P", "Evaporation", "The [[most energetic particles]] escape from the [[surface]] of a liquid, at any temperature below the boiling point.", true);
        D(t5, "5.15", "Gas pressure", "Gas molecules move [[randomly]] and [[collide with the walls]] of the container, exerting a force and hence a pressure.");
        D(t5, "5.16", "Absolute zero", "The lowest possible temperature, [[−273 °C (0 K)]], at which the particles have the [[least possible kinetic energy]].");
        D(t5, "5.17", "Kelvin scale", "A temperature scale starting at absolute zero; [[K = °C + 273]].");
        D(t5, "5.19", "Kelvin temperature and molecules", "The Kelvin temperature of a gas is [[proportional to the average kinetic energy]] of its molecules.");

        var t6 = T(6, "Magnetism and electromagnetism", "magnetism",
            "Magnets and field patterns, electromagnets, the motor effect and left-hand rule, electromagnetic induction, generators and transformers.",
            "Units", "Magnetism", "Electromagnetism", "Electromagnetic induction");
        E(t6, "6.19P", "Transformer turns ratio", "input (primary) voltage ÷ output (secondary) voltage = primary turns ÷ secondary turns", "Vₚ ÷ Vₛ = nₚ ÷ nₛ", true, true,
            V("Vₚ", "primary (input) voltage", "V"), V("Vₛ", "secondary (output) voltage", "V"), V("nₚ", "primary turns", "—"), V("nₛ", "secondary turns", "—"));
        E(t6, "6.20P", "Transformer power", "input power = output power (for 100% efficiency)", "Vₚ × Iₚ = Vₛ × Iₛ", true, true,
            V("Vₚ", "primary voltage", "V"), V("Iₚ", "primary current", "A"), V("Vₛ", "secondary voltage", "V"), V("Iₛ", "secondary current", "A"));

        D(t6, "6.3", "Magnetically hard material", "A material that is [[hard to magnetise]] but [[keeps its magnetism]], e.g. steel – used for permanent magnets.");
        D(t6, "6.3", "Magnetically soft material", "A material that is [[easily magnetised]] and [[loses its magnetism easily]], e.g. iron – used in electromagnet and transformer cores.");
        D(t6, "6.4", "Magnetic field line", "Shows the [[direction of the force]] on a [[north pole]] placed at that point; closer lines mean a stronger field.");
        D(t6, "6.5", "Induced magnetism", "A magnetic material becomes a magnet itself when [[placed in a magnetic field]].");
        D(t6, "6.8", "Magnetic effect of a current", "An electric current in a conductor produces a [[magnetic field around it]].");
        D(t6, "6.13", "Fleming's left-hand rule", "First finger = [[field]] (N to S), seCond finger = [[current]], thuMb = [[force / motion]].");
        D(t6, "6.15", "Electromagnetic induction", "A voltage is [[induced]] in a conductor when it [[moves through a magnetic field]] or when the [[magnetic field through it changes]].");
        D(t6, "6.17P", "Transformer", "Two coils wound on a [[soft iron core]]; an [[alternating]] voltage in the primary coil produces a changing magnetic field which induces an alternating voltage in the secondary coil.", true);

        var t7 = T(7, "Radioactivity and particles", "radioactivity",
            "Atomic structure, isotopes, alpha, beta, gamma and neutron radiation, nuclear equations, half-life, uses and dangers, fission and fusion.",
            "Units", "Radioactivity", "Fission and fusion");
        D(t7, "7.3", "Atomic (proton) number", "The number of [[protons]] in the nucleus of an atom.");
        D(t7, "7.3", "Mass (nucleon) number", "The total number of [[protons and neutrons]] in the nucleus.");
        D(t7, "7.3", "Isotopes", "Atoms of the same element with the [[same number of protons]] but a [[different number of neutrons]].");
        D(t7, "7.4", "Ionising radiation", "Radiation that can [[remove electrons from atoms]], forming ions. Emitted from [[unstable nuclei]] in a [[random]] process.");
        D(t7, "7.5", "Alpha particle", "A [[helium nucleus]] – 2 protons and 2 neutrons. Strongly ionising; stopped by paper or a few cm of air.");
        D(t7, "7.5", "Beta particle", "A [[high-speed electron]] emitted from the nucleus when a neutron changes into a proton. Stopped by a few mm of aluminium.");
        D(t7, "7.5", "Gamma ray", "[[Electromagnetic radiation]] emitted from the nucleus. Weakly ionising; reduced by thick lead or concrete.");
        D(t7, "7.10", "Background radiation", "Ionising radiation that is [[always present]] in the environment, from sources such as radon gas, rocks, cosmic rays, food and medical uses.");
        D(t7, "7.11", "Activity", "The [[number of nuclei that decay per second]], measured in becquerels (Bq).");
        D(t7, "7.12", "Half-life", "The time taken for [[half the unstable nuclei]] in a sample to decay, or for the [[activity to halve]].");
        D(t7, "7.15", "Contamination", "When a radioactive substance gets [[onto or into]] an object/person – it keeps irradiating until removed.");
        D(t7, "7.15", "Irradiation", "When an object is [[exposed to radiation]] from an outside source; it does [[not become radioactive]].");
        D(t7, "7.18", "Nuclear fission", "The [[splitting]] of a large nucleus (e.g. U-235) after it [[absorbs a neutron]], into two smaller daughter nuclei plus 2–3 neutrons, releasing energy.");
        D(t7, "7.20", "Chain reaction", "When the [[neutrons released]] by one fission go on to cause [[further fissions]] of other U-235 nuclei.");
        D(t7, "7.21", "Moderator", "Material (e.g. graphite or water) that [[slows down neutrons]] so they are more likely to be absorbed and cause fission.");
        D(t7, "7.21", "Control rods", "Rods (e.g. boron) that [[absorb neutrons]] to control the rate of the chain reaction.");
        D(t7, "7.24", "Nuclear fusion", "The [[joining of small nuclei]] to form a larger nucleus, with a [[loss of mass]] and a release of energy.");
        D(t7, "7.26", "Why fusion needs extreme conditions", "Very high temperatures and pressures are needed to overcome the [[electrostatic repulsion]] between positively charged nuclei.");

        var t8 = T(8, "Astrophysics", "astrophysics",
            "Gravity and orbits, stellar evolution, star colour and the HR diagram, red-shift, the Big Bang and the cosmic microwave background.",
            "Units", "Motion in the universe", "Stellar evolution", "Cosmology");
        E(t8, "8.6", "Orbital speed", "orbital speed = (2 × π × orbital radius) ÷ time period", "v = (2 × π × r) ÷ T", false, false,
            V("v", "orbital speed", "m/s"), V("r", "orbital radius", "m"), V("T", "time period", "s"));
        E(t8, "8.16P", "Red-shift", "change in wavelength ÷ reference wavelength = velocity of a galaxy ÷ speed of light", "Δλ ÷ λ₀ = v ÷ c", false, true,
            V("Δλ", "change in wavelength (λ − λ₀)", "m"), V("λ₀", "reference wavelength", "m"), V("v", "velocity of galaxy", "m/s"), V("c", "speed of light", "m/s"));

        D(t8, "8.2", "Universe", "A large collection of [[billions of galaxies]].");
        D(t8, "8.2", "Galaxy", "A large collection of [[billions of stars]]; our Solar System is in the [[Milky Way]].");
        D(t8, "8.4", "What keeps objects in orbit", "The [[gravitational force]] – it keeps moons around planets, planets and comets around the Sun and satellites around the Earth.");
        D(t8, "8.5", "Comet orbit", "A [[highly elliptical]] orbit around the Sun – its speed is greatest when it is [[closest to the Sun]].");
        D(t8, "8.8", "Star colour", "A star's colour depends on its [[surface temperature]]: red stars are coolest, blue stars are hottest.");
        D(t8, "8.9", "Nebula", "A cloud of [[dust and gas]] in which stars form when gravity pulls the material together.");
        D(t8, "8.9", "Main sequence star", "A stable star in which [[outward pressure]] from fusion [[balances the inward gravitational force]].");
        D(t8, "8.9", "Life cycle of a Sun-like star", "Nebula → main sequence star → [[red giant]] → [[white dwarf]].");
        D(t8, "8.10", "Life cycle of a massive star", "Nebula → main sequence → [[red supergiant]] → [[supernova]] → [[neutron star or black hole]].");
        D(t8, "8.11P", "Absolute magnitude", "The brightness of a star as seen from a [[standard distance]] (10 parsecs); the lower (more negative) the value, the brighter the star.", true);
        D(t8, "8.15P", "Red-shift", "The [[increase in observed wavelength]] of light from a galaxy that is [[moving away]] from us.", true);
        D(t8, "8.17P", "Red-shift and distance", "[[More distant]] galaxies show [[greater red-shift]], so they are moving away faster.", true);
        D(t8, "8.14P", "Cosmic microwave background (CMB)", "Microwave radiation coming from [[all directions]] in space – the remains of radiation from the [[Big Bang]], stretched as the universe expanded.", true);
        D(t8, "8.13P", "Big Bang theory", "The universe began from a [[very small, hot and dense]] region and has been [[expanding]] ever since.", true);

        return [t1, t2, t3, t4, t5, t6, t7, t8];
    }

    private static Topic T(int number, string name, string slug, string summary, params string[] subTopics)
        => new() { Number = number, Name = name, Slug = slug, Summary = summary, SubTopics = [.. subTopics] };

    private static void E(Topic t, string specRef, string name, string word, string symbol, bool recall, bool physicsOnly, params EquationVariable[] vars)
        => t.Equations.Add(new Equation
        {
            SpecRef = specRef, Name = name, WordEquation = word, SymbolEquation = symbol,
            MustRecall = recall, PhysicsOnly = physicsOnly, Variables = [.. vars], SortOrder = t.Equations.Count,
        });

    private static EquationVariable V(string symbol, string quantity, string unit) => new() { Symbol = symbol, Quantity = quantity, Unit = unit };

    private static void D(Topic t, string specRef, string term, string text, bool physicsOnly = false)
        => t.Definitions.Add(new Definition
        {
            SpecRef = specRef, Term = term, Text = text, PhysicsOnly = physicsOnly || specRef.EndsWith('P'), SortOrder = t.Definitions.Count,
        });
}
